using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// Full-pipeline tests for the column of a semicolon that FMT-STRUCT-031 keeps behind a declaration's closing brace: its line,
/// and a comment in front of it on that line, begin in the column of the closing brace's line, under LF and CRLF line endings
/// and stable on a second pass
/// </summary>
[TestClass]
public class KeptDeclarationSemicolonColumnTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-INDENT-040 nested in a namespace and a class, parsed without a symbol <c>X</c>: the kept
    /// semicolon of the nested class stands in the column of that class's closing brace, and the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void SpecificationExampleOfKeptSemicolonNestedInANamespaceAndAClassIsLeftUnchanged()
    {
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                             #if X
                                     int _x = 1
                             #else
                                     class E
                                     {
                                         int _y;
                                     }
                             #endif
                                     ;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the example of FMT-INDENT-040 for a kept semicolon, and a comment in front of one, written one or two levels
    /// deeper than the closing brace: both lines begin in the brace's column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void SpecificationExampleOfKeptSemicolonWrittenDeeperMovesToTheBracesColumn()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             #if X
                             class D
                             #endif
                                 ;

                             class B
                             {
                                 int _x;
                             }
                             #if X
                             class E
                             #endif
                                     /* c */ ;
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }
                                #if X
                                class D
                                #endif
                                ;

                                class B
                                {
                                    int _x;
                                }
                                #if X
                                class E
                                #endif
                                /* c */ ;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a kept semicolon written shallower than the closing brace of a nested class moves to the column of that
    /// brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void KeptSemicolonWrittenShallowerThanANestedBraceMovesToItsColumn()
    {
        const string input = """
                             class O
                             {
                                 class A
                                 {
                                     int _x;
                                 }
                             #if X
                                 class D
                             #endif
                             ;
                             }
                             """;
        const string expected = """
                                class O
                                {
                                    class A
                                    {
                                        int _x;
                                    }
                                #if X
                                    class D
                                #endif
                                    ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a semicolon kept by a conditional directive inside a nested class, written deeper, moves to the column of
    /// that class's closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void SemicolonKeptByADirectiveInsideTheDeclarationWrittenDeeperMovesToTheBracesColumn()
    {
        const string input = """
                             class O
                             {
                                 class A
                                 {
                             #if !X
                                     int _x;
                             #endif
                                 }
                                         ;
                             }
                             """;
        const string expected = """
                                class O
                                {
                                    class A
                                    {
                                #if !X
                                        int _x;
                                #endif
                                    }
                                    ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a kept semicolon behind the closing brace of an extension block, written deeper, moves to the column of
    /// that brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void KeptSemicolonOfAnExtensionBlockWrittenDeeperMovesToItsBracesColumn()
    {
        const string input = """
                             static class S
                             {
                                 extension(int i)
                                 {
                                     public int M()
                                     {
                                         return i;
                                     }
                                 }
                             #if X
                                 public static int N() => 1
                             #endif
                                         ;
                             }
                             """;
        const string expected = """
                                static class S
                                {
                                    extension(int i)
                                    {
                                        public int M()
                                        {
                                            return i;
                                        }
                                    }
                                #if X
                                    public static int N() => 1
                                #endif
                                    ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a kept semicolon in a file-scoped namespace, written deeper, moves to the column of the class's closing
    /// brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void KeptSemicolonInAFileScopedNamespaceWrittenDeeperMovesToTheBracesColumn()
    {
        const string input = """
                             namespace N;

                             class A
                             {
                                 int _x;
                             }
                             #if X
                             class D
                             #endif
                                 ;
                             """;
        const string expected = """
                                namespace N;

                                class A
                                {
                                    int _x;
                                }
                                #if X
                                class D
                                #endif
                                ;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind a kept semicolon on its line stays behind it when the semicolon moves to the brace's
    /// column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-040")]
    public void CommentBehindAKeptSemicolonStaysBehindItWhenItMoves()
    {
        const string input = """
                             namespace N
                             {
                                 class A
                                 {
                                     int _x;
                                 }
                             #if X
                                 class D
                             #endif
                                         ; // c
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _x;
                                    }
                                #if X
                                    class D
                                #endif
                                    ; // c
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}