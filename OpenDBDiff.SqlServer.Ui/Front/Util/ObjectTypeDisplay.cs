using OpenDBDiff.Abstractions.Schema;
using System.Collections.Generic;

namespace OpenDBDiff.SqlServer.Ui.Util
{
    /// <summary>
    /// Localized (Chinese) display names for the schema object types.
    /// The enum member names are never localized because they are persisted
    /// in the project settings (see SqlOptionFilter.GetOptions), so the display
    /// name must always be resolved through this class.
    /// </summary>
    internal static class ObjectTypeDisplay
    {
        private static readonly IDictionary<ObjectType, string> names = new Dictionary<ObjectType, string>
        {
            { ObjectType.None, "无" },
            { ObjectType.Table, "表" },
            { ObjectType.Column, "列" },
            { ObjectType.Trigger, "触发器" },
            { ObjectType.Constraint, "约束" },
            { ObjectType.ConstraintColumn, "约束列" },
            { ObjectType.Index, "索引" },
            { ObjectType.IndexColumn, "索引列" },
            { ObjectType.UserDataType, "用户数据类型" },
            { ObjectType.XMLSchema, "XML 架构" },
            { ObjectType.View, "视图" },
            { ObjectType.Function, "函数" },
            { ObjectType.StoredProcedure, "存储过程" },
            { ObjectType.TableOption, "表选项" },
            { ObjectType.Database, "数据库" },
            { ObjectType.Schema, "架构" },
            { ObjectType.FileGroup, "文件组" },
            { ObjectType.File, "文件" },
            { ObjectType.Default, "默认值" },
            { ObjectType.Rule, "规则" },
            { ObjectType.Synonym, "同义词" },
            { ObjectType.Assembly, "程序集" },
            { ObjectType.User, "用户" },
            { ObjectType.Role, "角色" },
            { ObjectType.FullText, "全文" },
            { ObjectType.AssemblyFile, "程序集文件" },
            { ObjectType.CLRStoredProcedure, "CLR 存储过程" },
            { ObjectType.CLRTrigger, "CLR 触发器" },
            { ObjectType.CLRFunction, "CLR 函数" },
            { ObjectType.ExtendedProperty, "扩展属性" },
            { ObjectType.Partition, "分区" },
            { ObjectType.PartitionFunction, "分区函数" },
            { ObjectType.PartitionScheme, "分区方案" },
            { ObjectType.TableType, "表类型" },
            { ObjectType.FullTextIndex, "全文索引" }
        };

        /// <summary>
        /// Gets the localized name of the object type.
        /// </summary>
        /// <param name="objectType">The object type.</param>
        /// <returns>The localized name, or the enum member name when it is not translated.</returns>
        public static string GetDescription(ObjectType objectType)
        {
            string result;
            if (names.TryGetValue(objectType, out result))
            {
                return result;
            }

            return objectType.ToString();
        }
    }
}
