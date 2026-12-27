using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests of the rule of FMT-DOC-014 over the positions behind code where a comment documents nothing: the output
/// for a <c>/** */</c> or <c>///</c> comment is the output for the ordinary comment of the same width in the same place. The
/// ordinary comments are <c>/*=</c> and <c>//=</c>, so each differs from the documentation comment in one character and every
/// column stays the same
/// </summary>
[TestClass]
public class DocumentationCommentOrdinaryTwinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The place of the comment in a row's code
    /// </summary>
    private const string CommentPlace = "@";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The positions inside a method body, each with a name and the statements that hold the comment
    /// </summary>
    public static IEnumerable<object[]> StatementPositions => [
                                                                  ["Statement: if header", "if (c) @ a++;"],
                                                                  ["Statement: if body", "if (c) a++; @\n        b++;"],
                                                                  ["Statement: else keyword", "if (c) { a++; } else @ { b++; }"],
                                                                  ["Statement: else body", "if (c) a++; else b++; @\n        a--;"],
                                                                  ["Statement: else if", "if (c) { a++; } else @ if (a > b) { b++; }"],
                                                                  ["Statement: nested if", "if (c) if (a > b) a++; @ else b++;\n        a--;"],
                                                                  ["Statement: closing brace of if", "if (c) { a++; } @ b++;"],
                                                                  ["Statement: block brace, no space", "if (c) {@a++;}"],
                                                                  ["Statement: before closing brace", "if (c) { a++; @ }"],
                                                                  ["Statement: while", "while (c) @ a++;"],
                                                                  ["Statement: while block", "while (c) @ { a++; }"],
                                                                  ["Statement: do", "do @ { a++; } while (c);"],
                                                                  ["Statement: do while", "do { a++; } @ while (c);"],
                                                                  ["Statement: for body", "for (int i = 0; i < a; i++) @ b++;"],
                                                                  ["Statement: foreach", "foreach (var x in xs) @ a += x;"],
                                                                  ["Statement: try", "try @ { a++; } finally { b++; }"],
                                                                  ["Statement: catch", "try { a++; } @ catch (System.Exception) { b++; }"],
                                                                  ["Statement: finally", "try { a++; } @ finally { b++; }"],
                                                                  ["Statement: finally keyword", "try { a++; } finally @ { b++; }"],
                                                                  ["Statement: lock", "lock (o) @ a++;"],
                                                                  ["Statement: using statement", "using (var d = (System.IDisposable)o) @ a++;"],
                                                                  ["Statement: checked", "checked @ { a++; }"],
                                                                  ["Statement: block statement", "{ a++; @ b++; }"],
                                                                  ["Statement: label", "L: @ a++; if (c) goto L;"],
                                                                  [
                                                                      "Statement: switch section",
                                                                      "switch (a) { case 1: @ b++; break; @ case 2: @ default: break; @ }"
                                                                  ],
                                                                  [
                                                                      "Statement: switch braces",
                                                                      "switch (a) { case 1: { b++; @ break; } @ case 2: { a++; } @ break; }"
                                                                  ],
                                                                  ["Statement: declaration pair", "var x = 1; @ var y = 2; @ a = x + y;"],
                                                                  ["Statement: local function", "a++; @ int F() { return 1; } @ F();"],
                                                                  ["Statement: return", "a++; @ return;"],
                                                                  ["Statement: argument", "M(a, @ b, @ c, xs, o);"],
                                                                  ["Statement: argument on several lines", "M(a, @ b,\n          c, xs, o);"],
                                                                  ["Statement: argument behind its comma", "M(a, b, @\n          c, xs, o);"],
                                                                  ["Statement: parenthesis", "M(@ a, b, c, xs, o);"],
                                                                  ["Statement: array initializer", "var y = new[] { 1, @ 2 };"],
                                                                  ["Statement: object initializer", "var y = new { P = a, @ Q = b };"],
                                                                  ["Statement: collection expression", "int[] y = [ a, @ b ];"],
                                                                  [
                                                                      "Statement: collection behind a brace",
                                                                      "var y = new System.Collections.Generic.List<int> { @ 1, 2 };"
                                                                  ],
                                                                  ["Statement: chain", "var y = o.ToString() @ .Trim().Trim();"],
                                                                  ["Statement: wrapped chain", "var y = o.ToString() @\n.Trim()\n.Trim();"],
                                                                  ["Statement: parentheses", "var y = (a @ + b);"],
                                                                  ["Statement: lambda body", "System.Action f = () => { a++; @ b++; };"],
                                                                  [
                                                                      "Statement: query clauses",
                                                                      "var q = from x in System.Linq.Enumerable.Range(0, 1) @ where x > 0 @ orderby x @ select x;"
                                                                  ],
                                                                  [
                                                                      "Statement: query clauses of every other kind",
                                                                      "var q = from x in xs @ let y = x @ join z in xs on y equals z @ group y by z @ into g @ from w in g @ select w;"
                                                                  ],
                                                                  [
                                                                      "Statement: query clauses on several lines",
                                                                      "var q = from x in xs @\n                where x > 0 @\n                orderby x @\n                select x;"
                                                                  ],
                                                                  [
                                                                      "Statement: query clause, one comment",
                                                                      "var q = from x in xs where (x > 0) @ select x;"
                                                                  ],
                                                                  ["Statement: anonymous method argument", "N(@ delegate { });"],
                                                                  ["Statement: deconstruction", "var (x, @ y) = (1, @ 2);"],
                                                                  ["Statement: switch expression", "var y = a switch { 1 => 2, @ 3 => 4, _ => 5 };"],
                                                                  ["Statement: element access", "var y = xs[ @ a];"],
                                                                  ["Statement: pattern", "var y = o is string { Length: 1, @ Length: 2 };"],
                                                                  ["Statement: statement behind several spaces", "a++;    @    b++;"]
                                                              ];

    /// <summary>
    /// The positions inside a type body, each with a name and the members that hold the comment
    /// </summary>
    public static IEnumerable<object[]> MemberPositions => [
                                                               ["Member: attribute list", "[System.Obsolete] @ int P { get; set; }"],
                                                               [
                                                                   "Member: between attribute lists",
                                                                   "[System.Obsolete] @ [System.CLSCompliant(false)] int P { get; set; }"
                                                               ],
                                                               ["Member: accessor list", "int P { @ get; set; }"],
                                                               ["Member: accessor", "int P { get; @ set; }"],
                                                               [
                                                                   "Member: accessor bodies",
                                                                   "int P { get { return 1; } @ set { M(); } }\n\n    void M() { }"
                                                               ],
                                                               ["Member: accessor attribute", "int P { [System.Obsolete] @ get; set; }"],
                                                               ["Member: property initializer", "int P { get; } @ = 1;"],
                                                               ["Member: parameter", "void M(int a, @ int b) { a++; }"],
                                                               ["Member: parameters on several lines", "void M(int a, @\n        int b) { a++; }"],
                                                               ["Member: parameter parenthesis", "void M(@ int a) { a++; }"],
                                                               ["Member: method brace", "void M() @ { M(); }"],
                                                               ["Member: method body", "void M() { @ M(); }"],
                                                               ["Member: base call", "C() @ : this(1) { }\n\n    C(int a) { }"],
                                                               ["Member: constraint", "void M<T>() @ where T : class { }"],
                                                               ["Member: base list", "class D : A, @ I { int _d; }"],
                                                               ["Member: indexer", "int this[int a, @ int b] => a;"],
                                                               ["Member: type parameter", "void M<T, @ U>() { }"],
                                                               ["Member: operator", "public static C operator +(C a, @ C b) => a;"],
                                                               ["Member: event accessors", "event System.Action E { add { } @ remove { } }"],
                                                               ["Member: last member", "int _x; @"],
                                                               ["Member: destructor", "~C() @ { M(); }\n\n    void M() { }"]
                                                           ];

    /// <summary>
    /// The code around several comments that end a line, with a comment line below them, each with a name and the statements
    /// </summary>
    public static IEnumerable<object[]> SeveralCommentsPositions => [
                                                                        ["Return", "a++; @\n        // d\n        return;"],
                                                                        ["Statement without a blank line rule", "a++; @\n        // d\n        b++;"],
                                                                        ["If", "a++; @\n        // d\n        if (c) { b++; }"],
                                                                        ["While", "a++; @\n        // d\n        while (c) { b++; }"],
                                                                        ["For each", "a++; @\n        // d\n        foreach (var x in xs) { b++; }"],
                                                                        ["Throw", "a++; @\n        // d\n        throw null;"],
                                                                        ["Break", "while (c) { a++; @\n        // d\n        break; }"],
                                                                        ["Try", "a++; @\n        // d\n        try { b++; } finally { }"],
                                                                        ["Local function", "a++; @\n        // d\n        void L() { }"],
                                                                        ["Block statement", "a++; @\n        // d\n        { b++; }"],
                                                                        ["Closing brace", "if (c) { a++; @\n        // d\n        }"],
                                                                        ["Behind a declaration", "var x = 1; @\n        // d\n        return;"],
                                                                        [
                                                                            "Behind a declaration, in front of a declaration",
                                                                            "var x = 1; @\n        // d\n        var y = 2;"
                                                                        ],
                                                                        ["Behind a block", "if (c) { a++; } @\n        // d\n        b++;"],
                                                                        [
                                                                            "Behind a block, in front of return",
                                                                            "while (c) { a++; } @\n        // d\n        return;"
                                                                        ],
                                                                        [
                                                                            "Behind a body without braces",
                                                                            "if (c) a++; @\n        // d\n        return;"
                                                                        ],
                                                                        ["Behind the body of a loop", "while (c) a++; @\n        // d\n        b++;"],
                                                                        [
                                                                            "In front of else",
                                                                            "if (c) { a++; } @\n        // d\n        else { b++; }"
                                                                        ],
                                                                        ["Behind the brace of a block", "if (c) { @\n        // d\n        b++; }"],
                                                                        [
                                                                            "Behind a case label",
                                                                            "switch (a) { case 1: @\n        // d\n        b++; break; }"
                                                                        ],
                                                                        [
                                                                            "Between two switch sections",
                                                                            "switch (a) { case 1: break; @\n        // d\n        case 2: break; }"
                                                                        ],
                                                                        ["Argument", "M(a, @\n        // d\n        b, c, xs, o);"],
                                                                        ["Initializer element", "var ys = new[] { 1, @\n        // d\n        2 };"],
                                                                        ["Collection element", "int[] ys = [1, @\n        // d\n        2];"],
                                                                        [
                                                                            "Lambda body",
                                                                            "System.Action f = () => { a++; @\n        // d\n        return; };"
                                                                        ]
                                                                    ];

    /// <summary>
    /// What stands on the lines below several comments that end a line, each with a name and the statements
    /// </summary>
    public static IEnumerable<object[]> SeveralCommentsFollowers => [
                                                                        ["Delimited comment below", "a++; @\n        /* d */\n        return;"],
                                                                        [
                                                                            "Delimited and single-line comment below",
                                                                            "a++; @\n        /* d */ /// e\n        return;"
                                                                        ],
                                                                        [
                                                                            "Delimited documentation comment below",
                                                                            "a++; @\n        /** d */\n        return;"
                                                                        ],
                                                                        [
                                                                            "Two comment lines below",
                                                                            "a++; @\n        // d\n        // e\n        return;"
                                                                        ],
                                                                        [
                                                                            "Comment line and documentation comment below",
                                                                            "a++; @\n        // d\n        /// e\n        return;"
                                                                        ],
                                                                        ["Comment glued to the statement below", "a++; @\n        /* d */ return;"],
                                                                        [
                                                                            "Blank line above the comment below",
                                                                            "a++; @\n\n        // d\n        return;"
                                                                        ],
                                                                        [
                                                                            "Two blank lines above the comment below",
                                                                            "a++; @\n\n\n        // d\n        b++;"
                                                                        ],
                                                                        ["Nothing below", "a++; @\n        return;"],
                                                                        [
                                                                            "Pragma below",
                                                                            "a++; @\n\n        #pragma warning disable CS0162\n        return;"
                                                                        ],
                                                                        [
                                                                            "Comment and pragma below",
                                                                            "a++; @\n        // d\n        #pragma warning disable CS0162\n        return;"
                                                                        ],
                                                                        [
                                                                            "Disabled text below",
                                                                            "a++; @\n\n        #if NEVER\n        b++;\n        #endif\n        return;"
                                                                        ],
                                                                        [
                                                                            "Comment and disabled text below",
                                                                            "a++; @\n        // d\n        #if NEVER\n        b++;\n        #endif\n        return;"
                                                                        ],
                                                                        [
                                                                            "Active conditional group below",
                                                                            "a++; @\n\n        #if !NEVER\n        b++;\n        #endif\n        return;"
                                                                        ]
                                                                    ];

    /// <summary>
    /// The positions of a comment that starts its line, each with a name and the code, in which the place of the comment stands at
    /// the start of the line of the code behind it
    /// </summary>
    public static IEnumerable<object[]> OwnLinePositions => [
                                                                ["Statement", CreateMethodDocument("a++;\n@b++;")],
                                                                ["First statement", CreateMethodDocument("@b++;")],
                                                                ["Statement below a comment", CreateMethodDocument("a++; // x\n@b++;")],
                                                                ["Closing brace of a block", CreateMethodDocument("if (c)\n{\na++;\n@}")],
                                                                ["Else", CreateMethodDocument("if (c)\n{\na++;\n}\n@else\n{\nb++;\n}")],
                                                                ["Opening brace", CreateMethodDocument("while (c)\n@{\na++;\n}")],
                                                                ["Block statement", CreateMethodDocument("a++;\n@{\nb++;\n}")],
                                                                ["If statement", CreateMethodDocument("a++;\n@if (c)\n{\nb++;\n}")],
                                                                ["Return", CreateMethodDocument("a++;\n@return;")],
                                                                ["Local function", CreateMethodDocument("a++;\n@int F() { return 1; }\n\nF();")],
                                                                ["Local declaration", CreateMethodDocument("var x = 1;\n@var y = 2;\n\na = x + y;")],
                                                                [
                                                                    "Switch section",
                                                                    CreateMethodDocument("switch (a)\n{\ncase 1:\nb++;\nbreak;\n@case 2:\na++;\nbreak;\n}")
                                                                ],
                                                                [
                                                                    "First statement of a section",
                                                                    CreateMethodDocument("switch (a)\n{\ncase 1:\n@b++;\na++;\nbreak;\n}")
                                                                ],
                                                                [
                                                                    "Terminal break",
                                                                    CreateMethodDocument("switch (a)\n{\ncase 1:\nb++;\na++;\n@break;\n}")
                                                                ],
                                                                ["Argument", CreateMethodDocument("M(a,\n@b,\nc, xs, o);")],
                                                                ["First argument", CreateMethodDocument("M(\n@a, b, c, xs, o);")],
                                                                ["Array element", CreateMethodDocument("var y = new[]\n{\n1,\n@2\n};")],
                                                                ["Collection element", CreateMethodDocument("int[] y = [\n1,\n@2\n];")],
                                                                ["Chain link", CreateMethodDocument("var y = o.ToString()\n@.Trim()\n.Trim();")],
                                                                [
                                                                    "Query clause",
                                                                    CreateMethodDocument("var q = from x in xs\n@where x > 0\nselect x;")
                                                                ],
                                                                [
                                                                    "Switch expression arm",
                                                                    CreateMethodDocument("var y = a switch\n{\n1 => 2,\n@_ => 5\n};")
                                                                ],
                                                                [
                                                                    "Behind an attribute list",
                                                                    CreateTypeDocument("[System.Obsolete]\n@void N()\n{\n}")
                                                                ],
                                                                [
                                                                    "Between attribute lists",
                                                                    CreateTypeDocument("[System.Obsolete]\n@[System.CLSCompliant(false)]\nvoid N()\n{\n}")
                                                                ],
                                                                ["Parameter", CreateTypeDocument("void N(int a,\n@int b)\n{\n}")],
                                                                ["Accessor", CreateTypeDocument("int P\n{\nget => 1;\n@set { }\n}")],
                                                                ["Closing brace of a type", CreateTypeDocument("int _a;\n@")],
                                                                ["Using directive", "using System;\n@using System.Linq;\n\nclass C\n{\nint _a;\n}"],
                                                                [
                                                                    "First using directive",
                                                                    "@using System;\nusing System.Linq;\n\nclass C\n{\nint _a;\n}"
                                                                ],
                                                                ["Namespace", "@namespace N\n{\nclass C\n{\nint _a;\n}\n}"],
                                                                ["Type behind its attribute list", "[System.Obsolete]\n@class C\n{\nint _a;\n}"]
                                                            ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that statements with a <c>/** */</c> comment that documents nothing are laid out as with a <c>/* */</c> comment there
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The statements, with the place of the comment marked</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DynamicData(nameof(StatementPositions))]
    public void StatementsWithDelimitedDocumentationCommentAreLaidOutAsWithAnOrdinaryComment(string position, string code)
    {
        // Act & Assert
        AssertFormatsAsOrdinaryTwin(CreateMethodDocument(code.Replace(CommentPlace, "/** x */")));
    }

    /// <summary>
    /// Verifies that statements with a <c>///</c> comment that documents nothing are laid out as with a <c>//</c> comment there
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The statements, with the place of the comment marked</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DynamicData(nameof(StatementPositions))]
    public void StatementsWithSingleLineDocumentationCommentAreLaidOutAsWithAnOrdinaryComment(string position, string code)
    {
        // Act & Assert
        AssertFormatsAsOrdinaryTwin(CreateMethodDocument(code.Replace($"{CommentPlace} ", CommentPlace).Replace(CommentPlace, "/// x\n        ")));
    }

    /// <summary>
    /// Verifies that members with a <c>/** */</c> comment that documents nothing are laid out as with a <c>/* */</c> comment there
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The members, with the place of the comment marked</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DynamicData(nameof(MemberPositions))]
    public void MembersWithDelimitedDocumentationCommentAreLaidOutAsWithAnOrdinaryComment(string position, string code)
    {
        // Act & Assert
        AssertFormatsAsOrdinaryTwin(CreateTypeDocument(code.Replace(CommentPlace, "/** x */")));
    }

    /// <summary>
    /// Verifies that members with a <c>///</c> comment that documents nothing are laid out as with a <c>//</c> comment there
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The members, with the place of the comment marked</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DynamicData(nameof(MemberPositions))]
    public void MembersWithSingleLineDocumentationCommentAreLaidOutAsWithAnOrdinaryComment(string position, string code)
    {
        // Act & Assert
        AssertFormatsAsOrdinaryTwin(CreateTypeDocument(code.Replace($"{CommentPlace} ", CommentPlace).Replace(CommentPlace, "/// x\n        ")));
    }

    /// <summary>
    /// Verifies that a <c>/** */</c>, a <c>/* */</c>, and a <c>///</c> comment behind code that document nothing are laid out as three ordinary
    /// comments there, whatever stands in front of them, below them, and behind that
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The statements, with the place of the comments marked</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DynamicData(nameof(SeveralCommentsPositions))]
    [DynamicData(nameof(SeveralCommentsFollowers))]
    public void SeveralCommentsWithSingleLineDocumentationCommentLastAreLaidOutAsOrdinaryComments(string position, string code)
    {
        // Act & Assert
        AssertFormatsAsOrdinaryTwin(CreateMethodDocument(code.Replace(CommentPlace, "/** x */ /* y */ /// z")));
    }

    /// <summary>
    /// Verifies that a <c>/** */</c>, a <c>/* */</c>, and a second <c>/** */</c> comment behind code that document nothing are laid out as three ordinary
    /// comments there, whatever stands in front of them, below them, and behind that
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The statements, with the place of the comments marked</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DynamicData(nameof(SeveralCommentsPositions))]
    [DynamicData(nameof(SeveralCommentsFollowers))]
    public void SeveralCommentsWithDelimitedDocumentationCommentLastAreLaidOutAsOrdinaryComments(string position, string code)
    {
        // Act & Assert
        AssertFormatsAsOrdinaryTwin(CreateMethodDocument(code.Replace(CommentPlace, "/** x */ /* y */ /** z */")));
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment on a line of its own that documents nothing keeps its text and gets the blank lines and the
    /// column of a <c>//</c> comment in the same place, whatever blank lines the author wrote around it
    /// </summary>
    /// <param name="position">The position</param>
    /// <param name="code">The code</param>
    [TestMethod]
    [DynamicData(nameof(OwnLinePositions))]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-010")]
    public void SingleLineDocumentationCommentOnItsOwnLineIsLaidOutAsAnOrdinaryComment(string position, string code)
    {
        foreach (var comment in new[] { "/// x\n", "/// x\n\n\n", "\n/// x\n\n", "///<c>x</c>\n///   \n///\ty\n\n" })
        {
            AssertFormatsAsOrdinaryTwin(code.Replace(CommentPlace, comment));
        }
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment on a line of its own that documents nothing gets the blank lines and the column of a
    /// <c>/* */</c> comment in the same place, whatever blank lines the author wrote around it
    /// </summary>
    /// <param name="position">The position</param>
    /// <param name="code">The code</param>
    [TestMethod]
    [DynamicData(nameof(OwnLinePositions))]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-010")]
    public void DelimitedDocumentationCommentOnItsOwnLineIsLaidOutAsAnOrdinaryComment(string position, string code)
    {
        foreach (var comment in new[] { "/** x */\n", "/** x */\n\n\n", "\n/** x */\n\n" })
        {
            AssertFormatsAsOrdinaryTwin(code.Replace(CommentPlace, comment));
        }
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment that starts the line of the code behind it and documents nothing gets the blank lines and the
    /// column of a <c>/* */</c> comment in the same place, with and without a blank line above it
    /// </summary>
    /// <param name="position">The position</param>
    /// <param name="code">The code</param>
    [TestMethod]
    [DynamicData(nameof(OwnLinePositions))]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-018")]
    public void DelimitedDocumentationCommentThatSharesItsLineWithCodeIsLaidOutAsAnOrdinaryComment(string position, string code)
    {
        foreach (var comment in new[] { "/** x */ ", "\n/** x */ ", "\n\n\n/** x */ " })
        {
            AssertFormatsAsOrdinaryTwin(code.Replace(CommentPlace, comment));
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a document that holds the statements in a method body
    /// </summary>
    /// <param name="statements">The statements</param>
    /// <returns>The document</returns>
    private static string CreateMethodDocument(string statements)
    {
        return $"class C\n{{\n    void M(int a, int b, bool c, int[] xs, object o)\n    {{\n        {statements}\n    }}\n}}";
    }

    /// <summary>
    /// Creates a document that holds the members in a type body
    /// </summary>
    /// <param name="members">The members</param>
    /// <returns>The document</returns>
    private static string CreateTypeDocument(string members)
    {
        return $"class C\n{{\n    {members}\n}}";
    }

    /// <summary>
    /// Asserts that the formatter supports the input, and that its output is the output for the same code with ordinary comments, with the delimiters of the
    /// documentation comments written back
    /// </summary>
    /// <param name="input">The code with the documentation comments</param>
    private void AssertFormatsAsOrdinaryTwin(string input)
    {
        AssertSupported(input);

        var twin = input.Replace("/**", "/*=").Replace("///", "//=");
        var expected = FormatWithPipeline(twin, "\n").Replace("/*=", "/**").Replace("//=", "///");

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}