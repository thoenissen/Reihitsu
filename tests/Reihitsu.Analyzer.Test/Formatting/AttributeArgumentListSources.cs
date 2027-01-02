using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Sources for the tests of the rules that lay out the arguments of an attribute,
/// <see cref="RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer"/> and
/// <see cref="RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer"/>
/// </summary>
internal static class AttributeArgumentListSources
{
    #region Constants

    /// <summary>
    /// The attribute the sources use
    /// </summary>
    private const string AttributeDeclaration = """
                                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                                class A(params object[] values) : Attribute
                                                {
                                                    public int P { get; set; }

                                                    public int Q { get; set; }
                                                }
                                                """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The gaps with every kind of comment and directive, next to the tokens around it and on lines of its own
    /// </summary>
    private static readonly (string Name, string Text)[] _gaps = [
                                                                     ("Block comment", " /* c */ "),
                                                                     ("Delimited documentation comment", " /** c */ "),
                                                                     ("Block comment on a line of its own", "\n        /* c */\n        "),
                                                                     ("Block comment in front of the token", "\n        /* c */ "),
                                                                     ("Delimited documentation comment on a line of its own", "\n        /** c */\n        "),
                                                                     ("Line comment", " // c\n        "),
                                                                     ("Line comment on a line of its own", "\n        // c\n        "),
                                                                     ("Single-line documentation comment", " /// c\n        "),
                                                                     ("Single-line documentation comment on a line of its own", "\n        /// c\n        "),
                                                                     ("Line break behind a comment that spans lines", " /* a\n b */\n        "),
                                                                     ("Pragma directive", "\n#pragma warning disable CS0168\n        "),
                                                                     ("Region directives", "\n#region r\n#endregion\n        "),
                                                                     ("Disabled text", "\n#if X\n        9,\n#endif\n        "),
                                                                     ("Conditional directives without disabled text", "\n#if !X\n#endif\n        ")
                                                                 ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Adds the declaration of the attribute <c>A</c> behind the given code
    /// </summary>
    /// <param name="source">Code that uses the attribute, without a final line break</param>
    /// <returns>The source</returns>
    internal static string WithAttributeDeclaration(string source)
    {
        return $"{source}\n\n{AttributeDeclaration}";
    }

    /// <summary>
    /// Creates a source with a method that has the attribute <c>A</c>, whose opening parenthesis stands in column 6 when the
    /// list starts with it
    /// </summary>
    /// <param name="list">The text behind the name of the attribute, through the closing parenthesis</param>
    /// <returns>The source</returns>
    internal static string CreateListSource(string list)
    {
        return WithAttributeDeclaration($"using System;\n\nclass C\n{{\n    [A{list}]\n    void M()\n    {{\n    }}\n}}");
    }

    /// <summary>
    /// Writes every kind of comment and directive into each of the given argument lists
    /// </summary>
    /// <param name="lists">The name of the gap and the argument list, in which <c>$</c> stands for the gap</param>
    /// <returns>A data row with the argument list for every gap and every kind of comment and directive</returns>
    internal static IEnumerable<TestDataRow<string>> InsertIntoGaps(params (string Position, string List)[] lists)
    {
        return lists.SelectMany(static list => _gaps,
                                static (list, gap) => new TestDataRow<string>(list.List.Replace("$", gap.Text))
                                                      {
                                                          DisplayName = $"{list.Position}: {gap.Name}"
                                                      });
    }

    #endregion // Methods
}