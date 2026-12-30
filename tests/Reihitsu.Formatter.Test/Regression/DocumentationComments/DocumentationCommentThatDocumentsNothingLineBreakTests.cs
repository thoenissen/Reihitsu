using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests for the line breaks next to a <c>///</c> or <c>/** */</c> comment that documents nothing: the code
/// behind the comment starts a new line where a requirement asks for one, and the comment wraps nothing itself
/// </summary>
[TestClass]
public class DocumentationCommentThatDocumentsNothingLineBreakTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-BREAK-003: a delimited comment behind a block's opening brace stays on the brace's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-003")]
    public void CommentBehindABlocksOpeningBraceStaysOnTheBracesLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M() /* c */ {
                                     Foo();
                                 }

                                 void O() { /* c */ }

                                 void P() { /** d */ Foo(); }

                                 void Foo()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M() /* c */
                                    {
                                        Foo();
                                    }

                                    void O()
                                    { /* c */
                                    }

                                    void P()
                                    { /** d */
                                        Foo();
                                    }

                                    void Foo()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-006: a statement behind a delimited comment starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void StatementBehindACommentStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     a++;
                                     ; return a;
                                 }

                                 void N(bool a)
                                 {
                                     if (a) { } ;
                                 }

                                 int O(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             ; return 1;
                                         default:
                                             return 0;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                        ;

                                        return a;
                                    }

                                    void N(bool a)
                                    {
                                        if (a)
                                        {
                                        }

                                        ;
                                    }

                                    int O(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    ;

                                                    return 1;
                                                }

                                            default:
                                                {
                                                    return 0;
                                                }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-033: a comment behind the switch's brace or the previous section's last statement
    /// stays there, and the section starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-033")]
    public void SwitchSectionBehindACommentStartsTheNextLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     switch (x)
                                     { /** a */ case 1:
                                             return 1; /** b */ case 2:
                                             return 2; /* c */ /** d */ case 3:
                                             return 3; /** e */ case 4:
                                             return 4; /// f
                                         default:
                                             break; /** g */ case 5:
                                             break;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x)
                                        { /** a */
                                            case 1:
                                                return 1; /** b */
                                            case 2:
                                                return 2; /* c */ /** d */
                                            case 3:
                                                return 3; /** e */
                                            case 4:
                                                return 4; /// f
                                            default:
                                                break; /** g */

                                            case 5:
                                                break;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of FMT-BREAK-033: a delimited comment that starts its own line keeps the section's label behind
    /// it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-033")]
    public void SwitchSectionBehindACommentThatStartsItsLineStaysThere()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             return 1;

                                         /** d */ case 2:
                                             return 2;
                                     }

                                     return 0;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-034: several comments behind a label stay on its line in front of the next label,
    /// whatever their kinds and order
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-034")]
    public void SeveralCommentsBehindALabelStayInFrontOfTheNextLabel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* c */ /** d */ case 2:
                                             A();
                                             break;

                                         case 3: /** a */ /** b */ case 4:
                                             A();
                                             break;

                                         case 5: /** a */ case 6: /// c
                                         case 7:
                                             A();
                                             break;
                                     }
                                 }

                                 void A()
                                 {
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
                                            case 1: /* c */ /** d */
                                            case 2:
                                                A();
                                                break;

                                            case 3: /** a */ /** b */
                                            case 4:
                                                A();
                                                break;

                                            case 5: /** a */
                                            case 6: /// c
                                            case 7:
                                                A();
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-035: several comments behind a label stay on its line in front of the first statement,
    /// whatever their kinds and order
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-035")]
    public void SeveralCommentsBehindALabelStayInFrontOfTheFirstStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* c */ /** d */ A();
                                             break;

                                         case 2: /** d */ /* c */ A();
                                             break;

                                         case 3: /// e
                                             break;
                                     }
                                 }

                                 void A()
                                 {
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
                                            case 1: /* c */ /** d */
                                                A();
                                                break;

                                            case 2: /** d */ /* c */
                                                A();
                                                break;

                                            case 3: /// e
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind a header, and behind the body of a <c>do</c>, stays on its line when the body gets braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void CommentNextToABracedBodyStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                     while (a) /** c */ a = false;
                                     do a = false; /** d */ while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        while (a) /** c */
                                        {
                                            a = false;
                                        }

                                        do
                                        {
                                            a = false; /** d */
                                        }
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-012: a comment behind a comma moves with a comma that starts a line and wraps no list
    /// that stands on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    public void CommentBehindAnArgumentsCommaStaysBehindTheComma()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void Foo(int a, int b, int c)
                                 {
                                     Foo(1
                                         , /** a */ 2, 3);
                                     Foo(1
                                         , /// b
                                         2, 3);
                                     Foo(1, /** c */ 2,
                                         3);
                                     Foo(1, /** d */ 2, 3);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void Foo(int a, int b, int c)
                                    {
                                        Foo(1, /** a */
                                            2,
                                            3);
                                        Foo(1, /// b
                                            2,
                                            3);
                                        Foo(1, /** c */
                                            2,
                                            3);
                                        Foo(1, /** d */ 2, 3);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-038: a comment behind a comma of an object initializer stays behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    public void CommentBehindAnInitializersCommaStaysBehindTheComma()
    {
        // Arrange
        const string input = """
                             class D
                             {
                                 public int X;
                                 public int Y;
                                 public int Z;
                             }

                             class C
                             {
                                 object M()
                                 {
                                     return new D
                                            {
                                                X = 3
                                                , /** c */ Y = 4, /** d */ Z = 5
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class D
                                {
                                    public int X;
                                    public int Y;
                                    public int Z;
                                }

                                class C
                                {
                                    object M()
                                    {
                                        return new D
                                               {
                                                   X = 3, /** c */
                                                   Y = 4, /** d */
                                                   Z = 5
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-075: a comment behind a comma of an <c>orderby</c> clause wraps nothing, whether the
    /// comma ends or starts its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    public void CommentBehindAnOrderByCommaWrapsNothing()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var q = from y in xs
                                             orderby y, /** c */ -y, y + 2
                                             select y;
                                     var r = from y in xs
                                             orderby y
                                                     , /** c */ -y
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var q = from y in xs
                                                orderby y, /** c */ -y, y + 2
                                                select y;
                                        var r = from y in xs
                                                orderby y, /** c */ -y
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a statement behind a documentation comment on one line starts its
    /// own line, and the comment stays behind the code in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void SpecExampleStatementBehindADocumentationCommentOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     A(); /** x */ B();
                                     a++; /** z */ return a;
                                 }

                                 void A() { /** p */ B(); }

                                 void B()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        A(); /** x */
                                        B();
                                        a++; /** z */

                                        return a;
                                    }

                                    void A()
                                    { /** p */
                                        B();
                                    }

                                    void B()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}