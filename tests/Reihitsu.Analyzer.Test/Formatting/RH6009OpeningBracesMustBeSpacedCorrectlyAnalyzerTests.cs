using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer, RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that a brace glued to the token behind it is reported once, and that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyGluedBraceIsReportedAndFixed(string code)
    {
        await Verify(code.Replace("@", "{|RH6009:{|}"), code.Replace("@", "{ "));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                        }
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
    [Requirement("RH6009-001")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Property{|#0:{|} get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Property { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that interpolated strings do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-002")]
    public async Task VerifyInterpolatedStringsDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(int value)
                                    {
                                        return $"Value: {value}";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the opening braces of a method body, an array initializer, a property pattern, and a switch
    /// expression glued to the character before them are reported on the brace and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    public async Task VerifyOpeningBracesOfOtherConstructsAreDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(object o, int a){|#0:{|}
                                        var x = new int[]{|#1:{|}1 };
                                        var b = o is TestClass{|#2:{|} };
                                        var c = a switch{|#3:{|} _ => 1 };
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(object o, int a) {
                                         var x = new int[] { 1 };
                                         var b = o is TestClass { };
                                         var c = a switch { _ => 1 };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that a space missing between a comment and an opening brace is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningBraceGluedToACommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Property/* note */{ get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an opening brace preceded by several spaces is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    public async Task VerifyOpeningBracePrecededBySeveralSpacesIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Property  { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that every glued brace of the requirement's example that follows no comment is reported, the opening brace of an array initializer in an
    /// interpolation hole included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyEveryBraceOfTheRequirementExampleIsReported()
    {
        const string testData = """
                                class C
                                {
                                    int P{|RH6009:{|} get; set; }
                                    int Q  { get; set; }
                                    int R/* note */{ get; set; }

                                    void M(object o, int a){|RH6009:{|}
                                        var x = new int[]{|RH6009:{|} 1 };
                                        var b = o is C{|RH6009:{|} };
                                        var c = a switch{|RH6009:{|} _ => 1 };
                                        var s = $"{new int[]{|RH6009:{|} 1 }.Length}";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the requirement's fix example: the fix inserts the missing spaces at each reported brace, the brace of an
    /// array initializer in an interpolation hole included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-004")]
    public async Task VerifyTheRequirementFixExampleIsFixed()
    {
        const string testData = """
                                class C
                                {
                                    int P{|RH6009:{|} get; set; }

                                    void M(object o){|RH6009:{|}
                                        var x = new int[]{|RH6009:{|}1 };
                                        var s = $"{new int[]{|RH6009:{|}1 }.Length}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     void M(object o) {
                                         var x = new int[] { 1 };
                                         var s = $"{new int[] { 1 }.Length}";
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the opening brace of an array initializer in a hole of a regular interpolated string is code, and is
    /// reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    public async Task VerifyArrayInitializerBraceInAHoleIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string s = $"{new int[]{|#0:{|}1 }.Length}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = $"{new int[] { 1 }.Length}";
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the opening brace of an array initializer in a hole is reported and fixed under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-004")]
    public async Task VerifyArrayInitializerBraceInAHoleIsDetectedAndFixedWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    string s = $"{new int[]{|#0:{|}1 }.Length}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = $"{new int[] { 1 }.Length}";
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the opening braces of a lambda block, an anonymous object, and a switch expression in holes are code,
    /// and are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-004")]
    public async Task VerifyLambdaAnonymousObjectAndSwitchBracesInHolesAreDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    string M(int a)
                                    {
                                        return $"{((Func<int>)(() =>{|#0:{|} return 1; }))()}{new{|#1:{|} A = 1 }.A}{a switch{|#2:{|} _ => 1 }}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     string M(int a)
                                     {
                                         return $"{((Func<int>)(() => { return 1; }))()}{new { A = 1 }.A}{a switch { _ => 1 }}";
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the opening brace of an array initializer in a hole of an interpolated verbatim string is code, and
    /// is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-004")]
    public async Task VerifyArrayInitializerBraceInAHoleOfAnInterpolatedVerbatimStringIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string s = $@"{new int[]{|#0:{|}1 }.Length}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = $@"{new int[] { 1 }.Length}";
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the opening brace of an array initializer in a hole of a <c>$$</c> raw string, on a hole line of its
    /// own, is code, and is reported and fixed while the interpolation's own braces are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-002")]
    [Requirement("RH6009-004")]
    public async Task VerifyArrayInitializerBraceInAMultiLineHoleOfADoubleDollarRawStringIsDetectedAndFixed()
    {
        const string testData = """"
                                class C
                                {
                                    string s = $$"""
                                        {{new int[]{1 }
                                            .Length}}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string s = $$"""
                                         {{new int[] { 1 }
                                             .Length}}
                                         """;
                                 }
                                 """";

        // "$$" is the caret marker of the test markup, so the source carries no markup and the location is given as a span
        await Verify(testData,
                     fixedData,
                     static test =>
                            {
                                test.TestState.MarkupHandling = MarkupMode.None;
                                test.FixedState.MarkupHandling = MarkupMode.None;
                            },
                     Diagnostic(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId).WithSpan(4, 20, 4, 21).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that the braces of an interpolation stay exempt also when the interpolated string is nested in the hole
    /// of another one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-002")]
    public async Task VerifyNoDiagnosticsForBracesOfNestedInterpolations()
    {
        const string testData = """
                                class C
                                {
                                    string s = $"{$"{1}"}";
                                    string t = $"a{$"b{1}"}";
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the opening interpolation braces of a <c>$$</c> raw string stay exempt when they directly precede an
    /// array initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-002")]
    public async Task VerifyNoDiagnosticsForInterpolationBracesOfADoubleDollarRawString()
    {
        const string testData = """"
                                class C
                                {
                                    string u = $$"""{{new int[] { 1 }.Length}}""";
                                }
                                """";

        // "$$" is the caret marker of the test markup, so the source is verified without markup
        await Verify(testData, static test => test.TestState.MarkupHandling = MarkupMode.None);
    }

    /// <summary>
    /// Verifies the example of the requirement: a brace of every construct that is glued to the token behind it is reported, and
    /// one in front of a comment, a closing brace, a semicolon, or several spaces, and one of an interpolation, are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-005")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleBracesGluedToTheTokenBehindThemAreReported()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    public int X {|RH6009:{|}get; set; }
                                    public int Y {/* c */ get; set; }

                                    void M(object o, int a)
                                    {
                                        var b = new byte[]{|RH6009:{|}1, 2 };
                                        int[] c = {|RH6009:{|}1, 2 };
                                        var d = new Dictionary<int, int>
                                                {
                                                    {|RH6009:{|}1, 2 }
                                                };
                                        var e = o is C {|RH6009:{|}X: 1 };
                                        var f = new C {|RH6009:{|}X = 1 };
                                        var g = new {|RH6009:{|}X = 1 };
                                        Func<int> h = () => {|RH6009:{|}return 1; };
                                        var i = a switch {|RH6009:{|}1 => 2, _ => 3 };
                                        var j = new int[] {};
                                        var k = new int[] {  1 };
                                        Action l = () => {; };
                                        var s = $"{a}";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: a glued brace inside an interpolation that has to stay on one line is reported
    /// with C# 10 as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-005")]
    public async Task SpecExampleBracesInAOneLineInterpolationAreReportedInCSharp10()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int N(Action f)
                                    {
                                        return 1;
                                    }

                                    void M(int i)
                                    {
                                        var a = $"{N(() => {|RH6009:{|}i++; })}";
                                        var b = $"{new {|RH6009:{|}X = 1 }.X}";
                                        var c = $"{N(() => {; })}";
                                        var d = $"{i}";
                                    }
                                }
                                """;

        await Verify(testData, static test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that the brace of a type, namespace, or extension block body glued to the token behind it is reported once and
    /// that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C @int F; }", DisplayName = "Class body")]
    [DataRow("struct S @int F; }", DisplayName = "Struct body")]
    [DataRow("interface I @void M(); }", DisplayName = "Interface body")]
    [DataRow("record R @int F; }", DisplayName = "Record body")]
    [DataRow("enum E @A }", DisplayName = "Enum body")]
    [DataRow("namespace N @class C; }", DisplayName = "Namespace body")]
    [DataRow("static class C { extension(string s) @public int L => 1; } }", DisplayName = "Extension block body")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task GluedBraceOfATypeOrNamespaceBodyIsReportedAndFixed(string code)
    {
        await VerifyGluedBraceIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that the brace of an accessor list or of the body of an accessor, a method, or another function glued to the
    /// token behind it is reported once and that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int P @get; set; } }", DisplayName = "Accessor list")]
    [DataRow("class C { int P { get @return 1; } } }", DisplayName = "Accessor body")]
    [DataRow("class C { event System.Action E @add { } remove { } } }", DisplayName = "Event accessor list")]
    [DataRow("class C { void M() @M(); } }", DisplayName = "Method body")]
    [DataRow("class C { void M() { void L() @M(); } } }", DisplayName = "Local function body")]
    [DataRow("class C { System.Action F = () => @F2(); }; static void F2() { } }", DisplayName = "Lambda body")]
    [DataRow("class C { System.Action F = delegate @F2(); }; static void F2() { } }", DisplayName = "Anonymous method body")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task GluedBraceOfAMemberOrFunctionBodyIsReportedAndFixed(string code)
    {
        await VerifyGluedBraceIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that the brace of a block or a <c>switch</c> statement inside a method glued to the token behind it is reported
    /// once and that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { void M() { if (true) @M(); } } }", DisplayName = "if body")]
    [DataRow("class C { void M() { try @M(); } finally @M(); } } }", DisplayName = "try and finally bodies")]
    [DataRow("class C { void M() { checked @M(); } } }", DisplayName = "checked statement")]
    [DataRow("class C { void M() { @M(); } } }", DisplayName = "Nested block")]
    [DataRow("class C { void M(int a) { switch (a) @case 1: break; } } }", DisplayName = "switch statement")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task GluedBraceOfAStatementIsReportedAndFixed(string code)
    {
        await VerifyGluedBraceIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that the brace of an array, object, or collection initializer, of an anonymous object, or of a <c>with</c>
    /// initializer glued to the token behind it is reported once and that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object F = new int[] @1 }; }", DisplayName = "Array creation")]
    [DataRow("class C { object F = new[] @1 }; }", DisplayName = "Implicitly typed array creation")]
    [DataRow("class C { int[] F = @1 }; }", DisplayName = "Array value written as braces")]
    [DataRow("class C { void M() { System.Span<int> s = stackalloc int[] @1 }; } }", DisplayName = "Stack allocation")]
    [DataRow("class C { public int X; object F = new C @X = 1 }; }", DisplayName = "Object initializer")]
    [DataRow("class C { object F = new System.Collections.Generic.List<int> @1 }; }", DisplayName = "Collection initializer")]
    [DataRow("class C { object F = new @X = 1 }; }", DisplayName = "Anonymous object")]
    [DataRow("record R(int X) { R M() => this with @X = 1 }; }", DisplayName = "with initializer")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task GluedBraceOfAnInitializerIsReportedAndFixed(string code)
    {
        await VerifyGluedBraceIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that the brace of a switch expression or a property pattern glued to the token behind it is reported once and
    /// that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a) => a switch @_ => 1 }; }", DisplayName = "Switch expression")]
    [DataRow("class C { bool M(object o) => o is string @Length: 1 }; }", DisplayName = "Property pattern")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task GluedBraceOfASwitchExpressionOrAPropertyPatternIsReportedAndFixed(string code)
    {
        await VerifyGluedBraceIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that a brace glued to an operator, a parenthesis, a string literal, or a bracket behind it is reported once and
    /// that the fix inserts one space behind it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for each reported brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object F = new[] @-1 }; }", DisplayName = "Prefix operator behind the brace")]
    [DataRow("class C { object F = new[] @(1, 2) }; }", DisplayName = "Parenthesis behind the brace")]
    [DataRow("class C { object F = new[] @\"x\" }; }", DisplayName = "String literal behind the brace")]
    [DataRow("class C { object F = new System.Collections.Generic.Dictionary<int, int> @[1] = 2 }; }", DisplayName = "Bracket behind the brace")]
    [DataRow("class C { object F = new[] @..1 }; }", DisplayName = "Range behind the brace")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task BraceGluedToATokenThatIsNoWordIsReportedAndFixed(string code)
    {
        await VerifyGluedBraceIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that a brace followed by a semicolon, by a closing brace, by whitespace of any width, by a line break, or by a
    /// comment is not reported for that side
    /// </summary>
    /// <param name="gap">The text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(";", DisplayName = "Semicolon")]
    [DataRow("; ;", DisplayName = "Two semicolons")]
    [DataRow("/* c */M();", DisplayName = "Comment")]
    [DataRow("/** c */M();", DisplayName = "Documentation comment")]
    [DataRow("// c", DisplayName = "Comment that ends the line")]
    [DataRow("  M();", DisplayName = "Two spaces")]
    [DataRow("\tM();", DisplayName = "Tab")]
    [DataRow("\fM();", DisplayName = "Form feed")]
    [DataRow("\n#pragma warning disable CS0168\n        M();", DisplayName = "Directive")]
    [Requirement("RH6009-005")]
    [Requirement("SHARED-SPACING-001")]
    public async Task BraceThatNeedsNoSpaceBehindItIsNotReported(string gap)
    {
        var testData = $$"""
                         class C
                         {
                             void M()
                             {{{gap}}
                             }
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a closing brace directly behind the brace is not reported, whether the pair is empty or a nested pair
    /// follows
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-005")]
    public async Task EmptyPairIsNotReported()
    {
        await Verify("class C { object F = new int[] {}; object G = new int[,] { {}}; bool M(object o) => o is {}; void N() {} }");
    }

    /// <summary>
    /// Verifies the example of the requirement: one Fix All application writes one space on every side that lacks it, exactly one
    /// into the gap two braces share, and none in front of a semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleTheFixInsertsTheMissingSpaces(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int P{|RH6009:{|} get; set; }

                                  void M(object o){|RH6009:{|}
                                      var x = new int[]{|RH6009:{|}1 };
                                      var y = new int[] {|RH6009:{|}1 };
                                      var z = new int[,]{|RH6009:{|}{|RH6009:{|}1, 2 }, {|RH6009:{|}3, 4 } };
                                      Action a = () =>{|RH6009:{|}; };
                                      var s = $"{new int[]{|RH6009:{|}1 }.Length}";
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       int P { get; set; }

                                       void M(object o) {
                                           var x = new int[] { 1 };
                                           var y = new int[] { 1 };
                                           var z = new int[,] { { 1, 2 }, { 3, 4 } };
                                           Action a = () => {; };
                                           var s = $"{new int[] { 1 }.Length}";
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that three opening braces in a row are each reported and that one Fix All application writes one space into each
    /// gap
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllWritesOneSpaceIntoEachGapOfThreeBracesInARow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  object F = new int[,,] {|RH6009:{|}{|RH6009:{|}{|RH6009:{|}1, 2 } } };
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       object F = new int[,,] { { { 1, 2 } } };
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fixes of two adjacent braces leave one space in their gap in either order, and that the fix of one of
    /// them writes only the spaces at its own sides
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-004")]
    public async Task FixesOfTwoAdjacentBracesLeaveOneSpaceInEitherOrder()
    {
        const string source = "class C { object F = new int[,]{{1, 2 } }; }";
        const string fixedSource = "class C { object F = new int[,] { { 1, 2 } }; }";

        Assert.AreEqual("class C { object F = new int[,] { {1, 2 } }; }",
                        await TryApplyCodeFixAtAsync(source, RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, OuterBrace));
        Assert.AreEqual("class C { object F = new int[,]{ { 1, 2 } }; }",
                        await TryApplyCodeFixAtAsync(source, RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, InnerBrace));
        Assert.AreEqual(fixedSource,
                        await ApplyCodeFixesAtInOrderAsync(source,
                                                           RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                           OuterBrace,
                                                           InnerBrace));
        Assert.AreEqual(fixedSource,
                        await ApplyCodeFixesAtInOrderAsync(source,
                                                           RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                           InnerBrace,
                                                           OuterBrace));

        static Location OuterBrace(SyntaxNode root)
        {
            return GetInitializerBrace(root, 0);
        }

        static Location InnerBrace(SyntaxNode root)
        {
            return GetInitializerBrace(root, 1);
        }

        static Location GetInitializerBrace(SyntaxNode root, int index)
        {
            return root.DescendantNodes().OfType<InitializerExpressionSyntax>().ElementAt(index).OpenBraceToken.GetLocation();
        }
    }

    /// <summary>
    /// Verifies that a brace that misses the space in front of it and stands in front of a semicolon is reported once, and that
    /// the fix writes no space in front of the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    [Requirement("RH6009-003")]
    [Requirement("RH6009-004")]
    public async Task FixWritesNoSpaceInFrontOfASemicolon()
    {
        await Verify("class C { System.Action F = () =>{|RH6009:{|}; }; }", "class C { System.Action F = () => {; }; }");
    }

    /// <summary>
    /// Verifies that the fix writes the missing spaces of braces in a one-line interpolation, which stays on its line, in C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    public async Task FixInsertsTheSpaceInAOneLineInterpolationInCSharp10()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int N(Action f)
                                    {
                                        return 1;
                                    }

                                    void M(int i)
                                    {
                                        var a = $"{N(() => {|RH6009:{|}i++; })}";
                                        var b = $"{new {|RH6009:{|}X = 1 }.X}";
                                        var c = $"{N(() => {; })}";
                                        var d = $"{i}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     static int N(Action f)
                                     {
                                         return 1;
                                     }

                                     void M(int i)
                                     {
                                         var a = $"{N(() => { i++; })}";
                                         var b = $"{new { X = 1 }.X}";
                                         var c = $"{N(() => {; })}";
                                         var d = $"{i}";
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, static test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the example of the requirement: a comment on one side of a brace does not keep the other side from being
    /// reported, and the fix writes the space on that other side only, in an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6009-006")]
    [Requirement("SHARED-SPACING-002")]
    public async Task SpecExampleACommentOnOneSideLeavesTheOtherSideReportedAndFixed(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M() => $"""
                                      {new int[]/* c */{|RH6009:{|}1 }.Length}
                                      {new int[]{|RH6009:{|}/* c */ 1 }.Length}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M() => $"""
                                           {new int[]/* c */{ 1 }.Length}
                                           {new int[] {/* c */ 1 }.Length}
                                           """;
                                   }
                                   """";

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the requirement: a comment on the line of the brace outside such a string leaves the brace
    /// reported and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-006")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleACommentOnTheLineOfTheBraceWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  int P/* c */{|RH6009:{|}get; set; }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int First{|#0:{|} get; set; }
                                    int Second{|#1:{|} get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int First { get; set; }
                                     int Second { get; set; }
                                 }
                                 """;

        // Two properties on adjacent lines each carry their own unspaced opening brace; the fixes only insert a
        // space at their own brace's boundary, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}