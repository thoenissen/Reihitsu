using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer"/> and <see cref="RH5008ReturnStatementsShouldBePrecededByABlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzerTests : BatchCodeFixTestsBase<RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer, RH5008ReturnStatementsShouldBePrecededByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies diagnostics are reported when a return statement directly follows another statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    [Requirement("RH5008-002")]
    public async Task VerifyDiagnosticForReturnStatementWithoutPrecedingBlankLine()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;
                                        {|#0:return|} value;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5008
                                 {
                                     public int Execute()
                                     {
                                         var value = 1;

                                         return value;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement already has a preceding blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    public async Task VerifyNoDiagnosticForReturnStatementWithPrecedingBlankLine()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;

                                        return value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement follows a case label
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    public async Task VerifyNoDiagnosticForReturnStatementAfterCaseLabel()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        switch (1)
                                        {
                                            case 1:
                                                return 1;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a diagnostic is reported when a comment line (rather than a whitespace-only blank line) directly
    /// precedes the return statement, matching the formatter's whitespace-only blank-line definition
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    public async Task VerifyDiagnosticForReturnStatementWhenCommentLineDirectlyPrecedesIt()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;
                                        // Comment before return
                                        {|#0:return|} value;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5008
                                 {
                                     public int Execute()
                                     {
                                         var value = 1;

                                         // Comment before return
                                         return value;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a whitespace-only blank line directly precedes a comment that
    /// itself precedes the return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    public async Task VerifyNoDiagnosticForReturnStatementWhenBlankLineThenCommentPrecedesIt()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;

                                        // Comment before return
                                        return value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when the line immediately preceding the return statement is a
    /// preprocessor directive, which acts as a transparent boundary rather than ordinary preceding content
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticForReturnStatementDirectlyAfterPreprocessorDirective()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;
                                #pragma warning disable CS0219
                                        return value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when the return statement directly follows an <c>#endif</c> directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticForReturnStatementDirectlyAfterEndIfDirective()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;
                                #if true
                                        value++;
                                #endif
                                        return value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a while statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedWhileBody()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute(bool condition)
                                    {
                                        var value = 1;

                                        while (condition)
                                            return value;

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a for statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedForBody()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        for (var index = 0; index < 10; index++)
                                            return index;

                                        return -1;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a foreach statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedForeachBody()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                internal class RH5008
                                {
                                    public int Execute(IEnumerable<int> values)
                                    {
                                        foreach (var value in values)
                                            return value;

                                        return -1;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a using statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedUsingBody()
    {
        const string testCode = """
                                using System;

                                internal class RH5008
                                {
                                    public int Execute(IDisposable resource)
                                    {
                                        using (resource)
                                            return 1;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a lock statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedLockBody()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    private readonly object _gate = new();

                                    public int Execute()
                                    {
                                        lock (_gate)
                                            return 1;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a fixed statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedFixedBody()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    private readonly byte[] _data = new byte[1];

                                    public unsafe int Execute()
                                    {
                                        fixed (byte* pointer = _data)
                                            return *pointer;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement directly follows an else keyword without braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedElseBody()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute(bool condition)
                                    {
                                        if (condition)
                                        {
                                            return 1;
                                        }
                                        else
                                            return 0;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a return statement is the unbraced embedded body of a do statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForReturnStatementAsEmbeddedDoBody()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute(bool condition)
                                    {
                                        do
                                            return 1;
                                        while (condition);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the shared same-line code fix uses the return statement's syntax depth rather than the physical
    /// indentation of earlier code on the line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifySameLineFixUsesReturnStatementSyntaxDepth()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    public int Execute() { var value = 1; {|#0:return|} value; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5008
                                 {
                                     public int Execute() { var value = 1;

                                         return value; }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config => config.NumberOfIncrementalIterations = 1,
                     Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a statement which the shared statement blank-line fix moves off the line of its section's <c>case</c>
    /// label, which a preceding statement shares, takes the column one level below that label's line inside an object
    /// initializer for RH5008 as for RH5029, so every rule of <c>StatementShouldBePrecededByABlankLineCodeFixProviderBase</c>
    /// gives the same column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenPrecedingStatementSharesIt()
    {
        const string testCode = """
                                internal class RH5008
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 0: Method(1); {|#0:return|};
                                            }
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5008
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 0: Method(1);

                                                     return;
                                             }
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a return statement after a statement is reported, including a return that ends a switch section, while a return that is the first statement of its section is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    [Requirement("RH5008-002")]
    public async Task VerifyDiagnosticForReturnAfterStatementAndForReturnEndingSwitchSection()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                        {|#0:return|} a;
                                    }

                                    int N(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                return a;
                                            default:
                                                a++;
                                                {|#1:return|} 0;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++;

                                         return a;
                                     }

                                     int N(int a)
                                     {
                                         switch (a)
                                         {
                                             case 1:
                                                 return a;
                                             default:
                                                 a++;

                                                 return 0;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a return statement that ends a switch section after another statement of that section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5008-001")]
    [Requirement("RH5008-002")]
    public async Task VerifyDiagnosticForReturnStatementEndingSwitchSection()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        switch (a)
                                        {
                                            default:
                                                a++;
                                                {|#0:return|} 0;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         switch (a)
                                         {
                                             default:
                                                 a++;

                                                 return 0;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// return statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentStartingReturnLine()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                        /* block */ {|RH5008:return|} a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++;

                                         /* block */ return a;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// return statement's line under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentStartingReturnLineWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                        /* block */ {|RH5008:return|} a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++;

                                         /* block */ return a;
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode),
                     NormalizeToCarriageReturnLineFeed(fixedCode),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies a <c>return</c> statement inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while a <c>return</c> statement that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; return a; })} b";

                                    string N() => $@"x {$"a {F(() => { var a = 1; return a; })} b"} y";

                                    int O()
                                    {
                                        var a = 1;
                                        {|RH5008:return|} $"{a}".Length;
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; {|RH5008:return|} a; })} b";

                                    string N() => $@"x {$"a {F(() => { var a = 1; {|RH5008:return|} a; })} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { var a = 1; {|RH5008:return|} a; })} b";

                                    string P() => @$"a {F(() => { var a = 1; {|RH5008:return|} a; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement inside the expression of an interpolation of a non-verbatim interpolated string
    /// with an alignment or a format clause is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideAnInterpolationWithAnAlignmentOrFormatClauseIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; return a; }),10} b";

                                    string N() => $"a {F(() => { var a = 1; return a; }):D3} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement inside the expression of an interpolation of a non-verbatim interpolated string
    /// with an alignment or a format clause is reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideAnInterpolationWithAnAlignmentOrFormatClauseIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; {|RH5008:return|} a; }),10} b";

                                    string N() => $"a {F(() => { var a = 1; {|RH5008:return|} a; }):D3} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement inside an interpolation of a non-verbatim interpolated string is not reported when
    /// the code is compiled with a language version earlier than C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp10()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; return a; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp7_3)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement in the block of an anonymous method inside an interpolation of a non-verbatim
    /// interpolated string is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementInsideAnAnonymousMethodInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(delegate { var a = 1; return a; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a <c>return</c> statement behind a block comment inside an interpolation of a non-verbatim interpolated string
    /// is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task ReturnStatementBehindACommentInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; /* c */ return a; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the SHARED-STMT-006 example for <c>return</c> statements: the fix inserts the blank line behind the pragma
    /// directive that opens the gap, above the comment below it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task SpecExampleFixInsertsBlankLineBehindPragmaDirectiveThatOpensTheGap(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168
                                        // result
                                        {|RH5008:return|} a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++;
                                 #pragma warning disable CS0168

                                         // result
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the <c>#endif</c> of a conditional group whose branch the build does
    /// not compile, above the comment in front of the <c>return</c> statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindEndIfOfInactiveConditionalGroup(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                #if NEVER
                                        a--;
                                #endif
                                        // result
                                        {|RH5008:return|} a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++;
                                 #if NEVER
                                         a--;
                                 #endif

                                         // result
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>///</c> or <c>/** */</c> comment behind the statement before stays on that statement's line, with the blank line
    /// below it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DocumentationCommentBehindTheStatementBeforeStaysOnItsLine()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++; /// one
                                             /// two
                                        {|RH5008:return|} a;
                                    }

                                    int N(int a)
                                    {
                                        a++; /** three */
                                        {|RH5008:return|} a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++; /// one
                                              /// two

                                         return a;
                                     }

                                     int N(int a)
                                     {
                                         a++; /** three */

                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                #pragma warning disable CS0162

                                internal class RH5008
                                {
                                    public int Execute()
                                    {
                                        var value = 1;
                                        {|#0:return|} value;
                                        {|#1:return|} value + 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #pragma warning disable CS0162

                                 internal class RH5008
                                 {
                                     public int Execute()
                                     {
                                         var value = 1;

                                         return value;

                                         return value + 1;
                                     }
                                 }
                                 """;

        // The second return is unreachable code, kept alive only to exercise Fix All on two adjacent occurrences
        // in the same block; the pragma at file top suppresses CS0162 without touching either occurrence
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}