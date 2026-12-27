using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/> on where a comment, a directive, or excluded code
/// withholds the fix: in the two gaps around the <c>=</c> it does, anywhere else in or around the construct it does not by itself
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec example: a comment in a property's accessor list, a comment inside an initializer that is the value, a
    /// comment inside the target, and code an <c>#if</c> excludes inside the value do not withhold the fix, and each fix gives the
    /// layout formatting the document gives the construct, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentsAndExcludedCodeOutsideTheGapsAroundTheEqualsSignDoNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int[] A = new int[2];

                                    C Inner { get; set; }

                                    int X { get; set; }

                                    {|RH5111:int P { get;
                                        /* c */
                                        set; }
                                        = 5;|}

                                    void M()
                                    {
                                        var c = new C
                                        {
                                            {|RH5111:Inner =
                                            {
                                                // c
                                                X = 1
                                            }|}
                                        };

                                        {|RH5111:A[
                                            /* i */
                                            0]
                                            = 1|};

                                        var {|RH5111:x =
                                            N(1,
                                #if NEVER
                                              3,
                                #endif
                                              2)|};
                                    }

                                    int N(int a, int b) => a + b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int[] A = new int[2];

                                     C Inner { get; set; }

                                     int X { get; set; }

                                     int P
                                     {
                                         get;

                                         /* c */
                                         set;
                                     } = 5;

                                     void M()
                                     {
                                         var c = new C
                                         {
                                             Inner = {
                                                         // c
                                                         X = 1
                                                     }
                                         };

                                         A[
                                           /* i */
                                           0] = 1;

                                         var x = N(1,
                                 #if NEVER
                                               3,
                                 #endif
                                                   2);
                                     }

                                     int N(int a, int b) => a + b;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own inside an initializer that is the value of a member setting does not
    /// withhold the fix, which joins the initializer's brace onto the <c>=</c> and keeps the comment below it, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInsideAnInitializerThatIsTheValueDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    C Inner { get; set; }
                                    int X { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                        {
                                            {|RH5111:Inner =
                                            {
                                                // c
                                                X = 1
                                            }|}
                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     C Inner { get; set; }
                                     int X { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                         {
                                             Inner = {
                                                         // c
                                                         X = 1
                                                     }
                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: a comment in a lambda that is the value of an assignment does not withhold the fix,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInALambdaThatIsTheValueDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a;
                                        {|RH5111:a =
                                            () =>
                                            {
                                                // c
                                                M();
                                            }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action a;
                                         a = () =>
                                             {
                                                 // c
                                                 M();
                                             };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a comment on a line of its own below the <c>;</c>, outside the construct, does not withhold
    /// the fix of an assignment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentBelowTheSemicolonDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int x;
                                        {|RH5111:x =
                                            1|};
                                        // c
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int x;
                                         x = 1;
                                         // c
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the <c>;</c> of an assignment withholds the fix, because the fix would change the line
    /// the comment stands on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyCommentBehindTheSemicolonWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int x;
                                      {|RH5111:x =
                                          1|}; // c
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment between an assignment's target and its <c>=</c>, on the target's line or at its end, keeps the
    /// report and withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInFrontOfTheEqualsSignOfAnAssignmentWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int x;
                                        {|RH5111:x /* c */
                                            = 1|};
                                        {|RH5111:x // c
                                            = 2|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between an assignment's target and its <c>=</c> withholds the fix whether the
    /// documentation comments are parsed or not
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    public async Task VerifyMultiLineDocumentationCommentInFrontOfTheEqualsSignWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int x;
                                        {|RH5111:x /** c */
                                            = 1|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies the spec example: a comment between a declaration's type and the declarator's name stands outside the gaps, but
    /// the formatter refuses the declaration the fix formats, so the fix is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentBetweenTypeAndNameOfADeclarationWithholdsTheFixThroughTheFormatter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        int /* t */ {|RH5111:x
                                            = 1|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between a local declaration's type and the declarator's name withholds the fix, because the
    /// formatter refuses the declaration (FMT-UNSUP-017), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaBetweenTypeAndNameOfALocalDeclarationWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int
                                #pragma warning disable CS0219
                                            {|RH5111:x
                                            = 1|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between a field declaration's type and the declarator's name withholds the fix, because the
    /// formatter refuses the declaration (FMT-UNSUP-017), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaBetweenTypeAndNameOfAFieldDeclarationWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int
                                #pragma warning disable CS0414
                                        {|RH5111:x
                                        = 1|};
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> in front of the second declarator of a declaration does not withhold the fix of that
    /// declarator, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaInFrontOfASecondDeclaratorDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int a = 1,
                                #pragma warning disable CS0219
                                            {|RH5111:b
                                            = 2|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int a = 1,
                                 #pragma warning disable CS0219
                                             b = 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declarator an <c>#if</c> excludes between the type and the reported declarator withholds the fix, because
    /// the formatter refuses the declaration (FMT-UNSUP-017), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyExcludedCodeBetweenTheTypeAndTheDeclaratorWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int
                                #if NEVER
                                            y = 0,
                                #endif
                                            {|RH5111:x
                                            = 1|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between the type and the declarator of a <c>for</c> statement withholds the fix, because the
    /// formatter refuses the statement (FMT-UNSUP-017), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaInFrontOfTheDeclaratorOfAForStatementWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        for (int
                                #pragma warning disable CS0168
                                            {|RH5111:i
                                            = 0|}; i < 1; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between the type and the declarator of a <c>using</c> statement withholds the fix, because the
    /// formatter refuses the statement (FMT-UNSUP-017), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaInFrontOfTheDeclaratorOfAUsingStatementWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        using (var
                                #pragma warning disable CS0168
                                            {|RH5111:s
                                            = new System.IO.MemoryStream()|})
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between a property's attribute list and its type does not withhold the fix,
    /// which lays the property out as formatting the document does, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentBehindTheAttributeListOfAPropertyDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5111:[System.Obsolete]
                                    /* c */
                                    int P { get; set; }
                                        = 5;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [System.Obsolete]

                                     /* c */
                                     int P { get; set; } = 5;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an <c>#if</c> group with excluded code in a property's accessor list does not withhold the fix, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyConditionalDirectiveInTheAccessorListOfAPropertyDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5111:int P
                                    {
                                        get;
                                #if DEBUG
                                        set;
                                #else
                                        set;
                                #endif
                                    }
                                        = 5;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P
                                     {
                                         get;
                                 #if DEBUG
                                         set;
                                 #else
                                         set;
                                 #endif
                                     } = 5;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between a property's accessor list and its <c>=</c> keeps the report and withholds the fix,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaInFrontOfTheEqualsSignOfAPropertyWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5111:int P { get; set; }
                                #pragma warning disable CS0168
                                        = 5;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment between a property's <c>=</c> and its value keeps the report and withholds the fix, because the
    /// formatter refuses the property the fix formats, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentBehindTheEqualsSignOfAPropertyWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5111:int P { get; set; } = // c
                                        5;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own inside a parameter's attribute list does not withhold the fix of its
    /// default value, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInTheAttributeListOfAParameterDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class NAttribute : System.Attribute;

                                class C
                                {
                                    void M({|RH5111:[N
                                            /* c */
                                            ] string a
                                               = ""|})
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class NAttribute : System.Attribute;

                                 class C
                                 {
                                     void M([N

                                             /* c */
                                             ] string a = "")
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between a parameter's attribute list and its type does not withhold the fix of its default
    /// value, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaBehindTheAttributeListOfAParameterDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class NAttribute : System.Attribute;

                                class C
                                {
                                    void M({|RH5111:[N]
                                #pragma warning disable CS0168
                                           string a
                                               = ""|})
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class NAttribute : System.Attribute;

                                 class C
                                 {
                                     void M([N]
                                 #pragma warning disable CS0168
                                            string a = "")
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between a parameter's name and the <c>=</c> of its default value keeps the report and
    /// withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaInFrontOfTheEqualsSignOfAParameterWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M({|RH5111:int a
                                #pragma warning disable CS0168
                                               = 1|})
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own inside an enum member's attribute list does not withhold the fix, and that
    /// the formatted enum member starts its own line behind that list, as behind every other list, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                enum E
                                {
                                    {|RH5111:[System.Obsolete
                                        /* c */
                                    ] A
                                        = 1|},
                                    B
                                }
                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     [System.Obsolete

                                      /* c */
                                      ]
                                     A = 1,
                                     B
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own inside an enum member's value, behind its first token, does not withhold
    /// the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInsideTheValueOfAnEnumMemberDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                enum E
                                {
                                    {|RH5111:A
                                        = 1
                                            /* c */
                                            | 2|},
                                    B
                                }
                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     A = 1

                                         /* c */
                                         | 2,
                                     B
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between an enum member's attribute list and its name does not withhold the fix, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaBehindTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                enum E
                                {
                                    {|RH5111:[System.Obsolete]
                                #pragma warning disable CS0168
                                    A
                                        = 1|},
                                    B
                                }
                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     [System.Obsolete]
                                 #pragma warning disable CS0168
                                     A = 1,
                                     B
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between an enum member's name and its <c>=</c> keeps the report and withholds the fix, under
    /// LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyPragmaInFrontOfTheEqualsSignOfAnEnumMemberWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                enum E
                                {
                                    {|RH5111:A
                                #pragma warning disable CS0168
                                        = 1|},
                                    B
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment between an enum member's own <c>=</c> and its value keeps the report and withholds the fix, because
    /// the formatter refuses the enum the fix formats, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentBehindTheEqualsSignOfAnEnumMemberWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                enum E
                                {
                                    {|RH5111:A = // c
                                        1|},
                                    B
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of an assignment is offered while a nested member setting in its value, with a comment in front of
    /// its own <c>=</c>, stays reported without a fix, and that the outer fix leaves the nested member setting as written, under
    /// LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOuterFixIsOfferedWhileANestedAssignmentWithACommentInFrontOfItsEqualsSignStaysWithheld(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        C c;
                                        {|RH5111:c
                                            = new C
                                            {
                                                {|RH5111:P // c
                                                    = 1|}
                                            }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     void M()
                                     {
                                         C c;
                                         c = new C
                                             {
                                                 {|RH5111:P // c
                                                     = 1|}
                                             };
                                     }
                                 }
                                 """;
        var source = ConvertEndOfLine(testData, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData, endOfLine);

        await Verify(source,
                     fixedSource,
                     static test =>
                            {
                                // The nested diagnostic whose fix is withheld stays and is marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });

        Assert.AreEqual(RemoveMarkup(fixedSource), await ApplyCodeFixAsync(RemoveMarkup(source)));

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(fixedSource),
                                                   RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId,
                                                   static root => root.DescendantNodes()
                                                                      .OfType<AssignmentExpressionSyntax>()
                                                                      .Single(assignment => assignment.Left is IdentifierNameSyntax { Identifier.ValueText: "P" })
                                                                      .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that one application of the fix of an assignment also lays out a nested member setting whose value holds a
    /// comment on a line of its own, so neither diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneFixOfAnAssignmentLaysOutANestedAssignmentWithACommentInsideItsValue(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        C c;
                                        {|RH5111:c
                                            = new C { {|RH5111:P
                                                = F(1,
                                                    // c
                                                    2)|} }|};
                                    }

                                    int F(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     void M()
                                     {
                                         C c;
                                         c = new C
                                             {
                                                 P = F(1,

                                                       // c
                                                       2)
                                             };
                                     }

                                     int F(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All over an assignment and a nested member setting in its value, without any comment, gives in one
    /// application the result of the single fixes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllOverANestedAssignmentWithoutACommentConvergesInOneApplication(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        C c;
                                        {|RH5111:c
                                            = new C { {|RH5111:P
                                                = F(1,
                                                    2)|} }|};
                                    }

                                    int F(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     void M()
                                     {
                                         C c;
                                         c = new C
                                             {
                                                 P = F(1,
                                                       2)
                                             };
                                     }

                                     int F(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test =>
                            {
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies the change doc's example: a comment in front of the opening brace of the property's list of auto accessors
    /// withholds the fix, because the fix formats the property, which the formatter refuses (FMT-UNSUP-025), while the
    /// diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForACommentInFrontOfTheOpeningBraceOfTheAccessorList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5111:int V /* v */ { get; set; } =
                                      5;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        C c;
                                        {|#0:c
                                            = new C { {|#1:P
                                                = F(1,
                                                    // c
                                                    2)|} }|};
                                    }

                                    int F(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     void M()
                                     {
                                         C c;
                                         c = new C
                                             {
                                                 P = F(1,

                                                       // c
                                                       2)
                                             };
                                     }

                                     int F(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        // Verifies that Fix All over an assignment and a nested member setting whose value holds a comment converges in one application
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config =>
                                         {
                                             config.NumberOfIncrementalIterations = 1;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}