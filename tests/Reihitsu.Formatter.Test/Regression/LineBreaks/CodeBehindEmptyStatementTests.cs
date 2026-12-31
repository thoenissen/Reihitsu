using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests that code behind an empty statement starts its own line, in a block, in a switch section, and in top-level code, and that
/// an empty statement behind another statement stays on that statement's line
/// </summary>
[TestClass]
public class CodeBehindEmptyStatementTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the FMT-BREAK-006 example of code behind an empty statement: an expression statement, one behind a comment, a block, a local
    /// function with and without an attribute list, and the statement of a switch section start their own lines, while the empty
    /// statement stays behind the statement or label in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("FMT-BREAK-035")]
    public void SpecExampleCodeBehindAnEmptyStatementStartsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     i++; ;
                                     i++; ; i--;
                                     ; /* c */ i++;
                                     ; { i--; }

                                     ; [A]
                                     void L()
                                     {
                                     }

                                     ; void N()
                                     {
                                     }

                                     switch (i)
                                     {
                                         case 1: ; break;
                                     }
                                 }
                             }

                             class AAttribute : System.Attribute;
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        i++;;
                                        i++;;
                                        i--;
                                        ; /* c */
                                        i++;
                                        ;
                                        {
                                            i--;
                                        }

                                        ;
                                        [A]
                                        void L()
                                        {
                                        }

                                        ;
                                        void N()
                                        {
                                        }

                                        switch (i)
                                        {
                                            case 1: ;
                                                break;
                                        }
                                    }
                                }

                                class AAttribute : System.Attribute;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-006 example of empty statements in a row: they stay on one line, only other code behind them starts its
    /// own line, and two that stand on lines of their own stay there, in a block and in a switch section
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("FMT-BREAK-035")]
    public void SpecExampleEmptyStatementsInARowStayTogether()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     ; ;
                                     i++; ; ;
                                     i--; ; ; i++;
                                     ;
                                     ;

                                     switch (i)
                                     {
                                         case 1:
                                             i++; ; ; break;
                                         case 2: ; ; break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        ;;
                                        i++;;;
                                        i--;;;
                                        i++;
                                        ;
                                        ;

                                        switch (i)
                                        {
                                            case 1:
                                                {
                                                    i++;;;
                                                }
                                                break;

                                            case 2:
                                                {
                                                    ;;
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-006 example of empty top-level statements in a row, in front of a statement and of a type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("FMT-BREAK-007")]
    public void SpecExampleEmptyTopLevelStatementsInARowStayTogether()
    {
        // Arrange
        const string input = """
                             using System;

                             Console.WriteLine("a"); ; ;
                             Console.WriteLine("b"); ; ; Console.WriteLine("c");
                             ; ; class C;
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine("a");;;
                                Console.WriteLine("b");;;
                                Console.WriteLine("c");
                                ;;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-007 example: a type behind an empty top-level statement starts its own line with a blank line above it,
    /// and the empty statement stays behind the statement in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-007")]
    [Requirement("FMT-BLANK-021")]
    public void SpecExampleTypeBehindAnEmptyTopLevelStatementStartsItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             Console.WriteLine("a"); ; class C { int _a; }
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine("a");;

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening brace of a block behind an empty statement starts its own line in one run, for a block that holds an
    /// <c>if</c> statement, one that holds a switch statement, and one behind a comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void BlockBehindAnEmptyStatementStartsItsLineWhateverItHolds()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     ; { if (i == 1) { i--; } }
                                     i++;
                                     ; { switch (i) { case 1: i--; break; } }
                                     ; /* c */ { i++; }
                                     ; { }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        ;
                                        {
                                            if (i == 1)
                                            {
                                                i--;
                                            }
                                        }

                                        i++;
                                        ;
                                        {
                                            switch (i)
                                            {
                                                case 1:
                                                    i--;
                                                    break;
                                            }
                                        }

                                        ; /* c */
                                        {
                                            i++;
                                        }

                                        ;
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the code behind an empty statement of a switch section starts its own line where the section gets braces, in front
    /// of a statement, in front of a block, and behind a block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("FMT-BREAK-035")]
    public void CodeBehindAnEmptyStatementStartsItsLineInABracedSwitchSection()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case 1: ; i++; break;
                                         case 2: ; { i++; } break;
                                         case 3: { i++; } ; break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case 1:
                                                {
                                                    ;
                                                    i++;
                                                }
                                                break;

                                            case 2:
                                                {
                                                    ;
                                                    {
                                                        i++;
                                                    }
                                                }
                                                break;

                                            case 3:
                                                {
                                                    i++;
                                                }

                                                ;
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the empty statements that are no statement of the list: behind the empty statement of a label, an empty statement of the list
    /// stays, while the empty body of a loop is braced, so the empty statement of the list behind it starts its own line below a blank line.
    /// The statement behind either one starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("FMT-STRUCT-001")]
    public void EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i, bool b)
                                 {
                                     goto y;
                                     y: ; ; i++;
                                     while (b) ; ; i++;
                                     for (;;) { ; i++; }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i, bool b)
                                    {
                                        goto y;
                                        y: ;;
                                        i++;

                                        while (b)
                                        {
                                            ;
                                        }

                                        ;
                                        i++;

                                        for (;;)
                                        {
                                            ;
                                            i++;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> and a <c>/** */</c> comment between an empty statement and a local function stay behind the empty
    /// statement, in front of an attribute list as well, that a <c>//</c> comment there keeps its line, and that an empty statement in
    /// disabled text is left as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void CommentBehindAnEmptyStatementStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     ; /** d */ void Q()
                                     {
                                     }

                                     ; /* d */ [A] void S()
                                     {
                                     }

                                     ; // c
                                     i++;
                                     ;
                             #if NEVER
                                     ; i++;
                             #endif
                                     i++;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        ; /** d */
                                        void Q()
                                        {
                                        }

                                        ; /* d */
                                        [A]
                                        void S()
                                        {
                                        }

                                        ; // c
                                        i++;
                                        ;
                                #if NEVER
                                        ; i++;
                                #endif
                                        i++;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment between an empty top-level statement and a type stays behind the empty statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-007")]
    public void OrdinaryCommentInFrontOfATypeStaysBehindTheEmptyTopLevelStatement()
    {
        // Arrange
        const string input = """
                             int i = 0;
                             i++; ; /* c */ class C { int _a; }
                             """;
        const string expected = """
                                int i = 0;
                                i++;; /* c */

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a documentation comment between an empty top-level statement and the type it documents goes with the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-007")]
    public void DocumentationCommentInFrontOfATypeStartsTheLineOfTheTypeBehindAnEmptyTopLevelStatement()
    {
        // Arrange
        const string input = """
                             int i = 0;
                             i++; ; /** <summary>C</summary> */ class C { int _a; }
                             """;
        const string expected = """
                                int i = 0;
                                i++;;

                                /** <summary>C</summary> */ class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every kind of declaration behind an empty top-level statement starts its own line with a blank line above it
    /// </summary>
    /// <param name="declaration">The declaration behind the empty statement</param>
    /// <param name="lineStart">The text the declaration's first line starts with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-007")]
    [DataRow("class D;", "class D;", DisplayName = "Class")]
    [DataRow("[A] class D;", "[A]", DisplayName = "Class with an attribute list")]
    [DataRow("record D;", "record D;", DisplayName = "Record")]
    [DataRow("enum D { V }", "enum D", DisplayName = "Enum")]
    [DataRow("interface D { }", "interface D", DisplayName = "Interface")]
    [DataRow("delegate void D();", "delegate void D();", DisplayName = "Delegate")]
    [DataRow("namespace D { }", "namespace D", DisplayName = "Namespace")]
    public void EveryDeclarationBehindAnEmptyTopLevelStatementStartsItsLine(string declaration, string lineStart)
    {
        AssertBlankLinesAbove($"int i = 0;\ni++; ; {declaration}", ("i++;;", false), (lineStart, true));
    }

    /// <summary>
    /// Verifies that a type behind an empty top-level statement starts its own line also where no statement stands in front of the
    /// empty one, but a using directive, an extern alias directive, or an attribute list of the file
    /// </summary>
    /// <param name="source">The source text, with everything on one line</param>
    /// <param name="linesInFront">The lines in front of the type</param>
    [TestMethod]
    [Requirement("FMT-BREAK-007")]
    [DataRow("using System; ; class C { int _a; }", "using System;;", DisplayName = "Using directive")]
    [DataRow("extern alias X; ; class C { int _a; }", "extern alias X;;", DisplayName = "Extern alias directive")]
    [DataRow("[assembly: A] ; class C { int _a; }", "[assembly: A]\n\n;", DisplayName = "Attribute list of the file")]
    public void TypeBehindAnEmptyTopLevelStatementThatFollowsADirectiveStartsItsLine(string source, string linesInFront)
    {
        AssertRuleResult(source, $"{linesInFront}\n\nclass C\n{{\n    int _a;\n}}");
    }

    /// <summary>
    /// Verifies that the statement behind an empty statement starts its own line in the block of an accessor, an event accessor, a constructor,
    /// a finalizer, and an operator
    /// </summary>
    /// <param name="member">The member that holds the block</param>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [DataRow("int P { get { F(); ; G(); return 1; } }", DisplayName = "Accessor")]
    [DataRow("event Action E { add { F(); ; G(); } remove { } }", DisplayName = "Event accessor")]
    [DataRow("C() { F(); ; G(); }", DisplayName = "Constructor")]
    [DataRow("~C() { F(); ; G(); }", DisplayName = "Finalizer")]
    [DataRow("public static C operator +(C a, C b) { F(); ; G(); return a; }", DisplayName = "Operator")]
    public void StatementBehindAnEmptyStatementStartsItsLineInTheBlockOfAMember(string member)
    {
        AssertLineBreakIsKept($"using System;\n\nclass C\n{{\n    {member}\n}}", "F();;", "G();");
    }

    /// <summary>
    /// Verifies that the statement behind an empty statement starts its own line in the block of a <c>try</c>, a <c>catch</c>, a <c>finally</c>, and a
    /// <c>do</c> statement
    /// </summary>
    /// <param name="member">The member that holds the block</param>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [DataRow("void M() { try { F(); ; G(); } finally { } }", DisplayName = "Try")]
    [DataRow("void M() { try { } catch { F(); ; G(); } }", DisplayName = "Catch")]
    [DataRow("void M() { try { } finally { F(); ; G(); } }", DisplayName = "Finally")]
    [DataRow("void M(bool b) { do { F(); ; G(); } while (b); }", DisplayName = "Do")]
    public void StatementBehindAnEmptyStatementStartsItsLineInTheBlockOfAStatement(string member)
    {
        AssertLineBreakIsKept($"using System;\n\nclass C\n{{\n    {member}\n}}", "F();;", "G();");
    }

    /// <summary>
    /// Verifies that the statement behind an empty statement starts its own line in the block of a lambda and of an anonymous method, also where
    /// the lambda stands in an object or array initializer, an anonymous object, or a switch arm
    /// </summary>
    /// <param name="member">The member that holds the block</param>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [DataRow("Action _a = () => { F(); ; G(); };", DisplayName = "Lambda")]
    [DataRow("Action _a = delegate { F(); ; G(); };", DisplayName = "Anonymous method")]
    [DataRow("D _d = new D { X = () => { F(); ; G(); } };", DisplayName = "Object initializer")]
    [DataRow("Action[] _a = { () => { F(); ; G(); } };", DisplayName = "Array initializer")]
    [DataRow("object _o = new { X = (Action)(() => { F(); ; G(); }) };", DisplayName = "Anonymous object")]
    [DataRow("Action M(int i) => i switch { 1 => () => { F(); ; G(); }, _ => null };", DisplayName = "Switch arm")]
    public void StatementBehindAnEmptyStatementStartsItsLineInTheBlockOfAnAnonymousFunction(string member)
    {
        AssertLineBreakIsKept($"using System;\n\nclass C\n{{\n    {member}\n}}", "F();;", "G();");
    }

    /// <summary>
    /// Verifies that the statement behind an empty statement on a line indented with a tab starts its own line, under LF and CRLF
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void StatementBehindAnEmptyStatementOnALineIndentedWithATabStartsItsLine()
    {
        AssertRuleResult("class C\n{\n\tvoid M(int i)\n\t{\n\t\t; i++;\n\t}\n}",
                         "class C\n{\n    void M(int i)\n    {\n        ;\n        i++;\n    }\n}");
    }

    /// <summary>
    /// Verifies that the statements of a lambda's block in an interpolation of a non-verbatim string before C# 11, which cannot hold
    /// a line break, stay on their line behind an empty statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void StatementBehindAnEmptyStatementStaysInAnInterpolationThatCannotHoldALineBreak()
    {
        AssertRuleResult(CreateInterpolation("$\"{F(() => { G();; i++; return 1; })}\""),
                         parseOptions: new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies the other side: in an interpolation that can hold a line break, the statement behind an empty statement starts its
    /// own line
    /// </summary>
    /// <param name="interpolatedString">The interpolated string that holds the block</param>
    /// <param name="languageVersion">The language version of the source</param>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [DataRow("$\"{F(() => { G(); ; i++; return 1; })}\"", LanguageVersion.CSharp11, DisplayName = "Non-verbatim string from C# 11")]
    [DataRow("$@\"{F(() => { G(); ; i++; return 1; })}\"", LanguageVersion.CSharp10, DisplayName = "Verbatim string")]
    [DataRow("$\"\"\"{F(() => { G(); ; i++; return 1; })}\"\"\"", LanguageVersion.CSharp11, DisplayName = "Raw string")]
    public void StatementBehindAnEmptyStatementStartsItsLineInAnInterpolationThatCanHoldALineBreak(string interpolatedString,
                                                                                                   LanguageVersion languageVersion)
    {
        AssertLineBreakIsKept(CreateInterpolation(interpolatedString), "G();;", "i++;", new CSharpParseOptions(languageVersion));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Builds a class with one method that assigns the given interpolated string
    /// </summary>
    /// <param name="interpolatedString">The interpolated string</param>
    /// <returns>The source text</returns>
    private static string CreateInterpolation(string interpolatedString)
    {
        return $"class C\n{{\n    void M(int i)\n    {{\n        var s = {interpolatedString};\n    }}\n}}";
    }

    #endregion // Methods
}