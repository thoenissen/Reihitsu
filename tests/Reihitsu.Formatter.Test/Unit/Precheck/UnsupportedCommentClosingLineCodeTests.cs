using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported shape of code behind the closing line of a delimited comment that spans several lines (FMT-UNSUP-026):
/// every kind of token behind the closing <c>*/</c>, each condition with both of its sides, text that only looks like a comment, the
/// comments another requirement refuses, and every entry point with inputs that hold the comment, the code, or both, each under LF
/// and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedCommentClosingLineCodeTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The first specification example, in which three comments that span several lines have code behind their closing <c>*/</c>
    /// </summary>
    private const string StatementsBehindComments = """
                                                    class C
                                                    {
                                                        void M(int a)
                                                        {
                                                            M(1); /* a
                                                                     b */ M(2);
                                                            M( /* c
                                                                  d */ 3);
                                                            { M(4); /* e
                                                                       f */ }
                                                        }
                                                    }
                                                    """;

    /// <summary>
    /// The first comment of the first specification example, with the line endings of the document
    /// </summary>
    private const string FirstComment = "/* a\n                 b */";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a statement, an argument, and a closing brace behind such a comment are refused, and the
    /// first comment, which starts in line 5, column 15, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-UNSUP-001")]
    public void SpecExampleStatementArgumentAndClosingBraceAreUnsupported()
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, StatementsBehindComments, FirstComment);
        AssertStartsAt(StatementsBehindComments, 4, 14);
    }

    /// <summary>
    /// Verifies the specification example: a using directive behind a comment at the start of the file is refused, and the comment,
    /// which starts in line 1, column 1, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    public void SpecExampleDirectiveBehindACommentAtTheStartOfTheFileIsUnsupported()
    {
        const string input = """
                             /* license
                              */ using System;

                             class C;
                             """;

        AssertUnsupportedFor(CommentClosingLineCodeReason, input, "/* license\n */");
        AssertStartsAt(input, 0, 0);
    }

    /// <summary>
    /// Verifies the specification example: a member behind its documentation comment is refused, and the comment, which starts in
    /// line 5, column 5, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    public void SpecExampleMemberBehindItsDocumentationCommentIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 private int _a;

                                 /** <summary>b
                                     </summary> */ private int _b;

                                 /* c
                                    d */ /* e */ private int _c;
                             }
                             """;

        AssertUnsupportedFor(CommentClosingLineCodeReason, input, "/** <summary>b\n        </summary> */");
        AssertStartsAt(input, 4, 4);
    }

    /// <summary>
    /// Verifies the specification example of the other side: code on the line below the <c>*/</c>, code behind a comment on one line,
    /// and a comment that spans several lines with only a comment or the end of the file behind it leave the input formatted and
    /// unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    public void SpecExampleCodeOnOtherLinesIsSupported()
    {
        const string input = """
                             /* license
                              */
                             using System;

                             class C
                             {
                                 void M(int a)
                                 {
                                     M(1); /* a
                                              b */
                                     M(2);
                                     M( /* c */ 3); /* d
                                                       e */ // f
                                     /* g */ M(4);
                                 }
                             } /* h
                                  i */
                             """;

        AssertSupported(input);
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a statement, a keyword or a brace inside one, or a part of a <c>for</c> header behind the closing
    /// <c>*/</c> refuses the input, whatever the token is
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("M(1); /* a\n   b */ M(2);", "/* a\n   b */", DisplayName = "Statement behind a statement")]
    [DataRow("{ /* a\n   b */ M(1); }", "/* a\n   b */", DisplayName = "First statement of a block")]
    [DataRow("while (a > 0) /* a\n   b */ a--;", "/* a\n   b */", DisplayName = "Embedded statement")]
    [DataRow("do a--; /* a\n   b */ while (a > 0);", "/* a\n   b */", DisplayName = "While of a do statement")]
    [DataRow("if (a > 0) { } /* a\n   b */ else { }", "/* a\n   b */", DisplayName = "Else keyword")]
    [DataRow("try { } /* a\n   b */ finally { }", "/* a\n   b */", DisplayName = "Finally keyword")]
    [DataRow("if (a > 0)\n        /* a\n   b */ {\n        }", "/* a\n   b */", DisplayName = "Opening brace of a block")]
    [DataRow("L: /* a\n   b */ ;", "/* a\n   b */", DisplayName = "Empty statement of a label")]
    [DataRow("for (a = 0; a < 1; a++, /* a\n   b */ b++) { }", "/* a\n   b */", DisplayName = "Incrementor of a for header")]
    [DataRow("{ M(2); /* a\n   b */ }", "/* a\n   b */", DisplayName = "Closing brace of a block")]
    public void EveryTokenOfAStatementsStructureBehindTheCommentIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a token of a switch statement behind the closing <c>*/</c> refuses the input, whatever the token is: a
    /// section, a label, the first statement or the block of a section, and the closing brace
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("switch (a) { case 1: return; /* a\n   b */ case 2: return; }", "/* a\n   b */", DisplayName = "Switch section")]
    [DataRow("switch (a) { case 1: /* a\n   b */ case 2: return; }", "/* a\n   b */", DisplayName = "Switch label")]
    [DataRow("switch (a) { case 1: /* a\n   b */ M(1); return; }", "/* a\n   b */", DisplayName = "First statement of a switch section")]
    [DataRow("switch (a) { case 1: /* a\n   b */ { return; } }", "/* a\n   b */", DisplayName = "Block of a switch section")]
    [DataRow("switch (a) { case 1: return; /* a\n   b */ }", "/* a\n   b */", DisplayName = "Closing brace of a switch statement")]
    public void EveryTokenOfASwitchStatementBehindTheCommentIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a token of an argument list, an operator chain, a method chain, or a tuple expression behind the closing
    /// <c>*/</c> refuses the input, whatever the token is
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("N(1, /* a\n   b */ 2);", "/* a\n   b */", DisplayName = "Argument behind a comma")]
    [DataRow("M( /* a\n   b */ 1);", "/* a\n   b */", DisplayName = "Argument behind an opening parenthesis")]
    [DataRow("M(1 /* a\n   b */ );", "/* a\n   b */", DisplayName = "Closing parenthesis of an argument list")]
    [DataRow("a = b /* a\n   b */ + 1;", "/* a\n   b */", DisplayName = "Binary operator")]
    [DataRow("d.B()\n            .C()\n            /* a\n   b */ .D();", "/* a\n   b */", DisplayName = "Dot of a chain link")]
    [DataRow("d.B() /* a\n   b */ .D();", "/* a\n   b */", DisplayName = "Dot of a chain link behind code")]
    [DataRow("x = (/* a\n   b */ 1, 2);", "/* a\n   b */", DisplayName = "Element of a tuple expression")]
    public void EveryTokenOfAnOperandListOrAChainBehindTheCommentIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a token of an array or object creation behind the closing <c>*/</c> refuses the input, whatever the
    /// token is: a size or a closing bracket, an element, a member, a closing brace, and a type argument
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("x = new int[ /* a\n   b */ a];", "/* a\n   b */", DisplayName = "Size of an array")]
    [DataRow("x = new int[ /* a\n   b */ ] { 1 };", "/* a\n   b */", DisplayName = "Closing bracket behind an omitted size")]
    [DataRow("x = new[] { 1, /* a\n   b */ 2 };", "/* a\n   b */", DisplayName = "Element of an array initializer")]
    [DataRow("x = new[] { 1 /* a\n   b */ };", "/* a\n   b */", DisplayName = "Closing brace of an array initializer")]
    [DataRow("x = new C { P = 1, /* a\n   b */ Q = 2 };", "/* a\n   b */", DisplayName = "Member of an object initializer")]
    [DataRow("x = new System.Collections.Generic.List< /* a\n   b */ int>();", "/* a\n   b */", DisplayName = "Type argument")]
    public void EveryTokenOfACreationExpressionBehindTheCommentIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a token of a pattern or a switch expression behind the closing <c>*/</c> refuses the input, whatever the
    /// token is: a subpattern, the closing bracket of a list pattern, and an arm
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("x = d is { P: 1, /* a\n   b */ Q: 2 };", "/* a\n   b */", DisplayName = "Subpattern")]
    [DataRow("x = d is [1 /* a\n   b */ ];", "/* a\n   b */", DisplayName = "Closing bracket of a list pattern")]
    [DataRow("x = d switch { 1 => 2, /* a\n   b */ _ => 3 };", "/* a\n   b */", DisplayName = "Arm of a switch expression")]
    public void EveryTokenOfAPatternOrASwitchExpressionBehindTheCommentIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a member, an enum member, a brace of a type or an enum, an attribute, or the code behind an attribute
    /// list behind the closing <c>*/</c> refuses the input, whatever the token is
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("class C\n{\n    int _a; /* a\n   b */ int _b;\n}", "/* a\n   b */", DisplayName = "Member behind a member")]
    [DataRow("class C\n{ /* a\n   b */ int _b;\n}", "/* a\n   b */", DisplayName = "Member behind the opening brace")]
    [DataRow("class C\n{\n    int _b; /* a\n   b */ }", "/* a\n   b */", DisplayName = "Closing brace of a type")]
    [DataRow("class C\n/* a\n   b */ {\n}", "/* a\n   b */", DisplayName = "Opening brace of a type")]
    [DataRow("enum E\n{\n    A, /* a\n   b */ B\n}", "/* a\n   b */", DisplayName = "Enum member")]
    [DataRow("enum E\n{\n    A /* a\n   b */ }", "/* a\n   b */", DisplayName = "Closing brace of an enum")]
    [DataRow("class C\n{\n    [System.Obsolete] /* a\n   b */ class D;\n}", "/* a\n   b */", DisplayName = "Member behind its attribute list")]
    [DataRow("class C\n{\n    [/* a\n   b */ System.Obsolete]\n    class D;\n}", "/* a\n   b */", DisplayName = "Attribute")]
    public void EveryTokenOfATypeOrAnAttributeListBehindTheCommentIsUnsupported(string input, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, input, comment);
    }

    /// <summary>
    /// Verifies that the first token of the file, a using directive, a namespace, or a type behind the using block behind the
    /// closing <c>*/</c> refuses the input, whatever the token is
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("/* a\n   b */ class C\n{\n}", "/* a\n   b */", DisplayName = "Class keyword at the start of the file")]
    [DataRow("using System; /* a\n   b */ using System.Text;\n\nclass C;", "/* a\n   b */", DisplayName = "Using directive")]
    [DataRow("using System; /* a\n   b */ class C;", "/* a\n   b */", DisplayName = "Type behind the using block")]
    [DataRow("using System; /* a\n   b */ namespace N;", "/* a\n   b */", DisplayName = "Namespace")]
    public void EveryTopLevelDeclarationBehindTheCommentIsUnsupported(string input, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, input, comment);
    }

    /// <summary>
    /// Verifies that a token of a method, a constructor, or a property behind the closing <c>*/</c> refuses the input,
    /// whatever the token is: the opening brace, a parameter, a constraint clause and its parts, a constructor initializer,
    /// an accessor, and the closing brace of an accessor list
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("class C\n{\n    void M()\n    /* a\n   b */ {\n    }\n}", "/* a\n   b */", DisplayName = "Opening brace of a method")]
    [DataRow("class C\n{\n    void M(int a, /* a\n   b */ int b)\n    {\n    }\n}", "/* a\n   b */", DisplayName = "Parameter")]
    [DataRow("class C\n{\n    void M<T>()\n        where T : class, /* a\n   b */ new()\n    {\n    }\n}", "/* a\n   b */", DisplayName = "Constraint")]
    [DataRow("class C\n{\n    void M<T>()\n        where /* a\n   b */ T : class\n    {\n    }\n}", "/* a\n   b */", DisplayName = "Type parameter of a constraint clause")]
    [DataRow("class C\n{\n    void M<T>() /* a\n   b */ where T : class\n    {\n    }\n}", "/* a\n   b */", DisplayName = "Constraint clause")]
    [DataRow("class C\n{\n    C() : /* a\n   b */ this(1)\n    {\n    }\n\n    C(int a)\n    {\n    }\n}", "/* a\n   b */", DisplayName = "Keyword of a constructor initializer")]
    [DataRow("class C\n{\n    int _f;\n\n    int P\n    {\n        get { return _f; } /* a\n   b */ set { _f = value; }\n    }\n}", "/* a\n   b */", DisplayName = "Accessor")]
    [DataRow("class C\n{\n    int _f;\n\n    int P\n    {\n        get { return _f; } /* a\n   b */ }\n}", "/* a\n   b */", DisplayName = "Closing brace of an accessor list")]
    public void EveryTokenOfAMemberBehindTheCommentIsUnsupported(string input, string comment)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, input, comment);
    }

    /// <summary>
    /// Verifies that a comment with a line break behind it does not refuse the input, whatever the code below it is
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("M(1); /* a\n   b */\n        M(2);", DisplayName = "Statement")]
    [DataRow("{ /* a\n   b */\n            M(1); }", DisplayName = "First statement of a block")]
    [DataRow("while (a > 0) /* a\n   b */\n            a--;", DisplayName = "Embedded statement")]
    [DataRow("switch (a) { case 1: return; /* a\n   b */\n            case 2: return; }", DisplayName = "Switch section")]
    [DataRow("N(1, /* a\n   b */\n            2);", DisplayName = "Argument")]
    [DataRow("d.B()\n            .C() /* a\n   b */\n            .D();", DisplayName = "Chain link")]
    [DataRow("x = new int[ /* a\n   b */\n            ] { 1 };", DisplayName = "Closing bracket behind an omitted size")]
    [DataRow("x = new[] { 1 /* a\n   b */\n            };", DisplayName = "Closing brace of an initializer")]
    public void CodeBelowTheClosingLineIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment does not refuse the input when another comment follows on its closing line and no code stands
    /// behind the last one
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("M(1); /* a\n   b */ // c", DisplayName = "Line comment behind the comment")]
    [DataRow("M(1); /* a\n   b */ /* c */", DisplayName = "Comment on one line behind the comment")]
    [DataRow("M(1); /* a\n   b */ /* c\n   d */", DisplayName = "Second comment over several lines behind the comment")]
    [DataRow("M(1); /* a\n   b */ /// c", DisplayName = "Triple-slash comment behind the comment")]
    public void CommentOnTheClosingLineIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies that code behind a comment that starts and ends on one line does not refuse the input
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("/* a */ M(1);", DisplayName = "Statement")]
    [DataRow("M( /* a */ 1);", DisplayName = "Argument")]
    [DataRow("/* a *//* b */ M(1);", DisplayName = "Two comments")]
    [DataRow("/** a */ M(1);", DisplayName = "Documentation comment")]
    [DataRow("d.B()\n            .C()\n            /* a */ .D();", DisplayName = "Chain link")]
    [DataRow("x = new int[ /* a */ ] { 1 };", DisplayName = "Closing bracket behind an omitted size")]
    [DataRow("{ M(1); /* a */ }", DisplayName = "Closing brace")]
    public void CodeBehindACommentOnOneLineIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies that each of the line terminators of C# in the comment's text makes the comment span several lines
    /// </summary>
    /// <param name="terminator">The line terminator in the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("\n", DisplayName = "Line feed")]
    [DataRow("\r", DisplayName = "Carriage return")]
    [DataRow("\u0085", DisplayName = "Next line")]
    [DataRow("\u2028", DisplayName = "Line separator")]
    [DataRow("\u2029", DisplayName = "Paragraph separator")]
    public void EveryLineTerminatorInTheCommentCounts(string terminator)
    {
        var comment = $"/* a{terminator} b */";

        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod($"M(1); {comment} M(2);"), comment);
    }

    /// <summary>
    /// Verifies that the whitespace between the <c>*/</c> and the token does not matter
    /// </summary>
    /// <param name="whitespace">The whitespace</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("", DisplayName = "None")]
    [DataRow("   ", DisplayName = "Several spaces")]
    [DataRow("\t", DisplayName = "Tab")]
    public void WhitespaceInFrontOfTheTokenDoesNotMatter(string whitespace)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod($"/* a\n b */{whitespace}M(1);"), "/* a\n b */");
    }

    /// <summary>
    /// Verifies which comment is reported where several stand in front of the token: one that starts and ends on the closing line
    /// changes nothing, and behind a second comment that spans several lines the second is the shape's
    /// </summary>
    /// <param name="comments">The comments in front of the statement</param>
    /// <param name="reported">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("/* a\n b */ /* c */", "/* a\n b */", DisplayName = "Comment on one line behind it")]
    [DataRow("/* a\n b */ /* c */ /** d */", "/* a\n b */", DisplayName = "Two comments on one line behind it")]
    [DataRow("/* c */ /* a\n b */", "/* a\n b */", DisplayName = "Comment on one line in front of it")]
    [DataRow("/* a\n b */ /* c\n d */", "/* c\n d */", DisplayName = "Second comment over several lines")]
    [DataRow("/** a\n b */ /* c */", "/** a\n b */", DisplayName = "Documentation comment in front of a comment on one line")]
    public void ReportedCommentIsTheLastThatSpansSeveralLines(string comments, string reported)
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod($"M(1); {comments} M(2);"), reported);
    }

    /// <summary>
    /// Verifies that a comment inside a hole of an interpolated string counts as any other: the token behind it in the hole and the
    /// closing brace of the hole refuse the input, and a line break behind the comment does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    public void CommentInAnInterpolationHoleCounts()
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod("x = $@\"{ /* a\n b */ a }\";"), "/* a\n b */");
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod("x = $@\"{a /* a\n b */}\";"), "/* a\n b */");
        AssertSupported(WrapInMethod("x = $@\"{ /* a\n b */\n a }\";"));
    }

    /// <summary>
    /// Verifies that text that only looks like a comment, in a literal, in a line comment, or in disabled text, is no comment
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("x = @\"/* a\n b */ c\";", DisplayName = "Verbatim string")]
    [DataRow("x = \"\"\"\n            /* a\n            b */ c\n            \"\"\";", DisplayName = "Raw string")]
    [DataRow("x = $@\"/* a\n b */ {a}\";", DisplayName = "Text of an interpolated string")]
    [DataRow("// /* a\n        M(1); // b */ c", DisplayName = "Line comments")]
    [DataRow("M(1);\n#if X\n        /* a\n b */ M(2);\n#endif", DisplayName = "Disabled text")]
    public void TextThatOnlyLooksLikeACommentIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies that the disabled text of the previous test is code where its symbol is defined, and then refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    public void CommentInTheActiveBranchOfAConditionalGroupCounts()
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason,
                             WrapInMethod("M(1);\n#if X\n        /* a\n b */ M(2);\n#endif"),
                             "/* a\n b */",
                             0,
                             CSharpParseOptions.Default.WithPreprocessorSymbols("X"));
    }

    /// <summary>
    /// Verifies that a file that holds nothing but such a comment, with or without a final line break, is not refused: the end of
    /// the file has no text
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("/* a\n   b */", DisplayName = "Without a final line break")]
    [DataRow("/* a\n   b */\n", DisplayName = "With a final line break")]
    [DataRow("class C; /** a\n   b */", DisplayName = "Behind a type")]
    public void EndOfTheFileBehindTheCommentIsSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies that a comment another requirement refuses as well gives that requirement's reason, at the same location
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="reason">The reason of the other requirement</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [DataRow("int c = /* a\n b */ 1;", VariableDeclarationCommentReason, DisplayName = "Variable declaration")]
    [DataRow("N(1 /* a\n b */, 2);", ListSeparatorCommentReason, DisplayName = "Comma")]
    [DataRow("a = /* a\n b */ 1;", AssignmentCommentReason, DisplayName = "Assignment")]
    [DataRow("a = b + /* a\n b */ 1;", BinaryOperatorCommentReason, DisplayName = "Right operand")]
    [DataRow("return /* a\n b */ ;", StatementSemicolonCommentReason, DisplayName = "Semicolon of a statement")]
    [DataRow("x = new /* a\n b */ C();", KeywordOperandCommentReason, DisplayName = "Operand of a keyword")]
    public void CommentAnotherRequirementRefusesKeepsItsReason(string statement, string reason)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), "/* a\n b */");
    }

    /// <summary>
    /// Verifies that of two shapes at different comments the one that starts first in the text is reported, whichever it is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-UNSUP-001")]
    public void ShapeThatStartsFirstInTheTextIsReported()
    {
        AssertUnsupportedFor(CommentClosingLineCodeReason, WrapInMethod("M(1); /* a\n b */ M(2);\n        a = /* c */ 1;"), "/* a\n b */");
        AssertUnsupportedFor(AssignmentCommentReason, WrapInMethod("a = /* c */ 1;\n        M(1); /* a\n b */ M(2);"), "/* c */");
    }

    /// <summary>
    /// Verifies that every entry point that formats a whole input returns an input with the shape unchanged and reports the reason
    /// and the comment, and that the query gives the same answer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-UNSUP-007")]
    public async Task EveryEntryPointRefusesTheWholeInput()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(StatementsBehindComments, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                var formattedDocument = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);
                var formattedNode = ReihitsuFormatter.FormatNode(type, cancellationToken: TestContext.CancellationToken);
                var formattedTarget = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                        method.Body,
                                                                                        cancellationToken: TestContext.CancellationToken);
                var formattedInContext = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                      method,
                                                                                                      type,
                                                                                                      cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, await GetText(formattedDocument.Output));
                Assert.AreEqual(type.ToFullString(), formattedNode.Output.ToFullString());
                Assert.AreEqual(text, await GetText(formattedTarget.Output));
                Assert.AreEqual(text, await GetText(formattedInContext.Output));

                AssertReportsComment(formattedDocument.Unsupported, text, FirstComment, endOfLine);
                AssertReportsComment(formattedNode.Unsupported, text, FirstComment, endOfLine);
                AssertReportsComment(formattedTarget.Unsupported, text, FirstComment, endOfLine);
                AssertReportsComment(formattedInContext.Unsupported, text, FirstComment, endOfLine);
                AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(root), text, FirstComment, endOfLine);
                AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(method, type), text, FirstComment, endOfLine);
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: a statement target behind the <c>*/</c> of a comment that the statement in front of it owns
    /// does not hold the comment, and is formatted; the statement that owns the comment does not hold the code behind it, and is
    /// formatted as well
    /// </summary>
    /// <param name="targetText">The first token and the argument of the target statement</param>
    /// <param name="written">The target as written</param>
    /// <param name="formatted">The formatted target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-UNSUP-003")]
    [DataRow("M(2 )", "M(2 );", "M(2);", DisplayName = "Code behind the comment")]
    [DataRow("M(1 )", "M(1 );", "M(1);", DisplayName = "Code that owns the comment")]
    public async Task TargetThatHoldsOnlyTheCommentOrOnlyTheCodeIsFormatted(string targetText, string written, string formatted)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(WrapInMethod("M(1 ); /* a\n                 b */ M(2 );"), endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.DescendantNodes()
                                 .OfType<ExpressionStatementSyntax>()
                                 .Single(statement => statement.Expression.ToString() == targetText);

                var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(result.Unsupported);
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(target));
                Assert.AreEqual(text.Replace(written, formatted, StringComparison.Ordinal), await GetText(result.Output));
            }
        }
    }

    /// <summary>
    /// Verifies that a target whose first token has the comment in its leading trivia holds both, so it is refused
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-UNSUP-003")]
    public async Task TargetWithTheCommentInItsLeadingTriviaIsRefused()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class C\n{\n    int _a;\n\n    /** a\n        b */ int _b ;\n}", endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Last();

                var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, await GetText(result.Output));
                AssertReportsComment(result.Unsupported, text, "/** a\n        b */", endOfLine);
            }
        }
    }

    /// <summary>
    /// Verifies that the field split of the context entry point is refused where the declaration shares a line with a member and the
    /// comment stands between the two, in front of the declaration or behind it, and that the document is returned unchanged
    /// </summary>
    /// <param name="members">The members of the class</param>
    /// <param name="comment">The comment that is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-039")]
    [DataRow("    private int _p; /* a\n       b */ private int _x, _y;", "/* a\n       b */", DisplayName = "In front of the declaration")]
    [DataRow("    private int _x, _y; /* a\n       b */ private int _q;", "/* a\n       b */", DisplayName = "Behind the declaration")]
    [DataRow("    private int _x, _y; /** a\n       b */ private int _q;", "/** a\n       b */", DisplayName = "Documentation comment behind the declaration")]
    [DataRow("    private int _x, _y; /* a\n       b */ /** c */ private int _q;", "/* a\n       b */", DisplayName = "Documentation comment on one line behind the comment")]
    [DataRow("    private int _x, _y; /* c */ /** a\n       b */ private int _q;", "/** a\n       b */", DisplayName = "Comment on one line in front of the documentation comment")]
    [DataRow("    private int _x, _y; /* a\n       b */ /** c\n       d */ private int _q;", "/** c\n       d */", DisplayName = "Two comments over several lines")]
    [DataRow("    private int _p; /* a\n       b */ private int _x, _y; /** c\n       d */ private int _q;", "/* a\n       b */", DisplayName = "Specification example, in front of and behind the declaration")]
    public async Task FieldSplitNextToAMemberBehindTheCommentIsRefused(string members, string comment)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings($"class C\n{{\n{members}\n}}", endOfLine);

            var (unsupported, output) = await SplitFieldInContext(text);

            Assert.AreEqual(text, output);
            AssertReportsComment(unsupported, text, comment, endOfLine);
        }
    }

    /// <summary>
    /// Verifies the other side of the field split: such a comment in a member on lines of its own does not reach the phases, so the
    /// declaration is split
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    [Requirement("FMT-PIPE-039")]
    public async Task FieldSplitBesideAMemberWithTheCommentOnItsOwnLinesIsNotRefused()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class C\n{\n    private int _x, _y;\n\n    void M()\n    {\n        M(); /* a\n           b */ M();\n    }\n}",
                                            endOfLine);

            var (unsupported, output) = await SplitFieldInContext(text);

            Assert.IsNull(unsupported);
            Assert.AreEqual(text.Replace("    private int _x, _y;", $"    private int _x;{endOfLine}    private int _y;", StringComparison.Ordinal),
                            output);
        }
    }

    /// <summary>
    /// Wraps a statement in a method with parameters and a member the statements use
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statement)
    {
        return $"class C\n{{\n    void M(int a, int b, dynamic d, object x)\n    {{\n        {statement}\n    }}\n}}";
    }

    /// <summary>
    /// Creates a document with the given text
    /// </summary>
    /// <param name="workspace">The workspace to add the document to</param>
    /// <param name="text">The document's text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string text)
    {
        return workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Asserts that the unsupported outcome names the shape's reason and the span of the comment in the document's text
    /// </summary>
    /// <param name="unsupported">The unsupported outcome</param>
    /// <param name="text">The document's text</param>
    /// <param name="comment">The comment, with LF line endings</param>
    /// <param name="endOfLine">The line ending of the document</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text, string comment, string endOfLine)
    {
        Assert.IsNotNull(unsupported);
        Assert.AreEqual(CommentClosingLineCodeReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, NormalizeLineEndings(comment, endOfLine), 0, DescribeLineEnding(endOfLine));
    }

    /// <summary>
    /// Formats the field declaration that declares <c>_x</c> with its class as context
    /// </summary>
    /// <param name="text">The document's text</param>
    /// <returns>The unsupported outcome and the text of the result</returns>
    private async Task<(UnsupportedSyntax Unsupported, string Output)> SplitFieldInContext(string text)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var document = CreateDocument(workspace, text);
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var target = root.DescendantNodes()
                             .OfType<FieldDeclarationSyntax>()
                             .Single(field => field.Declaration.Variables[0].Identifier.ValueText == "_x");

            var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                      target,
                                                                                      target.Parent,
                                                                                      cancellationToken: TestContext.CancellationToken);

            return (result.Unsupported, await GetText(result.Output));
        }
    }

    /// <summary>
    /// Gets the text of a document
    /// </summary>
    /// <param name="document">The document</param>
    /// <returns>The document's text</returns>
    private async Task<string> GetText(Document document)
    {
        return (await document.GetTextAsync(TestContext.CancellationToken)).ToString();
    }

    /// <summary>
    /// Asserts that the reported location starts at the given position under LF and CRLF line endings
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="line">The zero-based line</param>
    /// <param name="character">The zero-based character</param>
    private void AssertStartsAt(string input, int line, int character)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(new LinePosition(line, character),
                            ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                             .Unsupported
                                             .Location
                                             .GetLineSpan()
                                             .StartLinePosition);
        }
    }

    #endregion // Methods
}