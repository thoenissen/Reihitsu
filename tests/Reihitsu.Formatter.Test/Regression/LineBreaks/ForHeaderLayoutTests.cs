using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the layout of the header of a <c>for</c> statement: on one line when it can stand there and fits, one part per line
/// otherwise, whoever wrote its line breaks (FMT-BREAK-099, FMT-INDENT-042)
/// </summary>
[TestClass]
public class ForHeaderLayoutTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a header that fits is joined, one that is too long gets one part per line, and a part breaks only
    /// when its line is still too long; the headers of other statements wrap like any other line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-079")]
    [Requirement("FMT-PIPE-042")]
    public void SpecExampleAHeaderBreaksBehindItsSemicolonsFirst()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic text, dynamic module, dynamic access)
                                 {
                                     for (var index = 0; index < module.Count && module.IsActive; index++)
                                     {
                                         module.Add(index);
                                     }

                                     for (var index = 0; index < module.Count
                                                         && module.IsActive; index++)
                                     {
                                         module.Add(index);
                                     }

                                     for (var line = text.GetLine(module.Start,
                                                                  0);
                                          line.IsActive;
                                          line = line.Next)
                                     {
                                         module.Add(line);
                                     }

                                     for (var line = text.GetLine(module.Start, 0); line.IsActive; line = text.GetLine(line, 1))
                                     {
                                         module.Add(line);
                                     }

                                     for (var position = text.Start; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
                                     {
                                         module.Add(position);
                                     }

                                     for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id); line.IsActive; line = line.Next)
                                     {
                                         module.Add(line);
                                     }

                                     foreach (var line in text.GetLines(module.Start, module.End, module.IsActive, 1))
                                     {
                                         module.Add(line);
                                     }

                                     while (text.IsAvailable(module.Start, module.End) && text.IsActive(module.Name, 1))
                                     {
                                         module.Clear();
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic text, dynamic module, dynamic access)
                                    {
                                        for (var index = 0; index < module.Count && module.IsActive; index++)
                                        {
                                            module.Add(index);
                                        }

                                        for (var index = 0; index < module.Count && module.IsActive; index++)
                                        {
                                            module.Add(index);
                                        }

                                        for (var line = text.GetLine(module.Start, 0);
                                             line.IsActive;
                                             line = line.Next)
                                        {
                                            module.Add(line);
                                        }

                                        for (var line = text.GetLine(module.Start, 0);
                                             line.IsActive;
                                             line = text.GetLine(line, 1))
                                        {
                                            module.Add(line);
                                        }

                                        for (var position = text.Start;
                                             position < module.EndPosition
                                             && access.Permits(module.DisplayName, position);
                                             position++)
                                        {
                                            module.Add(position);
                                        }

                                        for (var line = access.Find(module.DisplayName,
                                                                    module.Owner.DisplayName,
                                                                    module.Id);
                                             line.IsActive;
                                             line = line.Next)
                                        {
                                            module.Add(line);
                                        }

                                        foreach (var line in text.GetLines(module.Start,
                                                                           module.End,
                                                                           module.IsActive,
                                                                           1))
                                        {
                                            module.Add(line);
                                        }

                                        while (text.IsAvailable(module.Start, module.End)
                                               && text.IsActive(module.Name, 1))
                                        {
                                            module.Clear();
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: several initializers and several incrementors are one part each
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    public void SpecExampleSeveralInitializersAndIncrementorsStayOnTheLineOfTheirPart()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic text, dynamic module, dynamic access)
                                 {
                                     for (int first = 0,
                                              last = 9;
                                          first < last;
                                          first++,
                                          last--)
                                     {
                                         module.Add(first);
                                     }

                                     for (int first = text.GetStart(module.Start), last = text.GetEnd(1); first < last; first++, last--)
                                     {
                                         module.Add(first);
                                     }

                                     for (var line = text.GetLine(module.Start,
                                                                  0); line.IsActive; line = text.GetNextLine(line,
                                                                                                             module.End))
                                     {
                                         module.Add(line);
                                     }

                                     for (; module.IsActive
                                            && text.IsActive;)
                                     {
                                         module.Clear();
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic text, dynamic module, dynamic access)
                                    {
                                        for (int first = 0, last = 9; first < last; first++, last--)
                                        {
                                            module.Add(first);
                                        }

                                        for (int first = text.GetStart(module.Start), last = text.GetEnd(1);
                                             first < last;
                                             first++, last--)
                                        {
                                            module.Add(first);
                                        }

                                        for (var line = text.GetLine(module.Start, 0);
                                             line.IsActive;
                                             line = text.GetNextLine(line, module.End))
                                        {
                                            module.Add(line);
                                        }

                                        for (; module.IsActive && text.IsActive;)
                                        {
                                            module.Clear();
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a lambda's block, a nested conditional expression, and a comment give every part a line of its
    /// own, and the other line breaks are joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-001")]
    public void SpecExampleAPartWithSeveralLinesGivesEveryPartItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class Section
                             {
                                 public bool IsActive { get; set; }

                                 public bool IsKnown { get; set; }

                                 public Section Next { get; set; }
                             }

                             class C
                             {
                                 void M(Func<Func<Section>, Section> create, dynamic access, int count)
                                 {
                                     for (var section = create(() => { return access.Find(1); }); section.IsActive; section = section.Next)
                                     {
                                     }

                                     for (var section = create(() =>
                                                               {
                                                                   return access.Find(access.Name, access.Owner, access.Id);
                                                               }); section.IsActive
                                                                   && section.IsKnown; section = section.Next)
                                     {
                                     }

                                     for (var section = count > 9 ? access.First : count > 5 ? access.Last : null; section != null; section = section.Next)
                                     {
                                     }

                                     for (var index = 0; index < count // the last one is excluded
                                                         && index
                                                            < 100; index++)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class Section
                                {
                                    public bool IsActive { get; set; }

                                    public bool IsKnown { get; set; }

                                    public Section Next { get; set; }
                                }

                                class C
                                {
                                    void M(Func<Func<Section>, Section> create, dynamic access, int count)
                                    {
                                        for (var section = create(() =>
                                                                  {
                                                                      return access.Find(1);
                                                                  });
                                             section.IsActive;
                                             section = section.Next)
                                        {
                                        }

                                        for (var section = create(() =>
                                                                  {
                                                                      return access.Find(access.Name,
                                                                                         access.Owner,
                                                                                         access.Id);
                                                                  });
                                             section.IsActive && section.IsKnown;
                                             section = section.Next)
                                        {
                                        }

                                        for (var section = count > 9
                                                               ? access.First
                                                               : count > 5
                                                                   ? access.Last
                                                                   : null;
                                             section != null;
                                             section = section.Next)
                                        {
                                        }

                                        for (var index = 0;
                                             index < count // the last one is excluded
                                             && index < 100;
                                             index++)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: an empty part of a header that does not stand on one line gets a line as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-INDENT-042")]
    public void SpecExampleAnEmptyPartGetsItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(dynamic text, dynamic module, dynamic access, int position)
                                 {
                                     for (; module.IsActive;)
                                     {
                                         module.Clear();
                                     }

                                     for (; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
                                     {
                                         module.Add(position);
                                     }

                                     for (var index = text.Start; index < module.EndPosition && access.Permits(module, index);)
                                     {
                                         module.Remove(index);
                                     }

                                     for (; position < module.EndPosition && access.Permits(module.DisplayName, position);)
                                     {
                                         module.Remove(position);
                                     }

                                     for (var line = access.Find(module.DisplayName, module.Id);; line = access.GetNext(line, 1))
                                     {
                                         module.Add(line);
                                     }
                                 }

                                 void N(dynamic module, dynamic access)
                                 {
                                     for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id);;)
                                     {
                                         module.Add(line);
                                     }
                                 }

                                 void O(Func<Func<int>, int> create)
                                 {
                                     for (var index = create(() => { return 1; });;)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(dynamic text, dynamic module, dynamic access, int position)
                                    {
                                        for (; module.IsActive;)
                                        {
                                            module.Clear();
                                        }

                                        for (;
                                             position < module.EndPosition
                                             && access.Permits(module.DisplayName, position);
                                             position++)
                                        {
                                            module.Add(position);
                                        }

                                        for (var index = text.Start;
                                             index < module.EndPosition && access.Permits(module, index);
                                             )
                                        {
                                            module.Remove(index);
                                        }

                                        for (;
                                             position < module.EndPosition
                                             && access.Permits(module.DisplayName, position);
                                             )
                                        {
                                            module.Remove(position);
                                        }

                                        for (var line = access.Find(module.DisplayName, module.Id);
                                             ;
                                             line = access.GetNext(line, 1))
                                        {
                                            module.Add(line);
                                        }
                                    }

                                    void N(dynamic module, dynamic access)
                                    {
                                        for (var line = access.Find(module.DisplayName,
                                                                    module.Owner.DisplayName,
                                                                    module.Id);
                                             ;
                                             )
                                        {
                                            module.Add(line);
                                        }
                                    }

                                    void O(Func<Func<int>, int> create)
                                    {
                                        for (var index = create(() =>
                                                                {
                                                                    return 1;
                                                                });
                                             ;
                                             )
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: the parts align under the first one below the block of a lambda
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-042")]
    public void SpecExampleTheBlockOfALambdaAlignsTheParts()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(Func<Func<int>, int> create)
                                 {
                                     for (var index = create(() => { return 1; }); index < 9; index++)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(Func<Func<int>, int> create)
                                    {
                                        for (var index = create(() =>
                                                                {
                                                                    return 1;
                                                                });
                                             index < 9;
                                             index++)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the condition and the closing parenthesis align under the first semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-042")]
    public void SpecExampleTheFirstSemicolonIsTheFirstTokenOfAHeaderWithoutAnInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic module, dynamic access)
                                 {
                                     for (; module.IsActive && access.Permits(module.DisplayName, module.Owner, 1);)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic module, dynamic access)
                                    {
                                        for (;
                                             module.IsActive
                                             && access.Permits(module.DisplayName, module.Owner, 1);
                                             )
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that every line break between two tokens and between two parts of a header that fits on one line is removed, a blank line
    /// included, and also where a part is empty
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-017")]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BREAK-051")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BLANK-019")]
    [DataRow("for\n        (\n        var\n        i\n        =\n        0\n        ;\n        i\n        <\n        3\n        ;\n        i\n        ++\n        )\n        {\n        }", "for (var i = 0; i < 3; i++)\n        {\n        }", DisplayName = "Between any two tokens of the header")]
    [DataRow("for (var i = 0;\n             i < 3;\n             i++)\n        {\n        }", "for (var i = 0; i < 3; i++)\n        {\n        }", DisplayName = "One part per line")]
    [DataRow("for (int i = 0,\n                 j = 9; i < j; i++,\n             j--)\n        {\n        }", "for (int i = 0, j = 9; i < j; i++, j--)\n        {\n        }", DisplayName = "Several initializers and incrementors")]
    [DataRow("for (var i = 0;\n\n             i < 3;\n\n             i++\n\n             )\n        {\n        }", "for (var i = 0; i < 3; i++)\n        {\n        }", DisplayName = "Blank lines")]
    [DataRow("for (;\n             ;\n             )\n        {\n        }", "for (;;)\n        {\n        }", DisplayName = "Every part empty")]
    [DataRow("for (;\n             i < 3;\n             )\n        {\n        }", "for (; i < 3;)\n        {\n        }", DisplayName = "Condition only")]
    public void AuthoredLineBreaksBetweenThePartsOfAHeaderThatFitsAreJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that every line break inside a list, a chain, an expression, or a pattern in a part of a header that fits on one line is
    /// removed
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-017")]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("SHARED-CHAIN-005")]
    [DataRow("for (var i = Get(a,\n                         b); i < 3; i++)\n        {\n        }", "for (var i = Get(a, b); i < 3; i++)\n        {\n        }", DisplayName = "Argument list")]
    [DataRow("for (var i = Get(a,\n                         Put(b,\n                             c)); i < 3;)\n        {\n        }", "for (var i = Get(a, Put(b, c)); i < 3;)\n        {\n        }", DisplayName = "Argument list inside an argument list")]
    [DataRow("for (var i = a.B(c)\n                      .D()\n                      .E(); i; i++)\n        {\n        }", "for (var i = a.B(c).D().E(); i; i++)\n        {\n        }", DisplayName = "Chain")]
    [DataRow("for (; i < a\n               && i < b\n               && i < c; i++)\n        {\n        }", "for (; i < a && i < b && i < c; i++)\n        {\n        }", DisplayName = "Operator chain")]
    [DataRow("for (; a\n                   ? b\n                   : c; i++)\n        {\n        }", "for (; a ? b : c; i++)\n        {\n        }", DisplayName = "Conditional expression")]
    [DataRow("for (; i is 1\n                 or 2\n                 or 3; i++)\n        {\n        }", "for (; i is 1 or 2 or 3; i++)\n        {\n        }", DisplayName = "Pattern chain")]
    [DataRow("for (; i is P\n                 {\n                     A: 1,\n                     B: 2\n                 }; i++)\n        {\n        }", "for (; i is P { A: 1, B: 2 }; i++)\n        {\n        }", DisplayName = "Property pattern")]
    [DataRow("for (A i = [\n                        1,\n                        2\n                    ]; i; i++)\n        {\n        }", "for (A i = [1, 2]; i; i++)\n        {\n        }", DisplayName = "Collection expression")]
    [DataRow("for (var i = new[]\n                     {\n                         1,\n                         2\n                     }; i; i++)\n        {\n        }", "for (var i = new[] { 1, 2 }; i; i++)\n        {\n        }", DisplayName = "Array initializer")]
    public void AuthoredLineBreaksInsideAPartOfAHeaderThatFitsAreJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that a header of any length is joined when no line is too long
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-PIPE-040")]
    [DataRow("for (var iiiiiiiiiiiiiiiiiiiiiiiiii = Get(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa,\n                         bbbbbbbbbbbbbbbbbbbbbbbbbbbbb);\n             cccccccccccccccccccccccccc\n             && ddddddddddddddddddddddddddd;\n             eeeeeeeeeeeeeeeeeeeeeeeee++)\n        {\n        }", "for (var iiiiiiiiiiiiiiiiiiiiiiiiii = Get(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbb); cccccccccccccccccccccccccc && ddddddddddddddddddddddddddd; eeeeeeeeeeeeeeeeeeeeeeeee++)\n        {\n        }", DisplayName = "Several constructs with line breaks")]
    public void HeaderIsJoinedWithoutAMaximumLineLength(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: int.MaxValue);
    }

    /// <summary>
    /// Verifies both sides of the limit for the header and for the line of a part
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("for (var i = 0; i < aaaaaa; i++)\n        {\n        }", "for (var i = 0; i < aaaaaa; i++)\n        {\n        }", DisplayName = "Header, 40 characters")]
    [DataRow("for (var i = 0; i < aaaaaaa; i++)\n        {\n        }", "for (var i = 0;\n             i < aaaaaaa;\n             i++)\n        {\n        }", DisplayName = "Header, 41 characters")]
    [DataRow("for (var i = 0;\n             i < aaaaaaa;\n             i++)\n        {\n        }", "for (var i = 0;\n             i < aaaaaaa;\n             i++)\n        {\n        }", DisplayName = "Header on three lines whose joined line is too long")]
    [DataRow("for (var i = 0; aaaaaaaaaa && bbbbbbbbbbbb; i++)\n        {\n        }", "for (var i = 0;\n             aaaaaaaaaa && bbbbbbbbbbbb;\n             i++)\n        {\n        }", DisplayName = "Condition of a part that fits")]
    [DataRow("for (var i = 0; aaaaaaaaaa && bbbbbbbbbbbbb; i++)\n        {\n        }", "for (var i = 0;\n             aaaaaaaaaa\n             && bbbbbbbbbbbbb;\n             i++)\n        {\n        }", DisplayName = "Condition of a part that is too long")]
    [DataRow("for (var i = 0; aaaaaaaaaa\n             && bbbbbbbbbbbb; i++)\n        {\n        }", "for (var i = 0;\n             aaaaaaaaaa && bbbbbbbbbbbb;\n             i++)\n        {\n        }", DisplayName = "Authored line break in a part that fits")]
    public void HeaderBreaksFromOneCharacterOverTheMaximum(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies the break points inside each part of a header
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-079")]
    [DataRow("for (var i = Get(aaaaaaaa, bbbbbbb); i < 3; i++)\n        {\n        }", "for (var i = Get(aaaaaaaa,\n                         bbbbbbb);\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Argument list in the initializer")]
    [DataRow("for (var i = aa.Bbb(cc).Dddd().Eeee(); i < 3; i++)\n        {\n        }", "for (var i = aa.Bbb(cc)\n                       .Dddd()\n                       .Eeee();\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Chain in the initializer")]
    [DataRow("for (var i = 0; aaaaaaaa ? bbbbbbb : cccccc; i++)\n        {\n        }", "for (var i = 0;\n             aaaaaaaa\n                 ? bbbbbbb\n                 : cccccc;\n             i++)\n        {\n        }", DisplayName = "Conditional expression in the condition")]
    [DataRow("for (var i = 0; i is 11111111 or 2222222222; i++)\n        {\n        }", "for (var i = 0;\n             i is 11111111\n               or 2222222222;\n             i++)\n        {\n        }", DisplayName = "Pattern chain in the condition")]
    [DataRow("for (var i = 0; i < 3; i = Get(aaaaaaaaa, bbbbbbbb))\n        {\n        }", "for (var i = 0;\n             i < 3;\n             i = Get(aaaaaaaaa,\n                     bbbbbbbb))\n        {\n        }", DisplayName = "Argument list in the incrementor")]
    public void PartOfAHeaderBreaksWhenItsLineIsStillTooLong(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that several initializers and incrementors stay on the line of their part, however long it is, while a list in one of them breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("for (int iiiiiiiiii = 0, jjjjjjjjjj = 9; i < j; i++)\n        {\n        }", "for (int iiiiiiiiii = 0, jjjjjjjjjj = 9;\n             i < j;\n             i++)\n        {\n        }", DisplayName = "Initializers without a break point")]
    [DataRow("for (; i < j; iiiiiiiiiiiiiii++, jjjjjjjjjjjjjjj--)\n        {\n        }", "for (;\n             i < j;\n             iiiiiiiiiiiiiii++, jjjjjjjjjjjjjjj--)\n        {\n        }", DisplayName = "Incrementors without a break point")]
    [DataRow("for (; i < j; i++, Put(aaaaaaaaaaa, bbbbbbbbbb))\n        {\n        }", "for (;\n             i < j;\n             i++, Put(aaaaaaaaaaa,\n                      bbbbbbbbbb))\n        {\n        }", DisplayName = "List in the last incrementor")]
    public void CommasBetweenInitializersAndIncrementorsAreNoBreakPoint(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies where the semicolons and the closing parenthesis stand in a header with empty parts
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-INDENT-042")]
    [DataRow("for (Aaaaaaaa(bbbbbbbbbbbbbbb);;)\n        {\n        }", "for (Aaaaaaaa(bbbbbbbbbbbbbbb);\n             ;\n             )\n        {\n        }", DisplayName = "Initializer only")]
    [DataRow("for (; aaaaaaa && bbbbbbbbbbbbb;)\n        {\n        }", "for (;\n             aaaaaaa && bbbbbbbbbbbbb;\n             )\n        {\n        }", DisplayName = "Condition only")]
    [DataRow("for (;; Aaaaaaaa(bbbbbbbbbbbbbbb))\n        {\n        }", "for (;\n             ;\n             Aaaaaaaa(bbbbbbbbbbbbbbb))\n        {\n        }", DisplayName = "Incrementor only")]
    [DataRow("for (; aaaaaaaaaa < bbbbbbbbb; aaaaaa++)\n        {\n        }", "for (;\n             aaaaaaaaaa < bbbbbbbbb;\n             aaaaaa++)\n        {\n        }", DisplayName = "No initializer")]
    [DataRow("for (var aaaaaaa = 0;; aaaaaaaaaaaa++)\n        {\n        }", "for (var aaaaaaa = 0;\n             ;\n             aaaaaaaaaaaa++)\n        {\n        }", DisplayName = "No condition")]
    [DataRow("for (var aaaaaaa = 0; aaaaaaa < bbbbb;)\n        {\n        }", "for (var aaaaaaa = 0;\n             aaaaaaa < bbbbb;\n             )\n        {\n        }", DisplayName = "No incrementor")]
    public void EmptyPartOfAHeaderThatIsTooLongGetsItsLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the parts of a header in which a comment or disabled text keeps a line break start lines of their own however short they
    /// are
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-042")]
    [DataRow("for (var i = 0; i < 3 // c\n             && j; i++)\n        {\n        }", "for (var i = 0;\n             i < 3 // c\n             && j;\n             i++)\n        {\n        }", DisplayName = "Comment behind an operand")]
    [DataRow("for (var i = 0; i < 3 // c\n             ; i++)\n        {\n        }", "for (var i = 0;\n             i < 3 // c\n            ;\n             i++)\n        {\n        }", DisplayName = "Comment in front of a semicolon")]
    [DataRow("for (var i = 0; i < 3; i++ // c\n             )\n        {\n        }", "for (var i = 0;\n             i < 3;\n             i++ // c\n            )\n        {\n        }", DisplayName = "Comment in front of the closing parenthesis")]
    [DataRow("for (var i = 0; i < 3 /* c */\n             && j; i++)\n        {\n        }", "for (var i = 0;\n             i < 3 /* c */\n             && j;\n             i++)\n        {\n        }", DisplayName = "Comment that ends in its line in front of a line break")]
    [DataRow("for ( // c\n             var i = 0; i < 3; i++)\n        {\n        }", "for ( // c\n            var i = 0;\n            i < 3;\n            i++)\n        {\n        }", DisplayName = "Comment behind the opening parenthesis")]
    [DataRow("for (var i = 0; i < 3\n#if X\n             && j\n#endif\n             && k; i++)\n        {\n        }", "for (var i = 0;\n             i < 3\n#if X\n             && j\n#endif\n             && k;\n             i++)\n        {\n        }", DisplayName = "Disabled text")]
    [DataRow("for (; a // c\n               && b;)\n        {\n        }", "for (;\n             a // c\n             && b;\n             )\n        {\n        }", DisplayName = "Every part empty but the condition")]
    public void HeaderWithACommentOrDisabledTextThatKeepsALineBreakGetsOnePartPerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the parts of a header with a literal or a construct that spans several lines start lines of their own however short they
    /// are
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-INDENT-042")]
    [DataRow("for (var i = @\"a\nb\"; i; i++)\n        {\n        }", "for (var i = @\"a\nb\";\n             i;\n             i++)\n        {\n        }", DisplayName = "Verbatim string")]
    [DataRow("for (var i = \"\"\"\n                     a\n                     \"\"\"; i; i++)\n        {\n        }", "for (var i = \"\"\"\n                     a\n                     \"\"\";\n             i;\n             i++)\n        {\n        }", DisplayName = "Raw string literal")]
    [DataRow("for (var i = new A { B = 1 }; i; i++)\n        {\n        }", "for (var i = new A\n                     {\n                         B = 1\n                     };\n             i;\n             i++)\n        {\n        }", DisplayName = "Object initializer")]
    [DataRow("for (var i = a switch { _ => 1 }; i; i++)\n        {\n        }", "for (var i = a switch\n                     {\n                         _ => 1\n                     };\n             i;\n             i++)\n        {\n        }", DisplayName = "Switch expression")]
    [DataRow("for (var i = (new A { B = 1 }, 2); i; i++)\n        {\n        }", "for (var i = (new A\n                      {\n                          B = 1\n                      },\n                      2);\n             i;\n             i++)\n        {\n        }", DisplayName = "Tuple with an object initializer")]
    [DataRow("for (var i = C(new A { B = 1 }, 2); i;)\n        {\n        }", "for (var i = C(new A\n                       {\n                           B = 1\n                       },\n                       2);\n             i;\n             )\n        {\n        }", DisplayName = "Argument list around an object initializer")]
    public void HeaderWithAConstructOverSeveralLinesGetsOnePartPerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a comment inside the line gives a header no line break
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("for (i = 0; i < 3 /* c */; i++)\n        {\n        }", "for (i = 0; i < 3 /* c */; i++)\n        {\n        }", DisplayName = "In front of a semicolon")]
    public void CommentWithoutALineBreakKeepsTheHeaderOnOneLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a wrap in the statements of a lambda stays, while the line breaks around the block are joined
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("for (var i = Get(() =>\n                         {\n                             return a\n                                    + b;\n                         }); i\n               < 3; i++)\n        {\n        }", "for (var i = Get(() =>\n                         {\n                             return a\n                                    + b;\n                         });\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Statement in a lambda")]
    [DataRow("for (var i = new A\n                     {\n                         B = Get(a,\n                                 b)\n                     }; i\n               < 3; i++)\n        {\n        }", "for (var i = new A\n                     {\n                         B = Get(a,\n                                 b)\n                     };\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Member of an object initializer")]
    public void CodeBetweenBracesInsideAHeaderKeepsItsWraps(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the headers of other statements and the body of a <c>for</c> statement keep an authored wrap that fits
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("foreach (var i in Get(a,\n                              b))\n        {\n        }", "foreach (var i in Get(a,\n                              b))\n        {\n        }", DisplayName = "foreach statement")]
    [DataRow("while (a\n               && b)\n        {\n        }", "while (a\n               && b)\n        {\n        }", DisplayName = "while statement")]
    [DataRow("if (a\n            && b)\n        {\n        }", "if (a\n            && b)\n        {\n        }", DisplayName = "if statement")]
    [DataRow("using (var i = Get(a,\n                           b))\n        {\n        }", "using (var i = Get(a,\n                           b))\n        {\n        }", DisplayName = "using statement")]
    [DataRow("for (;;)\n        {\n            Get(a,\n                b);\n        }", "for (;;)\n        {\n            Get(a,\n                b);\n        }", DisplayName = "Body of a for statement")]
    public void HeaderOfAnotherStatementKeepsItsWrap(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies the exception of the phase-stability requirement: of all phases run alone on the output, only the line-break
    /// phase changes it, and it only joins the header that is wrapped because of its length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-027")]
    public void OnlyTheLineBreakPhaseRunAloneJoinsAWrappedHeader()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = NormalizeLineEndings(InMethod("for (var i = 0;\n             i < aaaaaaa;\n             i++)\n        {\n        }"),
                                              endOfLine);

            var changes = PhaseStabilityCheck.FindChangingPhases(output, endOfLine, null);

            Assert.HasCount(1, changes);
            Assert.AreEqual("LineBreakPhase", changes[0].Phase);
            Assert.IsTrue(PhaseStabilityCheck.IsAccepted(changes[0], null, MaximumLineLength),
                          $"The join of a header over the maximum must be accepted: {changes[0].Difference}");
            Assert.IsFalse(PhaseStabilityCheck.IsAccepted(changes[0], null, MaximumLineLength + 1),
                           "The join of a header within the maximum must stay a failure.");
        }
    }

    /// <summary>
    /// Verifies that the exception covers the line breaks inside a part of a header that is wrapped because of its length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-027")]
    public void JoinInsideAPartOfAWrappedHeaderIsAccepted()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = NormalizeLineEndings(InMethod("for (var i = 0;\n             aaaaaaaaaa\n             && bbbbbbbbbbbbb;\n             i++)\n        {\n        }"),
                                              endOfLine);

            var changes = PhaseStabilityCheck.FindChangingPhases(output, endOfLine, null);

            Assert.HasCount(1, changes);
            Assert.IsTrue(PhaseStabilityCheck.IsAccepted(changes[0], null, MaximumLineLength),
                          $"The join of a header over the maximum must be accepted: {changes[0].Difference}");
        }
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M()\n    {{\n        {statement}\n    }}\n}}";
    }

    #endregion // Methods
}