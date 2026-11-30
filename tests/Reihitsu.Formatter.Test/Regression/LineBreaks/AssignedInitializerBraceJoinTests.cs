using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the opening brace of an initializer assigned inside an object initializer: whatever the initializer holds and
/// whatever its target is, the brace stays on or joins the line of the <c>=</c> (FMT-BREAK-016), every element and the closing
/// brace start their own lines (FMT-BREAK-021), the elements one level deeper than the brace and the closing brace under it
/// (FMT-INDENT-023), in one pass, under LF and CRLF
/// </summary>
[TestClass]
public class AssignedInitializerBraceJoinTests : FormatterTestsBase
{
    #region Specification examples

    /// <summary>
    /// Verifies the specification example: the opening brace of a collection initializer assigned to a member joins the <c>=</c>,
    /// also across a blank line, and every element and the closing brace start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    public void SpecExampleCollectionInitializerBraceJoinsTheEqualsAlsoAcrossABlankLine()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 List<int> Items { get; } = new List<int>();

                                 void M()
                                 {
                                     var c = new C
                                             {
                                                 Items =
                                                 {
                                                     1,
                                                     2
                                                 }
                                             };
                                     var d = new C
                                             {
                                                 Items =

                                                     { 1, 2 }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> Items { get; } = new List<int>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    Items = {
                                                                1,
                                                                2
                                                            }
                                                };
                                        var d = new C
                                                {
                                                    Items = {
                                                                1,
                                                                2
                                                            }
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an empty initializer, one that sets members, one that sets entries through an index,
    /// and one assigned to an index join the <c>=</c> like a collection initializer, also when the brace was written on a later
    /// line, while the opening brace of an object creation behind the <c>=</c> starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void SpecExampleEveryInitializerAssignedInsideAnObjectInitializerJoinsTheEquals()
    {
        const string input = """
                             using System.Collections.Generic;

                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 List<int> Items { get; } = new List<int>();

                                 D Inner { get; } = new D();

                                 D Next { get; set; }

                                 Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                                 Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

                                 void M()
                                 {
                                     var a = new C { Items = { }, Inner = { X = 1 }, Next = new D { X = 3 } };
                                     var b = new C
                                             {
                                                 Inner =
                                                 {
                                                     X = 1
                                                 },
                                                 Map = { [0] = { X = 2 } },
                                                 Headers = { ["a"] = "b" }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    List<int> Items { get; } = new List<int>();

                                    D Inner { get; } = new D();

                                    D Next { get; set; }

                                    Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                                    Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Items = {
                                                            },
                                                    Inner = {
                                                                X = 1
                                                            },
                                                    Next = new D
                                                           {
                                                               X = 3
                                                           }
                                                };
                                        var b = new C
                                                {
                                                    Inner = {
                                                                X = 1
                                                            },
                                                    Map = {
                                                              [0] = {
                                                                        X = 2
                                                                    }
                                                          },
                                                    Headers = {
                                                                  ["a"] = "b"
                                                              }
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the elements of an initializer assigned to a member, whose opening brace stays on the
    /// line of the <c>=</c>, start one level deeper than the brace and the closing brace starts under it, as for a declaration's
    /// array initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-023")]
    public void SpecExampleAssignedInitializerAndArrayInitializerAlignToTheirBrace()
    {
        const string input = """
                             class P
                             {
                                 public int X { get; set; }

                                 public P Child { get; set; } = new P();
                             }

                             class C
                             {
                                 void M()
                                 {
                                     var p = new P
                                             {
                                                 Child = {
                                                 X = 2
                                                 }
                                             };
                                     int[] b = {
                                     1,
                                     2
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int X { get; set; }

                                    public P Child { get; set; } = new P();
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var p = new P
                                                {
                                                    Child = {
                                                                X = 2
                                                            }
                                                };
                                        int[] b = {
                                                      1,
                                                      2
                                                  };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the formatter example of the change that joins every assigned initializer: the empty initializer, the one that
    /// sets members on one line, below the <c>=</c>, and behind a blank line, the nested one whose outer brace a second pass
    /// used to move, the one assigned to an index, and both ways of writing a dictionary's entries all keep their opening brace
    /// on the <c>=</c> line, and the result is stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void ChangeExampleEveryAssignedInitializerKeepsItsBraceOnTheEqualsLine()
    {
        const string input = """
                             using System.Collections.Generic;

                             class D
                             {
                                 public int X { get; set; }

                                 public D Inner { get; set; } = new D();
                             }

                             class C
                             {
                                 public List<int> Items { get; } = new List<int>();

                                 public D Inner { get; set; } = new D();

                                 public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                                 public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

                                 void M()
                                 {
                                     var a = new C { Items = { } };
                                     var b = new C { Inner = { X = 1 } };
                                     var c = new C
                                             {
                                                 Inner =
                                                 {
                                                     X = 1
                                                 }
                                             };
                                     var d = new C { Inner =

                                         { X = 1 } };
                                     var e = new C { Inner = { X = 1, Inner = { X = 2 } } };
                                     var f = new C { Map = { [0] = { X = 1 } } };
                                     var g = new C { Headers = { ["a"] = "b" } };
                                     var h = new C { Headers = { { "a", "b" } } };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }

                                    public D Inner { get; set; } = new D();
                                }

                                class C
                                {
                                    public List<int> Items { get; } = new List<int>();

                                    public D Inner { get; set; } = new D();

                                    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                                    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Items = {
                                                            }
                                                };
                                        var b = new C
                                                {
                                                    Inner = {
                                                                X = 1
                                                            }
                                                };
                                        var c = new C
                                                {
                                                    Inner = {
                                                                X = 1
                                                            }
                                                };
                                        var d = new C
                                                {
                                                    Inner = {
                                                                X = 1
                                                            }
                                                };
                                        var e = new C
                                                {
                                                    Inner = {
                                                                X = 1,
                                                                Inner = {
                                                                            X = 2
                                                                        }
                                                            }
                                                };
                                        var f = new C
                                                {
                                                    Map = {
                                                              [0] = {
                                                                        X = 1
                                                                    }
                                                          }
                                                };
                                        var g = new C
                                                {
                                                    Headers = {
                                                                  ["a"] = "b"
                                                              }
                                                };
                                        var h = new C
                                                {
                                                    Headers = {
                                                                  { "a", "b" }
                                                              }
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Specification examples

    #region What the initializer holds

    /// <summary>
    /// Verifies that the brace of an empty initializer written below the <c>=</c>, the layout the formatter used to write, joins
    /// the <c>=</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void EmptyInitializerWrittenBelowTheEqualsJoinsIt()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Items =
                                                {
                                                }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Items = {
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that the brace of a collection initializer with one element, written below the <c>=</c>, joins the <c>=</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void CollectionInitializerWithOneElementWrittenBelowTheEqualsJoinsIt()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Items =
                                                { 1 }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Items = {
                                                                    1
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that the brace of a collection initializer whose elements are complex element initializers, written below the
    /// <c>=</c>, joins the <c>=</c>, and the complex element written on one line stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void CollectionInitializerOfComplexElementsWrittenBelowTheEqualsJoinsIt()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Pairs =
                                                { { 1, 2 } }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Pairs = {
                                                                    { 1, 2 }
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that the brace of an initializer that sets members, written below the <c>=</c> behind a blank line, joins the
    /// <c>=</c> and the blank line goes with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void MemberSettingInitializerBehindABlankLineJoinsTheEquals()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Inner =

                                                { X = 1 }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = {
                                                                    X = 1
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    #endregion // What the initializer holds

    #region Targets and nesting

    /// <summary>
    /// Verifies that a collection initializer assigned to an index, written below the <c>=</c>, joins the <c>=</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void CollectionInitializerAssignedToAnIndexJoinsTheEquals()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Lists = {
                                                            [0] =
                                                            { 1 }
                                                        }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Lists = {
                                                                    [0] = {
                                                                              1
                                                                          }
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that three levels of initializers that set members, written on one line, keep every opening brace on its
    /// <c>=</c> line in one pass, so a second pass changes nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void ThreeNestedMemberSettingInitializersKeepEveryBraceOnItsEqualsLineInOnePass()
    {
        const string body = """
                                    var a = new D { Inner = { Inner = { Inner = { X = 3 } } } };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = {
                                                                    Inner = {
                                                                                Inner = {
                                                                                            X = 3
                                                                                        }
                                                                            }
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    #endregion // Targets and nesting

    #region Enclosing object creations

    /// <summary>
    /// Verifies that a collection initializer and an initializer that sets members, assigned inside the initializer of a
    /// target-typed <c>new()</c>, join the <c>=</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void InitializersAssignedInsideATargetTypedCreationJoinTheEquals()
    {
        const string body = """
                                    D a = new()
                                          {
                                              Items =
                                              { 1, 2 },
                                              Inner =
                                              { X = 1 }
                                          };
                            """;
        const string expectedBody = """
                                            D a = new()
                                                  {
                                                      Items = {
                                                                  1,
                                                                  2
                                                              },
                                                      Inner = {
                                                                  X = 1
                                                              }
                                                  };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that an initializer that sets members, assigned inside the object creation of a field initializer, joins the
    /// <c>=</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void MemberSettingInitializerInsideAFieldInitializerJoinsTheEquals()
    {
        const string input = """
                             class D
                             {
                                 public int X { get; set; }

                                 public D Inner { get; set; }
                             }

                             class C
                             {
                                 private D _d = new D { Inner = { X = 1 } };
                             }
                             """;
        const string expected = """
                                class D
                                {
                                    public int X { get; set; }

                                    public D Inner { get; set; }
                                }

                                class C
                                {
                                    private D _d = new D
                                                   {
                                                       Inner = {
                                                                   X = 1
                                                               }
                                                   };
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Enclosing object creations

    #region Comments at the brace

    /// <summary>
    /// Verifies that the brace of an initializer that sets members joins the <c>=</c> with the end-of-line comment behind it,
    /// which stays behind the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void MemberSettingInitializerBraceJoinsTheEqualsWithTheCommentBehindIt()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Inner =
                                                { // c
                                                    X = 1 }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = { // c
                                                                    X = 1
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that the brace of an empty initializer joins the <c>=</c> with the end-of-line comment behind it, and the closing
    /// brace starts the next line under it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void EmptyInitializerBraceKeepsTheCommentBehindIt()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Items = { // c
                                                }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Items = { // c
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that a comment in front of the closing brace of an initializer that sets members, whose brace joins the <c>=</c>,
    /// starts one level deeper than the brace behind a blank line, as in a collection initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-INDENT-023")]
    public void CommentInFrontOfTheClosingBraceOfAMemberSettingInitializerFollowsTheJoinedBrace()
    {
        const string body = """
                                    var a = new D { Inner = { X = 1
                                        // c
                                        } };
                                    var b = new D { Items = { 1
                                        // c
                                        } };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = {
                                                                    X = 1

                                                                    // c
                                                                }
                                                    };
                                            var b = new D
                                                    {
                                                        Items = {
                                                                    1

                                                                    // c
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that a directive between the <c>=</c> and the opening brace of an initializer that sets members stands behind the
    /// assignment operator, so the input is refused and returned unchanged, as for a collection initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void DirectiveInFrontOfTheBraceOfAMemberSettingInitializerIsUnsupported()
    {
        const string body = """
                                    var a = new D
                                            {
                                                Inner =
                                    #if DEBUG
                                                { X = 1 }
                                    #else
                                                { X = 2 }
                                    #endif
                                            };
                            """;

        AssertUnsupportedFor(AssignmentCommentReason, CreateFixture(body), "#if DEBUG");
    }

    #endregion // Comments at the brace

    #region Comments in front of the closing brace

    /// <summary>
    /// Verifies that a documentation comment behind the member of an initializer that sets members, whose brace joins the
    /// <c>=</c>, stays at the end of the member's line and the closing brace starts the next line under the opening brace, as
    /// written on one line and with the brace written below the <c>=</c>, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindTheMemberOfAMemberSettingInitializerStaysOnItsLine(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new D { Inner = { X = 1 /** d */ } };
                                    var b = new D
                                            {
                                                Inner =
                                                { X = 1 /** d */ }
                                            };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = {
                                                                    X = 1 /** d */
                                                                }
                                                    };
                                            var b = new D
                                                    {
                                                        Inner = {
                                                                    X = 1 /** d */
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment behind the trailing comma of an initializer that sets members, whose brace joins the
    /// <c>=</c>, stays behind the comma and the closing brace starts the next line under the opening brace, in every
    /// documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindTheTrailingCommaOfAMemberSettingInitializerStaysBehindIt(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new D { Inner = { X = 1, /** d */ } };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = {
                                                                    X = 1, /** d */
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment behind the opening brace of an empty initializer, whose brace joins the <c>=</c>,
    /// stays on the brace's line and the closing brace starts the next line under the opening brace, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-003")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentInsideAnEmptyInitializerStaysBehindItsOpeningBrace(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new D { Items = { /** d */ } };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Items = { /** d */
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment behind the entry of an initializer that sets entries through an index, whose brace
    /// joins the <c>=</c>, stays at the end of the entry's line and the closing brace starts the next line under the opening
    /// brace, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindTheEntryOfADictionaryInitializerStaysOnItsLine(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new E { Headers = { ["a"] = "b" /** d */ } };
                            """;
        const string expectedBody = """
                                            var a = new E
                                                    {
                                                        Headers = {
                                                                      ["a"] = "b" /** d */
                                                                  }
                                                    };
                                    """;

        AssertRuleResult(CreateEntryFixture(body), CreateEntryFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment behind the member of an initializer that sets members and is assigned to an index,
    /// whose brace joins the <c>=</c>, stays at the end of the member's line and both closing braces start their own lines
    /// under their opening braces, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindTheMemberOfAnInitializerAssignedToAnIndexStaysOnItsLine(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new E { Map = { [0] = { X = 1 /** d */ } } };
                            """;
        const string expectedBody = """
                                            var a = new E
                                                    {
                                                        Map = {
                                                                  [0] = {
                                                                            X = 1 /** d */
                                                                        }
                                                              }
                                                    };
                                    """;

        AssertRuleResult(CreateEntryFixture(body), CreateEntryFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment behind the element of a collection initializer, whose brace joins the <c>=</c>,
    /// stays at the end of the element's line, also behind a trailing comma that the formatter removes, and the closing brace
    /// starts the next line under the opening brace, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindTheElementOfACollectionInitializerStaysOnItsLine(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new D { Items = { 1 /** d */ } };
                                    var b = new D { Items = { 1, /** d */ } };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Items = {
                                                                    1 /** d */
                                                                }
                                                    };
                                            var b = new D
                                                    {
                                                        Items = {
                                                                    1 /** d */
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a block comment and an end-of-line comment behind the member of an initializer that sets members, whose
    /// brace joins the <c>=</c>, stay at the end of the member's line and the closing brace starts the next line under the
    /// opening brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-INDENT-023")]
    public void BlockAndEndOfLineCommentBehindTheMemberOfAMemberSettingInitializerStayOnItsLine()
    {
        const string body = """
                                    var a = new D { Inner = { X = 1 /* c */ } };
                                    var b = new D { Inner = { X = 1 // c
                                    } };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        Inner = {
                                                                    X = 1 /* c */
                                                                }
                                                    };
                                            var b = new D
                                                    {
                                                        Inner = {
                                                                    X = 1 // c
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that a documentation comment in front of the closing brace of initializers that are not assigned inside an
    /// object initializer — of an object creation, a collection creation, and a dictionary creation, behind an element, behind
    /// a trailing comma, and alone — stays on its line and the closing brace starts the next line, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-003")]
    [Requirement("FMT-BREAK-021")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentInFrontOfTheClosingBraceOfACreationsInitializerStaysOnItsLine(DocumentationMode documentationMode)
    {
        const string body = """
                                    var a = new D { X = 1 /** d */ };
                                    var b = new D { X = 1, /** d */ };
                                    var c = new D { /** d */ };
                                    var d = new List<int> { 1 /** d */ };
                                    var e = new List<int> { 1, /** d */ };
                                    var f = new List<int> { /** d */ };
                                    var g = new Dictionary<string, string> { ["a"] = "b" /** d */ };
                            """;
        const string expectedBody = """
                                            var a = new D
                                                    {
                                                        X = 1 /** d */
                                                    };
                                            var b = new D
                                                    {
                                                        X = 1, /** d */
                                                    };
                                            var c = new D
                                                    { /** d */
                                                    };
                                            var d = new List<int>
                                                    {
                                                        1 /** d */
                                                    };
                                            var e = new List<int>
                                                    {
                                                        1 /** d */
                                                    };
                                            var f = new List<int>
                                                    { /** d */
                                                    };
                                            var g = new Dictionary<string, string>
                                                    {
                                                        ["a"] = "b" /** d */
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody), CreateParseOptions(documentationMode));
    }

    #endregion // Comments in front of the closing brace

    #region Methods

    /// <summary>
    /// Places the statements into a method body; the class <c>D</c> declares every member the statements assign
    /// </summary>
    /// <param name="body">The statements, indented as statements of the method body</param>
    /// <returns>The fixture's text</returns>
    private static string CreateFixture(string body)
    {
        return $$"""
                 using System.Collections.Generic;

                 class D
                 {
                     public int X { get; set; }

                     public D Inner { get; set; }

                     public List<int> Items { get; } = new List<int>();

                     public Dictionary<int, List<int>> Lists { get; } = new Dictionary<int, List<int>>();

                     public Dictionary<int, int> Pairs { get; } = new Dictionary<int, int>();
                 }

                 class C
                 {
                     void M()
                     {
                 {{body}}
                     }
                 }
                 """;
    }

    /// <summary>
    /// Places the statements into a method body; the class <c>E</c> declares the dictionaries the statements assign entries to,
    /// and the class <c>D</c> the member an entry's initializer sets
    /// </summary>
    /// <param name="body">The statements, indented as statements of the method body</param>
    /// <returns>The fixture's text</returns>
    private static string CreateEntryFixture(string body)
    {
        return $$"""
                 using System.Collections.Generic;

                 class D
                 {
                     public int X { get; set; }
                 }

                 class E
                 {
                     public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

                     public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();
                 }

                 class C
                 {
                     void M()
                     {
                 {{body}}
                     }
                 }
                 """;
    }

    /// <summary>
    /// Creates the parse options of the given documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode</param>
    /// <returns>The parse options</returns>
    private static CSharpParseOptions CreateParseOptions(DocumentationMode documentationMode)
    {
        return CSharpParseOptions.Default.WithDocumentationMode(documentationMode);
    }

    #endregion // Methods
}