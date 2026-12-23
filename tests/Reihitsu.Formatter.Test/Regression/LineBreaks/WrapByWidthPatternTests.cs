using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the wrap of pattern chains, delimited patterns, and the patterns of <c>case</c> labels on a line over the maximum line
/// length (FMT-BREAK-092, FMT-BREAK-093, FMT-BREAK-098)
/// </summary>
[TestClass]
public class WrapByWidthPatternTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a chain behind <c>is</c>, behind <c>not</c> in parentheses, in a <c>case</c> label, and in a switch
    /// expression arm breaks in front of every combinator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-092")]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleAPatternChainBreaksInFrontOfEveryCombinator()
    {
        // Arrange
        const string input = """
                             enum ModuleKind
                             {
                                 None,
                                 Internal,
                                 Published
                             }

                             class C
                             {
                                 int M(dynamic registry, dynamic module, object item, int value)
                                 {
                                     if (registry.GetKind(module, value) is ModuleKind.Published or ModuleKind.Internal)
                                     {
                                         return 0;
                                     }

                                     var isNumber = item is not (int or long or short or byte or uint or ulong or ushort);

                                     switch (value)
                                     {
                                         case > 1000000 and < 2000000 or > 3000000 and < 4000000 or 5000000 or 6000000:
                                             return 1;
                                     }

                                     return value switch
                                            {
                                                1000000 or 2000000 or 3000000 or 4000000 or 5000000 or 6000000 => 2,
                                                _ => 3
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                enum ModuleKind
                                {
                                    None,
                                    Internal,
                                    Published
                                }

                                class C
                                {
                                    int M(dynamic registry, dynamic module, object item, int value)
                                    {
                                        if (registry.GetKind(module, value) is ModuleKind.Published
                                                                            or ModuleKind.Internal)
                                        {
                                            return 0;
                                        }

                                        var isNumber = item is not
                                                            (
                                                                int
                                                                or long
                                                                or short
                                                                or byte
                                                                or uint
                                                                or ulong
                                                                or ushort
                                                            );

                                        switch (value)
                                        {
                                            case > 1000000
                                                 and < 2000000
                                                 or > 3000000
                                                    and < 4000000
                                                 or 5000000
                                                 or 6000000:
                                                return 1;
                                        }

                                        return value switch
                                               {
                                                   1000000
                                                   or 2000000
                                                   or 3000000
                                                   or 4000000
                                                   or 5000000
                                                   or 6000000 => 2,
                                                   _ => 3
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: the pattern of a <c>case</c> label breaks before its <c>when</c> guard, and in a switch expression
    /// arm the guard breaks first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-098")]
    [Requirement("FMT-BREAK-080")]
    public void SpecExampleThePatternOfACaseLabelBreaksBeforeItsGuard()
    {
        // Arrange
        const string input = """
                             class Section
                             {
                                 public string Name { get; set; }

                                 public int Order { get; set; }
                             }

                             enum ModuleKind
                             {
                                 None,
                                 Internal,
                                 Published
                             }

                             class C
                             {
                                 int M(dynamic access, dynamic user, dynamic module, object item)
                                 {
                                     switch (item)
                                     {
                                         case Section { Name: "configuration", Order: 100000 } when user.IsActive && user.IsKnown:
                                             return 1;

                                         case ModuleKind.Internal or ModuleKind.Published when access.Permits(user, module):
                                             return 2;

                                         case string name when access.Permits(user, module.Name) && access.Permits(user, name):
                                             return 3;
                                     }

                                     return item switch
                                            {
                                                Section { Name: "configuration", Order: 100 } when user.IsActive && user.IsKnown => 1,
                                                _ => 2
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class Section
                                {
                                    public string Name { get; set; }

                                    public int Order { get; set; }
                                }

                                enum ModuleKind
                                {
                                    None,
                                    Internal,
                                    Published
                                }

                                class C
                                {
                                    int M(dynamic access, dynamic user, dynamic module, object item)
                                    {
                                        switch (item)
                                        {
                                            case Section {
                                                     Name: "configuration",
                                                     Order: 100000
                                                 }
                                                when user.IsActive && user.IsKnown:
                                                {
                                                    return 1;
                                                }

                                            case ModuleKind.Internal
                                                 or ModuleKind.Published
                                                when access.Permits(user, module):
                                                {
                                                    return 2;
                                                }

                                            case string name when access.Permits(user, module.Name)
                                                                  && access.Permits(user, name):
                                                {
                                                    return 3;
                                                }
                                        }

                                        return item switch
                                               {
                                                   Section
                                                   {
                                                       Name: "configuration",
                                                       Order: 100
                                                   } when user.IsActive
                                                          && user.IsKnown => 1,
                                                   _ => 2
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that an operator in the guard of a switch expression arm breaks behind the pattern in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-098")]
    [Requirement("FMT-BREAK-089")]
    public void GuardOfASwitchExpressionArmBreaksInFrontOfItsOperators()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(dynamic module, object item)
                                 {
                                     return item switch
                                            {
                                                string name when name.Length == module.DisplayName.Length => name.Length,
                                                int number when number > module.FirstNumber && number < module.Last => 1,
                                                _ => 0
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(dynamic module, object item)
                                    {
                                        return item switch
                                               {
                                                   string name when name.Length
                                                                    == module.DisplayName.Length => name.Length,
                                                   int number when number > module.FirstNumber
                                                                   && number < module.Last => 1,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a property pattern of a <c>case</c> label breaks behind its opening brace, and the section gets
    /// braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-PIPE-042")]
    public void SpecExampleAPropertyPatternOfACaseLabelKeepsItsBraceOnTheLabelsLine()
    {
        // Arrange
        const string input = """
                             class Section
                             {
                                 public string Name { get; set; }

                                 public int Order { get; set; }

                                 public bool IsActive { get; set; }
                             }

                             class C
                             {
                                 int M(object item)
                                 {
                                     switch (item)
                                     {
                                         case Section { Name: "configuration", Order: 1000000, IsActive: true }:
                                             return 1;
                                     }

                                     return 2;
                                 }
                             }
                             """;
        const string expected = """
                                class Section
                                {
                                    public string Name { get; set; }

                                    public int Order { get; set; }

                                    public bool IsActive { get; set; }
                                }

                                class C
                                {
                                    int M(object item)
                                    {
                                        switch (item)
                                        {
                                            case Section {
                                                     Name: "configuration",
                                                     Order: 1000000,
                                                     IsActive: true
                                                 }:
                                                {
                                                    return 1;
                                                }
                                        }

                                        return 2;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies both sides of the limit and the combinators a chain breaks at
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-092")]
    [Requirement("FMT-BREAK-017")]
    [DataRow("var x = aaaaa is bbbbb or ccccc;", "var x = aaaaa is bbbbb or ccccc;", DisplayName = "40 characters")]
    [DataRow("var x = aaaaa is bbbbb or cccccc;", "var x = aaaaa is bbbbb\n                      or cccccc;", DisplayName = "41 characters")]
    [DataRow("var x = aaaaa is bbbbb or ccccc or ddddd;", "var x = aaaaa is bbbbb\n                      or ccccc\n                      or ddddd;", DisplayName = "Three alternatives")]
    [DataRow("var x = aaaaa is > 11111 and < 222222;", "var x = aaaaa is > 11111\n                      and < 222222;", DisplayName = "and")]
    [DataRow("var x = aaaaa is > 11 and < 22 or > 333;", "var x = aaaaa is > 11\n                      and < 22\n                      or > 333;", DisplayName = "Both combinators break together")]
    [DataRow("var x = aaaa is not (bbbbbb or cccccc);", "var x = aaaa is not\n                     (\n                         bbbbbb\n                         or cccccc\n                     );", DisplayName = "Behind not in parentheses")]
    [DataRow("if (Get(a, b) is ccccccccc or ddddddddd)\n        {\n        }", "if (Get(a, b) is ccccccccc\n                      or ddddddddd)\n        {\n        }", DisplayName = "Behind a call")]
    [DataRow("var x = aaaaa is bbbbb /* c */ or ccccc;", "var x = aaaaa is bbbbb /* c */\n                      or ccccc;", DisplayName = "Behind a comment")]
    [DataRow("var x = aaaaaaa is 11 or 22 && bbbbbbbb;", "var x = aaaaaaa is 11 or 22\n                && bbbbbbbb;", DisplayName = "Operand of a logical operator")]
    public void PatternChainBreaksInFrontOfEveryCombinator(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a list pattern, a positional pattern, and a property pattern with two or more elements get one element per line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-022")]
    [DataRow("var x = aa is [bbbbbbbbb, cccccccccc];", "var x = aa is [\n                          bbbbbbbbb,\n                          cccccccccc\n                      ];", DisplayName = "List pattern with two elements")]
    [DataRow("var x = aa is [bbbbbb, cccccc, dddddd];", "var x = aa is [\n                          bbbbbb,\n                          cccccc,\n                          dddddd\n                      ];", DisplayName = "List pattern with three elements")]
    [DataRow("var x = aa is [bbbbbb, .. var cc, ddd];", "var x = aa is [\n                          bbbbbb,\n                          .. var cc,\n                          ddd\n                      ];", DisplayName = "List pattern with a slice")]
    [DataRow("var x = aa is [bbbbbbbb, cccccccccc,];", "var x = aa is [\n                          bbbbbbbb,\n                          cccccccccc,\n                      ];", DisplayName = "List pattern with a comma behind its last element")]
    [DataRow("var x = aa is (bbbbbbbbb, cccccccccc);", "var x = aa is (\n                          bbbbbbbbb,\n                          cccccccccc\n                      );", DisplayName = "Positional pattern with two elements")]
    [DataRow("var x = aa is P(bbbbbbbb, cccccccccc);", "var x = aa is P(\n                           bbbbbbbb,\n                           cccccccccc\n                       );", DisplayName = "Positional pattern behind a type")]
    [DataRow("var x = aa is { B: cccccc, D: eeeeee };", "var x = aa is\n                   {\n                       B: cccccc,\n                       D: eeeeee\n                   };", DisplayName = "Property pattern with two properties")]
    [DataRow("var x = aa is P { B: ccccc, D: eeeee };", "var x = aa is P\n                   {\n                       B: ccccc,\n                       D: eeeee\n                   };", DisplayName = "Property pattern behind a type")]
    [DataRow("var x = aa is P { B: cccc, D: eeee } f;", "var x = aa is P\n                   {\n                       B: cccc,\n                       D: eeee\n                   } f;", DisplayName = "Property pattern in front of a designation")]
    public void DelimitedPatternWithSeveralElementsBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the properties of a pattern with both clauses break first, and its positions only when their line is still too long
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-080")]
    [DataRow("var x = aaa is P(1, 2) { B: 33, C: 44 };", "var x = aaa is P(1, 2)\n                    {\n                        B: 33,\n                        C: 44\n                    };", DisplayName = "Breaking the properties is enough")]
    [DataRow("var x = aaa is Pppppp(11111, 22222) { B: 33, C: 44 };", "var x = aaa is Pppppp(\n                                 11111,\n                                 22222\n                             )\n                    {\n                        B: 33,\n                        C: 44\n                    };", DisplayName = "Both clauses")]
    public void PositionalAndPropertyClauseOfOnePatternBreakFromTheLastOne(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a pattern inside a delimited pattern breaks after the pattern around it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-079")]
    [DataRow("var x = a is { B: { C: 1, D: 2 }, E: 3 };", "var x = a is\n                  {\n                      B: { C: 1, D: 2 },\n                      E: 3\n                  };", DisplayName = "Nested pattern that fits")]
    [DataRow("var x = a is { B: 11 or 22, C: 33333 };", "var x = a is\n                  {\n                      B: 11 or 22,\n                      C: 33333\n                  };", DisplayName = "Alternatives inside a property that fit")]
    public void NestedPatternBreaksOnlyWhenItsLineIsStillTooLong(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a pattern with a single element is not broken because of its length
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-094")]
    [DataRow("var x = aa is [bbbbbbbbbbbbbbbbbbbbbbb];", "var x = aa is [bbbbbbbbbbbbbbbbbbbbbbb];", DisplayName = "List pattern")]
    [DataRow("var x = aa is P(B: ccccccccccccccccccc);", "var x = aa is P(B: ccccccccccccccccccc);", DisplayName = "Positional pattern")]
    [DataRow("var x = aa is { B: cccccccccccccccccc };", "var x = aa is { B: cccccccccccccccccc };", DisplayName = "Property pattern")]
    [DataRow("var x = aaaaaaaaaaaaaaaaaaaaaaaaaa is { };", "var x = aaaaaaaaaaaaaaaaaaaaaaaaaa is { };", DisplayName = "Empty property pattern")]
    public void DelimitedPatternWithOneElementStays(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies the layout of the patterns a <c>case</c> label introduces
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-092")]
    [Requirement("FMT-BREAK-093")]
    [DataRow("switch (o)\n        {\n            case 1111111 or 2222222 or 3333333:\n                break;\n        }", "switch (o)\n        {\n            case 1111111\n                 or 2222222\n                 or 3333333:\n                break;\n        }", DisplayName = "Pattern chain")]
    [DataRow("switch (o)\n        {\n            case P { Aaaaa: 11, Bbbbb: 22 }:\n                break;\n        }", "switch (o)\n        {\n            case P {\n                     Aaaaa: 11,\n                     Bbbbb: 22\n                 }:\n                break;\n        }", DisplayName = "Property pattern")]
    [DataRow("switch (o)\n        {\n            case [1111111, 2222222, 33333]:\n                break;\n        }", "switch (o)\n        {\n            case [\n                     1111111,\n                     2222222,\n                     33333\n                 ]:\n                break;\n        }", DisplayName = "List pattern")]
    [DataRow("switch (o)\n        {\n            case Pp(1111111, 2222222, 333):\n                break;\n        }", "switch (o)\n        {\n            case Pp(\n                       1111111,\n                       2222222,\n                       333\n                   ):\n                break;\n        }", DisplayName = "Positional pattern")]
    [DataRow("switch (o)\n        {\n            case (1111111, 2222222, 33333):\n                break;\n        }", "switch (o)\n        {\n            case (\n                     1111111,\n                     2222222,\n                     33333\n                 ):\n                break;\n        }", DisplayName = "Positional pattern without a type")]
    [DataRow("switch (o)\n        {\n            case not (1111111 or 222222222):\n                break;\n        }", "switch (o)\n        {\n            case not (\n                         1111111\n                         or 222222222\n                 ):\n                break;\n        }", DisplayName = "Alternatives in parentheses behind not")]
    public void PatternOfACaseLabelBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the pattern of a label breaks before its guard, the last of several break points in the pattern first, and that a guard
    /// behind a pattern without one breaks on the label's line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-098")]
    [Requirement("FMT-BREAK-028")]
    [DataRow("switch (o)\n        {\n            case 1111 or 2222 when aaaa && bbb:\n                break;\n        }", "switch (o)\n        {\n            case 1111\n                 or 2222\n                when aaaa && bbb:\n                break;\n        }", DisplayName = "Guard that fits on its own line")]
    [DataRow("switch (o)\n        {\n            case 1111 or 2222 when aaaaaaa && bbbbbbbbb:\n                break;\n        }", "switch (o)\n        {\n            case 1111\n                 or 2222\n                when aaaaaaa\n                     && bbbbbbbbb:\n                break;\n        }", DisplayName = "Guard that is still too long")]
    [DataRow("switch (o)\n        {\n            case 1111 when aaaaaaa && bbbbbb:\n                break;\n        }", "switch (o)\n        {\n            case 1111 when aaaaaaa\n                           && bbbbbb:\n                break;\n        }", DisplayName = "Pattern without a break point")]
    [DataRow("switch (o)\n        {\n            case P(1, 2) { A: 1, B: 2 } when aaa && b:\n                break;\n        }", "switch (o)\n        {\n            case P(1, 2) {\n                     A: 1,\n                     B: 2\n                 }\n                when aaa && b:\n                break;\n        }", DisplayName = "Both clauses of a pattern")]
    public void PatternOfACaseLabelBreaksBeforeItsGuard(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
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