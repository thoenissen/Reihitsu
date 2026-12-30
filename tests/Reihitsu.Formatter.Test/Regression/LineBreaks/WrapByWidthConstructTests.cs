using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the constructs the wrap by width breaks, chains, argument lists, and parameter lists, and for the ones it
/// never breaks: attributes and the holes of interpolated strings (FMT-BREAK-082 to FMT-BREAK-085)
/// </summary>
[TestClass]
public class WrapByWidthConstructTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the short fixtures
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a chain of property reads stays, a chain with one call breaks at its arguments,
    /// and one with several calls breaks behind the first call
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-082")]
    public void SpecExampleChainsWithSeveralCallsBreakBehindTheFirstCall()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(dynamic order, List<string> names, string culture, string fallback)
                                 {
                                     var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
                                     var name = order.Customer.PrimaryContact.GetName(culture, fallback, true, false);
                                     var count = names.Where(x => x.Length > 3).Select(x => x.Trim()).ToList().Count;
                                     var first = this.Settings.Lines.Where(x => x.Length > 3).First(x => x != culture);
                                 }

                                 C Settings { get; set; }

                                 List<string> Lines { get; set; }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(dynamic order, List<string> names, string culture, string fallback)
                                    {
                                        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
                                        var name = order.Customer.PrimaryContact.GetName(culture,
                                                                                         fallback,
                                                                                         true,
                                                                                         false);
                                        var count = names.Where(x => x.Length > 3)
                                                         .Select(x => x.Trim())
                                                         .ToList()
                                                         .Count;
                                        var first = this.Settings.Lines.Where(x => x.Length > 3)
                                                                       .First(x => x != culture);
                                    }

                                    C Settings { get; set; }

                                    List<string> Lines { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: property reads behind a chain's only call stay behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-082")]
    public void SpecExamplePropertyReadsBehindTheOnlyCallStay()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic repository, string name, string owner)
                                 {
                                     var street = repository.GetCustomerByName(name).PostalAddress.Street.OriginalText;
                                     var city = repository.GetCustomer(name, owner).PostalAddress.City.OriginalText.Value;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic repository, string name, string owner)
                                    {
                                        var street = repository.GetCustomerByName(name).PostalAddress.Street.OriginalText;
                                        var city = repository.GetCustomer(name,
                                                                          owner).PostalAddress.City.OriginalText.Value;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example of the shared chain policy: a chain on one line is wrapped with the maximum line
    /// length 80
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-CHAIN-002")]
    public void SpecExampleAChainOverTheMaximumIsWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var a = items.Where(x => x.A).Select(x => x.B).OrderBy(x => x).ThenBy(x => x).ToList().AsReadOnly();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var a = items.Where(x => x.A)
                                                     .Select(x => x.B)
                                                     .OrderBy(x => x)
                                                     .ThenBy(x => x)
                                                     .ToList()
                                                     .AsReadOnly();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the other side of that example: the chain stays on one line with the default maximum line length
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-CHAIN-002")]
    public void SpecExampleAChainWithinTheDefaultMaximumStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var a = items.Where(x => x.A).Select(x => x.B).OrderBy(x => x).ThenBy(x => x).ToList().AsReadOnly();
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: argument and parameter lists break one element per line, and an indexer's
    /// parameters and a list with one argument stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    public void SpecExampleArgumentAndParameterListsBreakBetweenTheirElements()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             delegate void Handler(string sender, string message, int revision, bool isCritical);

                             class B
                             {
                                 protected B(string sender, string message, int revision)
                                 {
                                 }
                             }

                             class C : B
                             {
                                 int[] _values = [];

                                 C(string sender, string message, int revision, int priority, bool isCritical)
                                     : base(sender.Trim(), message.Trim(), revision + priority)
                                 {
                                 }

                                 C(string message, int revision)
                                     : base("the sender of every message without one", message.Trim(), revision)
                                 {
                                 }

                                 int this[string firstName, string secondName, int revision, bool isCritical] => 1;

                                 void M(string sender, int revision)
                                 {
                                     var a = new Dictionary<List<string>, Dictionary<int, string>>(revision, null);
                                     var b = _values[Compute(sender.Length, revision, sender.Length + revision, 1)];
                                     var c = Identity("a list with one argument has nothing to break between");
                                 }

                                 int Compute(int length, int revision, int sum, int factor)
                                 {
                                     return length;
                                 }

                                 string Identity(string text)
                                 {
                                     return text;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                delegate void Handler(string sender,
                                                      string message,
                                                      int revision,
                                                      bool isCritical);

                                class B
                                {
                                    protected B(string sender, string message, int revision)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    int[] _values = [];

                                    C(string sender,
                                      string message,
                                      int revision,
                                      int priority,
                                      bool isCritical)
                                        : base(sender.Trim(), message.Trim(), revision + priority)
                                    {
                                    }

                                    C(string message, int revision)
                                        : base("the sender of every message without one",
                                               message.Trim(),
                                               revision)
                                    {
                                    }

                                    int this[string firstName, string secondName, int revision, bool isCritical] => 1;

                                    void M(string sender, int revision)
                                    {
                                        var a = new Dictionary<List<string>, Dictionary<int, string>>(revision,
                                                                                                      null);
                                        var b = _values[Compute(sender.Length,
                                                                revision,
                                                                sender.Length + revision,
                                                                1)];
                                        var c = Identity("a list with one argument has nothing to break between");
                                    }

                                    int Compute(int length, int revision, int sum, int factor)
                                    {
                                        return length;
                                    }

                                    string Identity(string text)
                                    {
                                        return text;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: an attribute stays, and the parameter list around one breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-084")]
    public void SpecExampleAttributesStayOnTheirLine()
    {
        // Arrange
        const string input = """
                             using System.Diagnostics.CodeAnalysis;

                             class C
                             {
                                 [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
                                 void M()
                                 {
                                 }

                                 void N([SuppressMessage("Design", "CA1801")] int first, int second, int third)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
                                    void M()
                                    {
                                    }

                                    void N([SuppressMessage("Design", "CA1801")] int first,
                                           int second,
                                           int third)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: nothing inside an interpolated string is wrapped, the list around it is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-085")]
    public void SpecExampleInterpolatedStringsStayOnTheirLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic writer, dynamic module)
                                 {
                                     var text = $"Section {writer.Describe(module.Name, module.Owner)} was loaded.";

                                     writer.Write(module, $"{writer.Describe(module.Name, module.Owner)} was loaded.");
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic writer, dynamic module)
                                    {
                                        var text = $"Section {writer.Describe(module.Name, module.Owner)} was loaded.";

                                        writer.Write(module,
                                                     $"{writer.Describe(module.Name, module.Owner)} was loaded.");
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the multi-line form of a chain whose links are conditional, whose root is a call, and which stands inside a
    /// list with one element
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-082")]
    [DataRow("names?.Where(first)?.Select(second);", "names?.Where(first)\n             ?.Select(second);", DisplayName = "Conditional links")]
    [DataRow("Load(ab).First(cdef).Second(ghij);", "Load(ab).First(cdef)\n                .Second(ghij);", DisplayName = "A call as the root is no link")]
    [DataRow("Load(first, second).First(third);", "Load(first,\n             second).First(third);", DisplayName = "One call behind a call as the root")]
    [DataRow("Call(names.Where(ab).Select(cdef));", "Call(names.Where(ab)\n                  .Select(cdef));", DisplayName = "Chain inside a list with one argument")]
    [DataRow("var v = first.Second.Third.Fourth;", "var v = first.Second.Third.Fourth;", DisplayName = "Property reads only")]
    [DataRow("var v = first.Get(ab).Third.Fourth;", "var v = first.Get(ab).Third.Fourth;", DisplayName = "Property reads behind the only call")]
    public void ChainBreaksBehindItsFirstCall(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an argument list breaks directly in a statement and in a statement's header
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    [DataRow("return Call(first, second, third);", "return Call(first,\n                    second,\n                    third);", DisplayName = "Return statement")]
    [DataRow("throw Create(first, second, third);", "throw Create(first,\n                     second,\n                     third);", DisplayName = "Throw statement")]
    [DataRow("while (Check(first, second, third))\n        {\n        }", "while (Check(first,\n                     second,\n                     third))\n        {\n        }", DisplayName = "Condition of a while statement")]
    [DataRow("(a, b) = Call(first, second, thr);", "(a, b) = Call(first,\n                      second,\n                      thr);", DisplayName = "Behind a tuple")]
    [DataRow("for (Set(a, b); ready; Next(c, de))\n        {\n        }", "for (Set(a, b);\n             ready;\n             Next(c, de))\n        {\n        }", DisplayName = "Behind the semicolons of a for header, whose lines then fit")]
    public void ArgumentListBreaksDirectlyInAStatement(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an argument list breaks inside another expression or a clause of a query, and as the list of an object creation without a
    /// type
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    [DataRow("Outer(Call(first, second, third));", "Outer(Call(first,\n                   second,\n                   third));", DisplayName = "Only argument of a call")]
    [DataRow("List x = new(first, second, third);", "List x = new(first,\n                     second,\n                     third);", DisplayName = "Object creation without a type")]
    [DataRow("var v = Values[Load(a, 1), Load(b, 2)];", "var v = Values[Load(a,\n                            1), Load(b,\n                                     2)];", DisplayName = "Two elements of an index")]
    [DataRow("var q = from x in Find(first, bc) let y = Get(x, second, c) select Map(y, second, d);", "var q = from x in Find(first,\n                               bc)\n                let y = Get(x,\n                            second,\n                            c)\n                select Map(y,\n                           second,\n                           d);", DisplayName = "Clauses of a query")]
    [DataRow("var v = k switch\n                {\n                    1 => Call(a, b, c, d),\n                    _ => null\n                };", "var v = k switch\n                {\n                    1 => Call(a,\n                              b,\n                              c,\n                              d),\n                    _ => null\n                };", DisplayName = "Arm of a switch expression")]
    [DataRow("var v = new C\n                {\n                    A = Call(a, b, cdefg)\n                };", "var v = new C\n                {\n                    A = Call(a,\n                             b,\n                             cdefg)\n                };", DisplayName = "Member of an object initializer")]
    public void ArgumentListBreaksInsideAnotherConstruct(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the parameter list of a lambda, an anonymous method, and a local function breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    [DataRow("F f = (int first, int second) => 1234;", "F f = (int first,\n               int second) => 1234;", DisplayName = "Parenthesized lambda")]
    [DataRow("F f = delegate(int a, int bc, int d)\n              {\n              };", "F f = delegate(int a,\n                       int bc,\n                       int d)\n              {\n              };", DisplayName = "Anonymous method")]
    [DataRow("void Local(int first, int second)\n        {\n        }", "void Local(int first,\n                   int second)\n        {\n        }", DisplayName = "Local function")]
    public void ParameterListOfAFunctionInsideAMethodBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the parameter list of an operator and the call of an expression-bodied property break
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    [DataRow("public static C operator +(C left, C r)\n    {\n        return left;\n    }", "public static C operator +(C left,\n                               C r)\n    {\n        return left;\n    }", DisplayName = "Operator")]
    [DataRow("int Pq => Call(first, second, third);", "int Pq => Call(first,\n                   second,\n                   third);", DisplayName = "Expression-bodied property")]
    public void ListOfAMemberBreaks(string input, string expected)
    {
        AssertRuleResult(InClass(input), InClass(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the positional parameter list of a record without a base list breaks. The declaration in front of it gives
    /// the document the line break in which the formatter detects its line ending (FMT-PIPE-007)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    public void ParameterListOfARecordBreaks()
    {
        AssertRuleResult("interface IFirst;\n\nrecord Order(int first, int secondarily);",
                         "interface IFirst;\n\nrecord Order(int first,\n             int secondarily);",
                         maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an index list and a type argument list, whose elements the phases join onto one line, and an argument
    /// list with one argument are no break points
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    [DataRow("var v = values[first, second, third];", "var v = values[first, second, third];", DisplayName = "Index list")]
    [DataRow("Dictionary<First, Second> x = null;", "Dictionary<First, Second> x = null;", DisplayName = "Type argument list")]
    [DataRow("Call(\"0123456789012345678901234\");", "Call(\"0123456789012345678901234\");", DisplayName = "Argument list with one argument")]
    public void ListWhoseElementsThePhasesJoinStays(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a type parameter list and a function-pointer parameter list are no break points
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    [DataRow("void M<TFirst, TSecond, TThirdType>()\n    {\n    }", "void M<TFirst, TSecond, TThirdType>()\n    {\n    }", DisplayName = "Type parameter list")]
    [DataRow("delegate*<int, int, int, int, void> f;", "delegate*<int, int, int, int, void> f;", DisplayName = "Function-pointer parameter list")]
    public void ListOfAMemberWhoseElementsThePhasesJoinStays(string input, string expected)
    {
        AssertRuleResult(InClass(input), InClass(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a call inside an attribute is not wrapped, while the parameter list around the attribute is
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-084")]
    [DataRow("[A(Compute(first, second, third, d))]\n    void M()\n    {\n    }", "[A(Compute(first, second, third, d))]\n    void M()\n    {\n    }", DisplayName = "Attribute of a method")]
    [DataRow("void N([A(Get(a, b), c)] int first, int d)\n    {\n    }", "void N([A(Get(a, b), c)] int first,\n           int d)\n    {\n    }", DisplayName = "Attribute of a parameter")]
    public void CallInsideAnAttributeStays(string input, string expected)
    {
        AssertRuleResult(InClass(input), InClass(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a list, a chain, and an orderby clause stay on one line at any depth inside every kind of interpolated
    /// string
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-085")]
    [DataRow("var v = $\"{Call(first, second, thr)}\";", "var v = $\"{Call(first, second, thr)}\";", DisplayName = "List in a hole")]
    [DataRow("var v = $@\"{Call(first, second, th)}\";", "var v = $@\"{Call(first, second, th)}\";", DisplayName = "List in a hole of a verbatim string")]
    [DataRow("var v = $\"\"\"{Call(first, second)}\"\"\";", "var v = $\"\"\"{Call(first, second)}\"\"\";", DisplayName = "List in a hole of a raw string")]
    [DataRow("var v = $\"{Outer(Call(a, b), c, defg)}\";", "var v = $\"{Outer(Call(a, b), c, defg)}\";", DisplayName = "Nested lists in a hole")]
    [DataRow("var v = $\"{names.Where(a).Select(b)}\";", "var v = $\"{names.Where(a).Select(b)}\";", DisplayName = "Chain in a hole")]
    [DataRow("var v = $\"{from x in xs orderby x.A, x.B select x}\";", "var v = $\"{from x in xs orderby x.A, x.B select x}\";", DisplayName = "Clause in a hole")]
    public void BreakPointInsideAnInterpolatedStringStays(string input, string expected)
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
    /// Puts a member into a class
    /// </summary>
    /// <param name="member">The member, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InClass(string member)
    {
        return $"unsafe class C\n{{\n    {member}\n}}";
    }

    #endregion // Methods
}