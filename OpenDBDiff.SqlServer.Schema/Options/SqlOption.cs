using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.Abstractions.Schema.Model;
using System;
using System.Collections.Generic;

namespace OpenDBDiff.SqlServer.Schema.Options
{
    public class SqlOption : IOption
    {
        private const string DefaultsPrefix = "Defaults.";
        private const string IgnorePrefix = "Ignore.";
        private const string ScriptPrefix = "Script.";
        private const string ComparisonPrefix = "Comparison.";
        private const string FiltersPrefix = "Filters.";

        public SqlOption()
        {
            Defaults = new SqlOptionDefault();
            Ignore = new SqlOptionIgnore(true);
            Script = new SqlOptionScript();
            Filters = new SqlOptionFilter();
            Comparison = new SqlOptionComparison();
        }

        public SqlOption(Boolean defaultFilter)
        {
            Defaults = new SqlOptionDefault();
            Ignore = new SqlOptionIgnore(defaultFilter);
            Script = new SqlOptionScript();
            Filters = new SqlOptionFilter();
            Comparison = new SqlOptionComparison();
        }

        public SqlOption(IOption option)
        {
            Defaults = new SqlOptionDefault(option.Defaults);
            Ignore = new SqlOptionIgnore(option.Ignore);
            Script = new SqlOptionScript(option.Script);
            // The generic copy loses the entries that share the same filter pattern
            // but have a different object type, so the concrete copy is preferred.
            var sqlFilters = option.Filters as SqlOptionFilter;
            Filters = sqlFilters != null ? new SqlOptionFilter(sqlFilters) : new SqlOptionFilter(option.Filters);
            Comparison = new SqlOptionComparison(option.Comparison);
        }

        public SqlOptionComparison Comparison { get; set; }

        public SqlOptionFilter Filters { get; set; }

        /// <summary>
        /// Gets or sets the option filter.
        /// </summary>
        /// <value>The option filter.</value>
        public SqlOptionIgnore Ignore { get; set; }

        /// <summary>
        /// Gets or sets the option default.
        /// </summary>
        /// <value>The option default.</value>
        public SqlOptionDefault Defaults { get; set; }

        public SqlOptionScript Script { get; set; }

        IOptionFilter IOption.Filters { get { return Filters; } }
        IOptionsContainer<string> IOption.Defaults { get { return Defaults; } }
        IOptionsContainer<bool> IOption.Ignore { get { return Ignore; } }

        IOptionsContainer<bool> IOption.Script { get { return Script; } }

        IOptionComparison IOption.Comparison { get { return Comparison; } }

        public string Serialize()
        {
            return this.ToString();
        }

        public IDictionary<string, string> GetValues()
        {
            Dictionary<string, string> values = new Dictionary<string, string>();

            foreach (var pair in Defaults.GetOptions())
            {
                values.Add(DefaultsPrefix + pair.Key, pair.Value);
            }

            foreach (var pair in Ignore.GetOptions())
            {
                values.Add(IgnorePrefix + pair.Key, pair.Value.ToString());
            }

            foreach (var pair in Script.GetOptions())
            {
                values.Add(ScriptPrefix + pair.Key, pair.Value.ToString());
            }

            foreach (var pair in Comparison.GetOptions())
            {
                values.Add(ComparisonPrefix + pair.Key, pair.Value);
            }

            // The filter patterns are not unique, so the index is part of the key to
            // keep every filter item.
            for (int i = 0; i < Filters.Items.Count; i++)
            {
                var item = Filters.Items[i];
                values.Add(FiltersPrefix + i + "." + item.ObjectType.ToString(), item.FilterPattern);
            }

            return values;
        }

        public void SetValues(IDictionary<string, string> values)
        {
            if (values == null) return;

            var defaults = GetSection(values, DefaultsPrefix);
            Defaults.DefaultIntegerValue = GetValue(defaults, "defaultIntegerValue", Defaults.DefaultIntegerValue);
            Defaults.DefaultRealValue = GetValue(defaults, "defaultRealValue", Defaults.DefaultRealValue);
            Defaults.DefaultTextValue = GetValue(defaults, "defaultTextValue", Defaults.DefaultTextValue);
            Defaults.DefaultDateValue = GetValue(defaults, "defaultDateValue", Defaults.DefaultDateValue);
            Defaults.DefaultVariantValue = GetValue(defaults, "defaultVariantValue", Defaults.DefaultVariantValue);
            Defaults.DefaultNTextValue = GetValue(defaults, "defaultNTextValue", Defaults.DefaultNTextValue);
            Defaults.DefaultBlobValue = GetValue(defaults, "defaultBlobValue", Defaults.DefaultBlobValue);
            Defaults.DefaultUniqueValue = GetValue(defaults, "defaultUniqueValue", Defaults.DefaultUniqueValue);
            Defaults.UseDefaultValueIfExists = GetValue(defaults, "useDefaultValueIfExists", Defaults.UseDefaultValueIfExists);
            Defaults.DefaultTime = GetValue(defaults, "defaultTime", Defaults.DefaultTime);
            Defaults.DefaultXml = GetValue(defaults, "defaultXml", Defaults.DefaultXml);

            var ignore = GetSection(values, IgnorePrefix);
            Ignore.FilterPartitionFunction = GetValue(ignore, "FilterPartitionFunction", Ignore.FilterPartitionFunction);
            Ignore.FilterPartitionScheme = GetValue(ignore, "FilterPartitionScheme", Ignore.FilterPartitionScheme);
            Ignore.FilterIndexFilter = GetValue(ignore, "FilterIndexFilter", Ignore.FilterIndexFilter);
            Ignore.FilterIndex = GetValue(ignore, "FilterIndex", Ignore.FilterIndex);
            Ignore.FilterConstraintPK = GetValue(ignore, "FilterConstraintPK", Ignore.FilterConstraintPK);
            Ignore.FilterConstraintFK = GetValue(ignore, "FilterConstraintFK", Ignore.FilterConstraintFK);
            Ignore.FilterConstraintUK = GetValue(ignore, "FilterConstraintUK", Ignore.FilterConstraintUK);
            Ignore.FilterConstraintCheck = GetValue(ignore, "FilterConstraintCheck", Ignore.FilterConstraintCheck);
            Ignore.FilterIndexFillFactor = GetValue(ignore, "FilterIndexFillFactor", Ignore.FilterIndexFillFactor);
            Ignore.FilterIndexIncludeColumns = GetValue(ignore, "FilterIndexIncludeColumns", Ignore.FilterIndexIncludeColumns);
            Ignore.FilterIndexRowLock = GetValue(ignore, "FilterIndexRowLock", Ignore.FilterIndexRowLock);
            Ignore.FilterColumnOrder = GetValue(ignore, "FilterColumnOrder", Ignore.FilterColumnOrder);
            Ignore.FilterColumnIdentity = GetValue(ignore, "FilterColumnIdentity", Ignore.FilterColumnIdentity);
            Ignore.FilterColumnCollation = GetValue(ignore, "FilterColumnCollation", Ignore.FilterColumnCollation);
            Ignore.FilterNotForReplication = GetValue(ignore, "FilterNotForReplication", Ignore.FilterNotForReplication);
            Ignore.FilterUsers = GetValue(ignore, "FilterUsers", Ignore.FilterUsers);
            Ignore.FilterRoles = GetValue(ignore, "FilterRoles", Ignore.FilterRoles);
            Ignore.FilterCLRFunction = GetValue(ignore, "FilterCLRFunction", Ignore.FilterCLRFunction);
            Ignore.FilterCLRTrigger = GetValue(ignore, "FilterCLRTrigger", Ignore.FilterCLRTrigger);
            Ignore.FilterCLRUDT = GetValue(ignore, "FilterCLRUDT", Ignore.FilterCLRUDT);
            Ignore.FilterCLRStoredProcedure = GetValue(ignore, "FilterCLRStoredProcedure", Ignore.FilterCLRStoredProcedure);
            Ignore.FilterFullText = GetValue(ignore, "FilterFullText", Ignore.FilterFullText);
            Ignore.FilterFullTextPath = GetValue(ignore, "FilterFullTextPath", Ignore.FilterFullTextPath);
            Ignore.FilterTableLockEscalation = GetValue(ignore, "FilterTableLockEscalation", Ignore.FilterTableLockEscalation);
            Ignore.FilterTableChangeTracking = GetValue(ignore, "FilterTableChangeTracking", Ignore.FilterTableChangeTracking);
            Ignore.FilterConstraint = GetValue(ignore, "FilterConstraint", Ignore.FilterConstraint);
            Ignore.FilterFunction = GetValue(ignore, "FilterFunction", Ignore.FilterFunction);
            Ignore.FilterStoredProcedure = GetValue(ignore, "FilterStoredProcedure", Ignore.FilterStoredProcedure);
            Ignore.FilterView = GetValue(ignore, "FilterView", Ignore.FilterView);
            Ignore.FilterTable = GetValue(ignore, "FilterTable", Ignore.FilterTable);
            Ignore.FilterTableOption = GetValue(ignore, "FilterTableOption", Ignore.FilterTableOption);
            Ignore.FilterUserDataType = GetValue(ignore, "FilterUserDataType", Ignore.FilterUserDataType);
            Ignore.FilterTrigger = GetValue(ignore, "FilterTrigger", Ignore.FilterTrigger);
            Ignore.FilterSchema = GetValue(ignore, "FilterSchema", Ignore.FilterSchema);
            Ignore.FilterXMLSchema = GetValue(ignore, "FilterXMLSchema", Ignore.FilterXMLSchema);
            Ignore.FilterTableFileGroup = GetValue(ignore, "FilterTableFileGroup", Ignore.FilterTableFileGroup);
            Ignore.FilterExtendedProperties = GetValue(ignore, "FilterExtendedProperties", Ignore.FilterExtendedProperties);
            Ignore.FilterDDLTriggers = GetValue(ignore, "FilterDDLTriggers", Ignore.FilterDDLTriggers);
            Ignore.FilterSynonyms = GetValue(ignore, "FilterSynonyms", Ignore.FilterSynonyms);
            Ignore.FilterRules = GetValue(ignore, "FilterRules", Ignore.FilterRules);
            Ignore.FilterAssemblies = GetValue(ignore, "FilterAssemblies", Ignore.FilterAssemblies);

            var script = GetSection(values, ScriptPrefix);
            Script.AlterObjectOnSchemaBinding = GetValue(script, "AlterObjectOnSchemaBinding", Script.AlterObjectOnSchemaBinding);

            var comparison = GetSection(values, ComparisonPrefix);
            Comparison.IgnoreWhiteSpacesInCode = GetValue(comparison, "IgnoreWhiteSpacesInCode", Comparison.IgnoreWhiteSpacesInCode);
            Comparison.ReloadComparisonOnUpdate = GetValue(comparison, "ReloadComparisonOnUpdate", Comparison.ReloadComparisonOnUpdate);
            Comparison.CaseSensityInCode = GetValue(comparison, "CaseSensityInCode", Comparison.CaseSensityInCode);
            Comparison.CaseSensityType = GetValue(comparison, "CaseSensityType", Comparison.CaseSensityType);

            ApplyFilters(values);
        }

        private void ApplyFilters(IDictionary<string, string> values)
        {
            if (Filters == null) return;

            List<SqlOptionFilterItem> items = new List<SqlOptionFilterItem>();
            foreach (var pair in values)
            {
                if (pair.Key == null || !pair.Key.StartsWith(FiltersPrefix, StringComparison.Ordinal)) continue;

                // The key is the index and the object type name, the value is the pattern.
                var remainder = pair.Key.Substring(FiltersPrefix.Length);
                var separator = remainder.IndexOf('.');
                if (separator < 0) continue;

                ObjectType objectType;
                if (!Enum.TryParse(remainder.Substring(separator + 1), true, out objectType)) continue;

                items.Add(new SqlOptionFilterItem(objectType, pair.Value));
            }

            if (items.Count == 0) return;

            Filters.Items.Clear();
            foreach (var item in items)
            {
                Filters.Items.Add(item);
            }
        }

        private static IDictionary<string, string> GetSection(IDictionary<string, string> values, string prefix)
        {
            Dictionary<string, string> section = new Dictionary<string, string>();
            foreach (var pair in values)
            {
                if (pair.Key != null && pair.Key.StartsWith(prefix, StringComparison.Ordinal))
                {
                    section[pair.Key.Substring(prefix.Length)] = pair.Value;
                }
            }
            return section;
        }

        private static string GetValue(IDictionary<string, string> section, string key, string fallback)
        {
            string value;
            if (!section.TryGetValue(key, out value)) return fallback;
            return value ?? fallback;
        }

        private static bool GetValue(IDictionary<string, string> section, string key, bool fallback)
        {
            string value;
            if (!section.TryGetValue(key, out value)) return fallback;
            bool result;
            return bool.TryParse(value, out result) ? result : fallback;
        }

        private static SqlOptionComparison.CaseSensityOptions GetValue(IDictionary<string, string> section, string key, SqlOptionComparison.CaseSensityOptions fallback)
        {
            string value;
            if (!section.TryGetValue(key, out value)) return fallback;
            SqlOptionComparison.CaseSensityOptions result;
            return Enum.TryParse(value, true, out result) ? result : fallback;
        }
    }
}
