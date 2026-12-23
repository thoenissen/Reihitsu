using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the constructs an author broke in part, one of whose lines is over the maximum line length, a line between braces
/// included (FMT-BREAK-077)
/// </summary>
[TestClass]
public class WrapByWidthPartlyBrokenConstructTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a chain, a base list, and an array with a line over the maximum are broken fully, although that
    /// line holds no gap between two elements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-095")]
    [Requirement("FMT-BREAK-096")]
    public void SpecExampleAConstructBrokenInPartIsBrokenFully()
    {
        // Arrange
        const string input = """
                             interface IOrderRepository;

                             interface IOrderService;

                             interface IStorage<TFirst, TSecond, TThird>;

                             class OrderStorage : IOrderRepository, IOrderService,
                                                  IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

                             class C
                             {
                                 void M(dynamic access, dynamic module)
                                 {
                                     object[] values = {
                                                           1, 2, 3,
                                                           access.GetNameOf(module.Name, module.Owner, module.Priority),
                                                           4, 5, 6
                                                       };
                                     string[] names = {
                                                          "one", "two", "three",
                                                          "the name of the configuration that is read at the start",
                                                          "four", "five", "six"
                                                      };
                                     var size = module.Width + module.Height
                                                + access.GetSizeOf(module.Name, module.Owner, module.Priority, 1);
                                     var margin = module.Left + module.Right
                                                  + module.Border;
                                 }
                             }
                             """;
        const string expected = """
                                interface IOrderRepository;

                                interface IOrderService;

                                interface IStorage<TFirst, TSecond, TThird>;

                                class OrderStorage : IOrderRepository,
                                                     IOrderService,
                                                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

                                class C
                                {
                                    void M(dynamic access, dynamic module)
                                    {
                                        object[] values = {
                                                              1,
                                                              2,
                                                              3,
                                                              access.GetNameOf(module.Name,
                                                                               module.Owner,
                                                                               module.Priority),
                                                              4,
                                                              5,
                                                              6
                                                          };
                                        string[] names = {
                                                             "one",
                                                             "two",
                                                             "three",
                                                             "the name of the configuration that is read at the start",
                                                             "four",
                                                             "five",
                                                             "six"
                                                         };
                                        var size = module.Width
                                                   + module.Height
                                                   + access.GetSizeOf(module.Name,
                                                                      module.Owner,
                                                                      module.Priority,
                                                                      1);
                                        var margin = module.Left + module.Right
                                                     + module.Border;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a line between the braces of a lambda and of an object initializer that is over the maximum breaks
    /// the construct around it first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-079")]
    public void SpecExampleALineBetweenBracesCountsForTheConstructAroundIt()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class Section
                             {
                                 public string Name { get; set; }
                             }

                             class C
                             {
                                 void M(dynamic access, Section module, int width, List<int> names)
                                 {
                                     var total = width + names.Count + names.Sum(name =>
                                                                                 {
                                                                                     return access.GetSizeOf(name, module, 1);
                                                                                 });
                                     var sum = width + names.Count + names.Sum(name =>
                                                                               {
                                                                                   return name + 1;
                                                                               });
                                     Section[] sections = { access.First, access.Second, new Section
                                                                                         {
                                                                                             Name = access.Find(module, 100)
                                                                                         } };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class Section
                                {
                                    public string Name { get; set; }
                                }

                                class C
                                {
                                    void M(dynamic access, Section module, int width, List<int> names)
                                    {
                                        var total = width
                                                    + names.Count
                                                    + names.Sum(name =>
                                                                {
                                                                    return access.GetSizeOf(name, module, 1);
                                                                });
                                        var sum = width + names.Count + names.Sum(name =>
                                                                                  {
                                                                                      return name + 1;
                                                                                  });
                                        Section[] sections = {
                                                                 access.First,
                                                                 access.Second,
                                                                 new Section
                                                                 {
                                                                     Name = access.Find(module, 100)
                                                                 }
                                                             };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a member-access chain with a line over the maximum between the braces of a lambda or in an argument
    /// list is stacked
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-082")]
    [Requirement("FMT-BREAK-077")]
    [Requirement("SHARED-CHAIN-002")]
    public void SpecExampleAChainAroundALineOverTheMaximumIsStacked()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(dynamic access, dynamic module, List<int> names)
                                 {
                                     var sizes = names.Where(name =>
                                                             {
                                                                 return access.GetSizeOf(name, module, module.Name, 1);
                                                             }).Select(name => name + 1).ToList();
                                     var texts = access.Load("the name of the configuration that is read at the start",
                                                             module.Name).Trim().ToUpper();
                                     var found = names.Where(name => name > 1).Select(name =>
                                                                                      {
                                                                                          return access.GetSize(name, 1);
                                                                                      }).ToList();
                                     var known = names.Where(name =>
                                                             {
                                                                 return name > 1;
                                                             }).Select(name => name + 1).ToList();
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(dynamic access, dynamic module, List<int> names)
                                    {
                                        var sizes = names.Where(name =>
                                                                {
                                                                    return access.GetSizeOf(name,
                                                                                            module,
                                                                                            module.Name,
                                                                                            1);
                                                                })
                                                         .Select(name => name + 1)
                                                         .ToList();
                                        var texts = access.Load("the name of the configuration that is read at the start",
                                                                module.Name)
                                                          .Trim()
                                                          .ToUpper();
                                        var found = names.Where(name => name > 1)
                                                         .Select(name =>
                                                                 {
                                                                     return access.GetSize(name, 1);
                                                                 })
                                                         .ToList();
                                        var known = names.Where(name =>
                                                                {
                                                                    return name > 1;
                                                                }).Select(name => name + 1).ToList();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that a construct whose lines all fit keeps the author's line breaks, and that one with a line over the maximum breaks fully,
    /// whether that line holds an unbroken gap or not
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [DataRow("var x = aaaa + bbbb\n                + cccc;", "var x = aaaa + bbbb\n                + cccc;", DisplayName = "Operator chain whose lines fit")]
    [DataRow("var x = aaaaaaaaaaaa + bbbbbbbbbbbb\n                + cccc;", "var x = aaaaaaaaaaaa\n                + bbbbbbbbbbbb\n                + cccc;", DisplayName = "Operator chain, the long line holds an operator")]
    [DataRow("var x = aaaa + bbbb\n                + ccccccccccccccccccccccccc;", "var x = aaaa\n                + bbbb\n                + ccccccccccccccccccccccccc;", DisplayName = "Operator chain, the long line holds no operator in it")]
    [DataRow("var x = aaa || bbb && ccc\n                || dddddddddddddddddddddddd;", "var x = aaa\n                || bbb && ccc\n                || dddddddddddddddddddddddd;", DisplayName = "Operator chain of two ranks, only the chain with the long line breaks")]
    [DataRow("int[] x = {\n                      aaaa, bbbb,\n                      cccc\n                  };", "int[] x = {\n                      aaaa, bbbb,\n                      cccc\n                  };", DisplayName = "Array initializer whose lines fit")]
    [DataRow("int[] x = {\n                      aaaa, bbbb,\n                      ccccccccccccccccccc\n                  };", "int[] x = {\n                      aaaa,\n                      bbbb,\n                      ccccccccccccccccccc\n                  };", DisplayName = "Array initializer, the long line holds one element")]
    [DataRow("int[] x = {\n                      aaaa, bbbb,\n\n                      cccc, ddddddddddddddd\n                  };", "int[] x = {\n                      aaaa,\n                      bbbb,\n\n                      cccc,\n                      ddddddddddddddd\n                  };", DisplayName = "Array initializer with a blank line between its rows")]
    public void ConstructBrokenInPartIsCompletedOnlyWhenALineIsTooLong(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies both sides for a base list
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-096")]
    [DataRow("interface IX : IAaaa, IBbbb,\n               ICccc;", "interface IX : IAaaa, IBbbb,\n               ICccc;", DisplayName = "Lines that fit")]
    [DataRow("interface IX : IAaaa, IBbbb,\n               ICccccccccccccccccccccccccc;", "interface IX : IAaaa,\n               IBbbb,\n               ICccccccccccccccccccccccccc;", DisplayName = "The long line holds one base type")]
    public void BaseListBrokenInPartIsCompletedOnlyWhenALineIsTooLong(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a section whose statement breaks at an operator or a conditional expression gets the braces of a section over several
    /// lines
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-PIPE-042")]
    [Requirement("FMT-BREAK-089")]
    [Requirement("FMT-BREAK-091")]
    [DataRow("switch (k)\n        {\n            case 1:\n                x = aaaaaaaaaa + bbbbbbbbbbbb;\n                break;\n        }", "switch (k)\n        {\n            case 1:\n                {\n                    x = aaaaaaaaaa\n                        + bbbbbbbbbbbb;\n                }\n                break;\n        }", DisplayName = "Operator")]
    [DataRow("switch (k)\n        {\n            case 1:\n                x = aaaaaa ? bbbbbbb : cccccc;\n                break;\n        }", "switch (k)\n        {\n            case 1:\n                {\n                    x = aaaaaa\n                            ? bbbbbbb\n                            : cccccc;\n                }\n                break;\n        }", DisplayName = "Conditional expression")]
    public void SectionOfASwitchStatementGetsBracesWhenItsStatementBreaks(string input, string expected)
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