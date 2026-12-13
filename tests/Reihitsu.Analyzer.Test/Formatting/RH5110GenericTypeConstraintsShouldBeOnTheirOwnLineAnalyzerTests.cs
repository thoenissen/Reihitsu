using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the change doc's example: a block comment between a method's return type and its name withholds the fix, because
    /// the formatter refuses the method (FMT-UNSUP-017), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNoFixIsOfferedForACommentBetweenTheReturnTypeAndTheName(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void /* d */ M<U>() {|RH5110:where|} U : struct
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that correctly formatted generic constraints do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    public async Task VerifyNoDiagnosticsWhenGenericConstraintsAreFormattedCorrectly()
    {
        const string testData = """
                                internal class Example<T>
                                    where T : class
                                {
                                }

                                internal struct ExampleStruct<T>
                                    where T : struct
                                {
                                }

                                internal interface IExample<T>
                                    where T : class
                                {
                                }

                                internal delegate void ExampleDelegate<T>()
                                    where T : class;

                                internal record ExampleRecord<T>(T Value)
                                    where T : class;

                                internal class Container
                                {
                                    internal void Method<TKey, TValue>()
                                        where TKey : notnull
                                        where TValue : class
                                    {
                                        void Local<TLocal>()
                                            where TLocal : class
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that class generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyClassConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example<T> {|#0:where|} T : class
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that struct generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyStructConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal struct ExampleStruct<T>
                                {|#0:where|} T : struct
                                {
                                    public int Bar { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal struct ExampleStruct<T>
                                     where T : struct
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that interface generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyInterfaceConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal interface IExample<T> {|#0:where|} T : class
                                {
                                    public int Bar { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal interface IExample<T>
                                     where T : class
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that delegate generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyDelegateConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal delegate void ExampleDelegate<T>()
                                {|#0:where|} T : class;
                                """;
        const string fixedData = """
                                 internal delegate void ExampleDelegate<T>()
                                     where T : class;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that record generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyRecordConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal record ExampleRecord<T>(T Value) {|#0:where|} T : class;
                                """;
        const string fixedData = """
                                 internal record ExampleRecord<T>(T Value)
                                     where T : class;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that method generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-002")]
    [Requirement("RH5110-003")]
    public async Task VerifyMethodConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Container
                                {
                                    internal void Method<TKey, TValue>() {|#0:where|} TKey : notnull
                                    where TValue : class
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Container
                                 {
                                     internal void Method<TKey, TValue>()
                                         where TKey : notnull
                                         where TValue : class
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that local function generic constraint on the wrong line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyLocalFunctionConstraintIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Container
                                {
                                    internal void Method()
                                    {
                                        void Local<TLocal>()
                                        {|#0:where|} TLocal : class
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Container
                                 {
                                     internal void Method()
                                     {
                                         void Local<TLocal>()
                                             where TLocal : class
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a constraint clause that starts its own line in another column than one level deeper than the
    /// declaration is detected and moved to that column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyConstraintInWrongColumnIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method<TKey>()
                                            {|#0:where|} TKey : notnull
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method<TKey>()
                                         where TKey : notnull
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a constraint clause at the declaration's own column is reported, although the next clause is
    /// placed correctly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-002")]
    public async Task VerifyConstraintAtDeclarationColumnIsDetected()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method<TKey, TValue>()
                                    {|#0:where|} TKey : notnull
                                        where TValue : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a second constraint clause sharing the line of the first one is reported, although the first
    /// clause is placed correctly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-002")]
    public async Task VerifySecondConstraintSharingLineIsDetected()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method<TKey, TValue>()
                                        where TKey : notnull {|#0:where|} TValue : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that two misplaced clauses of one declaration produce one diagnostic on the first, and that the fix
    /// puts each clause on its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-002")]
    [Requirement("RH5110-003")]
    public async Task VerifyOneDiagnosticIsReportedPerDeclaration()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method<TKey, TValue>() {|#0:where|} TKey : notnull where TValue : class
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method<TKey, TValue>()
                                         where TKey : notnull
                                         where TValue : class
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix puts the constraint clause on its own line under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyMethodConstraintIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method<TKey>() {|#0:where|} TKey : notnull
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method<TKey>()
                                         where TKey : notnull
                                     {
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(fixedData), Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix lays out the constraints of the clauses it moves: a clause wrapped behind a comma becomes one
    /// constraint per line, aligned under the first constraint, and a constraint wrapped behind the colon is joined onto
    /// the colon's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyFixLaysOutWrappedConstraints()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void M<T>() {|#0:where|} T : class,
                                        new()
                                    {
                                    }

                                    void N<T>() {|#1:where|} T :
                                        IDisposable
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class TestClass
                                 {
                                     void M<T>()
                                         where T : class,
                                                   new()
                                     {
                                     }

                                     void N<T>()
                                         where T : IDisposable
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix lays out a partly wrapped clause one constraint per line under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyFixLaysOutWrappedConstraintsWithCrLf()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void M<T>() {|#0:where|} T : class, IDisposable,
                                        new()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class TestClass
                                 {
                                     void M<T>()
                                         where T : class,
                                                   IDisposable,
                                                   new()
                                     {
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(fixedData), Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: the fix is offered where a comment behind the colon keeps its line break, and it lays out the
    /// lines around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyFixIsOfferedWhereCommentBlocksJoin()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void M<T>() {|#0:where|} T : // c
                                        class, new()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void M<T>()
                                         where T : // c
                                                   class,
                                                   new()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: a comment in front of a comma on a later line is a shape the formatter refuses, so the clause
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyNoCodeFixWhereCommentStandsInFrontOfACommaOnALaterLine()
    {
        const string testData = """
                                class C
                                {
                                    void N<T>() {|RH5110:where|} T : class // c
                                        , new()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a directive in front of a comma on a later line withholds the fix as the comment does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyNoCodeFixWhereDirectiveStandsInFrontOfACommaOnALaterLine()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N<T>() {|RH5110:where|} T : IDisposable
                                #if !X
                                        , new()
                                #endif
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the fix is offered where a comment behind the type parameter keeps the colon on its own line, and
    /// that it indents the colon one level deeper than <c>where</c> with the constraints aligned behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyFixIsOfferedWhereCommentKeepsColonOnItsOwnLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void M<T>() {|#0:where|} T // c
                                        : class, new()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void M<T>()
                                         where T // c
                                             : class,
                                               new()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix is offered where a directive behind the colon keeps the first constraint on the next line,
    /// and that it aligns the constraints to the column behind the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyFixIsOfferedWhereDirectiveKeepsFirstConstraintOnNextLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void M<T>() {|#0:where|} T :
                                #if !X
                                        class,
                                #endif
                                        new()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void M<T>()
                                         where T :
                                 #if !X
                                                   class,
                                 #endif
                                                   new()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the change document's example: the fix joins a type parameter wrapped below <c>where</c> onto the keyword's
    /// line, in one application, as whole-document formatting does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-037")]
    public async Task VerifyFixJoinsTheTypeParameterWrappedBelowWhere(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M<T>() {|RH5110:where|}
                                        T : class
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the type parameter of a type's clause wrapped below <c>where</c>, in one application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-037")]
    public async Task VerifyFixJoinsTheTypeParameterOfATypesClauseWrappedBelowWhere(string endOfLine)
    {
        const string testCode = """
                                class D<T> {|RH5110:where|}
                                    T : class
                                {
                                    private T _a;
                                }
                                """;
        const string fixedCode = """
                                 class D<T>
                                     where T : class
                                 {
                                     private T _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that each fix, and Fix All, join the type parameters wrapped below <c>where</c> of two methods in one document
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-037")]
    public async Task VerifyEachFixJoinsTheTypeParametersWrappedBelowWhereOfTwoMethods(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M<T>() {|RH5110:where|}
                                        T : class
                                    {
                                    }

                                    void N<T>() {|RH5110:where|}

                                        T : struct
                                    {
                                    }

                                    void O<T>()
                                        where T : new()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M<T>()
                                         where T : class
                                     {
                                     }

                                     void N<T>()
                                         where T : struct
                                     {
                                     }

                                     void O<T>()
                                         where T : new()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the type parameter below <c>where</c> where a line comment behind the keyword blocks the
    /// join, as whole-document formatting does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-037")]
    public async Task VerifyFixKeepsTheTypeParameterBelowWhereWithACommentBehindIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M<T>() {|RH5110:where|} // c
                                        T : class
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M<T>()
                                         where // c
                                             T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix gives a tight constraint colon the formatter's spacing: one space on each side
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    public async Task VerifyFixSpacesTightConstraintColon()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void M<T>() {|#0:where|} T:class
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a refused comment in a member of the constrained type withholds the fix: the fix formats the
    /// declaration that owns the constraint clause, which the formatter refuses, although the clause holds no refused
    /// shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedWhenTheConstrainedDeclarationHoldsACommentTheFormatterRefuses()
    {
        const string source = """
                              internal class Example<T> {|RH5110:where|} T : class
                              {
                                  private void M()
                                  {
                                      int /* c */ y = 1;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class Container
                              {
                                  internal void Outer<TOuter>() where TOuter : class
                                  {
                                      void Local<TLocal>()
                                      where TLocal : class
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a constraint clause behind a comment that starts its line outside the constraint column is reported, although the <c>where</c> keyword behind the comment reaches the constraint column, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyConstraintBehindMisplacedLeadingCommentIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N<T>()
                                /* c */ {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N<T>()
                                         /* c */ where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a comment that leads the method whose constraint clause the fix lays out stays as
    /// written, with no blank line inserted above it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheDeclaration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a;
                                    // c
                                    void M<T>() {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     // c
                                     void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a method whose constraint clause the fix moves, and which shares its line with a field in front of it,
    /// starts on the next line in the column of that line, and that its constraint clause and its block are laid out from there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAMethodThatSharesItsLineWithAFieldInFrontALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _a; public void M<T>() {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _a;
                                     public void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a method whose constraint clause the fix moves, and which shares its line with a field behind it,
    /// keeps its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAMethodThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public void N<T>() {|RH5110:where|} T : class
                                    {
                                    } private int _c;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public void N<T>()
                                         where T : class
                                     {
                                     }
                                     private int _c;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a generic method behind the continuation of a sibling's initializer, whose chain starts on the line of
    /// that sibling, which begins with a member, gets lines of its own in that line's column, with its constraint clause one
    /// level deeper, and is not reported again, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAMethodBehindTheContinuationOfASiblingsInitializerLinesOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a = 1
                                        + 2; void P<U>() {|RH5110:where|} U : struct
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a = 1
                                         + 2;
                                     void P<U>()
                                         where U : struct
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: a nested class whose constraint clause the fix moves, and which shares its line
    /// with a field in front of it and, across a comment, with a field behind it, gets lines of its own; the comment stays
    /// behind the closing brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a; class D<T> {|RH5110:where|} T : class { int _x; } /* c */ int _b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     class D<T>
                                         where T : class
                                     {
                                         int _x;
                                     } /* c */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the union example of RH5110-001: a constraint clause of a bodiless union on the line of the case-type
    /// list is reported and moved onto its own line in front of the semicolon, and a union whose clause stands on its
    /// own line is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task UnionConstraintClauseOnDeclarationLineIsReportedAndMoved(string endOfLine)
    {
        const string testCode = """
                                union U<T>(T, string) {|RH5110:where|} T : class;

                                union V<T>(T, string)
                                    where T : class
                                {
                                    public int X => 1;
                                }
                                """;

        const string fixedCode = """
                                 union U<T>(T, string)
                                     where T : class;

                                 union V<T>(T, string)
                                     where T : class
                                 {
                                     public int X => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a union with several constraint clauses is reported once, on the first misplaced clause, and that
    /// the fix puts each clause on its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-002")]
    [Requirement("RH5110-003")]
    public async Task UnionWithSeveralConstraintClausesIsReportedOnceAndEachClauseMoved()
    {
        const string testCode = """
                                union W<T1, T2>(T1, T2) {|RH5110:where|} T1 : class where T2 : struct;
                                """;

        const string fixedCode = """
                                 union W<T1, T2>(T1, T2)
                                     where T1 : class
                                     where T2 : struct;
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the constraint clause of a union nested in a class is reported and moved onto its own line, four
    /// spaces right of the union's first token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task NestedUnionConstraintClauseIsReportedAndMoved()
    {
        const string testCode = """
                                public class C
                                {
                                    union N<T>(T, string) {|RH5110:where|} T : class
                                    {
                                        public int X => 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     union N<T>(T, string)
                                         where T : class
                                     {
                                         public int X => 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a union constraint clause on its own line in the right column is not reported behind an end-of-
    /// line comment, and is reported in another column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    public async Task UnionConstraintClauseColumnIsJudgedBehindComment()
    {
        const string testCode = """
                                union U<T>(T, string) // note
                                    where T : class;

                                union V<T>(T, string)
                                  {|RH5110:where|} T : class;
                                """;

        const string fixedCode = """
                                 union U<T>(T, string) // note
                                     where T : class;

                                 union V<T>(T, string)
                                     where T : class;
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a union constraint clause on its own line in the right column is not reported behind a directive
    /// line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    public async Task UnionConstraintClauseBehindDirectiveIsNotReported()
    {
        const string testCode = """
                                union U<T>(T, string)
                                #pragma warning disable CS0168
                                    where T : class;
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies the extension-block example of RH5110-001: a clause on the header line and a clause in the column of
    /// <c>extension</c> are reported, and a clause four spaces right of <c>extension</c> is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    public async Task VerifySpecificationExampleOfExtensionBlocksIsReported()
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }

                                    extension<T>(T[] values)
                                    {|RH5110:where|} T : struct
                                    {
                                        public int Count => values.Length;
                                    }

                                    extension<T>(T? value)
                                        where T : struct
                                    {
                                        public bool Has => value.HasValue;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that fixing the extension blocks of the RH5110-001 example moves each reported clause four spaces right of
    /// <c>extension</c> and leaves the block whose clause already stands there unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockConstraintClausesAreFixed(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }

                                    extension<T>(T[] values)
                                    {|RH5110:where|} T : struct
                                    {
                                        public int Count => values.Length;
                                    }

                                    extension<T>(T? value)
                                        where T : struct
                                    {
                                        public bool Has => value.HasValue;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }

                                     extension<T>(T[] values)
                                         where T : struct
                                     {
                                         public int Count => values.Length;
                                     }

                                     extension<T>(T? value)
                                         where T : struct
                                     {
                                         public bool Has => value.HasValue;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the extension-block example of RH5110-003: an extension block with two clauses on its header line is reported
    /// once, on the first clause, and the fix puts each clause on its own line in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-002")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfAnExtensionBlockIsFixed(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T, U>((T, U) pair) {|RH5110:where|} T : class where U : struct
                                    {
                                        public T First => pair.Item1;
                                    }
                                }
                                """;
        const string fixedCode = """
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

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a clause of an extension block that starts its own line deeper than four spaces right of <c>extension</c>
    /// is reported and moved to that column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task VerifyExtensionBlockConstraintClauseTooDeepIsReportedAndFixed()
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T>(T value)
                                            {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the clause of an extension block declared with a semicolon is reported on its header line and moved onto
    /// its own line in front of the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyConstraintClauseOfASemicolonExtensionBlockIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T>(T value) {|RH5110:where|} T : class;
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     extension<T>(T value)
                                         where T : class;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an extension block's clause behind a comment that starts its line is judged by the comment's column: in
    /// the column four spaces right of <c>extension</c> it is not reported, in the column of <c>extension</c> it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyExtensionBlockConstraintClauseBehindALeadingCommentIsJudgedByTheCommentColumn()
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T>(T value)
                                        /* c */ where T : class
                                    {
                                        public T Get => value;
                                    }

                                    extension<T>(T[] values)
                                    /* c */ {|RH5110:where|} T : struct
                                    {
                                        public int Count => values.Length;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that Fix All on an extension block whose clause is on its header line and a method inside it whose clause is on
    /// its header line moves both clauses, each four spaces right of its declaration's first token
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAllMovesTheClausesOfAnExtensionBlockAndOfAMethodInsideIt(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public void M<U>() {|RH5110:where|} U : T
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public void M<U>()
                                             where U : T
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment between an extension block's closing brace and its semicolon withholds the fix: the block
    /// is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyBlockCommentInFrontOfTheSemicolonOfAnExtensionBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                static class E
                                {
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    } /* c */;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the condition for an extension block: a comment behind its semicolon does not withhold the
    /// fix, which moves the clause, removes the semicolon, and leaves the comment behind the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCommentBehindTheSemicolonOfAnExtensionBlockDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                static class E
                                {
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }; // c
                                }
                                """;
        const string fixedData = """
                                 static class E
                                 {
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     } // c
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a field declaration with several declarators and a directive between them in the constrained type withholds
    /// the fix: the fix formats the declaration that owns the constraint clause, which the formatter refuses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-010")]
    public async Task NoFixIsOfferedWhenTheConstrainedTypeHoldsACombinedFieldWithADirectiveInside()
    {
        const string source = """
                              internal class Example<T> {|RH5110:where|} T : class
                              {
                                  private int _a,
                              #pragma warning disable CS0169
                                      _b;
                              #pragma warning restore CS0169
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a region in front of a combined field of the constrained type does not withhold the fix, which formats the
    /// type and splits the field behind the region as the formatter splits it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-022")]
    public async Task FixSplitsACombinedFieldBehindARegionOfTheConstrainedType()
    {
        const string source = """
                              internal class Example<T> {|RH5110:where|} T : class
                              {
                                  #region Fields

                                  private int _a, _b;

                                  #endregion // Fields
                              }
                              """;

        const string fixedSource = """
                                   internal class Example<T>
                                       where T : class
                                   {
                                       #region Fields

                                       private int _a;
                                       private int _b;

                                       #endregion // Fields
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the change example: a comment behind the constraint clause in front of the arrow withholds the fix, because the
    /// formatter refuses the method the fix formats, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheArrow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  T Make<T>() {|RH5110:where|} T : new() // c
                                      => new T();
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies a constraint clause of a local function inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while a constraint clause of a local function that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-004")]
    public async Task ConstraintClauseInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { int L<T>() where T : class => 1; return L<string>(); })} b";

                                    string Q() => $@"x {$"a {F(() => { int L<T>() where T : class => 1; return L<string>(); })} b"} y";

                                    void N()
                                    {
                                        int L<T>() {|RH5110:where|} T : class => $"{1}".Length;
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a constraint clause of a local function inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-004")]
    public async Task ConstraintClauseInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { int L<T>() {|RH5110:where|} T : class => 1; return L<string>(); })} b";

                                    string Q() => $@"x {$"a {F(() => { int L<T>() {|RH5110:where|} T : class => 1; return L<string>(); })} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a constraint clause of a local function inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-004")]
    public async Task ConstraintClauseInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { int L<T>() {|RH5110:where|} T : class => 1; return L<string>(); })} b";

                                    string P() => @$"a {F(() => { int L<T>() {|RH5110:where|} T : class => 1; return L<string>(); })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the change doc's RH5110 example: fixing a class whose semicolon stands on a line of its own behind its closing
    /// brace also removes that semicolon, as whole-document formatting removes it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindTheClass(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                ;
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     T _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's RH5110 example of a type that holds an enum: the fix formats the whole type, so the members of
    /// the nested enum each start their own line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-BREAK-065")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    enum E { A, B }
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     enum E
                                     {
                                         A,
                                         B
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that fixing a one-line class whose semicolon stands on its brace's line removes that semicolon, as
    /// whole-document formatting removes it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class { T _x; };
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C<T>
                                         where T : class
                                     {
                                         T _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's RH5110 example with a comment between the closing brace and the semicolon: both classes are
    /// reported, and no code fix is offered for either, since a comment stands in front of each class's own semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNoFixIsOfferedForClassesWithACommentInFrontOfTheirSemicolon(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class
                                    {
                                        T _x;
                                    }
                                    // c
                                    ;
                                }

                                class D<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } // c
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a comment on a line of its own between a class's closing brace and its semicolon:
    /// the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfOwnLineCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class
                                    {
                                        T _x;
                                    }
                                    // c
                                    ;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a line comment behind a class's closing brace with the semicolon on the next
    /// line: the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfLineCommentBehindTheBraceIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class D<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } // c
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a block comment between a class's closing brace and its semicolon on the same
    /// line: the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfBlockCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class E<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } /* c */;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a directive between a class's closing brace and its semicolon: the class is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDirectiveInFrontOfTheSemicolonIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class F<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                #if X
                                #endif
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that disabled text between a class's closing brace and its semicolon withholds the fix: the class is reported,
    /// and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDisabledTextInFrontOfTheSemicolonIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class F<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                #if X
                                class G { }
                                #endif
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of the other side of the condition: a comment behind the class's semicolon does not
    /// withhold the fix, which removes the semicolon and leaves the comment behind the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentBehindTheSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class D<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }; // c
                                """;
        const string fixedData = """
                                 class D<T>
                                     where T : class
                                 {
                                     T _x;
                                 } // c
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the other side of the condition: a comment on a line of its own in front of the
    /// semicolon of a class nested inside the fixed class does not withhold the fix, which removes that semicolon and keeps the
    /// comment with the blank line above it, as whole-document formatting gives it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed(string endOfLine)
    {
        const string testData = """
                                class O<T> {|RH5110:where|} T : class
                                {
                                    class I
                                    {
                                        int _x;
                                    }
                                    // c
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class O<T>
                                     where T : class
                                 {
                                     class I
                                     {
                                         int _x;
                                     }

                                     // c
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that fixing a class nested in another class removes the semicolon on a line of its own behind the nested
    /// class's closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixOfNestedClassRemovesItsSemicolon(string endOfLine)
    {
        const string testData = """
                                class O
                                {
                                    class I<T> {|RH5110:where|} T : class { T _x; }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class O
                                 {
                                     class I<T>
                                         where T : class
                                     {
                                         T _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the condition: a class without braces has no semicolon behind a closing brace, so a comment on
    /// a line of its own in front of its semicolon does not withhold the fix, which moves the constraint and keeps the comment and
    /// the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixIsOfferedForAClassWithoutBracesWithACommentInFrontOfItsSemicolon(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                // c
                                ;
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class

                                     // c
                                     ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the condition inside a namespace: a class without braces with a comment on a line of its own
    /// in front of its semicolon is fixed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixIsOfferedForANestedClassWithoutBracesWithACommentInFrontOfItsSemicolon(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class
                                    // c
                                    ;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C<T>
                                         where T : class

                                         // c
                                         ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the condition: a record without braces has no semicolon behind a closing brace, so a directive
    /// in front of its semicolon does not withhold the fix, which moves the constraint and keeps the directives on their lines
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixIsOfferedForARecordWithoutBracesWithADirectiveInFrontOfItsSemicolon(string endOfLine)
    {
        const string testData = """
                                record R<T>(T A) {|RH5110:where|} T : class
                                #if X
                                #endif
                                ;
                                """;
        const string fixedData = """
                                 record R<T>(T A)
                                     where T : class
                                 #if X
                                 #endif
                                     ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the condition: a class without braces has no semicolon behind a closing brace, so disabled text
    /// in front of its semicolon does not withhold the fix, which moves the constraint and leaves the disabled text as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixIsOfferedForAClassWithoutBracesWithDisabledTextInFrontOfItsSemicolon(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                #if X
                                class G { }
                                #endif
                                ;
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 #if X
                                 class G { }
                                 #endif
                                     ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the first example of RH5110-006: a class behind a comment that starts its line, a method behind a documentation
    /// comment, a method and an extension block behind the last line of a multi-line comment that the token in front owns, a
    /// local function behind its label, an extension block behind a comment, and a method and an extension block behind a field
    /// and a comment on their line are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifySpecificationExampleOfDeclarationsBehindACommentOnTheirLineIsNotReported()
    {
        const string testData = """
                                /* c */ class C<T> where T : class
                                {
                                    /** d */ void M<U>()
                                        where U : struct
                                    {
                                    }

                                    int _a; /* a
                                       b */ void N<U>() where U : struct
                                    {
                                    }

                                    void O()
                                    {
                                        L: void F<U>() where U : struct
                                        {
                                        }

                                        goto L;
                                    }

                                    int _b; /* e */ void P<U>() where U : struct
                                    {
                                    }
                                }

                                static class E
                                {
                                    /* c */ extension<T>(T value) where T : class
                                    {
                                        public T Get => value;
                                    }

                                    static int _b; /* x
                                       y */ extension<T>(T[] values) where T : class
                                    {
                                        public int Count => values.Length;
                                    }

                                    static int _c; /* z */ extension<T>(T? value) where T : struct
                                    {
                                        public bool Has => value.HasValue;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a class with a block comment in front of its first token on that token's line is not reported for a clause
    /// on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyClassBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                /* c */ internal class Example<T> where T : class
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a struct with a block comment in front of its first token on that token's line is not reported for a clause
    /// on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyStructBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                /* c */ internal struct ExampleStruct<T> where T : struct
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an interface with a block comment in front of its first token on that token's line is not reported for a
    /// clause on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyInterfaceBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                /* c */ internal interface IExample<T> where T : class
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a record with a block comment in front of its first token on that token's line is not reported for a clause
    /// on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyRecordBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                /* c */ internal record ExampleRecord<T>(T Value) where T : class;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a union with a block comment in front of its first token on that token's line is not reported for a clause
    /// on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyUnionBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                /* c */ union U<T>(T, string) where T : class;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delegate with a block comment in front of its first token on that token's line is not reported for a
    /// clause on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyDelegateBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                /* c */ internal delegate void ExampleDelegate<T>() where T : class;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a method with a block comment in front of its first token on that token's line is not reported for a clause
    /// on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyMethodBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    /* c */ internal void Method<T>() where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function with a block comment in front of its first token on that token's line is not reported for
    /// a clause on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    internal void Method()
                                    {
                                        /* c */ void Local<T>() where T : class
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an extension block with a block comment in front of <c>extension</c> on its line is not reported for a
    /// clause on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyExtensionBlockBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                static class E
                                {
                                    /* c */ extension<T>(T value) where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an extension block behind a block comment on its line is not reported for a clause that starts its own line
    /// one level deeper than the comment, which is where the formatter puts it, and not four spaces right of <c>extension</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyExtensionBlockBehindABlockCommentOnItsLineIsNotReportedForAClauseOneLevelDeeperThanTheLine()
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an extension block behind a documentation comment of the <c>/** */</c> form on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyExtensionBlockBehindADelimitedDocumentationCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                static class E
                                {
                                    /** d */ extension<T>(T value) where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no clause of a declaration behind a comment on its line is reported: neither a clause that starts its own
    /// line nor a later clause on that clause's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyNoClauseOfAMethodBehindABlockCommentOnItsLineIsReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    /* c */ internal void Method<TKey, TValue>()
                                        where TKey : notnull where TValue : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the second example of RH5110-006: a comment behind the first token, a comment in front of a token that is not the
    /// first, a field directly in front of the first token on its line, also behind a comment earlier on that line, and a comment
    /// on the line above the first token do not stop the report, and the fix lays out every declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C<T> /* c */ {|RH5110:where|} T : class
                                {
                                    void M<U>() /* d */ {|RH5110:where|} U : struct
                                    {
                                    }

                                    [Obsolete]
                                    /* e */ void N<U>() {|RH5110:where|} U : struct
                                    {
                                    }

                                    int _a; void P<U>() {|RH5110:where|} U : struct
                                    {
                                    }

                                    /* f */ int _b; void Q<U>() {|RH5110:where|} U : struct
                                    {
                                    }
                                }

                                static class E
                                {
                                    /* c */
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C<T> /* c */
                                     where T : class
                                 {
                                     void M<U>() /* d */
                                         where U : struct
                                     {
                                     }

                                     [Obsolete]
                                     /* e */ void N<U>()
                                         where U : struct
                                     {
                                     }

                                     int _a;
                                     void P<U>()
                                         where U : struct
                                     {
                                     }

                                     /* f */ int _b;
                                     void Q<U>()
                                         where U : struct
                                     {
                                     }
                                 }

                                 static class E
                                 {
                                     /* c */
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an extension block with a block comment on the line above <c>extension</c> is reported and fixed in one
    /// application
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockBelowABlockCommentIsFixedInOneApplication(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    /* c */
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     /* c */
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a class below a single-line documentation comment is reported and fixed: the comment's line break belongs to
    /// the comment, so the first token starts its line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyClassBelowASingleLineDocumentationCommentIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                /// <summary>
                                /// Example
                                /// </summary>
                                /// <typeparam name="T">Type</typeparam>
                                internal class Example<T> {|RH5110:where|} T : class
                                {
                                    public int Bar { get; set; }
                                }
                                """;
        const string fixedCode = """
                                 /// <summary>
                                 /// Example
                                 /// </summary>
                                 /// <typeparam name="T">Type</typeparam>
                                 internal class Example<T>
                                     where T : class
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method below a multi-line comment that ends on the line above its first token is reported and fixed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMethodBelowAMultiLineCommentIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                internal class Container
                                {
                                    /* a
                                       b */
                                    internal void Method<T>() {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class Container
                                 {
                                     /* a
                                        b */
                                     internal void Method<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a class below a directive is reported and fixed: the directive ends on the line above, so the first token
    /// starts its line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyClassBelowADirectiveIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                #pragma warning disable CS0168
                                internal class Example<T> {|RH5110:where|} T : class
                                {
                                    public int Bar { get; set; }
                                }
                                """;
        const string fixedCode = """
                                 #pragma warning disable CS0168
                                 internal class Example<T>
                                     where T : class
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the third example of RH5110-006: a class behind a comment on its line is not reported, the method it holds is
    /// judged by its own first token, reported, and fixed alone
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfAMethodInsideAClassBehindACommentIsFixedAlone(string endOfLine)
    {
        const string testCode = """
                                /* c */ class D<T> where T : class
                                {
                                    void O<U>() {|RH5110:where|} U : struct
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 /* c */ class D<T> where T : class
                                 {
                                     void O<U>()
                                         where U : struct
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind the last line of a multi-line comment in its own leading trivia is not reported: no token
    /// stands in front of its first token on that line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMethodBehindTheLastLineOfAMultiLineCommentInItsLeadingTriviaIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    /* a
                                       b */ internal void Method<T>() where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a class behind the last line of a multi-line comment that the field in front owns is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyClassBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ internal class Example<T> where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a struct behind the last line of a multi-line comment that the field in front owns is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyStructBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ internal struct ExampleStruct<T> where T : struct
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an interface behind the last line of a multi-line comment that the field in front owns is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyInterfaceBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ internal interface IExample<T> where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a record behind the last line of a multi-line comment that the field in front owns is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyRecordBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ internal record ExampleRecord<T>(T Value) where T : class;
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a union behind the last line of a multi-line comment that the using directive in front owns is not
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyUnionBehindTheLastLineOfAMultiLineCommentOfTheUsingDirectiveInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                using System; /* x
                                   y */ union U<T>(T, string) where T : class;
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a delegate behind the last line of a multi-line comment that the field in front owns is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDelegateBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ internal delegate void ExampleDelegate<T>() where T : class;
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a method behind the last line of a multi-line comment that the field in front owns is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMethodBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ internal void Method<T>() where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a local function behind the last line of a multi-line comment that the statement in front owns is not
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyLocalFunctionBehindTheLastLineOfAMultiLineCommentOfTheStatementInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    internal int Method()
                                    {
                                        var value = 1; /* x
                                           y */ void Local<T>() where T : class
                                        {
                                        }

                                        return value;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an extension block behind the last line of a multi-line comment that the field in front owns is not
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported(string endOfLine)
    {
        const string testData = """
                                static class E
                                {
                                    static int _b; /* x
                                       y */ extension<T>(T value) where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an extension block behind the last line of a multi-line comment that the field in front owns is not
    /// reported for a clause that starts its own line one level deeper than that line, and not four spaces right of
    /// <c>extension</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockBehindTheLastLineOfAMultiLineCommentIsNotReportedForAClauseOneLevelDeeperThanTheLine(string endOfLine)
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

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a local function behind its own label on its line is not reported for a clause on its header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindItsLabelIsNotReported()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function behind its own label on its line is not reported for a clause that starts its own line
    /// one level deeper than the label's line, which is where the formatter puts it, and not four spaces right of <c>void</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindItsLabelIsNotReportedForAClauseOneLevelDeeperThanTheLine()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function behind its own label is not reported where a <c>case</c> label stands in front of that
    /// label on the same line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindItsLabelBehindACaseLabelIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    internal void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1: L: void Local<T>() where T : class
                                                {
                                                }

                                                goto L;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function behind its own label and the last line of a multi-line comment that the label owns is
    /// not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyLocalFunctionBehindItsLabelAndTheLastLineOfAMultiLineCommentIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    internal void Method()
                                    {
                                        L: /* x
                                           y */ void Local<T>() where T : class
                                        {
                                        }

                                        goto L;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an extension block behind a field on its line is reported and fixed, and the extension block gets a line
    /// of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockBehindAFieldOnItsLineIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    static int _b; extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     static int _b;
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind a field on the last line of a multi-line comment is reported: the token in front of its
    /// first token ends on that line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMethodBehindAFieldOnTheLastLineOfAMultiLineCommentIsReported(string endOfLine)
    {
        const string testCode = """
                                internal class Container
                                {
                                    private int _a; /* x
                                       y */ private int _b; internal void Method<T>() {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a local function behind a <c>case</c> label on its line is reported: the label in front is not its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindACaseLabelIsReported()
    {
        const string testCode = """
                                internal class Container
                                {
                                    internal void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1: void Local<T>() {|RH5110:where|} T : class
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a local function behind a statement on its line is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindAStatementOnItsLineIsReported()
    {
        const string testCode = """
                                internal class Container
                                {
                                    internal int Method()
                                    {
                                        var value = 1; void Local<T>() {|RH5110:where|} T : class
                                        {
                                        }

                                        return value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a local function below its own label is reported and fixed: its first token starts its line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyLocalFunctionBelowItsLabelIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                internal class Container
                                {
                                    internal void Method()
                                    {
                                        L:
                                        void Local<T>() {|RH5110:where|} T : class
                                        {
                                        }

                                        goto L;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class Container
                                 {
                                     internal void Method()
                                     {
                                         L:
                                         void Local<T>()
                                             where T : class
                                         {
                                         }

                                         goto L;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind a field and a block comment on its line is not reported: comment text stands directly in
    /// front of its first token, also where a token stands in front of that comment
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal void Method<T>() where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a method behind a field and a block comment on its line is not reported for a clause that starts its own
    /// line one level deeper than that line, and not four spaces right of the method's first token
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsNotReportedForAClauseOneLevelDeeperThanTheLine(string endOfLine)
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal void Method<T>()
                                        where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a method behind a field and a documentation comment of the <c>/** */</c> form on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyMethodBehindAFieldAndADelimitedDocumentationCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /** d */ internal void Method<T>() where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a class behind a field and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyClassBehindAFieldAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal class Example<T> where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a struct behind a field and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyStructBehindAFieldAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal struct ExampleStruct<T> where T : struct
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an interface behind a field and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyInterfaceBehindAFieldAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal interface IExample<T> where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a record behind a field and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyRecordBehindAFieldAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal record ExampleRecord<T>(T Value) where T : class;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delegate behind a field and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyDelegateBehindAFieldAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    private int _a; /* c */ internal delegate void ExampleDelegate<T>() where T : class;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a union behind a using directive and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyUnionBehindAUsingDirectiveAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                using System; /* c */ union U<T>(T, string) where T : class;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an extension block behind a field and a block comment on its line is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                static class E
                                {
                                    static int _b; /* c */ extension<T>(T value) where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a local function behind a statement and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindAStatementAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    internal int Method()
                                    {
                                        var value = 1; /* c */ void Local<T>() where T : class
                                        {
                                        }

                                        return value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a method behind an opening brace and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyMethodBehindAnOpeningBraceAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container { /* c */ internal void Method<T>() where T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an extension block behind an opening brace and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyExtensionBlockBehindAnOpeningBraceAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                static class E { /* c */ extension<T>(T value) where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function behind a <c>case</c> label and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindACaseLabelAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
                                internal class Container
                                {
                                    internal void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1: /* c */ void Local<T>() where T : class
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function behind its own label and a block comment on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindItsLabelAndABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function behind its own label is not reported where a block comment stands in front of that label
    /// on the same line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindItsLabelBehindABlockCommentOnItsLineIsNotReported()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an extension block behind a field is reported and fixed where a block comment stands in front of that field
    /// on the same line: a token stands directly in front of <c>extension</c>, and the extension block gets a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockBehindAFieldBehindABlockCommentOnItsLineIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    /* f */ static int _b; extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     /* f */ static int _b;
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public T Get => value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a local function behind a statement is reported where a block comment stands in front of that statement on
    /// the same line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindAStatementBehindABlockCommentOnItsLineIsReported()
    {
        const string testCode = """
                                internal class Container
                                {
                                    internal int Method()
                                    {
                                        /* c */ var value = 1; void Local<T>() {|RH5110:where|} T : class
                                        {
                                        }

                                        return value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a method behind an opening brace is reported where a block comment stands in front of that brace on the same
    /// line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyMethodBehindAnOpeningBraceBehindABlockCommentOnItsLineIsReported()
    {
        const string testCode = """
                                internal class Container /* c */ { internal void Method<T>() {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an extension block behind an opening brace on its line is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyExtensionBlockBehindAnOpeningBraceOnItsLineIsReported()
    {
        const string testCode = """
                                static class E { extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a local function behind a <c>case</c> label is reported where a block comment stands in front of that label
    /// on the same line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-006")]
    public async Task VerifyLocalFunctionBehindACaseLabelBehindABlockCommentOnItsLineIsReported()
    {
        const string testCode = """
                                internal class Container
                                {
                                    internal void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            /* c */ case 1: void Local<T>() {|RH5110:where|} T : class
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix of a constraint clause whose <c>where</c> stands directly in front of a verbatim type parameter
    /// puts one space between the two, as formatting the document does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-SPACE-031")]
    public async Task VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter()
    {
        const string testData = """
                                class C<@T> {|#0:where|}@T : class
                                {
                                    T _x;
                                }
                                """;
        const string fixedData = """
                                 class C<@T>
                                     where @T : class
                                 {
                                     T _x;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the change document's example: the fix, which formats the whole type through the formatter, joins the
    /// wrapped parameter list of an indexer the type declares
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-BREAK-058")]
    public async Task VerifyFixJoinsTheWrappedParameterListOfAnIndexerOfTheType(string endOfLine)
    {
        const string testCode = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    int this[int a,
                                             int b] => a;
                                }
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class
                                 {
                                     int this[int a, int b] => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fixes of two types in one document, applied one at a time and with Fix All, join the wrapped
    /// parameter list of the indexer each type declares
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-BREAK-058")]
    public async Task VerifyFixesOfTwoTypesJoinTheWrappedParameterListsOfTheirIndexers()
    {
        const string testCode = """
                                class C<T> {|#0:where|} T : class
                                {
                                    int this[int a,
                                             int b] => a;
                                }

                                class D<T> {|#1:where|} T : struct
                                {
                                    int this[long a
                                             , long b
                                             , long c] => 1;
                                }
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class
                                 {
                                     int this[int a, int b] => a;
                                 }

                                 class D<T>
                                     where T : struct
                                 {
                                     int this[long a, long b, long c] => 1;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the change document's example: the fix, which formats the method, leaves its parameter list on one line when
    /// the list's only line break stood behind a parameter's attribute list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-062")]
    public async Task VerifyFixLeavesTheParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    void P<T>([A]
                                        int a, T b) {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute
                                 {
                                 }

                                 class C
                                 {
                                     void P<T>([A] int a, T b)
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Container
                                {
                                    internal void Outer<TOuter>() {|#0:where|} TOuter : class
                                    {
                                        void Local<TLocal>()
                                        {|#1:where|} TLocal : class
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class Container
                                 {
                                     internal void Outer<TOuter>()
                                         where TOuter : class
                                     {
                                         void Local<TLocal>()
                                             where TLocal : class
                                         {
                                         }
                                     }
                                 }
                                 """;

        // The outer diagnostic's fix reformats the whole outer method declaration, whose span fully contains the
        // local function rewritten by the inner diagnostic's fix, so the batch fixer discards the overlapping
        // inner change in its first pass; the outer rewrite already carries the correctly formatted nested
        // constraint clause, but the batch fixer still needs a second pass to converge because its first pass
        // re-analyzes and re-applies the (now redundant) inner fix before recognizing it is a no-op
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  test => test.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}