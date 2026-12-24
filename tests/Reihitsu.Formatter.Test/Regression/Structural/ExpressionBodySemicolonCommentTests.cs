using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for comments behind the <c>;</c> of an expression body: in a member the formatter converts, they follow
/// the closing brace of the created block, and in a member that keeps its expression body, they stay behind the <c>;</c>
/// </summary>
[TestClass]
public class ExpressionBodySemicolonCommentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specified example: the comments behind the <c>;</c> of three converted methods follow the created closing
    /// brace, with the space between two of them kept, while a comment on a line of its own stays above the next member and a
    /// property keeps its expression body and the comment behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-PIPE-013")]
    public void CommentsBehindTheSemicolonFollowTheCreatedClosingBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int Get() => 42; // why

                                 void Run() => Sum(1,
                                                   2); /* a */ // b

                                 int Sum(int a, int b) => a + b; /* c */ int _x;

                                 int P => _x; // p

                                 int Next() => 1;
                                 // about Last
                                 int Last() => 2;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int Get()
                                    {
                                        return 42;
                                    } // why

                                    void Run()
                                    {
                                        Sum(1,
                                            2);
                                    } /* a */ // b

                                    int Sum(int a, int b)
                                    {
                                        return a + b;
                                    } /* c */

                                    int _x;

                                    int P => _x; // p

                                    int Next()
                                    {
                                        return 1;
                                    }

                                    // about Last
                                    int Last()
                                    {
                                        return 2;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specified example: a documentation comment behind the <c>;</c> in front of a member moves above that member,
    /// and one in front of the closing brace of the type stays behind the created closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-003")]
    public void DelimitedDocumentationCommentsBehindTheSemicolonArePlacedByTheTokenBehindThem()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int First() => 1; /** about Last */
                                 int Last() => 2; /** stray */
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int First()
                                    {
                                        return 1;
                                    }

                                    /** about Last */
                                    int Last()
                                    {
                                        return 2;
                                    } /** stray */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the single-line form: a <c>///</c> comment behind the <c>;</c> in front of a member moves above that member, and
    /// one in front of the closing brace of the type stays behind the created closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-003")]
    public void SingleLineDocumentationCommentsBehindTheSemicolonArePlacedByTheTokenBehindThem()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int First() => 1; /// <inheritdoc/>
                                 int Last() => 2; /// stray
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int First()
                                    {
                                        return 1;
                                    }

                                    /// <inheritdoc/>
                                    int Last()
                                    {
                                        return 2;
                                    } /// stray
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specified example: several spaces in front of a comment behind the <c>;</c> stay as written in front of the
    /// same comment behind the created closing brace, and a comment that touches the <c>;</c> gets one space there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-STRUCT-026")]
    [Requirement("FMT-SPACE-046")]
    public void SpacesInFrontOfTheCommentsBehindTheSemicolonStayAndAMissingSpaceIsInserted()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int A() => 1;    // x

                                 int B() => 2;// y
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int A()
                                    {
                                        return 1;
                                    }    // x

                                    int B()
                                    {
                                        return 2;
                                    } // y
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the <c>;</c> follows the created closing brace for the other kinds of type members the
    /// formatter converts, and for a <c>throw</c> expression
    /// </summary>
    /// <param name="signature">The member in front of its arrow</param>
    /// <param name="expression">The expression of the body</param>
    /// <param name="statement">The statement of the created block</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [DataRow("C()", "Run()", "Run();", DisplayName = "Constructor")]
    [DataRow("static C()", "Run()", "Run();", DisplayName = "Static constructor")]
    [DataRow("C(int a)\n        : this()", "Run()", "Run();", DisplayName = "Constructor with an initializer")]
    [DataRow("~C()", "Run()", "Run();", DisplayName = "Finalizer")]
    [DataRow("public static C operator +(C a, C b)", "a", "return a;", DisplayName = "Operator")]
    [DataRow("public static implicit operator int(C c)", "0", "return 0;", DisplayName = "Conversion operator")]
    [DataRow("int Get()", "throw new System.Exception()", "throw new System.Exception();", DisplayName = "Method that throws")]
    public void CommentBehindTheSemicolonOfEveryConvertedMemberFollowsTheCreatedClosingBrace(string signature, string expression, string statement)
    {
        // Arrange
        var input = $"class C\n{{\n    {signature} => {expression}; // c\n}}";
        var expected = $"class C\n{{\n    {signature}\n    {{\n        {statement}\n    }} // c\n}}";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the text behind the <c>;</c> moves behind the created closing brace as written, whatever form its comments
    /// have: comments that only look like documentation comments, a comment over two lines, and a tab in front of a comment,
    /// which becomes four spaces as everywhere
    /// </summary>
    /// <param name="trailing">The text behind the <c>;</c></param>
    /// <param name="expectedTrailing">The expected text behind the created closing brace</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [DataRow(" /**/ /***/", " /**/ /***/", DisplayName = "Empty delimited comments")]
    [DataRow(" //// c", " //// c", DisplayName = "Comment with four slashes")]
    [DataRow(" /* a\n       b */", " /* a\n       b */", DisplayName = "Comment over two lines")]
    [DataRow(" /* a\n       b */ // c", " /* a\n       b */ // c", DisplayName = "Comment over two lines with a comment behind it")]
    [DataRow("\t// c", "    // c", DisplayName = "Tab in front of the comment")]
    public void EveryFormOfCommentBehindTheSemicolonFollowsTheCreatedClosingBrace(string trailing, string expectedTrailing)
    {
        // Arrange
        var input = $"class C\n{{\n    int Get() => 1;{trailing}\n}}";
        var expected = $"class C\n{{\n    int Get()\n    {{\n        return 1;\n    }}{expectedTrailing}\n}}";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies local functions: a comment that ends the line of the <c>;</c> and one with a statement behind it on the line both
    /// follow the created closing brace, and the statement starts a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    public void CommentsBehindTheSemicolonOfLocalFunctionsFollowTheCreatedClosingBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M()
                                 {
                                     int First() => 1; // a

                                     int Second() => 2; /* b */ return First() + Second();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M()
                                    {
                                        int First()
                                        {
                                            return 1;
                                        } // a

                                        int Second()
                                        {
                                            return 2;
                                        } /* b */

                                        return First() + Second();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment between the <c>;</c> and the closing brace of the type on one line follows the created closing
    /// brace, and the brace of the type starts a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    public void CommentInFrontOfTheClosingBraceOfTheTypeFollowsTheCreatedClosingBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int Get() => 1; /* c */ }
                             """;
        const string expected = """
                                class C
                                {
                                    int Get()
                                    {
                                        return 1;
                                    } /* c */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies both sides of the <c>;</c> in one member: a directive or a balanced conditional group in front of it travels into
    /// the created statement, while the comment behind it follows the created closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-STRUCT-007")]
    public void CommentBehindTheSemicolonLeavesTheStatementThatTakesTheDirectiveInFrontOfIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int First() => 1
                             #pragma warning disable CS0168
                                     ; // a

                                 int Second() => 2
                             #if DEBUG
                                     + 3
                             #endif
                                     ; // b
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int First()
                                    {
                                        return 1
                                #pragma warning disable CS0168
                                            ;
                                    } // a

                                    int Second()
                                    {
                                        return 2
                                #if DEBUG
                                        + 3
                                #endif
                                            ;
                                    } // b
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a method that keeps its expression body, because the conditional group in it ends behind the <c>;</c>, keeps
    /// the comment behind the <c>;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-STRUCT-007")]
    public void CommentBehindTheSemicolonOfAMethodThatKeepsItsExpressionBodyStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int Get() => 1
                             #if DEBUG
                                              + 2; // a
                             #else
                                              + 3; // b
                             #endif
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an indexer, an accessor, and a field with a lambda keep the arrow and the comment behind the <c>;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    public void CommentsBehindTheSemicolonOfMembersTheFormatterDoesNotConvertStay()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 System.Func<int> _get = () => 1; // f

                                 int this[int index] => index; // i

                                 int P
                                 {
                                     get => _get(); // g
                                     set => _get = () => value; // s
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the comment behind the <c>;</c> of a local function in a switch section the formatter braces follows the
    /// closing brace of the local function, inside the braces of the section
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("FMT-PIPE-013")]
    public void CommentBehindALocalFunctionInABracedSwitchSectionStaysInsideTheSection()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             int Get() => 1; // h
                                             Run(Get());
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    int Get()
                                                    {
                                                        return 1;
                                                    } // h

                                                    Run(Get());
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}