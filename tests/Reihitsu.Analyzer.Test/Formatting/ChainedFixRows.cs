using System.Collections.Generic;
using System.Linq;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// The rows of the tests that apply the single fixes of three chained elements in every order
/// </summary>
internal static class ChainedFixRows
{
    #region Methods

    /// <summary>
    /// Gets every order of three elements, each under LF and CRLF
    /// </summary>
    /// <param name="names">The names of the three elements, one character each, in document order</param>
    /// <returns>The rows</returns>
    public static IEnumerable<object[]> OrdersAndLineEndings(string names)
    {
        foreach (var first in names)
        {
            foreach (var second in names.Where(name => name != first))
            {
                var third = names.Single(name => name != first && name != second);
                var order = $"{first}{second}{third}";

                yield return [order, "\n"];
                yield return [order, "\r\n"];
            }
        }
    }

    #endregion // Methods
}
