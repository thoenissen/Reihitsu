using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the joins of the line breaks inside a function-pointer type and between the brackets of an array type that hold no
/// size (FMT-BREAK-102)
/// </summary>
[TestClass]
public class FunctionPointerAndArrayBracketJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the line breaks inside a function-pointer type and between the brackets of an array type are
    /// joined in a declaration's head and in expressions, and the constructs around them are judged on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-063")]
    public void SpecExampleAFunctionPointerTypeAndArrayBracketsHoldNoLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             unsafe class C
                             {
                                 public int[
                                     ] A { get; set; }

                                 delegate*
                                     <int, void> B { get; set; }

                                 delegate* unmanaged[Cdecl,
                                                     SuppressGCTransition]<int, void> D { get; set; }

                                 Func<int[
                                      ],
                                      string> E { get; set; }

                                 void M(void* p)
                                 {
                                     int[,

                                         ] a = null;
                                     var b = new int[3][
                                         ];
                                     var d = (delegate
                                         * unmanaged
                                         [Cdecl]
                                         <int, void>)p;

                                     N(new int[
                                       ] { 1 }, 2);

                                     object[] e = [new int[
                                                       ] { 1 }, 2];
                                 }

                                 void N(int[] a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                unsafe class C
                                {
                                    public int[] A { get; set; }

                                    delegate*<int, void> B { get; set; }

                                    delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> D { get; set; }

                                    Func<int[], string> E { get; set; }

                                    void M(void* p)
                                    {
                                        int[,] a = null;
                                        var b = new int[3][];
                                        var d = (delegate* unmanaged[Cdecl]<int, void>)p;

                                        N(new int[] { 1 }, 2);

                                        object[] e = [
                                                         new int[] { 1 },
                                                         2
                                                     ];
                                    }

                                    void N(int[] a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: brackets that hold a size stay as written, and a comment keeps the line
    /// break of its own gap alone
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-034")]
    public void SpecExampleASizeAndACommentKeepTheirLineBreak()
    {
        // Arrange
        const string input = """
                             unsafe class C
                             {
                                 void M(void* p)
                                 {
                                     var a = new int[
                                         3];
                                     var b = typeof(int[ // c
                                         ]);
                                     var d = (delegate* // c
                                         unmanaged
                                         <int, void>)p;
                                 }
                             }
                             """;
        const string expected = """
                                unsafe class C
                                {
                                    void M(void* p)
                                    {
                                        var a = new int[
                                            3];
                                        var b = typeof(int[ // c
                                            ]);
                                        var d = (delegate* // c
                                            unmanaged<int, void>)p;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of a comment in the calling conventions or in the parameter list: the list stays as written,
    /// and the line breaks outside it are joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-INDENT-012")]
    public void SpecExampleACommentInAListOfAFunctionPointerTypeKeepsTheList()
    {
        // Arrange
        const string input = """
                             unsafe class C
                             {
                                 void M(void* p)
                                 {
                                     var a = (delegate*
                                         unmanaged[Cdecl, // c
                                                   SuppressGCTransition,
                                                   MemberFunction]
                                         <int, void>)p;
                                     var b = (delegate* unmanaged[Cdecl, // c
                                                                  SuppressGCTransition, MemberFunction]<int, void>)p;
                                     var d = (delegate*
                                         <int, // c
                                          int,
                                          void>)p;
                                     var e = (delegate*<int, // c
                                                        int, void>)p;
                                     var f = (delegate*<int, // c
                                                        void>)p;
                                 }
                             }
                             """;
        const string expected = """
                                unsafe class C
                                {
                                    void M(void* p)
                                    {
                                        var a = (delegate* unmanaged[Cdecl, // c
                                                                     SuppressGCTransition,
                                                                     MemberFunction]<int, void>)p;
                                        var b = (delegate* unmanaged[Cdecl, // c
                                                                     SuppressGCTransition, MemberFunction]<int, void>)p;
                                        var d = (delegate*<int, // c
                                                           int,
                                                           void>)p;
                                        var e = (delegate*<int, // c
                                                           int, void>)p;
                                        var f = (delegate*<int, // c
                                                           void>)p;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line break in every gap of a function-pointer type without a list of calling conventions is removed
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        delegate\n            *<int, void> r = null;", "        delegate*<int, void> r = null;", DisplayName = "In front of the asterisk")]
    [DataRow("        delegate*\n            <int, void> r = null;", "        delegate*<int, void> r = null;", DisplayName = "Between the asterisk and the parameter list")]
    [DataRow("        delegate*\n            managed<int, void> r = null;", "        delegate* managed<int, void> r = null;", DisplayName = "In front of managed")]
    [DataRow("        delegate* managed\n            <int, void> r = null;", "        delegate* managed<int, void> r = null;", DisplayName = "Behind managed")]
    [DataRow("        delegate*\n            unmanaged<int, void> r = null;", "        delegate* unmanaged<int, void> r = null;", DisplayName = "In front of unmanaged")]
    [DataRow("        delegate* unmanaged\n            <int, void> r = null;", "        delegate* unmanaged<int, void> r = null;", DisplayName = "Behind unmanaged")]
    public void EveryGapOfAFunctionPointerTypeWithoutCallingConventionsIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that the line break in every gap next to and inside the list of calling conventions of a function-pointer type is removed, also
    /// with a line break in every gap at once, a blank line included
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        delegate* unmanaged\n            [Cdecl, SuppressGCTransition]<int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "In front of the calling conventions")]
    [DataRow("        delegate* unmanaged[\n            Cdecl, SuppressGCTransition]<int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "In front of the first calling convention")]
    [DataRow("        delegate* unmanaged[Cdecl\n            , SuppressGCTransition]<int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "In front of the comma of the calling conventions")]
    [DataRow("        delegate* unmanaged[Cdecl,\n            SuppressGCTransition]<int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "Behind the comma of the calling conventions")]
    [DataRow("        delegate* unmanaged[Cdecl, SuppressGCTransition\n            ]<int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "In front of the closing bracket")]
    [DataRow("        delegate* unmanaged[Cdecl, SuppressGCTransition]\n            <int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "Behind the closing bracket")]
    [DataRow("        delegate\n            *\n            unmanaged\n            [\n            Cdecl\n            ,\n            SuppressGCTransition\n            ]\n            <\n            int\n            ,\n            void\n            > r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "Every gap at once")]
    [DataRow("        delegate\n\n            * unmanaged[Cdecl,\n\n            SuppressGCTransition]\n\n            <int, void> r = null;", "        delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> r = null;", DisplayName = "Blank lines")]
    public void EveryGapOfAFunctionPointerTypeWithCallingConventionsIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that every line break between the brackets of a rank specifier that holds no size is removed, a blank line included, and
    /// that each rank specifier of a type is judged on its own
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        int[\n            ] r = null;", "        int[] r = null;", DisplayName = "One dimension")]
    [DataRow("        int[\n            ,] r = null;", "        int[,] r = null;", DisplayName = "In front of the comma")]
    [DataRow("        int[,\n            ] r = null;", "        int[,] r = null;", DisplayName = "Behind the comma")]
    [DataRow("        int[\n            ,\n            ,\n            ] r = null;", "        int[,,] r = null;", DisplayName = "Every gap of three dimensions")]
    [DataRow("        int[\n\n            ] r = null;", "        int[] r = null;", DisplayName = "Blank line")]
    [DataRow("        int[\n            ][] r = null;", "        int[][] r = null;", DisplayName = "First rank specifier")]
    [DataRow("        int[][\n            ] r = null;", "        int[][] r = null;", DisplayName = "Second rank specifier")]
    [DataRow("        int\n            [\n            ]\n            r = null;", "        int[] r = null;", DisplayName = "Together with the gaps around the brackets")]
    [DataRow("        var r = new int[3][\n            ][,\n            ];", "        var r = new int[3][][,];", DisplayName = "Behind a rank specifier with a size")]
    [DataRow("        var r = new int[\n            3][\n            ];", "        var r = new int[\n            3][];", DisplayName = "Behind a rank specifier whose size stays wrapped")]
    public void EveryGapBetweenArrayBracketsWithoutASizeIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that an array type is joined in the declarations inside a method that the specification example does not show
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        foreach (int[\n            ] v in o)\n        {\n        }", "        foreach (int[] v in o)\n        {\n        }", DisplayName = "Foreach variable")]
    [DataRow("        for (int[\n            ] v = null; v == null; v = null)\n        {\n        }", "        for (int[] v = null; v == null; v = null)\n        {\n        }", DisplayName = "For variable")]
    [DataRow("        var r = o is int[\n            ] v;", "        var r = o is int[] v;", DisplayName = "Declaration pattern")]
    [DataRow("        int[\n            ]? r = null;", "        int[]? r = null;", DisplayName = "Nullable array type")]
    [DataRow("        Read(out int[\n            ] v);", "        Read(out int[] v);", DisplayName = "Out declaration")]
    [DataRow("        Func<int[], int> r = (int[\n            ] v) => 1;", "        Func<int[], int> r = (int[] v) => 1;", DisplayName = "Lambda parameter")]
    public void ArrayTypeOfADeclarationInsideAMethodIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that an array type is joined in the expressions that the specification example does not show
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        var r = (int[\n            ])o;", "        var r = (int[])o;", DisplayName = "Cast")]
    [DataRow("        var r = default(int[\n            ]);", "        var r = default(int[]);", DisplayName = "Default")]
    [DataRow("        var r = o as int[\n            ];", "        var r = o as int[];", DisplayName = "As expression")]
    [DataRow("        var r = o is int[\n            ];", "        var r = o is int[];", DisplayName = "Type test")]
    [DataRow("        var r = new int[\n            ] { 1, 2 };", "        var r = new int[] { 1, 2 };", DisplayName = "Array creation with an initializer")]
    [DataRow("        var r = stackalloc int[\n            ] { 1, 2 };", "        var r = stackalloc int[] { 1, 2 };", DisplayName = "Stackalloc with an initializer")]
    [DataRow("        var r = new List<int[\n            ]>();", "        var r = new List<int[]>();", DisplayName = "Type argument")]
    [DataRow("        var r = o is int[\n            ] ? 1 : 2;", "        var r = o is int[] ? 1 : 2;", DisplayName = "Conditional expression, which stays on one line")]
    public void ArrayTypeInsideAnExpressionIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a function-pointer type is joined inside another type and in the positions inside a method that the specification example
    /// does not show, and an array type as its parameter
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        var r = typeof(delegate\n            *<int, void>);", "        var r = typeof(delegate*<int, void>);", DisplayName = "Function-pointer type in typeof")]
    [DataRow("        delegate*<delegate\n            * unmanaged\n            <int, void>, void> r = null;", "        delegate*<delegate* unmanaged<int, void>, void> r = null;", DisplayName = "Function-pointer type as a parameter of another one")]
    [DataRow("        delegate\n            *<int, void>[\n            ] r = null;", "        delegate*<int, void>[] r = null;", DisplayName = "Array of a function-pointer type")]
    [DataRow("        delegate*<int[\n            ], void> r = null;", "        delegate*<int[], void> r = null;", DisplayName = "Array type as a function-pointer parameter")]
    public void FunctionPointerTypeInsideAMethodIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that the types are joined in the positions of a declaration that the specification example does not show
    /// </summary>
    /// <param name="member">The member as written</param>
    /// <param name="expected">The member as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("    int[\n        ] _f;", "    int[] _f;", DisplayName = "Field")]
    [DataRow("    event Action<int[\n        ]> E;", "    event Action<int[]> E;", DisplayName = "Event")]
    [DataRow("    int[\n        ] N(int[,\n        ] a, int b)\n    {\n        return null;\n    }", "    int[] N(int[,] a, int b)\n    {\n        return null;\n    }", DisplayName = "Return type and parameter of a method")]
    [DataRow("    unsafe delegate\n        *<int, void> _f;", "    unsafe delegate*<int, void> _f;", DisplayName = "Function-pointer type of a field")]
    [DataRow("    unsafe void N(delegate\n        * unmanaged[Cdecl,\n        SuppressGCTransition]<int, void> a, int b)\n    {\n    }", "    unsafe void N(delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> a, int b)\n    {\n    }", DisplayName = "Function-pointer type of a parameter, whose list stays on one line")]
    [DataRow("    delegate int[\n        ] D();", "    delegate int[] D();", DisplayName = "Return type of a delegate")]
    [DataRow("    void N<T>()\n        where T : IEnumerable<int[\n        ]>\n    {\n    }", "    void N<T>()\n        where T : IEnumerable<int[]>\n    {\n    }", DisplayName = "Constraint")]
    [DataRow("    class D : List<int[\n        ]>;", "    class D : List<int[]>;", DisplayName = "Base type")]
    public void TypeInADeclarationIsJoinedWhereverItStands(string member, string expected)
    {
        AssertRuleResult(WrapInClass(member), WrapInClass(expected));
    }

    /// <summary>
    /// Verifies that a comment or a directive keeps the line break of its gap in a type inside an expression, that the other gaps are
    /// joined, and that a comment in a gap without a line break keeps none
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-034")]
    [DataRow("        var r = typeof(int[\n            // c\n            ]);", "        var r = typeof(int[\n            // c\n            ]);", DisplayName = "Comment on its own line between the brackets")]
    [DataRow("        var r = typeof(int[\n            , // c\n            ]);", "        var r = typeof(int[, // c\n            ]);", DisplayName = "Comment behind the comma of a rank specifier")]
    [DataRow("        var r = typeof(int[ /* c */\n            ]);", "        var r = typeof(int[ /* c */\n            ]);", DisplayName = "Block comment in front of the line break")]
    [DataRow("        var r = typeof(int[\n#if X\n#endif\n            ]);", "        var r = typeof(int[\n#if X\n#endif\n            ]);", DisplayName = "Conditional directives between the brackets")]
    [DataRow("        var r = typeof(int[ // c\n            ][\n            ]);", "        var r = typeof(int[ // c\n            ][]);", DisplayName = "Comment in another rank specifier")]
    [DataRow("        var r = (delegate // c\n            *\n            <int, void>)p;", "        var r = (delegate // c\n            *<int, void>)p;", DisplayName = "Comment in front of the asterisk")]
    [DataRow("        var r = (delegate\n            * unmanaged // c\n            <int, void>)p;", "        var r = (delegate* unmanaged // c\n            <int, void>)p;", DisplayName = "Comment behind unmanaged")]
    [DataRow("        var r = (delegate*\n#pragma warning disable CS0618\n            unmanaged\n            <int, void>)p;", "        var r = (delegate*\n#pragma warning disable CS0618\n            unmanaged<int, void>)p;", DisplayName = "Pragma directive")]
    [DataRow("        var r = (delegate /* c */ *\n            <int, void>)p;", "        var r = (delegate /* c */ *<int, void>)p;", DisplayName = "Block comment in a gap without a line break")]
    public void ACommentOrADirectiveKeepsTheLineBreakOfItsOwnGapAlone(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a comment or a directive in any gap between the brackets of the calling conventions keeps every line break there,
    /// while the line breaks of the other list and those outside the two lists are joined
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-INDENT-012")]
    [DataRow("        var r = (delegate*\n            unmanaged[ // c\n            Cdecl,\n            A]\n            <int, void>)p;", "        var r = (delegate* unmanaged[ // c\n                                     Cdecl,\n                                     A]<int, void>)p;", DisplayName = "Behind the opening bracket")]
    [DataRow("        var r = (delegate*\n            unmanaged[Cdecl,\n            A // c\n            ]\n            <int, void>)p;", "        var r = (delegate* unmanaged[Cdecl,\n                                     A // c\n                                     ]<int, void>)p;", DisplayName = "In front of the closing bracket")]
    [DataRow("        var r = (delegate*\n            unmanaged[Cdecl,\n#pragma warning disable CS0618\n            A,\n            B]\n            <int, void>)p;", "        var r = (delegate* unmanaged[Cdecl,\n#pragma warning disable CS0618\n                                     A,\n                                     B]<int, void>)p;", DisplayName = "Pragma directive")]
    [DataRow("        var r = (delegate* unmanaged[Cdecl, // c\n            A]<int,\n            int,\n            void>)p;", "        var r = (delegate* unmanaged[Cdecl, // c\n                                     A]<int, int, void>)p;", DisplayName = "Line breaks in the parameter list next to it")]
    [DataRow("        var r = (delegate* unmanaged[Cdecl,\n            A]<int, // c\n            void>)p;", "        var r = (delegate* unmanaged[Cdecl, A]<int, // c\n                                               void>)p;", DisplayName = "Line breaks in the calling conventions in front of it")]
    public void ACommentInAListOfAFunctionPointerTypeKeepsTheLineBreaksOfThatListAlone(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the exception: in a tuple and in the header of a <c>for</c> statement, a size does not keep its line break, and a comment
    /// in a list of a function-pointer type keeps the line break of its own gap alone
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("        var r = (new int[\n            3], 1);", "        var r = (new int[3], 1);", DisplayName = "Size in a tuple")]
    [DataRow("        for (var i = new int[\n            3]; i == null; i = null)\n        {\n        }", "        for (var i = new int[3]; i == null; i = null)\n        {\n        }", DisplayName = "Size in a for header")]
    [DataRow("        var r = ((delegate* unmanaged[Cdecl, // c\n            A,\n            B]<int, void>)p, 1);", "        var r = ((delegate* unmanaged[Cdecl, // c\n                                      A, B]<int, void>)p,\n                 1);", DisplayName = "Calling conventions in a tuple")]
    [DataRow("        var r = ((delegate*<int, // c\n            int,\n            void>)p, 1);", "        var r = ((delegate*<int, // c\n                            int, void>)p,\n                 1);", DisplayName = "Parameter list in a tuple")]
    [DataRow("        for (var i = (delegate* unmanaged[Cdecl, // c\n            A,\n            B]<int, void>)p; i == null; i = null)\n        {\n        }", "        for (var i = (delegate* unmanaged[Cdecl, // c\n                                          A, B]<int, void>)p;\n             i == null;\n             i = null)\n        {\n        }", DisplayName = "Calling conventions in a for header")]
    public void InATupleAndAForHeaderOnlyTheLineBreakOfTheCommentStays(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the other side of the size: a line break between brackets that hold a size stays
    /// </summary>
    /// <param name="statement">The statement with the line break</param>
    /// <param name="front">The text at the end of the line in front of the line break</param>
    /// <param name="behind">The text at the start of the line behind the line break</param>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [DataRow("        var r = new int[3\n            ];", "new int[3", "];", DisplayName = "Behind the size")]
    [DataRow("        var r = new int[3,\n            4];", "new int[3,", "4];", DisplayName = "Between two sizes")]
    [DataRow("        var r = stackalloc int[\n            3];", "stackalloc int[", "3];", DisplayName = "Size of a stackalloc")]
    public void ALineBreakBetweenBracketsThatHoldASizeStays(string statement, string front, string behind)
    {
        AssertLineBreakIsKept(WrapInMethod(statement), front, behind);
    }

    /// <summary>
    /// Verifies that the types a documentation comment names stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-102")]
    [Requirement("FMT-BREAK-100")]
    public void TypesInsideADocumentationCommentAreUnchanged()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// <see cref="M(int[
                                 /// ], System.ValueTuple{int,
                                 /// int})"/>
                                 /// </summary>
                                 void M(int[] a, (int, int) b)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Wraps statements in an unsafe method of a class
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    unsafe void M(object o, void* p)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class with the using directives the members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nclass C\n{{\n{members}\n}}";
    }

    #endregion // Methods
}