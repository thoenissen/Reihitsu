using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Sources for the tests of the rules that lay out the constraints of a constraint clause,
/// <see cref="RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer"/>,
/// <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer"/>, and
/// <see cref="RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer"/>. In the text of a gap, <c>~</c> stands for the
/// indentation of a line of the clause; in a clause, <c>$</c> stands for the gap
/// </summary>
internal static class ConstraintClauseSources
{
    #region Constants

    /// <summary>
    /// A document with every kind of declaration that can own a constraint clause, laid out as the formatter lays it out.
    /// <c>@</c> stands for the clause
    /// </summary>
    private const string Owners = """
                                  using System;

                                  class A<T>
                                      @
                                  {
                                      public int X;
                                  }

                                  struct S<T>
                                      @
                                  {
                                      public int X;
                                  }

                                  interface I<T>
                                      @
                                  {
                                      int X { get; }
                                  }

                                  record class Q<T>(T X)
                                      @;

                                  record struct R<T>(T X)
                                      @;

                                  union U<T>(T, string)
                                      @;

                                  delegate void D<T>()
                                      @;

                                  static class E
                                  {
                                      extension<T>(T value)
                                          @
                                      {
                                          public int X => 1;
                                      }

                                      static void M<T>()
                                          @
                                      {
                                          void L<TInner>()
                                              where TInner : class
                                          {
                                              void N<T>()
                                                  @
                                              {
                                              }
                                          }
                                      }
                                  }
                                  """;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// A comment behind the token in front of the gap, with a line break behind it
    /// </summary>
    internal static IReadOnlyList<(string Name, string Text, string FixedText)> BehindTheTokenInFront { get; } = [
                                                                                                                     ("Line comment", " // c\n~", " // c\n~"),
                                                                                                                     ("Single-line documentation comment", " /// c\n~", " /// c\n~"),
                                                                                                                     ("Block comment", " /* c */\n~", " /* c */\n~"),
                                                                                                                     ("Delimited documentation comment", " /** c */\n~", " /** c */\n~")
                                                                                                                 ];

    /// <summary>
    /// A comment on a line of its own, which gets a blank line above it
    /// </summary>
    internal static IReadOnlyList<(string Name, string Text, string FixedText)> OnTheirOwnLine { get; } = [
                                                                                                              ("Line comment on its own line", "\n~// c\n~", "\n\n~// c\n~"),
                                                                                                              ("Single-line documentation comment on its own line", "\n~/// c\n~", "\n\n~/// c\n~"),
                                                                                                              ("Block comment on its own line", "\n~/* c */\n~", "\n\n~/* c */\n~"),
                                                                                                              ("Delimited documentation comment on its own line", "\n~/** c */\n~", "\n\n~/** c */\n~")
                                                                                                          ];

    /// <summary>
    /// A comment that starts the line of the token behind the gap
    /// </summary>
    internal static IReadOnlyList<(string Name, string Text, string FixedText)> InFrontOfTheNextToken { get; } = [
                                                                                                                     ("Block comment in front of the next token", "\n~/* c */ ", "\n~/* c */ "),
                                                                                                                     ("Delimited documentation comment in front of the next token", "\n~/** c */ ", "\n~/** c */ ")
                                                                                                                 ];

    /// <summary>
    /// A comment on one line with the tokens on both sides of the gap
    /// </summary>
    internal static IReadOnlyList<(string Name, string Text, string FixedText)> OnOneLine { get; } = [
                                                                                                         ("Block comment on one line with both tokens", " /* c */ ", " /* c */ "),
                                                                                                         ("Delimited documentation comment on one line with both tokens", " /** c */ ", " /** c */ ")
                                                                                                     ];

    /// <summary>
    /// A directive, with and without disabled text
    /// </summary>
    internal static IReadOnlyList<(string Name, string Text, string FixedText)> Directives { get; } = [
                                                                                                          ("Pragma directive", "\n#pragma warning disable CS0168\n~", "\n#pragma warning disable CS0168\n~"),
                                                                                                          ("Conditional directives without disabled text", "\n#if !X\n#endif\n~", "\n#if !X\n#endif\n~"),
                                                                                                          ("Disabled text", "\n#if X\n     IFormattable,\n#endif\n~", "\n#if X\n     IFormattable,\n#endif\n~")
                                                                                                      ];

    /// <summary>
    /// A region, which the formatter refuses inside a member
    /// </summary>
    internal static IReadOnlyList<(string Name, string Text, string FixedText)> Regions { get; } = [
                                                                                                       ("Region directives", "\n#region r\n#endregion\n~", null)
                                                                                                   ];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates a document with a method that has the given constraint clause, whose keyword stands in column 8, and with nullable reference types turned on
    /// </summary>
    /// <param name="clause">The constraint clause, with its later lines as they stand in the document</param>
    /// <returns>The source</returns>
    internal static string CreateClauseSource(string clause)
    {
        return $"#nullable enable\nusing System;\nusing System.Collections.Generic;\n\nclass C\n{{\n    void M<T>()\n        {clause}\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Creates a document with every kind of declaration that can own a constraint clause, each with the given clause
    /// </summary>
    /// <param name="clause">The constraint clause, with its later lines indented from the column of its keyword</param>
    /// <returns>The source</returns>
    internal static string CreateOwnersSource(string clause)
    {
        var lines = Owners.ReplaceLineEndings("\n")
                          .Split('\n')
                          .Select(line => line.Replace("@", clause.Replace("\n", "\n" + new string(' ', Math.Max(0, line.IndexOf('@'))))));

        return string.Join("\n", lines);
    }

    /// <summary>
    /// Writes comments and directives into a gap of a clause
    /// </summary>
    /// <param name="position">The name of the gap</param>
    /// <param name="clause">The constraint clause</param>
    /// <param name="groups">The comments and directives</param>
    /// <returns>A data row with the clause for every comment and directive</returns>
    internal static IEnumerable<TestDataRow<string>> InsertTrivia(string position,
                                                                  string clause,
                                                                  params IReadOnlyList<(string Name, string Text, string FixedText)>[] groups)
    {
        return groups.SelectMany(static group => group)
                     .Select(trivia => new TestDataRow<string>(Insert(clause, trivia.Text, 12))
                                       {
                                           DisplayName = $"{position}: {trivia.Name}"
                                       });
    }

    /// <summary>
    /// Writes comments and directives that keep their line into a gap between two parts of a clause and into its fixed text
    /// </summary>
    /// <param name="position">The name of the gap</param>
    /// <param name="clause">The constraint clause</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <param name="fixedColumn">The column of the line behind the gap after the fix</param>
    /// <param name="groups">The comments and directives</param>
    /// <returns>A data row with both clauses for every comment and directive</returns>
    internal static IEnumerable<TestDataRow<(string Clause, string FixedClause)>> InsertKeptTrivia(string position,
                                                                                                   string clause,
                                                                                                   string fixedClause,
                                                                                                   int fixedColumn,
                                                                                                   params IReadOnlyList<(string Name, string Text, string FixedText)>[] groups)
    {
        return groups.SelectMany(static group => group)
                     .Select(trivia => new TestDataRow<(string Clause, string FixedClause)>((Insert(clause, trivia.Text, 12), Insert(fixedClause, trivia.FixedText, fixedColumn)))
                                       {
                                           DisplayName = $"{position}: {trivia.Name}"
                                       });
    }

    /// <summary>
    /// Writes comments and directives that keep their line into a gap inside a constraint and into its fixed text. The
    /// constraint keeps its code, so a comment on a line of its own gets no blank line above it
    /// </summary>
    /// <param name="position">The name of the gap</param>
    /// <param name="clause">The constraint clause</param>
    /// <param name="column">The column of the line behind the gap</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <param name="fixedColumn">The column of the line behind the gap after the fix</param>
    /// <param name="groups">The comments and directives</param>
    /// <returns>A data row with both clauses for every comment and directive</returns>
    internal static IEnumerable<TestDataRow<(string Clause, string FixedClause)>> InsertTriviaInsideAConstraint(string position,
                                                                                                                string clause,
                                                                                                                int column,
                                                                                                                string fixedClause,
                                                                                                                int fixedColumn,
                                                                                                                params IReadOnlyList<(string Name, string Text, string FixedText)>[] groups)
    {
        return groups.SelectMany(static group => group)
                     .Select(trivia => new TestDataRow<(string Clause, string FixedClause)>((Insert(clause, trivia.Text, column), Insert(fixedClause, trivia.Text, fixedColumn)))
                                       {
                                           DisplayName = $"{position}: {trivia.Name}"
                                       });
    }

    /// <summary>
    /// Writes the text of a gap into a clause
    /// </summary>
    /// <param name="clause">The constraint clause</param>
    /// <param name="text">The text of the gap</param>
    /// <param name="column">The column of a line of the gap</param>
    /// <returns>The constraint clause</returns>
    private static string Insert(string clause, string text, int column)
    {
        return clause.Replace("$", text.Replace("~", new string(' ', column)));
    }

    #endregion // Methods
}