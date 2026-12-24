using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/> on where a tab in front of an assignment behind a conditional access withholds the fix
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The document around a tested statement
    /// </summary>
    private const string StatementDocument = """
                                             class A
                                             {
                                                 public A B;
                                                 public int C;

                                                 public A this[int i] => null;
                                                 public A this[int i, int j] => null;
                                                 public A this[string s] => null;

                                                 public static A operator +(A x, A y)
                                                 {
                                                     return x;
                                                 }

                                                 public A E(int i)
                                                 {
                                                     return this;
                                                 }

                                                 public void F(int? i)
                                                 {
                                                 }
                                             }

                                             class D
                                             {
                                                 void M(A a, object o, bool p)
                                                 {
                                                     $statement$
                                                 }

                                                 int N(int x, int y)
                                                 {
                                                     return x;
                                                 }
                                             }
                                             """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the spec example: a tab inside a line in front of the assignment keeps the report and withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleTabInsideALineInFrontOfTheAssignmentWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i, int j] => null;
                                    public int C;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        (a +→a)?{|RH5111:.B
                                          .C =
                                            5|};
                                        a[0, /* c */→1]?{|RH5111:.B
                                          .C =
                                            5|};
                                        a[0,→N(1,
                                               2)]?{|RH5111:.B
                                          .C =
                                            5|};
                                    }

                                    int N(int x, int y)
                                    {
                                        return x;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: tabs that indent lines, and a tab in front of an assignment without a wrapped link, keep the fix and stay as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleIndentingTabsAndATabWithoutAWrappedLinkKeepTheFix(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public int C;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class D
                                {
                                →void M(A a)
                                →{
                                →→a?{|RH5111:.B
                                →→  .C =
                                →→→5|};
                                →→(a +→a)?{|RH5111:.B.C =
                                →→→5|};
                                →}
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int C;

                                     public static A operator +(A x, A y)
                                     {
                                         return x;
                                     }
                                 }

                                 class D
                                 {
                                 →void M(A a)
                                 →{
                                 →→a?.B
                                    .C = 5;
                                 →→(a +→a)?.B.C = 5;
                                 →}
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a wrapped line of the receiver indented with tabs keeps the fix and stays as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task WrappedReceiverIndentedWithTabsKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public int C;
                                    public A this[int i, int j] => null;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class D
                                {
                                →void M(A a)
                                →{
                                →→a[0, N(1,
                                →→       2)]?{|RH5111:.B
                                →→  .C =
                                →→→5|};
                                →}

                                →int N(int x, int y)
                                →{
                                →→return x;
                                →}
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int C;
                                     public A this[int i, int j] => null;

                                     public static A operator +(A x, A y)
                                     {
                                         return x;
                                     }
                                 }

                                 class D
                                 {
                                 →void M(A a)
                                 →{
                                 →→a[0, N(1,
                                 →→       2)]?.B
                                             .C = 5;
                                 →}

                                 →int N(int x, int y)
                                 →{
                                 →→return x;
                                 →}
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix, wherever it stands and whether or not it moves the anchor
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("(a→+ a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of an operator")]
    [DataRow("(a +→a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind an operator")]
    [DataRow("(a + →a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a space")]
    [DataRow("(a +→→a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Two tabs")]
    [DataRow("a[→0]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a bracket")]
    [DataRow("a[0,→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comma")]
    [DataRow("a→.B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a member access")]
    [DataRow("a.→B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a dot")]
    [DataRow("(p ?→a : a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the question mark of a conditional expression")]
    [DataRow("(a→?? a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Next to a null-coalescing operator")]
    [DataRow("(o→as A)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of as")]
    [DataRow("(new→A())?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind new")]
    [DataRow("((A)→o)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a cast")]
    [DataRow("a[$\"{1,→2}\"]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In an interpolation's alignment")]
    [DataRow("a→/* c */?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a comment")]
    [DataRow("a[0, /* c */→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comment")]
    [DataRow("a[0,\n          /* c */→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comment that starts a line")]
    [DataRow("a[0, /* c\n */→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comment that ends on the line")]
    [DataRow("a[0,→// c\n          1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a comment that ends the line")]
    [DataRow("a[0,→N(1,\n               2)]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "On an earlier line than the anchor")]
    [DataRow("a→?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the root")]
    [DataRow("a.E(1 +→1)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the anchor")]
    [DataRow("a[0,→1]?.B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a nested conditional access")]
    [DataRow("a?→.B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the outer conditional access's question mark")]
    [DataRow("a?→{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Directly in front of the assignment")]
    [DataRow("a[0,→1]?{|RH5111:[0, 1]\n          .C =\n            5|};", DisplayName = "In front of a link that joins the line")]
    [DataRow("a[0,→1]?{|RH5111:.B\n          .C +=\n            5|};", DisplayName = "Compound assignment")]
    [DataRow("var v = (a +→a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Value of a declaration's initializer")]
    public async Task TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix(string statement)
    {
        var source = ExpandWhitespaceMarkers(StatementDocument.Replace("$statement$", statement));

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that a tab that starts or ends a line, stands outside the code between the start of the chain and the assignment, or is part of a text keeps the fix, which puts the wrapped link under the <c>?</c>
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement, with <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("var→v = a?{|RH5111:.B\n          .C =\n            5|};", "var→v = a?.B\n                 .C = 5;", DisplayName = "In front of the chain")]
    [DataRow("/* c */→a?{|RH5111:.B\n          .C =\n            5|};", "/* c */→a?.B\n                 .C = 5;", DisplayName = "Behind a comment in front of the chain")]
    [DataRow("a[0, N(1,\n→              2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,\n→              2)]?.B\n                  .C = 5;", DisplayName = "At the start of a line")]
    [DataRow("a[0, N(1,\n→              /* c */ 2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,\n→              /* c */ 2)]?.B\n                          .C = 5;", DisplayName = "At the start of a line in front of a comment")]
    [DataRow("a[0, N(1,→\n               2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,→\n               2)]?.B\n                  .C = 5;", DisplayName = "At the end of a line")]
    [DataRow("a[0, // c→d\n          1]?{|RH5111:.B\n          .C =\n            5|};", "a[0, // c→d\n          1]?.B\n            .C = 5;", DisplayName = "In a line comment")]
    [DataRow("a[0, /* c→d */ 1]?{|RH5111:.B\n          .C =\n            5|};", "a[0, /* c→d */ 1]?.B\n                         .C = 5;", DisplayName = "In a block comment")]
    [DataRow("a[\"c→d\"]?{|RH5111:.B\n          .C =\n            5|};", "a[\"c→d\"]?.B\n                .C = 5;", DisplayName = "In a literal")]
    [DataRow("a[0,\n#pragma→warning disable CS0168\n          1]?{|RH5111:.B\n          .C =\n            5|};", "a[0,\n#pragma→warning disable CS0168\n          1]?.B\n            .C = 5;", DisplayName = "In a directive")]
    [DataRow("a?{|RH5111:.B[0,→1]\n          .C→=→\n            5|};", "a?.B[0, 1]\n         .C = 5;", DisplayName = "In the assignment itself")]
    [DataRow("a?{|RH5111:.B\n→→→.C =\n→→→→5|};", "a?.B\n         .C = 5;", DisplayName = "In front of the wrapped link")]
    [DataRow("a[0,→1]?.F(a?{|RH5111:.B\n          .C =\n            5|});", "a[0,→1]?.F(a?.B\n                    .C = 5);", DisplayName = "In front of the chain, inside the chain around it")]
    public async Task TabElsewhereKeepsTheFixOfAnAssignmentWithAWrappedLink(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that a tab inside a line in front of an assignment whose left side has no wrapped link keeps the fix and stays as written
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement, with <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("(a +→a)?{|RH5111:.B.C =\n            5|};", "(a +→a)?.B.C = 5;", DisplayName = "Wrapped value")]
    [DataRow("(a +→a)?{|RH5111:.B.C\n            = 5|};", "(a +→a)?.B.C = 5;", DisplayName = "Wrapped operator")]
    [DataRow("a[0,→1]?.B?{|RH5111:.C =\n            5|};", "a[0,→1]?.B?.C = 5;", DisplayName = "Nested conditional access")]
    public async Task TabInFrontOfAnAssignmentWithoutAWrappedLinkKeepsTheFix(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that the fix of an assignment that is not behind a conditional access is offered and lays out the tab inside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    public async Task TabInsideAnAssignmentThatIsNotBehindAConditionalAccessKeepsTheFix()
    {
        await VerifyStatementUnderBothLineEndings("{|RH5111:(a +→a).B\n          .C =\n            5|};", "(a + a).B\n               .C = 5;");
    }

    /// <summary>
    /// Verifies that the fix is offered when spaces stand where a tab withholds it
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement, with <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("(a + a)?{|RH5111:.B\n          .C =\n            5|};", "(a + a)?.B\n               .C = 5;", DisplayName = "Behind an operator")]
    [DataRow("a[0, /* c */ 1]?{|RH5111:.B\n          .C =\n            5|};", "a[0, /* c */ 1]?.B\n                       .C = 5;", DisplayName = "Behind a comment")]
    [DataRow("a[0, N(1,\n               2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,\n               2)]?.B\n                  .C = 5;", DisplayName = "On an earlier line than the anchor")]
    public async Task SpacesInFrontOfTheAssignmentKeepTheFix(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that Fix All corrects the assignments whose fix is offered and leaves those whose fix a tab withholds reported and as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLeavesAnAssignmentBehindATabAsWritten(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i, int j] => null;
                                    public int C;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        (a +→a)?{|RH5111:.B
                                          .C =
                                            1|};
                                        a?{|RH5111:.B
                                          .C =
                                            2|};
                                        a[0,→1]?{|RH5111:.B
                                          .C =
                                            3|};
                                        (a +→a)?{|RH5111:.B.C =
                                            4|};
                                    }

                                    int N(int x, int y)
                                    {
                                        return x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i, int j] => null;
                                     public int C;

                                     public static A operator +(A x, A y)
                                     {
                                         return x;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         (a +→a)?{|RH5111:.B
                                           .C =
                                             1|};
                                         a?.B
                                          .C = 2;
                                         a[0,→1]?{|RH5111:.B
                                           .C =
                                             3|};
                                         (a +→a)?.B.C = 4;
                                     }

                                     int N(int x, int y)
                                     {
                                         return x;
                                     }
                                 }
                                 """;

        await VerifyFixesLeaveWithheldDiagnostics(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that the fix of an assignment that is the value of an assignment whose fix a tab withholds is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task InnerFixIsOfferedWhileATabWithholdsTheOuterFix(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i, int j] => null;
                                    public int C;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class D
                                {
                                    void M(A a, int x)
                                    {
                                        (a +→a)?{|RH5111:.B
                                          .C =
                                            {|RH5111:x
                                            = 5|}|};
                                    }

                                    int N(int x, int y)
                                    {
                                        return x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i, int j] => null;
                                     public int C;

                                     public static A operator +(A x, A y)
                                     {
                                         return x;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a, int x)
                                     {
                                         (a +→a)?{|RH5111:.B
                                           .C =
                                             x = 5|};
                                     }

                                     int N(int x, int y)
                                     {
                                         return x;
                                     }
                                 }
                                 """;

        await VerifyFixesLeaveWithheldDiagnostics(testData, fixedData, endOfLine, 1);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostic marked in a statement and the exact fix result under LF and under CRLF
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement, with <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyStatementUnderBothLineEndings(string statement, string fixedStatement)
    {
        var source = ExpandWhitespaceMarkers(StatementDocument.Replace("$statement$", statement));
        var fixedSource = ExpandWhitespaceMarkers(StatementDocument.Replace("$statement$", fixedStatement));

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that the single fixes and one Fix All give the expected document, in which no fix is offered for the diagnostics that are left
    /// </summary>
    /// <param name="source">The document with the markup of its diagnostics and <c>→</c> for a tab</param>
    /// <param name="fixedSource">The document after the fixes with the markup of the diagnostics that are left and <c>→</c> for a tab</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="fixCount">Number of single fixes that are offered</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixesLeaveWithheldDiagnostics(string source, string fixedSource, string endOfLine, int fixCount)
    {
        var fixedSourceWithEndOfLine = ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine);

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     fixedSourceWithEndOfLine,
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = fixCount;
                         test.NumberOfFixAllIterations = 1;
                     });

        await VerifyNoCodeFixIsOffered(fixedSourceWithEndOfLine);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public int C;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class D
                                {
                                →void M(A a)
                                →{
                                →→a?{|#0:.B
                                →→  .C =
                                →→→5|};
                                →→(a +→a)?{|#1:.B.C =
                                →→→5|};
                                →}
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int C;

                                     public static A operator +(A x, A y)
                                     {
                                         return x;
                                     }
                                 }

                                 class D
                                 {
                                 →void M(A a)
                                 →{
                                 →→a?.B
                                    .C = 5;
                                 →→(a +→a)?.B.C = 5;
                                 →}
                                 }
                                 """;

        // Verifies that Fix All converges in one application in a document indented with tabs
        return new FixAllScenario(ExpandWhitespaceMarkers(testData),
                                  ExpandWhitespaceMarkers(fixedData),
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}