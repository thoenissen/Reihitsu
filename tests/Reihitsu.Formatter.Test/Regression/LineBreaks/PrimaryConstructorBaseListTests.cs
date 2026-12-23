using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the base list behind the parameter list of a primary constructor: it starts its own line when that list
/// spans several lines, and the parameter list is wrapped by width before the arguments of the base type (FMT-BREAK-081,
/// FMT-BREAK-087)
/// </summary>
[TestClass]
public class PrimaryConstructorBaseListTests : FormatterTestsBase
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
    /// Verifies the specification example: the base list behind a parameter list over several lines starts its own line, and
    /// one behind a parameter list on one line or without one stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-087")]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleTheBaseListBehindAWrappedParameterListStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             interface IOrderRepository;

                             interface ILogger;

                             class Service(IOrderRepository orders, ILogger logger)
                             {
                                 object _orders = orders;
                                 object _logger = logger;
                             }

                             interface IOrderService;

                             interface IOrderCache;

                             class OrderService(IOrderRepository orders,
                                                ILogger logger) : Service(orders, logger), IOrderService;

                             class OrderCache(IOrderRepository orders, ILogger logger,
                                              int size) : IOrderCache
                             {
                                 object[] _values = [orders, logger, size];
                             }

                             class CachedOrderService(IOrderRepository orders,
                                                      ILogger logger) :
                                 Service(orders, logger),
                                 IOrderService,
                                 IOrderCache;

                             record OrderKey<T>(T Order,
                                                int Revision) : IOrderCache where T : class;

                             class LoggedService(ILogger logger)
                                 : Service(null, logger);

                             class PlainCache
                                 : IOrderCache, IOrderService;
                             """;
        const string expected = """
                                interface IOrderRepository;

                                interface ILogger;

                                class Service(IOrderRepository orders, ILogger logger)
                                {
                                    object _orders = orders;
                                    object _logger = logger;
                                }

                                interface IOrderService;

                                interface IOrderCache;

                                class OrderService(IOrderRepository orders,
                                                   ILogger logger)
                                    : Service(orders, logger), IOrderService;

                                class OrderCache(IOrderRepository orders,
                                                 ILogger logger,
                                                 int size)
                                    : IOrderCache
                                {
                                    object[] _values = [orders, logger, size];
                                }

                                class CachedOrderService(IOrderRepository orders,
                                                         ILogger logger)
                                    : Service(orders, logger),
                                      IOrderService,
                                      IOrderCache;

                                record OrderKey<T>(T Order,
                                                   int Revision)
                                    : IOrderCache
                                    where T : class;

                                class LoggedService(ILogger logger) : Service(null, logger);

                                class PlainCache : IOrderCache, IOrderService;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the parameter list of a primary constructor breaks before its base type's
    /// arguments, which break when it has nothing to break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-081")]
    [Requirement("FMT-BREAK-087")]
    public void SpecExampleTheParameterListBreaksBeforeTheArgumentsOfTheBaseType()
    {
        // Arrange
        const string input = """
                             interface IOrderRepository;

                             interface ILogger;

                             class Service(IOrderRepository orders, ILogger logger)
                             {
                                 object _orders = orders;
                                 object _logger = logger;
                             }

                             class OrderService(IOrderRepository orders, ILogger logger) : Service(orders, logger);

                             class DefaultOrderService(ILogger logger) : Service(new OrderRepository(), logger);

                             class OrderRepository : IOrderRepository;
                             """;
        const string expected = """
                                interface IOrderRepository;

                                interface ILogger;

                                class Service(IOrderRepository orders, ILogger logger)
                                {
                                    object _orders = orders;
                                    object _logger = logger;
                                }

                                class OrderService(IOrderRepository orders,
                                                   ILogger logger)
                                    : Service(orders, logger);

                                class DefaultOrderService(ILogger logger) : Service(new OrderRepository(),
                                                                                    logger);

                                class OrderRepository : IOrderRepository;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: an operator in the base type's arguments does not hold the parameter list back
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-081")]
    public void SpecExampleAnOperatorInTheBaseListDoesNotHoldTheParameterListBack()
    {
        // Arrange
        const string input = """
                             class Weight(int sum, string name)
                             {
                                 object[] _values = [sum, name];
                             }

                             class OrderWeight(int first, int second, string name) : Weight(first + second, name);
                             """;
        const string expected = """
                                class Weight(int sum, string name)
                                {
                                    object[] _values = [sum, name];
                                }

                                class OrderWeight(int first,
                                                  int second,
                                                  string name)
                                    : Weight(first + second, name);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that the base list starts its own line whatever makes the parameter list span lines and whatever kind of type
    /// it is, with a blank line and wrapped base types kept, and that a line break in a comment does not put the parameters on
    /// lines of their own
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-087")]
    [DataRow("struct C(int a,\n         int b) : IA;", "struct C(int a,\n         int b)\n    : IA;", DisplayName = "Struct")]
    [DataRow("record struct C(int a,\n        int b) : IA;", "record struct C(int a,\n                int b)\n    : IA;", DisplayName = "Record struct")]
    [DataRow("class C(string a = @\"b\nc\") : IA;", "class C(string a = @\"b\nc\")\n    : IA;", DisplayName = "Line break in a literal")]
    [DataRow("class C(int a, /* b\n c */ int d) : IA;", "class C(int a, /* b\n c */ int d)\n    : IA;", DisplayName = "Line break in a comment")]
    [DataRow("class C(int a,\n        int b)\n\n    : IA;", "class C(int a,\n        int b)\n\n    : IA;", DisplayName = "Blank line in front of the colon")]
    [DataRow("class C(int a,\n        int b) : B(a), IA,\n    IB;", "class C(int a,\n        int b)\n    : B(a), IA,\n      IB;", DisplayName = "Base types the author wrapped")]
    [DataRow("class C(int a,\n        int b) : IA { }", "class C(int a,\n        int b)\n    : IA;", DisplayName = "Empty body")]
    [DataRow("class O\n{\n    class C(int a,\n        int b) : IA;\n}", "class O\n{\n    class C(int a,\n            int b)\n        : IA;\n}", DisplayName = "Nested type")]
    public void BaseListBehindAParameterListOverSeveralLines(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected));
    }

    /// <summary>
    /// Verifies that a line break the phase removes from the parameter list does not count, and that the base list of a type
    /// without a primary constructor stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-087")]
    [Requirement("FMT-BREAK-041")]
    [DataRow("class C(int\n        a) : IA;", "class C(int a) : IA;", DisplayName = "Joined line break inside a parameter")]
    [DataRow("class C(\n    int a, int b) : IA;", "class C(int a, int b) : IA;", DisplayName = "Joined line break behind the parenthesis")]
    [DataRow("class C(int a, int b\n)\n    : IA;", "class C(int a, int b) : IA;", DisplayName = "Joined line break in front of the parenthesis")]
    [DataRow("class C<T>\n    : IA;", "class C<T> : IA;", DisplayName = "No primary constructor")]
    [DataRow("interface I\n    : IA, IB;", "interface I : IA, IB;", DisplayName = "Interface")]
    public void BaseListBehindAParameterListOnOneLine(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected));
    }

    /// <summary>
    /// Verifies that the base list of a union stays behind case types over several lines, since a union has no primary
    /// constructor
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-087")]
    public void BaseListOfAUnionStaysBehindItsCaseTypes()
    {
        AssertRuleResult("union Payment(int,\n    string)\n    : IPayment;", "union Payment(int,\n              string) : IPayment;", _cSharp15);
    }

    /// <summary>
    /// Verifies that a comment in front of the colon is refused behind a parameter list on one line and over several lines
    /// alike
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class C(int a, int b) /* c */ : IA;", DisplayName = "Parameter list on one line")]
    [DataRow("class C(int a,\n        int b) /* c */\n    : IA;", DisplayName = "Parameter list over several lines")]
    public void CommentInFrontOfTheColonIsUnsupported(string input)
    {
        AssertUnsupportedFor(BaseListCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that the parameter list of a primary constructor breaks in front of two base types, which stay together on
    /// their line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-081")]
    [Requirement("FMT-BREAK-087")]
    public void ParameterListBreaksInFrontOfTwoBaseTypes()
    {
        AssertRuleResult(AtTopLevel("record Payment(int a, int bcde) : IA, IB;"),
                         AtTopLevel("record Payment(int a,\n               int bcde)\n    : IA, IB;"),
                         maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the arguments of the base type break only when the line the base list then stands on is still too long
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-081")]
    public void ArgumentsOfTheBaseTypeBreakWhenTheirOwnLineIsTooLong()
    {
        AssertRuleResult(AtTopLevel("class C(int a, int b) : Base(first, second, third, fourthArg);"),
                         AtTopLevel("class C(int a,\n        int b)\n    : Base(first,\n           second,\n           third,\n           fourthArg);"),
                         maximumLineLength: MaximumLineLength);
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