using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the opening brace of an array initializer inside a list element: on one line, judged on the lines the other
/// requirements leave, it joins the line in front of it; on several lines, it starts its own
/// </summary>
[TestClass]
public class ArrayInitializerBraceInListElementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example of the brace of an array initializer inside a list element, joined in one pass when
    /// the initializer stands on one line on the lines the other requirements leave
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-BREAK-063")]
    [Requirement("FMT-PIPE-004")]
    public void SpecExampleBraceOfAOneLineInitializerInsideAListElementIsJoined()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object a, object b)
                                 {
                                     Use(new object[]
                                         { Get(
                                             a) }, b);
                                     Use(new int[,]
                                         { { 1 }, { 2 } });
                                     Use(new[]
                                         { 1,
                                           2 });
                                     Use(new[] { new[]
                                         { 1 } });

                                     var x = new[]
                                             { 1 };

                                     Use(x);
                                 }

                                 object Get(object value)
                                 {
                                     return value;
                                 }

                                 void Use(params object[] values)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object a, object b)
                                    {
                                        Use(new object[] { Get(a) }, b);
                                        Use(new int[,] { { 1 }, { 2 } });
                                        Use(new[]
                                            {
                                                1,
                                                2
                                            });
                                        Use(new[]
                                            {
                                                new[]
                                                { 1 }
                                            });

                                        var x = new[]
                                                { 1 };

                                        Use(x);
                                    }

                                    object Get(object value)
                                    {
                                        return value;
                                    }

                                    void Use(params object[] values)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the brace joins the line in front of it in one pass when a line break inside the initializer is one a join removes, and
    /// that the list around it is judged on the joined line
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-BREAK-063")]
    [DataRow("Use(new object[]\n            { Get(value:\n                a) });", "Use(new object[] { Get(value: a) });")]
    [DataRow("Use(new object[]\n            { Get(Get(\n                a)) });", "Use(new object[] { Get(Get(a)) });")]
    [DataRow("Use(new[]\n            { items\n                .Length });", "Use(new[] { items.Length });")]
    [DataRow("Use(new object[]\n            { items[\n                0] });", "Use(new object[] { items[0] });")]
    [DataRow("Use(new object[]\n            { Get<\n                int>(a) });", "Use(new object[] { Get<int>(a) });")]
    [DataRow("Use(new object[]\n            { Get(\n                a) });", "Use(new object[] { Get(a) });")]
    [DataRow("Use(new object[]\n            { (long)\n                a });", "Use(new object[] { (long)a });")]
    [DataRow("Use(new object[]\n            { Get(a\n                ) });", "Use(new object[] { Get(a) });")]
    public void BraceOfAnInitializerWithALineBreakThatIsJoinedIsJoinedInOnePass(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the brace of an initializer on one line joins the line in front of it in one pass behind every form of array creation,
    /// across a blank line as well
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-BREAK-063")]
    [DataRow("Use(new int[0]\n            { });", "Use(new int[0] { });")]
    [DataRow("Use(new int\n            []\n            { 1 });", "Use(new int[] { 1 });")]
    [DataRow("Use(new[]\n\n            { 1 });", "Use(new[] { 1 });")]
    [DataRow("Use(stackalloc int[]\n            { 1 });", "Use(stackalloc int[] { 1 });")]
    [DataRow("Use(stackalloc[]\n            { 1 });", "Use(stackalloc [] { 1 });")]
    public void BraceOfAnInitializerOnOneLineIsJoinedBehindEveryArrayCreation(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the brace of an initializer on one line joins the line in front of it in one pass wherever the array creation stands in
    /// the list element
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-BREAK-063")]
    [DataRow("Use(items ?? new[]\n            { 1 });", "Use(items ?? new[] { 1 });")]
    [DataRow("Use(f ? new[]\n            { 1 } : new[]\n            { 2 });", "Use(f ? new[] { 1 } : new[] { 2 });")]
    [DataRow("Use(new[]\n            { 1 }.Length);", "Use(new[] { 1 }.Length);")]
    [DataRow("Use(1, new[]\n            { 1 }, 2);", "Use(1, new[] { 1 }, 2);")]
    [DataRow("Use(x => new[]\n            { 1 });", "Use(x => new[] { 1 });")]
    [DataRow("(object, int) t = (new[]\n            { 1 }, 2);", "(object, int) t = (new[] { 1 }, 2);")]
    [DataRow("Use(Get(new[]\n            { 1 }), new[]\n            { 2 });", "Use(Get(new[] { 1 }), new[] { 2 });")]
    public void BraceOfAnInitializerOnOneLineIsJoinedWhereverTheArrayStandsInTheElement(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the brace of an initializer that spans several lines because of a line break no join removes starts its
    /// own line
    /// </summary>
    /// <param name="input">Statement, laid out as the formatter lays it out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [DataRow("Use(new object[]\n            {\n                new D\n                {\n                    A = 1\n                }\n            });")]
    [DataRow("Use(new[]\n            {\n                a\n                + b\n            });")]
    [DataRow("Use(new[]\n            {\n                @\"a\nb\"\n            });")]
    [DataRow("Use(new object[]\n            {\n                Get(a) // c\n            });")]
    public void BraceOfAnInitializerOnSeveralLinesKeepsItsLine(string input)
    {
        AssertRuleResult(InMethod(input));
    }

    /// <summary>
    /// Verifies that the line break in front of the brace stays outside a list element and between the delimiters of a
    /// construct inside one
    /// </summary>
    /// <param name="input">Statement, laid out as the formatter lays it out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [DataRow("var x = new[]\n                { 1 };")]
    [DataRow("Use(new\n            {\n                A = new[]\n                    { 1 }\n            });")]
    [DataRow("Use([\n                new[]\n                { 1 }\n            ]);")]
    [DataRow("Use($\"a{new[]\n                { 1 }}\");")]
    public void BraceBetweenTheDelimitersOrOutsideAListElementStays(string input)
    {
        AssertRuleResult(InMethod(input));
    }

    /// <summary>
    /// Verifies that the brace of a one-line initializer in an attribute argument, positional or named, joins the line in front
    /// of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    public void BraceInAnAttributeArgumentIsJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             [A(new[]
                                { 1 }, X = new int[]
                                { 2 })]
                             class A : Attribute
                             {
                                 public A(int[] values)
                                 {
                                 }

                                 public int[] X;
                             }
                             """;

        const string expected = """
                                using System;

                                [A(new[] { 1 }, X = new int[] { 2 })]
                                class A : Attribute
                                {
                                    public A(int[] values)
                                    {
                                    }

                                    public int[] X;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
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