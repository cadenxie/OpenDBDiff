using LiteDB;
using System.Collections.Generic;

namespace OpenDBDiff.Settings
{
    /// <summary>
    /// Stores the comparison options between application sessions, so that the user
    /// does not have to select them again every time the options dialog is opened.
    /// </summary>
    internal static class OptionSettings
    {
        private const string collectionName = "options";
        private const string documentId = "comparison";

        /// <summary>
        /// Gets the option values saved in the previous session.
        /// </summary>
        /// <returns>The saved values, or an empty map when nothing was saved yet.</returns>
        public static IDictionary<string, string> Load()
        {
            try
            {
                using (var db = Project.GetDatabase())
                {
                    var document = db.GetCollection<OptionSettingsDocument>(collectionName).FindById(documentId);
                    if (document == null || document.Values == null)
                    {
                        return new Dictionary<string, string>();
                    }

                    return document.Values;
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(@"OpenDBDiff\settings.liteDb options load: {0}", ex);
                return new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// Saves the option values, replacing the ones saved before.
        /// </summary>
        /// <param name="values">The values to save.</param>
        public static void Save(IDictionary<string, string> values)
        {
            if (values == null) return;

            try
            {
                using (var db = Project.GetDatabase())
                {
                    db.GetCollection<OptionSettingsDocument>(collectionName).Upsert(new OptionSettingsDocument
                    {
                        Id = documentId,
                        Values = new Dictionary<string, string>(values)
                    });
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(@"OpenDBDiff\settings.liteDb options save: {0}", ex);
            }
        }
    }

    internal class OptionSettingsDocument
    {
        public string Id { get; set; }

        public Dictionary<string, string> Values { get; set; }
    }
}
