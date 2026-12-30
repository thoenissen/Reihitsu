using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the gaps of FMT-UNSUP-017 that FMT-BREAK-066 and FMT-BREAK-067 join: a comment, a directive, or disabled text behind
/// the keyword of a type declaration or a namespace, a directive or disabled text behind the <c>using</c> of a using declaration,
/// and a comment, a directive, or disabled text in front of the designation of a recursive or list pattern. Each gap is checked
/// for every keyword and every pattern, with every kind of trivia, on one line and across lines, in every documentation mode, next
/// to the places beside it that stay supported, with the shapes that keep their own reason, through every entry point, for
/// node-level inputs that hold only part of the gap, and for the closure of the formatter's output, each under LF and CRLF line
/// endings
/// </summary>
[TestClass]
public class UnsupportedDeclarationKeywordAndDesignationCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text behind the keyword of a type declaration
    /// </summary>
    private const string TypeKeywordReason = "a comment or directive between a type declaration's keyword and its name";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text behind the keyword of a namespace
    /// </summary>
    private const string NamespaceKeywordReason = "a comment or directive between namespace and its name";

    /// <summary>
    /// The reason the formatter gives for a directive or disabled text behind the <c>using</c> of a using declaration
    /// </summary>
    private const string UsingDeclarationReason = "a comment or directive between using and its declaration's type";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text in front of the designation of a recursive or
    /// list pattern
    /// </summary>
    private const string PatternDesignationReason = "a comment or directive in front of the designation of a pattern";

    /// <summary>
    /// A nested class <c>D</c> that holds a block comment behind its keyword, beside a method <c>N</c> that holds none
    /// </summary>
    private const string RefusedTypeBesideFormattableMethod = """
                                                              class C
                                                              {
                                                                  class /* c */ D;

                                                                  void N(){ }
                                                              }
                                                              """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The parse options of C# 15, the version that introduces union declarations
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment behind the keyword of a type declaration, in front of the designation of a
    /// property pattern and of a list pattern, and a conditional group behind a record's <c>record</c> are refused, the input is
    /// returned unchanged, and the first comment, which starts in line 3, column 11, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleTypeKeywordRecordAndPatternDesignationGapsAreUnsupported()
    {
        const string input = """
                             namespace N
                             {
                                 class /* c1 */ C
                                 {
                                     void M(object o, int[] a)
                                     {
                                         if (o is { } // c2
                                             r)
                                         {
                                         }

                                         if (a is [] /* c3 */ l)
                                         {
                                         }
                                     }
                                 }

                                 record
                             #if X
                             #endif
                                     class R;
                             }
                             """;

        AssertUnsupportedFor(TypeKeywordReason, input, "/* c1 */");
        AssertStartsAt(input, 2, 10);
    }

    /// <summary>
    /// Verifies each further place of the first specification example on its own: the input is refused with the place's reason
    /// </summary>
    /// <param name="reason">The reason of the place</param>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(PatternDesignationReason, "class C\n{\n    void M(object o)\n    {\n        if (o is { } // c2\n            r)\n        {\n        }\n    }\n}", "// c2", DisplayName = "End-of-line comment in front of a property pattern's designation")]
    [DataRow(PatternDesignationReason, "class C\n{\n    void M(int[] a)\n    {\n        if (a is [] /* c3 */ l)\n        {\n        }\n    }\n}", "/* c3 */", DisplayName = "Block comment in front of a list pattern's designation on one line")]
    [DataRow(TypeKeywordReason, "namespace N\n{\n    record\n#if X\n#endif\n        class R;\n}", "#if X", DisplayName = "Conditional group behind a record's record keyword")]
    public void EachPlaceOfTheSpecExampleIsUnsupported(string reason, string input, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the <c>namespace</c> keyword is refused, and the comment, which starts
    /// in line 1, column 11, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentBehindTheNamespaceKeywordIsUnsupported()
    {
        const string input = """
                             namespace // c
                                 N
                             {
                                 class C;
                             }
                             """;

        AssertUnsupportedFor(NamespaceKeywordReason, input, "// c");
        AssertStartsAt(input, 0, 10);
    }

    /// <summary>
    /// Verifies the specification example: a conditional group behind the <c>using</c> of a using declaration is refused, and the
    /// <c>#if X</c>, which starts in line 6, column 1, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleConditionalGroupBehindTheUsingOfAUsingDeclarationIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     using
                             #if X
                             #endif
                                         var w = new System.IO.MemoryStream();
                                 }
                             }
                             """;

        AssertUnsupportedFor(UsingDeclarationReason, input, "#if X");
        AssertStartsAt(input, 5, 0);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment in front of a namespace and a type declaration, behind a
    /// type's name, inside a property pattern, behind a designation, and behind the <c>using</c> of a using statement, and a
    /// conditional group there, do not refuse the input, and the input is formatted, unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentsNextToTheGapsAreSupported()
    {
        const string input = """
                             // c1
                             namespace N
                             {
                                 // c2
                                 class C<T> // c3
                                 {
                                     void M(object o)
                                     {
                                         if (o is { /* c4 */ } r) // c5
                                         {
                                         }

                                         using /* c6 */ (var w = new System.IO.MemoryStream())
                                         {
                                         }

                                         using
                             #if X
                             #endif
                                             (var v = new System.IO.MemoryStream())
                                         {
                                         }
                                     }
                                 }
                             }
                             """;

        AssertSupported(input);
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the examples of the table's rows: each is refused with the row's reason
    /// </summary>
    /// <param name="reason">The reason of the row</param>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(TypeKeywordReason, "enum // c\n    E\n{\n    A\n}", "// c", DisplayName = "End-of-line comment behind enum")]
    [DataRow(TypeKeywordReason, "record // c\n    class R;", "// c", DisplayName = "End-of-line comment behind a record's record keyword")]
    [DataRow(TypeKeywordReason, "record class /* c */ R;", "/* c */", DisplayName = "Block comment behind a record's class keyword")]
    [DataRow(NamespaceKeywordReason, "namespace /* c */ N;\n\nclass C;", "/* c */", DisplayName = "Block comment behind the keyword of a file-scoped namespace")]
    [DataRow(UsingDeclarationReason, "class C\n{\n    async System.Threading.Tasks.Task M()\n    {\n        await using\n#pragma warning disable CS0618\n            var w = new System.IO.MemoryStream();\n    }\n}", "#pragma warning disable CS0618", DisplayName = "Pragma behind the using of an await using declaration")]
    [DataRow(PatternDesignationReason, "class C\n{\n    void M(object o)\n    {\n        if (o is { } /* c */ r)\n        {\n        }\n    }\n}", "/* c */", DisplayName = "Block comment in front of a property pattern's designation")]
    [DataRow(PatternDesignationReason, "class C\n{\n    void M(int[] a)\n    {\n        if (a is [] // c\n            l)\n        {\n        }\n    }\n}", "// c", DisplayName = "End-of-line comment in front of a list pattern's designation")]
    [DataRow(PatternDesignationReason, "class C\n{\n    record R(int X);\n\n    void M(object o)\n    {\n        switch (o)\n        {\n            case R(1) /* c */ p:\n                break;\n        }\n    }\n}", "/* c */", DisplayName = "Block comment in front of a positional pattern's designation in a case label")]
    [DataRow(PatternDesignationReason, "class C\n{\n    int M(object o)\n    {\n        return o switch\n               {\n                   { } // c\n                       s => 1,\n                   _ => 0,\n               };\n    }\n}", "// c", DisplayName = "End-of-line comment in front of a designation in a switch arm")]
    public void TableExamplesAreUnsupported(string reason, string input, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies the table's example of a union: a block comment behind the <c>union</c> keyword is refused with the reason of a type
    /// declaration's keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void BlockCommentBehindTheUnionKeywordIsUnsupported()
    {
        AssertUnsupportedFor(TypeKeywordReason, "union /* c */ U(int, string);", "/* c */", parseOptions: _cSharp15);
    }

    /// <summary>
    /// Verifies that the gap behind the keyword of a type declaration that is no record is refused: a class, a struct, an
    /// interface, an enum, a type with modifiers, a nested type, a generic class, and a class with a primary constructor
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class /* c */ C;", DisplayName = "Class")]
    [DataRow("struct /* c */ S;", DisplayName = "Struct")]
    [DataRow("interface /* c */ I;", DisplayName = "Interface")]
    [DataRow("enum /* c */ E\n{\n    A\n}", DisplayName = "Enum")]
    [DataRow("public static partial class /* c */ P;", DisplayName = "Class with modifiers")]
    [DataRow("ref struct /* c */ S;", DisplayName = "Ref struct")]
    [DataRow("class C\n{\n    struct /* c */ S;\n}", DisplayName = "Nested struct")]
    [DataRow("class /* c */ G<T>\n    where T : class;", DisplayName = "Generic class with a constraint")]
    [DataRow("class /* c */ P(int x);", DisplayName = "Class with a primary constructor")]
    public void GapBehindTheKeywordOfAClassAStructAnInterfaceAndAnEnumIsUnsupported(string input)
    {
        AssertUnsupportedFor(TypeKeywordReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that the gap behind the keyword of a record and both gaps of a record class and of a record struct are
    /// refused
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("record /* c */ R(int X);", DisplayName = "Record")]
    [DataRow("record /* c */ class R;", DisplayName = "Record keyword of a record class")]
    [DataRow("record class /* c */ R;", DisplayName = "Class keyword of a record class")]
    [DataRow("record /* c */ struct R;", DisplayName = "Record keyword of a record struct")]
    [DataRow("record struct /* c */ R;", DisplayName = "Struct keyword of a record struct")]
    public void EveryKeywordGapOfARecordIsUnsupported(string input)
    {
        AssertUnsupportedFor(TypeKeywordReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that every kind of trivia behind a type declaration's keyword refuses the input, on one line and across lines
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class // c\n    C;", "// c", DisplayName = "End-of-line comment")]
    [DataRow("class\n    // c\n    C;", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("class\n    /* c */\n    C;", "/* c */", DisplayName = "Block comment on a line of its own")]
    [DataRow("class /** c */ C;", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("class\n#if X\n#endif\n    C;", "#if X", DisplayName = "Conditional group")]
    [DataRow("class\n#if false\n    disabled\n#endif\n    C;", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("class\n#pragma warning disable CS0168\n    C;", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    public void EveryTriviaBehindATypeKeywordIsUnsupported(string input, string reported)
    {
        AssertUnsupportedFor(TypeKeywordReason, input, reported);
    }

    /// <summary>
    /// Verifies the change doc's example of a region directive behind a type's keyword: the row's reason is given, not the one of
    /// a region inside a member, and the <c>#endregion</c>, which starts in line 5, column 1, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void RegionDirectiveBehindATypeKeywordGivesTheRowsReason()
    {
        const string input = """
                             namespace N
                             {
                             #region R
                                 class
                             #endregion
                                     C
                                 {
                                     int _f;
                                 }
                             }
                             """;

        AssertUnsupportedFor(TypeKeywordReason, input, "#endregion");
        AssertStartsAt(input, 4, 0);
    }

    /// <summary>
    /// Verifies that every kind of trivia behind a namespace's keyword refuses the input, for a block-scoped and a file-scoped
    /// namespace and for a qualified name
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("namespace /* c */ N\n{\n    class C;\n}", "/* c */", DisplayName = "Block comment, block-scoped")]
    [DataRow("namespace /* c */ A.B\n{\n    class C;\n}", "/* c */", DisplayName = "Block comment in front of a qualified name")]
    [DataRow("namespace\n    // c\n    N;\n\nclass C;", "// c", DisplayName = "Comment on a line of its own, file-scoped")]
    [DataRow("namespace /** c */ N;\n\nclass C;", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("namespace\n#if X\n#endif\n    N\n{\n    class C;\n}", "#if X", DisplayName = "Conditional group")]
    [DataRow("namespace\n#if false\n    M\n#endif\n    N;\n\nclass C;", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("namespace\n#pragma warning disable CS0168\n    N;\n\nclass C;", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    public void EveryTriviaBehindANamespaceKeywordIsUnsupported(string input, string reported)
    {
        AssertUnsupportedFor(NamespaceKeywordReason, input, reported);
    }

    /// <summary>
    /// Verifies that a directive or disabled text behind the <c>using</c> of a using declaration refuses the input, also behind
    /// the <c>using</c> of an <c>await using</c> declaration, and a region directive there gives the row's reason
    /// </summary>
    /// <param name="statement">The statement inside an async method</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        using\n#if X\n#endif\n            var w = new System.IO.MemoryStream();", "#if X", DisplayName = "Conditional group")]
    [DataRow("        using\n#if false\n            disabled\n#endif\n            var w = new System.IO.MemoryStream();", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("        using\n#pragma warning disable CS0618\n            var w = new System.IO.MemoryStream();", "#pragma warning disable CS0618", DisplayName = "Pragma")]
    [DataRow("        using\n#region R\n#endregion\n            var w = new System.IO.MemoryStream();", "#region R", DisplayName = "Region directive")]
    [DataRow("        await using\n#if X\n#endif\n            var w = new System.IO.MemoryStream();", "#if X", DisplayName = "Conditional group behind await using")]
    [DataRow("        using\n#if X\n#endif\n            System.IO.MemoryStream w = new();", "#if X", DisplayName = "Conditional group in front of an explicit type")]
    public void DirectiveBehindTheUsingOfAUsingDeclarationIsUnsupported(string statement, string reported)
    {
        AssertUnsupportedFor(UsingDeclarationReason, WrapInAsyncMethod(statement), reported);
    }

    /// <summary>
    /// Verifies that every kind of trivia in front of the designation of a recursive or list pattern refuses the input, on one line
    /// and across lines
    /// </summary>
    /// <param name="condition">The condition of an <c>if</c> statement over <c>o</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("o is { } // c\n            r", "// c", DisplayName = "End-of-line comment")]
    [DataRow("o is { }\n            // c\n            r", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("o is { } /** c */ r", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("o is { }\n#if X\n#endif\n            r", "#if X", DisplayName = "Conditional group")]
    [DataRow("o is { }\n#if false\n            disabled\n#endif\n            r", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("o is { }\n#pragma warning disable CS0168\n            r", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    [DataRow("o is { }\n#region R\n#endregion\n            r", "#region R", DisplayName = "Region directive")]
    public void EveryTriviaInFrontOfADesignationIsUnsupported(string condition, string reported)
    {
        AssertUnsupportedFor(PatternDesignationReason, WrapInMethod($"        if ({condition})\n        {{\n        }}"), reported);
    }

    /// <summary>
    /// Verifies that the gap in front of the designation of every recursive and list pattern is refused: behind a property
    /// clause, a positional clause, a tuple's positional clause, a typed property pattern, a positional pattern with a
    /// property clause, a list pattern, and in front of a discard
    /// </summary>
    /// <param name="statement">The statement inside the method</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        if (o is { } /* c */ r)\n        {\n        }", DisplayName = "Property pattern")]
    [DataRow("        if (o is R(1, 2) /* c */ p)\n        {\n        }", DisplayName = "Typed positional pattern")]
    [DataRow("        if (t is (1, 2) /* c */ p)\n        {\n        }", DisplayName = "Positional pattern of a tuple")]
    [DataRow("        if (o is R { X: 1 } /* c */ q)\n        {\n        }", DisplayName = "Typed property pattern")]
    [DataRow("        if (o is R(1, 2) { X: 1 } /* c */ u)\n        {\n        }", DisplayName = "Positional pattern with a property clause")]
    [DataRow("        if (a is [1, 2] /* c */ l)\n        {\n        }", DisplayName = "List pattern")]
    [DataRow("        if (o is { } /* c */ _)\n        {\n        }", DisplayName = "Discard designation")]
    public void GapInFrontOfTheDesignationOfEveryKindOfPatternIsUnsupported(string statement)
    {
        AssertUnsupportedFor(PatternDesignationReason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies that the gap in front of the designation of a pattern is refused inside an enclosing property pattern and
    /// list pattern, in front of a combinator, inside an argument, in a <c>case</c> label with a <c>when</c> guard, and in a
    /// switch arm
    /// </summary>
    /// <param name="statement">The statement inside the method</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        if (n is { P: { } /* c */ x })\n        {\n        }", DisplayName = "Nested inside a property pattern")]
    [DataRow("        if (a is [1, .. [] /* c */ v])\n        {\n        }", DisplayName = "Nested inside a slice of a list pattern")]
    [DataRow("        if (o is { } /* c */ w and not null)\n        {\n        }", DisplayName = "In front of a combinator")]
    [DataRow("        Use(o is { } /* c */ r);", DisplayName = "Inside an argument")]
    [DataRow("        switch (o)\n        {\n            case { } /* c */ c when c != null:\n                break;\n        }", DisplayName = "Case label with a when guard")]
    [DataRow("        var k = o switch\n                {\n                    [] /* c */ s => 1,\n                    _ => 0,\n                };", DisplayName = "List pattern in a switch arm")]
    public void GapInFrontOfADesignationIsUnsupportedWhereverThePatternStands(string statement)
    {
        AssertUnsupportedFor(PatternDesignationReason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies that the gap is checked wherever the pattern or the type stands: a pattern inside a lambda in a field's initializer,
    /// and a type declared in a nested namespace
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(PatternDesignationReason, "using System;\n\nclass C\n{\n    private Func<object, bool> _a = o => o is { } /* c */ r && r != null;\n}", DisplayName = "Pattern inside a lambda in a field's initializer")]
    [DataRow(TypeKeywordReason, "namespace A\n{\n    namespace B\n    {\n        interface /* c */ I;\n    }\n}", DisplayName = "Type inside a nested namespace")]
    [DataRow(NamespaceKeywordReason, "namespace A\n{\n    namespace /* c */ B\n    {\n        class C;\n    }\n}", DisplayName = "Nested namespace")]
    public void GapIsCheckedWhereverItStands(string reason, string input)
    {
        AssertUnsupportedFor(reason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a documentation comment in each new gap refuses the input in every documentation mode, in which it is a
    /// documentation comment or an ordinary comment; behind the <c>using</c> of a using declaration, a comment gives the reason of
    /// a comment inside a variable declaration
    /// </summary>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Diagnose)]
    public void DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode(DocumentationMode documentationMode)
    {
        var parseOptions = CSharpParseOptions.Default.WithDocumentationMode(documentationMode);

        AssertUnsupportedFor(TypeKeywordReason,
                             "class\n    /// <summary>c</summary>\n    C;",
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(TypeKeywordReason, "record class /** c */ R;", "/** c */", parseOptions: parseOptions);
        AssertUnsupportedFor(NamespaceKeywordReason,
                             "namespace\n    /// <summary>c</summary>\n    N;\n\nclass C;",
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(PatternDesignationReason,
                             WrapInMethod("        if (o is { }\n            /// <summary>c</summary>\n            r)\n        {\n        }"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(VariableDeclarationCommentReason,
                             WrapInAsyncMethod("        using\n            /// <summary>c</summary>\n            var w = new System.IO.MemoryStream();"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies the shapes that keep their own reason: a comment behind the <c>using</c> of a using declaration and of an
    /// <c>await using</c> declaration keeps the reason of a comment inside a variable declaration, and a comment between the keywords
    /// of a <c>ref</c> or <c>scoped</c> type keeps the reason of a comment inside a declaration's type, or, in a local, the reason of a
    /// comment inside a variable declaration
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(VariableDeclarationCommentReason, "    async Task M2()\n    {\n        await using /* c */ var w = new System.IO.MemoryStream();\n    }", DisplayName = "Comment behind the using of an await using declaration")]
    [DataRow(VariableDeclarationCommentReason, "    void M2()\n    {\n        using\n            /* c */\n            var w = new System.IO.MemoryStream();\n    }", DisplayName = "Comment on a line of its own behind the using of a using declaration")]
    [DataRow(DeclarationTypeCommentReason, "    ref readonly /* c */ int R()\n    {\n        return ref _f;\n    }", DisplayName = "Behind the readonly of a ref readonly return type")]
    [DataRow(DeclarationTypeCommentReason, "    ref /* c */ readonly int R()\n    {\n        return ref _f;\n    }", DisplayName = "Behind the ref of a ref readonly return type")]
    [DataRow(DeclarationTypeCommentReason, "    delegate ref /* c */ int D();", DisplayName = "Behind the ref of a delegate's return type")]
    [DataRow(DeclarationTypeCommentReason, "    void M2(Span<int> s)\n    {\n        foreach (scoped /* c */ ref int j in s)\n        {\n        }\n    }", DisplayName = "Behind the scoped of a foreach loop variable's type")]
    [DataRow(VariableDeclarationCommentReason, "    void M2()\n    {\n        scoped /* c */ ref int b = ref _f;\n    }", DisplayName = "Behind the scoped of a local's type")]
    public void OtherShapesKeepTheirReason(string reason, string member)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies the other side of the gaps: a comment next to them but outside does not refuse the input — in front of a type
    /// declaration and a namespace, behind a type's name, behind a namespace's name, behind a constraint's <c>class</c>, between a
    /// <c>ref struct</c>'s modifier and an attribute, inside a property pattern and a list pattern in front of the closing token,
    /// behind a designation, and behind the <c>using</c> of a using statement
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("// c\nclass C;", DisplayName = "In front of a type declaration")]
    [DataRow("/* c */ namespace N;\n\nclass C;", DisplayName = "In front of a namespace")]
    [DataRow("class C // c\n{\n    int _f;\n}", DisplayName = "Behind a type's name")]
    [DataRow("namespace N // c\n{\n    class C;\n}", DisplayName = "Behind a namespace's name")]
    [DataRow("class C<T>\n    where T : class // c\n{\n    int _f;\n}", DisplayName = "Behind a constraint's class keyword")]
    [DataRow("class C\n{\n    void M(object o)\n    {\n        if (o is { /* c */ } r)\n        {\n        }\n    }\n}", DisplayName = "Inside a property pattern")]
    [DataRow("class C\n{\n    void M(int[] a)\n    {\n        if (a is [1 /* c */] l)\n        {\n        }\n    }\n}", DisplayName = "Inside a list pattern")]
    [DataRow("class C\n{\n    void M(object o)\n    {\n        if (o is { } r /* c */ && r != null)\n        {\n        }\n    }\n}", DisplayName = "Behind a designation")]
    [DataRow("class C\n{\n    void M()\n    {\n        using /* c */ (var w = new System.IO.MemoryStream())\n        {\n        }\n    }\n}", DisplayName = "Behind the using of a using statement")]
    public void CommentNextToTheGapsIsSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies that a gap inside disabled text is not checked: where <c>X</c> is not defined, the type is disabled text and the
    /// input is formatted, and where it is defined, the input is refused
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void GapInDisabledTextIsNotChecked(bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;
        const string input = "class C;\n\n#if X\nclass /* c */ D;\n#endif";

        if (defineX)
        {
            AssertUnsupportedFor(TypeKeywordReason, input, "/* c */", parseOptions: parseOptions);
        }
        else
        {
            AssertSupported(input, parseOptions);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the comment
    /// behind the nested type's keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task FormatDocumentAsyncRefusesTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedTypeBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);

                var result = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(result.Unsupported, text);
            }
        }
    }

    /// <summary>
    /// Verifies that the node-level entry points refuse a target or a context that holds the nested type with the comment behind its
    /// keyword, and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task NodeLevelEntryPointsRefuseATargetThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedTypeBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var outer = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single(declaration => declaration.Identifier.ValueText == "C");
                var nested = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single(declaration => declaration.Identifier.ValueText == "D");
                var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                var nodeResult = ReihitsuFormatter.FormatNode(nested, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(nested.ToFullString(), nodeResult.Output.ToFullString());
                AssertReportsComment(nodeResult.Unsupported, text);

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     nested,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(targetResult.Unsupported, text);

                var contextResult = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                 method,
                                                                                                 outer,
                                                                                                 cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await contextResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(contextResult.Unsupported, text);

                var besideResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     method,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(besideResult.Unsupported);
                Assert.AreNotEqual(text,
                                   (await besideResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                   "The method beside the shape must be formatted.");
            }
        }
    }

    /// <summary>
    /// Verifies that a node-level input holds a new gap only when it holds both tokens around it: a property pattern's clause, a
    /// designation, and a namespace's name do not hold the shape, while the pattern, the namespace, and the type declaration do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape()
    {
        const string input = "namespace\n    /* c1 */\n    N\n{\n    class C\n    {\n        void M(object o)\n        {\n            if (o is { } /* c2 */\n                // c3\n                r)\n            {\n            }\n        }\n    }\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var namespaceDeclaration = root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single();
            var pattern = root.DescendantNodes().OfType<RecursivePatternSyntax>().Single();

            foreach (var node in new SyntaxNode[] { namespaceDeclaration.Name, pattern.PropertyPatternClause, pattern.Designation })
            {
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(node), $"The node '{node.Kind()}' holds only one token of the gap.");
            }

            Assert.IsNull(ReihitsuFormatter.FormatNode(pattern.PropertyPatternClause, cancellationToken: TestContext.CancellationToken).Unsupported);

            Assert.AreEqual(NamespaceKeywordReason, ReihitsuFormatter.FindUnsupportedSyntax(namespaceDeclaration)?.Reason);
            Assert.AreEqual(PatternDesignationReason, ReihitsuFormatter.FindUnsupportedSyntax(pattern)?.Reason);
            Assert.AreEqual(PatternDesignationReason, ReihitsuFormatter.FindUnsupportedSyntax(pattern.Parent)?.Reason);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a type declaration,
    /// a namespace, and a pattern built with a comment in the gap are refused, and the same nodes without the comment are not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        AssertBuiltNode(TypeKeywordReason,
                        SyntaxFactory.ParseMemberDeclaration("class /* c */ D;"),
                        SyntaxFactory.ParseMemberDeclaration("class D;"));
        AssertBuiltNode(NamespaceKeywordReason,
                        SyntaxFactory.ParseCompilationUnit("namespace /* c */ N { }").Members[0],
                        SyntaxFactory.ParseCompilationUnit("namespace N { }").Members[0]);
        AssertBuiltNode(PatternDesignationReason, SyntaxFactory.ParseExpression("o is { } /* c */ r"), SyntaxFactory.ParseExpression("o is { } r"));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the joins behind a type's, a namespace's, a record's, and a using
    /// declaration's keyword, behind a <c>ref</c> type's keyword, and in front of a designation, next to comments outside the gaps,
    /// carry no comment into a gap, and a comment behind the last element of a multi-line property pattern stays inside the
    /// pattern; the output, formatted again, is neither refused nor changed
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class\n    C // c\n{\n    int _f;\n}", DisplayName = "Type keyword, comment behind the name")]
    [DataRow("// c\nnamespace\n    N\n{\n    class C;\n}", DisplayName = "Namespace keyword, comment above the namespace")]
    [DataRow("record\n    class R; // c", DisplayName = "Record keyword, comment behind the line")]
    [DataRow("class C\n{\n    static int s_f;\n\n    void M()\n    {\n        using\n            var w = new System.IO.MemoryStream(); // c\n        ref\n            int q = ref s_f; // c\n    }\n}", DisplayName = "Using declaration and ref local, comments behind their lines")]
    [DataRow("class C\n{\n    void M(object o)\n    {\n        if (o is { }\n            r) // c\n        {\n        }\n    }\n}", DisplayName = "Designation, comment behind the line")]
    [DataRow("class C\n{\n    record R(int X, int Y);\n\n    void M(object o)\n    {\n        if (o is R { X: 1,\n            Y: 2 /* c */ } r)\n        {\n        }\n    }\n}", DisplayName = "Block comment behind the last element of a multi-line property pattern")]
    [DataRow("class C\n{\n    record R(int X, int Y);\n\n    void M(object o)\n    {\n        if (o is R\n            {\n                X: 1,\n                Y: 2 // c\n            }\n            r)\n        {\n        }\n    }\n}", DisplayName = "Line comment behind the last element of a multi-line property pattern")]
    public void OutputOfTheFormatterIsNotUnsupported(string input)
    {
        AssertFormattedOutputIsNotRefused(input);
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"class C\n{{\n    record R(int X, int Y)\n    {{\n        public object P => null;\n    }}\n\n    void M(object o, int[] a, R n, (int, int) t)\n    {{\n{statements}\n    }}\n\n    static void Use(bool b)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Wraps statements in an async method of a class
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInAsyncMethod(string statements)
    {
        return $"class C\n{{\n    async System.Threading.Tasks.Task M()\n    {{\n{statements}\n    }}\n}}";
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the usings and the field its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Threading.Tasks;\n\nclass C\n{{\n    private static int _f;\n\n{members}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports the type keyword reason and the span of the block comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(TypeKeywordReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, "/* c */", 0, "the document's");
    }

    /// <summary>
    /// Asserts that a built node with a block comment in the gap is refused with the given reason and the comment's span, and the
    /// same node without the comment is not
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="node">The node with the comment</param>
    /// <param name="nodeWithoutComment">The same node without the comment</param>
    private static void AssertBuiltNode(string reason, SyntaxNode node, SyntaxNode nodeWithoutComment)
    {
        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(reason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(nodeWithoutComment));
    }

    /// <summary>
    /// Creates a document with the given text in a new project of the workspace
    /// </summary>
    /// <param name="workspace">The workspace</param>
    /// <param name="text">The document's text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string text)
    {
        return workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Asserts that the formatter reports the shape of the input in the given line and column, under LF and CRLF line endings
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="line">The zero-based line</param>
    /// <param name="character">The zero-based column</param>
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

    /// <summary>
    /// Formats the input, then formats its output again, under LF and CRLF line endings, and verifies that neither pass refuses its
    /// input and that the second pass changes nothing
    /// </summary>
    /// <param name="input">The source text</param>
    private void AssertFormattedOutputIsNotRefused(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var first = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine),
                                                                                      cancellationToken: TestContext.CancellationToken),
                                                           cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(first.Unsupported, $"The input must be formatted under {endingName} line endings: {first.Unsupported?.Reason}");

            var output = first.Output.ToString();
            var second = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(output, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(second.Unsupported, $"The formatted output must not be refused under {endingName} line endings:{endOfLine}{output}");
            Assert.AreEqual(output, second.Output.ToString(), $"The formatted output must be stable under {endingName} line endings.");
        }
    }

    #endregion // Methods
}