using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the line breaks around the opening delimiter of a construct inside a list element: a line that starts in front
/// of the delimiter is joined, one between the delimiters is left to the construct
/// </summary>
[TestClass]
public class ConstructInsideListElementJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example of line breaks in front of a construct's opening delimiter, which are joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-046")]
    public void SpecExampleLineBreaksInFrontOfTheOpeningDelimiterAreJoined()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     Use(o
                                         switch
                                         {
                                             _ => 1
                                         });
                                     Use(o is string
                                         { Length: 1 });
                                     Use(new[]
                                         { 1 });
                                     Use(value:
                                         new
                                         {
                                             First = 1
                                         });
                                     Use(o is string
                                           {
                                               Length: 1
                                           });
                                 }

                                 void Use(object value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        Use(o switch
                                            {
                                                _ => 1
                                            });
                                        Use(o is string { Length: 1 });
                                        Use(new[] { 1 });
                                        Use(value: new
                                                   {
                                                       First = 1
                                                   });
                                        Use(o is string
                                              {
                                                  Length: 1
                                              });
                                    }

                                    void Use(object value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of a <c>switch</c> behind a string over several lines, which joins the line the
    /// string ends on
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void SpecExampleSwitchBehindAStringOverSeveralLinesIsJoined()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 void M(int a)
                                 {
                                     Use("""
                                         a
                                         """
                                         switch
                                         {
                                             _ => 1
                                         });
                                     Use(@"a
                             b"
                                         switch
                                         {
                                             _ => 1
                                         });
                                     Use($@"a{a}
                             b"
                                         switch
                                         {
                                             _ => 1
                                         });
                                     Use(value:
                                         """
                                         a
                                         """);
                                 }

                                 void Use(object value)
                                 {
                                 }
                             }
                             """";

        const string expected = """"
                                class C
                                {
                                    void M(int a)
                                    {
                                        Use("""
                                            a
                                            """ switch
                                            {
                                                _ => 1
                                            });
                                        Use(@"a
                                b" switch
                                            {
                                                _ => 1
                                            });
                                        Use($@"a{a}
                                b" switch
                                            {
                                                _ => 1
                                            });
                                        Use(value:
                                            """
                                            a
                                            """);
                                    }

                                    void Use(object value)
                                    {
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment keeps the line break, and one outside a list element
    /// stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-001")]
    public void SpecExampleACommentAndAStatementOutsideAListKeepTheLineBreak()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(object o)
                                 {
                                     Use(o // classify
                                         switch
                                         {
                                             _ => 1
                                         });

                                     var value = o is string
                                         { Length: 1 };

                                     return value;
                                 }

                                 void Use(object value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>switch</c> behind the closing brace of an initializer or of another switch expression joins the line
    /// of the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void SwitchBehindAClosingBraceJoinsTheLineOfTheBrace()
    {
        // Arrange
        const string input = """
                             class D
                             {
                                 public int A;
                             }

                             class C
                             {
                                 void M(object o)
                                 {
                                     Use(new D
                                         {
                                             A = 1
                                         }
                                         switch
                                         {
                                             _ => 1
                                         });
                                     Use(o switch
                                         {
                                             _ => 1
                                         }
                                         switch
                                         {
                                             _ => 2
                                         });
                                 }

                                 void Use(object value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class D
                                {
                                    public int A;
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        Use(new D
                                            {
                                                A = 1
                                            } switch
                                            {
                                                _ => 1
                                            });
                                        Use(o switch
                                            {
                                                _ => 1
                                            } switch
                                            {
                                                _ => 2
                                            });
                                    }

                                    void Use(object value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an array initializer is judged on the lines the other joins leave, and that a joined line longer than the
    /// maximum line length is broken like any other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-046")]
    public void AJoinedLineOverTheMaximumLineLengthIsBrokenByWidth()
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
                                     Use(a is string
                                         { Length: 1000000000 or 1000000001 or 1000000002 or 1000000003 or 1000000004 or 1000000005 or 1000000006 or 1000000007 or 100000 });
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
                                        Use(a is string
                                              {
                                                  Length: 1000000000
                                                          or 1000000001
                                                          or 1000000002
                                                          or 1000000003
                                                          or 1000000004
                                                          or 1000000005
                                                          or 1000000006
                                                          or 1000000007
                                                          or 100000
                                              });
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
    /// Verifies that a <c>switch</c> joins the line of the expression in front of it, whatever that expression is, one that spans several lines
    /// included, and across a blank line
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(Get(a)\n            switch\n            {\n                _ => 1\n            });", "Use(Get(a) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use((a, b)\n            switch\n            {\n                _ => 1\n            });", "Use((a, b) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(Value(a,\n                  b)\n            switch\n            {\n                _ => 1\n            });", "Use(Value(a,\n                  b) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(new D\n            {\n                A = 1\n            }\n            switch\n            {\n                _ => 1\n            });", "Use(new D\n            {\n                A = 1\n            } switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(new[]\n            {\n                1,\n                2\n            }\n            switch\n            {\n                _ => 1\n            });", "Use(new[]\n            {\n                1,\n                2\n            } switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n\n            switch\n            {\n                _ => 1\n            });", "Use(a switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(\"\"\"\n            x\n            \"\"\"\n            switch\n            {\n                _ => 1\n            });", "Use(\"\"\"\n            x\n            \"\"\" switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use($\"\"\"\n             {a}\n             \"\"\"\n            switch\n            {\n                _ => 1\n            });", "Use($\"\"\"\n             {a}\n             \"\"\" switch\n            {\n                _ => 1\n            });")]
    public void SwitchBehindAnyExpressionIsJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that a <c>switch</c> joins the line of the expression in front of it, and that a line break inside that expression is joined as
    /// well
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use((\n                a)\n            switch\n            {\n                _ => 1\n            });", "Use((a) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(checked(\n                a)\n            switch\n            {\n                _ => 1\n            });", "Use(checked(a) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(checked\n                (a)\n            switch\n            {\n                _ => 1\n            });", "Use(checked(a) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(default\n                (int)\n            switch\n            {\n                _ => 1\n            });", "Use(default(int) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(sizeof\n                (int)\n            switch\n            {\n                _ => 1\n            });", "Use(sizeof(int) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(typeof\n                (int)\n            switch\n            {\n                _ => 1\n            });", "Use(typeof(int) switch\n            {\n                _ => 1\n            });")]
    public void SwitchBehindAnExpressionWithALineBreakThatIsJoinedIsJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies the join in front of a construct wherever it stands in the element of a list
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(x => a\n                 switch\n                 {\n                     _ => 1\n                 });", "Use(x => a switch\n                 {\n                     _ => 1\n                 });")]
    [DataRow("Use(value: a\n                   switch\n                   {\n                       _ => 1\n                   },\n            b);", "Use(value: a switch\n                   {\n                       _ => 1\n                   },\n            b);")]
    [DataRow("Use(Get(a\n                switch\n                {\n                    _ => 1\n                }));", "Use(Get(a switch\n                {\n                    _ => 1\n                }));")]
    [DataRow("var x = items[a\n                      switch\n                      {\n                          _ => 1\n                      }];", "var x = items[a switch\n                      {\n                          _ => 1\n                      }];")]
    [DataRow("Use(f\n                ? a\n                  switch\n                  {\n                      _ => 1\n                  }\n                : 2);", "Use(f\n                ? a switch\n                  {\n                      _ => 1\n                  }\n                : 2);")]
    [DataRow("Use(value:\n                a switch\n                   {\n                       _ => 1\n                   });", "Use(value: a switch\n                   {\n                       _ => 1\n                   });")]
    [DataRow("Use(value:\n                new\n                {\n                    A = 1\n                },\n            b);", "Use(value: new\n                   {\n                       A = 1\n                   },\n            b);")]
    [DataRow("Use(new\n            {\n                A = Get(a\n                        switch\n                        {\n                            _ => 1\n                        })\n            });", "Use(new\n            {\n                A = Get(a switch\n                        {\n                            _ => 1\n                        })\n            });")]
    public void ConstructAnywhereInAnElementIsJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the brace of a property pattern on one line joins the line of the type in front of it, whatever the type and the pattern
    /// hold, and across a blank line
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(o is System.String\n                { Length: 1 });", "Use(o is System.String { Length: 1 });")]
    [DataRow("Use(o is List<int>\n                { Count: 1 });", "Use(o is List<int> { Count: 1 });")]
    [DataRow("Use(o is int[]\n                { Length: 1 });", "Use(o is int[] { Length: 1 });")]
    [DataRow("Use(o is not string\n                { Length: 1 });", "Use(o is not string { Length: 1 });")]
    [DataRow("Use(o is Point(1, 2)\n                { X: 1 });", "Use(o is Point(1, 2) { X: 1 });")]
    [DataRow("Use(o is string\n                { });", "Use(o is string { });")]
    [DataRow("Use(o is string\n\n                { Length: 1 });", "Use(o is string { Length: 1 });")]
    public void PropertyPatternOnOneLineIsJoined(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the brace of a property pattern on one line joins the line of the type in front of it in a pattern combination, in front
    /// of a name, in a lambda, and between two elements
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(o is string\n                { Length: 1 } or List<int>\n                { Count: 1 });", "Use(o is string { Length: 1 } or List<int> { Count: 1 });")]
    [DataRow("Use(o is string\n                { Length: 1 } text);", "Use(o is string { Length: 1 } text);")]
    [DataRow("Use(items.Any(x => x is string\n                { Length: 1 }));", "Use(items.Any(x => x is string { Length: 1 }));")]
    [DataRow("Use(1, o is string\n                { Length: 1 }, 2);", "Use(1, o is string { Length: 1 }, 2);")]
    public void PropertyPatternOnOneLineIsJoinedWhereverItStands(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the brace of a property pattern that a line break inside it spreads keeps its own line
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(o is string\n                { Length: >\n                    1 });", "Use(o is string\n              {\n                  Length: > 1\n              });")]
    [DataRow("Use(o is string\n                { Length:\n                    1 });", "Use(o is string\n              {\n                  Length:\n                      1\n              });")]
    public void PropertyPatternSpreadByALineBreakInsideItKeepsItsOwnLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the same line breaks stay between the delimiters of a construct inside the element and outside a list
    /// element
    /// </summary>
    /// <param name="input">Statement, laid out as the formatter lays it out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(() =>\n            {\n                return a\n                    switch\n                       {\n                           _ => 1\n                       };\n            });")]
    [DataRow("Use(new\n            {\n                A = a\n                    switch\n                    {\n                        _ => 1\n                    }\n            });")]
    [DataRow("Use(a switch\n            {\n                _ => b\n                    switch\n                     {\n                         _ => 1\n                     }\n            });")]
    [DataRow("Use(from i in items\n            select i\n                switch\n                   {\n                       _ => 1\n                   });")]
    [DataRow("return a\n            switch\n               {\n                   _ => 1\n               };")]
    [DataRow("if (a is string\n            { Length: 1 })\n        {\n        }")]
    public void LineBreakBetweenTheDelimitersOrOutsideAListElementStays(string input)
    {
        AssertRuleResult(InMethod(input));
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text in front of <c>switch</c> keeps the line and its column
    /// </summary>
    /// <param name="input">Statement, laid out as the formatter lays it out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("Use(a // c\n            switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a /* c */\n            switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n            /* c */ switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n\n            // c\n            switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n\n            /** c */\n            switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n#pragma warning disable CS0168\n            switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n#if X\n#endif\n            switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(a\n#if X\n            { }\n#endif\n            switch\n            {\n                _ => 1\n            });")]
    public void CommentOrDirectiveInFrontOfSwitchKeepsTheLine(string input)
    {
        AssertRuleResult(InMethod(input));
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text in front of the brace of a one-line property pattern keeps the line and its
    /// column
    /// </summary>
    /// <param name="input">Statement, laid out as the formatter lays it out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("Use(o is string // c\n            { Length: 1 });")]
    [DataRow("Use(o is string /* c */\n            { Length: 1 });")]
    [DataRow("Use(o is string\n            /* c */ { Length: 1 });")]
    [DataRow("Use(o is string\n\n            // c\n            { Length: 1 });")]
    [DataRow("Use(o is string\n\n            /** c */\n            { Length: 1 });")]
    [DataRow("Use(o is string\n#pragma warning disable CS0168\n            { Length: 1 });")]
    [DataRow("Use(o is string\n#if X\n#endif\n            { Length: 1 });")]
    [DataRow("Use(o is string\n#if X\n            { }\n#endif\n            { Length: 1 });")]
    public void CommentOrDirectiveInFrontOfAPropertyPatternKeepsTheLine(string input)
    {
        AssertRuleResult(InMethod(input));
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text in front of the brace of a one-line array initializer keeps the line and its
    /// column
    /// </summary>
    /// <param name="input">Statement, laid out as the formatter lays it out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("Use(new[] // c\n            { 1 });")]
    [DataRow("Use(new[] /* c */\n            { 1 });")]
    [DataRow("Use(new[]\n            /* c */ { 1 });")]
    [DataRow("Use(new[]\n\n            // c\n            { 1 });")]
    [DataRow("Use(new[]\n\n            /** c */\n            { 1 });")]
    [DataRow("Use(new[]\n#pragma warning disable CS0168\n            { 1 });")]
    [DataRow("Use(new[]\n#if X\n#endif\n            { 1 });")]
    [DataRow("Use(new[]\n#if X\n            { }\n#endif\n            { 1 });")]
    public void CommentOrDirectiveInFrontOfAnArrayInitializerKeepsTheLine(string input)
    {
        AssertRuleResult(InMethod(input));
    }

    /// <summary>
    /// Verifies that only the gap in front of <c>switch</c> is joined when a comment stands behind it
    /// </summary>
    /// <param name="input">Statement</param>
    /// <param name="expected">Statement after formatting</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("Use(a\n            switch /* c */\n            {\n                _ => 1\n            });", "Use(a switch /* c */\n            {\n                _ => 1\n            });")]
    public void CommentBehindTheJoinedSwitchKeepsTheBraceOnItsLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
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