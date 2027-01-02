using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the layout of tuple expressions and of the names behind a <c>var</c>: on one line when they can stand there, however
/// long it is, one element per line otherwise (FMT-BREAK-100)
/// </summary>
[TestClass]
public class TupleLayoutTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a long tuple stays on its line, and a wrapped tuple, deconstruction, and designation are joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleATupleAndADeconstructionStandOnOneLine()
    {
        // Arrange
        const string input = """
                             class Module
                             {
                                 public string Name { get; set; }

                                 public string Owner { get; set; }

                                 public string Repository { get; set; }

                                 public int Revision { get; set; }
                             }

                             class Access
                             {
                                 public (string, string, int) Load()
                                 {
                                     return default;
                                 }

                                 public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
                                 {
                                     return default;
                                 }

                                 public string Find(string name, string owner, int number)
                                 {
                                     return name;
                                 }
                             }

                             class C
                             {
                                 string _repository;
                                 string _owner;
                                 int _revision;

                                 object M(Access access, Module module, object item)
                                 {
                                     (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
                                     (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
                                     (_repository,
                                      _owner,
                                      _revision) = access.Load();

                                     (string repository,
                                      string owner,
                                      int revision) = access.Load();

                                     var (first,
                                          second,
                                          third) = access.Load();
                                     var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
                                     var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
                                     var other = (module.Repository,
                                                  access.Find(module.Name,
                                                              module.Owner,
                                                              1));

                                     return item is var (name,
                                                         number);
                                 }
                             }
                             """;
        const string expected = """
                                class Module
                                {
                                    public string Name { get; set; }

                                    public string Owner { get; set; }

                                    public string Repository { get; set; }

                                    public int Revision { get; set; }
                                }

                                class Access
                                {
                                    public (string, string, int) Load()
                                    {
                                        return default;
                                    }

                                    public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
                                    {
                                        return default;
                                    }

                                    public string Find(string name, string owner, int number)
                                    {
                                        return name;
                                    }
                                }

                                class C
                                {
                                    string _repository;
                                    string _owner;
                                    int _revision;

                                    object M(Access access, Module module, object item)
                                    {
                                        (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
                                        (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
                                        (_repository, _owner, _revision) = access.Load();

                                        (string repository, string owner, int revision) = access.Load();

                                        var (first, second, third) = access.Load();
                                        var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
                                        var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
                                        var other = (module.Repository, access.Find(module.Name, module.Owner, 1));

                                        return item is var (name, number);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a list, an array, and a conditional expression around a joined tuple stay on one line, a collection
    /// expression gets one element per line, and the tuple type of a local is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-063")]
    public void SpecExampleTheConstructsAroundAWrappedTuple()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int width, int height, bool isWide)
                                 {
                                     Register((width,
                                               height), isWide);
                                     (int, int)[] sizes = { (width,
                                                             height), (height, width) };
                                     (int, int)[] list = [(width,
                                                           height), (height, width)];
                                     var size = isWide ? (width,
                                                          height) : (height, width);
                                     (int Width,
                                      int Height) box = (width, height);
                                 }

                                 void Register((int, int) size, bool isWide)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int width, int height, bool isWide)
                                    {
                                        Register((width, height), isWide);

                                        (int, int)[] sizes = { (width, height), (height, width) };
                                        (int, int)[] list = [
                                                                (width, height),
                                                                (height, width)
                                                            ];
                                        var size = isWide ? (width, height) : (height, width);
                                        (int Width, int Height) box = (width, height);
                                    }

                                    void Register((int, int) size, bool isWide)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an initializer, a multi-line string, and a comment give every element of their tuple a line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-001")]
    public void SpecExampleATupleThatCannotStandOnOneLineGetsOneElementPerLine()
    {
        // Arrange
        const string input = """"
                             using System;

                             class Section
                             {
                                 public string Name { get; set; }

                                 public string Title { get; set; }
                             }

                             class C
                             {
                                 void M(dynamic access, dynamic module, int width, int height)
                                 {
                                     var entry = (new Section { Name = "configuration" }, width, height);
                                     var title = ("""
                                                  The title
                                                  """, width);
                                     var size = (width, // without the border
                                                 height, 1);
                                     var area = (width, Math.Max(width,
                                                                 height));
                                     var other = (new Section
                                                  {
                                                      Name = access.GetNameOf(module.Name, module.Owner, module.Id),
                                                      Title = access.GetTitleOf(module.Name,
                                                                                module.Owner)
                                                  }, Math.Max(width,
                                                              height));
                                 }
                             }
                             """";
        const string expected = """"
                                using System;

                                class Section
                                {
                                    public string Name { get; set; }

                                    public string Title { get; set; }
                                }

                                class C
                                {
                                    void M(dynamic access, dynamic module, int width, int height)
                                    {
                                        var entry = (new Section
                                                     {
                                                         Name = "configuration"
                                                     },
                                                     width,
                                                     height);
                                        var title = ("""
                                                     The title
                                                     """,
                                                     width);
                                        var size = (width, // without the border
                                                    height,
                                                    1);
                                        var area = (width, Math.Max(width, height));
                                        var other = (new Section
                                                     {
                                                         Name = access.GetNameOf(module.Name,
                                                                                 module.Owner,
                                                                                 module.Id),
                                                         Title = access.GetTitleOf(module.Name,
                                                                                   module.Owner)
                                                     },
                                                     Math.Max(width, height));
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: what stands behind the equals sign of a deconstruction keeps its wraps and breaks when it is too long
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    public void SpecExampleTheRightSideOfADeconstructionIsLaidOutAsAnywhereElse()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class Module
                             {
                                 public string Name { get; set; }

                                 public string Owner { get; set; }

                                 public int Number { get; set; }
                             }

                             class Access
                             {
                                 public (string, string) Find(string name, string owner, int number)
                                 {
                                     return default;
                                 }

                                 public List<(string, string)> FindAll(string name, string owner, int number)
                                 {
                                     return null;
                                 }
                             }

                             class C
                             {
                                 void M(Access access, Module module, Module parent, bool isParent)
                                 {
                                     string name;
                                     string owner;

                                     (name, owner) = access.Find(module.Name.Trim(), module.Owner.Trim(), module.Number);
                                     (name, owner) = isParent ? (parent.Name, parent.Owner) : (module.Name, module.Owner);
                                     (name, owner) = access.Find(module.Name,
                                                                 module.Owner,
                                                                 1);

                                     var (first, second) = access.Find(module.Name.Trim(), module.Owner, module.Number);

                                     foreach (var (key, value) in access.FindAll(module.Name, module.Owner, module.Number))
                                     {
                                         access.Find(name + owner, first + second + key + value, 1);
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class Module
                                {
                                    public string Name { get; set; }

                                    public string Owner { get; set; }

                                    public int Number { get; set; }
                                }

                                class Access
                                {
                                    public (string, string) Find(string name, string owner, int number)
                                    {
                                        return default;
                                    }

                                    public List<(string, string)> FindAll(string name, string owner, int number)
                                    {
                                        return null;
                                    }
                                }

                                class C
                                {
                                    void M(Access access, Module module, Module parent, bool isParent)
                                    {
                                        string name;
                                        string owner;

                                        (name, owner) = access.Find(module.Name.Trim(),
                                                                    module.Owner.Trim(),
                                                                    module.Number);
                                        (name, owner) = isParent
                                                            ? (parent.Name, parent.Owner)
                                                            : (module.Name, module.Owner);
                                        (name, owner) = access.Find(module.Name,
                                                                    module.Owner,
                                                                    1);

                                        var (first, second) = access.Find(module.Name.Trim(),
                                                                          module.Owner,
                                                                          module.Number);

                                        foreach (var (key, value) in access.FindAll(module.Name,
                                                                                    module.Owner,
                                                                                    module.Number))
                                        {
                                            access.Find(name + owner, first + second + key + value, 1);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that every line break between two tokens of a tuple is removed, a blank line included, wherever the tuple stands
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BLANK-019")]
    [DataRow("var x = (\n            a\n            ,\n            b\n            );", "var x = (a, b);", DisplayName = "Between any two tokens")]
    [DataRow("var x = (a,\n\n                 b\n\n                 );", "var x = (a, b);", DisplayName = "Blank lines")]
    [DataRow("var x = (A:\n                 a,\n                 B:\n                 b);", "var x = (A: a, B: b);", DisplayName = "Names of the elements")]
    [DataRow("var x = (a,\n                 (b,\n                  c));", "var x = (a, (b, c));", DisplayName = "Tuple in a tuple")]
    [DataRow("Get((a,\n             b));", "Get((a, b));", DisplayName = "Argument")]
    [DataRow("var x = (a,\n                 b) == c;", "var x = (a, b) == c;", DisplayName = "Operand")]
    public void AuthoredLineBreaksOfATupleAreJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that every line break between two tokens of a deconstruction or of the names behind a <c>var</c> is removed, a blank line
    /// included
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BLANK-019")]
    [DataRow("(a,\n         b) = (c,\n                  d);", "(a, b) = (c, d);", DisplayName = "Both sides of a deconstruction")]
    [DataRow("(int a,\n         int b) = c;", "(int a, int b) = c;", DisplayName = "Declared names")]
    [DataRow("var (a,\n             (b,\n              c)) = d;", "var (a, (b, c)) = d;", DisplayName = "Names behind var")]
    [DataRow("var (a,\n             b\n\n             ) = c;", "var (a, b) = c;", DisplayName = "Names behind var with a blank line")]
    [DataRow("foreach (var (a,\n                      b) in c)\n        {\n        }", "foreach (var (a, b) in c)\n        {\n        }", DisplayName = "Names of a foreach statement")]
    [DataRow("var x = a is var (b,\n                          c);", "var x = a is var (b, c);", DisplayName = "Names of a pattern")]
    public void AuthoredLineBreaksOfADeconstructionAreJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that every line break inside a list, a chain, an expression, or a pattern in an element of a tuple is removed
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-017")]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-041")]
    [Requirement("SHARED-CHAIN-005")]
    [DataRow("var x = (Get(a,\n                     b), c);", "var x = (Get(a, b), c);", DisplayName = "Argument list in an element")]
    [DataRow("var x = (a.B(c)\n                  .D()\n                  .E(), f);", "var x = (a.B(c).D().E(), f);", DisplayName = "Chain in an element")]
    [DataRow("var x = (a\n                 + b\n                 + c, d);", "var x = (a + b + c, d);", DisplayName = "Operator chain in an element")]
    [DataRow("var x = (a\n                     ? b\n                     : c, d);", "var x = (a ? b : c, d);", DisplayName = "Conditional expression in an element")]
    [DataRow("var x = (a is P\n                   {\n                       A: 1\n                   }, b);", "var x = (a is P { A: 1 }, b);", DisplayName = "Pattern in an element")]
    [DataRow("A x = (\n               [\n                   1,\n                   2\n               ], b);", "A x = ([1, 2], b);", DisplayName = "Collection expression in an element")]
    public void AuthoredLineBreaksInsideAnElementOfATupleAreJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a tuple, a tuple type, and the names behind a <c>var</c> do not break because of the length of their line, and are joined
    /// although the joined line is too long
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("var x = (aaaaaaaaaaaaa, bbbbbbbbbbbbbb);", "var x = (aaaaaaaaaaaaa, bbbbbbbbbbbbbb);", DisplayName = "Elements without a break point")]
    [DataRow("var (aaaaaaaaaaaaaa, bbbbbbbbbbbbb) = c;", "var (aaaaaaaaaaaaaa, bbbbbbbbbbbbb) = c;", DisplayName = "Names behind var")]
    [DataRow("(aaaaaaaaaaaaaa, bbbbbbbbbbbbbbbb) = c;", "(aaaaaaaaaaaaaa, bbbbbbbbbbbbbbbb) = c;", DisplayName = "Target of a deconstruction")]
    [DataRow("var x = (aaaaaaaaaaa, bbbbbbbbbb) switch\n                {\n                    _ => 1\n                };", "var x = (aaaaaaaaaaa, bbbbbbbbbb) switch\n                {\n                    _ => 1\n                };", DisplayName = "Tuple in front of switch")]
    [DataRow("var x = (aaaaaaaaaaaaa,\n                 bbbbbbbbbbbbbb);", "var x = (aaaaaaaaaaaaa, bbbbbbbbbbbbbb);", DisplayName = "Wrapped tuple whose joined line is too long")]
    [DataRow("(Aaaaaaaaaa,\n         Bbbbbbbbbbbbb) c = d;", "(Aaaaaaaaaa, Bbbbbbbbbbbbb) c = d;", DisplayName = "Wrapped tuple type whose joined line is too long")]
    public void TupleIsNotBrokenBecauseOfItsLength(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that nothing inside an element of a tuple breaks because of the length of its line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("var x = (Get(aaaaaaa, bbbbbbb), cccccc);", "var x = (Get(aaaaaaa, bbbbbbb), cccccc);", DisplayName = "Argument list in an element")]
    [DataRow("var x = (a.Bbbb(c).Dddd().Eeee(), ffff);", "var x = (a.Bbbb(c).Dddd().Eeee(), ffff);", DisplayName = "Chain in an element")]
    [DataRow("var x = (aaaaaaaaaaa + bbbbbbbbbbb, cc);", "var x = (aaaaaaaaaaa + bbbbbbbbbbb, cc);", DisplayName = "Operator chain in an element")]
    [DataRow("var x = (aaaaaa ? bbbbbbb : ccccccc, d);", "var x = (aaaaaa ? bbbbbbb : ccccccc, d);", DisplayName = "Conditional expression in an element")]
    [DataRow("var x = (a is 1111111 or 2222222, bbbb);", "var x = (a is 1111111 or 2222222, bbbb);", DisplayName = "Pattern in an element")]
    [DataRow("A x = ([aaaaaaaaaa, bbbbbbbbbbb], cccc);", "A x = ([aaaaaaaaaa, bbbbbbbbbbb], cccc);", DisplayName = "Collection expression in an element")]
    [DataRow("var x = (from y in ys orderby y.Abcde, y.Ghijk select y, 1);", "var x = (from y in ys\n                 orderby y.Abcde, y.Ghijk\n                 select y,\n                 1);", DisplayName = "Clause in an element")]
    public void NothingInsideATupleIsBrokenBecauseOfItsLength(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a construct around a tuple is a break point, as is one behind a deconstruction
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-079")]
    [DataRow("Get((aaaaaaaa, bbbbbbbb), ccccccccccc);", "Get((aaaaaaaa, bbbbbbbb),\n            ccccccccccc);", DisplayName = "Argument list")]
    [DataRow("var x = (aaaaa, bbbbb) == (ccccc, ddd);", "var x = (aaaaa, bbbbb)\n                == (ccccc, ddd);", DisplayName = "Operator")]
    [DataRow("(a, b) = Get(aaaaaaaaaaaa, bbbbbbbbbb);", "(a, b) = Get(aaaaaaaaaaaa,\n                     bbbbbbbbbb);", DisplayName = "Right side of a deconstruction")]
    [DataRow("var (a, b) = Get(c,\n                         d);", "var (a, b) = Get(c,\n                         d);", DisplayName = "Right side of a deconstruction the author wrapped")]
    [DataRow("foreach (var (a,\n                      b) in Get(aaa, bbb))\n        {\n        }", "foreach (var (a, b) in Get(aaa,\n                                   bbb))\n        {\n        }", DisplayName = "Collection of a foreach statement")]
    public void BreakPointAroundOrBehindATupleBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies the constructs that keep a line break in a tuple, whose elements then start lines of their own, and the line breaks inside an
    /// element that are still removed
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-012")]
    [Requirement("FMT-INDENT-034")]
    [DataRow("var x = (a, // c\n                 b, d);", "var x = (a, // c\n                 b,\n                 d);", DisplayName = "Comment behind a comma")]
    [DataRow("var x = (a, b // c\n                 + d, e);", "var x = (a,\n                 b // c\n                 + d,\n                 e);", DisplayName = "Comment behind an operand")]
    [DataRow("var x = (a,\n#if X\n                 b,\n#endif\n                 c, d);", "var x = (a,\n#if X\n                 b,\n#endif\n                 c,\n                 d);", DisplayName = "Disabled text")]
    [DataRow("var x = (@\"a\nb\", c, d);", "var x = (@\"a\nb\",\n                 c,\n                 d);", DisplayName = "Verbatim string")]
    [DataRow("var x = (() => { return 1; }, a, b);", "var x = (() =>\n                 {\n                     return 1;\n                 },\n                 a,\n                 b);", DisplayName = "Block of a lambda")]
    [DataRow("var x = (a switch { _ => 1 }, b, c);", "var x = (a switch\n                 {\n                     _ => 1\n                 },\n                 b,\n                 c);", DisplayName = "Switch expression")]
    [DataRow("var x = ((new A { B = 1 }, a), b);", "var x = ((new A\n                  {\n                      B = 1\n                  },\n                  a),\n                 b);", DisplayName = "Tuple in a tuple")]
    [DataRow("var x = (new A { B = 1 }, a\n                 + b, c);", "var x = (new A\n                 {\n                     B = 1\n                 },\n                 a + b,\n                 c);", DisplayName = "Line break in another element")]
    [DataRow("var (a, // c\n             b, d) = e;", "var (a, // c\n            b,\n            d) = e;", DisplayName = "Comment between the names behind var")]
    [DataRow("Get((new A { B = 1 }, a), b);", "Get((new A\n             {\n                 B = 1\n             },\n             a),\n            b);", DisplayName = "Argument list around such a tuple")]
    public void TupleThatCannotStandOnOneLineGetsOneElementPerLine(string input, string expected)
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