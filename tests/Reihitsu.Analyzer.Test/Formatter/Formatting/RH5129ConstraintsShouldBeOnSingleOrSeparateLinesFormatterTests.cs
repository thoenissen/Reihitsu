using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Formatting;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5129ConstraintsShouldBeOnSingleOrSeparateLinesFormatterTests : FormatterTestsBase<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears the diagnostic in the clause of every kind of declaration that can own one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("FMT-BREAK-037")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterLaysOutTheClauseOfEveryDeclaration()
    {
        const string clause = "where T : {|RH5129:IDisposable, ICloneable,\n    IFormattable|}";
        const string fixedClause = "where T : IDisposable,\n          ICloneable,\n          IFormattable";

        await VerifyFormatter(ConstraintClauseSources.CreateOwnersSource(clause), ConstraintClauseSources.CreateOwnersSource(fixedClause));
    }

    /// <summary>
    /// Verifies that the formatter keeps clauses on one line, with one constraint per line, and with a comment or a directive
    /// that holds a part of the clause on a line of its own, and that the rule reports none of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterKeepsClausesTheRuleDoesNotReport()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M1<T>()
                                      where T : class, IDisposable, new()
                                  {
                                  }

                                  void M2<T>()
                                      where T : class,
                                                IDisposable,
                                                new()
                                  {
                                  }

                                  void M3<T>()
                                      where T : // c
                                                class,
                                                IDisposable,
                                                new()
                                  {
                                  }

                                  void M4<T>()
                                      where T :

                                                // c
                                                class,
                                                IDisposable,
                                                new()
                                  {
                                  }

                                  void M5<T>()
                                      where T :
                              #pragma warning disable CS0168
                                                class,
                                                IDisposable,
                                                new()
                                  {
                                  }

                                  void M6<T>()
                                      where T // c
                                          : class,
                                            IDisposable,
                                            new()
                                  {
                                  }

                                  void M7<T>()
                                      where // c
                                          T : class, new()
                                  {
                                  }

                                  void M8<T>()
                                      where T : /* c */ class, new()
                                  {
                                  }

                                  void M9<T>()
                                      where T : class /* c */, new()
                                  {
                                  }

                                  void M10<T>()
                                      where T : class,
                                                IDisposable,

                                                // c
                                                new()
                                  {
                                  }

                                  void M11<T>()
                                      where T : IEquatable<(int, // c
                                                            string)>,
                                                new()
                                  {
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    #endregion // Tests
}