using System.Text;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Builds a fixture nested so deeply that parsing it can need more stack than a small thread stack provides
/// </summary>
internal static class DeeplyNestedFixture
{
    #region Methods

    /// <summary>
    /// Builds the fixture: a method body that declares a <see langword="dynamic"/> local and nests that many parenthesized
    /// additions, each invoked with one argument, around it
    /// </summary>
    /// <param name="nesting">Number of nested parenthesized invocations</param>
    /// <returns>The fixture source</returns>
    internal static string CreateSource(int nesting)
    {
        var builder = new StringBuilder();

        builder.Append("class C\n{\n    void M()\n    {\n        dynamic a = 0;\n        var s = ");
        builder.Append('(', nesting);
        builder.Append('a');

        for (var index = 0; index < nesting; index++)
        {
            builder.Append(" + 1)(0)");
        }

        builder.Append(";\n    }\n}\n");

        return builder.ToString();
    }

    #endregion // Methods
}