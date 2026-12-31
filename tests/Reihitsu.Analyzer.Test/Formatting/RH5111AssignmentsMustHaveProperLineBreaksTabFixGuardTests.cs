using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/> in documents that hold tabs. A tab in the code withholds the fix,
/// wherever it stands in and around an assignment and its chain, and the same code with spaces in place of the tabs gets it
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
    /// Verifies that tabs that indent the document, and a tab in the assignment itself, withhold the fix, and that it is offered with four spaces in place of each tab, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("RH5111-006")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task IndentingTabsAndATabInTheAssignmentWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public int C;
                                }

                                class D
                                {
                                →void M(A a)
                                →{
                                →→a?{|RH5111:.B
                                →→  .C =
                                →→→5|};
                                →→a?{|RH5111:.B.C
                                →→→=→5|};
                                →}
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int C;
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                         a?.B.C = 5;
                                     }
                                 }
                                 """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
        await VerifyFixAllInOneIterationWithEndOfLine(testData.Replace("→", "    "), fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a wrapped line of the receiver indented with tabs withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task WrappedReceiverIndentedWithTabsWithholdsTheFix(string endOfLine)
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

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix
    /// next to an operator, whether or not it moves the anchor
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("(a→+ a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of an operator")]
    [DataRow("(a +→a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind an operator")]
    [DataRow("(a + →a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a space")]
    [DataRow("(a +→→a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Two tabs")]
    [DataRow("(p ?→a : a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the question mark of a conditional expression")]
    [DataRow("(a→?? a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Next to a null-coalescing operator")]
    [DataRow("(o→as A)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of as")]
    [DataRow("(new→A())?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind new")]
    [DataRow("((A)→o)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a cast")]
    public async Task TabNextToAnOperatorInFrontOfTheAssignmentWithholdsTheFix(string statement)
    {
        await VerifyTabWithholdsTheFix(statement);
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix
    /// next to a bracket, a comma, or a dot, whether or not it moves the anchor
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("a[→0]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a bracket")]
    [DataRow("a[0,→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comma")]
    [DataRow("a→.B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a member access")]
    [DataRow("a.→B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a dot")]
    [DataRow("a[$\"{1,→2}\"]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In an interpolation's alignment")]
    public async Task TabNextToABracketACommaOrADotInFrontOfTheAssignmentWithholdsTheFix(string statement)
    {
        await VerifyTabWithholdsTheFix(statement);
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix
    /// next to a comment, whether or not it moves the anchor
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("a→/* c */?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a comment")]
    [DataRow("a[0, /* c */→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comment")]
    [DataRow("a[0,\n          /* c */→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comment that starts a line")]
    [DataRow("a[0, /* c\n */→1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind a comment that ends on the line")]
    [DataRow("a[0,→// c\n          1]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a comment that ends the line")]
    public async Task TabNextToACommentInFrontOfTheAssignmentWithholdsTheFix(string statement)
    {
        await VerifyTabWithholdsTheFix(statement);
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix,
    /// wherever in the chain it stands, whether or not it moves the anchor
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("a[0,→N(1,\n               2)]?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "On an earlier line than the anchor")]
    [DataRow("a→?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the root")]
    [DataRow("a.E(1 +→1)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the anchor")]
    [DataRow("a[0,→1]?.B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "In front of a nested conditional access")]
    [DataRow("a?→.B?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Behind the outer conditional access's question mark")]
    [DataRow("a?→{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Directly in front of the assignment")]
    [DataRow("a[0,→1]?{|RH5111:[0, 1]\n          .C =\n            5|};", DisplayName = "In front of a link that joins the line")]
    public async Task TabInEveryPlaceOfTheChainInFrontOfTheAssignmentWithholdsTheFix(string statement)
    {
        await VerifyTabWithholdsTheFix(statement);
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix,
    /// also when the assignment is a compound one or the value of a declaration's initializer
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("a[0,→1]?{|RH5111:.B\n          .C +=\n            5|};", DisplayName = "Compound assignment")]
    [DataRow("var v = (a +→a)?{|RH5111:.B\n          .C =\n            5|};", DisplayName = "Value of a declaration's initializer")]
    public async Task TabInFrontOfEveryFormOfTheAssignmentWithholdsTheFix(string statement)
    {
        await VerifyTabWithholdsTheFix(statement);
    }

    /// <summary>
    /// Verifies that a tab inside a line between the start of the chain and the assignment keeps the report and withholds the fix,
    /// whichever links of the chain start a line, including none
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("(a +→a)?{|RH5111:.B.C =\n            5|};", DisplayName = "No wrapped link, wrapped value")]
    [DataRow("(a +→a)?{|RH5111:.B.C\n            = 5|};", DisplayName = "No wrapped link, wrapped operator")]
    [DataRow("a[0,→1]?.B?{|RH5111:.C =\n            5|};", DisplayName = "No wrapped link, nested conditional access")]
    [DataRow("a[0,→1]?{|RH5111:.B!\n          .C =\n            5|};", DisplayName = "Null-forgiving operator that ends the line in front of the link")]
    [DataRow("a[0,→1].E(0)\n               .E(1)?{|RH5111:.E(2).E(3).C =\n            5|};", DisplayName = "Wrapped link in front of the assignment only, several links behind it")]
    [DataRow("a[0,→1].E(0)\n               .E(1)?{|RH5111:.C =\n            5|};", DisplayName = "Wrapped link in front of the assignment only, one link behind it")]
    public async Task TabInFrontOfTheAssignmentWithholdsTheFixWhicheverLinksStartALine(string statement)
    {
        await VerifyTabWithholdsTheFix(statement);
    }

    /// <summary>
    /// Verifies that a tab that starts or ends a line, or stands outside the code between the start of the chain and the assignment, withholds the fix, and that a space in its place keeps it, which puts the wrapped link under the <c>?</c>
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement for a space in place of each tab, with <c>→</c> where that space stays</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("var→v = a?{|RH5111:.B\n          .C =\n            5|};", "var→v = a?.B\n                 .C = 5;", DisplayName = "In front of the chain")]
    [DataRow("/* c */→a?{|RH5111:.B\n          .C =\n            5|};", "/* c */→a?.B\n                 .C = 5;", DisplayName = "Behind a comment in front of the chain")]
    [DataRow("a[0, N(1,\n→              2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,\n→              2)]?.B\n                  .C = 5;", DisplayName = "At the start of a line")]
    [DataRow("a[0, N(1,\n→              /* c */ 2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,\n→              /* c */ 2)]?.B\n                          .C = 5;", DisplayName = "At the start of a line in front of a comment")]
    [DataRow("a[0, N(1,→\n               2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,→\n               2)]?.B\n                  .C = 5;", DisplayName = "At the end of a line")]
    [DataRow("a[0,\n#pragma→warning disable CS0168\n          1]?{|RH5111:.B\n          .C =\n            5|};", "a[0,\n#pragma→warning disable CS0168\n          1]?.B\n            .C = 5;", DisplayName = "In a directive")]
    [DataRow("a?{|RH5111:.B[0,→1]\n          .C→=→\n            5|};", "a?.B[0, 1]\n         .C = 5;", DisplayName = "In the assignment itself")]
    [DataRow("a?{|RH5111:.B\n→→→.C =\n→→→→5|};", "a?.B\n         .C = 5;", DisplayName = "In front of the wrapped link")]
    [DataRow("a[0,→1]?.F(a?{|RH5111:.B\n          .C =\n            5|});", "a[0,→1]?.F(a?.B\n                    .C = 5);", DisplayName = "In front of the chain, inside the chain around it")]
    public async Task TabElsewhereInTheCodeWithholdsTheFix(string statement, string fixedStatement)
    {
        await VerifyATabWithholdsTheFixAndASpaceKeepsIt(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that a tab in the text of a comment or a literal in front of the assignment keeps the fix, which puts the wrapped link under the <c>?</c> and counts the tab as one column
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement, with <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("a[0, // c→d\n          1]?{|RH5111:.B\n          .C =\n            5|};", "a[0, // c→d\n          1]?.B\n            .C = 5;", DisplayName = "In a line comment")]
    [DataRow("a[0, /* c→d */ 1]?{|RH5111:.B\n          .C =\n            5|};", "a[0, /* c→d */ 1]?.B\n                         .C = 5;", DisplayName = "In a block comment")]
    [DataRow("a[\"c→d\"]?{|RH5111:.B\n          .C =\n            5|};", "a[\"c→d\"]?.B\n                .C = 5;", DisplayName = "In a literal")]
    public async Task TabInATextInFrontOfTheAssignmentKeepsTheFix(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that a tab inside an assignment that is not behind a conditional access withholds the fix, and that a space in its place keeps it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task TabInsideAnAssignmentThatIsNotBehindAConditionalAccessWithholdsTheFix()
    {
        await VerifyATabWithholdsTheFixAndASpaceKeepsIt("{|RH5111:(a +→a).B\n          .C =\n            5|};", "(a + a).B\n               .C = 5;");
    }

    /// <summary>
    /// Verifies that the fix puts the wrapped link under the <c>?</c> when spaces stand where a tab withholds it
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked</param>
    /// <param name="fixedStatement">The fixed statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [DataRow("(a + a)?{|RH5111:.B\n          .C =\n            5|};", "(a + a)?.B\n               .C = 5;", DisplayName = "Behind an operator")]
    [DataRow("a[0, /* c */ 1]?{|RH5111:.B\n          .C =\n            5|};", "a[0, /* c */ 1]?.B\n                       .C = 5;", DisplayName = "Behind a comment")]
    [DataRow("a[0, N(1,\n               2)]?{|RH5111:.B\n          .C =\n            5|};", "a[0, N(1,\n               2)]?.B\n                  .C = 5;", DisplayName = "On an earlier line than the anchor")]
    public async Task SpacesInFrontOfTheAssignmentKeepTheFix(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that the fix of an assignment whose own links share a line is offered when spaces stand where a tab withholds it
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked</param>
    /// <param name="fixedStatement">The fixed statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("(a + a)?{|RH5111:.B.C =\n            5|};", "(a + a)?.B.C = 5;", DisplayName = "No wrapped link")]
    [DataRow("a[0, 1].E(0)\n               .E(1)?{|RH5111:.E(2).E(3).C =\n            5|};", "a[0, 1].E(0)\n               .E(1)?.E(2)\n               .E(3)\n               .C = 5;", DisplayName = "Wrapped link in front of the assignment only")]
    public async Task SpacesInFrontOfAnAssignmentWithoutAWrappedLinkKeepTheFix(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that a tab in front of some assignments withholds the fix of every assignment of the document, and that the single fixes and one Fix All correct all of them with a space in place of each tab, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("RH5111-006")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task TabInFrontOfSomeAssignmentsWithholdsEveryFixOfTheDocument(string endOfLine)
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
                                        a?{|RH5111:.B.C =
                                            5|};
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
                                         (a + a)?.B
                                                .C = 1;
                                         a?.B
                                          .C = 2;
                                         a[0, 1]?.B
                                                .C = 3;
                                         (a + a)?.B.C = 4;
                                         a?.B.C = 5;
                                     }

                                     int N(int x, int y)
                                     {
                                         return x;
                                     }
                                 }
                                 """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
        await VerifyFixAllInOneIterationWithEndOfLine(testData.Replace('→', ' '), fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of an assignment also withholds the fix of the assignment that is its value, and that with a space in its place the inner fix leaves the outer assignment as written and reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task TabInFrontOfTheOuterAssignmentWithholdsTheInnerFix(string endOfLine)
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
                                         (a + a)?{|RH5111:.B
                                           .C =
                                             x = 5|};
                                     }

                                     int N(int x, int y)
                                     {
                                         return x;
                                     }
                                 }
                                 """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));

        var actual = await TryApplyCodeFixAtAsync(ConvertEndOfLine(RemoveMarkup(testData.Replace('→', ' ')), endOfLine),
                                                  RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId,
                                                  static root => root.DescendantNodes()
                                                                     .OfType<AssignmentExpressionSyntax>()
                                                                     .Single(assignment => assignment.Left is IdentifierNameSyntax { Identifier.ValueText: "x" })
                                                                     .GetLocation());

        Assert.AreEqual(ConvertEndOfLine(RemoveMarkup(fixedData), endOfLine), actual);
        await Verify(ConvertEndOfLine(fixedData, endOfLine));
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
    /// Verifies that no fix is offered for a statement that holds a tab, and the exact fix result with a space in place of each tab, under LF and under CRLF
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <param name="fixedStatement">The fixed statement for a space in place of each tab, with <c>→</c> where that space stays</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyATabWithholdsTheFixAndASpaceKeepsIt(string statement, string fixedStatement)
    {
        var source = ExpandWhitespaceMarkers(StatementDocument.Replace("$statement$", statement));

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
        await VerifyStatementUnderBothLineEndings(statement.Replace('→', ' '), fixedStatement.Replace('→', ' '));
    }

    /// <summary>
    /// Verifies that the assignment in the given statement is reported and that no fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked and <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTabWithholdsTheFix(string statement)
    {
        var source = ExpandWhitespaceMarkers(StatementDocument.Replace("$statement$", statement));

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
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
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                          .C =
                                            5|};
                                        a?{|#1:.B.C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int C;
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                         a?.B.C = 5;
                                     }
                                 }
                                 """;

        // Verifies that Fix All converges in one application for assignments behind a conditional access
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}