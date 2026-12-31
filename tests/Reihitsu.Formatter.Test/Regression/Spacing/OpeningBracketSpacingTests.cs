using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space in front of the opening bracket of a type, a declaration, or an attribute: none, whatever
/// token stands in front of the bracket, while the brackets of other constructs keep the space another rule gives them
/// </summary>
[TestClass]
public class OpeningBracketSpacingTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// Parse options of the language version that has unions
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies the specification example, its members, types, and attributes: every bracket the requirement names loses the space
    /// in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    public void SpecExampleTypesMembersAndAttributesAreTight()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 int [] _a = new int [3];

                                 int this [int i] => i;

                                 [Obsolete ("x")]
                                 C (int x)
                                 {
                                 }

                                 ~C ()
                                 {
                                 }

                                 delegate void D (int x);

                                 void N ((int, int) [] t, int? [] n, params int [] xs)
                                 {
                                     Span<int> s = stackalloc int [3];
                                     Action<int> a = delegate (int x) { };
                                     int[] [] j = new int [2] [];
                                     var o = typeof(int []);

                                     void L (int y)
                                     {
                                     }
                                 }

                                 void M<T> (T t)
                                 {
                                 }

                                 public static C operator + (C a, C b)
                                 {
                                     return a;
                                 }

                                 public static implicit operator int (C c)
                                 {
                                     return 0;
                                 }

                                 public static explicit operator (int, int) (C c)
                                 {
                                     return default;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int[] _a = new int[3];

                                    int this[int i] => i;

                                    [Obsolete("x")]
                                    C(int x)
                                    {
                                    }

                                    ~C()
                                    {
                                    }

                                    delegate void D(int x);

                                    void N((int, int)[] t, int?[] n, params int[] xs)
                                    {
                                        Span<int> s = stackalloc int[3];
                                        Action<int> a = delegate(int x)
                                                        {
                                                        };
                                        int[][] j = new int[2][];
                                        var o = typeof(int[]);

                                        void L(int y)
                                        {
                                        }
                                    }

                                    void M<T>(T t)
                                    {
                                    }

                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static implicit operator int(C c)
                                    {
                                        return 0;
                                    }

                                    public static explicit operator (int, int)(C c)
                                    {
                                        return default;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example, its type declarations and its extension block: the parameter list loses the space in
    /// front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    public void SpecExampleTypeDeclarationsAreTight()
    {
        // Arrange
        const string input = """
                             static class E
                             {
                                 extension (string s)
                                 {
                                 }
                             }

                             record R (int X);

                             class K (int a)
                             {
                                 public int P => a;
                             }

                             struct S (int a)
                             {
                                 public int P => a;
                             }

                             union U (int, string);
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(string s)
                                    {
                                    }
                                }

                                record R(int X);

                                class K(int a)
                                {
                                    public int P => a;
                                }

                                struct S(int a)
                                {
                                    public int P => a;
                                }

                                union U(int, string);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, _cSharp15);
    }

    /// <summary>
    /// Verifies the specification example of a fixed-size buffer's size and a function pointer's calling-convention list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    public void SpecExampleFixedSizeBufferAndCallingConventionAreTight()
    {
        // Arrange
        const string input = """
                             unsafe struct F
                             {
                                 public fixed int _b [4];
                                 public delegate* unmanaged [Cdecl]<int, void> _f;
                             }
                             """;
        const string expected = """
                                unsafe struct F
                                {
                                    public fixed int _b[4];
                                    public delegate* unmanaged[Cdecl]<int, void> _f;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: an implicitly typed <c>stackalloc</c>, <c>new</c> in front of a tuple
    /// type, a lambda's parameter list, and the <c>operator</c> keyword in front of its symbol keep their space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [Requirement("FMT-SPACE-024")]
    [Requirement("FMT-SPACE-026")]
    [Requirement("FMT-SPACE-012")]
    public void SpecExampleGapsOfOtherRulesKeepTheirSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M()
                                 {
                                     Span<int> u = stackalloc [] { 1, 2 };
                                     var v = new (int, int)[2];
                                     Func<int, int> f = static (x) => x;
                                     Func<int, int> g = int (x) => x;
                                 }

                                 public static C operator +(C a, C b)
                                 {
                                     return a;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example of a comment in front of an attribute's argument list: the space behind the comment goes,
    /// the one in front of it stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [Requirement("FMT-SPACE-013")]
    public void SpecExampleCommentInFrontOfAnAttributesArgumentListKeepsItsPlace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete /* c */ ("x")]
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    [Obsolete /* c */("x")]
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the array rank specifier of a local's type behind every kind of token that can end an element type
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("        int [] a = null;", "        int[] a = null;", DisplayName = "Predefined type")]
    [DataRow("        List<int> [] b = null;", "        List<int>[] b = null;", DisplayName = "Type argument list")]
    [DataRow("        global::System.Int32 [,] c = null;", "        global::System.Int32[,] c = null;", DisplayName = "Alias-qualified name")]
    [DataRow("        dynamic [] d = null;", "        dynamic[] d = null;", DisplayName = "Contextual type name")]
    [DataRow("        int? [] f = null;", "        int?[] f = null;", DisplayName = "Nullable type")]
    [DataRow("        (int, int) [] g = null;", "        (int, int)[] g = null;", DisplayName = "Tuple type")]
    [DataRow("        int* [] h = null;", "        int*[] h = null;", DisplayName = "Pointer type")]
    [DataRow("        void* [] i = null;", "        void*[] i = null;", DisplayName = "Void pointer type")]
    [DataRow("        delegate*<void> [] j = null;", "        delegate*<void>[] j = null;", DisplayName = "Function pointer type")]
    [DataRow("        @class [] k = null;", "        @class[] k = null;", DisplayName = "Verbatim identifier")]
    public void GapInFrontOfTheRankSpecifierOfEveryElementTypeIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInMethod(spaced), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the gaps in front of several rank specifiers, a gap of several spaces, and a tab
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("        int [] [,] [] e = null;", "        int[][,][] e = null;", DisplayName = "Several rank specifiers")]
    [DataRow("        int   [] l = null;", "        int[] l = null;", DisplayName = "Several spaces")]
    [DataRow("        int\t[] m = null;", "        int[] m = null;", DisplayName = "Tab")]
    public void GapOfAnyWidthInFrontOfEveryRankSpecifierIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInMethod(spaced), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the array rank specifiers of an array creation and of a <c>stackalloc</c> behind every kind of token that can end an element
    /// type
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("        var n = new int [n] [] [,];", "        var n = new int[n][][,];", DisplayName = "Array creation with several rank specifiers")]
    [DataRow("        var o = new int [] { 1 };", "        var o = new int[] { 1 };", DisplayName = "Array creation with an initializer")]
    [DataRow("        var p = new int? [2];", "        var p = new int?[2];", DisplayName = "Array creation of a nullable type")]
    [DataRow("        var q = new int* [2];", "        var q = new int*[2];", DisplayName = "Array creation of a pointer type")]
    [DataRow("        var r = new (int, int) [2];", "        var r = new (int, int)[2];", DisplayName = "Array creation of a tuple type keeps the space behind new")]
    [DataRow("        var s = stackalloc int [3];", "        var s = stackalloc int[3];", DisplayName = "Stackalloc with a size")]
    [DataRow("        var t = stackalloc int [] { 1 };", "        var t = stackalloc int[] { 1 };", DisplayName = "Stackalloc of an element type with an initializer")]
    public void GapInFrontOfTheRankSpecifierOfAnArrayCreationIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInMethod(spaced), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the array rank specifiers wherever the type stands in an expression or a pattern; the text and the format text of an
    /// interpolated string stay as written
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("        var u = default(int []);", "        var u = default(int[]);", DisplayName = "Operand of default")]
    [DataRow("        var v = (int [])o;", "        var v = (int[])o;", DisplayName = "Cast")]
    [DataRow("        var w = o as int [];", "        var w = o as int[];", DisplayName = "Behind as")]
    [DataRow("        var x = o is int [] y and not int [] [];", "        var x = o is int[] y and not int[][];", DisplayName = "Type and declaration patterns")]
    [DataRow("        Use(out int [] z);", "        Use(out int[] z);", DisplayName = "Out variable")]
    [DataRow("        var z = $\"a [1] (2) {new int [2].Length:x (1) [2]} b (3)\";", "        var z = $\"a [1] (2) {new int[2].Length:x (1) [2]} b (3)\";", DisplayName = "Interpolation hole next to text and a format text")]
    [DataRow("        var z = \"\"\"a [1] (2)\"\"\" + $\"\"\"b [1] {new int [2].Length} (3)\"\"\";", "        var z = \"\"\"a [1] (2)\"\"\" + $\"\"\"b [1] {new int[2].Length} (3)\"\"\";", DisplayName = "Hole of a raw string")]
    public void GapInFrontOfTheRankSpecifierInsideAnExpressionIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInMethod(spaced), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the brackets of the anonymous methods, attributes, and lambdas that can stand in a statement
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("        Action<int> a = async delegate (int x) { };", "        Action<int> a = async delegate(int x)\n                        {\n                        };", DisplayName = "Anonymous method behind async")]
    [DataRow("        Action<int> a = static delegate (int x) { };", "        Action<int> a = static delegate(int x)\n                               {\n                               };", DisplayName = "Anonymous method behind static")]
    [DataRow("        var a = [Foo (1)] (int x) => x;", "        var a = [Foo(1)] (int x) => x;", DisplayName = "Attribute of a lambda")]
    [DataRow("        var a = int [] () => null;", "        var a = int[] () => null;", DisplayName = "Return type of a lambda keeps the space in front of the parameter list")]
    public void GapInFrontOfTheBracketOfAnAnonymousFunctionIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInMethod(spaced), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the parameter lists behind the symbols of the arithmetic, shift, negation, and complement operators, a checked, a compound
    /// assignment, and an instance operator included
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("    public static C operator - (C a);", "    public static C operator -(C a);", DisplayName = "Operator -")]
    [DataRow("    public static C operator * (C a);", "    public static C operator *(C a);", DisplayName = "Operator *")]
    [DataRow("    public static C operator >>> (C a);", "    public static C operator >>>(C a);", DisplayName = "Operator >>>")]
    [DataRow("    public static C operator ! (C a);", "    public static C operator !(C a);", DisplayName = "Operator !")]
    [DataRow("    public static C operator ~ (C a);", "    public static C operator ~(C a);", DisplayName = "Operator ~")]
    [DataRow("    public static C operator ++ (C a);", "    public static C operator ++(C a);", DisplayName = "Operator ++")]
    [DataRow("    public static C operator checked - (C a);", "    public static C operator checked -(C a);", DisplayName = "Checked operator")]
    [DataRow("    public void operator += (C a);", "    public void operator +=(C a);", DisplayName = "Compound assignment operator")]
    [DataRow("    public void operator ++ ();", "    public void operator ++();", DisplayName = "Instance increment operator")]
    public void GapInFrontOfTheParameterListOfAnArithmeticOperatorIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies the parameter lists behind the symbols of the comparison operators and behind <c>true</c> and <c>false</c>
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("    public static C operator > (C a);", "    public static C operator >(C a);", DisplayName = "Operator >")]
    [DataRow("    public static C operator < (C a);", "    public static C operator <(C a);", DisplayName = "Operator <")]
    [DataRow("    public static C operator == (C a);", "    public static C operator ==(C a);", DisplayName = "Operator ==")]
    [DataRow("    public static C operator true (C a);", "    public static C operator true(C a);", DisplayName = "Operator true")]
    [DataRow("    public static C operator false (C a);", "    public static C operator false(C a);", DisplayName = "Operator false")]
    public void GapInFrontOfTheParameterListOfAComparisonOrTruthOperatorIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies the parameter lists behind each kind of type of a conversion operator
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("    public static explicit operator int [] (C c);", "    public static explicit operator int[](C c);", DisplayName = "Conversion operator to an array type")]
    [DataRow("    public static explicit operator int? (C c);", "    public static explicit operator int?(C c);", DisplayName = "Conversion operator to a nullable type")]
    [DataRow("    public static explicit operator int* (C c);", "    public static explicit operator int*(C c);", DisplayName = "Conversion operator to a pointer type")]
    [DataRow("    public static explicit operator List<int> (C c);", "    public static explicit operator List<int>(C c);", DisplayName = "Conversion operator to a generic type")]
    [DataRow("    public static explicit operator delegate*<void> (C c);", "    public static explicit operator delegate*<void>(C c);", DisplayName = "Conversion operator to a function pointer type")]
    [DataRow("    public static explicit operator @class (C c);", "    public static explicit operator @class(C c);", DisplayName = "Conversion operator to a verbatim identifier")]
    [DataRow("    public static explicit operator checked int (C c);", "    public static explicit operator checked int(C c);", DisplayName = "Checked conversion operator")]
    public void GapInFrontOfTheParameterListOfAConversionOperatorIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies the parameter lists behind the names of methods that are contextual keywords or verbatim identifiers, behind a type parameter
    /// list, and behind a gap of several spaces or a tab
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("    void when (int a);", "    void when(int a);", DisplayName = "Method name: contextual keyword when")]
    [DataRow("    void await (int a);", "    void await(int a);", DisplayName = "Method name: contextual keyword await")]
    [DataRow("    void nameof (int a);", "    void nameof(int a);", DisplayName = "Method name: contextual keyword nameof")]
    [DataRow("    void with (int a);", "    void with(int a);", DisplayName = "Method name: contextual keyword with")]
    [DataRow("    void @class (int a);", "    void @class(int a);", DisplayName = "Method name: verbatim identifier")]
    [DataRow("    void async<T> (int a);", "    void async<T>(int a);", DisplayName = "Method name: type parameter list")]
    [DataRow("    void M  ();", "    void M();", DisplayName = "Empty parameter list behind several spaces")]
    [DataRow("    void M\t(int a);", "    void M(int a);", DisplayName = "Tab in front of a parameter list")]
    public void GapInFrontOfTheParameterListOfAMethodIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies the parameter lists of an explicit interface implementation, a constructor, a delegate, and an indexer
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("    int [] I<int []>.M (int a);", "    int[] I<int[]>.M(int a);", DisplayName = "Explicit interface implementation")]
    [DataRow("    static C ();", "    static C();", DisplayName = "Static constructor")]
    [DataRow("    partial C (int a);", "    partial C(int a);", DisplayName = "Partial constructor")]
    [DataRow("    delegate int [] D<T> (int a);", "    delegate int[] D<T>(int a);", DisplayName = "Generic delegate")]
    [DataRow("    int this [int i, int j] => i;", "    int this[int i, int j] => i;", DisplayName = "Indexer")]
    [DataRow("    int I.this [int i] => i;", "    int I.this[int i] => i;", DisplayName = "Indexer of an explicit interface implementation")]
    public void GapInFrontOfTheParameterListOfAnotherMemberIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies the brackets inside the types of parameters and in the attributes of members and parameters
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("    void M(params int [] [,] c);", "    void M(params int[][,] c);", DisplayName = "Parameter type")]
    [DataRow("    void M(delegate* unmanaged [Cdecl, SuppressGCTransition]<void> c);", "    void M(delegate* unmanaged[Cdecl, SuppressGCTransition]<void> c);", DisplayName = "Calling convention in a parameter type")]
    [DataRow("    [Foo<int> (1)]\n    void M();", "    [Foo<int>(1)]\n    void M();", DisplayName = "Generic attribute")]
    [DataRow("    [@class (1)]\n    void M();", "    [@class(1)]\n    void M();", DisplayName = "Attribute with a verbatim name")]
    [DataRow("    [A.Foo ()]\n    void M();", "    [A.Foo()]\n    void M();", DisplayName = "Attribute with a qualified name and no arguments")]
    [DataRow("    [return: Foo (1)]\n    int M();", "    [return: Foo(1)]\n    int M();", DisplayName = "Attribute behind a target")]
    [DataRow("    void M<[Foo (1)] T>([Foo (2)] int a);", "    void M<[Foo(1)] T>([Foo(2)] int a);", DisplayName = "Attributes of a type parameter and a parameter")]
    public void GapInFrontOfTheBracketOfAParameterTypeOrAnAttributeIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies the brackets outside a type: in an assembly or module attribute, a <c>using</c> alias, and a delegate
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("[assembly: Foo (1)]", "[assembly: Foo(1)]", DisplayName = "Assembly attribute")]
    [DataRow("[module: Foo (1)]", "[module: Foo(1)]", DisplayName = "Module attribute")]
    [DataRow("using A = int [];", "using A = int[];", DisplayName = "Using alias")]
    [DataRow("delegate void D (int a);", "delegate void D(int a);", DisplayName = "Delegate")]
    public void GapInFrontOfTheBracketOutsideATypeIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(spaced, tight, _cSharp15);
    }

    /// <summary>
    /// Verifies the brackets in the head of a type declaration, whatever its keyword, and of an extension block
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [DataRow("class K<T> (T t) : List<int []>\n{\n    T P => t;\n}", "class K<T>(T t) : List<int[]>\n{\n    T P => t;\n}", DisplayName = "Generic class and an array type in the base list")]
    [DataRow("class K () : B (1)\n{\n    int P => 1;\n}", "class K() : B(1)\n{\n    int P => 1;\n}", DisplayName = "Class with an empty list and base arguments")]
    [DataRow("readonly ref struct S (int a)\n{\n    int P => a;\n}", "readonly ref struct S(int a)\n{\n    int P => a;\n}", DisplayName = "Struct with modifiers")]
    [DataRow("record class R<T> (T A);", "record class R<T>(T A);", DisplayName = "Record class")]
    [DataRow("readonly record struct R (int A);", "readonly record struct R(int A);", DisplayName = "Record struct")]
    [DataRow("interface I (int a)\n{\n    int P { get; }\n}", "interface I(int a)\n{\n    int P { get; }\n}", DisplayName = "Interface, which parses but does not compile")]
    [DataRow("union U<T> (int [], T);", "union U<T>(int[], T);", DisplayName = "Generic union")]
    [DataRow("static class E\n{\n    extension<T> (T s)\n    {\n        int P => 1;\n    }\n\n    extension (int [])\n    {\n        int Q => 1;\n    }\n}", "static class E\n{\n    extension<T>(T s)\n    {\n        int P => 1;\n    }\n\n    extension(int[])\n    {\n        int Q => 1;\n    }\n}", DisplayName = "Extension blocks")]
    public void GapInFrontOfTheBracketOfATypeDeclarationIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(spaced, tight, _cSharp15);
    }

    /// <summary>
    /// Verifies that a fixed-size buffer field with several declarators loses the space in front of the size of each of them, and
    /// the split gives each its own declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    public void EveryDeclaratorOfAFixedSizeBufferFieldIsTight()
    {
        // Arrange
        const string input = """
                             unsafe struct S
                             {
                                 fixed int _b [4], _c   [5];
                             }
                             """;
        const string expected = """
                                unsafe struct S
                                {
                                    fixed int _b[4];
                                    fixed int _c[5];
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter list, an operator's parameter list, a record's parameter list, and an attribute's argument list
    /// that span several lines lose the space, and their later lines align behind the moved bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    public void LaterLinesOfAWrappedListFollowTheMovedBracket()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete ("x"
                                            + "y")]
                                 void M (int a,
                                         int b)
                                 {
                                 }

                                 public static C operator + (C a,
                                                             C b)
                                 {
                                     return a;
                                 }
                             }

                             record R (int A,
                                       int B);
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    [Obsolete("x"
                                              + "y")]
                                    void M(int a,
                                           int b)
                                    {
                                    }

                                    public static C operator +(C a,
                                                               C b)
                                    {
                                        return a;
                                    }
                                }

                                record R(int A,
                                         int B);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a gap with a line break the line-break phase joins gives the same output as the gap written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [Requirement("FMT-SPACE-002")]
    public void JoinedGapAndGapWrittenOnOneLineGiveTheSameOutput()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete
                                     ("x")]
                                 void M
                                     (int
                                         [] a)
                                 {
                                 }

                                 [Obsolete ("x")]
                                 void N (int [] a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    [Obsolete("x")]
                                    void M(int[] a)
                                    {
                                    }

                                    [Obsolete("x")]
                                    void N(int[] a)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the comments in front of an attribute's argument list and a calling-convention list that the formatter does not
    /// refuse: the space behind the last comment goes, and no other whitespace of the
    /// gap is inserted or removed, apart from the space of a comment that touches the attribute's name
    /// </summary>
    /// <param name="spaced">The code with a gap in front of the bracket</param>
    /// <param name="tight">The code without that gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("    [Obsolete/* a */ (\"x\")]\n    void M();", "    [Obsolete /* a */(\"x\")]\n    void M();", DisplayName = "No space in front of the comment")]
    [DataRow("    [Obsolete /* a */ /* b */ (\"x\")]\n    void M();", "    [Obsolete /* a */ /* b */(\"x\")]\n    void M();", DisplayName = "Two comments")]
    [DataRow("    object _a = (delegate* unmanaged /* c */ [Cdecl]<void>)P;", "    object _a = (delegate* unmanaged /* c */[Cdecl]<void>)P;", DisplayName = "Calling convention in a cast")]
    [DataRow("    object _b = typeof(delegate* unmanaged /* c */ [Cdecl]<void>);", "    object _b = typeof(delegate* unmanaged /* c */[Cdecl]<void>);", DisplayName = "Calling convention in typeof")]
    public void SpaceBehindTheLastCommentOfTheGapIsRemoved(string spaced, string tight)
    {
        AssertRuleResult(WrapInClass(spaced), WrapInClass(tight));
    }

    /// <summary>
    /// Verifies that a gap that keeps a line break is left as written, the space behind a comment on the bracket's line included: a
    /// comment or a directive in front of an attribute's argument list, and a line break in front of a fixed-size buffer's size and
    /// of a calling-convention list, which the line-break phase does not join
    /// </summary>
    /// <param name="member">The member that holds the gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-043")]
    [Requirement("FMT-SPACE-001")]
    [DataRow("    [Obsolete // e\n     (\"x\")]\n    void M();", DisplayName = "Comment at the end of the line")]
    [DataRow("    [Obsolete\n     /* a */ (\"x\")]\n    void M();", DisplayName = "Comment on the line of the bracket")]
    [DataRow("    [Obsolete\n\n     /** d */ (\"x\")]\n    void M();", DisplayName = "Documentation comment on the line of the bracket")]
    [DataRow("    [Obsolete\n#pragma warning disable CS0618\n     (\"x\")]\n    void M();", DisplayName = "Pragma directive")]
    [DataRow("    [Obsolete\n#if X\n#endif\n     (\"x\")]\n    void M();", DisplayName = "Conditional directives")]
    [DataRow("    fixed int _b\n        [4];", DisplayName = "Fixed-size buffer")]
    public void GapThatKeepsALineBreakIsLeftAsWritten(string member)
    {
        AssertRuleResult(WrapInClass(member));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Wraps statements in a method of a class
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nunsafe class C\n{{\n    void M(int n, object o)\n    {{\n{statements}\n    }}\n}}";
    }

    /// <summary>
    /// Wraps a member in a class
    /// </summary>
    /// <param name="member">The member, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string member)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nunsafe class C\n{{\n{member}\n}}";
    }

    #endregion // Methods
}