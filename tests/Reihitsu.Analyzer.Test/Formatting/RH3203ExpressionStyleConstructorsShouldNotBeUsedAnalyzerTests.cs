using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer, RH3203ExpressionStyleConstructorsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the change doc's example for constructors: a comment behind an assignment operator in the expression body, which
    /// the formatter refuses, withholds the fix for either constructor, and both diagnostics stay
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-020")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentBehindAnAssignmentOperatorInTheExpressionBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _v;

                                  public C() {|RH3203:=> _v = // zero
                                      0|};

                                  public C(int v) {|RH3203:=> _v += // one
                                      v|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the change example: a comment trailing the arrow of a constructor withholds the fix, because the formatter refuses
    /// the constructor it would format, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentTrailingTheArrow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _v;

                                  public C(int v) {|RH3203:=> // c
                                      _v = v|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifying that an expression-bodied constructor is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3203-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodiedConstructorsAreDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3203
                                {
                                    public RH3203() {|#0:=> System.Console.WriteLine()|};
                                }
                                """;
        const string fixedData = """
                                 internal class RH3203
                                 {
                                     public RH3203()
                                     {
                                         System.Console.WriteLine();
                                     }
                                 }
                                 """;

        await Verify(testData.Replace("\r\n", "\n"),
                     fixedData.Replace("\r\n", "\n"),
                     Diagnostics(RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that multiple expression-bodied constructors are detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3203-001")]
    [Requirement("SHARED-BODY-002")]
    public async Task VerifyMultipleExpressionBodiedConstructorsAreDetected()
    {
        const string testData = """
                                internal class RH3203
                                {
                                    public RH3203() {|#0:=> System.Console.WriteLine()|};
                                    public RH3203(int i) {|#1:=> System.Console.WriteLine(i)|};
                                }

                                internal class RH3203Expression
                                {
                                    public RH3203Expression()
                                    {
                                        System.Console.WriteLine();
                                    }

                                    public RH3203Expression(int i)
                                    {
                                        System.Console.WriteLine(i);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a constructor whose expression body carries a directive before the expression is not
    /// reported, because the formatter refuses to rewrite it and the code fix could therefore not converge
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithDirectiveBeforeExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3203
                                {
                                    private int _value;

                                    public RH3203() =>
                                #pragma warning disable CS0618
                                        _value = 1;
                                #pragma warning restore CS0618
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment trailing the semicolon of a constructor follows the created closing brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentTrailingTheSemicolonFollowsTheCreatedClosingBrace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _value;

                                    public C() {|RH3203:=> _value = 1|}; // why
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _value;

                                     public C()
                                     {
                                         _value = 1;
                                     } // why
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a constructor whose expression body carries a directive after the expression is still
    /// reported and fixed, because that directive travels into the generated statement
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed()
    {
        const string testData = """
                                internal class RH3203
                                {
                                    private int _value;

                                    public RH3203() {|#0:=> _value = 1|}
                                #pragma warning disable CS0168
                                        ;
                                }
                                """;

        const string resultData = """
                                  internal class RH3203
                                  {
                                      private int _value;

                                      public RH3203()
                                      {
                                          _value = 1
                                  #pragma warning disable CS0168
                                              ;
                                      }
                                  }
                                  """;

        await Verify(testData.Replace("\r\n", "\n"),
                     resultData.Replace("\r\n", "\n"),
                     Diagnostics(RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies expression-bodied static constructors and constructors with an initializer are reported, while a
    /// constructor with a block body is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3203-001")]
    public async Task StaticAndInitializedExpressionBodiedConstructorsAreReported()
    {
        const string testData = """
                                class B
                                {
                                    public B(int v)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    private int _value;
                                    private static int s_count;

                                    static C() {|RH3203:=> s_count = 1|};

                                    public C(int value) : base(value) {|RH3203:=> _value = value|};

                                    public C() : this(0)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a constructor with a conditional directive between <c>=&gt;</c> and the expression is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithConditionalBeforeExpressionIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int _value;

                                    public C(int value) =>
                                #if DEBUG
                                        _value = value;
                                #else
                                        _value = 0;
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a constructor whose semicolon a region splits from the expression is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithRegionAroundSemicolonIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int _value;

                                    public C(int value) => _value = value
                                    #region R
                                        ;
                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a balanced conditional group between the expression and the semicolon does not block the conversion;
    /// with the symbol undefined, the group's code is disabled text and the expression ends before it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodyWithBalancedGroupBeforeSemicolonIsFixed()
    {
        const string testData = """
                                class C
                                {
                                    private int _value;

                                    public C(int value) {|RH3203:=> _value = value|}
                                #if DEBUG
                                        + 1
                                #endif
                                        ;
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _value;

                                      public C(int value)
                                      {
                                          _value = value
                                  #if DEBUG
                                          + 1
                                  #endif
                                              ;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies a static constructor and a throw-expression-bodied constructor are converted to the block bodies the
    /// formatter produces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyStaticAndThrowingConstructorsAreConverted()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private static int s_count;

                                    static C() {|RH3203:=> s_count = 1|};

                                    public C(string text) {|RH3203:=> throw new ArgumentException(text)|};
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      private static int s_count;

                                      static C()
                                      {
                                          s_count = 1;
                                      }

                                      public C(string text)
                                      {
                                          throw new ArgumentException(text);
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies the specified example: the fix replaces only the expression body, and keeps the documentation comment,
    /// the attribute on the constructor's line, and the spacing of the signature as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixFormatsOnlyTheReplacedBody(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private int _value;

                                    ///<summary>x</summary>
                                    [Obsolete] public  C( int value ) {|RH3203:=> _value = value|};
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      private int _value;

                                      ///<summary>x</summary>
                                      [Obsolete] public  C( int value )
                                      {
                                          _value = value;
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps a constructor initializer on the signature's line where it stands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheConstructorInitializerOnTheSignaturesLine()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    public C(int value)
                                    {
                                    }

                                    public C(string s) : this(s.Length) {|RH3203:=> Console.WriteLine(s)|};
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      public C(int value)
                                      {
                                      }

                                      public C(string s) : this(s.Length)
                                      {
                                          Console.WriteLine(s);
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix keeps the spacing of a constructor initializer and of the signature in front of it as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheSpacingOfTheConstructorInitializer()
    {
        const string testData = """
                                class B
                                {
                                    public B(int value)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    private int _value;

                                    public C( int value ) :  base( value ) {|RH3203:=> _value = value|};
                                }
                                """;

        const string resultData = """
                                  class B
                                  {
                                      public B(int value)
                                      {
                                      }
                                  }

                                  class C : B
                                  {
                                      private int _value;

                                      public C( int value ) :  base( value )
                                      {
                                          _value = value;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix keeps a constructor initializer on the line below the signature where it stands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsAConstructorInitializerOnTheLineBelowTheSignature()
    {
        const string testData = """
                                class C
                                {
                                    public C(int value)
                                    {
                                    }

                                    public C( string s )
                                        : this( s.Length ) {|RH3203:=> s.ToString()|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      public C(int value)
                                      {
                                      }

                                      public C( string s )
                                          : this( s.Length )
                                      {
                                          s.ToString();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix keeps the two blank lines above the converted constructor
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsTwoBlankLinesAboveTheConstructor()
    {
        const string testData = """
                                class C
                                {
                                    private int _value;


                                    public C() {|RH3203:=> _value = 1|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _value;


                                      public C()
                                      {
                                          _value = 1;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that Fix All converts two constructors of one type and keeps the spacing of both signatures
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixAllKeepsTheSignaturesOfTwoConstructors()
    {
        const string testData = """
                                class C
                                {
                                    private int _value;

                                    public  C( ) {|RH3203:=> _value = 1|};

                                    public C(  int value ) {|RH3203:=> _value = value|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _value;

                                      public  C( )
                                      {
                                          _value = 1;
                                      }

                                      public C(  int value )
                                      {
                                          _value = value;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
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
                              internal class RH3203
                              {
                                  private int _value;

                                  public RH3203() => _value = 1;

                                  public RH3203(int value) => _value = value;
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a constructor whose expression body the fix converts, and which shares its line with a field
    /// behind it, keeps its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAConstructorThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _v;

                                    public C(int v) {|RH3203:=> _v = v|}; int _b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _v;

                                     public C(int v)
                                     {
                                         _v = v;
                                     }
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a constructor whose expression body the fix converts, and which shares its line with a field in
    /// front of it, starts on the next line in the column of that line, and that its block is laid out from there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAConstructorThatSharesItsLineWithAFieldInFrontALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a; public C(int v) {|RH3203:=> _a = v|};
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     public C(int v)
                                     {
                                         _a = v;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a constructor whose expression body the fix converts, and which shares its line with a field in front
    /// of it and, across a comment, with a field behind it, gets lines of its own, and the comment stays behind the new
    /// closing brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixSeparatesAConstructorFromAFieldBehindItAcrossAComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a; public C(int v) {|RH3203:=> _a = v|}; /* c */ int _b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     public C(int v)
                                     {
                                         _a = v;
                                     } /* c */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported constructors on one line gives the result of the single fixes one after another,
    /// in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoConstructorsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _x;

                                    C() {|RH3203:=> _x = 1|}; C(int x) {|RH3203:=> _x = x|};
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _x;

                                     C()
                                     {
                                         _x = 1;
                                     }
                                     C(int x)
                                     {
                                         _x = x;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported constructors on one line with a comment in the gap between them gives the
    /// result of the single fixes one after another, in one iteration, and the comment stays behind the first closing brace,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _x;

                                    C() {|RH3203:=> _x = 1|}; /* c */ C(int x) {|RH3203:=> _x = x|};
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _x;

                                     C()
                                     {
                                         _x = 1;
                                     } /* c */
                                     C(int x)
                                     {
                                         _x = x;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: a comment behind the constructor initializer in front of the arrow withholds the fix, because
    /// the formatter refuses the constructor it would format, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheArrow(string endOfLine)
    {
        const string source = """
                              class B
                              {
                                  public B(int v)
                                  {
                                  }
                              }

                              class C : B
                              {
                                  private int _v;

                                  public C() : base(1) // c
                                      {|RH3203:=> _v = 1|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside the expression body of a constructor whose restore stands behind the
    /// member would have the new closing brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-005")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace()
    {
        const string source = """
                              class C
                              {
                                  private int _x;

                                  static int Foo(int a, int b)
                                  {
                                      return a + b;
                                  }

                                  public C() {|RH3203:=> _x = Foo(1,
                              #pragma warning disable CS0618
                                      2)|};
                              #pragma warning restore CS0618
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment between the expression and the semicolon withholds the fix, because the formatter refuses the
    /// constructor it would format, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheSemicolon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _v;

                                  public C(int v) {|RH3203:=> _v = v|} // c
                                      ;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix, which converts the expression body, leaves a constructor initializer wrapped behind its colon as
    /// written: the header is not the code its diagnostic is about
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixLeavesAnInitializerWrappedBehindItsColonAsWritten(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    C()
                                    {
                                    }

                                    C(int a)
                                        :
                                            this() {|RH3203:=> M()|};

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     C()
                                     {
                                     }

                                     C(int a)
                                         :
                                             this()
                                     {
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the converted constructor body as the formatter does, so a switch section in a lambda
    /// of the body, behind a section that ends with a closing brace, gets the blank line in front of it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [Requirement("FMT-BLANK-025")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambdaOfConstructor(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    C(int x) {|#0:=> Run(() =>
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    x++;

                                                    break;
                                                }
                                            default:
                                                {
                                                    x--;

                                                    break;
                                                }
                                        }
                                    })|};

                                    static void Run(Action a)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     C(int x)
                                     {
                                         Run(() =>
                                             {
                                                 switch (x)
                                                 {
                                                     case 1:
                                                         {
                                                             x++;

                                                             break;
                                                         }

                                                     default:
                                                         {
                                                             x--;

                                                             break;
                                                         }
                                                 }
                                             });
                                     }

                                     static void Run(Action a)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     Diagnostics(RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class RH3203
                                {
                                    private int _value;

                                    public RH3203() {|#0:=> _value = 1|};

                                    public RH3203(int value) {|#1:=> _value = value|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3203
                                  {
                                      private int _value;

                                      public RH3203()
                                      {
                                          _value = 1;
                                      }

                                      public RH3203(int value)
                                      {
                                          _value = value;
                                      }
                                  }
                                  """;

        // Verifies two expression-bodied constructors are fixed in one Fix All iteration
        return new FixAllScenario(testData.Replace("\r\n", "\n"),
                                  resultData.Replace("\r\n", "\n"),
                                  Diagnostics(RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}