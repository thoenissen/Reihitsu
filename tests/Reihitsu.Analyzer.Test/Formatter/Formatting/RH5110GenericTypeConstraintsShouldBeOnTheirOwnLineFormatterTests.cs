using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests : FormatterTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter moves generic constraints onto their own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example<T> where T : class
                             {
                                 public int Bar { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example<T>
                                     where T : class
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId,
                                                 1,
                                                 27,
                                                 1,
                                                 32,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter moves a wrapped constraint clause onto its own line and lays out its constraints one
    /// per line, aligned under the first constraint, so the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolationWithWrappedConstraints()
    {
        const string input = """
                             internal class Example<T> where T : class,
                                 new()
                             {
                                 public int Bar { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example<T>
                                     where T : class,
                                               new()
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId,
                                                 1,
                                                 27,
                                                 1,
                                                 32,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter moves a clause whose type parameter is wrapped below <c>where</c> onto its own line and joins
    /// the type parameter onto the keyword's line, so the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public async Task VerifyFormatterJoinsTypeParameterWrappedBelowWhere()
    {
        const string input = """
                             internal class Example<T> where
                                 T : class
                             {
                                 public int Bar { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example<T>
                                     where T : class
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId,
                                                 1,
                                                 27,
                                                 1,
                                                 32,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that a constraint clause behind a comment that starts its line in the constraint column is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyConstraintBehindLeadingCommentInConstraintColumnIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void N<T>()
                                        /* c */ where T : class
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter moves the clauses of an extension block onto their own lines, so the rule no longer reports
    /// them, and keeps that output on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-023")]
    public async Task VerifyFormatterFixesExtensionBlockViolation()
    {
        const string input = """
                             static class E
                             {
                                 extension<T, U>((T, U) pair) {|RH5110:where|} T : class where U : struct
                                 {
                                     public T First => pair.Item1;
                                 }
                             }
                             """;
        const string fixedData = """
                                 static class E
                                 {
                                     extension<T, U>((T, U) pair)
                                         where T : class
                                         where U : struct
                                     {
                                         public T First => pair.Item1;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter's layout of an extension block behind a block comment on its line, with the clause one level
    /// deeper than that line, stays as written and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyFormattedExtensionBlockBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                static class E
                                {
                                    /* c */ extension<T>(T value)
                                        where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter moves the clause of an extension block behind a block comment on its line one level deeper
    /// than that line, and that neither the input nor the output is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("FMT-BREAK-023")]
    public async Task VerifyFormatterOutputOfAnExtensionBlockBehindABlockCommentOnItsLineIsNotReported()
    {
        const string input = """
                             static class E
                             {
                                 /* c */ extension<T>(T value) where T : class
                                 {
                                     public T Get => value;
                                 }
                             }
                             """;
        const string fixedData = """
                                 static class E
                                 {
                                     /* c */ extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter's layout of a method behind a block comment on its line, with the clause one level deeper than
    /// that line, stays as written and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyFormattedMethodBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    /* c */ internal void Method<T>()
                                        where T : class
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that an extension block behind the last line of a multi-line comment that the field in front owns, with the clause one
    /// level deeper than that line, is not reported. The formatter refuses the shape, so its layout stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyExtensionBlockBehindTheLastLineOfAMultiLineCommentIsNotReported()
    {
        const string testData = """
                                static class E
                                {
                                    static int _b; /* x
                                    y */ extension<T>(T value)
                                        where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a method behind the last line of a multi-line comment that the field in front owns, with the clause one
    /// level deeper than that line, is not reported. The formatter refuses the shape, so its layout stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyMethodBehindTheLastLineOfAMultiLineCommentIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                    y */ internal void Method<T>()
                                        where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nested class behind the last line of a multi-line comment that the field in front owns, with the clause one
    /// level deeper than that line, is not reported. The formatter refuses the shape, so its layout stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyClassBehindTheLastLineOfAMultiLineCommentIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                    y */ internal class Example<T>
                                        where T : class
                                    {
                                        private T _value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the formatter moves the clause of a local function behind its own label one level deeper than the label's
    /// line, and that neither the input nor the output is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("FMT-BREAK-023")]
    public async Task VerifyFormatterOutputOfALocalFunctionBehindItsLabelIsNotReported()
    {
        const string input = """
                             internal class Container
                             {
                                 internal void Method()
                                 {
                                     L: void Local<T>() where T : class
                                     {
                                     }

                                     goto L;
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Container
                                 {
                                     internal void Method()
                                     {
                                         L: void Local<T>()
                                             where T : class
                                         {
                                         }

                                         goto L;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter moves the clause of a local function behind its own label and a block comment one level
    /// deeper than that line, and that neither the input nor the output is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("FMT-BREAK-023")]
    public async Task VerifyFormatterOutputOfALocalFunctionBehindItsLabelAndABlockCommentIsNotReported()
    {
        const string input = """
                             internal class Container
                             {
                                 internal void Method()
                                 {
                                     L: /* c */ void Local<T>() where T : class
                                     {
                                     }

                                     goto L;
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Container
                                 {
                                     internal void Method()
                                     {
                                         L: /* c */ void Local<T>()
                                             where T : class
                                         {
                                         }

                                         goto L;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter moves the clause of a local function behind its own label, with a block comment in front of
    /// that label, one level deeper than that line, and that neither the input nor the output is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("FMT-BREAK-023")]
    public async Task VerifyFormatterOutputOfALocalFunctionBehindItsLabelBehindABlockCommentIsNotReported()
    {
        const string input = """
                             internal class Container
                             {
                                 internal void Method()
                                 {
                                     /* c */ L: void Local<T>() where T : class
                                     {
                                     }

                                     goto L;
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Container
                                 {
                                     internal void Method()
                                     {
                                         /* c */ L: void Local<T>()
                                             where T : class
                                         {
                                         }

                                         goto L;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter moves the reported constraint clauses of record structs onto lines of their own, on which the
    /// analyzer reports nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("FMT-BREAK-023")]
    [Requirement("FMT-INDENT-017")]
    public async Task VerifyFormatterFixesRecordStructViolations()
    {
        const string input = """
                             record struct R<T> {|RH5110:where|} T : class;

                             record struct S<T>(T Value)
                             {|RH5110:where|} T : struct
                             {
                                 public bool Has => true;
                             }

                             record struct E<T> {|RH5110:where|} T : class {
                                 public bool Has => true;
                             }
                             """;
        const string fixedData = """
                                 record struct R<T>
                                     where T : class;

                                 record struct S<T>(T Value)
                                     where T : struct
                                 {
                                     public bool Has => true;
                                 }

                                 record struct E<T>
                                     where T : class
                                 {
                                     public bool Has => true;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}