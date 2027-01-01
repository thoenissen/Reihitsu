using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests which <c>else</c> keywords <see cref="RH5121ElseMustStartOnItsOwnLineAnalyzer"/> reports, and the Fix All of
/// <see cref="RH5121ElseMustStartOnItsOwnLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5121ElseMustStartOnItsOwnLineAnalyzerTests : BatchCodeFixTestsBase<RH5121ElseMustStartOnItsOwnLineAnalyzer, RH5121ElseMustStartOnItsOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that an <c>else</c> on the line of the closing brace in front of it is reported on the keyword, whatever stands
    /// behind it, whether the block spans lines or not, and also behind a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-001")]
    [Requirement("RH5121-002")]
    public async Task ElseBehindAClosingBraceIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|} if (b)
                                        {
                                            c--;
                                        } {|RH5121:else|} {
                                            c = 0;
                                        }
                                        if (a) { c++; } {|RH5121:else|} c--;
                                        if (a)
                                        {
                                            c++;
                                        } /* x */ {|RH5121:else|}
                                        {
                                            c--;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an <c>else</c> on its own line, behind a comment that spans lines, or behind a body without braces is not
    /// reported, and neither are <c>catch</c>, <c>finally</c>, and the <c>while</c> of a <c>do</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-001")]
    public async Task OtherElseAndOtherKeywordsAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        }
                                        else
                                        {
                                            c--;
                                        }
                                        if (a)
                                        {
                                            c++;
                                        } /* x
                                        y */ else
                                        {
                                            c--;
                                        }
                                        if (a) c++; else c--;
                                        if (a)
                                            while (c < 5)
                                            {
                                                c++;
                                            } else
                                        {
                                            c--;
                                        }
                                        try
                                        {
                                            c++;
                                        } catch (System.IO.IOException)
                                        {
                                            c--;
                                        } finally
                                        {
                                            c = 0;
                                        }
                                        do
                                        {
                                            c++;
                                        } while (a);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an <c>else</c> that starts its line below a comment or a directive behind the closing brace is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-001")]
    public async Task ElseBelowACommentOrADirectiveIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } // x
                                        else
                                        {
                                            c--;
                                        }
                                        if (b)
                                        {
                                            c++;
                                        }
                                #pragma warning disable CS0168
                                        else
                                        {
                                            c--;
                                        }
                                #pragma warning restore CS0168
                                        if (b)
                                        {
                                            c++;
                                        }
                                #if !X
                                        else
                                        {
                                            c--;
                                        }
                                #endif
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an <c>else</c> in an interpolation of a non-verbatim string is not reported in C# 10, also with a verbatim
    /// string in between
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-006")]
    public async Task NonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string V(bool b) => $"{$@"{F(() => { if (b) { return 1; } else { return 0; } })}"}";

                                    string M(bool b) => $"a {F(() => { if (b) { return 1; } else { return 0; } })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that an <c>else</c> in an interpolation of a non-verbatim string is reported in C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-006")]
    public async Task NonVerbatimInterpolationIsReportedInCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b) => $"a {F(() => { if (b) { return 1; } {|RH5121:else|} { return 0; } })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that an <c>else</c> in an interpolation of a verbatim string is reported in C# 10 and in C# 11
    /// </summary>
    /// <param name="languageVersion">Language version of the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(LanguageVersion.CSharp10)]
    [DataRow(LanguageVersion.CSharp11)]
    [Requirement("RH5121-006")]
    public async Task VerbatimInterpolationIsReportedInEveryLanguageVersion(LanguageVersion languageVersion)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b) => $@"a {F(() => { if (b) { return 1; } {|RH5121:else|} { return 0; } })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(languageVersion)));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a) { c++; } {|#0:else|} if (b) { c--; } {|#1:else|} if (c > 0) { c = 1; } {|#2:else|} { c = 0; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         if (a) { c++; }
                                         else if (b) { c--; }
                                         else if (c > 0) { c = 1; }
                                         else { c = 0; }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData, fixedData, Diagnostics(RH5121ElseMustStartOnItsOwnLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}