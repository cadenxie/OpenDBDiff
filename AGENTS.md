# AGENTS.md

OpenDBDiff：SQL Server 2005+ 的库结构比较工具，读取两个库的 schema、比较差异、生成同步脚本（GUI = WinForms，CLI = net8.0/net48）。

## 项目结构与依赖方向

| 项目 | TFM | 职责 |
|---|---|---|
| `OpenDBDiff.Abstractions.Schema` | netstandard2.0 | 抽象模型：`ISchemaBase`/`IDatabase`/`IOption`/`SQLScriptList`，不依赖 SQL Server |
| `OpenDBDiff.Abstractions.Ui` | net48 | UI 抽象：`IGenerator`/`IDatabaseComparer`/`IProjectHandler` |
| `OpenDBDiff.SqlServer.Schema` | netstandard2.0 | **核心引擎**：`Generates/`(读 schema)、`Compare/`(比较)、`Model/`、`Options/`、`SQLQueries/`(嵌入的 .sql) |
| `OpenDBDiff.SqlServer.Ui` | net48 | SQL Server 版前端实现（`Front/`） |
| `OpenDBDiff` | net48, WinExe | GUI，入口 `Program.cs` → `UI/MainForm.cs` |
| `OpenDBDiff.CLI` | net48;**net8.0** | 命令行版，入口 `Program.cs` |
| `OpenDBDiff.Tests` | net48 | MSTest 单元测试 |

依赖方向：`SqlServer.Schema` → `Abstractions.Schema`；`SqlServer.Ui` → `Abstractions.Ui` + `SqlServer.Schema`；GUI/CLI 只引用各自的前端层，**不直接碰核心引擎**。

## 语言与平台硬约束

- 所有 csproj 都是 `LangVersion=7`、`ImplicitUsings=disable`、`Nullable=disable`：**不能用 C# 8+ 语法**（switch 表达式、`using var`、`??=`、目标类型 `new`、可空引用类型），且每个文件都要显式 `using`。
- GUI / `Abstractions.Ui` / `SqlServer.Ui` / `Tests` 都是 **net48**，只能在 Windows 上构建与运行。Linux/macOS 上唯一可用的是 CLI 的 `net8.0` 目标。
- `GenerateAssemblyInfo=false`：所有项目共享 `OpenDBDiff/Properties/AssemblyVersionInfo.cs`（用 `<Compile Include="..\OpenDBDiff\Properties\AssemblyVersionInfo.cs" Link=...>` 链入）。版本号只改这一个文件，AppVeyor 会自动 patch 它。
- 仓库无 `Directory.Build.props` / `global.json` / lint / formatter / codegen 配置；`.editorconfig` 要求 CRLF、4 空格缩进、末尾换行、去尾随空格；`.gitattributes` 强制 `*.sql` 为 CRLF（测试依赖）。

## 构建与运行命令

```powershell
dotnet build -c Release                                   # 全量（= CI .github/workflows/build.yml 的命令）
dotnet build OpenDBDiff.SqlServer.Schema\OpenDBDiff.SqlServer.Schema.csproj -c Release
dotnet build OpenDBDiff.CLI\OpenDBDiff.CLI.csproj -c Release -f net8.0
dotnet OpenDBDiff.CLI\bin\Release\net8.0\OpenDBDiff.CLI.dll -b "<before连接串>" -a "<after连接串>" [-o out.sql]
```

- 需要 .NET Framework 4.8 targeting pack（Windows 默认有）。构建目前有 1 个已知警告：`SqlServer.Schema/Model/Constraint.cs(167) CS0219`。
- **没有 VS/MSBuild 的机器**用 `msbuildless-net4.ps1`（下载 nuget + Roslyn csc 手工编 net4）。该脚本里的 `/res:` 列表是**手工维护**的：新增 `.sql` 嵌入资源或 `.resx` 后必须同步改这个脚本，否则脚本版构建会缺资源。

## 测试：现状有个大坑

- `OpenDBDiff.Tests` 用的是**旧版 MSTest v1** 包 `MicrosoftVisualStudioQualityToolsUnitTestFramework`，**没有** `Microsoft.NET.Test.Sdk` / `MSTest.TestAdapter`。因此：
  - `dotnet test` 只会打印"生成成功"并跑 0 个测试；
  - `dotnet vstest ...dll` 报"没有可用测试，请确保已注册测试发现器和执行器"。
  - 实际跑测试只能用 **Visual Studio Test Explorer**（需装 MSTest v1 的 test adapter）。要让 `dotnet test` 可用，必须升级到 MSTest v2（`MSTest.TestFramework` + `MSTest.TestAdapter` + `Microsoft.NET.Test.Sdk`）。
- 测试不连数据库，全是纯单元测试（Moq mock `ISchemaBase`）。
- SQL 片段是嵌入资源：`SqlSnippets/Triggers/*.sql` 必须在 csproj 的 `<EmbeddedResource>` 中列出，资源名 = `OpenDBDiff.Tests.SqlSnippets.Triggers.<file>`，通过 `Utils/ResourceFileExtractor.cs` 以 `".SqlSnippets.Triggers."` 前缀读取。

## 核心流程（改代码前先理解）

1. **读 schema**：`Generate.Process()`（`SqlServer.Schema/Generates/Generate.cs`）依次调用各 `Generate*` 的 `Fill()`。Azure（`SQLServerAzure10`）下分区/文件组/程序集/全文目录被跳过。
2. **比较**：`Generate.Compare(origin, destination)` → `Compare/CompareDatabase.GenerateDifferences`，逐个 `Compare*` 类比较各对象集合。
3. **出脚本**：`Database.ToSqlDiff(selectedSchemas)` 递归到各 `SchemaList`/`SchemaBase.ToSqlDiff`；`selectedSchemas` 为空表示全部对象。

坑：

- `ToSqlDiff` **有副作用**（会 `SetWasInsertInDiffList`、写状态标记）。列表里的对象在 `SchemaList.ToSqlDiff` 开头会被 `ResetWasInsertInDiffList()` 重置，但**列的 default constraint（`ColumnConstraint`）不属于任何列表**，所以在 `Columns.ToSqlDiff` 里单独重置它 —— 否则第二次生成脚本就会丢掉 default constraint 的语句（并报 `DIFF-ERROR Missing Alter script`）。现在脚本可以重复生成且结果一致，CLI 里「调用两次丢弃第一次」的 workaround 已属多余（保留无害）。
- **方向约定**：GUI 界面左=**destination**、右=**origin**，脚本用于把右(origin) 迁移到左(destination)；CLI 则是 `--before`=origin、`--after`=destination。
- `Generate.Compare` 是 `static`，因此进度事件 `OnCompareProgress` 也是 static（见 `Generate.cs` 里的 TODO 注释）。
- **主键（PK）比对规则**：勾选「约束-主键」后，Primary Key **按列匹配、且只比列**（`Constraint.ComparePrimaryKey`），**主键名字不参与比对**：
  - 匹配时先按名字找，找不到再按"列相同（顺序也相同）"找（`Compare/CompareConstraints.cs` 覆写了 `CompareBase` 新增的 `Exists`/`Find` 钩子）；
  - 列相同、名字不同 → **视为无差异**（不出脚本、树里不变色）；
  - 列不同 → `DROP CONSTRAINT [旧名]` + `ADD CONSTRAINT [新名]`（名字不同时靠 `Constraint.OriginalName` 让 DROP 用旧名）；
  - 因为只比列，PK 的索引级属性（clustered/nonclustered 等）不再参与 PK 比对。
  - 唯一键/外键/检查约束仍按名字比对，未受影响。

## 新增一种数据库对象类型，要同步改的地方

1. `SqlServer.Schema/SQLQueries/` 新增 `.sql`，并在 csproj 的 `<EmbeddedResource>` 注册。资源名必须等于 `OpenDBDiff.SqlServer.Schema.SQLQueries.<Name>.sql`（`SQLQueryFactory` 用命名空间 + 类名拼资源名）；Azure 变体命名 `<Name>.SQLServerAzure10.sql`，通过 `SQLQueryFactory.Get(name, version)` 按版本选择。
2. `Generates/Generate<X>.cs`：读取对象。
3. `Compare/Compare<X>.cs`：比较，并在 `CompareDatabase.GenerateDifferences` 里注册。
4. `Model/<X>.cs`：模型 + `ToSqlAdd`/`ToSqlDrop`/`ToSqlDiff`。
5. `Model/Database.cs`：把集合加进 `ToSqlDiff`。
6. `Options/SqlOptionIgnore.cs`：加 `Filter<X>` 开关，**且要在 `GetOptions()` 里登记**（否则选项序列化/复制会丢）。

## GUI 相关

- WinForms，`X.cs` + `X.Designer.cs` + `X.resx` 三件套；`Properties/Resources.Designer.cs` 由 VS 生成。
- 项目配置（连接串等）保存在 `%LOCALAPPDATA%\OpenDBDiff\settings.liteDb`，用 **Windows CurrentUser DPAPI** 加密（`Settings/Project.cs` 的 `ProjectDb`）：换用户/换机器无法解密，会打印 unprotect 错误并重建空库。
- 「比较选项」（`OptionForm`）的勾选值**会持久化**：点「应用」时 `MainForm.SaveOptions()` 把 `IOption.GetValues()` 的扁平 map 写进同一个 LiteDB 的 `options` 集合（`Settings/OptionSettings.cs`），下次启动 `MainForm.RestoreOptions()` 用 `SetValues()` 还原。`SqlOption.GetValues()/SetValues()` 的 key 带段前缀（`Defaults.`/`Ignore.`/`Script.`/`Comparison.`/`Filters.`），**新增选项字段时必须在这两个方法里同步登记**，否则不会被保存。
- GUI 的「更新所选」「全部更新」按钮**已隐藏**（`MainForm.Designer.cs` 里 `Visible = false`）：本工具不再直接改库，脚本由用户复制/另存后自行执行。底层的 `Updater.cs` 代码仍保留，需要时把 `Visible` 改回 `true` 即可恢复。
- **「复制脚本」和「另存为」必须一致**：两个按钮都走 `MainForm.GenerateSyncScript()`（按树里勾选的对象重新生成脚本），`RefreshSyncScript()` 负责刷新脚本框。别让「复制脚本」直接复制脚本框里的旧文本 —— 脚本框只在切到脚本页签或比较完成时刷新，勾选变化后内容会过期。

## CLI 配置

- `ConfigurationFactory` 从 `AppContext.BaseDirectory` 读 `appsettings.json`（`OpenDBDiff:NewIssueUri`）并叠加环境变量。但 csproj **没有**把 `appsettings.json` 设为 `CopyToOutputDirectory`，所以产物目录里没有该文件 → 实际总是走代码里的默认 URI；要改只能靠环境变量。

## Git 提交规范（最高优先级：禁止泄露凭据）

**任何提交都不得包含数据库连接账号、密码或完整连接串。** 这条规则优先于其他任何便利性考虑；如与某条指令冲突，先提出并确认，不得自行绕过。

- **禁提交内容**：连接串（`Server=`/`Data Source=` + `User ID=`/`Password=`/`Pwd=`/`Integrated Security=False` 的组合）、账号名与密码、IP/主机名 + 端口的实例地址、Access Token / ConnectionString 环境变量的真实值、`.litadb`（`settings.liteDb`）/ `.mdf` / `.ldf` / 导出的项目文件、含凭据的日志或报错截图。
- **提交前自查（必做）**：
  1. `git diff --cached` 逐行过一遍新增/修改内容；
  2. 搜一遍关键字：`git diff --cached | grep -iE "password|pwd=|user id|uid=|server=|data source=|integrated security|access token|secret"`；
  3. 确认没有任何 `appsettings*.json`、`.config`、`.resx`、`.sql`、`.md`、测试 fixture 里混入了真实值。
- **占位符写法**：文档和示例一律写成 `Password=<your-password>`、`Server=localhost;Database=Sample;Integrated Security=True;`，不要写「看起来像真的」示例账号（如 `sa` + 一串密码）。测试/mock 只用明显假的值。
- **本地连接信息只放** `%LOCALAPPDATA%\OpenDBDiff\settings.liteDb`（DPAPI 加密，见 GUI 相关一节），不落仓库；新增本地配置时同步补 `.gitignore`。
- **命令行参数**：CLI 的 `-b/-a` 连接串只在终端本地使用，禁止写进文档、脚本、CI 配置、命令历史示例里。
- **提交信息同样受管**：commit message、PR 描述、issue 内容里不得出现连接串或密码（示例只写 `<before连接串>` 这种占位）。
- **已经泄露怎么办**：立刻**轮换该数据库密码**（凭据一旦进过 git 历史即视为已泄露，改历史不够），然后用 `git filter-repo` / BFG 清理历史并强推；强推会改写他人克隆，必须先和仓库维护者确认，并同步通知已知使用者去改密码。
- 提交前发现可疑内容，宁可先问也不要「先提交再改」——git 历史里删掉不等于没泄露。

## 分支与 CI

- 主线是 `develop`（PR 目标分支即 `develop`；CI 在 push 到 `master`/`develop` 和 PR→`develop` 时触发）。
- GitHub Actions（`.github/workflows/build.yml`，windows-2019）：只 `dotnet build -c Release` 并上传 GUI(net48)/CLI(net8.0) 产物，**不跑测试**。
- AppVeyor（`appveyor.yml`）：另用 nuget restore + MSBuild 构建整个 solution，并 patch `AssemblyVersionInfo.cs` 的版本号。
- 没有 pre-commit / lint / typecheck 步骤，改完代码自证方式就是 `dotnet build -c Release`（+ VS 里跑测试）。
