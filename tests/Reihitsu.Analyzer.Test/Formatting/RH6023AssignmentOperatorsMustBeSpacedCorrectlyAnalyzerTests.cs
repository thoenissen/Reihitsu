using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6023AssignmentOperatorsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer, RH6023AssignmentOperatorsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that one Fix All application spaces an assignment inside an element access and the assignment to that element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsAnAssignmentInsideTheTargetOfAnotherInOnePass()
    {
        const string source = """
                              internal class TestClass
                              {
                                  void Method(int[] d)
                                  {
                                      int k;
                                      d[k{|RH6023:=|}1]{|RH6023:=|}2;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       void Method(int[] d)
                                       {
                                           int k;
                                           d[k = 1] = 2;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, static test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies the control of the specification example of SHARED-FIX-011: the fix changes the text without a formatter entry
    /// point, so it is still offered in a file with a syntax error and writes <c>a = 1;</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixIsStillOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int a;
                                      a=1;
                                  }

                                  void N(
                              }
                              """;

        var fixedSource = await TryApplyCodeFixAsync(source);

        Assert.IsNotNull(fixedSource, "The text-edit fix must be offered in a file with a syntax error.");
        Assert.Contains("        a = 1;", fixedSource);
    }

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a = 2;
                                        var abc = 3;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that padding before an assignment operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyPaddingBeforeAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a   {|#0:=|} 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var a = 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a missing space before an assignment operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyMissingSpaceBeforeAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a{|#0:=|} 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var a = 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a missing space after an assignment operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyMissingSpaceAfterAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a {|#0:=|}2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var a = 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a missing space on both sides of an assignment operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyNoSpaceAroundAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a{|#0:=|}2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var a = 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a compound assignment operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyCompoundAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int a)
                                    {
                                        a  {|#0:+=|} 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int a)
                                     {
                                         a += 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a name-equals assignment inside an anonymous object is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyNameEqualsAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x)
                                    {
                                        var value = new { Value  {|#0:=|} x };
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x)
                                     {
                                         var value = new { Value = x };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an assignment operator that wraps to a new line does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyWrappedAssignmentIsIgnored()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a =
                                            2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that assignment-like characters inside a string literal do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    public async Task VerifyAssignmentInsideStringLiteralIsIgnored()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var text = "a   =   b";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the analyzer registers every <see cref="SyntaxKind"/> Roslyn classifies as an assignment
    /// expression, so a hand-maintained kind list can never silently drop an operator family from this rule's
    /// coverage the way the type-hierarchy check it replaced could not
    /// </summary>
    [TestMethod]
    [Requirement("RH6023-001")]
    public void VerifyRegisteredKindsCoverEveryAssignmentExpressionKind()
    {
        var expectedKinds = Enum.GetValues<SyntaxKind>()
                                .Where(SyntaxFacts.IsAssignmentExpression)
                                .OrderBy(static kind => (int)kind)
                                .ToImmutableArray();
        var registeredKinds = AssignmentExpressionUtilities.AssignmentExpressionKinds.OrderBy(static kind => (int)kind)
                                                                                     .ToImmutableArray();

        Assert.AreSequenceEqual(expectedKinds, registeredKinds);
    }

    /// <summary>
    /// Verifies that the operators of simple and compound assignments, of field, property, parameter-default, local,
    /// constant, and enum-member initializers, and of name-equals clauses are reported once when a side is not exactly
    /// one space, also in object initializers, <c>with</c> expressions, and interpolation holes, and that a wrapped side
    /// and a string literal are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-002")]
    [Requirement("SHARED-OPSPACE-003")]
    public async Task VerifyEveryAssignmentAndInitializerOperatorIsChecked()
    {
        const string testData = """
                                using X{|RH6023:=|}System.String;

                                class A : System.Attribute
                                {
                                    public int N { get; set; }
                                }

                                record R(int V);

                                enum E
                                {
                                    One{|RH6023:=|}1,
                                }

                                class C
                                {
                                    int _f{|RH6023:=|}1;

                                    int P { get; }  {|RH6023:=|} 2;

                                    [A(N{|RH6023:=|}1)]
                                    void M(int a, int b{|RH6023:=|}2)
                                    {
                                        a{|RH6023:=|}1;
                                        a  {|RH6023:=|} 1;
                                        a→{|RH6023:=|} 1;
                                        a{|RH6023:+=|}1;
                                        a {|RH6023:<<=|}  1;

                                        object o = null;
                                        o{|RH6023:??=|}a;

                                        var n = new { V{|RH6023:=|}a };
                                        var c = new A { N{|RH6023:=|}1 };
                                        var r = new R(1) with { V{|RH6023:=|}2 };
                                        const int K{|RH6023:=|}3;
                                        var s = $"{a{|RH6023:=|}2}";

                                        a =
                                            1;
                                        var t = "a=1";
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Repeats <see cref="VerifyEveryAssignmentAndInitializerOperatorIsChecked"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-001")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-002")]
    [Requirement("SHARED-OPSPACE-003")]
    public async Task VerifyEveryAssignmentAndInitializerOperatorIsCheckedCarriageReturnLineFeed()
    {
        const string testData = """
                                using X{|RH6023:=|}System.String;

                                class A : System.Attribute
                                {
                                    public int N { get; set; }
                                }

                                record R(int V);

                                enum E
                                {
                                    One{|RH6023:=|}1,
                                }

                                class C
                                {
                                    int _f{|RH6023:=|}1;

                                    int P { get; }  {|RH6023:=|} 2;

                                    [A(N{|RH6023:=|}1)]
                                    void M(int a, int b{|RH6023:=|}2)
                                    {
                                        a{|RH6023:=|}1;
                                        a  {|RH6023:=|} 1;
                                        a→{|RH6023:=|} 1;
                                        a{|RH6023:+=|}1;
                                        a {|RH6023:<<=|}  1;

                                        object o = null;
                                        o{|RH6023:??=|}a;

                                        var n = new { V{|RH6023:=|}a };
                                        var c = new A { N{|RH6023:=|}1 };
                                        var r = new R(1) with { V{|RH6023:=|}2 };
                                        const int K{|RH6023:=|}3;
                                        var s = $"{a{|RH6023:=|}2}";

                                        a =
                                            1;
                                        var t = "a=1";
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(testData)));
    }

    /// <summary>
    /// Verifies that the fix puts one space on both sides of a <c>using</c>-alias, initializer, parameter-default,
    /// assignment, and compound-assignment operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixPutsOneSpaceOnBothSidesOfAssignmentOperators()
    {
        const string testData = """
                                using X{|RH6023:=|}System.String;

                                class C
                                {
                                    int _f{|RH6023:=|}1;

                                    void M(int a, int b{|RH6023:=|}2)
                                    {
                                        a  {|RH6023:=|} 1;
                                        a{|RH6023:+=|}1;
                                        a {|RH6023:<<=|}  1;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using X = System.String;

                                 class C
                                 {
                                     int _f = 1;

                                     void M(int a, int b = 2)
                                     {
                                         a = 1;
                                         a += 1;
                                         a <<= 1;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member stands on its own line behind a member binding, puts one space on both
    /// sides of the operator and keeps the layout of the chain, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsTheWrappedLinkOfAnAssignedMemberBehindAMemberBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B
                                          .C{|#0:=|}5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                           .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the member of a compound assignment stands on its own line behind a member binding, puts one space on both
    /// sides of the operator and leaves the wrapped link in its column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsTheWrappedLinkOfACompoundAssignedMemberBehindAMemberBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B
                                         .C{|#0:+=|}5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C += 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member stands on its own line behind an element binding, puts one space on both
    /// sides of the operator and keeps the layout of the chain, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsTheWrappedLinkOfAnAssignedMemberBehindAnElementBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?[0]
                                          .C{|#0:=|}5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?[0]
                                           .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member stands on its own line behind a nested conditional access, puts one space on both
    /// sides of the operator and leaves the wrapped link in its column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsTheWrappedLinkOfAnAssignedMemberInANestedConditionalAccess()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B?.B
                                            .C{|#0:=|}5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B?.B
                                             .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member ends a longer chain whose links stand on their own lines, puts one space on both
    /// sides of the operator and keeps the layout of the chain, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsTheWrappedLinksOfALongerAssignedChain()
    {
        const string testData = """
                                class A
                                {
                                    public A B() => this;

                                    public A D => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B()
                                          .D
                                          .C {|#0:=|}5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B() => this;

                                     public A D => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B()
                                           .D
                                           .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member stands on the line of its member binding, puts one space on both
    /// sides of the operator and keeps the layout of the chain, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsAnAssignedMemberOnOneLineBehindAMemberBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B.C{|#0:=|}5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B.C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member is the member binding itself, puts one space on both
    /// sides of the operator and keeps the layout of the chain, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixOnAnAssignedMemberBindingKeepsItOnItsLine()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B{|#0:=|}a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B = a;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix on an assignment inside a conditional access, where the assigned member and the value each stand on their own line behind a member binding, keeps the line break in front
    /// of the assigned member and the wrapped value on its line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6023-002")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixKeepsTheWrappedLinkOfAnAssignedMemberWhoseValueIsWrapped()
    {
        const string testData = """
                                class A
                                {
                                    public A B { get; set; }

                                    public A this[int i] => this;

                                    public int C { get; set; }
                                }

                                class C
                                {
                                    void M(A a)
                                    {
                                        a?.B
                                          .C{|#0:=|}
                                            5;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B { get; set; }

                                     public A this[int i] => this;

                                     public int C { get; set; }
                                 }

                                 class C
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                           .C =
                                             5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies the specification example: the fix leaves a lambda and an array initializer on the right of the operator
    /// as written, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixLeavesALambdaAndAnArrayInitializerAsWritten()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        Action f{|RH6023:=|}() => { M(a, b); };
                                        var x{|RH6023:=|}new[] {1,2};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         Action f = () => { M(a, b); };
                                         var x = new[] {1,2};
                                     }
                                 }
                                 """;

        await VerifyBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a wrapped gap behind the operator stays as written and the operator stays on its line, under LF and
    /// CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixLeavesAWrappedGapBehindTheOperatorAsWritten()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a{|RH6023:=|}
                                            1;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a =
                                             1;
                                     }
                                 }
                                 """;

        await VerifyBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a wrapped gap in front of the operator stays as written and the operator stays on its line, under LF
    /// and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixLeavesAWrappedGapInFrontOfTheOperatorAsWritten()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a
                                            {|RH6023:=|}1;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a
                                             = 1;
                                     }
                                 }
                                 """;

        await VerifyBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that Fix All puts one space around an assignment nested in an element access and around the assignment
    /// that contains it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixAllPutsOneSpaceAroundNestedAssignments()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(Dictionary<int, int> d, int k)
                                    {
                                        d[k{|RH6023:=|}1]{|RH6023:=|}2;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M(Dictionary<int, int> d, int k)
                                     {
                                         d[k = 1] = 2;
                                     }
                                 }
                                 """;

        await VerifyBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a declaration withholds the fix that writes spaces around its
    /// <c>=</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineOfTheEqualsSignWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      int local{|RH6023:=|}1; // one

                                      return local;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All spaces the <c>=</c> on the line without a comment and leaves the one on a line that a comment
    /// shares
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixAllLeavesTheEqualsSignOnALineWithAComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a{|RH6023:=|}1; // c
                                      a{|RH6023:=|}2;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a{|RH6023:=|}1; // c
                                           a = 2;
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies the one diagnostic marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testData">The source with LF line endings</param>
    /// <param name="fixedData">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testData, string fixedData)
    {
        await Verify(testData, fixedData, Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var a{|#0:=|}1;
                                        var b{|#1:=|}2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var a = 1;
                                         var b = 2;
                                     }
                                 }
                                 """;

        // Two statements on adjacent lines each carry their own unspaced assignment operator; the fixes only
        // rewrite their own operator's gaps, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}