using System;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Source shared by the tests of the rules that split an attribute list with several attributes: lists on statements, which
/// parse without a syntax error, do not compile, and reach a rule by their target specifier alone
/// </summary>
internal static class StatementAttributeListSources
{
    #region Constants

    /// <summary>
    /// Lists with one specifier on statements of several kinds: on a line of their own, on the statement's line, behind a list
    /// that needs no split, and in a nested block. <c>TARGET</c> stands for the specifier
    /// </summary>
    private const string Reported = """
                                    class C
                                    {
                                        int M(bool b)
                                        {
                                            {|RULE:[TARGET: A, B]|}
                                            int x = 1;

                                            {|RULE:[TARGET: A, B]|} int y = 2;

                                            [TARGET: A]
                                            {|RULE:[TARGET: B, D, E]|}
                                            M(b);

                                            {|RULE:[TARGET: A, B]|}
                                            if (b)
                                            {
                                                {|RULE:[TARGET: A, B]|}
                                                x++;
                                            }

                                            {|RULE:[TARGET: A, B]|}
                                            {
                                                y++;
                                            }

                                            {|RULE:[TARGET: A, B]|}
                                            return x + y;
                                        }
                                    }
                                    """;

    /// <summary>
    /// <see cref="Reported"/> with every reported list split (SHARED-ATTR-017)
    /// </summary>
    private const string Fixed = """
                                 class C
                                 {
                                     int M(bool b)
                                     {
                                         [TARGET: A]
                                         [TARGET: B]
                                         int x = 1;

                                         [TARGET: A]
                                         [TARGET: B] int y = 2;

                                         [TARGET: A]
                                         [TARGET: B]
                                         [TARGET: D]
                                         [TARGET: E]
                                         M(b);

                                         [TARGET: A]
                                         [TARGET: B]
                                         if (b)
                                         {
                                             [TARGET: A]
                                             [TARGET: B]
                                             x++;
                                         }

                                         [TARGET: A]
                                         [TARGET: B]
                                         {
                                             y++;
                                         }

                                         [TARGET: A]
                                         [TARGET: B]
                                         return x + y;
                                     }
                                 }
                                 """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Creates the source whose lists hold several attributes, each marked as reported by the rule
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="target">Target specifier of the lists, without its colon</param>
    /// <returns>The source</returns>
    internal static string CreateReported(string diagnosticId, string target)
    {
        return Reported.Replace("RULE", diagnosticId, StringComparison.Ordinal)
                       .Replace("TARGET", target, StringComparison.Ordinal);
    }

    /// <summary>
    /// Creates the source with every reported list split
    /// </summary>
    /// <param name="target">Target specifier of the lists, without its colon</param>
    /// <returns>The source</returns>
    internal static string CreateFixed(string target)
    {
        return Fixed.Replace("TARGET", target, StringComparison.Ordinal);
    }

    #endregion // Methods
}