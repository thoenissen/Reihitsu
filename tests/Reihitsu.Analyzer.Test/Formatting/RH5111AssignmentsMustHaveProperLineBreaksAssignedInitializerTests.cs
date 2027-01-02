using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksAnalyzer"/> and <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/>
/// on initializers assigned inside an object initializer, whose opening brace is the start of the value whatever the initializer
/// holds and whatever its target is
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec example: a value below its equals sign is reported for an enum member, a declarator, an array
    /// initializer, and every initializer assigned inside an object initializer — one with elements, one that sets members, one
    /// that sets entries through an index, and an empty one assigned to an index
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    public async Task VerifySpecExampleValueBelowItsEqualsSignIsReported()
    {
        const string testData = """"
                                using System.Collections.Generic;

                                enum E
                                {
                                    {|RH5111:A =
                                        1|},
                                }

                                class C
                                {
                                    List<int> L { get; set; } = new();
                                    C Inner { get; set; }
                                    int P { get; set; }
                                    Dictionary<string, int> D { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var {|RH5111:s =
                                            """
                                            a
                                            """|};
                                        int[] {|RH5111:arr =
                                        {
                                            1
                                        }|};
                                        var c = new C
                                        {
                                            {|RH5111:P =
                                                1|},
                                            {|RH5111:L =
                                            {
                                                1
                                            }|},
                                            {|RH5111:Inner =
                                            {
                                                P = 1
                                            }|},
                                            {|RH5111:D =
                                            {
                                                ["a"] = 1
                                            }|},
                                            Map = {
                                                      {|RH5111:[0] =
                                                      {
                                                      }|}
                                                  }
                                        };
                                    }
                                }
                                """";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the spec example: an initializer assigned inside an object initializer whose opening brace stands on the line of
    /// the equals sign is not reported, also when its elements and its closing brace stand on later lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    public async Task VerifySpecExampleBraceOnTheEqualsLineIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; set; } = new();
                                    C Inner { get; set; }
                                    int P { get; set; }
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var c = new C
                                        {
                                            L = {
                                                    1
                                                },
                                            Inner = {
                                                        P = 1
                                                    },
                                            Map = {
                                                      [0] = {
                                                            }
                                                  }
                                        };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the opening brace of an object creation assigned to a member, which stands on a line of its own below the
    /// <c>new</c> on the equals line, is not reported: the value starts with <c>new</c> on the line of the equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    public async Task VerifyObjectCreationBehindTheEqualsSignWithItsBraceBelowIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    C Next { get; set; }
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    Next = new C
                                                           {
                                                               P = 1
                                                           }
                                                };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the spec example under LF and CRLF: the fix joins the opening brace of an initializer that sets members to the
    /// equals sign, lays out the member one level deeper than the brace and the closing brace under it, and leaves the object
    /// creation around the assignment as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5111-004")]
    public async Task VerifySpecExampleFixJoinsTheBraceOfAMemberSettingInitializer(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    C Inner { get; set; }
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                        {
                                            {|RH5111:Inner =
                                            {
                                                P = 1
                                            }|}
                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     C Inner { get; set; }
                                     int P { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                         {
                                             Inner = {
                                                         P = 1
                                                     }
                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty initializer whose opening brace stands below the equals sign is reported and that the fix joins
    /// the brace and puts the closing brace under it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    public async Task VerifyEmptyInitializerBelowTheEqualsSignIsReportedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> Items { get; } = new();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|#0:Items =
                                                    {
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> Items { get; } = new();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     Items = {
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an initializer that sets entries through an index, whose opening brace stands below the equals sign, is
    /// reported and that the fix joins the brace and lays out the entry and the closing brace from it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    public async Task VerifyDictionaryInitializerBelowTheEqualsSignIsReportedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<string, string> Headers { get; } = new();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|#0:Headers =
                                                    {
                                                        ["a"] = "b"
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<string, string> Headers { get; } = new();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     Headers = {
                                                                   ["a"] = "b"
                                                               }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an initializer assigned to an index, whose opening brace stands below the equals sign, is reported and that
    /// the fix joins the brace, while the member assignment around it, whose brace already stands on its equals line, is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    public async Task VerifyInitializerAssignedToAnIndexBelowTheEqualsSignIsReportedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    Dictionary<int, D> Map { get; } = new();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    Map = {
                                                              {|#0:[0] =
                                                              {
                                                                  X = 1
                                                              }|}
                                                          }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class D
                                 {
                                     public int X { get; set; }
                                 }

                                 class C
                                 {
                                     Dictionary<int, D> Map { get; } = new();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     Map = {
                                                               [0] = {
                                                                         X = 1
                                                                     }
                                                           }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code-fix result of the change: the fix of a declarator whose value starts below its equals sign lays out the
    /// object creation as the formatter does, and the initializer that sets members inside it, whose brace stood below its own
    /// equals sign and is reported too, gets its brace on the equals line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    public async Task VerifyFixOfADeclaratorJoinsTheBraceOfTheMemberSettingInitializerInsideIt()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }

                                    public D Inner { get; set; } = new D();

                                    public List<D> All { get; } = new List<D>();
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var {|RH5111:b =
                                            new D
                                            {
                                                {|RH5111:Inner =
                                                {
                                                    X = 1
                                                }|}
                                            }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class D
                                 {
                                     public int X { get; set; }

                                     public D Inner { get; set; } = new D();

                                     public List<D> All { get; } = new List<D>();
                                 }

                                 class C
                                 {
                                     void M()
                                     {
                                         var b = new D
                                                 {
                                                     Inner = {
                                                                 X = 1
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a comment or a <c>#pragma</c> directive between the equals sign and the opening brace of an initializer that
    /// sets members keeps the report, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    public async Task VerifyCommentOrPragmaInFrontOfTheBraceOfAMemberSettingInitializerKeepsTheReportWithoutCodeFix()
    {
        const string testData = """
                                class C
                                {
                                    C Inner { get; set; }
                                    C Other { get; set; }
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|RH5111:Inner =
                                                        // c
                                                    {
                                                        P = 1
                                                    }|},
                                                    {|RH5111:Other =
                                #pragma warning disable CS0168
                                                    {
                                                        P = 2
                                                    }|}
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies under LF and CRLF that the fix, which formats the whole property, keeps an attributed accessor list on the
    /// property's line when the object creation it joins to the equals sign is laid out over several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5111-004")]
    [Requirement("FMT-BREAK-024")]
    public async Task VerifyFixKeepsAnAttributedAccessorListOnThePropertyLineBehindAMultiLineObjectCreation(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5111:X P { [A] get; set; } =
                                        new X { A = 1 };|}
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                class X
                                {
                                    public int A { get; set; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     X P { [A] get; set; } = new X
                                                             {
                                                                 A = 1
                                                             };
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 class X
                                 {
                                     public int A { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside the assignment gets its missing space, and one that touches the assignment from outside
    /// stays as written, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentThatTouchesCodeInsideTheAssignmentGetsItsSpace(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  static int N(System.Func<int> f) => f();

                                  int[] A { get; } = new int[1];

                                  string M() => $"""
                                      {N(() =>
                                      {
                                          /* b */{|RH5111:A[0/* i */]
                                              = 1|};/* d */

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       static int N(System.Func<int> f) => f();

                                       int[] A { get; } = new int[1];

                                       string M() => $"""
                                           {N(() =>
                                           {
                                               /* b */A[0 /* i */] = 1;/* d */

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    public List<int> Items { get; } = new List<int>();

                                    public D Inner { get; } = new D();

                                    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

                                    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|#0:Items =
                                                    {
                                                    }|},
                                                    {|#1:Inner =
                                                    {
                                                        X = 1
                                                    }|},
                                                    {|#2:Headers =
                                                    {
                                                        ["a"] = "b"
                                                    }|},
                                                    Map = {
                                                              {|#3:[0] =
                                                              {
                                                                  X = 1
                                                              }|}
                                                          }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class D
                                 {
                                     public int X { get; set; }
                                 }

                                 class C
                                 {
                                     public List<int> Items { get; } = new List<int>();

                                     public D Inner { get; } = new D();

                                     public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

                                     public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     Items = {
                                                             },
                                                     Inner = {
                                                                 X = 1
                                                             },
                                                     Headers = {
                                                                   ["a"] = "b"
                                                               },
                                                     Map = {
                                                               [0] = {
                                                                         X = 1
                                                                     }
                                                           }
                                                 };
                                     }
                                 }
                                 """;

        // The change example: an empty initializer, one that sets members, one that sets entries through an index, and one
        // assigned to an index, each with its opening brace below the equals sign, are joined in one document
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 4),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}