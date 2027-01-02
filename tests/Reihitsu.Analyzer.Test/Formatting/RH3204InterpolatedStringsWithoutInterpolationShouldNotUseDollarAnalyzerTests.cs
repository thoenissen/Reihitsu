using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer"/> and <see cref="RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzerTests : BatchCodeFixTestsBase<RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer, RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that standard interpolated strings without interpolation are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-002")]
    [Requirement("RH3204-003")]
    public async Task VerifyStandardInterpolatedStringWithoutInterpolationIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var message = {|#0:$"System ready"|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var message = "System ready";
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that verbatim interpolated strings without interpolation are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-002")]
    [Requirement("RH3204-003")]
    public async Task VerifyVerbatimInterpolatedStringWithoutInterpolationIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var path = {|#0:$@"C:\Users\John"|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var path = @"C:\Users\John";
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that verbatim interpolated strings with reversed prefix are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-002")]
    [Requirement("RH3204-003")]
    public async Task VerifyReversedVerbatimInterpolatedStringWithoutInterpolationIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var path = {|#0:@$"C:\Users\John"|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var path = @"C:\Users\John";
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that raw interpolated strings with single $ and no interpolation are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-002")]
    [Requirement("RH3204-003")]
    public async Task VerifyRawInterpolatedStringSingleDollarWithoutInterpolationIsDetectedAndFixed()
    {
        const string testData = """"
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var text = {|#0:$"""
                                        hello
                                        world
                                        """|};
                                    }
                                }
                                """";
        const string fixedData = """"
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var text = """
                                         hello
                                         world
                                         """;
                                     }
                                 }
                                 """";

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that escaped braces are unescaped when the dollar marker is removed, preserving the runtime value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-003")]
    public async Task VerifyInterpolatedStringWithEscapedBracesIsFixedWithoutChangingValue()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var message = {|#0:$"a {{b}}"|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var message = "a {b}";
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that escaped braces are unescaped when the dollar marker is removed from a verbatim interpolated string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-003")]
    public async Task VerifyVerbatimInterpolatedStringWithEscapedBracesIsFixedWithoutChangingValue()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var message = {|#0:$@"a {{b}}"|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var message = @"a {b}";
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an interpolated string used as a method argument is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-002")]
    [Requirement("RH3204-003")]
    public async Task VerifyInterpolatedStringAsMethodArgumentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method(string message)
                                    {
                                        Method({|#0:$"Copy files"|});
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method(string message)
                                     {
                                         Method("Copy files");
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that interpolated strings with interpolation holes are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    public async Task VerifyInterpolatedStringWithInterpolationIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var name = "Alice";
                                        var message = $"Hello, {name}";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an explicitly string-typed target without interpolation is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-003")]
    public async Task VerifyStringTypedTargetWithoutInterpolationIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        string message = {|#0:$"System ready"|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         string message = "System ready";
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an interpolated string converted to <see cref="System.FormattableString"/> is not flagged, because
    /// removing the marker would break the conversion (CS0029)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    public async Task VerifyFormattableStringTargetIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        System.FormattableString value = $"no holes here";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an interpolated string converted to <see cref="System.IFormattable"/> is not flagged, because
    /// removing the marker would break the conversion (CS0029)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    public async Task VerifyFormattableInterfaceTargetIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        System.IFormattable value = $"no holes here";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an interpolated string bound to a <see cref="System.FormattableString"/> parameter is not flagged,
    /// because removing the marker would break overload resolution or fail to compile
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    public async Task VerifyFormattableStringArgumentIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        Consume($"no holes here");
                                    }

                                    private static void Consume(System.FormattableString value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies regular, verbatim, and raw interpolated strings without interpolation are reported over the whole
    /// string when converted to <c>string</c>, while strings with interpolation or converted to
    /// <c>FormattableString</c>, <c>IFormattable</c>, or <c>object</c> are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-001")]
    [Requirement("RH3204-002")]
    public async Task InterpolatedStringsWithoutInterpolationAreReportedOnlyWhenConvertedToString()
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = $"text";
                                        var b = $@"C:\a";
                                        var c = $$"""a {b}""";
                                        Console.WriteLine($"x");
                                        var d = $"{x}";
                                        FormattableString e = $"text";
                                        IFormattable f = $"text";
                                        object g = $"text";
                                    }
                                }
                                """";

        // The source holds no markup, because the markup parser reads "$$" as a position marker
        await Verify(testData,
                     static test => test.TestState.MarkupHandling = MarkupMode.None,
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(7, 17, 7, 24),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(8, 17, 8, 25),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(9, 17, 9, 30),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(10, 27, 10, 31));
    }

    /// <summary>
    /// Verifies the fix removes every <c>$</c>, keeps <c>@</c>, unescapes braces only outside raw strings, and keeps
    /// the comment above the string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3204-003")]
    public async Task FixWritesTheLiteralWithTheSameValue()
    {
        const string testData = """"
                                class C
                                {
                                    void M()
                                    {
                                        var a = $"text";
                                        var b = $@"C:\a";
                                        var c = @$"C:\a";
                                        var d = $"a {{b}}";
                                        var e = $"""text""";
                                        var f = $$"""a {b}""";
                                        var g =
                                            // x
                                            $"text";
                                    }
                                }
                                """";

        const string resultData = """"
                                  class C
                                  {
                                      void M()
                                      {
                                          var a = "text";
                                          var b = @"C:\a";
                                          var c = @"C:\a";
                                          var d = "a {b}";
                                          var e = """text""";
                                          var f = """a {b}""";
                                          var g =
                                              // x
                                              "text";
                                      }
                                  }
                                  """";

        // The source holds no markup, because the markup parser reads "$$" as a position marker
        await Verify(testData,
                     resultData,
                     static test =>
                            {
                                test.TestState.MarkupHandling = MarkupMode.None;
                                test.FixedState.MarkupHandling = MarkupMode.None;
                            },
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(5, 17, 5, 24),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(6, 17, 6, 25),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(7, 17, 7, 25),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(8, 17, 8, 27),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(9, 17, 9, 28),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(10, 17, 10, 30),
                     Diagnostic(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId).WithSpan(13, 13, 13, 20));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var a = {|#0:$"first"|};
                                        var b = {|#1:$"second"|};
                                        var c = "third";
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var a = "first";
                                         var b = "second";
                                         var c = "third";
                                     }
                                 }
                                 """;

        // Two adjacent interpolated string literals without interpolation, each replaced by a whole-node swap,
        // so the second fix's replacement is unaffected by the first occurrence's own replacement
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer.DiagnosticId,
                                              MessageFormat,
                                              2));
    }

    #endregion // BatchCodeFixTestsBase
}