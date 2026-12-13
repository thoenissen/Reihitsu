using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer"/> and <see cref="RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider"/>
/// that verify the fix keeps the member's signature and the code of each accessor in front of its body
/// </summary>
[TestClass]
public class RH5417FunctionAndAccessorBodyBracesMustNotShareLineSignatureTests : BatchCodeFixTestsBase<RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer, RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5417-003 example: the signature and the accessor's modifiers keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifySpecificationExampleOfTheSignatureAndTheAccessorsModifiersIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x;

                                    public  int  M( int  a ,int b ) {|RH5417:{|} return a; }

                                    public  int  P { get {|RH5417:{|} return _x; }  private  set {|RH5417:{|} _x = value; } }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x;

                                     public  int  M( int  a ,int b )
                                     {
                                         return a;
                                     }

                                     public  int  P
                                     {
                                         get
                                         {
                                             return _x;
                                         }
                                         private  set
                                         {
                                             _x = value;
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's example: a parameter default in the signature keeps its spacing, and the statement of the body
    /// keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifyAParameterDefaultInTheSignatureIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    public int N(Func<int> f  =  null) {|RH5417:{|} return  1; }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     public int N(Func<int> f  =  null)
                                     {
                                         return  1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an accessor without a block body is a part that keeps its code, and still starts a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifyAnAccessorWithoutABlockBodyKeepsItsCode(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x;

                                    public  int  P { get  =>  _x; set {|RH5417:{|} _x = value; } }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x;

                                     public  int  P
                                     {
                                         get  =>  _x;
                                         set
                                         {
                                             _x = value;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the signatures of an operator, a conversion operator, and a finalizer keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifyTheSignaturesOfOperatorsAndAFinalizerAreKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    public static  C operator +( C a, C b ) {|RH5417:{|} return a; }

                                    public static  implicit operator int( C c ) {|RH5417:{|} return 0; }

                                    ~C( ) {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public static  C operator +( C a, C b )
                                     {
                                         return a;
                                     }

                                     public static  implicit operator int( C c )
                                     {
                                         return 0;
                                     }

                                     ~C( )
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5417-003 example: an attribute list that holds several attributes stays one list on the signature's line,
    /// and a parameter list that spans lines keeps its lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifySpecificationExampleOfAnAttributeListAndAWrappedParameterListIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete, CLSCompliant(false)] public int M() {|RH5417:{|} return 1; }

                                    public int N(int a,
                                                    int b) {|RH5417:{|} return a; }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete, CLSCompliant(false)] public int M()
                                     {
                                         return 1;
                                     }

                                     public int N(int a,
                                                     int b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5417-003 example: a constructor initializer keeps its code, a lambda in it included, and so does a colon
    /// that ends the parameter list's line, because formatting moves the line break behind it across the colon, which is no join
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifySpecificationExampleOfAConstructorInitializerIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class B
                                {
                                    public B(Func<int> f)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    public C() : base(() => {
                                        return  1; }) {|RH5417:{|} int a = 0; }

                                    C(string s) :
                                        this() {|RH5417:{|} }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class B
                                 {
                                     public B(Func<int> f)
                                     {
                                     }
                                 }

                                 class C : B
                                 {
                                     public C() : base(() => {
                                         return  1; })
                                     {
                                         int a = 0;
                                     }

                                     C(string s) :
                                         this()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5417-003 example of a property initializer behind the accessor list: the initializer is a part and keeps its
    /// code, while the gap in front of it, behind the accessor list's closing brace, is laid out, and one fix corrects both bodies
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifySpecificationExampleOfAPropertyInitializerBehindTheAccessorListIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    public int P { get {|RH5417:{|} return field; } set {|RH5417:{|} field = value; } }  =  5;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public int P
                                     {
                                         get
                                         {
                                             return field;
                                         }
                                         set
                                         {
                                             field = value;
                                         }
                                     } =  5;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of a rare class: a property initializer behind the accessor list that spans lines, with a
    /// tab in front of a line that moves, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNoFixIsOfferedForAMultiLinePropertyInitializerWithATabInFrontOfALine(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public List<int> P { get {|RH5417:{|} return field; } } = new List<int>
                                    {
                                →1,  2
                                    };
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's example of a rare class: a tab in front of a comment line above a property initializer behind the
    /// accessor list, which moves with the initializer, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    public int Q { get {|RH5417:{|} return field; } }
                                →// c
                                    =  5;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's other side of the rare class: a tab in front of a property initializer on one line of its own
    /// withholds nothing, and the initializer keeps its code behind the accessor list's closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyATabInFrontOfAOneLinePropertyInitializerOnItsOwnLineWithholdsNothing(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    public int P { get {|RH5417:{|} return field; } }
                                →=  5;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public int P
                                     {
                                         get
                                         {
                                             return field;
                                         }
                                     } =  5;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of a property initializer behind the accessor list that spans lines: it moves as one
    /// piece with its <c>=</c>, so its later lines keep their offset to it and its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifySpecificationExampleOfAMultiLinePropertyInitializerMovesAsOnePiece(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public List<int> P { get {|RH5417:{|} return field; } } = new List<int>
                                                                                       {
                                                                                           1,  2
                                                                                       };
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     public List<int> P
                                     {
                                         get
                                         {
                                             return field;
                                         }
                                     } = new List<int>
                                             {
                                                 1,  2
                                             };
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of a property initializer behind the accessor list whose later line would start left of
    /// the member's line once its <c>=</c> moves behind the closing brace: it cannot keep its lines and is laid out as formatting
    /// lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifyAMultiLinePropertyInitializerThatCannotKeepItsLinesIsLaidOut(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public List<int> P { get {|RH5417:{|} return field; } } = new List<int>
                                    {
                                        1,  2
                                    };
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     public List<int> P
                                     {
                                         get
                                         {
                                             return field;
                                         }
                                     } = new List<int>
                                         {
                                             1,
                                             2
                                         };
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of a rare class: a signature that spans lines with a tab in front of one of its lines
    /// withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNoFixIsOfferedForASignatureThatSpansLinesWithATabInFrontOfALine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    public int N(int a,
                                →→→→→int b) {|RH5417:{|} return a; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies that a documentation comment between the attribute list and the first modifier of the signature stays where it
    /// is, with the modifier it stands in front of, and that the signature keeps its spacing, whether documentation comments are
    /// parsed or not
    /// </summary>
    /// <param name="parseDocumentation">Whether documentation comments are parsed as structured trivia</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(true, "\n", DisplayName = "Parsed, LF")]
    [DataRow(true, "\r\n", DisplayName = "Parsed, CRLF")]
    [DataRow(false, "\n", DisplayName = "Not parsed, LF")]
    [DataRow(false, "\r\n", DisplayName = "Not parsed, CRLF")]
    [Requirement("RH5417-003")]
    public async Task VerifyADocumentationCommentInTheSignatureStaysInFrontOfItsModifier(bool parseDocumentation, string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    /// <summary>x</summary>
                                    public  int  M() {|RH5417:{|} return 1; }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                     /// <summary>x</summary>
                                     public  int  M()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         if (parseDocumentation == false)
                         {
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         }
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    public  int  M( int  a ) {|#0:{|} return a; }

                                    public  void  N( ) {|#1:{|} M(1); }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public  int  M( int  a )
                                     {
                                         return a;
                                     }

                                     public  void  N( )
                                     {
                                         M(1);
                                     }
                                 }
                                 """;

        // Each fix lays out the braces of its own member's body and keeps that member's signature
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}