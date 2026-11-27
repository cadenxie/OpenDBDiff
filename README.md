# OpenDBDiff

一个用于 Microsoft SQL Server 2005+ 的数据库结构比较工具：读取两个数据库的 schema，比较它们的差异，并生成把差异同步过去的脚本。




Open DBDiff 可以同步以下对象：

* 表（包括 vardecimal、行内文本（text in row）等表选项）
* 列（包括计算列、XML 选项、标识列（IDENTITY）等）
* 约束
* 索引（以及 XML 索引）
* XML 架构
* 表类型
* 用户定义数据类型（UDT）
* CLR 对象（程序集、CLR 用户定义数据类型、CLR 存储过程、CLR 触发器）
* 触发器（包括 DDL 触发器）
* 同义词
* 架构
* 文件组
* 视图
* 函数
* 存储过程
* 分区函数 / 分区方案
* 用户
* 角色

## 使用方法

### 图形界面（Windows，需要 .NET Framework 4.8）

运行 `OpenDBDiff.exe`，在窗口顶部有两个连接面板，分别填入两个数据库的连接信息：

* **左侧「源数据库」** = 结构来源，也就是你希望目标库变成的样子（参照库）。
* **右侧「目标数据库」** = 实际会被更新的库。

点工具栏的「比较」后会读取两个库的结构并列出差异：

* 「结构」页签：差异树，用颜色标出变化 —— 绿色 = 需要新建，红色 = 会被删除，蓝色 = 定义有变更，金黄色 = 仅有空白差异，紫色 = 需要重建。可以用「显示新增项 / 显示缺失项 / 显示变更项 / 显示未变更项」过滤。
* 「同步脚本」页签：生成的 T-SQL 脚本，可以「复制脚本」或「另存为」为 `.sql` 文件。
* 「操作报告」页签：比较过程的报告。

其它常用按钮：

* 「比较数据」：对比两个库里的表数据，可以按行更新或合并。
* 「选项」：打开「比较选项」对话框。这里可以设置默认值、需要忽略的对象类型、脚本选项以及比较选项（大小写敏感性、是否忽略空白等）。点「应用」后这些设置会被保存下来，下次启动自动还原，不用每次重新勾选。

> 「更新所选」和「全部更新」按钮已隐藏：本工具**不再直接修改数据库**，生成的脚本请复制或另存为 `.sql` 后，在你自己的工具（SSMS、Azure Data Studio 等）里执行。

### 命令行

```powershell
dotnet OpenDBDiff.CLI\bin\Release\net8.0\OpenDBDiff.CLI.dll -b "<之前连接字符串>" -a "<之后连接字符串>" [-o out.sql]
```

| 参数 | 说明 |
|---|---|
| `-b` / `--before` | 必需。应用更改**之前**的数据库连接字符串（迁移前结构的那个库）。 |
| `-a` / `--after` | 必需。应用更改**之后**的数据库连接字符串（迁移后结构的那个库）。 |
| `-o` / `--outputfile` | 可选。脚本输出文件；省略该参数时脚本输出到控制台。 |

生成的脚本用于把 `--before` 指向的库迁移成 `--after` 指向的库的结构（脚本在 `--before` 库上执行）。

`net8.0` 版本的命令行工具可以在 Windows、Linux、macOS 上运行；`net48` 版本只能在 Windows 上运行。

## 从源码构建

```powershell
dotnet build -c Release
```

构建图形界面（.NET Framework 4.8）需要 .NET Framework 4.8 targeting pack。

![image](https://cloud.githubusercontent.com/assets/145854/24702579/9e657426-19ff-11e7-9722-9d2f4a54d2ed.png)
![image](https://cloud.githubusercontent.com/assets/145854/24702592/abc1b094-19ff-11e7-9e1b-d4ed581105a3.png)

图标来自 http://www.fatcow.com/free-icons，采用 Creative Commons Attribution 3.0 许可证（CC BY 3.0）。
