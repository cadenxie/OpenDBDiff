using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.Abstractions.Schema.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenDBDiff.SqlServer.Schema.Options
{
    public class SqlOptionFilter : IOptionFilter
    {
        public SqlOptionFilter()
        {
            Items = new List<SqlOptionFilterItem>
            {
                new SqlOptionFilterItem(ObjectType.Table, "dbo.dtproperties"),
                new SqlOptionFilterItem(ObjectType.Assembly, "Microsoft.SqlServer.Types"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_accessadmin"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_backupoperator"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_datareader"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_datawriter"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_ddladmin"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_denydatareader"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_denydatawriter"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_owner"),
                new SqlOptionFilterItem(ObjectType.Schema, "db_securityadmin"),
                //new SqlOptionFilterItem(ObjectType.Schema, "dbo"),
                new SqlOptionFilterItem(ObjectType.Schema, "guest"),
                new SqlOptionFilterItem(ObjectType.Schema, "INFORMATION_SCHEMA"),
                new SqlOptionFilterItem(ObjectType.Schema, "sys"),
                new SqlOptionFilterItem(ObjectType.Table, "sysdiagrams"),
                new SqlOptionFilterItem(ObjectType.Function, "fn_diagramobjects"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_alterdiagram"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_creatediagram"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_dropdiagram"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_helpdiagramdefinition"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_helpdiagrams"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_renamediagram"),
                new SqlOptionFilterItem(ObjectType.StoredProcedure, "sp_upgraddiagrams"),
            };
        }

        public SqlOptionFilter(IOptionFilter optionFilter)
        {
            Items = new List<SqlOptionFilterItem>();
            var options = optionFilter.GetOptions();
            foreach (var pair in options)
            {
                Items.Add(
                    new SqlOptionFilterItem(
                        objectType: (ObjectType)Enum.Parse(typeof(ObjectType), pair.Value, true),
                        filterPattern: pair.Key
                    )
                );
            }
        }

        /// <summary>
        /// Copies the filter items without losing the entries that share the same
        /// filter pattern but have a different object type.
        /// </summary>
        /// <param name="optionFilter">The filter to copy.</param>
        public SqlOptionFilter(SqlOptionFilter optionFilter)
        {
            Items = new List<SqlOptionFilterItem>();
            foreach (var item in optionFilter.Items)
            {
                Items.Add(new SqlOptionFilterItem(item.ObjectType, item.FilterPattern));
            }
        }

        public IList<SqlOptionFilterItem> Items { get; private set; }

        public IDictionary<string, string> GetOptions()
        {
            Dictionary<string, string> values = new Dictionary<string, string>();
            for (int i = 0; i < Items.Count; i++)
            {
                // The same pattern can be used with more than one object type, so the
                // entry is replaced instead of added to avoid a duplicate key exception.
                values[Items[i].FilterPattern] = Items[i].ObjectType.ToString();
            }
            return values;
        }

        public bool IsItemIncluded(ISchemaBase item)
        {
            return !Items.Any(i => i.IsMatch(item));
        }
    }
}
