using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6007OpeningSquareBracketsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer, RH6007OpeningSquareBracketsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that the space in the checked gap is reported once, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpaceIsReportedAndDeleted(string code)
    {
        await Verify(code.Replace("@", "{|RH6007: |}"), code.Replace("@", string.Empty));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[{|#0: |}0];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int[] values = [0];
                                         _ = values[0];
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace after the opening bracket of an array type, a rank specifier, an array creation, a
    /// collection expression, and a list pattern, and at the end of the line, is reported once per bracket and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    public async Task VerifyWhitespaceAfterOtherOpeningSquareBracketsIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method(int[] arr)\n"
                                + "    {\n"
                                + "        int[{|#0: |}] e = [{|#1:  |}1, 2];\n"
                                + "        int[{|#2: |},] g = null;\n"
                                + "        var y = new int[{|#3: |}2];\n"
                                + "        var p = arr is [{|#4: |}1, ..];\n"
                                + "        var v = arr[{|#5:  |}\n"
                                + "            0];\n"
                                + "    }\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    void Method(int[] arr)\n"
                                 + "    {\n"
                                 + "        int[] e = [1, 2];\n"
                                 + "        int[,] g = null;\n"
                                 + "        var y = new int[2];\n"
                                 + "        var p = arr is [1, ..];\n"
                                 + "        var v = arr[\n"
                                 + "            0];\n"
                                 + "    }\n"
                                 + "}";

        await Verify(testData, fixedData, Diagnostics(RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies that the opening bracket of an attribute list and an opening bracket directly followed by a line
    /// break are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    public async Task VerifyAttributeListAndLineBreakAfterOpeningBracketAreNotReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    [ Obsolete]
                                    void Method(int[] arr)
                                    {
                                        var u = arr[
                                            0];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment on a later line of the token gap withholds the fix while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    [Requirement("RH6007-003")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsNotOfferedWhenACommentIsOnALaterLineOfTheGap()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method(int[] arr)\n"
                                + "    {\n"
                                + "        var v = arr[{|#0:  |}\n"
                                + "            // first index\n"
                                + "            0];\n"
                                + "    }\n"
                                + "}";

        await Verify(testData, Diagnostics(RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var spanStart = testData.IndexOf("{|#0:", StringComparison.Ordinal);
        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:  |}", "  "),
                                                   RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => Location.Create(root.SyntaxTree, new TextSpan(spanStart, 2)));

        Assert.IsEmpty(actions, "The comment sits in the token gap of the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Verifies that the whitespace between an opening square bracket and a comment on its line is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyWhitespaceBehindAnOpeningBracketInFrontOfACommentIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int[] arr)
                                    {
                                        var t = arr[ /* c */ 0];
                                        var s = arr[ // c
                                            0];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a directive in the token gap withholds the fix while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-001")]
    [Requirement("RH6007-003")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsNotOfferedWhenADirectiveIsInTheGap()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method(int[] arr)\n"
                                + "    {\n"
                                + "        var v = arr[{|#0:  |}\n"
                                + "#if FEATURE\n"
                                + "#endif\n"
                                + "            0];\n"
                                + "    }\n"
                                + "}";

        await Verify(testData, Diagnostics(RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var spanStart = testData.IndexOf("{|#0:", StringComparison.Ordinal);
        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:  |}", "  "),
                                                   RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => Location.Create(root.SyntaxTree, new TextSpan(spanStart, 2)));

        Assert.IsEmpty(actions, "The directive sits in the token gap of the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Verifies the example of the requirement: whitespace in front of the bracket of every listed list is reported, and
    /// whitespace that touches a comment is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-004")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleWhitespaceInFrontOfABracketIsReported()
    {
        const string testData = """
                                using System;

                                unsafe struct F
                                {
                                    public fixed int _b{|RH6007: |}[4];
                                    public delegate* unmanaged{|RH6007: |}[Cdecl]<int, void> _f;
                                }

                                class C
                                {
                                    int this{|RH6007: |}[int i] => i;

                                    int M(int{|RH6007: |}[] arr, int[]{|RH6007: |}[] j, (int, int){|RH6007: |}[] t)
                                    {
                                        var d = new int{|RH6007:→|}[3];
                                        Span<int> s = stackalloc int{|RH6007: |}[3];
                                        var e = j[0]{|RH6007:  |}[1];
                                        var g = arr /* c */ [0];

                                        return arr{|RH6007: |}[0] + this{|RH6007: |}[1];
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that the space in front of the bracket of an element access is reported once, whatever token stands in front of
    /// it, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int[] a) => a@[0]; }", DisplayName = "Element access")]
    [DataRow("class C { int M(int[][] a) => a[0]@[1]; }", DisplayName = "Element access behind a bracket")]
    [DataRow("class C { int[] F() => null; int M() => F()@[0]; }", DisplayName = "Element access behind a parenthesis")]
    [DataRow("class C { char M() => \"x\"@[0]; }", DisplayName = "Element access behind a string literal")]
    [DataRow("class C { int M(int[] a) => a!@[0]; }", DisplayName = "Element access behind a null-forgiving operator")]
    [DataRow("class C { int this[int i] => this@[i]; }", DisplayName = "Element access of this")]
    [DataRow("class C { int[] F; int? M(C c) => c?.F@[0]; }", DisplayName = "Element access in a conditional access")]
    [DataRow("class C { int? M(int[][] n) => n?[0]@[1]; }", DisplayName = "Element access behind a conditional element access")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    [Requirement("RH6007-004")]
    public async Task SpaceInFrontOfAnElementAccessBracketIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the bracket of an array type is reported once, whatever token its element type ends
    /// with, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int@[] F; }", DisplayName = "Array type")]
    [DataRow("class C { int[]@[] F; }", DisplayName = "Array type behind a rank specifier")]
    [DataRow("class C { int@[,] F; }", DisplayName = "Array type with two dimensions")]
    [DataRow("class C { int?@[] F; }", DisplayName = "Array of a nullable type")]
    [DataRow("class C { System.Collections.Generic.List<int>@[] F; }", DisplayName = "Array of a generic type")]
    [DataRow("class C { (int, int)@[] F; }", DisplayName = "Array of a tuple type")]
    [DataRow("unsafe class C { int*@[] F; }", DisplayName = "Array of a pointer type")]
    [DataRow("class C { object M() => typeof(int@[]); }", DisplayName = "Array type in typeof")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    [Requirement("RH6007-004")]
    public async Task SpaceInFrontOfAnArrayTypeBracketIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the bracket of an array creation and a stack allocation is reported once, and that
    /// the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object M() => new int@[3]; }", DisplayName = "Array creation with a size")]
    [DataRow("class C { object M() => new int?@[3]; }", DisplayName = "Array creation of a nullable type")]
    [DataRow("class C { object M() => new int@[] { 1 }; }", DisplayName = "Array creation with an initializer")]
    [DataRow("class C { void M() { System.Span<int> s = stackalloc int@[3]; } }", DisplayName = "Stack allocation")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    [Requirement("RH6007-004")]
    public async Task SpaceInFrontOfAnArrayCreationBracketIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the bracket of an indexer, a fixed-size buffer, and the calling conventions of a
    /// function pointer is reported once, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int this@[int i] => i; }", DisplayName = "Indexer")]
    [DataRow("interface I { int this[int i] { get; } } class C : I { int I.this@[int i] => i; }", DisplayName = "Explicit interface indexer")]
    [DataRow("unsafe struct S { public fixed int F@[4]; }", DisplayName = "Fixed-size buffer")]
    [DataRow("unsafe class C { delegate* unmanaged@[Cdecl]<int, void> F; }", DisplayName = "Calling conventions of a function pointer")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    [Requirement("RH6007-004")]
    public async Task SpaceInFrontOfADeclarationOrCallingConventionBracketIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies the example of the requirement: a space in front of a bracket that starts an operand, a pattern, or an element,
    /// or that another rule checks, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-005")]
    public async Task SpecExampleWhitespaceInFrontOfAnotherBracketIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(int[] arr, int[] n)
                                    {
                                        int[] c = [1, 2];
                                        var p = arr is [1, ..];
                                        Span<int> g = stackalloc [] { 1 };
                                        var d = new Dictionary<int, int> { [1] = 2 };
                                        var a = new [] { 1 };
                                        var b = n? [0];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a space in front of a bracket that the requirement does not list is not reported
    /// </summary>
    /// <param name="code">The code, without a reported gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int[] M() { return [1]; } }", DisplayName = "Collection expression behind return")]
    [DataRow("class C { void N(int a, int[] b) { N(1, [2]); } }", DisplayName = "Collection expression as an argument")]
    [DataRow("class C { int[][] F = [[1], [2]]; }", DisplayName = "Collection expression as an element")]
    [DataRow("class C { object M() => (int[]) [1]; }", DisplayName = "Collection expression behind a cast")]
    [DataRow("class C { bool M(int[] a) => a is [1]; }", DisplayName = "List pattern")]
    [DataRow("class C { bool M(int[] a) => a is [1] or [2] and not [3]; }", DisplayName = "List pattern behind a pattern keyword")]
    [DataRow("class C { int M(int[] a) => a switch { [1] => 1, _ => 0 }; }", DisplayName = "List pattern of an arm")]
    [DataRow("class C { [System.Obsolete] [System.CLSCompliant(false)] void M() { } }", DisplayName = "Attribute lists behind each other")]
    [DataRow("class C { void M( [System.Diagnostics.CodeAnalysis.AllowNull] string a) { } }", DisplayName = "Attribute list of a parameter")]
    [DataRow("class C { System.Func<int> F = [System.Obsolete] () => 1; }", DisplayName = "Attribute list of a lambda")]
    [Requirement("RH6007-005")]
    public async Task SpaceInFrontOfABracketOutsideTheListIsNotReported(string code)
    {
        await Verify(code);
    }

    /// <summary>
    /// Verifies that whitespace that ends the line of the token in front of a bracket is not reported when the bracket starts its
    /// line, also behind a directive and a comment on the lines between them, and behind a
    /// form feed in front of its indentation
    /// </summary>
    /// <param name="gap">The gap between the name and the bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n            ", DisplayName = "Line break")]
    [DataRow("  \n            ", DisplayName = "Spaces and a line break")]
    [DataRow("\t\n            ", DisplayName = "Tab and a line break")]
    [DataRow("  \n#pragma warning disable CS0168\n            ", DisplayName = "Directive")]
    [DataRow("  \n#if FEATURE\n#endif\n            ", DisplayName = "Conditional directives")]
    [DataRow("  \n            // c\n            ", DisplayName = "Comment on a line of its own")]
    [DataRow("\n\f            ", DisplayName = "Form feed in front of the indentation, LF")]
    [DataRow("\r\n\f            ", DisplayName = "Form feed in front of the indentation, CRLF")]
    [Requirement("RH6007-004")]
    public async Task BracketThatStartsItsLineIsNotReported(string gap)
    {
        var testData = $$"""
                         class C
                         {
                             int M(int[] a)
                             {
                                 return a{{gap}}[0];
                             }
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: whitespace on both sides of one bracket is reported once per side, and one Fix
    /// All application deletes both runs
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6007-002")]
    [Requirement("RH6007-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleWhitespaceOnBothSidesOfABracketIsReportedPerSide(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int[] arr)
                                  {
                                      return arr{|RH6007: |}[{|RH6007: |}0];
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int[] arr)
                                       {
                                           return arr[0];
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the requirement: one Fix All application deletes the whitespace in front of an indexer's, an array
    /// type's, an array size's, and an element access's bracket
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6007-003")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-WS-001")]
    public async Task SpecExampleTheFixDeletesTheWhitespaceInFrontOfABracket(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int this{|RH6007: |}[int i] => i;

                                  int M(int{|RH6007: |}[] arr)
                                  {
                                      var d = new int{|RH6007:  |}[3];

                                      return arr{|RH6007: |}[{|RH6007: |}0] + this{|RH6007: |}[1];
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int this[int i] => i;

                                       int M(int[] arr)
                                       {
                                           var d = new int[3];

                                           return arr[0] + this[1];
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on one side of a bracket neither keeps the whitespace on the other side from being reported nor
    /// withholds the fix, in an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6007-003")]
    [Requirement("RH6007-004")]
    [Requirement("SHARED-WS-002")]
    public async Task CommentOnOneSideOfABracketLeavesTheOtherSideReportedAndFixed(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(int[] a) => $"""
                                      {a{|RH6007: |}[/* c */ 0]}
                                      {a /* c */ [{|RH6007: |}0]}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(int[] a) => $"""
                                           {a[/* c */ 0]}
                                           {a /* c */ [0]}
                                           """;
                                   }
                                   """";

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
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
                                        int[] first = [0];
                                        int[] second = [0];
                                        _ = first[{|#0: |}0];
                                        _ = second[{|#1: |}0];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int[] first = [0];
                                         int[] second = [0];
                                         _ = first[0];
                                         _ = second[0];
                                     }
                                 }
                                 """;

        // Two element-access brackets sit on adjacent lines with no blank line between them; each fix only
        // removes its own trailing whitespace run, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}