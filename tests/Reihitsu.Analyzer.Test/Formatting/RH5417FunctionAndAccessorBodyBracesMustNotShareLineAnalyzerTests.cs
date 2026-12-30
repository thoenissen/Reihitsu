using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer"/> and <see cref="RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests : BatchCodeFixTestsBase<RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer, RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Input of the SHARED-FIX-007 shared-line example's member <c>N</c>, which has its line to itself
    /// </summary>
    private const string MemberOnItsOwnLineTestCode = """
                                                      class C
                                                      {
                                                          int _y;

                                                          int N() {|RH5417:{|} return 1; }
                                                      }
                                                      """;

    /// <summary>
    /// Result of the SHARED-FIX-007 shared-line example's member <c>N</c>
    /// </summary>
    private const string MemberOnItsOwnLineFixedCode = """
                                                       class C
                                                       {
                                                           int _y;

                                                           int N()
                                                           {
                                                               return 1;
                                                           }
                                                       }
                                                       """;

    #endregion // Constants

    #region Tests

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
                              public class C
                              {
                                  public void First() { }
                                  public void Second() { }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a member body written with Allman braces does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifyNoDiagnosticsWhenMethodBodyIsAllman()
    {
        const string testData = """
                                public class C
                                {
                                    protected virtual void Write()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an empty single-line method body is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-003")]
    public async Task VerifyEmptyMethodBodyIsDetectedAndFixed()
    {
        const string testData = """
                                public class C
                                {
                                    protected virtual void Write() {|#0:{|} }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     protected virtual void Write()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a populated single-line method body is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-003")]
    public async Task VerifyPopulatedMethodBodyIsDetectedAndFixed()
    {
        const string testData = """
                                public class C
                                {
                                    public int GetValue() {|#0:{|} return 1; }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public int GetValue()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line constructor body is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-003")]
    public async Task VerifyConstructorBodyIsDetectedAndFixed()
    {
        const string testData = """
                                public class C
                                {
                                    public C() {|#0:{|} }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public C()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line destructor body is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-003")]
    public async Task VerifyDestructorBodyIsDetectedAndFixed()
    {
        const string testData = """
                                public class C
                                {
                                    ~C() {|#0:{|} }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     ~C()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line operator body is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    public async Task VerifyOperatorBodyIsDetected()
    {
        const string testData = """
                                public class C
                                {
                                    public static C operator +(C a, C b) {|#0:{|} return a; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line conversion operator body is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    public async Task VerifyConversionOperatorBodyIsDetected()
    {
        const string testData = """
                                public class C
                                {
                                    public static explicit operator int(C c) {|#0:{|} return 0; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line property get accessor body is detected and fixed, exercising the code fix path that
    /// formats the whole containing property when the diagnostic anchors on an accessor body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-003")]
    public async Task VerifyPropertyGetAccessorBodyIsDetectedAndFixed()
    {
        const string testData = """
                                public class C
                                {
                                    public int Value { get {|#0:{|} return 1; } }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public int Value
                                     {
                                         get
                                         {
                                             return 1;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line property set accessor body is detected while an expression-bodied get accessor is ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-002")]
    public async Task VerifyPropertySetAccessorBodyIsDetected()
    {
        const string testData = """
                                public class C
                                {
                                    private int _value;

                                    public int Value { get => _value; set {|#0:{|} _value = value; } }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line indexer accessor body is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    public async Task VerifyIndexerAccessorBodyIsDetected()
    {
        const string testData = """
                                public class C
                                {
                                    public int this[int index] { get {|#0:{|} return index; } }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line event accessor body is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-002")]
    public async Task VerifyEventAccessorBodyIsDetected()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public event EventHandler E
                                    {
                                        add {|#0:{|} }
                                        remove
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an expression-bodied method does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifyExpressionBodiedMethodDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                {
                                    public int GetValue() => 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an auto-property accessor list does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifyAutoPropertyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                {
                                    public int Value { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an expression-bodied property does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifyExpressionBodiedPropertyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                {
                                    public int Value => 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an expression-bodied accessor does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifyExpressionBodiedAccessorDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                {
                                    private int _value;

                                    public int Value
                                    {
                                        get => _value;
                                        set => _value = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single-line local function body is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    public async Task VerifySingleLineLocalFunctionProducesDiagnostic()
    {
        const string testData = """
                                public class C
                                {
                                    public void Run()
                                    {
                                        void Local() {|#0:{|} }

                                        Local();
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that lambda and anonymous-method function bodies are detected, including nested forms
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    public async Task VerifyLambdaAndAnonymousMethodBodiesProduceDiagnostics()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public void Run()
                                    {
                                        Action<int> simple = value => {|#0:{|} };
                                        Action<int> parenthesized = (value) => {|#1:{|} };
                                        Action anonymous = delegate {|#2:{|} };
                                        Action nested = () => {|#3:{|} Action inner = () => {|#4:{|} }; };
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that catch blocks remain outside the function-and-accessor policy
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifyCatchBodyDoesNotProduceDiagnostic()
    {
        const string testData = """
                                public class C
                                {
                                    public void Run()
                                    {
                                        try
                                        {
                                        }
                                        catch { }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single-line control-flow block is out of scope and does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifySingleLineControlFlowBlockDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                {
                                    public void Run(bool flag)
                                    {
                                        if (flag) { return; }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix for block accessors written on one line places the second accessor on its own
    /// line instead of leaving it behind the first accessor's closing brace, and inserts no blank line between the
    /// statements of a body, which stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    [Requirement("RH5417-003")]
    public async Task VerifySingleLineBlockAccessorsAreFixedOntoSeparateLines()
    {
        const string testData = """
                                public class C
                                {
                                    private int _x;

                                    public int Value { get {|#0:{|} var a = _x; return a; } set {|#1:{|} _x = value; _x++; } }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     private int _x;

                                     public int Value
                                     {
                                         get
                                         {
                                             var a = _x;
                                             return a;
                                         }
                                         set
                                         {
                                             _x = value;
                                             _x++;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example of reported bodies: the one-line body of a constructor, a finalizer, a
    /// method, an operator, a conversion operator, each accessor kind, a local function, both lambda forms, and an
    /// anonymous method is reported on its opening brace, while the multi-line method holding them is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-001")]
    public async Task VerifySpecificationExampleOfOneLineBodiesIsReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int _x;

                                    C() {|#0:{|} }

                                    ~C() {|#1:{|} }

                                    int M() {|#2:{|} return 1; }

                                    public static C operator +(C a, C b) {|#3:{|} return a; }

                                    public static explicit operator int(C c) {|#4:{|} return 0; }

                                    int P { get {|#5:{|} return _x; } set {|#6:{|} _x = value; } }

                                    int Q { get => _x; init {|#7:{|} _x = value; } }

                                    event Action E { add {|#8:{|} } remove {|#9:{|} } }

                                    void N()
                                    {
                                        void L() {|#10:{|} }

                                        Action a = () => {|#11:{|} };
                                        Action<int> b = x => {|#12:{|} };
                                        Action c = delegate {|#13:{|} };
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 14));
    }

    /// <summary>
    /// Verifies the specification example of blocks that are not reported: an auto-property, an expression body, a
    /// nested block, a statement block, a <see langword="catch"/> block, and a body whose opening brace is followed by
    /// a comment and whose closing brace is on the next line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-002")]
    public async Task VerifySpecificationExampleOfOtherBlocksIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    int N() => 1;

                                    void M(bool a)
                                    {
                                        { }
                                        if (a) { return; }
                                        try
                                        {
                                        }
                                        catch { }
                                    }

                                    void O() { // c
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the fix: the braces of a method body start their own lines with the statement
    /// between them, and an accessor's braces start their own lines together with the braces of its accessor list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifySpecificationExampleOfBraceLayoutFix()
    {
        const string source = """
                              class C
                              {
                                  int _x;

                                  int M() {|RH5417:{|} return 1; }

                                  int P { get {|RH5417:{|} return _x; } }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _x;

                                       int M()
                                       {
                                           return 1;
                                       }

                                       int P
                                       {
                                           get
                                           {
                                               return _x;
                                           }
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the opening brace on the line of the body withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifySpecificationExampleOfACommentBetweenTheBracesWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void N() {|RH5417:{|} /* c */ }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix writes the line breaks it inserts with the document's CRLF line ending
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifyBraceLayoutFixWithCarriageReturnLineFeeds()
    {
        const string testData = """
                                class C
                                {
                                    int M() { return 1; }
                                }

                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M()
                                     {
                                         return 1;
                                     }
                                 }

                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies that the one-line body of an operator is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifyOperatorBodyIsFixed()
    {
        const string testData = """
                                public class C
                                {
                                    public static C operator +(C a, C b) {|#0:{|} return a; }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public static C operator +(C a, C b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the one-line body of a conversion operator is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifyConversionOperatorBodyIsFixed()
    {
        const string testData = """
                                public class C
                                {
                                    public static explicit operator int(C c) {|#0:{|} return 0; }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public static explicit operator int(C c)
                                     {
                                         return 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the one-line body of an indexer accessor is fixed together with the indexer's accessor list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifyIndexerAccessorBodyIsFixed()
    {
        const string testData = """
                                public class C
                                {
                                    public int this[int index] { get {|#0:{|} return index; } }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public int this[int index]
                                     {
                                         get
                                         {
                                             return index;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the one-line bodies of both event accessors are fixed together with the event's accessor list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifyEventAccessorBodiesAreFixed()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public event Action E { add {|#0:{|} } remove {|#1:{|} } }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 public class C
                                 {
                                     public event Action E
                                     {
                                         add
                                         {
                                         }
                                         remove
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the one-line body of an <see langword="init"/> accessor is fixed while it keeps its block body,
    /// and that the expression body of its sibling accessor stays as it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task VerifyInitAccessorBodyIsFixedAndKeepsItsBlockBody()
    {
        const string testData = """
                                public class C
                                {
                                    private int _x;

                                    public int Q { get => _x; init {|#0:{|} _x = value; } }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     private int _x;

                                     public int Q
                                     {
                                         get => _x;
                                         init
                                         {
                                             _x = value;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of bodies without a fix: the one-line bodies of a local function, a lambda,
    /// and an anonymous method are reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-004")]
    public async Task VerifySpecificationExampleOfBodiesWithoutCodeFix()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        void L() {|#0:{|} }

                                        Action a = () => {|#1:{|} };
                                        Action c = delegate {|#2:{|} };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId,
                                                                                             MessageFormat,
                                                                                             3)));
    }

    /// <summary>
    /// Verifies that the one-line body of a simple lambda is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-004")]
    public async Task VerifySimpleLambdaBodyIsReportedWithoutCodeFix()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = x => {|#0:{|} };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId,
                                                                                             MessageFormat)));
    }

    /// <summary>
    /// Verifies that the fix lays out the braces of a member that has its line to itself as the formatter does, and
    /// keeps the blank line above the member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixOfAMemberOnItsOwnLineKeepsTheBlankLineAbove()
    {
        await Verify(MemberOnItsOwnLineTestCode, MemberOnItsOwnLineFixedCode);

        AssertFormattingChangesNothing(MemberOnItsOwnLineFixedCode);
    }

    /// <summary>
    /// Verifies that the fix lays out the braces of a member that has its line to itself as the formatter does, and
    /// keeps the blank line above the member, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixOfAMemberOnItsOwnLineKeepsTheBlankLineAboveWithCarriageReturnLineFeed()
    {
        await Verify(NormalizeToCarriageReturnLineFeed(MemberOnItsOwnLineTestCode), NormalizeToCarriageReturnLineFeed(MemberOnItsOwnLineFixedCode));

        AssertFormattingChangesNothing(NormalizeToCarriageReturnLineFeed(MemberOnItsOwnLineFixedCode));
    }

    /// <summary>
    /// Verifies that the two line breaks the fix creates are LF in a document whose line breaks are all a lone
    /// carriage return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-008")]
    public async Task FixWritesLineFeedInADocumentWhoseLineBreaksAreLoneCarriageReturns()
    {
        const string testData = """
                                class C
                                {
                                    void M() { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData).Replace("\r\n", "\r", StringComparison.Ordinal));

        // The fix creates the line breaks behind "void M()" and behind the opening brace. Only those are asserted to be
        // LF; the layout is compared with every line break read as LF.
        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData).Replace("\r\n", "\n", StringComparison.Ordinal),
                        actual.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\r", "\n", StringComparison.Ordinal));
        Assert.Contains("    void M()\n    {\n    }", actual);
    }

    /// <summary>
    /// Verifies that the fix of a one-line method body that holds a switch statement gives every statement of the body a line of
    /// its own and keeps the switch statement as written, without a blank line in front of the statement behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixOfABodyHoldingASwitchKeepsTheSwitchStatementAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x) {|RH5417:{|} switch (x) { case 1: return 1; case 2: return 2; } return 0; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         switch (x) { case 1: return 1; case 2: return 2; }
                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix formats the method in a file whose header marks it as generated, when the analyzers analyze the
    /// file because the generated-code heuristic is turned off, so the fix offered for the reported diagnostic changes the code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-006")]
    public async Task VerifyMethodBodyInAFileWithAGeneratedHeaderThatTheAnalyzersAnalyzeIsFixed()
    {
        const string testData = """
                                // <auto-generated/>
                                public class C
                                {
                                    public int GetValue() {|#0:{|} return 1; }
                                }
                                """;
        const string fixedData = """
                                 // <auto-generated/>
                                 public class C
                                 {
                                     public int GetValue()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     test =>
                     {
                         test.TestState.AnalyzerConfigFiles.Add(("/.globalconfig", "is_global = true\ngenerated_code = false\n"));
                         test.FixedState.AnalyzerConfigFiles.Add(("/.globalconfig", "is_global = true\ngenerated_code = false\n"));
                     },
                     Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside an interpolation of a non-verbatim interpolated string is not
    /// reported when the code is compiled with C# 10, because the interpolation cannot contain a line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task LambdaBodyInsideAnInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $"{((Func<int>)(() => { return 1; }))()}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the one-line body of an anonymous method inside an interpolation of a non-verbatim interpolated string
    /// is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task AnonymousMethodBodyInsideAnInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $"{((Func<int>)delegate { return 1; })()}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside a verbatim interpolated string that stands in an interpolation of
    /// a non-verbatim interpolated string is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task BodyInsideAVerbatimInterpolationNestedInAnInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $"{$@"{((Func<int>)(() => { return 1; }))()}"}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside a non-verbatim interpolated string that stands in an interpolation
    /// of a verbatim interpolated string is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task BodyInsideAnInterpolationNestedInAVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $@"{$"{((Func<int>)(() => { return 1; }))()}"}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside an interpolation of a non-verbatim interpolated string is reported
    /// when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task LambdaBodyInsideAnInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $"{((Func<int>)(() => {|RH5417:{|} return 1; }))()}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside a verbatim interpolated string that stands in an interpolation of
    /// a non-verbatim interpolated string is reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task BodyInsideAVerbatimInterpolationNestedInAnInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $"{$@"{((Func<int>)(() => {|RH5417:{|} return 1; }))()}"}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside an interpolation of a verbatim interpolated string written
    /// <c>$@</c> is reported when the code is compiled with C# 10, because its interpolations accept line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task LambdaBodyInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => $@"{((Func<int>)(() => {|RH5417:{|} return 1; }))()}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda inside an interpolation of a verbatim interpolated string written
    /// <c>@$</c> is reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task LambdaBodyInsideAnAtDollarVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => @$"{((Func<int>)(() => {|RH5417:{|} return 1; }))()}";
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the one-line body of a lambda that holds a non-verbatim interpolated string, outside its interpolations, is
    /// reported when the code is compiled with C# 10, because the body itself does not stand inside an interpolation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-005")]
    public async Task LambdaBodyHoldingAnInterpolatedStringIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => ((Func<string>)(() => {|RH5417:{|} return $"{1}"; }))();
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example: a member that shares its line with the fixed member gets a line of its own,
    /// and the fixed member that shares its line with an earlier member starts on the next line, without blank lines, under
    /// LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheFixedMemberAndTheMemberOnItsLineLinesOfTheirOwn()
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } int _x;

                                    int _y; void P() {|RH5417:{|} }

                                    int N() {|RH5417:{|} return 1; }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                     int _x;

                                     int _y;
                                     void P()
                                     {
                                     }

                                     int N()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that two methods on one line are each moved to lines of their own, with their braces in the column of the
    /// members, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixPutsTwoMethodsOnOneLineOnLinesOfTheirOwn()
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } void N() {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an ordinary comment in the gap between the member and a member on its line, behind it or in front of it,
    /// withholds the fix, under LF and CRLF: a comment that RH5104 reports stands on a line that the fix would change, so the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBetweenTheMemberAndAMemberOnItsLineWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M() {|RH5417:{|} } /* c */ int _x;

                                  int _y; /* d */ void P() {|RH5417:{|} }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: when the line of the fixed member begins with the header of a type written
    /// on one line, the fix does not separate the member behind it, and lays out the body from the member's column,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task FixLeavesTheMembersOnTheLinesOfAMemberOfATypeWrittenOnOneLine()
    {
        const string testCode = """
                                namespace N
                                {
                                    class C { void M() {|RH5417:{|} } int _x; }
                                }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     class C { void M()
                                               {
                                               } int _x; }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the line of the fixed member begins with the header of a type written on one line, the fix
    /// does not separate the member in front of it, and lays out the body from the member's column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    public async Task FixLeavesTheMemberInFrontOnTheLineOfAMemberOfATypeWrittenOnOneLine()
    {
        const string testCode = """
                                using System;

                                class C { int _x; void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C { int _x; void M()
                                                   {
                                                   } }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: when the line of the fixed member begins with the continuation of a sibling's
    /// wrapped initializer, the chain starts on the line of that sibling, which begins with a member, so the fix gives the
    /// member lines of its own in that line's column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberOnALineThatBeginsWithTheContinuationOfASiblingsInitializer()
    {
        const string testCode = """
                                class C
                                {
                                    int _a = Compute(1,
                                                     2); void M() {|RH5417:{|} }

                                    static int Compute(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a = Compute(1,
                                                      2);
                                     void M()
                                     {
                                     }

                                     static int Compute(int a, int b) => a;
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the line of the fixed member begins with a statement inside a sibling's body, the chain starts on
    /// the line of that sibling, which begins with a member, so the fix gives the member lines of its own in that line's
    /// column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberOnALineThatBeginsWithAStatementOfASiblingsBody()
    {
        const string testCode = """
                                class C
                                {
                                    void A()
                                    {
                                        A(); } void M() {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void A()
                                     {
                                         A(); }
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the line of the fixed member begins with the closing line of a sibling's verbatim string in column
    /// 0, the chain starts on the line of that sibling, which begins with a member, so the fix gives the member lines of its
    /// own in that line's column, not in column 0, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberOnALineThatBeginsWithTheClosingLineOfASiblingsVerbatimString()
    {
        const string testCode = """
                                class C
                                {
                                    string _s = @"a
                                b"; void M() {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     string _s = @"a
                                 b";
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a member behind the closing line of a comment that spans several lines is reported, and the formatter refuses the code the fix would format,
    /// so no code fix is offered, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("RH5417-003")]
    public async Task MemberBehindTheTailOfItsMultiLineDocumentationCommentIsReportedWithoutFix()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /** a
                                       b */ void M() {|RH5417:{|} } int _y;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the specification example: when the fixed member is the first token of its line behind a documentation comment
    /// that starts on that line, the fix still gives the member behind it a line of its own in the column of the line, under LF
    /// and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberBehindWhenTheFixedMemberBeginsItsLineBehindAComment()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /** c */ void M() {|RH5417:{|} } int _y;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /** c */ void M()
                                     {
                                     }
                                     int _y;
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that no blank line is inserted above a comment that leads the method whose body the fix lays out, where
    /// formatting the document would insert one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheMember(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a;
                                    // c
                                    void M() {|RH5417:{|} M(); }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     // c
                                     void M()
                                     {
                                         M();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change document's example: the fix, which formats the member that holds the reported accessor, joins a
    /// sibling accessor's arrow written below its keyword, as whole-document formatting does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-026")]
    public async Task VerifyFixJoinsTheArrowOfASiblingAccessor(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private int _v;

                                    int V
                                    {
                                        get
                                            => _v;
                                        set {|RH5417:{|} _v = value; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private int _v;

                                     int V
                                     {
                                         get => _v;
                                         set
                                         {
                                             _v = value;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change document's example: the fix is withheld for a method that holds a lambda with a comment in front of
    /// its arrow, which the formatter refuses as unsupported, while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    public async Task NoFixIsOfferedForAMemberThatHoldsALambdaWithACommentInFrontOfItsArrow()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M() {|RH5417:{|} Func<int, int> f = x /* c */ => x + 1; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the change document's example: the fix keeps the line break behind a constructor initializer's colon that ends
    /// the parameter list's line, which formatting moves across the colon rather than joins, and joins a type parameter wrapped
    /// below <c>where</c> onto the keyword's line, as a join inside the signature, also when both diagnostics are fixed together
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5417-003")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-037")]
    public async Task VerifyFixKeepsAWrappedInitializerColonAndJoinsAWrappedWhere(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    C(string s) :
                                        this(1) {|RH5417:{|} }

                                    C(int a)
                                    {
                                    }

                                    void M<T>()
                                        where
                                            T : class {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     C(string s) :
                                         this(1)
                                     {
                                     }

                                     C(int a)
                                     {
                                     }

                                     void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the initializer of a constructor whose colon stands on its own line with a blank line behind
    /// it, in one application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-055")]
    public async Task VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine(string endOfLine)
    {
        const string testCode = """
                                class B
                                {
                                }

                                class C : B
                                {
                                    C(int a)
                                        :

                                        base() {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 class B
                                 {
                                 }

                                 class C : B
                                 {
                                     C(int a)
                                         : base()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the signature as written where a line comment stands behind a colon that ends the parameter
    /// list's line: the colon, the comment, and the initializer keep their lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5417-003")]
    public async Task VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    C(string s) : // c
                                        this(1) {|RH5417:{|} }

                                    C(int a)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     C(string s) : // c
                                         this(1)
                                     {
                                     }

                                     C(int a)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change document's example: the fix of an indexer accessor, which formats the indexer through the
    /// formatter, joins the indexer's wrapped parameter list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5417-003")]
    [Requirement("FMT-BREAK-058")]
    public async Task VerifyIndexerAccessorFixJoinsTheWrappedParameterList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int this[int a,
                                             int b]
                                    {
                                        get {|RH5417:{|} return a; }
                                        set
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, int b]
                                     {
                                         get
                                         {
                                             return a;
                                         }
                                         set
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fixes of the accessors of two indexers in one document, applied one at a time and with Fix All,
    /// join the wrapped parameter list of each indexer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("FMT-BREAK-058")]
    public async Task VerifyFixesOfTwoIndexerAccessorsJoinTheWrappedParameterLists()
    {
        const string testCode = """
                                class C
                                {
                                    int this[int a,
                                             int b]
                                    {
                                        get {|#0:{|} return a; }
                                    }

                                    int this[long a
                                             , long b
                                             , long c]
                                    {
                                        get {|#1:{|} return 1; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, int b]
                                     {
                                         get
                                         {
                                             return a;
                                         }
                                     }

                                     int this[long a, long b, long c]
                                     {
                                         get
                                         {
                                             return 1;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the RH5417-003 example: the statements of the body each get a line of their own and keep their code, and no
    /// blank line is inserted between them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfTheStatementsOfTheBody(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int a) {|RH5417:{|} int  y = a; return y; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         int  y = a;
                                         return y;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5417-003 example: a statement that spans lines in the body of the other accessor moves as one piece with
    /// its first token, so its second line moves by the same number of columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAStatementThatSpansLinesInTheBodyOfTheOtherAccessorAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x;

                                    int P { get {|RH5417:{|} return _x; } set {
                                                _x = N(1,
                                                    2);
                                            } }

                                    int N(int a, int b)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;

                                     int P
                                     {
                                         get
                                         {
                                             return _x;
                                         }
                                         set
                                         {
                                             _x = N(1,
                                                 2);
                                         }
                                     }

                                     int N(int a, int b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break formatting would join inside a statement of the other accessor is joined, and that the rest of
    /// the statement keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAStatementOfTheOtherAccessorAndKeepsTheRestOfItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x;

                                    int P { get {|RH5417:{|} return _x; } set {
                                                _x = _x
                                                    .CompareTo(value)+1;
                                            } }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;

                                     int P
                                     {
                                         get
                                         {
                                             return _x;
                                         }
                                         set
                                         {
                                             _x = _x.CompareTo(value)+1;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment above a statement of the set accessor, which the fix lays out as a part, keeps its text and
    /// moves with the statement, which does not move, so the comment keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixMovesACommentAboveAStatementOfTheOtherAccessorWithTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x;

                                    int P
                                    {
                                        get {|RH5417:{|} return _x; }
                                        set
                                        {
                                                // c
                                            _x = value;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;

                                     int P
                                     {
                                         get
                                         {
                                             return _x;
                                         }
                                         set
                                         {
                                                 // c
                                             _x = value;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment above the set accessor, which starts the accessor's part, stays with that part and keeps its
    /// column, while the gap in front of it is laid out with a blank line, and that a comment above a statement of the set
    /// accessor stays with that statement and keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixKeepsACommentAboveTheSetAccessorWithTheAccessorAndMovesACommentAboveItsStatementWithTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x;

                                    int P
                                    {
                                        get {|RH5417:{|} return _x; }
                                            // c
                                        set
                                        {
                                                // d
                                            _x = value;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;

                                     int P
                                     {
                                         get
                                         {
                                             return _x;
                                         }

                                             // c
                                         set
                                         {
                                                 // d
                                             _x = value;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's code-fix result: the fix formats the whole method, so the line break behind the
    /// <c>readonly</c> of its <c>ref readonly</c> return type is joined, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">The line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-066")]
    public async Task VerifyFixJoinsTheLineBreakInsideARefReadonlyReturnType(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int s_f;

                                    ref readonly
                                        int M() {|RH5417:{|} return ref s_f; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s_f;

                                     ref readonly int M()
                                     {
                                         return ref s_f;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a setter in an accessor list over several lines keeps the setter's <c>param:</c> list on a line
    /// of its own, with the setter on the line behind it
    /// </summary>
    /// <param name="endOfLine">The line ending of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyParamListOfASetterStaysOnItsOwnLineAfterTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    private int _v;

                                    int P
                                    {
                                        get {|RH5417:{|} return _v; }
                                        [param: A]
                                        set {|RH5417:{|} _v = value; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class A : Attribute;
                                 class B : Attribute;

                                 class C
                                 {
                                     private int _v;

                                     int P
                                     {
                                         get
                                         {
                                             return _v;
                                         }
                                         [param: A]
                                         set
                                         {
                                             _v = value;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a method keeps the method's <c>param:</c> list on a line of its own, with the method on the line
    /// behind it, and leaves <c>param:</c> lists that share the method's line as written
    /// </summary>
    /// <param name="endOfLine">The line ending of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyParamListOfAMethodStaysWhereItStandsAfterTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    [param: A]
                                    void M() {|RH5417:{|} return; }

                                    [param: A, B] [param: A] void N() {|RH5417:{|} return; }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class A : Attribute;
                                 class B : Attribute;

                                 class C
                                 {
                                     [param: A]
                                     void M()
                                     {
                                         return;
                                     }

                                     [param: A, B] [param: A] void N()
                                     {
                                         return;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the code-fix example of the label-colon spacing: each statement of the body is a part that keeps its own code, so
    /// the fix keeps the gap behind a labeled statement's colon as written while it moves the statements to their own lines,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-013")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsTheGapBehindALabelsColonInTheBodyAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int x) {|#0:{|} goto L; L:M(x); }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         goto L;
                                         L:M(x);
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a statement in the body, which documents nothing, withholds the
    /// fix: a comment that RH5104 reports stands on a line that the fix would change, so the diagnostic is reported and no code
    /// fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task ADocumentationCommentThatDocumentsNothingWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a) {|RH5417:{|} a++; /** x */ a--; }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix leaves the lines of the inactive directives between two parts of a statement in the body of another
    /// accessor as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfAnotherAccessorNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                class C
                                {
                                    int P
                                    {
                                        get
                                        {
                                            while (true)
                                            {
                                                P = 1;


                                {{KeptDirectiveLines.InsideAString}}


                                                return 1;
                                            }
                                        }

                                        set {|RH5417:{|} P = value; }
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     class C
                                     {
                                         int P
                                         {
                                             get
                                             {
                                                 while (true)
                                                 {
                                                     P = 1;


                                     {{KeptDirectiveLines.InsideAString}}


                                                     return 1;
                                                 }
                                             }

                                             set
                                             {
                                                 P = value;
                                             }
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix leaves the lines of the inactive directives behind the attribute of a parameter as written, next to a
    /// documentation comment that documents nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfASignatureNextToADocumentationCommentNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                class BAttribute : System.Attribute
                                {
                                }

                                class C
                                {
                                    void M([B]
                                           /// <summary>x</summary>


                                {{KeptDirectiveLines.InsideAString}}


                                           int b) {|RH5417:{|} M(b); }
                                }
                                """;
        const string fixedSource = $$"""
                                     class BAttribute : System.Attribute
                                     {
                                     }

                                     class C
                                     {
                                         void M([B]
                                                /// <summary>x</summary>


                                     {{KeptDirectiveLines.InsideAString}}


                                                int b)
                                         {
                                             M(b);
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the statements of the body as the formatter does: the statement behind an empty one starts its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5417-003")]
    [Requirement("FMT-BREAK-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixStartsTheStatementBehindAnEmptyStatementOnItsOwnLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i) {|RH5417:{|} ; i++; }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         ;
                                         i++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void O() {|RH5417:{|} } /** c\n        d */ int _a;")]
    [DataRow("int P\n    {\n        get {|RH5417:{|} return 1; }\n        set {|RH5417:{|} }\n    } /* c\n        d */ int _a;")]
    [DataRow("int _a; /* c\n        d */ void O()\n    {|RH5417:{|} }")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    /// <summary>
    /// Verifies that the fix stays offered for the last member of a type that a comment on several lines separates from the next
    /// member, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedWhereTheCommentSeparatesMembersOfTheListAround(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class D
                                  {
                                      void M() {|RH5417:{|} } } /** a
                                          b */ int _a;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       class D
                                       {
                                           void M()
                                           {
                                           }
                                       } /** a
                                               b */ int _a;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix stays offered where the comment on several lines stands between two other members on the lines of
    /// the method, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedWhereTheCommentSeparatesTwoOtherMembers(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; /** c
                                      d */ int _b; void M()
                                  {|RH5417:{|} }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a; /** c
                                           d */ int _b; void M()
                                                        {
                                                        }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered in front of the comment in a type written on one line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedInFrontOfTheCommentInATypeWrittenOnOneLine()
    {
        const string source = """
                              class D { void N() {|RH5417:{|} } /** e
                                  f */ int _b; }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that no fix is offered behind the comment in a type written on one line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedBehindTheCommentInATypeWrittenOnOneLine()
    {
        const string source = """
                              class C { int _a; /* c
                                  d */ void M()
                                  {|RH5417:{|} } }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a member of an extension block that only a comment on several lines separates from the
    /// next one, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedForAMemberOfAnExtensionBlock()
    {
        const string source = """
                              static class C
                              {
                                  extension(int i)
                                  {
                                      public void M() {|RH5417:{|} } /** c
                                          d */ public int P => i;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that a Fix All leaves the member that only a comment on several lines separates from the next one, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixAllLeavesAMemberInFrontOfACommentOnSeveralLinesAndCorrectsTheOthers(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void K() {|RH5417:{|} } /** c
                                      d */ int _a;

                                  void M() {|RH5417:{|} }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void K() {|RH5417:{|} } /** c
                                           d */ int _a;

                                       void M()
                                       {
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfIncrementalIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All separates a member from the withheld one behind it, and from one in front of the comment, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixAllSeparatesAMemberFromTheOneWhoseFixIsWithheld(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void P() {|RH5417:{|} } void Q() {|RH5417:{|} } /** c
                                      d */ int _d;

                                  void O() {|RH5417:{|} } int _b; /** c
                                      d */ int _c;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void P()
                                       {
                                       }
                                       void Q() {|RH5417:{|} } /** c
                                           d */ int _d;

                                       void O()
                                       {
                                       }
                                       int _b; /** c
                                           d */ int _c;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfIncrementalIterations = 2;
                     });
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Sets the language version of the test project
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <param name="languageVersion">Language version</param>
    /// <returns>The solution with the language version applied to the project</returns>
    private static Solution ApplyLanguageVersion(Solution solution, ProjectId projectId, LanguageVersion languageVersion)
    {
        return solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                   ? solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion))
                   : solution;
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class C
                                {
                                    public void First() {|#0:{|} }
                                    public void Second() {|#1:{|} }
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     public void First()
                                     {
                                     }
                                     public void Second()
                                     {
                                     }
                                 }
                                 """;

        // Both bodies resolve to their own distinct member declaration, so the two fixes reformat unrelated nodes;
        // the members are adjacent with no blank line between them, exercising the batch fixer's handling of
        // closely spaced but non-overlapping replacements
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}