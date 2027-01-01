using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer"/> and
/// <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider"/>: an object initializer assigned inside
/// another object initializer
/// </summary>
[TestClass]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyAssignedInitializerTests : BatchCodeFixTestsBase<RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer, RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that an assigned initializer of each kind whose closing brace is not in the column of its opening brace is
    /// reported on the whole assignment, and that the fix puts the brace there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task AssignedInitializersWithAMisplacedClosingBraceAreReportedOnTheAssignmentAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<string, int> Headers { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Items = {
                                                      }|},
                                                    {|RH5301:Inner = {
                                                                P = 1
                                                          }|},
                                                    {|RH5301:Headers = {
                                                                  ["a"] = 1 }|},
                                                    Map = {
                                                              {|RH5301:[0] = {
                                                                        P = 1
                                                              }|}
                                                          }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }
                                     List<int> Items { get; } = new();
                                     Dictionary<string, int> Headers { get; } = new();
                                     Dictionary<int, C> Map { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Items = {
                                                             },
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Headers = {
                                                                   ["a"] = 1
                                                               },
                                                     Map = {
                                                               [0] = {
                                                                         P = 1
                                                                     }
                                                           }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that an assigned initializer of each kind whose closing brace is in the column of its opening brace is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    public async Task LaidOutAssignedInitializersAreNotReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<string, int> Headers { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Items = {
                                                            },
                                                    Inner = {
                                                                P = 1
                                                            },
                                                    Headers = {
                                                                  ["a"] = 1
                                                              },
                                                    Map = {
                                                              [0] = {
                                                                        P = 1
                                                                    }
                                                          }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an empty initializer, one that sets members, and one with index entries, each assigned to an index, are
    /// reported for a misplaced closing brace and for a misplaced member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task InitializersAssignedToAnIndexAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    Dictionary<int, C> Map { get; } = new();
                                    Dictionary<int, Dictionary<string, int>> Nested { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Map = {
                                                              {|RH5301:[0] = {
                                                                }|},
                                                              [1] = {
                                                                  {|RH5301:P = 1|}
                                                                    }
                                                          },
                                                    Nested = {
                                                                 {|RH5301:[0] = {
                                                                           ["a"] = 1
                                                                   }|},
                                                                 [1] = {
                                                                             {|RH5301:["b"] = 2|}
                                                                       }
                                                             }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }
                                     Dictionary<int, C> Map { get; } = new();
                                     Dictionary<int, Dictionary<string, int>> Nested { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Map = {
                                                               [0] = {
                                                                     },
                                                               [1] = {
                                                                         P = 1
                                                                     }
                                                           },
                                                     Nested = {
                                                                  [0] = {
                                                                            ["a"] = 1
                                                                        },
                                                                  [1] = {
                                                                            ["b"] = 2
                                                                        }
                                                              }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that an assigned initializer whose opening brace stands below the equals sign is measured from that brace: an
    /// aligned block is not reported, a misaligned one is, and the fix puts the brace on the line of the equals sign
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    [Requirement("FMT-BREAK-016")]
    public async Task AssignedInitializerBelowTheEqualsSignIsMeasuredFromItsOpeningBrace(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<string, int> Headers { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner =
                                                    {
                                                        P = 1
                                                    },
                                                    {|RH5301:Headers =
                                                    {
                                                      ["a"] = 1
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }
                                     List<int> Items { get; } = new();
                                     Dictionary<string, int> Headers { get; } = new();
                                     Dictionary<int, C> Map { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner =
                                                     {
                                                         P = 1
                                                     },
                                                     Headers = {
                                                                   ["a"] = 1
                                                               }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an assigned initializer inside a reported object creation gets a diagnostic of its own, and that the fix of
    /// the object creation corrects both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task AnInitializerInsideAReportedOneIsJudgedOnItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C
                                            {
                                                {|RH5301:Inner = {
                                                    P = 1
                                                }|}
                                            }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that a member of an assigned initializer outside its column, and one in its column behind the opening brace, are
    /// reported on the member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task MisplacedMembersOfAssignedInitializersAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<string, int> Headers { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Headers = {
                                                                  ["a"] = 1,
                                                              {|RH5301:["b"] = 2|}
                                                              },
                                                    Inner = {   {|RH5301:P = 1|},
                                                                Q = 2
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }
                                     List<int> Items { get; } = new();
                                     Dictionary<string, int> Headers { get; } = new();
                                     Dictionary<int, C> Map { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Headers = {
                                                                   ["a"] = 1,
                                                                   ["b"] = 2
                                                               },
                                                     Inner = {
                                                                 P = 1,
                                                                 Q = 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that an assignment that is a misplaced member and has a misplaced brace gets one diagnostic, and that its fix lays
    /// out the object creation, which corrects both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task AMisplacedAssignmentWithAMisplacedBraceGetsOneDiagnosticWhoseFixLaysOutTheObjectCreation(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                  {|RH5301:Inner = {
                                                        P = 1
                                                    }|},
                                                    Q = 2
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment that is misplaced and has a misplaced brace lays out the assignment whose initializer
    /// holds it, and leaves the object creation around that assignment as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task AMisplacedAssignmentWithAMisplacedBraceInsideAnAssignedInitializerIsFixedWithTheOuterAssignment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var  a = new C
                                                 {
                                                     Inner = {
                                                                 Q=3,
                                                               {|RH5301:Inner = {
                                                                     P = 1+2
                                                                 }|}
                                                             },
                                                     Q=5
                                                 };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var  a = new C
                                                  {
                                                      Inner = {
                                                                  Q = 3,
                                                                  Inner = {
                                                                              P = 1 + 2
                                                                          }
                                                              },
                                                      Q=5
                                                  };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an assignment outside the member column is reported as a member although its initializer stands on one line,
    /// and that the fix lays out the object creation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-004")]
    public async Task AMisplacedAssignmentWithItsInitializerOnOneLineIsReportedAsAMember(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                  {|RH5301:Inner = { P = 1 }|},
                                                    Q = 2
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an assignment outside the member column whose braces and members are laid out from its opening brace is
    /// reported once, as a member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-004")]
    public async Task AMisplacedAssignmentWithItsBlockInPlaceIsReportedAsAMember(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                  {|RH5301:Inner = {
                                                              P = 1
                                                          }|},
                                                    Q = 2
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an assignment reported for its closing brace inside an object creation that is reported for its own braces is
    /// laid out alone, where the formatter refuses the object creation for a comment in another member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-010")]
    public async Task TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C
                                            {
                                                {|RH5301:Inner = {
                                                    P = 1
                                                }|},
                                                Q = /* x */ 5
                                            }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = {|RH5301:new C
                                             {
                                                 Inner = {
                                                             P = 1
                                                         },
                                                 Q = /* x */ 5
                                             }|};
                                     }
                                 }
                                 """;

        var source = ConvertEndOfLine(testData, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData, endOfLine);

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });

        // The object creation, whose fix is withheld, is the first diagnostic in the document, so the raw text is fixed at the assignment
        var rawFixedSource = await TryApplyCodeFixAtAsync(RemoveMarkup(source),
                                                          RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId,
                                                          root => root.DescendantNodes()
                                                                      .OfType<AssignmentExpressionSyntax>()
                                                                      .First()
                                                                      .GetLocation());

        Assert.AreEqual(RemoveMarkup(fixedSource), rawFixedSource);

        await VerifyNoCodeFixIsOffered(fixedSource);
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer formats the code inside its members, a wrapped call and the spacing of an
    /// operator included, and leaves the object creation around it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task TheFixFormatsTheCodeOfTheAssignmentAndLeavesTheCodeAroundItAsWritten(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<string, int> Headers { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var  a = new C
                                                 {
                                                     {|RH5301:Inner = { P = 1+2,
                                                        Q = int.Parse(
                                                            "3") }|},
                                                     Headers = {
                                                                   ["a"] = 4, // four
                                                                 {|RH5301:["b"]=5|}
                                                               },
                                                     Q=5
                                                 };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }
                                     List<int> Items { get; } = new();
                                     Dictionary<string, int> Headers { get; } = new();
                                     Dictionary<int, C> Map { get; } = new();

                                     void M()
                                     {
                                         var  a = new C
                                                  {
                                                      Inner = {
                                                                  P = 1 + 2,
                                                                  Q = int.Parse("3")
                                                              },
                                                      Headers = {
                                                                    ["a"] = 4, // four
                                                                    ["b"] = 5
                                                                },
                                                      Q=5
                                                  };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that an assigned initializer whose braces stand on one line is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-005")]
    public async Task AssignedInitializersOnOneLineAreNotReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<string, int> Headers { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = { P = 1, Q = 2 },
                                                    Headers = { ["a"] = 1 },
                                                    Items = { }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an assigned initializer on one line is not reported below the equals sign, with a comment as its only content,
    /// or assigned to an index inside another assigned initializer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-005")]
    public async Task AssignedInitializersOnOneLineAreNotReportedWhereverTheyStand(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();
                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner =
                                                        { P = 1, Q = 2 },
                                                    Items = { /* nothing */ },
                                                    Map = {
                                                              [0] = { P = 1 },
                                                              [1] = { }
                                                          }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an assigned initializer is reported once its braces stand on two lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-005")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    public async Task AnAssignedInitializerWithItsBracesOnTwoLinesIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = { P = 1,
                                                              Q = 2 }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1,
                                                                 Q = 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that every member on the line of the opening brace is reported when the closing brace stands on a later line in its
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-005")]
    [Requirement("RH5301-004")]
    public async Task MembersOnTheLineOfTheOpeningBraceAreReportedWhenTheClosingBraceIsInPlace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = { {|RH5301:P = 1|}, {|RH5301:Q = 2|}
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1,
                                                                 Q = 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that an empty assigned initializer with a comment as its only content is reported for its closing brace and for a
    /// comment that is not one level deeper than the braces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-INIT-001")]
    public async Task AnEmptyAssignedInitializerWithACommentIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Items = {
                                                                // none
                                                      }|},
                                                    {|RH5301:Inner = {
                                                            // none
                                                            }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     C Inner { get; set; }
                                     List<int> Items { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Items = {
                                                                 // none
                                                             },
                                                     Inner = {
                                                                 // none
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that an empty assigned initializer with a comment one level deeper than its braces, or in front of its closing brace
    /// in the column of the brace, is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-INIT-001")]
    public async Task ALaidOutEmptyAssignedInitializerWithACommentIsNotReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    C Inner { get; set; }
                                    List<int> Items { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Items = {
                                                                // none
                                                            },
                                                    Inner = {
                                                            /* nothing */ }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that only the innermost of three assigned initializers inside each other is reported when only its closing brace is
    /// misplaced
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    public async Task OnlyTheInnermostOfSeveralAssignedInitializersIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = {
                                                                Inner = {
                                                                            {|RH5301:Inner = {
                                                                                        P = 1
                                                                            }|}
                                                                        }
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 Inner = {
                                                                             Inner = {
                                                                                         P = 1
                                                                                     }
                                                                         }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that only the middle one of three assigned initializers inside each other is reported when only its closing brace is
    /// misplaced
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-004")]
    public async Task OnlyTheMiddleOfSeveralAssignedInitializersIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = {
                                                                {|RH5301:Inner = {
                                                                            Inner = {
                                                                                        P = 1
                                                                                    }
                                                                }|}
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 Inner = {
                                                                             Inner = {
                                                                                         P = 1
                                                                                     }
                                                                         }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an assigned initializer is reported in a field initializer, an expression body, an argument, and an element of a
    /// collection initializer, behind an explicit and a target-typed object creation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    public async Task AssignedInitializersAreReportedWhereverTheObjectCreationStands(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    C _field = new()
                                               {
                                                   {|RH5301:Inner = {
                                                               P = 1
                                                   }|}
                                               };

                                    int P { get; set; }
                                    C Inner { get; set; }

                                    C M() => new C
                                             {
                                                 Inner = {
                                                           {|RH5301:P = 1|}
                                                         }
                                             };

                                    void N(C c)
                                    {
                                        N(new C
                                          {
                                              {|RH5301:Inner = {
                                                          P = 1
                                              }|}
                                          });

                                        var a = new List<C>
                                                {
                                                    new C
                                                    {
                                                        Inner = {
                                                                  {|RH5301:P = 1|}
                                                                }
                                                    }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer is offered next to comments on lines it leaves as they are, behind the
    /// opening brace, behind a member, in front of one, on lines of their own, and behind the closing brace, and keeps them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task TheFixKeepsTheCommentsOfAnAssignedInitializer(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = { // why
                                                                P = 1, // one

                                                                // own
                                                                /* front */ Q = 2

                                                                // last
                                                      }|}, // behind
                                                    Q = 3
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = { // why
                                                                 P = 1, // one

                                                                 // own
                                                                 /* front */ Q = 2

                                                                 // last
                                                             }, // behind
                                                     Q = 3
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer is offered next to documentation comments on lines of their own, and keeps
    /// them, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-003")]
    public async Task TheFixKeepsTheDocumentationCommentsOfAnAssignedInitializer()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                /// own
                                                                P = 1,

                                                                /** own too */
                                                                Q = 2
                                                      }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 /// own
                                                                 P = 1,

                                                                 /** own too */
                                                                 Q = 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer is offered next to pragma lines and a conditional group between its members,
    /// and keeps them and the disabled text
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-003")]
    public async Task TheFixKeepsTheDirectivesOfAnAssignedInitializer(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                #pragma warning disable CS0618
                                                                P = 1,
                                #pragma warning restore CS0618
                                #if DEBUG
                                                                Q = 2
                                #else
                                                                Q = 3
                                #endif
                                                      }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                 #pragma warning disable CS0618
                                                                 P = 1,
                                 #pragma warning restore CS0618
                                 #if DEBUG
                                                                 Q = 2
                                 #else
                                                                 Q = 3
                                 #endif
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer is withheld when it would split a line that holds a comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task NoFixIsOfferedWhenALineWithACommentHasToBeSplit(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                P = 1, /* second */ Q = 2
                                                      }|}
                                                };
                                        var b = new C
                                                {
                                                    Inner = { {|RH5301:P = 1|}, // one
                                                                Q = 2
                                                            }
                                                };
                                        var c = new C
                                                {
                                                    /* x */ {|RH5301:Inner = { P = 1,
                                                                        Q = 2
                                                    }|}
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer is withheld when a region stands inside it, which the formatter refuses
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedForAnAssignedInitializerWithARegion(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                #region R
                                                                P = 1
                                                                #endregion
                                                      }|}
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an assigned initializer below a comment or a directive behind the equals sign is measured from its opening
    /// brace, and that no fix is offered for a misaligned one, because the formatter refuses the trivia in that gap
    /// </summary>
    /// <param name="trivia">Text between the line of the equals sign and the line of the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// c")]
    [DataRow("/* c */")]
    [DataRow("/// c")]
    [DataRow("/** c */")]
    [DataRow("#pragma warning disable CS0618")]
    [DataRow("#if DEBUG\n#endif")]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-FIX-010")]
    public async Task AnAssignedInitializerBelowTriviaBehindTheEqualsSignIsMeasuredFromItsOpeningBrace(string trivia)
    {
        const string template = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }
                                    C Other { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner =
                                §
                                                    {
                                                        P = 1
                                                    },
                                                    {|RH5301:Other =
                                §
                                                    {
                                                        P = 1
                                                      }|}
                                                };
                                    }
                                }
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(template.Replace("§", trivia), endOfLine));
        }
    }

    /// <summary>
    /// Verifies that an assigned initializer whose opening brace stands behind a comment on the line of the equals sign, or behind a
    /// comment that starts a line below it, is measured from the brace, and that no fix is offered for a misaligned one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-FIX-010")]
    public async Task AnAssignedInitializerBehindACommentOnTheLineOfTheEqualsSignIsMeasuredFromItsOpeningBrace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }
                                    C Other { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = /* c */ {
                                                                        P = 1
                                                                    },
                                                    {|RH5301:Other = /* c */ {
                                                                P = 1
                                                            }|}
                                                };
                                        var b = new C
                                                {
                                                    Inner =
                                                    /* c */ {
                                                                P = 1
                                                            },
                                                    {|RH5301:Other =
                                                    /* c */ {
                                                        P = 1
                                                    }|}
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer moves a lambda block and a nested object creation with their members and
    /// keeps the text of a verbatim string
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    public async Task TheFixLaysOutMembersWhoseValuesSpanLines(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int P { get; set; }
                                    string S { get; set; }
                                    Func<int> F { get; set; }
                                    C Inner { get; set; }
                                    C Other { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                          F = () =>
                                                              {
                                                                  return 1;
                                                              },
                                                          S = @"a
                                  b",
                                                          Other = new C
                                                                  {
                                                                      P = 1
                                                                  }
                                                      }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int P { get; set; }
                                     string S { get; set; }
                                     Func<int> F { get; set; }
                                     C Inner { get; set; }
                                     C Other { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 F = () =>
                                                                     {
                                                                         return 1;
                                                                     },
                                                                 S = @"a
                                   b",
                                                                 Other = new C
                                                                         {
                                                                             P = 1
                                                                         }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assigned initializer moves the lines of a raw string under its opening quotes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    public async Task TheFixMovesARawStringOfAnAssignedInitializer(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string S { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                          S = """
                                                              a
                                                                b
                                                              """
                                                      }|}
                                                };
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string S { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 S = """
                                                                     a
                                                                       b
                                                                     """
                                                             }
                                                 };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out 250 misaligned assigned initializers inside each other with one application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-004")]
    public async Task TheFixLaysOutDeeplyNestedAssignedInitializers(string endOfLine)
    {
        const int depth = 250;
        const string head = "class C\n{\n    C Inner { get; set; }\n\n    void M()\n    {\n        var a = new C\n                {\n                    ";
        const string tail = "                };\n    }\n}";

        var source = $"{head}{AnalysisCostVerifier.Repeat("Inner = {\n", depth)}{AnalysisCostVerifier.Repeat("}\n", depth)}{tail}";
        var opening = Enumerable.Range(0, depth).Select(static level => $"{new string(' ', 20 + (level * 12))}Inner = {{\n");
        var closing = Enumerable.Range(0, depth).Reverse().Select(static level => $"{new string(' ', 28 + (level * 12))}}}\n");
        var expected = $"{head}{string.Concat(opening).TrimStart()}{string.Concat(closing)}{tail}";

        Assert.AreEqual(ConvertEndOfLine(expected, endOfLine), await ApplyCodeFixAsync(ConvertEndOfLine(source, endOfLine)).ConfigureAwait(false));
    }

    /// <summary>
    /// Verifies that one Fix All corrects an object creation with misplaced braces and the misplaced member behind it, whose fix lays
    /// out the code around both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5301-004")]
    public async Task OneFixAllCorrectsAMisplacedMemberBehindAReportedObjectCreation(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = {|RH5301:new C
                                                    {
                                                        P = 1
                                                    }|},
                                                  {|RH5301:Q = 2|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = new C
                                                             {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that one Fix All corrects an assigned initializer with a misplaced closing brace and the misplaced member behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5301-004")]
    public async Task OneFixAllCorrectsAMisplacedMemberBehindAReportedAssignedInitializer(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                P = 1
                                                    }|},
                                                  {|RH5301:Q = 2|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that one Fix All corrects an assigned initializer with a misplaced closing brace and the member behind that brace on
    /// its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5301-004")]
    public async Task OneFixAllCorrectsAMemberOnTheLineOfAReportedClosingBrace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                P = 1
                                                    }|}, {|RH5301:Q = 2|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that one Fix All corrects two assigned initializers, the second of which starts on the line of the closing brace of
    /// the first
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5301-004")]
    public async Task OneFixAllCorrectsTwoWrappedAssignmentsThatShareALine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }
                                    C Other { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                P = 1
                                                    }|}, {|RH5301:Other = {
                                                                P = 2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     C Inner { get; set; }
                                     C Other { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Other = {
                                                                 P = 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that one Fix All corrects two assigned initializers inside each other, both with a misplaced closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5301-004")]
    public async Task OneFixAllCorrectsAReportedAssignmentInsideAReportedAssignment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = {
                                                        {|RH5301:Inner = {
                                                            P = 1
                                                        }|}
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 Inner = {
                                                                             P = 1
                                                                         }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that one Fix All corrects a misplaced assignment and a misplaced member of its initializer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5301-004")]
    public async Task OneFixAllCorrectsAMisplacedMemberInsideAMisplacedAssignment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                  {|RH5301:Inner = {
                                                            {|RH5301:P = 1|}
                                                          }|},
                                                    Q = 2
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 1);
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
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|#0:Inner = {
                                                                P = 1
                                                    }|},
                                                  {|#1:Q = 2|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1
                                                             },
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}