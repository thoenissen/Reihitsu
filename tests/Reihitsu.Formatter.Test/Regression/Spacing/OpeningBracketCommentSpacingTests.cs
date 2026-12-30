using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space between a comment that follows an opening bracket or a <c>-&gt;</c> and the token behind the
/// comment: exactly one, unless the token behind the comment takes no space in front of it
/// </summary>
[TestClass]
public class OpeningBracketCommentSpacingTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// Parse options of the language version that has collection arguments and extension blocks
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment behind an opening bracket is followed by exactly one space, whatever space the
    /// author wrote there, in declarations, attribute lists, calls, type arguments, tuples, patterns, and statement headers
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    public void SpecExampleCommentBehindAnOpeningBracketIsFollowedByOneSpace()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class A : Attribute;

                             class C
                             {
                                 [/* c */ Obsolete]
                                 int M(/* c */ [A] int a, int b = 0)
                                 {
                                     return a;
                                 }

                                 int N(/* c */int a)
                                 {
                                     return a;
                                 }

                                 int this[/* c */ int a] => a;

                                 void O</* c */ T>(int a, int[] b, Func<int, int> f)
                                 {
                                     O<int>(/* name */a, b, f);
                                     M(/* c */   a);
                                     M( /* c */ a);
                                     M(/* one *//* two */a);
                                     N(b[/* c */ a]);
                                     N((/* c */ a + 1) * 2);
                                     O</* c */ int>(1, b, /* c */ static (int x) => x);
                                     O<int>(1, [/* c */ 1, 2], f);

                                     var t = (/* c */ a, 2);
                                     var u = b[/* c */ ..2];
                                     var v = f is (/* c */{ });

                                     if (/* c */ a > 1)
                                     {
                                         M(1);
                                     }
                                 }

                                 void P(Func<int, int> f)
                                 {
                                     P(/* lead */ static (int x) => x + 1);
                                     P(/* lead */static (int x) => x + 1);
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class A : Attribute;

                                class C
                                {
                                    [/* c */ Obsolete]
                                    int M(/* c */ [A] int a, int b = 0)
                                    {
                                        return a;
                                    }

                                    int N(/* c */ int a)
                                    {
                                        return a;
                                    }

                                    int this[/* c */ int a] => a;

                                    void O</* c */ T>(int a, int[] b, Func<int, int> f)
                                    {
                                        O<int>(/* name */ a, b, f);
                                        M(/* c */ a);
                                        M( /* c */ a);
                                        M(/* one *//* two */ a);
                                        N(b[/* c */ a]);
                                        N((/* c */ a + 1) * 2);
                                        O</* c */ int>(1, b, /* c */ static (int x) => x);
                                        O<int>(1, [/* c */ 1, 2], f);

                                        var t = (/* c */ a, 2);
                                        var u = b[/* c */ ..2];
                                        var v = f is (/* c */ { });

                                        if (/* c */ a > 1)
                                        {
                                            M(1);
                                        }
                                    }

                                    void P(Func<int, int> f)
                                    {
                                        P(/* lead */ static (int x) => x + 1);
                                        P(/* lead */ static (int x) => x + 1);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the <c>-&gt;</c> of a pointer member access and behind the <c>&lt;</c> of a
    /// function pointer is followed by one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    public void SpecExampleCommentBehindAnArrowAndAFunctionPointersBracketIsFollowedByOneSpace()
    {
        // Arrange
        const string input = """
                             unsafe struct S
                             {
                                 public int V;

                                 static int M(S* p, void* o)
                                 {
                                     var f = (delegate*</* c */int, void>)o;

                                     return p->/* c */ V;
                                 }
                             }
                             """;
        const string expected = """
                                unsafe struct S
                                {
                                    public int V;

                                    static int M(S* p, void* o)
                                    {
                                        var f = (delegate*</* c */ int, void>)o;

                                        return p->/* c */ V;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: no space is written in front of a token that takes none, and a comment
    /// behind another token keeps the decision of its own token pair
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-008")]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleTokenThatTakesNoSpaceStaysTightBehindTheComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a = 0, int b = 0)
                                 {
                                     M(/* c */ );
                                     M(a /* c */ );
                                     M(a, /* c */b);

                                     for (/* c */ ; ; )
                                     {
                                         var s = $"{a,/* d */ 3}";
                                         var t = typeof(int[/* c */ ,]);
                                         var u = typeof /* c */ (int);
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a = 0, int b = 0)
                                    {
                                        M(/* c */);
                                        M(a /* c */);
                                        M(a, /* c */ b);

                                        for (/* c */;;)
                                        {
                                            var s = $"{a, /* d */ 3}";
                                            var t = typeof(int[/* c */,]);
                                            var u = typeof /* c */(int);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the whitespace of a gap with a line break in front of or behind the comment stays,
    /// and only the comment that touches the code behind it gets its space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-001")]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleGapWithALineBreakIsLeftAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     M(
                                       /* c */a);
                                     M(/* c */
                                       a);
                                     M(// c
                                       a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        M(
                                          /* c */ a);
                                        M(/* c */
                                          a);
                                        M(// c
                                          a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comment behind the <c>(</c> of an argument list, a tuple, a tuple type, a cast, a parenthesized expression, and
    /// collection arguments is followed by exactly one space, also where the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("M(/* c */ a);", DisplayName = "Argument list")]
    [DataRow("var t = (/* c */ a, 2);", DisplayName = "Tuple")]
    [DataRow("Use(((/* c */ int A, int B))o);", DisplayName = "Tuple type")]
    [DataRow("Use((/* c */ int)o);", DisplayName = "Cast")]
    [DataRow("Use((/* c */ a + 1) * 2);", DisplayName = "Parenthesized expression")]
    [DataRow("List<int> l = [with(/* c */ 4), 1];", DisplayName = "Collection arguments")]
    public void CommentBehindTheParenthesisOfAListTypeOrExpressionIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind the <c>(</c> of an <c>if</c> statement and of every loop is followed by exactly one space, also where
    /// the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("if (/* c */ a > 1)\n        {\n        }", DisplayName = "if")]
    [DataRow("while (/* c */ a > 1)\n        {\n        }", DisplayName = "while")]
    [DataRow("do\n        {\n        }\n        while (/* c */ a > 1);", DisplayName = "do")]
    [DataRow("for (/* c */ a = 0; a < 3; a++)\n        {\n        }", DisplayName = "for")]
    [DataRow("for (/* c */ int i = 0; i < 3; i++)\n        {\n        }", DisplayName = "for with a declaration")]
    [DataRow("foreach (/* c */ var x in b)\n        {\n        }", DisplayName = "foreach")]
    public void CommentBehindTheParenthesisOfAConditionOrALoopIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind the <c>(</c> of a <c>lock</c>, <c>using</c>, or <c>switch</c> statement and of a catch clause is
    /// followed by exactly one space, also where the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("lock (/* c */ o)\n        {\n        }", DisplayName = "lock")]
    [DataRow("using (/* c */ Open())\n        {\n        }", DisplayName = "using")]
    [DataRow("switch (/* c */ a)\n        {\n            default:\n                break;\n        }", DisplayName = "switch")]
    [DataRow("try\n        {\n        }\n        catch (/* c */ Exception)\n        {\n        }", DisplayName = "catch")]
    [DataRow("try\n        {\n        }\n        catch (Exception) when (/* c */ a > 1)\n        {\n        }", DisplayName = "when")]
    public void CommentBehindTheParenthesisOfAnotherStatementHeaderIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind the <c>(</c> of an operator that is a keyword is followed by exactly one space, also where the author
    /// wrote none or several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("Use(typeof(/* c */ int));", DisplayName = "typeof")]
    [DataRow("Use(default(/* c */ int));", DisplayName = "default")]
    [DataRow("Use(nameof(/* c */ a));", DisplayName = "nameof")]
    [DataRow("Use(sizeof(/* c */ int));", DisplayName = "sizeof")]
    [DataRow("Use(checked(/* c */ a + 1));", DisplayName = "checked")]
    public void CommentBehindTheParenthesisOfAKeywordOperatorIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind the <c>(</c> of a lambda, an anonymous method, and a pattern is followed by exactly one space, also
    /// where the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("Func<int, int> f = (/* c */ int x) => x;", DisplayName = "Lambda parameters")]
    [DataRow("Action<int> f = delegate(/* c */ int x)\n                        {\n                        };", DisplayName = "Anonymous method parameters")]
    [DataRow("Use(o is (/* c */ 1, 2));", DisplayName = "Positional pattern")]
    [DataRow("Use(a is not (/* c */ 1 or 2));", DisplayName = "Parenthesized pattern")]
    public void CommentBehindTheParenthesisOfAnAnonymousFunctionOrAPatternIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind every <c>[</c> in a statement is followed by exactly one space, also where the author wrote none or
    /// several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("Use(b[/* c */ a]);", DisplayName = "Element access")]
    [DataRow("Use(b?[/* c */ a]);", DisplayName = "Conditional element access")]
    [DataRow("Use(new int[/* c */ 3]);", DisplayName = "Array size")]
    [DataRow("Span<int> s = stackalloc int[/* c */ 3];", DisplayName = "stackalloc")]
    [DataRow("int[] e = [/* c */ 1, 2];", DisplayName = "Collection expression")]
    [DataRow("Use(b is [/* c */ 1, 2]);", DisplayName = "List pattern")]
    [DataRow("var e = new Dictionary<int, int>\n                {\n                    [/* c */ 1] = 2\n                };", DisplayName = "Dictionary initializer key")]
    [DataRow("var f = (delegate* unmanaged[/* c */ Cdecl]<int, void>)p;", DisplayName = "Calling convention")]
    public void CommentBehindABracketInAStatementIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind every <c>&lt;</c> and <c>-&gt;</c> in a statement is followed by exactly one space, also where the
    /// author wrote none or several
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("O</* c */ int>();", DisplayName = "Type arguments of a method")]
    [DataRow("Use(new List</* c */ int>());", DisplayName = "Type arguments of a type")]
    [DataRow("var f = (delegate*</* c */ int, void>)p;", DisplayName = "Function pointer")]
    [DataRow("Use(p->/* c */ V);", DisplayName = "Pointer member access")]
    public void CommentBehindAnAngleBracketOrAnArrowInAStatementIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that a token behind the comment that has a spacing rule of its own, such as a prefix operator, an opening bracket, or a
    /// relational operator, gets the one space too
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("Use(/* c */ -a);", DisplayName = "Prefix operator")]
    [DataRow("Use(/* c */ !(a > 1));", DisplayName = "Negation")]
    [DataRow("Use(/* c */ (int x) => x);", DisplayName = "Lambda")]
    [DataRow("Use(/* c */ [A] (int x) => x);", DisplayName = "Attribute list of a lambda")]
    [DataRow("Use(/* c */ [1, 2]);", DisplayName = "Collection expression")]
    [DataRow("Use(o is (/* c */ > 1, 2));", DisplayName = "Relational pattern")]
    [DataRow("Use(o is (/* c */ { }));", DisplayName = "Property pattern behind a parenthesis")]
    [DataRow("Use(b is [/* c */ { }, 1]);", DisplayName = "Property pattern behind a bracket")]
    [DataRow("Use(/* c */ $\"{a}\");", DisplayName = "Interpolated string")]
    public void TokenWithARuleOfItsOwnBehindTheCommentGetsOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that a <c>^</c> or a <c>..</c> behind the comment, which has a spacing rule of its own, gets the one space too, the <c>..</c>
    /// of a range without a left operand included
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("Use(b[/* c */ ^1]);", DisplayName = "Index from the end")]
    [DataRow("Use(b[/* c */ ..2]);", DisplayName = "Range without a left operand")]
    [DataRow("Use(b[/* c */ ..]);", DisplayName = "Range without operands")]
    [DataRow("Use(b[/* c */ ..^1]);", DisplayName = "Range up to an index from the end")]
    [DataRow("Use(b is [/* c */ .., 1]);", DisplayName = "Slice pattern")]
    [DataRow("int[] e = [/* c */ .. b];", DisplayName = "Spread element")]
    public void IndexOrRangeOperatorBehindTheCommentGetsOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInMethod(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind the opening bracket of an attribute list or its arguments, and behind the bracket in front of an
    /// attribute list, is followed by exactly one space, also where the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted member</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("[/* c */ Obsolete]\n    void N()\n    {\n    }", DisplayName = "Attribute list")]
    [DataRow("[Obsolete(/* c */ \"x\")]\n    void N()\n    {\n    }", DisplayName = "Attribute arguments")]
    [DataRow("void N([/* c */ A] int a)\n    {\n    }", DisplayName = "Attribute list of a parameter")]
    [DataRow("void N(/* c */ [A] int a)\n    {\n    }", DisplayName = "In front of the attribute list of a parameter")]
    [DataRow("int this[/* c */ [A] int i] => i;", DisplayName = "In front of the attribute list of an indexer's parameter")]
    [DataRow("void N<[/* c */ A] T>()\n    {\n    }", DisplayName = "Attribute list of a type parameter")]
    [DataRow("void N</* c */ [A] T>()\n    {\n    }", DisplayName = "In front of the attribute list of a type parameter")]
    public void CommentBehindABracketOfAnAttributeListIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInClass(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind the opening bracket of a member's parameters or type parameters is followed by exactly one space, also
    /// where the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted member</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("C(/* c */ int a)\n    {\n    }", DisplayName = "Constructor parameters")]
    [DataRow("public static C operator +(/* c */ C a, C b)\n    {\n        return a;\n    }", DisplayName = "Operator parameters")]
    [DataRow("delegate void D(/* c */ int a);", DisplayName = "Delegate parameters")]
    [DataRow("delegate void D</* c */ in T>(T a);", DisplayName = "Variant type parameter")]
    public void CommentBehindABracketOfAParameterListIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(WrapInClass(code), _cSharp15);
    }

    /// <summary>
    /// Verifies that the comment behind every opening bracket of a top-level declaration is followed by exactly one space, also where
    /// the author wrote none or several
    /// </summary>
    /// <param name="code">The formatted declaration</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("[/* c */ assembly: CLSCompliant(true)]", DisplayName = "Attribute list with a target")]
    [DataRow("class D(/* c */ int a);", DisplayName = "Primary constructor")]
    [DataRow("record R(/* c */ int A);", DisplayName = "Record parameters")]
    [DataRow("class D</* c */ T>;", DisplayName = "Type parameters of a type")]
    [DataRow("class D : List</* c */ int>;", DisplayName = "Base list")]
    [DataRow("class D<T>\n    where T : IComparable</* c */ T>;", DisplayName = "Constraint clause")]
    [DataRow("static class D\n{\n    extension(/* c */ int a)\n    {\n        public int Twice()\n        {\n            return a * 2;\n        }\n    }\n}", DisplayName = "Extension block")]
    public void CommentBehindABracketOfATopLevelDeclarationIsFollowedByOneSpace(string code)
    {
        AssertOneSpaceBehindTheComment(code, _cSharp15);
    }

    /// <summary>
    /// Verifies that the space stands behind the last comment of the gap, whatever the form of the comment, and that the whitespace in
    /// front of a comment is only collapsed
    /// </summary>
    /// <param name="written">The statement as written</param>
    /// <param name="formatted">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-013")]
    [DataRow("M(/**/a);", "M(/**/ a);", DisplayName = "Empty comment")]
    [DataRow("M(/***/a);", "M(/***/ a);", DisplayName = "Comment of asterisks")]
    [DataRow("M(/* c *//* d */a);", "M(/* c *//* d */ a);", DisplayName = "Two comments without a space")]
    [DataRow("M(/* c */  /* d */  a);", "M(/* c */ /* d */ a);", DisplayName = "Two comments with several spaces")]
    [DataRow("M(  /* c */a);", "M( /* c */ a);", DisplayName = "Spaces in front of the comment")]
    public void OneSpaceStandsBehindTheLastCommentOfTheGap(string written, string formatted)
    {
        AssertRuleResult(WrapInMethod(written), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that no space is written behind the comment in front of a bracket that closes an empty list, and that a space written
    /// there is removed
    /// </summary>
    /// <param name="written">The statement as written</param>
    /// <param name="formatted">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [DataRow("int[] e = [/* c */ ];", "int[] e = [/* c */];", DisplayName = "Empty collection expression")]
    [DataRow("Use(b is [/* c */ ]);", "Use(b is [/* c */]);", DisplayName = "Empty list pattern")]
    [DataRow("Use(typeof(int[/* c */ ]));", "Use(typeof(int[/* c */]));", DisplayName = "Rank specifier without a size")]
    [DataRow("Use(/* c */ /* d */ );", "Use(/* c */ /* d */);", DisplayName = "Two comments in an empty argument list")]
    public void ClosingBracketBehindTheCommentStaysTight(string written, string formatted)
    {
        AssertRuleResult(WrapInMethod(written), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that no space is left behind a delimited documentation comment behind an opening bracket when the token behind it takes
    /// none
    /// </summary>
    /// <param name="written">The statement as written</param>
    /// <param name="formatted">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-014")]
    [DataRow("Use(/** c */ );", "Use(/** c */);", DisplayName = "Closing parenthesis")]
    [DataRow("Use(/* c */ /** d */ );", "Use(/* c */ /** d */);", DisplayName = "Closing parenthesis behind two comments")]
    [DataRow("Use(b is [/** c */ ]);", "Use(b is [/** c */]);", DisplayName = "Closing bracket")]
    [DataRow("Use(typeof(int[/** c */ ,]));", "Use(typeof(int[/** c */,]));", DisplayName = "Comma")]
    [DataRow("for (/** c */ ; ; )\n        {\n        }", "for (/** c */;;)\n        {\n        }", DisplayName = "Semicolon")]
    public void DocumentationCommentInFrontOfATokenThatTakesNoSpaceStaysTight(string written, string formatted)
    {
        AssertRuleResult(WrapInMethod(written), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a gap whose comment is followed by a line break, in front of which an end-of-line comment stands or behind which a
    /// directive does, is left as written
    /// </summary>
    /// <param name="code">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-001")]
    [DataRow("Use(/* c */ // d\n            a);", DisplayName = "End-of-line comment behind the comment")]
    [DataRow("Use(/* c */\n#if X\n            1,\n#endif\n            a);", DisplayName = "Conditional group behind the comment")]
    public void GapThatEndsItsLineBehindTheCommentIsLeftAsWritten(string code)
    {
        AssertRuleResult(WrapInMethod(code));
    }

    /// <summary>
    /// Verifies that a documentation comment behind an ordinary one in front of an argument documents nothing and stays
    /// behind it, with one space between the two
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-SPACE-045")]
    public void DocumentationCommentBehindTheCommentStaysBehindItWithOneSpace()
    {
        AssertRuleResult(WrapInMethod("Use(/* c */ /** d */ a);"));
    }

    /// <summary>
    /// Verifies that the space counts for the maximum line length: a call that is as long as the maximum without the space is wrapped,
    /// because the space makes its line one character longer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-BREAK-077")]
    public void CallThatTheSpaceMakesLongerThanTheMaximumIsWrapped()
    {
        AssertRuleResult(WrapInMethod("Register(/* c */first, second);"),
                         WrapInMethod("Register(/* c */ first,\n                 second);"),
                         maximumLineLength: 39);
    }

    /// <summary>
    /// Verifies the other side of the maximum: a call that the space makes exactly as long as the maximum stays on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-BREAK-077")]
    public void CallThatTheSpaceMakesAsLongAsTheMaximumStaysOnItsLine()
    {
        AssertRuleResult(WrapInMethod("Register(/* c */first, second);"), WrapInMethod("Register(/* c */ first, second);"), maximumLineLength: 40);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the source, whose comment <c>/* c */</c> is followed by one space, is the output for itself and for the same
    /// source without a space and with several spaces behind the comment
    /// </summary>
    /// <param name="formatted">The formatted source</param>
    /// <param name="parseOptions">The parse options to use</param>
    private static void AssertOneSpaceBehindTheComment(string formatted, CSharpParseOptions parseOptions)
    {
        AssertRuleResult(formatted.Replace("/* c */ ", "/* c */", StringComparison.Ordinal), formatted, parseOptions);
        AssertRuleResult(formatted.Replace("/* c */ ", "/* c */   ", StringComparison.Ordinal), formatted, parseOptions);
        AssertRuleResult(formatted, parseOptions: parseOptions);
    }

    /// <summary>
    /// Wraps a member in a class
    /// </summary>
    /// <param name="member">The member, indented from its second line on</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string member)
    {
        return $"class C\n{{\n    {member}\n}}";
    }

    /// <summary>
    /// Wraps a statement in a method of a class
    /// </summary>
    /// <param name="statement">The statement, indented from its second line on</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statement)
    {
        return WrapInClass($"unsafe void M(int a)\n    {{\n        {statement}\n    }}");
    }

    #endregion // Methods
}