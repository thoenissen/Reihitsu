using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests which <c>case</c> and <c>default</c> labels <see
/// cref="RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer"/> reports, and the Fix All of <see
/// cref="RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzerTests : BatchCodeFixTestsBase<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer, RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a label of every kind is reported, on the whole label, behind the opening brace of the
    /// <c>switch</c>, behind another label, and behind a statement, also behind a comment on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-001")]
    [Requirement("RH5122-002")]
    public async Task LabelBehindOtherCodeIsReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, object o)
                                    {
                                        switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|}
                                                x++;
                                                return 1; {|RH5122:case 3:|}
                                                x++;
                                                break; {|RH5122:default:|}
                                                return 4;
                                        }

                                        switch (o)
                                        {
                                            case int: {|RH5122:case long:|}
                                                return 5;
                                            case string s when s.Length
                                                               > 3: {|RH5122:case char c when c > 'a':|}
                                                return 6;
                                            case byte: /* c */ {|RH5122:default:|}
                                                return 7;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that labels on lines of their own, one of them behind a comment that spans lines, and the arms of a
    /// switch expression are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-001")]
    public async Task LabelsOnLinesOfTheirOwnAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                            case 2:
                                                return 1;
                                            case 3: /* c
                                                d */ case 4:
                                                return 3;
                                            case 5: return x switch { 5 => 1, _ => 2 };
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a label is reported behind the last token of every kind of statement that can end a section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-001")]
    public async Task LabelBehindEveryKindOfStatementIsReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        while (b)
                                        {
                                            switch (x)
                                            {
                                                case 1:
                                                    throw null; {|RH5122:case 2:|}
                                                    goto case 1; {|RH5122:case 3:|}
                                                    continue; {|RH5122:case 4:|}
                                                    break; {|RH5122:case 5:|}
                                                    { return 5; } {|RH5122:case 6:|}
                                                    {
                                                        return 6;
                                                    } {|RH5122:case 7:|}
                                                    if (b) { return 7; } else { return 8; } {|RH5122:case 8:|}
                                                    try { return 8; } finally { x++; } {|RH5122:case 9:|}
                                                    while (true) ; {|RH5122:case 10:|}
                                                    return L();
                                                    int L() { return 10; } {|RH5122:case 11:|}
                                                    return 11; ; {|RH5122:case 12:|}
                                                    return 12;
                                                    K: ; {|RH5122:default:|}
                                                    return 0;
                                            }
                                        }

                                        return 1;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a label that starts its line below a comment or a directive behind the code in front of it is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-001")]
    public async Task LabelBelowACommentOrADirectiveIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: // x
                                            case 2:
                                                return 2;
                                                // y
                                            case 3:
                                                return 3;
                                #pragma warning disable CS0168
                                            case 4:
                                                return 4;
                                #pragma warning restore CS0168
                                #if !X
                                            case 5:
                                #endif
                                            case 6:
                                                return 6;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that labels in disabled text are not reported, while those of the sections around it are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-001")]
    public async Task LabelInDisabledTextIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5122:case 2:|}
                                                return 2;
                                #if X
                                            case 7: case 8:
                                                return 8;
                                #endif
                                            case 3: {|RH5122:default:|}
                                                return 3;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the labels of a <c>switch</c> nested in a section are reported like those of the outer one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-001")]
    public async Task EveryNestedSwitchIsChecked()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5122:case 2:|}
                                                switch (y)
                                                {
                                                    case 3: {|RH5122:case 4:|}
                                                        switch (x + y) { {|RH5122:case 5:|}
                                                                return 5;
                                                        }

                                                        return 4;
                                                }

                                                return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a label in an interpolation of a non-verbatim string is not reported in C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-006")]
    public async Task NonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int x) => $"a {F(() => { switch (x) { case 1: case 2: return 1; } return 0; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that a label in an interpolation of a verbatim string that stands in an interpolation of a non-verbatim
    /// string is not reported in C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-006")]
    public async Task VerbatimInsideNonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string V(int x) => $"{$@"{F(() => { switch (x) { case 1: case 2: return 1; } return 0; })}"}";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that a label in an interpolation of a non-verbatim string is reported in C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-006")]
    public async Task NonVerbatimInterpolationIsReportedInCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int x) => $"a {F(() => { switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|} return 1; } return 0; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that a label in an interpolation of a verbatim string is reported in C# 10 and in C# 11
    /// </summary>
    /// <param name="languageVersion">Language version of the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(LanguageVersion.CSharp10)]
    [DataRow(LanguageVersion.CSharp11)]
    [Requirement("RH5122-006")]
    public async Task VerbatimInterpolationIsReportedInEveryLanguageVersion(LanguageVersion languageVersion)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int x) => $@"a {F(() => { switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|} return 1; } return 0; })} b";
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
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|#0:case 2:|} {|#1:case 3:|}
                                                return 1; {|#2:case 4:|}
                                                return 4; {|#3:default:|}
                                                return 0;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                             case 2:
                                             case 3:
                                                 return 1;
                                             case 4:
                                                 return 4;
                                             default:
                                                 return 0;
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData, fixedData, Diagnostics(RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}