using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for <see cref="RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer"/>
/// and <see cref="RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider"/> with a line break in the head of the
/// declaration, in front of its name
/// </summary>
[TestClass]
public class RH5408SimpleAutoPropertiesShouldBeSingleLinedWrappedHeadTests : BatchCodeFixTestsBase<RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer, RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider>
{
    #region Fields

    /// <summary>
    /// The line breaks every head is verified with
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that a property is reported for a line break in any gap of its head, under LF and CRLF, and that the fix joins it
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <param name="joinedHead">The head as the fix writes it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.JoinedHeads), typeof(WrappedHeadRows))]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyWrappedHeadIsReportedAndJoined(string head, string joinedHead)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyEachFix(WrapInClass($"{{|RH5408:{WriteMember(head)}|}}"), WrapInClass(WriteMember(joinedHead)), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text at a line break of the head does not keep the property from being reported,
    /// under LF and CRLF, and that no code fix is offered
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsWithTriviaAtTheLineBreak), typeof(WrappedHeadRows))]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyWrappedHeadWithTriviaIsReportedWithoutAFix(string head)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoFix(WrapInClass($"{{|RH5408:{WriteMember(head)}|}}"), endOfLine);
        }
    }

    /// <summary>
    /// Verifies the other side: a comment in a head on one line does not make the head wrapped, so the property is not reported
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsWithACommentOnOneLine), typeof(WrappedHeadRows))]
    [Requirement("RH5408-002")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyHeadOnOneLineWithACommentIsNotReported(string head)
    {
        await Verify(WrapInClass(WriteMember(head)), AllowUnsafe);
    }

    /// <summary>
    /// Verifies that the attribute lists of a property, the line breaks behind them, and the trivia in front of its first modifier are not
    /// part of the head
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsBehindOtherLineBreaks), typeof(WrappedHeadRows))]
    [Requirement("RH5408-002")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyLineBreaksInFrontOfTheHeadAreNotReported(string head)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await Verify(ConvertEndOfLine(WrapInClass(WriteMember(head)), endOfLine), AllowUnsafe);
        }
    }

    /// <summary>
    /// Verifies that a modifier written once per branch of a conditional group makes the head wrapped: the directive stands between the
    /// modifier and the type
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyModifierWrittenInAConditionalGroupIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if DEBUG
                                  public
                              #else
                                  {|RH5408:internal
                              #endif
                                      int R { get; set; }|}
                              }
                              """;

        await VerifyNoFix(source, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a line break between the type and the name, behind the modifier, or inside the type is reported
    /// from the first modifier to the end of the declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    public async Task VerifySpecificationExampleOfALineBreakInTheHeadIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5408:public int
                                      A
                                  {
                                      get;
                                      set;
                                  }|}

                                  {|RH5408:public
                                      int B { get; set; }|}

                                  {|RH5408:public (int X,
                                          int Y) D { get; set; }|}
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies the specification example: a line break inside the value of the initializer does not hide one in the accessor list, in the
    /// head, or behind the equals sign
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-002")]
    public async Task VerifySpecificationExampleOfALineBreakNextToAWrappedValueIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5408:int A
                                  {
                                      get;
                                      set;
                                  } = N(1,
                                        2);|}

                                  {|RH5408:int
                                      B { get; set; } = N(1,
                                                          2);|}

                                  {|RH5408:int D { get; set; } =
                                      N(1,
                                        2);|}

                                  static int N(int a, int b) => a;
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies the specification example: the fix joins the line breaks of the head, those inside its type included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-005")]
    public async Task VerifySpecificationExampleFixJoinsTheHead(string endOfLine)
    {
        const string testCode = """
                                unsafe class C
                                {
                                    {|RH5408:public int
                                        A
                                    {
                                        get;
                                        set;
                                    }|}

                                    {|RH5408:public
                                        int B { get; set; }|}

                                    {|RH5408:public (int X,
                                            int Y) D
                                    {
                                        get;
                                        set;
                                    }|}

                                    {|RH5408:(int X,
                                     int Y) E { get; set; }|}

                                    {|RH5408:int[
                                        ] F { get; set; }|}

                                    {|RH5408:delegate* unmanaged[Cdecl,
                                                        SuppressGCTransition]<int, void> G
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedCode = """
                                 unsafe class C
                                 {
                                     public int A { get; set; }

                                     public int B { get; set; }

                                     public (int X, int Y) D { get; set; }

                                     (int X, int Y) E { get; set; }

                                     int[] F { get; set; }

                                     delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> G { get; set; }
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a line break, a comment, and a directive inside the value of the initializer stay, and the rest of
    /// the declaration is put on one line around the value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifySpecificationExampleFixPutsTheDeclarationOnOneLineAroundTheValue(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    {|RH5408:int A
                                    {
                                        get;
                                        set;
                                    } = N(1,
                                          2);|}

                                    {|RH5408:int
                                        B { get; set; } = N(1,
                                                            2);|}

                                    {|RH5408:public Dictionary<int, string> D
                                    {
                                        get;
                                        set;
                                    } = new Dictionary<int, string>
                                        {
                                            // The default name
                                            [0] = "none"
                                        };|}

                                    {|RH5408:int E
                                    {
                                        get;
                                        set;
                                    } = N(
                                          /* first */
                                          1, 2);|}

                                    {|RH5408:int F
                                    {
                                        get;
                                        set;
                                    } = N(1,
                                #pragma warning disable CS0618
                                          2);|}
                                #pragma warning restore CS0618

                                    static int N(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int A { get; set; } = N(1,
                                                             2);

                                     int B { get; set; } = N(1,
                                                             2);

                                     public Dictionary<int, string> D { get; set; } = new Dictionary<int, string>
                                                                                      {
                                                                                          // The default name
                                                                                          [0] = "none"
                                                                                      };

                                     int E { get; set; } = N(
                                                             /* first */
                                                             1,
                                                             2);

                                     int F { get; set; } = N(1,
                                 #pragma warning disable CS0618
                                                             2);
                                 #pragma warning restore CS0618

                                     static int N(int a, int b) => a;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment in front of the semicolon, also behind a value on several lines, and one behind the
    /// question mark of a conditional expression leave the property reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifySpecificationExampleOfAnInitializerTheFormatterRefusesWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class C
                              {
                                  {|RH5408:public Dictionary<int, string> Value
                                  {
                                      get;
                                      set;
                                  } = new Dictionary<int, string>() /* note */;|}

                                  {|RH5408:int Sum
                                  {
                                      get;
                                      set;
                                  } = 1
                                      + 2 /* note */;|}

                                  {|RH5408:int Branch
                                  {
                                      get;
                                      set;
                                  } = true ? // note
                                      1 : 2;|}
                              }
                              """;

        await VerifyNoFix(source, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive in the head does not silence the rule, on one line next to a wrapped
    /// accessor list and at a line break alike, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifySpecificationExampleOfACommentOrDirectiveInTheHeadWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5408:public int // note
                                      A
                                  {
                                      get;
                                      set;
                                  }|}

                                  {|RH5408:public int /* note */ B
                                  {
                                      get;
                                      set;
                                  }|}

                                  {|RH5408:public
                              #if DEBUG
                              #endif
                                      int D { get; set; }|}
                              }
                              """;

        await VerifyNoFix(source, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break in front of or behind the equals sign, or in front of the semicolon, is reported and joined next to a value
    /// on several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyFixJoinsTheGapsAroundAWrappedValue(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5408:int A { get; set; } =
                                        N(1,
                                          2);|}

                                    {|RH5408:int B { get; set; }
                                        = N(1,
                                            2);|}

                                    {|RH5408:int D { get; set; } = N(1,
                                                            2)
                                        ;|}

                                    static int N(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int A { get; set; } = N(1,
                                                             2);

                                     int B { get; set; } = N(1,
                                                             2);

                                     int D { get; set; } = N(1,
                                                             2);

                                     static int N(int a, int b) => a;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a comment or a directive between the accessors, in front of the accessor list, or in front of the equals sign
    /// or the value keeps a property from being reported, also when its head or its value spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentOutsideTheHeadAndTheValueKeepsAPropertyWithAWrappedHeadFromBeingReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int
                                      A { get; /* c */ set; }

                                  int
                                      B // c
                                  {
                                      get;
                                  }

                                  int
                                      D { get; set; } // c
                                      = 5;

                                  int
                                      E { get; set; } = /* c */ 5;

                                  int F
                                  {
                                      get;
                                      set;
                                  } = // c
                                      N(1,
                                        2);

                                  int G { get; set; } =
                              #if X
                              #endif
                                      N(1,
                                        2);

                                  static int N(int a, int b) => a;
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies that a value on several lines that also holds a comment, a directive, or disabled text does not make a property on one line
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-003")]
    public async Task VerifyPropertyWhoseOnlyLineBreaksAreInsideTheValueIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int A { get; set; } = N(1, // c
                                                          2);

                                  int B { get; set; } = N(1,
                              #if X
                                                          3);
                              #else
                                                          2);
                              #endif

                                  static int N(int a, int b) => a;
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies that the fix leaves a conditional group with its disabled text inside the value as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifyFixKeepsDisabledTextInsideTheValue(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5408:int A
                                    {
                                        get;
                                        set;
                                    } = N(1,
                                #if DEBUG
                                          2);
                                #else
                                          3);|}
                                #endif

                                    static int N(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int A { get; set; } = N(1,
                                 #if DEBUG
                                           2);
                                 #else
                                                             3);
                                 #endif

                                     static int N(int a, int b) => a;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies for every kind of value that spans several lines between braces or brackets that a wrapped accessor list in front of
    /// it is reported, and that the fix gives the layout of the formatter
    /// </summary>
    /// <param name="type">The type of the property</param>
    /// <param name="value">The value of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("object", "new C\n    {\n        P = 1\n    }", DisplayName = "Object initializer")]
    [DataRow("object", "new List<int>\n    {\n        1,\n        2\n    }", DisplayName = "Collection initializer")]
    [DataRow("int[]", "new[]\n    {\n        1,\n        2\n    }", DisplayName = "Array initializer")]
    [DataRow("int[]", "[\n        1,\n        2\n    ]", DisplayName = "Collection expression")]
    [DataRow("Func<int>", "() =>\n    {\n        return 1;\n    }", DisplayName = "Lambda with a block")]
    [DataRow("int", "S switch\n    {\n        1 => 2,\n        _ => 3\n    }", DisplayName = "Switch expression")]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-005")]
    public async Task VerifyAccessorListInFrontOfAWrappedValueWithBracesOrBracketsIsJoinedAsTheFormatterJoinsIt(string type, string value)
    {
        await VerifyAccessorListInFrontOfAValueIsJoined(type, value);
    }

    /// <summary>
    /// Verifies for every kind of value that spans several lines without braces or brackets around them that a wrapped accessor list
    /// in front of it is reported, and that the fix gives the layout of the formatter
    /// </summary>
    /// <param name="type">The type of the property</param>
    /// <param name="value">The value of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("string", "\"\"\"\n    a\n    \"\"\"", DisplayName = "Raw string")]
    [DataRow("string", "$\"\"\"\n    a{1}\n    \"\"\"", DisplayName = "Interpolated raw string")]
    [DataRow("string", "@\"a\nb\"", DisplayName = "Verbatim string")]
    [DataRow("IEnumerable<int>", "from x in new[] { 1 }\n    where x > 0\n    select x", DisplayName = "Query")]
    [DataRow("int", "S > 0\n        ? 1\n        : 2", DisplayName = "Conditional expression")]
    [DataRow("string", "\"a\".Trim()\n       .Trim()", DisplayName = "Chain")]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-005")]
    public async Task VerifyAccessorListInFrontOfAWrappedValueWithoutBracesIsJoinedAsTheFormatterJoinsIt(string type, string value)
    {
        await VerifyAccessorListInFrontOfAValueIsJoined(type, value);
    }

    /// <summary>
    /// Verifies for every kind of value that spans several lines between braces or brackets that the property is not reported when
    /// nothing else does
    /// </summary>
    /// <param name="type">The type of the property</param>
    /// <param name="value">The value of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("object", "new C\n    {\n        P = 1\n    }", DisplayName = "Object initializer")]
    [DataRow("object", "new List<int>\n    {\n        1,\n        2\n    }", DisplayName = "Collection initializer")]
    [DataRow("int[]", "new[]\n    {\n        1,\n        2\n    }", DisplayName = "Array initializer")]
    [DataRow("int[]", "[\n        1,\n        2\n    ]", DisplayName = "Collection expression")]
    [DataRow("Func<int>", "() =>\n    {\n        return 1;\n    }", DisplayName = "Lambda with a block")]
    [DataRow("int", "S switch\n    {\n        1 => 2,\n        _ => 3\n    }", DisplayName = "Switch expression")]
    [Requirement("RH5408-002")]
    public async Task VerifyPropertyOnTheLineOfAWrappedValueWithBracesOrBracketsIsNotReported(string type, string value)
    {
        await VerifyPropertyOnTheLineOfAValueIsNotReported(type, value);
    }

    /// <summary>
    /// Verifies for every kind of value that spans several lines without braces or brackets around them that the property is not
    /// reported when nothing else does
    /// </summary>
    /// <param name="type">The type of the property</param>
    /// <param name="value">The value of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("string", "\"\"\"\n    a\n    \"\"\"", DisplayName = "Raw string")]
    [DataRow("string", "$\"\"\"\n    a{1}\n    \"\"\"", DisplayName = "Interpolated raw string")]
    [DataRow("string", "@\"a\nb\"", DisplayName = "Verbatim string")]
    [DataRow("IEnumerable<int>", "from x in new[] { 1 }\n    where x > 0\n    select x", DisplayName = "Query")]
    [DataRow("int", "S > 0\n        ? 1\n        : 2", DisplayName = "Conditional expression")]
    [DataRow("string", "\"a\".Trim()\n       .Trim()", DisplayName = "Chain")]
    [Requirement("RH5408-002")]
    public async Task VerifyPropertyOnTheLineOfAWrappedValueWithoutBracesIsNotReported(string type, string value)
    {
        await VerifyPropertyOnTheLineOfAValueIsNotReported(type, value);
    }

    /// <summary>
    /// Verifies that Fix All corrects every property whose fix is offered in one iteration and leaves the one with a comment in its head
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-005")]
    public async Task VerifyFixAllLeavesThePropertyWithACommentInItsHead(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5408:public
                                        int A { get; set; }|}

                                    {|RH5408:int // c
                                        B { get; set; }|}

                                    {|RH5408:(int X,
                                     int Y) D
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public int A { get; set; }

                                     {|RH5408:int // c
                                         B { get; set; }|}

                                     (int X, int Y) D { get; set; }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Wraps a member in a class with the using directives and the interface the heads use
    /// </summary>
    /// <param name="member">The member</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string member)
    {
        return $"using System;\nusing System.Collections.Generic;\n\ninterface I<T>\n{{\n    T P {{ get => default; set {{ }} }}\n}}\n\nunsafe class C : I<int>\n{{\n    {member}\n}}";
    }

    /// <summary>
    /// Writes the reported member with a head
    /// </summary>
    /// <param name="head">The head, with <c>N</c> in the place of the name</param>
    /// <returns>The member</returns>
    private static string WriteMember(string head)
    {
        return $"{WrappedHeadRows.WithName(head, "P")} {{ get; set; }}";
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix, and that applying the fix once per marked
    /// diagnostic to the raw text returns exactly the expected text
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEachFix(string source, string fixedSource, string endOfLine)
    {
        var expected = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(ConvertEndOfLine(source, endOfLine), expected, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));

        var current = RemoveMarkup(ConvertEndOfLine(source, endOfLine));
        var diagnosticCount = source.Split("{|RH5408:").Length - 1;

        for (var index = 0; index < diagnosticCount; index++)
        {
            current = await ApplyCodeFixAsync(current);
        }

        Assert.AreEqual(expected, current);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source, and that no code fix is offered for any of them
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="endOfLine">Line break of the source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFix(string source, string endOfLine)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Compiles the test project with unsafe code
    /// </summary>
    /// <param name="test">The test to configure</param>
    private static void AllowUnsafe(CSharpAnalyzerVerifierTest<RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer> test)
    {
        test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject);
    }

    /// <summary>
    /// Verifies that a wrapped accessor list in front of the given value is reported, and that the fix gives the layout of the
    /// formatter
    /// </summary>
    /// <param name="type">The type of the property</param>
    /// <param name="value">The value of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyAccessorListInFrontOfAValueIsJoined(string type, string value)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{{\n    public static int S;\n\n    public int P;\n\n    {{|RH5408:{type} A\n    {{\n        get;\n        set;\n    }} = {value};|}}\n}}";

            await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(source, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a property on one line in front of the given value is not reported
    /// </summary>
    /// <param name="type">The type of the property</param>
    /// <param name="value">The value of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPropertyOnTheLineOfAValueIsNotReported(string type, string value)
    {
        await Verify($"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{{\n    public static int S;\n\n    public int P;\n\n    {type} A {{ get; set; }} = {value};\n}}");
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class C
                                {
                                    {|#0:public
                                        int A { get; set; }|}
                                    {|#1:public int
                                        B { get; set; }|}
                                    {|#2:public (int X,
                                            int Y) D { get; set; }|}
                                }
                                """;
        const string fixedCode = """
                                 internal class C
                                 {
                                     public int A { get; set; }
                                     public int B { get; set; }
                                     public (int X, int Y) D { get; set; }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}