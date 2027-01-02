using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the gaps of a declaration's head that FMT-UNSUP-017 refuses: a comment, a directive, or disabled text between a
/// declaration's type and its name, behind the keyword of a declaration head, between an indexer's <c>this</c> and its <c>[</c>,
/// and in front of the <c>(</c> of a parameter list. Each gap is checked for every declaration and owner, with every kind of
/// trivia, on one line and across lines, in every documentation mode, next to the gaps beside it that stay supported, with the
/// shapes that keep their own reason, through every entry point, for node-level inputs that hold only part of the gap, and for
/// the closure of the formatter's output, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedDeclarationHeadCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A property <c>P</c> that holds a line comment between its type and its name, beside a method <c>N</c> that holds none
    /// </summary>
    private const string RefusedPropertyBesideFormattableMethod = """
                                                                  class C
                                                                  {
                                                                      public int // c
                                                                          P { get; set; }

                                                                      void N(){ }
                                                                  }
                                                                  """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: the gaps of a declaration's head are refused, the input is returned unchanged, and the
    /// first comment, which starts in line 5, column 16, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleGapsOfADeclarationHeadAreUnsupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 public int // c1
                                     Q
                                 {
                                     get;
                                     set;
                                 } =
                                     5;

                                 public int /* c2 */ P { get; set; }

                                 int this /* c3 */
                                     [byte a] => a;

                                 public static C operator /* c4 */ -(C a) => a;

                                 public event
                             #if X
                             #endif
                                     Action E;
                             }

                             delegate // c5
                                 int D();
                             """;

        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "// c1");
        AssertStartsAt(input, 4, 15);
    }

    /// <summary>
    /// Verifies each further place of the first specification example on its own: the input is refused with the place's reason
    /// </summary>
    /// <param name="reason">The reason of the place</param>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int /* c2 */ P { get; set; }\n}", "/* c2 */", DisplayName = "Between a property's type and its name on one line")]
    [DataRow(IndexerBracketCommentReason, "class C\n{\n    int this /* c3 */\n        [byte a] => a;\n}", "/* c3 */", DisplayName = "Between this and the bracket of an indexer")]
    [DataRow(DeclarationHeadKeywordCommentReason, "class C\n{\n    public static C operator /* c4 */ -(C a) => a;\n}", "/* c4 */", DisplayName = "Behind the operator keyword")]
    [DataRow(DeclarationHeadKeywordCommentReason, "using System;\n\nclass C\n{\n    public event\n#if X\n#endif\n        Action E;\n}", "#if X", DisplayName = "Conditional group behind the event keyword of an event field")]
    [DataRow(DeclarationHeadKeywordCommentReason, "delegate // c5\n    int D();", "// c5", DisplayName = "Behind the delegate keyword")]
    public void EachPlaceOfTheSpecExampleIsUnsupported(string reason, string input, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies the specification example: the gap between a declaration's type and its name is refused for each declaration
    /// FMT-BREAK-056 names, the input is returned unchanged, and the first comment, which starts in line 6, column 16, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleTypeNameGapOfEveryDeclarationKindIsUnsupported()
    {
        const string input = """
                             using System;
                             using System.Linq;

                             class C
                             {
                                 public int // c
                                     Get()
                                 {
                                     return 1;
                                 }

                                 int // c
                                     this[int i] => i;

                                 void M(int[] xs, object o)
                                 {
                                     foreach (var // c
                                         z in xs)
                                     {
                                     }

                                     try
                                     {
                                     }
                                     catch (Exception // c
                                         e)
                                     {
                                     }

                                     if (o is int // c
                                         i)
                                     {
                                     }

                                     N(out int /* c */ w);
                                     var q = from int // c
                                                 y in xs
                                             select y;
                                 }

                                 void N(out int a) => a = 1;
                             }
                             """;

        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "// c");
        AssertStartsAt(input, 5, 15);
    }

    /// <summary>
    /// Verifies the specification example: the gap in front of the <c>(</c> of a parameter list is refused for each owner, the
    /// input is returned unchanged, and the first comment, which starts in line 5, column 7, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleGapInFrontOfTheParenthesisOfEveryParameterListIsUnsupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 C /* c */ (int a)
                                 {
                                 }

                                 int Get // c
                                     (int a) => a;

                                 public static implicit operator int /* c */ (C c) => 0;

                                 void M()
                                 {
                                     int Local /* c */ (int b) => b;
                                     Func<int, int> f = delegate /* c */ (int x) { return x; };
                                     Func<int, int> g = int // c
                                         (int x) => x;
                                 }
                             }

                             delegate int D /* c */ (int a);

                             record R /* c */ (int A);
                             """;

        AssertUnsupportedFor(ParameterListOpenParenCommentReason, input, "/* c */");
        AssertStartsAt(input, 4, 6);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment in front of a declaration, behind its line, between a
    /// parameter's type and its name, in front of the <c>(</c> of a lambda that is the lambda's first token, and behind the
    /// <c>(</c> of a parameter list does not refuse the input, which is formatted unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentsNextToTheHeadOutsideItsGapsAreSupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 // c1
                                 public int P { get; set; } // c2

                                 void M(int /* c3 */ a)
                                 {
                                     Use(/* c4 */ (int x) => x);
                                 }

                                 void N(/* c5 */ int a)
                                 {
                                 }

                                 void Use(Func<int, int> f)
                                 {
                                 }
                             }
                             """;

        AssertSupported(input);
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment behind a lambda's attribute list, in front of its
    /// <c>(</c>, does not refuse the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentBehindTheAttributeListOfALambdaIsSupported()
    {
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M()
                                 {
                                     Func<int, int> g = [A] /* c */ (int x) => x;
                                 }
                             }
                             """;

        AssertSupported(input);
    }

    /// <summary>
    /// Verifies that a comment between a declaration's type and its name refuses the input for every member that FMT-BREAK-056
    /// names, including an explicit interface specifier and a <c>ref</c> return type behind the type
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    public int /* c */ P { get; set; }", DisplayName = "Property")]
    [DataRow("    int /* c */ this[int i] => i;", DisplayName = "Indexer")]
    [DataRow("    public event Action /* c */ E\n    {\n        add\n        {\n        }\n\n        remove\n        {\n        }\n    }", DisplayName = "Event with accessors")]
    [DataRow("    int /* c */ Get()\n    {\n        return 1;\n    }", DisplayName = "Method")]
    [DataRow("    void /* c */ IDisposable.Dispose()\n    {\n    }", DisplayName = "Method with an explicit interface specifier")]
    [DataRow("    ref int /* c */ R()\n    {\n        return ref _f;\n    }", DisplayName = "Method with a ref return type")]
    [DataRow("    delegate int /* c */ D();", DisplayName = "Delegate")]
    [DataRow("    public static C /* c */ operator -(C a) => a;", DisplayName = "Operator")]
    public void TypeNameGapOfEveryMemberIsUnsupported(string member)
    {
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment between a declaration's type and its name refuses the input for a local function and every
    /// declaration of a variable inside a method that FMT-BREAK-056 names: a <c>foreach</c> variable, a <c>catch</c>
    /// variable, a declaration expression, a deconstruction, a tuple of declarations, and a typed range variable of a
    /// <c>from</c> and a <c>join</c> clause
    /// </summary>
    /// <param name="statement">The statement that holds the gap</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        int /* c */ Local() => 1;", DisplayName = "Local function")]
    [DataRow("        foreach (var /* c */ z in xs)\n        {\n        }", DisplayName = "Foreach variable")]
    [DataRow("        try\n        {\n        }\n        catch (Exception /* c */ e)\n        {\n        }", DisplayName = "Catch variable")]
    [DataRow("        N(out int /* c */ w);", DisplayName = "Out declaration")]
    [DataRow("        var /* c */ (a, b) = (1, 2);", DisplayName = "Deconstruction into a parenthesized designation")]
    [DataRow("        (int /* c */ a, int b) = (1, 2);", DisplayName = "Tuple of declarations")]
    [DataRow("        var q = from int /* c */ y in xs\n                select y;", DisplayName = "Typed from clause")]
    [DataRow("        var q = from y in xs\n                join int /* c */ z in xs on y equals z\n                select y;", DisplayName = "Typed join clause")]
    public void TypeNameGapOfALocalFunctionAndEveryVariableInsideAMethodIsUnsupported(string statement)
    {
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment between a declaration's type and its name refuses the input for every pattern that
    /// FMT-BREAK-056 names: a declaration pattern in an <c>is</c> expression, a switch arm, a <c>case</c> label and a
    /// positional pattern, and a <c>var</c> pattern with a name and with a parenthesized designation
    /// </summary>
    /// <param name="statement">The statement that holds the gap</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        if (o is int /* c */ i)\n        {\n        }", DisplayName = "Declaration pattern in an is expression")]
    [DataRow("        var s = o switch\n                {\n                    int /* c */ i => i,\n                    _ => 0,\n                };", DisplayName = "Declaration pattern in a switch arm")]
    [DataRow("        switch (o)\n        {\n            case int /* c */ i:\n                break;\n        }", DisplayName = "Declaration pattern in a case label")]
    [DataRow("        if ((o, o) is (int /* c */ i, _))\n        {\n        }", DisplayName = "Declaration pattern in a positional pattern")]
    [DataRow("        if (o is var /* c */ v)\n        {\n        }", DisplayName = "Var pattern with a name")]
    [DataRow("        if ((o, o) is var /* c */ (v, w))\n        {\n        }", DisplayName = "Var pattern with a parenthesized designation")]
    public void TypeNameGapOfEveryPatternIsUnsupported(string statement)
    {
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies that every kind of trivia between a property's type and its name refuses the input: a block comment on one line,
    /// an end-of-line comment, a comment on a line of its own, a delimited documentation comment, a conditional group, a
    /// conditional group with disabled text, and a <c>#pragma</c>
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    public int /* c */ P { get; set; }", "/* c */", DisplayName = "Block comment on one line")]
    [DataRow("    public int // c\n        P { get; set; }", "// c", DisplayName = "End-of-line comment")]
    [DataRow("    public int\n        // c\n        P { get; set; }", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("    public int /** c */ P { get; set; }", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("    public int\n#if X\n        // x\n#endif\n        P { get; set; }", "#if X", DisplayName = "Conditional group")]
    [DataRow("    public int\n#if false\n        long\n#endif\n        P { get; set; }", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("    public int\n#pragma warning disable CS0168\n        P { get; set; }", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    public void EveryTriviaBetweenTheTypeAndTheNameIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a directive or disabled text between the type and the name of a variable declaration that FMT-UNSUP-004 and
    /// FMT-UNSUP-010 do not refuse it in gives the reason of the gap: a local, a field with one declarator, and the declaration of
    /// a <c>for</c>, a <c>using</c>, and a <c>fixed</c> statement
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class C\n{\n    void M()\n    {\n        int\n#if X\n#endif\n            x = 1;\n    }\n}", DisplayName = "Local")]
    [DataRow("class C\n{\n    private int\n#if X\n#endif\n        _f;\n}", DisplayName = "Field with one declarator")]
    [DataRow("class C\n{\n    void M()\n    {\n        for (int\n#if X\n#endif\n             i = 0; i < 3; i++)\n        {\n        }\n    }\n}", DisplayName = "For statement")]
    [DataRow("using System;\n\nclass C\n{\n    void M()\n    {\n        using (IDisposable\n#if X\n#endif\n               d = null)\n        {\n        }\n    }\n}", DisplayName = "Using statement")]
    [DataRow("class C\n{\n    unsafe void M(int[] xs)\n    {\n        fixed (int*\n#if X\n#endif\n               p = xs)\n        {\n        }\n    }\n}", DisplayName = "Fixed statement")]
    public void DirectiveBetweenTheTypeAndTheNameOfAVariableDeclarationIsUnsupported(string input)
    {
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "#if X");
    }

    /// <summary>
    /// Verifies that a comment behind the keyword of a declaration head refuses the input: behind <c>delegate</c>, the
    /// <c>event</c> of an event with accessors, <c>implicit</c>, <c>explicit</c>, the <c>operator</c> of an operator and of a
    /// conversion operator, and the <c>checked</c> of a checked operator and a checked conversion operator, and behind the
    /// <c>operator</c> in front of <c>checked</c>
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    delegate /* c */ int D();", "/* c */", DisplayName = "Delegate")]
    [DataRow("    public event /* c */ Action E\n    {\n        add\n        {\n        }\n\n        remove\n        {\n        }\n    }", "/* c */", DisplayName = "Event with accessors")]
    [DataRow("    public static implicit /* c */ operator int(C c) => 0;", "/* c */", DisplayName = "Implicit")]
    [DataRow("    public static explicit // c\n        operator int(C c) => 0;", "// c", DisplayName = "Explicit")]
    [DataRow("    public static C operator /* c */ -(C a) => a;", "/* c */", DisplayName = "Operator of an operator")]
    [DataRow("    public static explicit operator /* c */ int(C c) => 0;", "/* c */", DisplayName = "Operator of a conversion operator")]
    [DataRow("    public static C operator /* c */ checked -(C a) => a;", "/* c */", DisplayName = "Operator in front of checked")]
    [DataRow("    public static C operator checked /* c */ -(C a) => a;", "/* c */", DisplayName = "Checked of a checked operator")]
    [DataRow("    public static explicit operator checked /* c */ int(C c) => 0;", "/* c */", DisplayName = "Checked of a checked conversion operator")]
    [DataRow("    delegate /** c */ int D();", "/** c */", DisplayName = "Delimited documentation comment behind delegate")]
    public void CommentInEveryKeywordGapOfADeclarationHeadIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a directive or disabled text behind the keyword of a declaration head refuses the input: behind the
    /// <c>event</c> of an event field, <c>operator</c>, and <c>implicit</c>
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    public event\n#pragma warning disable CS0067\n        Action E;", "#pragma warning disable CS0067", DisplayName = "Pragma behind the event of an event field")]
    [DataRow("    public static C operator\n#if X\n#endif\n        +(C a, C b) => a;", "#if X", DisplayName = "Conditional group behind operator")]
    [DataRow("    public static implicit\n#if false\n        disabled\n#endif\n        operator long(C c) => 0;", "#if false", DisplayName = "Disabled text behind implicit")]
    public void DirectiveInAKeywordGapOfADeclarationHeadIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that every kind of trivia between an indexer's <c>this</c> and its <c>[</c> refuses the input, also behind an
    /// explicit interface specifier
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    int this /* c */ [int i] => i;", "/* c */", DisplayName = "Block comment on one line")]
    [DataRow("    int this // c\n        [int i] => i;", "// c", DisplayName = "End-of-line comment")]
    [DataRow("    int this\n        // c\n        [int i] => i;", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("    int this /** c */ [int i] => i;", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("    int this\n#if X\n#endif\n        [int i] => i;", "#if X", DisplayName = "Conditional group")]
    [DataRow("    int this\n#if false\n        disabled\n#endif\n        [int i] => i;", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("    int this\n#pragma warning disable CS0168\n        [int i] => i;", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    [DataRow("    int this /* c */ [int i]\n    {\n        get\n        {\n            return i;\n        }\n    }", "/* c */", DisplayName = "Indexer with an accessor list")]
    [DataRow("    int IList<int>.this /* c */ [int i]\n    {\n        get => i;\n        set\n        {\n        }\n    }", "/* c */", DisplayName = "Indexer with an explicit interface specifier")]
    public void EveryTriviaBetweenThisAndTheBracketOfAnIndexerIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(IndexerBracketCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>(</c> of a parameter list refuses the input for a method, also a generic
    /// one and one with an explicit interface specifier, a constructor, a finalizer, a delegate, and a generic delegate
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    int Get /* c */ (int a) => a;", DisplayName = "Method")]
    [DataRow("    T Get<T> /* c */ (T a) => a;", DisplayName = "Generic method")]
    [DataRow("    C /* c */ (int a)\n    {\n    }", DisplayName = "Constructor")]
    [DataRow("    ~C /* c */ ()\n    {\n    }", DisplayName = "Finalizer")]
    [DataRow("    delegate int D /* c */ (int a);", DisplayName = "Delegate")]
    [DataRow("    delegate T D<T> /* c */ (T a);", DisplayName = "Generic delegate")]
    [DataRow("    void IDisposable.Dispose /* c */ ()\n    {\n    }", DisplayName = "Method with an explicit interface specifier")]
    public void ParenthesisGapOfEveryMethodConstructorAndDelegateIsUnsupported(string member)
    {
        AssertUnsupportedFor(ParameterListOpenParenCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>(</c> of a parameter list refuses the input for an operator, a <c>true</c>
    /// operator, a checked operator, and a conversion operator with a predefined and with a generic type
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    public static C operator - /* c */ (C a) => a;", DisplayName = "Operator")]
    [DataRow("    public static bool operator true /* c */ (C a) => true;", DisplayName = "True operator")]
    [DataRow("    public static C operator checked - /* c */ (C a) => a;", DisplayName = "Checked operator")]
    [DataRow("    public static implicit operator int /* c */ (C c) => 0;", DisplayName = "Conversion operator")]
    [DataRow("    public static implicit operator List<int> /* c */ (C c) => null;", DisplayName = "Conversion operator to a generic type")]
    public void ParenthesisGapOfEveryOperatorIsUnsupported(string member)
    {
        AssertUnsupportedFor(ParameterListOpenParenCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>(</c> of a parameter list refuses the input for every owner inside a method: a
    /// local function, a generic local function, an anonymous method, and a lambda with a return type
    /// </summary>
    /// <param name="statement">The statement that holds the gap</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        int Local /* c */ (int b) => b;", DisplayName = "Local function")]
    [DataRow("        T Local<T> /* c */ (T b) => b;", DisplayName = "Generic local function")]
    [DataRow("        Func<int, int> f = delegate /* c */ (int y) { return y; };", DisplayName = "Anonymous method")]
    [DataRow("        Func<int, int> g = int /* c */ (int y) => y;", DisplayName = "Lambda with a return type")]
    [DataRow("        Func<int, int> g = int // c\n            (int y) => y;", DisplayName = "Lambda with a return type, end-of-line comment")]
    [DataRow("        Func<int, List<int>> g = List<int> /* c */ (int y) => null;", DisplayName = "Lambda with a generic return type")]
    public void ParenthesisGapOfEveryOwnerInsideAMethodIsUnsupported(string statement)
    {
        AssertUnsupportedFor(ParameterListOpenParenCommentReason, WrapInMethod(statement), ParenthesisComment(statement));
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>(</c> of a type's primary constructor refuses the input: a class, a generic
    /// class, a struct, a record, and a record struct
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class P /* c */ (int A);", DisplayName = "Class")]
    [DataRow("class G<T> /* c */ (T A);", DisplayName = "Generic class")]
    [DataRow("struct S /* c */ (int A);", DisplayName = "Struct")]
    [DataRow("record R /* c */ (int A);", DisplayName = "Record")]
    [DataRow("record struct Q /* c */ (int A);", DisplayName = "Record struct")]
    [DataRow("record R // c\n    (int A);", DisplayName = "Record, end-of-line comment")]
    public void ParenthesisGapOfAPrimaryConstructorIsUnsupported(string input)
    {
        AssertUnsupportedFor(ParameterListOpenParenCommentReason, input, ParenthesisComment(input));
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>(</c> of a union's case-type list refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void ParenthesisGapOfAUnionIsUnsupported()
    {
        var parseOptions = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

        AssertUnsupportedFor(ParameterListOpenParenCommentReason, "union U /* c */ (int, string);", "/* c */", parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>(</c> of an extension block refuses the input, for a plain and for a generic
    /// extension block
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("static class E\n{\n    extension /* c */ (string s)\n    {\n    }\n}", DisplayName = "Extension block")]
    [DataRow("static class E\n{\n    extension<T> /* c */ (T s)\n    {\n    }\n}", DisplayName = "Generic extension block")]
    public void ParenthesisGapOfAnExtensionBlockIsUnsupported(string input)
    {
        AssertUnsupportedFor(ParameterListOpenParenCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that every kind of trivia in front of the <c>(</c> of a method's parameter list refuses the input
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    int Get // c\n        (int a) => a;", "// c", DisplayName = "End-of-line comment")]
    [DataRow("    int Get\n        // c\n        (int a) => a;", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("    int Get /** c */ (int a) => a;", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("    int Get\n#if X\n#endif\n        (int a) => a;", "#if X", DisplayName = "Conditional group")]
    [DataRow("    int Get\n#if false\n        disabled\n#endif\n        (int a) => a;", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("    int Get\n#pragma warning disable CS0168\n        (int a) => a;", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    public void EveryTriviaInFrontOfTheParenthesisOfAParameterListIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(ParameterListOpenParenCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a documentation comment in each gap of a declaration's head refuses the input in every documentation mode, in
    /// which it is a documentation comment or an ordinary comment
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

        AssertUnsupportedFor(DeclarationTypeNameCommentReason,
                             WrapInClass("    public int /** c */ P { get; set; }"),
                             "/** c */",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(DeclarationTypeNameCommentReason,
                             WrapInClass("    public int\n        /// <summary>c</summary>\n        P { get; set; }"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason,
                             WrapInClass("    delegate\n        /// <summary>c</summary>\n        int D();"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(IndexerBracketCommentReason,
                             WrapInClass("    int this\n        /// <summary>c</summary>\n        [int i] => i;"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(ParameterListOpenParenCommentReason,
                             WrapInClass("    int Get\n        /// <summary>c</summary>\n        (int a) => a;"),
                             "/// <summary>c</summary>",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies the other side of the gaps: a comment next to a declaration's head but outside its gaps does not refuse the input
    /// — in front of the declaration, behind its line, between a
    /// parameter's type and its name, between a declaration's name and its type parameter list, behind the <c>(</c> of a
    /// parameter list and behind an indexer's <c>[</c>, in front of the <c>(</c> of a lambda that is the lambda's first token,
    /// behind a lambda's attribute list, behind a <c>catch</c> declaration without a name, and between a tuple element's type
    /// and its name inside a type that is no declaration's type
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    // c\n    public int P { get; set; }", DisplayName = "In front of the declaration")]
    [DataRow("    public int P { get; set; } // c", DisplayName = "Behind the declaration's line")]
    [DataRow("    void M(int /* c */ a)\n    {\n    }", DisplayName = "Between a parameter's type and its name")]
    [DataRow("    T N /* c */ <T>(T a) => a;", DisplayName = "Between a method's name and its type parameter list")]
    [DataRow("    void N(/* c */int a)\n    {\n    }", DisplayName = "Behind the parenthesis of a parameter list")]
    [DataRow("    int this[/* c */int i] => i;", DisplayName = "Behind the bracket of an indexer's parameter list")]
    [DataRow("    void M()\n    {\n        Use(/* c */(int x) => x);\n    }", DisplayName = "In front of a lambda whose parenthesis is its first token")]
    [DataRow("    void M()\n    {\n        Func<int, int> g = [A] /* c */ (int x) => x;\n    }", DisplayName = "Behind a lambda's attribute list")]
    [DataRow("    void M()\n    {\n        try\n        {\n        }\n        catch (Exception /* c */)\n        {\n        }\n    }", DisplayName = "Behind the type of a catch declaration without a name")]
    [DataRow("    void M(object o)\n    {\n        var t = ((int /* c */ a, int b))o;\n    }", DisplayName = "Between a tuple element's type and its name inside a cast")]
    public void CommentNextToTheHeadOutsideItsGapsIsSupported(string member)
    {
        AssertSupported(WrapInClass(member));
    }

    /// <summary>
    /// Verifies the order: a comment between the type and the name of a variable declaration and behind the <c>event</c> of
    /// an event field keeps FMT-UNSUP-004's reason, and a directive in a field with several declarators keeps FMT-UNSUP-010's
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(VariableDeclarationCommentReason, "    void M()\n    {\n        int /* c */ x = 1;\n    }", "/* c */", DisplayName = "Comment between a local's type and its name")]
    [DataRow(VariableDeclarationCommentReason, "    private int // c\n        _f;", "// c", DisplayName = "Comment between a field's type and its name")]
    [DataRow(VariableDeclarationCommentReason, "    void M()\n    {\n        for (int /* c */ i = 0; i < 3; i++)\n        {\n        }\n    }", "/* c */", DisplayName = "Comment between the type and the name of a for declaration")]
    [DataRow(VariableDeclarationCommentReason, "    public event /* c */ Action E;", "/* c */", DisplayName = "Comment behind the event of an event field")]
    [DataRow(FieldDeclarationDirectiveReason, "    private int\n#if X\n#endif\n        _a, _b;", "#if X", DisplayName = "Directive between the type and the names of a field with several declarators")]
    [DataRow(FieldDeclarationDirectiveReason, "    private Func<int, int> _a = int\n#if X\n#endif\n        (int x) => x, _b;", "#if X", DisplayName = "Directive in front of a lambda's parenthesis inside a field with several declarators")]
    public void ShapesOfAVariableOrFieldDeclarationKeepTheirReason(string reason, string member, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the neighbouring shapes: a comment behind a modifier, in front of a lambda's parameter list and in a property
    /// alike, keeps the modifier's reason, a comment in front of an invocation's argument list keeps FMT-UNSUP-014's, and a
    /// comment behind the dot of an explicit interface specifier keeps the name separator's
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(ModifierCommentReason, "    void M()\n    {\n        Func<int, int> g = static /* c */ (int x) => x;\n    }", "/* c */", DisplayName = "Modifier in front of a lambda's parenthesis")]
    [DataRow(ModifierCommentReason, "    public /* c */ int P { get; set; }", "/* c */", DisplayName = "Behind a property's modifier")]
    [DataRow(AttachedPartCommentReason, "    void M()\n    {\n        Use /* c */ (1);\n    }", "/* c */", DisplayName = "In front of an invocation's argument list")]
    [DataRow(NameSeparatorCommentReason, "    void IDisposable. /* c */ Dispose()\n    {\n    }", "/* c */", DisplayName = "Behind the dot of an explicit interface specifier")]
    public void NeighbouringShapesKeepTheirReason(string reason, string member, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the order: a lambda with a return type in a local's value gives the gap's reason, because FMT-UNSUP-004
    /// excepts values; and a region directive in a gap gives the gap's reason, not FMT-UNSUP-023's
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(ParameterListOpenParenCommentReason, "    void M()\n    {\n        Func<int, int> g = int /* c */ (int x) => x;\n    }", "/* c */", DisplayName = "Lambda with a return type in a local's value")]
    [DataRow(DeclarationTypeNameCommentReason, "    public int\n#region Name\n#endregion\n        P { get; set; }", "#region Name", DisplayName = "Region directive between a property's type and its name")]
    [DataRow(ParameterListOpenParenCommentReason, "    int Get\n#region Name\n#endregion\n        (int a) => a;", "#region Name", DisplayName = "Region directive in front of a method's parenthesis")]
    public void GapReasonIsGivenForALambdaInAValueAndForARegionDirective(string reason, string member, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that the gaps are checked wherever the declaration stands: a local function and a declaration pattern inside a
    /// lambda in a field's initializer, a lambda with a return type inside an argument, and a lambda with a return type nested
    /// inside the body of another lambda
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DeclarationTypeNameCommentReason, "    private Action _a = () =>\n    {\n        int /* c */ Local() => 1;\n    };", DisplayName = "Local function inside a lambda in a field's initializer")]
    [DataRow(DeclarationTypeNameCommentReason, "    private Func<object, bool> _a = o => o is int /* c */ i && i > 0;", DisplayName = "Declaration pattern inside a lambda in a field's initializer")]
    [DataRow(ParameterListOpenParenCommentReason, "    void M()\n    {\n        Use(int /* c */ (int x) => x);\n    }", DisplayName = "Lambda with a return type inside an argument")]
    [DataRow(ParameterListOpenParenCommentReason, "    private Func<int, Func<int, int>> _a = x => int /* c */ (int y) => x + y;", DisplayName = "Lambda with a return type nested inside a lambda")]
    [DataRow(DeclarationHeadKeywordCommentReason, "    class D\n    {\n        public static D operator /* c */ !(D a) => a;\n    }", DisplayName = "Operator of a nested type")]
    public void GapIsCheckedWhereverTheDeclarationStands(string reason, string member)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a gap inside disabled text is not checked: where <c>X</c> is not defined, the declaration is disabled text and
    /// the input is formatted, and where it is defined, the input is refused
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void GapInDisabledTextIsNotChecked(bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;
        var input = WrapInClass("#if X\n    public int /* c */ P { get; set; }\n#endif");

        if (defineX)
        {
            AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "/* c */", parseOptions: parseOptions);
        }
        else
        {
            AssertSupported(input, parseOptions);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment between the property's type and its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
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
    /// Verifies that the node-level entry points refuse a target or a context that holds the property with the comment between
    /// its type and its name, and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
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
    /// Verifies that a node-level input holds a gap of a declaration's head only when it holds both tokens around it: a property's
    /// type, its accessor list, an indexer's parameter list, an operator's parameter list, a method's parameter list, and a
    /// lambda's parameter list do not hold the shape, while the declarations and the lambda do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape()
    {
        const string input = "using System;\n\nclass C\n{\n    public int // c1\n        P { get; set; }\n\n    int this /* c2 */ [int i] => i;\n\n    public static C operator /* c3 */ -(C a) => a;\n\n    int Get /* c4 */ (int a) => a;\n\n    void M()\n    {\n        Func<int, int> g = int /* c5 */ (int x) => x;\n    }\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();
            var indexer = root.DescendantNodes().OfType<IndexerDeclarationSyntax>().Single();
            var operatorDeclaration = root.DescendantNodes().OfType<OperatorDeclarationSyntax>().Single();
            var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(declaration => declaration.Identifier.ValueText == "Get");
            var lambda = root.DescendantNodes().OfType<ParenthesizedLambdaExpressionSyntax>().Single();

            foreach (var node in new SyntaxNode[]
                                 {
                                     property.Type,
                                     property.AccessorList,
                                     indexer.ParameterList,
                                     operatorDeclaration.ParameterList,
                                     method.ParameterList,
                                     lambda.ParameterList,
                                     lambda.ReturnType
                                 })
            {
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(node), $"The node '{node.Kind()}' holds only one token of the gap.");
            }

            Assert.IsNull(ReihitsuFormatter.FormatNode(property.AccessorList, cancellationToken: TestContext.CancellationToken).Unsupported);
            Assert.IsNull(ReihitsuFormatter.FormatNode(method.ParameterList, cancellationToken: TestContext.CancellationToken).Unsupported);

            Assert.AreEqual(DeclarationTypeNameCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(property)?.Reason);
            Assert.AreEqual(IndexerBracketCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(indexer)?.Reason);
            Assert.AreEqual(DeclarationHeadKeywordCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(operatorDeclaration)?.Reason);
            Assert.AreEqual(ParameterListOpenParenCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(method)?.Reason);
            Assert.AreEqual(ParameterListOpenParenCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(lambda)?.Reason);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a property, an
    /// indexer, an operator, and a method built with a comment in a gap of their head are refused, and the same declarations
    /// without the comment are not
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="member">The member with the comment</param>
    /// <param name="memberWithoutComment">The same member without the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DeclarationTypeNameCommentReason, "public int /* c */ P { get; set; }", "public int P { get; set; }", DisplayName = "Property")]
    [DataRow(IndexerBracketCommentReason, "int this /* c */ [int i] => i;", "int this[int i] => i;", DisplayName = "Indexer")]
    [DataRow(DeclarationHeadKeywordCommentReason, "public static C operator /* c */ -(C a) => a;", "public static C operator -(C a) => a;", DisplayName = "Operator")]
    [DataRow(ParameterListOpenParenCommentReason, "int Get /* c */ (int a) => a;", "int Get(int a) => a;", DisplayName = "Method")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode(string reason, string member, string memberWithoutComment)
    {
        var node = SyntaxFactory.ParseMemberDeclaration(member);

        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(reason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseMemberDeclaration(memberWithoutComment)));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the joins of a declaration's type and its name, of a head's keyword
    /// and the token behind it, of an indexer's <c>this</c> and its <c>[</c>, and of a parameter list's <c>(</c> onto its
    /// declaration, next to comments outside the gaps, and the documentation-comment phase, which moves a delimited documentation
    /// comment behind an attribute list in front of a declaration's type, carry no comment into a gap; the output, formatted
    /// again, is neither refused nor changed
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    public int\n        P { get; set; } // c", DisplayName = "Type and name, comment behind the line")]
    [DataRow("    // c\n    public static C operator\n        -(C a) => a;", DisplayName = "Operator keyword, comment above the declaration")]
    [DataRow("    public static implicit\n        operator int(C c) => 0; // c", DisplayName = "Implicit keyword, comment behind the line")]
    [DataRow("    int this\n        [int i] => i; // c", DisplayName = "This and the bracket of an indexer")]
    [DataRow("    int Get\n        (int a) => a; // c", DisplayName = "Parenthesis of a method's parameter list")]
    [DataRow("    void M()\n    {\n        Func<int, int> g = int\n            (int x) => x; // c\n    }", DisplayName = "Parenthesis of a lambda with a return type")]
    [DataRow("    [Obsolete] /** d1 */ int P1 { get; set; }", DisplayName = "Delimited documentation comment behind a property's attribute list")]
    [DataRow("    void M3()\n    {\n        [Obsolete] /** d9 */ int Local() => 1;\n\n        Local();\n    }", DisplayName = "Delimited documentation comment behind a local function's attribute list")]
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
        return WrapInClass($"    void M(int[] xs, object o)\n    {{\n{statements}\n    }}\n\n    void N(out int a) => a = 1;");
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the usings and types its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass A : Attribute;\n\nclass C\n{{\n    private int _f;\n\n{members}\n\n    static void Use(Func<int, int> f)\n    {{\n    }}\n\n    static void Use(int v)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Returns the comment of an input that the gap in front of a parameter list's <c>(</c> holds
    /// </summary>
    /// <param name="input">The source text</param>
    /// <returns><c>// c</c> when the input holds an end-of-line comment, <c>/* c */</c> otherwise</returns>
    private static string ParenthesisComment(string input)
    {
        return input.Contains("// c") ? "// c" : "/* c */";
    }

    /// <summary>
    /// Asserts that the outcome reports the type–name reason and the span of the line comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(DeclarationTypeNameCommentReason, unsupported.Reason);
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