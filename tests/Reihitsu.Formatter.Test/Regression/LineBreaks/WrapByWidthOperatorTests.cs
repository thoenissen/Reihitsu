using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the wrap of operator chains, comparisons with a literal, and conditional expressions on a line over the maximum line
/// length (FMT-BREAK-089 to FMT-BREAK-091)
/// </summary>
[TestClass]
public class WrapByWidthOperatorTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a chain breaks in front of every operator, and an operand of another rank stays on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    public void SpecExampleAnOperatorChainBreaksInFrontOfEveryOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic access, dynamic user, dynamic module, int width, int margin)
                                 {
                                     if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
                                     {
                                         access.Clear();
                                     }

                                     var size = width * 2 + margin * 2 - module.Padding * module.Scale + module.Border;
                                     var isShown = module.IsActive && user.IsActive || module.IsPublic && user.IsGuest;
                                     var label = module.DisplayName ?? module.FullName ?? module.Name ?? module.Owner.Name;
                                     var kinds = module.PublicKinds | module.InternalKinds | module.Kinds & user.Kinds;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic access, dynamic user, dynamic module, int width, int margin)
                                    {
                                        if (access.IsAvailable(module.Name, user)
                                            && access.Permits(user, module.Owner))
                                        {
                                            access.Clear();
                                        }

                                        var size = width * 2
                                                   + margin * 2
                                                   - module.Padding * module.Scale
                                                   + module.Border;
                                        var isShown = module.IsActive && user.IsActive
                                                      || module.IsPublic && user.IsGuest;
                                        var label = module.DisplayName
                                                        ?? module.FullName
                                                        ?? module.Name
                                                        ?? module.Owner.Name;
                                        var kinds = module.PublicKinds
                                                    | module.InternalKinds
                                                    | module.Kinds & user.Kinds;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a list around a chain breaks first, a chain behind a lambda's parameter list breaks first, and
    /// a chain broken in part is completed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-079")]
    [Requirement("FMT-BREAK-080")]
    public void SpecExampleAnOperatorAndTheConstructsAroundIt()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(dynamic access, dynamic user, dynamic module, string text)
                                 {
                                     access.Register(module.Name, module.Priority + module.Offset, module.Owner, user);
                                     Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);

                                     var isPermitted = user.IsAdministrator && module.IsActive && user.IsActive
                                                       || access.Permits(user, module.Owner, module.Priority, 1);
                                     var hint = text + module.Name
                                                + module.Description.Replace("the module", module.Name) + module.Owner.Name;
                                 }

                                 void Subscribe(Func<dynamic, dynamic, bool> handler)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(dynamic access, dynamic user, dynamic module, string text)
                                    {
                                        access.Register(module.Name,
                                                        module.Priority + module.Offset,
                                                        module.Owner,
                                                        user);
                                        Subscribe((sender, message) => sender.IsActive
                                                                       && message.IsActive
                                                                       && user.IsActive);

                                        var isPermitted = user.IsAdministrator
                                                          && module.IsActive
                                                          && user.IsActive
                                                          || access.Permits(user,
                                                                            module.Owner,
                                                                            module.Priority,
                                                                            1);
                                        var hint = text
                                                   + module.Name
                                                   + module.Description.Replace("the module", module.Name)
                                                   + module.Owner.Name;
                                    }

                                    void Subscribe(Func<dynamic, dynamic, bool> handler)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a literal on the right keeps the comparison on the last line of its left operand
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-090")]
    public void SpecExampleAComparisonWithALiteralStaysBehindItsLeftOperand()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(dynamic access, dynamic module, List<string> names, int width)
                                 {
                                     var isMissing = access.Find(module.Name, module.Owner, module.Priority) == null;
                                     var hasNames = names.Where(x => x.Length > 3).Select(x => x.Trim()).Distinct().Count() > 0;
                                     var isWide = width * module.Scale + module.Margin * module.Scale + module.Border >= -1;
                                     var isSame = access.Find(module.Name, module.Owner, 1) == access.Find(module.Id);
                                     var isFirst = access.GetNameOfConfiguration(module.Name, module.Owner) == "first";
                                     var isKnown = access.GetNameOfTheConfigurationOfTheModuleWithTheNumber(module) != null;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(dynamic access, dynamic module, List<string> names, int width)
                                    {
                                        var isMissing = access.Find(module.Name,
                                                                    module.Owner,
                                                                    module.Priority) == null;
                                        var hasNames = names.Where(x => x.Length > 3)
                                                            .Select(x => x.Trim())
                                                            .Distinct()
                                                            .Count() > 0;
                                        var isWide = width * module.Scale
                                                     + module.Margin * module.Scale
                                                     + module.Border >= -1;
                                        var isSame = access.Find(module.Name, module.Owner, 1)
                                                     == access.Find(module.Id);
                                        var isFirst = access.GetNameOfConfiguration(module.Name, module.Owner)
                                                      == "first";
                                        var isKnown = access.GetNameOfTheConfigurationOfTheModuleWithTheNumber(module) != null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: the branches stand below each other, and a list in one breaks only when its line is still too long
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-091")]
    [Requirement("FMT-BREAK-079")]
    public void SpecExampleAConditionalExpressionBreaksInFrontOfItsBranches()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic access, dynamic user, dynamic module, bool isShort)
                                 {
                                     var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);
                                     var entry = access.Get(module.Name, user) ? module.DefaultEntryOfTheUser : module.Entry;
                                     var title = isShort ? module.Name : access.GetTitleOf(module.Name, module.FullName, module.Owner, 1);

                                     access.Register(module.Name, isShort ? module.Name : module.FullName, module.Owner);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic access, dynamic user, dynamic module, bool isShort)
                                    {
                                        var label = isShort
                                                        ? access.Get(module.Name, 1)
                                                        : access.Get(module.FullName, 2);
                                        var entry = access.Get(module.Name, user)
                                                        ? module.DefaultEntryOfTheUser
                                                        : module.Entry;
                                        var title = isShort
                                                        ? module.Name
                                                        : access.GetTitleOf(module.Name,
                                                                            module.FullName,
                                                                            module.Owner,
                                                                            1);

                                        access.Register(module.Name,
                                                        isShort ? module.Name : module.FullName,
                                                        module.Owner);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that a comment behind the code does not count, that one in front of an operator stays above it, and that an interpolated
    /// string keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-078")]
    [Requirement("FMT-BREAK-085")]
    public void CommentsAndInterpolatedStringsOnALineWithOperators()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic access, dynamic module, bool isActive)
                                 {
                                     var a = module.Width + module.Height; // the border is not part of the outer size
                                     var b = module.Width /* outer */ + module.Height + module.Border + module.Padding;
                                     var c = $"The size is {module.Width + module.Height + module.Border + module.Padding}.";
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic access, dynamic module, bool isActive)
                                    {
                                        var a = module.Width + module.Height; // the border is not part of the outer size
                                        var b = module.Width /* outer */
                                                + module.Height
                                                + module.Border
                                                + module.Padding;
                                        var c = $"The size is {module.Width + module.Height + module.Border + module.Padding}.";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that every arithmetic or shift operator of a chain of one rank starts a line, the first and the last one alike
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-017")]
    [DataRow("var x = aaaaaaaa + bbbbbbbb - cccccccc;", "var x = aaaaaaaa\n                + bbbbbbbb\n                - cccccccc;", DisplayName = "+ and -")]
    [DataRow("var x = aaaaaaaa - bbbbbbbb + cccccccc;", "var x = aaaaaaaa\n                - bbbbbbbb\n                + cccccccc;", DisplayName = "- and +")]
    [DataRow("var x = aaaaaaaa * bbbbbbbb / cccccccc;", "var x = aaaaaaaa\n                * bbbbbbbb\n                / cccccccc;", DisplayName = "* and /")]
    [DataRow("var x = aaaaaaaa / bbbbbbbb % cccccccc;", "var x = aaaaaaaa\n                / bbbbbbbb\n                % cccccccc;", DisplayName = "/ and %")]
    [DataRow("var x = aaaaaaaa % bbbbbbbb * cccccccc;", "var x = aaaaaaaa\n                % bbbbbbbb\n                * cccccccc;", DisplayName = "% and *")]
    [DataRow("var x = aaaaaaaa << bbbbbbbb >> cccccccc;", "var x = aaaaaaaa\n                << bbbbbbbb\n                >> cccccccc;", DisplayName = "<< and >>")]
    [DataRow("var x = aaaaaaaa >> bbbbbbbb >>> cccccccc;", "var x = aaaaaaaa\n                >> bbbbbbbb\n                >>> cccccccc;", DisplayName = ">> and >>>")]
    [DataRow("var x = aaaaaaaa >>> bbbbbbbb << cccccccc;", "var x = aaaaaaaa\n                >>> bbbbbbbb\n                << cccccccc;", DisplayName = ">>> and <<")]
    public void ChainOfArithmeticOrShiftOperatorsBreaksInFrontOfEveryOperator(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that every equality or relational operator of a chain of one rank starts a line, the first and the last one alike
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-017")]
    [DataRow("var x = aaaaaaaa == bbbbbbbb != cccccccc;", "var x = aaaaaaaa\n                == bbbbbbbb\n                != cccccccc;", DisplayName = "== and !=")]
    [DataRow("var x = aaaaaaaa != bbbbbbbb == cccccccc;", "var x = aaaaaaaa\n                != bbbbbbbb\n                == cccccccc;", DisplayName = "!= and ==")]
    [DataRow("var x = aaaaaaaa < bbbbbbbb <= cccccccc;", "var x = aaaaaaaa\n                < bbbbbbbb\n                <= cccccccc;", DisplayName = "< and <=")]
    [DataRow("var x = aaaaaaaa > bbbbbbbb >= cccccccc;", "var x = aaaaaaaa\n                > bbbbbbbb\n                >= cccccccc;", DisplayName = "> and >=")]
    [DataRow("var x = aaaaaaaa <= bbbbbbbb < cccccccc;", "var x = aaaaaaaa\n                <= bbbbbbbb\n                < cccccccc;", DisplayName = "<= and <")]
    [DataRow("var x = aaaaaaaa >= bbbbbbbb > cccccccc;", "var x = aaaaaaaa\n                >= bbbbbbbb\n                > cccccccc;", DisplayName = ">= and >")]
    public void ChainOfComparisonOperatorsBreaksInFrontOfEveryOperator(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that every logical, bitwise, or null-coalescing operator of a chain of one rank starts a line, the first and the last one alike
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-017")]
    [DataRow("var x = aaaaaaaa && bbbbbbbb && cccccccc;", "var x = aaaaaaaa\n                && bbbbbbbb\n                && cccccccc;", DisplayName = "&&")]
    [DataRow("var x = aaaaaaaa || bbbbbbbb || cccccccc;", "var x = aaaaaaaa\n                || bbbbbbbb\n                || cccccccc;", DisplayName = "||")]
    [DataRow("var x = aaaaaaaa & bbbbbbbb & cccccccc;", "var x = aaaaaaaa\n                & bbbbbbbb\n                & cccccccc;", DisplayName = "&")]
    [DataRow("var x = aaaaaaaa | bbbbbbbb | cccccccc;", "var x = aaaaaaaa\n                | bbbbbbbb\n                | cccccccc;", DisplayName = "|")]
    [DataRow("var x = aaaaaaaa ^ bbbbbbbb ^ cccccccc;", "var x = aaaaaaaa\n                ^ bbbbbbbb\n                ^ cccccccc;", DisplayName = "^")]
    [DataRow("var x = aaaaaaaa ?? bbbbbbbb ?? cccccccc;", "var x = aaaaaaaa\n                    ?? bbbbbbbb\n                    ?? cccccccc;", DisplayName = "??")]
    public void ChainOfLogicalBitwiseOrCoalescingOperatorsBreaksInFrontOfEveryOperator(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies both sides of the limit
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-091")]
    [DataRow("var x = aaaaaaaaaa + bbbbbbbbbb;", "var x = aaaaaaaaaa + bbbbbbbbbb;", DisplayName = "Operator, 40 characters")]
    [DataRow("var x = aaaaaaaaaaa + bbbbbbbbbb;", "var x = aaaaaaaaaaa\n                + bbbbbbbbbb;", DisplayName = "Operator, 41 characters")]
    [DataRow("var x = aaaaa ? bbbbbb : cccccc;", "var x = aaaaa ? bbbbbb : cccccc;", DisplayName = "Conditional expression, 40 characters")]
    [DataRow("var x = aaaaaa ? bbbbbb : cccccc;", "var x = aaaaaa\n                    ? bbbbbb\n                    : cccccc;", DisplayName = "Conditional expression, 41 characters")]
    public void ChainAndConditionalBreakFromOneCharacterOverTheMaximum(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operand of another rank breaks only when its line is still over the maximum
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-079")]
    [DataRow("var x = aaaa && bbbb || cccc && dddd;", "var x = aaaa && bbbb\n                || cccc && dddd;", DisplayName = "Logical and inside or")]
    [DataRow("var x = aaaaaaaaaa && bbbbbbbbbbb || cccc;", "var x = aaaaaaaaaa\n                && bbbbbbbbbbb\n                || cccc;", DisplayName = "Logical and on a line that is still too long")]
    [DataRow("var x = aaaaa * bbbbb + ccccc / ddddd;", "var x = aaaaa * bbbbb\n                + ccccc / ddddd;", DisplayName = "Product inside a sum")]
    [DataRow("var x = aaaaaaaa == bbbbbbbb + cccccccc;", "var x = aaaaaaaa\n                == bbbbbbbb + cccccccc;", DisplayName = "Sum inside a comparison")]
    [DataRow("var x = aaaa == bbbbbbbbbb + cccccccccc;", "var x = aaaa\n                == bbbbbbbbbb\n                   + cccccccccc;", DisplayName = "Sum on the line of a comparison that is still too long")]
    [DataRow("var x = aaaaaaaa < bbbbbbbb << cccccccc;", "var x = aaaaaaaa\n                < bbbbbbbb << cccccccc;", DisplayName = "Shift inside a relational operator")]
    [DataRow("var x = aaaaa < bbbbb == ccccc < ddddd;", "var x = aaaaa < bbbbb\n                == ccccc < ddddd;", DisplayName = "Relational operator inside an equality")]
    [DataRow("var x = aaaaa & bbbbb | ccccc & ddddd;", "var x = aaaaa & bbbbb\n                | ccccc & ddddd;", DisplayName = "Bitwise and inside or")]
    [DataRow("var x = aaaaa ^ bbbbb | ccccc ^ ddddd;", "var x = aaaaa ^ bbbbb\n                | ccccc ^ ddddd;", DisplayName = "Exclusive or inside or")]
    [DataRow("var x = aaaaaaaa ?? bbbbbb + cccccc;", "var x = aaaaaaaa\n                    ?? bbbbbb + cccccc;", DisplayName = "Sum inside a null-coalescing operator")]
    public void OperandOfAnotherRankIsAChainOfItsOwn(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operand in parentheses breaks only when its line is still over the maximum
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-079")]
    [DataRow("var x = aaaaaaaa + (bbbbbb + cccccc);", "var x = aaaaaaaa\n                + (bbbbbb + cccccc);", DisplayName = "Same rank in parentheses on the right")]
    [DataRow("var x = (aaaaaa + bbbbbb) + cccccccc;", "var x = (aaaaaa + bbbbbb)\n                + cccccccc;", DisplayName = "Same rank in parentheses on the left")]
    [DataRow("var x = aaaa + (bbbbbbbbbb + cccccccccc);", "var x = aaaa\n                + (bbbbbbbbbb\n                   + cccccccccc);", DisplayName = "Parentheses on a line that is still too long")]
    [DataRow("var x = (aaaaaaaaaaaa + bbbbbbbbbbbb);", "var x = (aaaaaaaaaaaa\n                 + bbbbbbbbbbbb);", DisplayName = "Parentheses only")]
    public void OperandInParenthesesIsAChainOfItsOwn(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain breaks directly in a statement, in a statement's header, and behind an assignment
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-080")]
    [DataRow("return aaaaaaaaaaaaa + bbbbbbbbbbbbb;", "return aaaaaaaaaaaaa\n               + bbbbbbbbbbbbb;", DisplayName = "Return statement")]
    [DataRow("throw aaaaaaaaaaaaa ?? bbbbbbbbbbbbbb;", "throw aaaaaaaaaaaaa\n                  ?? bbbbbbbbbbbbbb;", DisplayName = "Throw statement")]
    [DataRow("if (aaaaaaaaaaaaa && bbbbbbbbbbbbbb)\n        {\n        }", "if (aaaaaaaaaaaaa\n            && bbbbbbbbbbbbbb)\n        {\n        }", DisplayName = "Condition of an if statement")]
    [DataRow("while (aaaaaaaaaaaaa && bbbbbbbbbbbb)\n        {\n        }", "while (aaaaaaaaaaaaa\n               && bbbbbbbbbbbb)\n        {\n        }", DisplayName = "Condition of a while statement")]
    [DataRow("try\n        {\n        }\n        catch (E) when (aaaaaaaa && bbbbbbbb)\n        {\n        }", "try\n        {\n        }\n        catch (E) when (aaaaaaaa\n                        && bbbbbbbb)\n        {\n        }", DisplayName = "Exception filter")]
    [DataRow("y[aaaa + bbbb] = cccccccc + dddddddd;", "y[aaaa + bbbb] = cccccccc\n                         + dddddddd;", DisplayName = "Behind an assignment with an operator on its left")]
    [DataRow("x += aaaaaaaaaaaaaa - bbbbbbbbbbbbbbb;", "x += aaaaaaaaaaaaaa\n             - bbbbbbbbbbbbbbb;", DisplayName = "Compound assignment")]
    public void OperatorChainBreaksDirectlyInAStatement(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain breaks inside another expression and in the clause of a query
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-080")]
    [DataRow("var x = !(aaaaaaaaaaa && bbbbbbbbbbb);", "var x = !(aaaaaaaaaaa\n                  && bbbbbbbbbbb);", DisplayName = "Operand of a negation")]
    [DataRow("var x = (aaaaaaaa + bbbbbbbb).Get(c);", "var x = (aaaaaaaa\n                 + bbbbbbbb).Get(c);", DisplayName = "Root of a chain in parentheses")]
    [DataRow("Run((a, b) => aaaaaaaaa && bbbbbbbbb);", "Run((a, b) => aaaaaaaaa\n                      && bbbbbbbbb);", DisplayName = "Body of a lambda")]
    [DataRow("var x = k switch\n                {\n                    1 => aaaaaaaa + bbbbbbbb,\n                    _ => c\n                };", "var x = k switch\n                {\n                    1 => aaaaaaaa\n                         + bbbbbbbb,\n                    _ => c\n                };", DisplayName = "Arm of a switch expression")]
    [DataRow("var q = from x in xs\n                orderby x.Aaaaaaaa + x.Bbbbbbb\n                select x;", "var q = from x in xs\n                orderby x.Aaaaaaaa\n                        + x.Bbbbbbb\n                select x;", DisplayName = "Only ordering of a clause")]
    [DataRow("var q = from x in xs\n                orderby x.Aaaaaaa + x.B, x.C\n                select x;", "var q = from x in xs\n                orderby x.Aaaaaaa + x.B,\n                        x.C\n                select x;", DisplayName = "One of two orderings")]
    public void OperatorChainBreaksInsideAnotherConstruct(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain breaks in the default value of a parameter, in a constructor initializer, and in a field's value
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [DataRow("void M(int aaaaaa = Bbbbbbbbbb + Cccccccc)\n    {\n    }", "void M(int aaaaaa = Bbbbbbbbbb\n                        + Cccccccc)\n    {\n    }", DisplayName = "Default value of a parameter")]
    [DataRow("C()\n        : base(aaaaaaaaaaaaa + bbbbbbbbbbbb)\n    {\n    }", "C()\n        : base(aaaaaaaaaaaaa\n               + bbbbbbbbbbbb)\n    {\n    }", DisplayName = "Constructor initializer")]
    [DataRow("int _x = Aaaaaaaaaaaaa * Bbbbbbbbbbbbb;", "int _x = Aaaaaaaaaaaaa\n             * Bbbbbbbbbbbbb;", DisplayName = "Field")]
    public void OperatorChainBreaksInAMember(string input, string expected)
    {
        AssertRuleResult(InClass(input), InClass(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain breaks in the value of an enum member
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [DataRow("enum E\n{\n    Aaaaaaa = Bbbbbbbbbbb | Ccccccccccccc\n}", "enum E\n{\n    Aaaaaaa = Bbbbbbbbbbb\n              | Ccccccccccccc\n}", DisplayName = "Value of an enum member")]
    public void OperatorChainInAnEnumMemberBreaks(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain in the argument of an attribute stays on its line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-084")]
    [DataRow("[Foo(Aaaaaaaaaaaaaaa | Bbbbbbbbbbbbbbbb)]\n    int _x;", "[Foo(Aaaaaaaaaaaaaaa | Bbbbbbbbbbbbbbbb)]\n    int _x;", DisplayName = "One argument")]
    public void OperatorInAnAttributeStays(string input, string expected)
    {
        AssertRuleResult(InClass(input), InClass(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a call in front of <c>is</c> or <c>as</c> breaks instead, and that such an operator is an operand of a chain
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [DataRow("var x = Get(aaaaaaa, bbbbbbb) is string;", "var x = Get(aaaaaaa,\n                    bbbbbbb) is string;", DisplayName = "Type test")]
    [DataRow("var x = Get(aaaaaaa, bbbbbbb) as string;", "var x = Get(aaaaaaa,\n                    bbbbbbb) as string;", DisplayName = "Conversion")]
    [DataRow("var x = aaaaaaaaaaaaaaaaa as Bbbbbbbbbbbb;", "var x = aaaaaaaaaaaaaaaaa as Bbbbbbbbbbbb;", DisplayName = "Conversion without a break point")]
    [DataRow("var x = aaaaaaaa is string && bbbbbbbb;", "var x = aaaaaaaa is string\n                && bbbbbbbb;", DisplayName = "Type test as an operand")]
    public void TypeTestAndConversionAreNoOperatorsOfAChain(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a call in front of a comparison with <c>null</c>, <c>true</c>, <c>false</c>, or a number breaks, and that the comparison
    /// stays behind it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-090")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) == null;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) == null;", DisplayName = "null")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) == true;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) == true;", DisplayName = "true")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) != false;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) != false;", DisplayName = "false")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) > 0;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) > 0;", DisplayName = "Zero")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) >= -1;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) >= -1;", DisplayName = "Negative number")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) < +1;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) < +1;", DisplayName = "Number with a plus sign")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) <= 0x1F;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) <= 0x1F;", DisplayName = "Hexadecimal number")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) == 1.5m;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) == 1.5m;", DisplayName = "Decimal number")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbb) != 1_0L;", "var x = Get(aaaaaaaa,\n                    bbbbbbb) != 1_0L;", DisplayName = "Number with separators and a suffix")]
    public void ComparisonWithALiteralOnTheRightStaysBehindItsLeftOperand(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a line whose left operand has no break point stays long, and that an operator chain in front of a comparison with a
    /// literal breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-090")]
    [DataRow("var x = aaaaaaaaaaaaaaaaaaaaaaaaaaaaa > 0;", "var x = aaaaaaaaaaaaaaaaaaaaaaaaaaaaa > 0;", DisplayName = "Left operand without a break point")]
    [DataRow("var x = aaaaaaaaaaa + bbbbbbbbbbbb == 0;", "var x = aaaaaaaaaaa\n                + bbbbbbbbbbbb == 0;", DisplayName = "Operator chain on the left")]
    public void ComparisonWithALiteralStaysBehindAnOperandWithoutACall(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a comparison breaks in front of its operator when its right operand is no literal of the list, or the literal is on its left
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-090")]
    [Requirement("FMT-BREAK-089")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == '.';", "var x = Get(aaaaaaaa, bbbbbb)\n                == '.';", DisplayName = "Character")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == \"a\";", "var x = Get(aaaaaaaa, bbbbbb)\n                == \"a\";", DisplayName = "String")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == default;", "var x = Get(aaaaaaaa, bbbbbb)\n                == default;", DisplayName = "default")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == string.Empty;", "var x = Get(aaaaaaaa, bbbbbb)\n                == string.Empty;", DisplayName = "Constant")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == null!;", "var x = Get(aaaaaaaa, bbbbbb)\n                == null!;", DisplayName = "null with a null-forgiving operator")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == (byte)0;", "var x = Get(aaaaaaaa, bbbbbb)\n                == (byte)0;", DisplayName = "Conversion of a number")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == (0);", "var x = Get(aaaaaaaa, bbbbbb)\n                == (0);", DisplayName = "Number in parentheses")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbb) == -ccc;", "var x = Get(aaaaaaaa, bbbbbb)\n                == -ccc;", DisplayName = "Negated name")]
    [DataRow("var x = null == Get(aaaaaaa, bbbbbb);", "var x = null\n                == Get(aaaaaaa, bbbbbb);", DisplayName = "null on the left")]
    [DataRow("var x = 0 < Get(aaaaaaa, bbbbbb);", "var x = 0\n                < Get(aaaaaaa, bbbbbb);", DisplayName = "Number on the left")]
    public void ComparisonWithAnotherRightOperandBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator with a number on its right breaks, before the code in front of it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbbb) - 1;", "var x = Get(aaaaaaaa, bbbbbbbb)\n                - 1;", DisplayName = "Subtraction")]
    [DataRow("var x = aaaaaaaaaaaaaaaaaa.Length - 1;", "var x = aaaaaaaaaaaaaaaaaa.Length\n                - 1;", DisplayName = "Length")]
    [DataRow("var x = Get(aaaaaaaa, bbbbbbbb) * 2;", "var x = Get(aaaaaaaa, bbbbbbbb)\n                * 2;", DisplayName = "Multiplication")]
    [DataRow("var x = Get(aaaaaaa, bbbbbbbb) ?? 0;", "var x = Get(aaaaaaa, bbbbbbbb)\n                    ?? 0;", DisplayName = "Null-coalescing operator")]
    [DataRow("var x = aaaaaaaaaaa + bbbbbbbbbb + 1;", "var x = aaaaaaaaaaa\n                + bbbbbbbbbb\n                + 1;", DisplayName = "Last of two operators")]
    [DataRow("var x = Get(aaaaaaaaaaaa, bbbbbbbbbbbb) - 1;", "var x = Get(aaaaaaaaaaaa,\n                    bbbbbbbbbbbb)\n                - 1;", DisplayName = "Call that is still too long")]
    public void OperatorWithANumberOnTheRightBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a comparison with a literal is one operand of the chain around it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-090")]
    [Requirement("FMT-BREAK-089")]
    [DataRow("var x = aaaaaaaa == null && bbbbbb > 0;", "var x = aaaaaaaa == null\n                && bbbbbb > 0;", DisplayName = "Operands of a logical operator")]
    [DataRow("var x = Get(aaaaaaa, bbbbbbbbb) == null && c;", "var x = Get(aaaaaaa,\n                    bbbbbbbbb) == null\n                && c;", DisplayName = "Call in front of a logical operator")]
    [DataRow("var x = aaaaaaaa == null == bbbbbbbbbb;", "var x = aaaaaaaa == null\n                == bbbbbbbbbb;", DisplayName = "Left operand of another comparison")]
    public void ComparisonWithALiteralInsideAnotherChain(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a conditional expression breaks before its condition and its branches, which break only when their line is still too long
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-091")]
    [Requirement("FMT-BREAK-079")]
    [DataRow("var x = aaaaaa && bbbbbb ? ccc : ddd;", "var x = aaaaaa && bbbbbb\n                    ? ccc\n                    : ddd;", DisplayName = "Condition with an operator")]
    [DataRow("var x = aaaaaaaaaaa && bbbbbbbbbbb ? c : d;", "var x = aaaaaaaaaaa\n                && bbbbbbbbbbb\n                    ? c\n                    : d;", DisplayName = "Condition that is still too long")]
    [DataRow("var x = a ? b : Get(ccccccc, dddddddd);", "var x = a\n                    ? b\n                    : Get(ccccccc,\n                          dddddddd);", DisplayName = "Branch that is still too long")]
    [DataRow("var x = aaaaaaaa + (b ? ccccc : dddddd);", "var x = aaaaaaaa\n                + (b ? ccccc : dddddd);", DisplayName = "Inside an operator")]
    [DataRow("var x = aaaaaa ? bbbbb ?? ccccc : ddd;", "var x = aaaaaa\n                    ? bbbbb ?? ccccc\n                    : ddd;", DisplayName = "Branch with a null-coalescing operator")]
    [DataRow("ref var x = ref a ? ref bbbbb : ref cccc;", "ref var x = ref a\n                            ? ref bbbbb\n                            : ref cccc;", DisplayName = "References")]
    [DataRow("return aaaaaaaaa ? bbbbbbbb : ccccccccc;", "return aaaaaaaaa\n                   ? bbbbbbbb\n                   : ccccccccc;", DisplayName = "Return statement")]
    public void ConditionalExpressionContainsItsParts(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a comment in front of an operator, a <c>?</c>, or a <c>:</c> stays on the line in front of the break
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-091")]
    [DataRow("var x = aaaaaaaaaaaa /* c */ + bbbbbbb;", "var x = aaaaaaaaaaaa /* c */\n                + bbbbbbb;", DisplayName = "In front of an operator")]
    [DataRow("var x = aaaaa /* c */ ? bbbbb : ccccc;", "var x = aaaaa /* c */\n                    ? bbbbb\n                    : ccccc;", DisplayName = "In front of a question mark")]
    [DataRow("var x = aaaaa ? bbbbb /* c */ : ccccc;", "var x = aaaaa\n                    ? bbbbb /* c */\n                    : ccccc;", DisplayName = "In front of a colon")]
    public void CommentInAGapOfAnOperatorStaysOnTheLineAboveIt(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain behind or around a multi-line string or a conditional group breaks in front of every operator
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-089")]
    [DataRow("var x = \"\"\"\n                a\n                \"\"\" + bbbbbbbbbbbbbbb + cccccccc;", "var x = \"\"\"\n                a\n                \"\"\"\n                + bbbbbbbbbbbbbbb\n                + cccccccc;", DisplayName = "Raw string literal in front of two operators")]
    [DataRow("var x = @\"a\nb\" + bbbbbbbbbbbbbbbbbbbb + cccccccccccccccc;", "var x = @\"a\nb\"\n                + bbbbbbbbbbbbbbbbbbbb\n                + cccccccccccccccc;", DisplayName = "Verbatim string in front of two operators")]
    [DataRow("var x = aaaaaaaa\n                + bbbbbbbb + ccccccccccccccc\n#if X\n                + dddd\n#endif\n                + eeee;", "var x = aaaaaaaa\n                + bbbbbbbb\n                + ccccccccccccccc\n#if X\n                + dddd\n#endif\n                + eeee;", DisplayName = "Disabled text between two operands")]
    public void OperandWithSeveralLinesInAChain(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a chain and a conditional expression in an interpolation stay on their line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-085")]
    [DataRow("var x = $\"{aaaaaaaaaaaa + bbbbbbbbbbbb}\";", "var x = $\"{aaaaaaaaaaaa + bbbbbbbbbbbb}\";", DisplayName = "Operator")]
    [DataRow("var x = $\"{(aaaaaaaa ? bbbbbbb : ccccc)}\";", "var x = $\"{(aaaaaaaa ? bbbbbbb : ccccc)}\";", DisplayName = "Conditional expression")]
    public void NothingInsideAnInterpolatedStringBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that 48 chains nested in parentheses on one line all break, each from the outside in, and that the wrap ends
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-077")]
    public void ChainsNestedInManyParenthesesAllBreak()
    {
        const int depth = 48;
        var input = $"var x = {new string('(', depth)}a{string.Concat(Enumerable.Repeat(" + b)", depth))};";
        var operators = Enumerable.Range(0, depth).Select(level => $"\n{new string(' ', 16 + depth - level)}+ b)");

        AssertRuleResult(InMethod(input),
                         InMethod($"var x = {new string('(', depth)}a{string.Concat(operators)};"),
                         maximumLineLength: MaximumLineLength);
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

    /// <summary>
    /// Puts a member into a class
    /// </summary>
    /// <param name="member">The member, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InClass(string member)
    {
        return $"class C\n{{\n    {member}\n}}";
    }

    /// <summary>
    /// Puts a declaration behind another one
    /// </summary>
    /// <param name="declaration">The declaration, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string AtTopLevel(string declaration)
    {
        return $"interface IFirst;\n\n{declaration}";
    }

    #endregion // Methods
}