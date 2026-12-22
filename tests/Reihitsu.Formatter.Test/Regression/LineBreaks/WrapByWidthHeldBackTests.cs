using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the break points the wrap by width leaves on their line because a construct around or behind them on the
/// line is not wrapped by length yet, and for the constructs that hold nothing back (FMT-BREAK-086)
/// </summary>
[TestClass]
public class WrapByWidthHeldBackTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the short fixtures
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The parse options of C# 15, the version that introduces union declarations
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the specification example: a call inside an operator or a conditional expression stays, a list around an
    /// operator breaks, and so does a call behind an operator the author broke
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    public void SpecExampleACallInsideAnOperatorOrAConditionalStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic access, dynamic user, dynamic module, bool isShort)
                                 {
                                     if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
                                     {
                                         access.Clear();
                                     }

                                     var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);

                                     access.Register(module.Name, module.Priority + module.Offset, module.Owner, user);

                                     var isPermitted = user.IsAdministrator
                                                       || access.Permits(user, module.Owner, module.Priority, 1);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic access, dynamic user, dynamic module, bool isShort)
                                    {
                                        if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
                                        {
                                            access.Clear();
                                        }

                                        var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);

                                        access.Register(module.Name,
                                                        module.Priority + module.Offset,
                                                        module.Owner,
                                                        user);

                                        var isPermitted = user.IsAdministrator
                                                          || access.Permits(user,
                                                                            module.Owner,
                                                                            module.Priority,
                                                                            1);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a break point in front of an operator or an or pattern stays, one behind an
    /// operator breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    public void SpecExampleACallInFrontOfAnOperatorOrAPatternStays()
    {
        // Arrange
        const string input = """
                             using System;

                             enum ModuleKind
                             {
                                 None,
                                 Internal,
                                 Published
                             }

                             class C
                             {
                                 void M(dynamic registry, dynamic module, dynamic section, dynamic user)
                                 {
                                     Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);
                                     registry.Find(module, section).IsActive = module.IsActive && section.IsActive && user.IsActive;

                                     if (registry.GetKind(module, section) is ModuleKind.Published or ModuleKind.Internal)
                                     {
                                         registry.Clear();
                                     }

                                     registry[user.Index + 1] = registry.Load(module.Name, section.Name, user.Name, 1);
                                 }

                                 void Subscribe(Func<dynamic, dynamic, bool> handler)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                enum ModuleKind
                                {
                                    None,
                                    Internal,
                                    Published
                                }

                                class C
                                {
                                    void M(dynamic registry, dynamic module, dynamic section, dynamic user)
                                    {
                                        Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);
                                        registry.Find(module, section).IsActive = module.IsActive && section.IsActive && user.IsActive;

                                        if (registry.GetKind(module, section) is ModuleKind.Published or ModuleKind.Internal)
                                        {
                                            registry.Clear();
                                        }

                                        registry[user.Index + 1] = registry.Load(module.Name,
                                                                                 section.Name,
                                                                                 user.Name,
                                                                                 1);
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
    /// Verifies the specification example: a call in front of is or as breaks, one in front of a property pattern with two
    /// properties stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    public void SpecExampleACallInFrontOfIsOrAsBreaks()
    {
        // Arrange
        const string input = """
                             class Section
                             {
                                 public int Order { get; set; }

                                 public bool IsActive { get; set; }
                             }

                             class C
                             {
                                 void M(dynamic access, dynamic module, int value)
                                 {
                                     if (access.Find(module.Name, module.Owner, module.Priority, value) is not null)
                                     {
                                         access.Clear();
                                     }

                                     var isText = access.Find(module.Name, module.Owner, module.Priority) is string;
                                     var text = access.Find(module.Name, module.Owner, module.Priority, 1) as string;
                                     var isFirst = access.Find(module.Name, module.Owner) is Section { Order: 1 };
                                     var isOpen = access.Find(module, value) is Section { Order: 1, IsActive: true };
                                 }
                             }
                             """;
        const string expected = """
                                class Section
                                {
                                    public int Order { get; set; }

                                    public bool IsActive { get; set; }
                                }

                                class C
                                {
                                    void M(dynamic access, dynamic module, int value)
                                    {
                                        if (access.Find(module.Name,
                                                        module.Owner,
                                                        module.Priority,
                                                        value) is not null)
                                        {
                                            access.Clear();
                                        }

                                        var isText = access.Find(module.Name,
                                                                 module.Owner,
                                                                 module.Priority) is string;
                                        var text = access.Find(module.Name,
                                                               module.Owner,
                                                               module.Priority,
                                                               1) as string;
                                        var isFirst = access.Find(module.Name,
                                                                  module.Owner) is Section { Order: 1 };
                                        var isOpen = access.Find(module, value) is Section { Order: 1, IsActive: true };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that a break point inside each construct that is not wrapped by length yet stays on its line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    [DataRow("var v = Get(first, second) + third1;", "var v = Get(first, second) + third1;", DisplayName = "Arithmetic operator")]
    [DataRow("var v = Get(first, second) << third;", "var v = Get(first, second) << third;", DisplayName = "Shift operator")]
    [DataRow("var v = flags & Get(first, second);", "var v = flags & Get(first, second);", DisplayName = "Bitwise operator")]
    [DataRow("var v = ready && Get(first, second);", "var v = ready && Get(first, second);", DisplayName = "Logical operator")]
    [DataRow("var v = Get(first, second) == third;", "var v = Get(first, second) == third;", DisplayName = "Equality operator")]
    [DataRow("var v = Get(first, second) <= third;", "var v = Get(first, second) <= third;", DisplayName = "Relational operator")]
    [DataRow("var v = Get(first, second) ?? third;", "var v = Get(first, second) ?? third;", DisplayName = "Null-coalescing operator")]
    [DataRow("var v = ab ? Get(first, second) : c;", "var v = ab ? Get(first, second) : c;", DisplayName = "Conditional expression")]
    [DataRow("var v = a.Where(b).Select(c).Any() || d;", "var v = a.Where(b).Select(c).Any() || d;", DisplayName = "Chain inside an operator")]
    [DataRow("int[] v = { Get(first, second), 12 };", "int[] v = { Get(first, second), 12 };", DisplayName = "Array initializer")]
    [DataRow("var v = new[] { Get(first, second) };", "var v = new[] { Get(first, second) };", DisplayName = "Array initializer with one element")]
    [DataRow("int[] v = [Get(first, second), abc];", "int[] v = [Get(first, second), abc];", DisplayName = "Collection expression")]
    [DataRow("int[] v = [Get(first, secondary, t)];", "int[] v = [Get(first, secondary, t)];", DisplayName = "Collection expression with one element")]
    [DataRow("var v = (Get(first, second), third);", "var v = (Get(first, second), third);", DisplayName = "Tuple")]
    [DataRow("var v = new D\n                {\n                    { Get(ab, cd), value }\n                };", "var v = new D\n                {\n                    { Get(ab, cd), value }\n                };", DisplayName = "Complex element initializer")]
    [DataRow("var v = (from x in xs orderby x.A, x.B select x).Count() > 1;", "var v = (from x in xs orderby x.A, x.B select x).Count() > 1;", DisplayName = "Clause inside an operator")]
    public void BreakPointInsideAConstructStays(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a break point in front of each construct that is not wrapped by length yet stays on its line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    [DataRow("Set(first, second).V = abc + defgh;", "Set(first, second).V = abc + defgh;", DisplayName = "Arithmetic operator")]
    [DataRow("Set(first, second).V = abc >> defg;", "Set(first, second).V = abc >> defg;", DisplayName = "Shift operator")]
    [DataRow("Set(first, second).V = abc | defgh;", "Set(first, second).V = abc | defgh;", DisplayName = "Bitwise operator")]
    [DataRow("Set(first, second).V = abc || defg;", "Set(first, second).V = abc || defg;", DisplayName = "Logical operator")]
    [DataRow("Set(first, second).V = abc != defg;", "Set(first, second).V = abc != defg;", DisplayName = "Equality operator")]
    [DataRow("Set(first, second).V = abc > defgh;", "Set(first, second).V = abc > defgh;", DisplayName = "Relational operator")]
    [DataRow("Set(first, second).V = abc ?? defg;", "Set(first, second).V = abc ?? defg;", DisplayName = "Null-coalescing operator")]
    [DataRow("Set(first, second).V = ab ? cd : e;", "Set(first, second).V = ab ? cd : e;", DisplayName = "Conditional expression")]
    [DataRow("Set(first, second).V = x is 1 or 2;", "Set(first, second).V = x is 1 or 2;", DisplayName = "Pattern with or")]
    [DataRow("Set(first, sec).V = x is > 1 and < 9;", "Set(first, sec).V = x is > 1 and < 9;", DisplayName = "Pattern with and")]
    [DataRow("Set(first, sec).V = new[] { 1, 2 };", "Set(first, sec).V = new[] { 1, 2 };", DisplayName = "Array initializer")]
    [DataRow("Set(first, second).V = [abc, defg];", "Set(first, second).V = [abc, defg];", DisplayName = "Collection expression")]
    [DataRow("Set(first, secondary).V = [abcdef];", "Set(first, secondary).V = [abcdef];", DisplayName = "Collection expression with one element")]
    [DataRow("Set(first, second).V = (abc, defg);", "Set(first, second).V = (abc, defg);", DisplayName = "Tuple")]
    [DataRow("Set(ab, cd).V = x is { A: 1, B: 2 };", "Set(ab, cd).V = x is { A: 1, B: 2 };", DisplayName = "Property pattern with two properties")]
    [DataRow("names.Where(ab).Select(cd).V = e + f;", "names.Where(ab).Select(cd).V = e + f;", DisplayName = "Chain in front of an operator")]
    [DataRow("var q = from x in xs orderby x.A, x.B select x.C + 1;", "var q = from x in xs orderby x.A, x.B select x.C + 1;", DisplayName = "Clause in front of an operator")]
    public void BreakPointInFrontOfAConstructStays(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a break point breaks in front of every construct that is not in the list, in front of one without a gap
    /// to break, and in front of one the wrap never breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    [DataRow("Set(first, secondary).Value = [];", "Set(first,\n            secondary).Value = [];", DisplayName = "Empty collection expression")]
    [DataRow("Set(first, secs).V = new int[] { };", "Set(first,\n            secs).V = new int[] { };", DisplayName = "Empty array initializer")]
    [DataRow("Set(first, second).V = x is string;", "Set(first,\n            second).V = x is string;", DisplayName = "Type test")]
    [DataRow("Set(first, second).V = x is [1, 2];", "Set(first,\n            second).V = x is [1, 2];", DisplayName = "List pattern")]
    [DataRow("Set(first, second).V = x is (1, 2);", "Set(first,\n            second).V = x is (1, 2);", DisplayName = "Positional pattern")]
    [DataRow("Set(first, sec).V = x is { A: 123 };", "Set(first,\n            sec).V = x is { A: 123 };", DisplayName = "Property pattern with one property")]
    [DataRow("Set(first, second).V = ab ??= cdef;", "Set(first,\n            second).V = ab ??= cdef;", DisplayName = "Null-coalescing assignment")]
    [DataRow("Set(first, second).V = $\"{a + b}\";", "Set(first,\n            second).V = $\"{a + b}\";", DisplayName = "Operator inside an interpolated string")]
    [DataRow("Set(ab, cd).V = ([A(1 + 2)] x) => x;", "Set(ab,\n            cd).V = ([A(1 + 2)] x) => x;", DisplayName = "Operator inside an attribute")]
    [DataRow("Set(first, second).V = abcdefghijk\n                               && lmn;", "Set(first,\n            second).V = abcdefghijk\n                        && lmn;", DisplayName = "Operator the author broke")]
    public void ConstructThatHoldsNothingBack(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a construct inside a later break point holds the one in front of it back only while it stands on the
    /// same line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Find(a, b).Value = Load(x, y + zzzz);", "Find(a, b).Value = Load(x,\n                                y + zzzz);", DisplayName = "Breaking the last list is enough")]
    [DataRow("Find(ab, cdefghi).Value = Loader(x, yz + z);", "Find(ab,\n             cdefghi).Value = Loader(x,\n                                     yz + z);", DisplayName = "Operator on a later line")]
    [DataRow("Find(ab, cd).Value = Load(x + yz, zz);", "Find(ab, cd).Value = Load(x + yz,\n                                  zz);", DisplayName = "Operator left on the line")]
    [DataRow("var v = a.Where(b && c).Select(d => e);", "var v = a.Where(b && c)\n                 .Select(d => e);", DisplayName = "Operator inside the chain")]
    [DataRow("for (var i = First(ab, cd); i < 10; i = Next(ab, cd))\n        {\n        }", "for (var i = First(ab, cd); i < 10; i = Next(ab,\n                                                     cd))\n        {\n        }", DisplayName = "Condition of a for header")]
    public void ConditionIsCheckedOnTheLineAsItStands(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the case types of a union stay in front of two base types and break in front of one, whose base list
    /// stays behind the closing parenthesis
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-086")]
    [Requirement("FMT-BREAK-087")]
    [DataRow("union Payment(int, string, lng) : IA, IB;", "union Payment(int, string, lng) : IA, IB;", DisplayName = "Two base types")]
    [DataRow("union Payment(int, string, longers) : IA;", "union Payment(int,\n              string,\n              longers) : IA;", DisplayName = "One base type")]
    public void BaseListOfAUnionHoldsItsCaseTypesBack(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected), _cSharp15, maximumLineLength: MaximumLineLength);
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
    /// Gives a declaration of the top level as the document, behind another declaration: a declaration on one line alone holds
    /// no line break, so the formatter could not detect the line ending of the document in it (FMT-PIPE-007)
    /// </summary>
    /// <param name="declaration">The declaration</param>
    /// <returns>The document</returns>
    private static string AtTopLevel(string declaration)
    {
        return $"interface IFirst;\n\n{declaration}";
    }

    #endregion // Methods
}