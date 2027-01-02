using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported shape of a comment, a directive, or disabled text inside a declaration's type (FMT-UNSUP-024): the
/// type of every declaration FMT-BREAK-056 names, of a parameter of every parameter list, a lambda's explicit return type, a
/// conversion operator's type, and the name of an explicit interface specifier, with the types nested in them, every kind of
/// trivia on one line and across lines, documentation comments in every documentation mode, the types and gaps that stay
/// supported, the shapes that keep their own reason, every entry point, node-level inputs that hold only the type, and the
/// closure of the formatter's output, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedDeclarationTypeCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A property <c>P</c> that holds a line comment inside its type argument list, beside a method <c>N</c> that holds none
    /// </summary>
    private const string RefusedPropertyBesideFormattableMethod = """
                                                                  using System.Collections.Generic;

                                                                  class C
                                                                  {
                                                                      public List<int // c
                                                                          > P { get; set; }

                                                                      void N(){ }
                                                                  }
                                                                  """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment, a directive, or disabled text between two tokens of a declaration's type is
    /// refused, the input is returned unchanged, and the first comment, which starts in line 5, column 21, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void SpecExampleTriviaInsideADeclarationsTypeIsUnsupported()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 public List<int // c1
                                     > T { get; set; }

                                 public (int, // c2
                                     int) U { get; set; }

                                 (int First, /* c3 */ int Second) M() => (1, 2);

                                 void N(object o)
                                 {
                                     if (o is List<
                             #if X
                             #endif
                                         int> l)
                                     {
                                     }
                                 }
                             }
                             """;

        AssertUnsupportedFor(DeclarationTypeCommentReason, input, "// c1");
        AssertStartsAt(input, 4, 20);
    }

    /// <summary>
    /// Verifies each further place of the first specification example on its own: the input is refused, and the place's
    /// comment or directive is reported
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    public (int, // c2\n        int) U { get; set; }", "// c2", DisplayName = "Behind a comma of a tuple type")]
    [DataRow("    (int First, /* c3 */ int Second) M() => (1, 2);", "/* c3 */", DisplayName = "Behind a comma of a method's tuple return type")]
    [DataRow("    void N(object o)\n    {\n        if (o is List<\n#if X\n#endif\n            int> l)\n        {\n        }\n    }", "#if X", DisplayName = "Conditional group in a declaration pattern's type")]
    public void EachPlaceOfTheSpecExampleIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the specification example: a comment between two tokens of a parameter's type, of a lambda's return type, of a
    /// conversion operator's type, and of the name of an explicit interface specifier is refused, the input is returned
    /// unchanged, and the first comment, which starts in line 6, column 21, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void SpecExampleTriviaInsideParameterLambdaConversionAndInterfaceTypesIsUnsupported()
    {
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C : IComparer<string>
                             {
                                 void M(List<int // c1
                                     > a)
                                 {
                                     Func<List<int>> f = List<int /* c2 */> () => null;
                                 }

                                 public static implicit operator List<int /* c3 */>(C c) => null;

                                 int IComparer<string /* c4 */>.Compare(string x, string y) => 0;
                             }
                             """;

        AssertUnsupportedFor(DeclarationTypeCommentReason, input, "// c1");
        AssertStartsAt(input, 5, 20);
    }

    /// <summary>
    /// Verifies each further place of the second specification example on its own: a lambda's return type, a conversion
    /// operator's type, and the name of an explicit interface specifier
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    void M()\n    {\n        Func<List<int>> f = List<int /* c2 */> () => null;\n    }", "/* c2 */", DisplayName = "Lambda's return type")]
    [DataRow("    public static implicit operator List<int /* c3 */>(C c) => null;", "/* c3 */", DisplayName = "Conversion operator's type")]
    [DataRow("    int IComparer<string /* c4 */>.Compare(string x, string y) => 0;", "/* c4 */", DisplayName = "Explicit interface specifier's name")]
    public void EachFurtherPlaceOfTheSpecExampleIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment inside a base type, a constraint's type, and the type of
    /// an object creation, of a <c>typeof</c>, and of a cast does not refuse the input, which is formatted unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void SpecExampleCommentsInsideTypesThatAreNoDeclarationsTypeAreSupported()
    {
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C : List<int /* c1 */>
                             {
                                 void M<T>()
                                     where T : IComparable<int /* c2 */>
                                 {
                                     var b = new List<int /* c3 */>();
                                     var t = typeof(List<int /* c4 */>);
                                     var d = (List<int /* c5 */>)null;
                                 }
                             }
                             """;

        AssertSupported(input);
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment inside the type of every member FMT-BREAK-056 names refuses the input: a property, an indexer, an
    /// event with accessors, a method, a delegate, an operator, and a method with a <c>ref</c> return type
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    public List<int /* c */> P { get; set; }", DisplayName = "Property")]
    [DataRow("    List<int /* c */> this[int i] => null;", DisplayName = "Indexer")]
    [DataRow("    public event Action<int /* c */> E\n    {\n        add\n        {\n        }\n\n        remove\n        {\n        }\n    }", DisplayName = "Event with accessors")]
    [DataRow("    List<int /* c */> Get()\n    {\n        return null;\n    }", DisplayName = "Method")]
    [DataRow("    delegate List<int /* c */> D();", DisplayName = "Delegate")]
    [DataRow("    public static List<int /* c */> operator -(C a) => null;", DisplayName = "Operator")]
    [DataRow("    ref /* c */ int R()\n    {\n        return ref _f;\n    }", DisplayName = "Behind the ref of a ref return type")]
    public void TypeOfEveryMemberIsUnsupported(string member)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment inside the type of every declaration inside a method that FMT-BREAK-056 names refuses the input: a
    /// local function, a <c>foreach</c> variable, a <c>catch</c> variable, a declaration expression, a declaration pattern, and a
    /// typed range variable of a <c>from</c> and of a <c>join</c> clause
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("        List<int /* c */> Local() => null;", DisplayName = "Local function")]
    [DataRow("        foreach (List<int /* c */> z in Lists())\n        {\n        }", DisplayName = "Foreach variable")]
    [DataRow("        try\n        {\n        }\n        catch (Failure<int /* c */> e)\n        {\n        }", DisplayName = "Catch variable")]
    [DataRow("        Read(out List<int /* c */> w);", DisplayName = "Out declaration")]
    [DataRow("        if (o is List<int /* c */> l)\n        {\n        }", DisplayName = "Declaration pattern")]
    [DataRow("        var q = from List<int /* c */> y in Lists()\n                select y;", DisplayName = "Typed from clause")]
    [DataRow("        var q = from y in Lists()\n                join List<int /* c */> z in Lists() on y equals z\n                select y;", DisplayName = "Typed join clause")]
    public void TypeOfEveryDeclarationInsideAMethodIsUnsupported(string statement)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment inside the type of a parameter refuses the input for every parameter list: a method, a
    /// constructor, an indexer, a delegate, an operator, a conversion operator, and a method of an explicit interface
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    void M(List<int /* c */> a)\n    {\n    }", DisplayName = "Method")]
    [DataRow("    C(List<int /* c */> a)\n    {\n    }", DisplayName = "Constructor")]
    [DataRow("    int this[List<int /* c */> a] => 0;", DisplayName = "Indexer")]
    [DataRow("    delegate void D(List<int /* c */> a);", DisplayName = "Delegate")]
    [DataRow("    public static C operator +(C a, List<int /* c */> b) => a;", DisplayName = "Operator")]
    [DataRow("    public static implicit operator C(List<int /* c */> a) => null;", DisplayName = "Conversion operator")]
    [DataRow("    int IComparer<string>.Compare(List<int /* c */> x, string y) => 0;", DisplayName = "Method of an explicit interface")]
    public void ParameterTypeOfEveryMemberIsUnsupported(string member)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment inside the type of a parameter refuses the input for every parameter list inside a method and of a
    /// type: a local function, an anonymous method, a lambda as an argument, a lambda in a field's initializer, a lambda nested
    /// three levels deep, a record's primary constructor, and an extension block
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    void M()\n    {\n        int Local(List<int /* c */> a) => 0;\n    }\n}", DisplayName = "Local function")]
    [DataRow("using System;\nusing System.Collections.Generic;\n\nclass C\n{\n    void M()\n    {\n        Func<List<int>, int> f = delegate(List<int /* c */> a) { return 0; };\n    }\n}", DisplayName = "Anonymous method")]
    [DataRow("using System;\nusing System.Collections.Generic;\n\nclass C\n{\n    void M()\n    {\n        Use((List<int /* c */> a) => 0);\n    }\n\n    void Use(Func<List<int>, int> f)\n    {\n    }\n}", DisplayName = "Lambda as an argument")]
    [DataRow("using System;\nusing System.Collections.Generic;\n\nclass C\n{\n    private Func<List<int>, int> _f = (List<int /* c */> a) => 0;\n}", DisplayName = "Lambda in a field's initializer")]
    [DataRow("using System;\n\nclass C\n{\n    private Func<int, Func<int, Func<int, int>>> _f = (int a) => (int b) => (System.Int32 /* c */ ? c) => a;\n}", DisplayName = "Lambda nested three levels deep")]
    [DataRow("using System.Collections.Generic;\n\nrecord R(List<int /* c */> A);", DisplayName = "Record's primary constructor")]
    [DataRow("using System.Collections.Generic;\n\nstatic class E\n{\n    extension(List<int /* c */> s)\n    {\n    }\n}", DisplayName = "Extension block")]
    public void ParameterTypeOfEveryOtherParameterListIsUnsupported(string input)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a comment inside the type of a union's case type refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void CaseTypeOfAUnionIsUnsupported()
    {
        var parseOptions = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

        AssertUnsupportedFor(DeclarationTypeCommentReason,
                             "using System.Collections.Generic;\n\nunion U(List<int /* c */>, string);",
                             "/* c */",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies that a comment inside the name of the explicit interface specifier of every member that has one refuses the input:
    /// a method, a property, an indexer, an event, an operator, and a conversion operator
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("interface I<T>\n{\n    void M();\n}\n\nclass C : I<int>\n{\n    void I<int /* c */>.M()\n    {\n    }\n}", DisplayName = "Method")]
    [DataRow("interface I<T>\n{\n    int P { get; }\n}\n\nclass C : I<int>\n{\n    int I<int /* c */>.P => 0;\n}", DisplayName = "Property")]
    [DataRow("interface I<T>\n{\n    int this[int i] { get; }\n}\n\nclass C : I<int>\n{\n    int I<int /* c */>.this[int i] => i;\n}", DisplayName = "Indexer")]
    [DataRow("using System;\n\ninterface I<T>\n{\n    event Action E;\n}\n\nclass C : I<int>\n{\n    event Action I<int /* c */>.E\n    {\n        add\n        {\n        }\n\n        remove\n        {\n        }\n    }\n}", DisplayName = "Event")]
    [DataRow("interface I<T>\n    where T : I<T>\n{\n    static abstract T operator -(T a);\n}\n\nclass C : I<C>\n{\n    static C I<C /* c */>.operator -(C a) => a;\n}", DisplayName = "Operator")]
    [DataRow("interface I<T>\n    where T : I<T>\n{\n    static abstract implicit operator int(T a);\n}\n\nclass C : I<C>\n{\n    static implicit I<C /* c */>.operator int(C a) => 0;\n}", DisplayName = "Conversion operator")]
    public void ExplicitInterfaceSpecifierOfEveryMemberIsUnsupported(string input)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a comment between two tokens of every kind of nested type refuses the input: a nested type argument list, a
    /// tuple element's name, a nullable type, an array's rank specifier without a size, a pointer type, a function-pointer type, a
    /// type argument of a function-pointer parameter inside a parameter's type, and an alias-qualified name's type argument
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    public List<List<int /* c */>> P { get; set; }", DisplayName = "Nested type argument list")]
    [DataRow("    (int /* c */ First, int Second) M() => (1, 2);", DisplayName = "Between a tuple element's type and its name")]
    [DataRow("    public int /* c */ ? P { get; set; }", DisplayName = "Nullable type")]
    [DataRow("    public int[/* c */] P { get; set; }", DisplayName = "Rank specifier without a size")]
    [DataRow("    unsafe int /* c */ * M() => null;", DisplayName = "Pointer type")]
    [DataRow("    unsafe delegate*<int /* c */, void> M() => null;", DisplayName = "Function-pointer type")]
    [DataRow("    unsafe void M(delegate*<List<int /* c */>, void> f)\n    {\n    }", DisplayName = "Type argument of a function-pointer parameter inside a parameter's type")]
    [DataRow("    public global::System.Collections.Generic.List<int /* c */> P { get; set; }", DisplayName = "Alias-qualified name")]
    public void TriviaInsideEveryNestedTypeIsUnsupported(string member)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that every kind of trivia between two tokens of a property's type refuses the input: a block comment on one line,
    /// an end-of-line comment, a comment on a line of its own, a delimited documentation comment, a conditional group, a
    /// conditional group with disabled text, and a <c>#pragma</c>
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    public List<int /* c */> P { get; set; }", "/* c */", DisplayName = "Block comment on one line")]
    [DataRow("    public List<int // c\n        > P { get; set; }", "// c", DisplayName = "End-of-line comment")]
    [DataRow("    public List<\n        // c\n        int> P { get; set; }", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("    public List<int /** c */> P { get; set; }", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("    public List<\n#if X\n        long\n#else\n        int\n#endif\n        > P { get; set; }", "#if X", DisplayName = "Conditional group")]
    [DataRow("    public List<\n#if false\n        long,\n#endif\n        int> P { get; set; }", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("    public List<\n#pragma warning disable CS0168\n        int> P { get; set; }", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    public void EveryTriviaInsideTheTypeIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a directive or disabled text inside the type of a local or of a field with one declarator, which
    /// FMT-UNSUP-004 and FMT-UNSUP-010 do not refuse, gives this requirement's reason
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    void M()\n    {\n        List<\n#if X\n#endif\n            int> l = null;\n    }", DisplayName = "Local")]
    [DataRow("    private List<\n#if X\n#endif\n        int> _l;", DisplayName = "Field with one declarator")]
    public void DirectiveInsideTheTypeOfAVariableDeclarationIsUnsupported(string member)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), "#if X");
    }

    /// <summary>
    /// Verifies that a documentation comment inside a declaration's type refuses the input in every documentation mode, in which
    /// it is a documentation comment or an ordinary comment
    /// </summary>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Diagnose)]
    public void DocumentationCommentInsideTheTypeIsUnsupportedInEveryDocumentationMode(DocumentationMode documentationMode)
    {
        var parseOptions = CSharpParseOptions.Default.WithDocumentationMode(documentationMode);

        AssertUnsupportedFor(DeclarationTypeCommentReason,
                             WrapInClass("    public List<int /** c */> P { get; set; }"),
                             "/** c */",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(DeclarationTypeCommentReason,
                             WrapInClass("    public List<\n        /// <summary>c</summary>\n        int> P { get; set; }"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(DeclarationTypeCommentReason,
                             WrapInClass("    void M(List<\n        /// <summary>c</summary>\n        int> a)\n    {\n    }"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies the other side of the gaps: a comment in front of the type's first token or behind its last token is not this
    /// requirement's — in front of a property's type and of a parameter's type, and between a parameter's type and its name, do
    /// not refuse the input
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    /* c */ List<int> P { get; set; }", DisplayName = "In front of a property's type")]
    [DataRow("    void N(/* c */ List<int> a)\n    {\n    }", DisplayName = "In front of a parameter's type")]
    [DataRow("    void M(List<int> /* c */ a)\n    {\n    }", DisplayName = "Between a parameter's type and its name")]
    [DataRow("    // c\n    public List<int> P { get; set; }", DisplayName = "Above the declaration")]
    public void CommentInFrontOfOrBehindTheTypeIsSupported(string member)
    {
        AssertSupported(WrapInClass(member));
    }

    /// <summary>
    /// Verifies the other side of the types: a comment inside a type that is no declaration's type does not refuse the input
    /// — of an object creation, a cast, a <c>typeof</c>, a <c>default</c>, a <c>sizeof</c>, a <c>stackalloc</c>, a type test
    /// with <c>is</c> and with <c>as</c>, and a type argument list of an invocation
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M()\n    {\n        return new List<int /* c */>();\n    }\n}", DisplayName = "Object creation")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M(object o)\n    {\n        return (List<int /* c */>)o;\n    }\n}", DisplayName = "Cast")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M()\n    {\n        return typeof(List<int /* c */>);\n    }\n}", DisplayName = "Typeof")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M()\n    {\n        return default(List<int /* c */>);\n    }\n}", DisplayName = "Default")]
    [DataRow("class C\n{\n    unsafe int M()\n    {\n        return sizeof(System.ValueTuple<int /* c */, int>);\n    }\n}", DisplayName = "Sizeof")]
    [DataRow("using System;\n\nclass C\n{\n    int M()\n    {\n        Span<ValueTuple<int>> s = stackalloc ValueTuple<int /* c */>[1];\n\n        return s.Length;\n    }\n}", DisplayName = "Stackalloc")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    bool M(object o)\n    {\n        return o is List<int /* c */>;\n    }\n}", DisplayName = "Type test with is")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M(object o)\n    {\n        return o as List<int /* c */>;\n    }\n}", DisplayName = "Type test with as")]
    [DataRow("class C\n{\n    object M()\n    {\n        return N<int /* c */>();\n    }\n\n    object N<T>()\n    {\n        return null;\n    }\n}", DisplayName = "Type argument list of an invocation")]
    public void CommentInsideATypeOfAnExpressionIsSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the other side of the types: a comment inside a type that is no declaration's type does not refuse the input
    /// — of a type pattern, a recursive pattern, and a <c>catch</c> declaration without a name
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    int M(object o)\n    {\n        return o switch\n               {\n                   List<int /* c */> => 1,\n                   _ => 0,\n               };\n    }\n}", DisplayName = "Type pattern")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    bool M(object o)\n    {\n        return o is List<int /* c */> { Count: 1 };\n    }\n}", DisplayName = "Recursive pattern")]
    [DataRow("using System;\n\nclass Failure<T> : Exception;\n\nclass C\n{\n    void M()\n    {\n        try\n        {\n        }\n        catch (Failure<int /* c */>)\n        {\n        }\n    }\n}", DisplayName = "Catch declaration without a name")]
    public void CommentInsideATypeOfAPatternOrACatchDeclarationWithoutANameIsSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the other side of the types: a comment inside a type that is no declaration's type does not refuse the input
    /// — of a base type, a constraint, and a using alias
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using System.Collections.Generic;\n\nclass C : List<int /* c */>;", DisplayName = "Base type")]
    [DataRow("using System;\n\nclass C<T>\n    where T : IComparable<int /* c */>;", DisplayName = "Constraint's type")]
    [DataRow("using L = System.Collections.Generic.List<int /* c */>;\n\nclass C;", DisplayName = "Using alias")]
    public void CommentInsideABaseTypeAConstraintsTypeOrAUsingAliasIsSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the order: a comment inside a variable declaration's type gives FMT-UNSUP-004's reason, and a directive
    /// inside a field with several declarators FMT-UNSUP-010's
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(VariableDeclarationCommentReason, "    void M()\n    {\n        List<int /* c */> l = null;\n    }", "/* c */", DisplayName = "Comment inside a local's type")]
    [DataRow(VariableDeclarationCommentReason, "    private List<int /* c */> _l;", "/* c */", DisplayName = "Comment inside a field's type")]
    [DataRow(FieldDeclarationDirectiveReason, "    private List<\n#if X\n#endif\n        int> _a, _b;", "#if X", DisplayName = "Directive inside the type of a field with several declarators")]
    public void TypeOfAVariableOrFieldDeclarationKeepsItsReason(string reason, string member, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the order: where another requirement refuses the same comment, its reason is given — FMT-UNSUP-009 for a
    /// comment in front of a comma on a later line inside a tuple type and a type argument list, and FMT-UNSUP-017 next to
    /// the <c>.</c> of a qualified name, also inside an explicit interface specifier, in front of an array rank specifier,
    /// and behind a function-pointer parameter's modifier
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(ListSeparatorCommentReason, "    (int a // c\n        , int b) M() => (1, 2);", "// c", DisplayName = "Comment in front of a comma of a tuple return type")]
    [DataRow(ListSeparatorCommentReason, "    void M(Dictionary<int // c\n        , int> a)\n    {\n    }", "// c", DisplayName = "Comment in front of a comma of a parameter's type argument list")]
    [DataRow(NameSeparatorCommentReason, "    public System. /* c */ String P { get; set; }", "/* c */", DisplayName = "Behind the dot of a qualified name")]
    [DataRow(NameSeparatorCommentReason, "    void M(System. /* c */ String a)\n    {\n    }", "/* c */", DisplayName = "Behind the dot of a qualified parameter type")]
    [DataRow(NameSeparatorCommentReason, "    int IComparer<string>. /* c */ Compare(string x, string y) => 0;", "/* c */", DisplayName = "Behind the dot that ends an explicit interface specifier")]
    [DataRow(ArrayRankSpecifierCommentReason, "    public int /* c */ [] P { get; set; }", "/* c */", DisplayName = "In front of a rank specifier")]
    [DataRow(ArrayRankSpecifierCommentReason, "    void M(int /* c */ [] a)\n    {\n    }", "/* c */", DisplayName = "In front of a parameter type's rank specifier")]
    [DataRow(ModifierCommentReason, "    unsafe void M(delegate*<ref /* c */ int, void> p)\n    {\n    }", "/* c */", DisplayName = "Behind a function-pointer parameter's modifier")]
    public void GapOfAnotherRequirementInsideATypeKeepsItsReason(string reason, string member, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the order: a region directive inside a declaration's type gives this requirement's reason, not
    /// FMT-UNSUP-023's
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(DeclarationTypeCommentReason, "    public List<\n#region Element\n        int\n#endregion\n        > P { get; set; }", "#region Element", DisplayName = "Region directive inside a property's type")]
    [DataRow(DeclarationTypeCommentReason, "    void M(List<\n#region Element\n        int\n#endregion\n        > a)\n    {\n    }", "#region Element", DisplayName = "Region directive inside a parameter's type")]
    public void RegionDirectiveInsideATypeGivesTheTypesReason(string reason, string member, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a type is checked wherever its declaration stands: a local function and a declaration pattern inside a lambda
    /// in a field's initializer, a lambda's parameter inside an argument, and a lambda's return type nested inside another
    /// lambda's body
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    private Action _a = () =>\n    {\n        List<int /* c */> Local() => null;\n    };", DisplayName = "Local function inside a lambda in a field's initializer")]
    [DataRow("    private Func<object, bool> _a = o => o is List<int /* c */> l && l.Count > 0;", DisplayName = "Declaration pattern inside a lambda in a field's initializer")]
    [DataRow("    private Func<int, Func<List<int>>> _a = x => List<int /* c */> () => null;", DisplayName = "Lambda's return type nested inside a lambda")]
    public void TypeIsCheckedWhereverItsDeclarationStands(string member)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a type inside disabled text is not checked: where <c>X</c> is not defined, the declaration is disabled text
    /// and the input is formatted, and where it is defined, the input is refused
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void TypeInDisabledTextIsNotChecked(bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;
        var input = WrapInClass("#if X\n    public List<int /* c */> P { get; set; }\n#endif");

        if (defineX)
        {
            AssertUnsupportedFor(DeclarationTypeCommentReason, input, "/* c */", parseOptions: parseOptions);
        }
        else
        {
            AssertSupported(input, parseOptions);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment inside the property's type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public async Task FormatDocumentAsyncRefusesTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedPropertyBesideFormattableMethod, endOfLine);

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
    /// Verifies that the node-level entry points refuse a target or a context that holds the property with the comment inside its
    /// type, and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public async Task NodeLevelEntryPointsRefuseATargetThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedPropertyBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();
                var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                var nodeResult = ReihitsuFormatter.FormatNode(property, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(property.ToFullString(), nodeResult.Output.ToFullString());
                AssertReportsComment(nodeResult.Unsupported, text);

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     property,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(targetResult.Unsupported, text);

                var contextResult = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                 method,
                                                                                                 type,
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
    /// Verifies that a node-level input holds the shape only when it holds the node the type belongs to: a property's type, its
    /// type argument list, a parameter's type, a lambda's return type, and an explicit interface specifier's name alone do not
    /// hold the shape, while the property, the parameter, the parameter list, the method, the lambda, and the member of the
    /// explicit interface specifier do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-024")]
    public void NodeThatHoldsOnlyTheTypeDoesNotHoldTheShape()
    {
        const string input = "using System;\nusing System.Collections.Generic;\n\nclass C : IComparer<string>\n{\n    public List<int /* c1 */> P { get; set; }\n\n    void M(List<int /* c2 */> a)\n    {\n        Func<List<int>> f = List<int /* c3 */> () => null;\n    }\n\n    int IComparer<string /* c4 */>.Compare(string x, string y) => 0;\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();
            var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(declaration => declaration.Identifier.ValueText == "M");
            var parameter = method.ParameterList.Parameters.Single();
            var lambda = root.DescendantNodes().OfType<ParenthesizedLambdaExpressionSyntax>().Single();
            var compare = root.DescendantNodes()
                              .OfType<MethodDeclarationSyntax>()
                              .Single(declaration => declaration.Identifier.ValueText == "Compare");

            foreach (var node in new SyntaxNode[]
                                 {
                                     property.Type,
                                     ((GenericNameSyntax)property.Type).TypeArgumentList,
                                     parameter.Type,
                                     lambda.ReturnType,
                                     compare.ExplicitInterfaceSpecifier.Name
                                 })
            {
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(node), $"The node '{node.Kind()}' holds only the type.");
            }

            Assert.IsNull(ReihitsuFormatter.FormatNode(property.Type, cancellationToken: TestContext.CancellationToken).Unsupported);

            foreach (var node in new SyntaxNode[] { property, parameter, method.ParameterList, method, lambda, compare })
            {
                Assert.AreEqual(DeclarationTypeCommentReason,
                                ReihitsuFormatter.FindUnsupportedSyntax(node)?.Reason,
                                $"The node '{node.Kind()}' holds the node the type belongs to.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a property, a
    /// method with a parameter, and a lambda built with a comment inside the type are refused, and the same nodes without the
    /// comment are not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var nodes = new SyntaxNode[]
                    {
                        SyntaxFactory.ParseMemberDeclaration("public List<int /* c */> P { get; set; }"),
                        SyntaxFactory.ParseMemberDeclaration("void M(List<int /* c */> a) { }"),
                        SyntaxFactory.ParseExpression("List<int /* c */> () => null")
                    };

        foreach (var node in nodes)
        {
            var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

            Assert.IsNotNull(unsupported, $"The node '{node.Kind()}' must be refused.");
            Assert.AreEqual(DeclarationTypeCommentReason, unsupported.Reason);
            AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        }

        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseMemberDeclaration("public List<int> P { get; set; }")));
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseMemberDeclaration("void M(List<int> a) { }")));
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseExpression("List<int> () => null")));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the joins inside a wrapped type argument list, tuple type, and
    /// parameter's type, and the field split, which repeats a field's type,
    /// carry no comment into a declaration's type; the output, formatted again, is neither refused nor changed
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    public List<\n        int> P { get; set; } // c", DisplayName = "Wrapped type argument list of a property, comment behind the line")]
    [DataRow("    public (int,\n        int) U { get; set; } // c", DisplayName = "Wrapped tuple type, comment behind the line")]
    [DataRow("    void M(List<\n        int> a) // c\n    {\n    }", DisplayName = "Wrapped parameter type, comment behind the line")]
    [DataRow("    // c\n    private List<int> _a, _b;", DisplayName = "Field split, comment above")]
    public void OutputOfTheFormatterIsNotUnsupported(string member)
    {
        AssertFormattedOutputIsNotRefused(WrapInClass(member));
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    void M(object o)\n    {{\n{statements}\n    }}\n\n    static IEnumerable<List<int>> Lists() => null;\n\n    static void Read(out List<int> a) => a = null;");
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the usings and types its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass Failure<T> : Exception;\n\nclass C : IComparer<string>\n{{\n    private int _f;\n\n{members}\n\n    public int Compare(string x, string y) => 0;\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports this requirement's reason and the span of the line comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(DeclarationTypeCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, "// c", 0, "the document's");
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