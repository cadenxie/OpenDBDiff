using System.Collections.Generic;

namespace OpenDBDiff.Abstractions.Schema.Model
{
    public interface IOption
    {
        IOptionFilter Filters { get; }
        IOptionsContainer<string> Defaults { get; }
        IOptionsContainer<bool> Ignore { get; }
        IOptionsContainer<bool> Script { get; }
        IOptionComparison Comparison { get; }

        string Serialize();

        /// <summary>
        /// Gets the option values as a flat map of strings, so that they can be
        /// persisted between application sessions.
        /// </summary>
        /// <returns>A map whose keys are prefixed with the section they belong to.</returns>
        IDictionary<string, string> GetValues();

        /// <summary>
        /// Applies option values previously obtained from <see cref="GetValues"/>.
        /// The values that are not present in the map are left unchanged.
        /// </summary>
        /// <param name="values">The values to apply.</param>
        void SetValues(IDictionary<string, string> values);
    }
    public interface IOptionsContainer<T>
    {
        System.Collections.Generic.IDictionary<string, T> GetOptions();
    }

    public interface IOptionComparison : IOptionsContainer<string>
    {
        bool ReloadComparisonOnUpdate { get; set; }
    }
}
