using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the wrap of collection expressions, element initializers, array initializers, base lists, and tuple types on a line over
/// the maximum line length (FMT-BREAK-093 to FMT-BREAK-097)
/// </summary>
[TestClass]
public class WrapByWidthListTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a collection expression, the three delimited patterns, and an element initializer get one element
    /// per line, and a collection expression inside a list stays when its line fits
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-080")]
    public void SpecExampleACollectionExpressionAndAPatternGetOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class Section
                             {
                                 public string Name { get; set; }

                                 public int Order { get; set; }

                                 public bool IsActive { get; set; }

                                 public void Deconstruct(out string name, out int order)
                                 {
                                     name = Name;
                                     order = Order;
                                 }
                             }

                             class C
                             {
                                 void M(dynamic access, dynamic module, object item, string[] names)
                                 {
                                     string[] keys = ["configuration", "repository", "permission", "owner", .. names];
                                     var isOpen = access.Find(module, item) is Section { Order: 1, IsActive: true };
                                     var isKnown = names is ["configuration", "repository", "permission", "owner", ..];
                                     var isFirst = item is Section("the name of the section shown first", 1000000);
                                     var labels = new Dictionary<string, string>
                                                  {
                                                      { "configuration", "the settings that are read at the start" },
                                                      { "repository", "the list of modules" }
                                                  };

                                     Register("the module", ["configuration", "repository", "permission"], names);
                                 }

                                 void Register(string name, string[] keys, string[] names)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class Section
                                {
                                    public string Name { get; set; }

                                    public int Order { get; set; }

                                    public bool IsActive { get; set; }

                                    public void Deconstruct(out string name, out int order)
                                    {
                                        name = Name;
                                        order = Order;
                                    }
                                }

                                class C
                                {
                                    void M(dynamic access, dynamic module, object item, string[] names)
                                    {
                                        string[] keys = [
                                                            "configuration",
                                                            "repository",
                                                            "permission",
                                                            "owner",
                                                            .. names
                                                        ];
                                        var isOpen = access.Find(module, item) is Section
                                                                               {
                                                                                   Order: 1,
                                                                                   IsActive: true
                                                                               };
                                        var isKnown = names is [
                                                                   "configuration",
                                                                   "repository",
                                                                   "permission",
                                                                   "owner",
                                                                   ..
                                                               ];
                                        var isFirst = item is Section(
                                                                         "the name of the section shown first",
                                                                         1000000
                                                                     );
                                        var labels = new Dictionary<string, string>
                                                     {
                                                         {
                                                             "configuration",
                                                             "the settings that are read at the start"
                                                         },
                                                         { "repository", "the list of modules" }
                                                     };

                                        Register("the module",
                                                 ["configuration", "repository", "permission"],
                                                 names);
                                    }

                                    void Register(string name, string[] keys, string[] names)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a construct with one element breaks only where a break point inside the element breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-094")]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleAConstructWithASingleElementStays()
    {
        // Arrange
        const string input = """
                             class Section
                             {
                                 public string Name { get; set; }

                                 public int Order { get; set; }
                             }

                             class C
                             {
                                 void M(dynamic access, dynamic module, object item, int value)
                                 {
                                     string[] names = ["the name of the configuration that is read when the tool starts"];
                                     string[] titles = { "the name of the configuration that is read when the tool starts" };
                                     string[] keys = [access.GetNameOfConfiguration(module.Name, module.Owner, value)];
                                     var isDefault = item is Section { Name: "the name of the configuration that is read" };
                                     var isKnown = item is Section { Order: 1000000 or 2000000 or 3000000 or 4000000 };
                                     var isFirst = access.Find(module.Name, module.Owner, 1) is Section { Order: 1 };
                                 }
                             }
                             """;
        const string expected = """
                                class Section
                                {
                                    public string Name { get; set; }

                                    public int Order { get; set; }
                                }

                                class C
                                {
                                    void M(dynamic access, dynamic module, object item, int value)
                                    {
                                        string[] names = ["the name of the configuration that is read when the tool starts"];
                                        string[] titles = { "the name of the configuration that is read when the tool starts" };
                                        string[] keys = [
                                                            access.GetNameOfConfiguration(module.Name,
                                                                                          module.Owner,
                                                                                          value)
                                                        ];
                                        var isDefault = item is Section { Name: "the name of the configuration that is read" };
                                        var isKnown = item is Section
                                                           {
                                                               Order: 1000000
                                                                      or 2000000
                                                                      or 3000000
                                                                      or 4000000
                                                           };
                                        var isFirst = access.Find(module.Name,
                                                                  module.Owner,
                                                                  1) is Section { Order: 1 };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: one row over the maximum gives up the rows of the array, and rows that fit stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-095")]
    [Requirement("FMT-BREAK-021")]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-PIPE-014")]
    public void SpecExampleAnArrayInitializerThatIsTooLongGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     string[] names = { "configuration", "repository", "permission", "owner", "user" };
                                     var keys = new[] { "configuration", "repository", "permission", "owner", "user" };
                                     int[] codes = {
                                                       100, 200, 300,
                                                       400000001, 400000002, 400000003, 400000004, 400000005, 6, 7
                                                   };
                                     int[] rows = {
                                                      100, 200, 300,
                                                      400, 500, 600
                                                  };
                                     int[,] table = { { 400000001, 400000002, 400000003 }, { 400000004, 400000005, 6 } };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        string[] names = {
                                                             "configuration",
                                                             "repository",
                                                             "permission",
                                                             "owner",
                                                             "user"
                                                         };
                                        var keys = new[]
                                                   {
                                                       "configuration",
                                                       "repository",
                                                       "permission",
                                                       "owner",
                                                       "user"
                                                   };
                                        int[] codes = {
                                                          100,
                                                          200,
                                                          300,
                                                          400000001,
                                                          400000002,
                                                          400000003,
                                                          400000004,
                                                          400000005,
                                                          6,
                                                          7
                                                      };
                                        int[] rows = {
                                                         100, 200, 300,
                                                         400, 500, 600
                                                     };
                                        int[,] table = {
                                                           { 400000001, 400000002, 400000003 },
                                                           { 400000004, 400000005, 6 }
                                                       };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: every base type gets its line, and a base list behind a broken parameter list stays when it fits
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-096")]
    [Requirement("FMT-BREAK-087")]
    public void SpecExampleABaseListBreaksBetweenItsBaseTypes()
    {
        // Arrange
        const string input = """
                             interface IOrderRepository;

                             interface IOrderService;

                             interface IOrderCache;

                             interface IOrderLog;

                             class Service(IOrderRepository orders)
                             {
                                 object _orders = orders;
                             }

                             class CachedOrderService() : Service(null), IOrderRepository, IOrderService, IOrderCache;

                             interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

                             interface IOrderStorage : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

                             class LoggedOrderService(IOrderRepository orders, int size) : Service(orders), IOrderLog, IOrderCache
                             {
                                 int _size = size;
                             }
                             """;
        const string expected = """
                                interface IOrderRepository;

                                interface IOrderService;

                                interface IOrderCache;

                                interface IOrderLog;

                                class Service(IOrderRepository orders)
                                {
                                    object _orders = orders;
                                }

                                class CachedOrderService() : Service(null),
                                                             IOrderRepository,
                                                             IOrderService,
                                                             IOrderCache;

                                interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

                                interface IOrderStorage : IOrderRepository,
                                                          IOrderService,
                                                          IOrderCache,
                                                          IOrderLog;

                                class LoggedOrderService(IOrderRepository orders,
                                                         int size)
                                    : Service(orders), IOrderLog, IOrderCache
                                {
                                    int _size = size;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a tuple type is not broken, the author's line break in one is joined, and the parameter list behind one breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-097")]
    public void SpecExampleATupleTypeIsNotBroken()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic access)
                                 {
                                     (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
                                     (string Repository,
                                      string Owner) other = access.LoadLatestEntry(2);
                                 }

                                 (string Repository, string Owner, int Revision) Find(dynamic access, int number)
                                 {
                                     return default;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic access)
                                    {
                                        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
                                        (string Repository, string Owner) other = access.LoadLatestEntry(2);
                                    }

                                    (string Repository, string Owner, int Revision) Find(dynamic access,
                                                                                         int number)
                                    {
                                        return default;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies both sides of the limit for a collection expression with several elements, a spread element and a nested collection expression
    /// included
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-022")]
    [DataRow("int[] x = [aaaaaaaaa, bbbbbbbb];", "int[] x = [aaaaaaaaa, bbbbbbbb];", DisplayName = "40 characters")]
    [DataRow("int[] x = [aaaaaaaaa, bbbbbbbbb];", "int[] x = [\n                      aaaaaaaaa,\n                      bbbbbbbbb\n                  ];", DisplayName = "41 characters")]
    [DataRow("int[] x = [aaaaaaa, bbbbbbb, ccccccc];", "int[] x = [\n                      aaaaaaa,\n                      bbbbbbb,\n                      ccccccc\n                  ];", DisplayName = "Three elements")]
    [DataRow("int[] x = [aaaaaaaaa, bbbbbbbbb,];", "int[] x = [\n                      aaaaaaaaa,\n                      bbbbbbbbb,\n                  ];", DisplayName = "Comma behind the last element")]
    [DataRow("int[] x = [aaaaaaaaa, .. bbbbbbbb];", "int[] x = [\n                      aaaaaaaaa,\n                      .. bbbbbbbb\n                  ];", DisplayName = "Spread element")]
    [DataRow("int[][] x = [[aaaaa, bbbbb], [cccccc]];", "int[][] x = [\n                        [aaaaa, bbbbb],\n                        [cccccc]\n                    ];", DisplayName = "Collection expression as an element")]
    [DataRow("int[][] x = [[aaaaaaaa, bbbbbbbb], [c]];", "int[][] x = [\n                        [\n                            aaaaaaaa,\n                            bbbbbbbb\n                        ],\n                        [c]\n                    ];", DisplayName = "Collection expression as an element that is still too long")]
    public void CollectionExpressionBreaksBetweenItsElements(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a collection expression with one element or none stays on its line, a comma behind the element included
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-022")]
    [DataRow("int[] x = [aaaaaaaaaaaaaaaaaaaaaaaaaa];", "int[] x = [aaaaaaaaaaaaaaaaaaaaaaaaaa];", DisplayName = "One element")]
    [DataRow("int[] x = [aaaaaaaaaaaaaaaaaaaaaaaaa,];", "int[] x = [aaaaaaaaaaaaaaaaaaaaaaaaa,];", DisplayName = "One element and a comma")]
    [DataRow("int[] x = [.. aaaaaaaaaaaaaaaaaaaaaaa];", "int[] x = [.. aaaaaaaaaaaaaaaaaaaaaaa];", DisplayName = "One spread element")]
    [DataRow("Aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa x = [];", "Aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa x = [];", DisplayName = "No element")]
    public void CollectionExpressionWithoutASecondElementIsNotBroken(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies where a comment in a gap the wrap breaks stands
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("int[] x = [aaaaaaa /* c */, bbbbbbbb];", "int[] x = [\n                      aaaaaaa /* c */,\n                      bbbbbbbb\n                  ];", DisplayName = "In front of a comma")]
    [DataRow("int[] x = [aaaaaaa, /* c */ bbbbbbbb];", "int[] x = [\n                      aaaaaaa, /* c */\n                      bbbbbbbb\n                  ];", DisplayName = "Behind a comma")]
    [DataRow("int[] x = [aaaaaaa, bbbbbbbb /* c */];", "int[] x = [\n                      aaaaaaa,\n                      bbbbbbbb /* c */\n                  ];", DisplayName = "In front of the closing bracket")]
    public void CommentInAGapOfACollectionStaysInFrontOfTheBreak(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an element initializer with two elements breaks, and that one that fits and one with a single element stay
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    [Requirement("FMT-BREAK-094")]
    [DataRow("var x = new D\n                {\n                    { aaaaaaa, bbbbbbbb },\n                    { a, b }\n                };", "var x = new D\n                {\n                    {\n                        aaaaaaa,\n                        bbbbbbbb\n                    },\n                    { a, b }\n                };", DisplayName = "Two elements")]
    [DataRow("var x = new D\n                {\n                    { aaaaaaaaaaaaaaaaaaaa }\n                };", "var x = new D\n                {\n                    { aaaaaaaaaaaaaaaaaaaa }\n                };", DisplayName = "One element")]
    public void ElementInitializerBreaksBetweenItsElements(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies both sides of the limit, the constructs that hold an array initializer, and its rows
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-095")]
    [Requirement("FMT-BREAK-046")]
    [DataRow("int[] x = { aaaaaaaa, bbbbbbb };", "int[] x = { aaaaaaaa, bbbbbbb };", DisplayName = "40 characters")]
    [DataRow("int[] x = { aaaaaaaa, bbbbbbbb };", "int[] x = {\n                      aaaaaaaa,\n                      bbbbbbbb\n                  };", DisplayName = "41 characters")]
    [DataRow("int[] x = { aaaaaaaa, bbbbbbbb, };", "int[] x = {\n                      aaaaaaaa,\n                      bbbbbbbb\n                  };", DisplayName = "Comma behind the last element")]
    [DataRow("var x = new int[] { aaaaaaa, bbbbbb };", "var x = new int[]\n                {\n                    aaaaaaa,\n                    bbbbbb\n                };", DisplayName = "Array creation")]
    [DataRow("int[] x = { aaaaaaaaaaaaaaaaaaaaaaaa };", "int[] x = { aaaaaaaaaaaaaaaaaaaaaaaa };", DisplayName = "One element")]
    [DataRow("int[,] x = { { 1111, 22 }, { 3333, 4 } };", "int[,] x = {\n                       { 1111, 22 },\n                       { 3333, 4 }\n                   };", DisplayName = "Rows of a table that fit")]
    [DataRow("int[,] x = { { 111111, 222222 }, { 3, 4 } };", "int[,] x = {\n                       {\n                           111111,\n                           222222\n                       },\n                       { 3, 4 }\n                   };", DisplayName = "Row of a table that is still too long")]
    [DataRow("var x = new[] { new[] { 1, 2 }, new[] { 3 } };", "var x = new[]\n                {\n                    new[] { 1, 2 },\n                    new[] { 3 }\n                };", DisplayName = "Arrays as elements")]
    public void ArrayInitializerBreaksBetweenItsElements(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a row the author wrote over several lines keeps the line breaks between its elements when the initializer around it
    /// breaks and every line of the row fits, and gets one element per line when one of its lines is still too long
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-095")]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-046")]
    [DataRow("int[,] x = { { 1, 2, 3 }, { 4, 5, 6 }, { 7,\n            888888, 99999 } };", "int[,] x = {\n                       { 1, 2, 3 },\n                       { 4, 5, 6 },\n                       {\n                           7,\n                           888888, 99999\n                       }\n                   };", DisplayName = "Last row, its longest line has 40 characters")]
    [DataRow("int[,] x = { { 1, 2, 3 }, { 4, 5, 6 }, { 7,\n            888888, 999999 } };", "int[,] x = {\n                       { 1, 2, 3 },\n                       { 4, 5, 6 },\n                       {\n                           7,\n                           888888,\n                           999999\n                       }\n                   };", DisplayName = "Last row, its longest line has 41 characters")]
    [DataRow("int[,] x = { { 7,\n            8, 9 }, { 1, 2, 3 }, { 4, 5, 6 } };", "int[,] x = {\n                       {\n                           7,\n                           8, 9\n                       },\n                       { 1, 2, 3 },\n                       { 4, 5, 6 }\n                   };", DisplayName = "First row")]
    [DataRow("int[,] x = { { 1, 2, 3 }, { 4, 5, 6 }, { 7,\n            8, 9 }, { 1, 2, 3 }, { 4, 5, 6 } };", "int[,] x = {\n                       { 1, 2, 3 },\n                       { 4, 5, 6 },\n                       {\n                           7,\n                           8, 9\n                       },\n                       { 1, 2, 3 },\n                       { 4, 5, 6 }\n                   };", DisplayName = "Row between other rows")]
    public void ArrayRowOverSeveralLinesKeepsItsLineBreaksWhileItsLinesFit(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies both sides of the limit and the declarations that hold a base list
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-096")]
    [DataRow("interface IX : IAaaaaaaaa, IBbbbbbbbbbb;", "interface IX : IAaaaaaaaa, IBbbbbbbbbbb;", DisplayName = "40 characters")]
    [DataRow("interface IX : IAaaaaaaaa, IBbbbbbbbbbbb;", "interface IX : IAaaaaaaaa,\n               IBbbbbbbbbbbb;", DisplayName = "41 characters")]
    [DataRow("struct Sssss : IAaaaaaa, IBbbbbbb, ICccccc;", "struct Sssss : IAaaaaaa,\n               IBbbbbbb,\n               ICccccc;", DisplayName = "Three base types of a struct")]
    [DataRow("record Rrrrr : Aaaaaaaa, IBbbbbbb, ICccccc;", "record Rrrrr : Aaaaaaaa,\n               IBbbbbbb,\n               ICccccc;", DisplayName = "Record without parameters")]
    [DataRow("interface IX : IAaaaaaaaaaaaaaaaaaaaaaaaaa;", "interface IX : IAaaaaaaaaaaaaaaaaaaaaaaaaa;", DisplayName = "One base type")]
    [DataRow("class C<T> : IAaaaaaaaaa, IBbbbbbbbbbbbbb where T : IFirstOne, new();", "class C<T> : IAaaaaaaaaa,\n             IBbbbbbbbbbbbbb\n    where T : IFirstOne, new();", DisplayName = "Constraint behind the base list")]
    [DataRow("class C<T> : IAaaaaaaaaa, IBbbbbbbbbbbbb where T : IFirstOne, new();", "class C<T> : IAaaaaaaaaa, IBbbbbbbbbbbbb\n    where T : IFirstOne, new();", DisplayName = "Constraint behind a base list that fits on its line")]
    public void BaseListBreaksBetweenItsBaseTypes(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the parameter list of a primary constructor breaks before the base list, which breaks on the line it then gets only when
    /// that line is still too long, and that a parameter list with one parameter leaves the break to the base list
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-096")]
    [Requirement("FMT-BREAK-081")]
    [Requirement("FMT-BREAK-087")]
    [DataRow("class C(int aaa, int bbb) : B(aaa), IA, IB;", "class C(int aaa,\n        int bbb)\n    : B(aaa), IA, IB;", DisplayName = "Base list that fits on its line")]
    [DataRow("class C(int aaa, int bbb) : B(aaa), IAaaaaaaaaaa, IBbbbbbbbbbb;", "class C(int aaa,\n        int bbb)\n    : B(aaa),\n      IAaaaaaaaaaa,\n      IBbbbbbbbbbb;", DisplayName = "Base list that is still too long")]
    [DataRow("class C(int aaaaaa) : B(aaaaaa), IA, IBbb;", "class C(int aaaaaa) : B(aaaaaa),\n                      IA,\n                      IBbb;", DisplayName = "One parameter")]
    [DataRow("record R(int Aaa, int Bbb) : B(Aaa), IA, IB;", "record R(int Aaa,\n         int Bbb)\n    : B(Aaa), IA, IB;", DisplayName = "Record with two parameters")]
    public void BaseListBehindAParameterListBreaksAfterIt(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a tuple type stays on its line while a break point behind it breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-097")]
    [DataRow("(int Aaaaaaaa, int Bbbbbbbb) x = cccccc;", "(int Aaaaaaaa, int Bbbbbbbb) x = cccccc;", DisplayName = "Declaration without a break point")]
    [DataRow("(int A, int B) x = cccccccc ?? dddddddd;", "(int A, int B) x = cccccccc\n                               ?? dddddddd;", DisplayName = "Operator behind the type")]
    public void TupleTypeIsNoBreakPoint(string input, string expected)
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