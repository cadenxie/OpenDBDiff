using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.SqlServer.Schema.Options;
using System.Collections.Generic;

namespace OpenDBDiff.Tests.Options.Tests
{
    [TestClass]
    public class SqlOptionTests
    {
        [TestMethod]
        public void GetValues_SetValues_KeepsEveryValue()
        {
            var original = new SqlOption();
            original.Defaults.DefaultIntegerValue = "42";
            original.Defaults.DefaultBlobValue = "0xABCD";
            original.Defaults.UseDefaultValueIfExists = false;
            original.Ignore.FilterTable = false;
            original.Ignore.FilterIndex = false;
            original.Ignore.FilterSynonyms = true;
            original.Script.AlterObjectOnSchemaBinding = false;
            original.Comparison.CaseSensityType = SqlOptionComparison.CaseSensityOptions.CaseSensity;
            original.Comparison.CaseSensityInCode = SqlOptionComparison.CaseSensityOptions.CaseSensity;
            original.Comparison.IgnoreWhiteSpacesInCode = true;
            original.Comparison.ReloadComparisonOnUpdate = true;
            original.Filters.Items.Add(new SqlOptionFilterItem(ObjectType.Table, "my_table"));

            var restored = new SqlOption();
            restored.SetValues(original.GetValues());

            Assert.AreEqual("42", restored.Defaults.DefaultIntegerValue);
            Assert.AreEqual("0xABCD", restored.Defaults.DefaultBlobValue);
            Assert.IsFalse(restored.Defaults.UseDefaultValueIfExists);
            Assert.IsFalse(restored.Ignore.FilterTable);
            Assert.IsFalse(restored.Ignore.FilterIndex);
            Assert.IsTrue(restored.Ignore.FilterSynonyms);
            Assert.IsFalse(restored.Script.AlterObjectOnSchemaBinding);
            Assert.AreEqual(SqlOptionComparison.CaseSensityOptions.CaseSensity, restored.Comparison.CaseSensityType);
            Assert.AreEqual(SqlOptionComparison.CaseSensityOptions.CaseSensity, restored.Comparison.CaseSensityInCode);
            Assert.IsTrue(restored.Comparison.IgnoreWhiteSpacesInCode);
            Assert.IsTrue(restored.Comparison.ReloadComparisonOnUpdate);
            Assert.AreEqual(original.Filters.Items.Count, restored.Filters.Items.Count);
        }

        [TestMethod]
        public void SetValues_KeepsTheValuesThatWereNotSaved()
        {
            var option = new SqlOption();
            option.Ignore.FilterTable = false;

            option.SetValues(new Dictionary<string, string> { { "Ignore.FilterIndex", "False" } });

            Assert.IsFalse(option.Ignore.FilterTable);
            Assert.IsFalse(option.Ignore.FilterIndex);
            Assert.AreEqual(23, option.Filters.Items.Count);
        }

        [TestMethod]
        public void GetValues_SetValues_KeepsTheFiltersThatShareThePattern()
        {
            var original = new SqlOption();
            original.Filters.Items.Add(new SqlOptionFilterItem(ObjectType.Table, "shared"));
            original.Filters.Items.Add(new SqlOptionFilterItem(ObjectType.View, "shared"));

            var restored = new SqlOption();
            restored.SetValues(original.GetValues());

            Assert.AreEqual(original.Filters.Items.Count, restored.Filters.Items.Count);
            Assert.AreEqual(ObjectType.Table, restored.Filters.Items[original.Filters.Items.Count - 2].ObjectType);
            Assert.AreEqual("shared", restored.Filters.Items[original.Filters.Items.Count - 2].FilterPattern);
            Assert.AreEqual(ObjectType.View, restored.Filters.Items[original.Filters.Items.Count - 1].ObjectType);
            Assert.AreEqual("shared", restored.Filters.Items[original.Filters.Items.Count - 1].FilterPattern);
        }

        [TestMethod]
        public void CopyConstructor_KeepsTheFiltersThatShareThePattern()
        {
            var original = new SqlOption();
            original.Filters.Items.Add(new SqlOptionFilterItem(ObjectType.Table, "shared"));
            original.Filters.Items.Add(new SqlOptionFilterItem(ObjectType.View, "shared"));

            var copy = new SqlOption(original);

            Assert.AreEqual(original.Filters.Items.Count, copy.Filters.Items.Count);
            Assert.AreEqual(ObjectType.Table, copy.Filters.Items[copy.Filters.Items.Count - 2].ObjectType);
            Assert.AreEqual(ObjectType.View, copy.Filters.Items[copy.Filters.Items.Count - 1].ObjectType);
        }
    }
}
