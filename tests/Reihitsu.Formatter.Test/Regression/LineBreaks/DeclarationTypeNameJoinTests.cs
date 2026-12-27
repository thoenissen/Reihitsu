using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gap between a declaration's type and the name it declares: the line breaks and
/// the blank lines of the gap are removed in every declaration kind, only in front of the first declarator,
/// while a comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), each under LF and
/// CRLF line endings and on a second pass, and through the node-level entry points
/// </summary>
[TestClass]
public class DeclarationTypeNameJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the line break between the type and the name is joined in a field, an
    /// event field, a method, an indexer, a local of an explicit type and of <c>var</c> across a blank line, a
    /// <c>foreach</c> variable, a <c>catch</c> declaration, a declaration pattern, a deconstruction, a typed range
    /// variable, and a local function
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void SpecExampleEveryDeclarationKindJoinsItsTypeAndName()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Linq;

                             class C
                             {
                                 private int
                                     _f;

                                 public event Action
                                     E;

                                 public int
                                     Get()
                                 {
                                     return 1;
                                 }

                                 int
                                     this[int i] => i;

                                 void M(int[] xs, object o, (int, int) t)
                                 {
                                     int
                                         x = 1;
                                     var

                                         y = 2;
                                     foreach (var
                                         z in xs)
                                     {
                                     }
                                     try
                                     {
                                     }
                                     catch (Exception
                                         e)
                                     {
                                     }
                                     if (o is int
                                         i)
                                     {
                                     }
                                     var
                                         (a, b) = t;
                                     var q = from int
                                                 w in xs
                                             select w;
                                     int
                                         Local() => 1;
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    private int _f;

                                    public event Action E;

                                    public int Get()
                                    {
                                        return 1;
                                    }

                                    int this[int i] => i;

                                    void M(int[] xs, object o, (int, int) t)
                                    {
                                        int x = 1;
                                        var y = 2;

                                        foreach (var z in xs)
                                        {
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception e)
                                        {
                                        }

                                        if (o is int i)
                                        {
                                        }

                                        var (a, b) = t;
                                        var q = from int w in xs
                                                select w;
                                        int Local()
                                        {
                                            return 1;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: only the first declarator joins the type, a later declarator keeps its
    /// line, and a type that ends in <c>?</c> gets its space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-SPACE-021")]
    public void SpecExampleOnlyTheFirstDeclaratorJoins()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int
                                         x1 = 1,
                                         x2 = 2;
                                     int?
                                         n = null;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int x1 = 1,
                                            x2 = 2;
                                        int? n = null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line comment behind a method's type and a block comment behind a <c>foreach</c> variable's type refuse
    /// the input, and the first comment is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void CommentInTheGapOfAMethodAndAForeachVariableIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     Get()
                                 {
                                     return 1;
                                 }

                                 void M(int[] xs)
                                 {
                                     foreach (var /* c */
                                         z in xs)
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies the specification example: after the join, the accessor list of an auto-property joins the
    /// property's line in one pass, and each field the split creates from one declaration is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-STRUCT-021")]
    public void SpecExampleAutoPropertyAndSplitFieldsFollowTheJoinedHead()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 public int
                                     P { get; set; }

                                 private Dictionary<string, List<int>>
                                     _map1, _map2 = new();
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public int P { get; set; }

                                    private Dictionary<string, List<int>> _map1;
                                    private Dictionary<string, List<int>> _map2 = new();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a simple auto-property whose name and accessors stand on lines of their own below the type is
    /// joined and laid out on one line in a single pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-024")]
    public void AutoPropertyWithAccessorsOnTheirOwnLinesIsLaidOutOnOneLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                                     P
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int P { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>const</c> field and a fixed-size buffer join the name onto the line of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void ConstFieldAndFixedSizeBufferJoinTheirName()
    {
        // Arrange
        const string input = """
                             unsafe struct S
                             {
                                 private const int
                                     A = 1;

                                 public fixed int
                                     Buffer[4];
                             }
                             """;
        const string expected = """
                                unsafe struct S
                                {
                                    private const int A = 1;

                                    public fixed int Buffer[4];
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>const</c> local, a <c>ref</c> local, a <c>using</c> declaration, and an <c>
    /// await
    /// using
    /// </c> declaration join the name onto the line of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void ConstRefAndUsingLocalsJoinTheirName()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.IO;
                             using System.Threading.Tasks;

                             class C
                             {
                                 async Task M(int[] xs, Stream s, IAsyncDisposable d)
                                 {
                                     const int
                                         k = 1;
                                     ref int
                                         q = ref xs[0];
                                     using Stream
                                         u = s;
                                     await using IAsyncDisposable
                                         v = d;
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.IO;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M(int[] xs, Stream s, IAsyncDisposable d)
                                    {
                                        const int k = 1;
                                        ref int q = ref xs[0];
                                        using Stream u = s;
                                        await using IAsyncDisposable v = d;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the declaration of a <c>for</c> initializer, a <c>using</c> statement, and a <c>fixed</c>
    /// statement joins the name onto the line of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void ForUsingAndFixedStatementDeclarationsJoinTheirName()
    {
        // Arrange
        const string input = """
                             using System.IO;

                             class C
                             {
                                 unsafe void M(int[] xs, Stream s)
                                 {
                                     for (int
                                         i = 0; i < 3; i++)
                                     {
                                     }

                                     using (Stream
                                         t = s)
                                     {
                                     }

                                     fixed (int*
                                         p = xs)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.IO;

                                class C
                                {
                                    unsafe void M(int[] xs, Stream s)
                                    {
                                        for (int i = 0; i < 3; i++)
                                        {
                                        }

                                        using (Stream t = s)
                                        {
                                        }

                                        fixed (int* p = xs)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property, an indexer, and an event that implement an interface member explicitly join the
    /// first token of the explicit interface specifier onto the line of the type, and that an event declared with
    /// an accessor list joins its name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void ExplicitInterfaceMembersAndAnEventWithAccessorsJoinTheirName()
    {
        // Arrange
        const string input = """
                             using System;

                             interface I
                             {
                                 int P { get; }

                                 int this[int i] { get; }

                                 event Action E;
                             }

                             class C : I
                             {
                                 int
                                     I.P => 1;

                                 int
                                     I.this[int i] => i;

                                 event Action
                                     I.E
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }

                                 public event Action
                                     F
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                interface I
                                {
                                    int P { get; }

                                    int this[int i] { get; }

                                    event Action E;
                                }

                                class C : I
                                {
                                    int I.P => 1;

                                    int I.this[int i] => i;

                                    event Action I.E
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }

                                    public event Action F
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a generic method, a method with a <c>ref</c> return, a partial method without a body, an
    /// abstract method, and an explicit interface implementation join the name, or the first token of the explicit
    /// interface specifier, onto the line of the return type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void MethodsOfEveryShapeJoinTheirName()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int M();
                             }

                             abstract partial class C : I
                             {
                                 private int _x;

                                 public T
                                     G<T>()
                                 {
                                     return default;
                                 }

                                 public ref int
                                     R()
                                 {
                                     return ref _x;
                                 }

                                 partial void
                                     P();

                                 public abstract int
                                     A();

                                 int
                                     I.M()
                                 {
                                     return 1;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int M();
                                }

                                abstract partial class C : I
                                {
                                    private int _x;

                                    public T G<T>()
                                    {
                                        return default;
                                    }

                                    public ref int R()
                                    {
                                        return ref _x;
                                    }

                                    partial void P();

                                    public abstract int A();

                                    int I.M()
                                    {
                                        return 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a local function with a modifier and one with an attribute list join the name onto the line of
    /// the return type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void LocalFunctionsWithAModifierAndAnAttributeJoinTheirName()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M()
                                 {
                                     static int
                                         L1()
                                     {
                                         return 1;
                                     }

                                     [Obsolete]
                                     int
                                         L2()
                                     {
                                         return 2;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        static int L1()
                                        {
                                            return 1;
                                        }

                                        [Obsolete]
                                        int L2()
                                        {
                                            return 2;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delegate joins its name, and that an operator, a checked operator, an instance compound
    /// assignment operator, and an explicit interface implementation of an operator join the <c>operator</c>
    /// keyword or the first token of the explicit interface specifier onto the line of the return type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void DelegateAndOperatorsJoinTheReturnTypeAndTheTokenBehindIt()
    {
        // Arrange
        const string input = """
                             delegate int
                                 D();

                             interface I<T>
                                 where T : I<T>
                             {
                                 static abstract T operator +(T a, T b);
                             }

                             class C : I<C>
                             {
                                 public static C
                                     operator -(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static C
                                     operator checked -(C a, C b)
                                 {
                                     return a;
                                 }

                                 public void
                                     operator +=(int x)
                                 {
                                 }

                                 static C
                                     I<C>.operator +(C a, C b)
                                 {
                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                delegate int D();

                                interface I<T>
                                    where T : I<T>
                                {
                                    static abstract T operator +(T a, T b);
                                }

                                class C : I<C>
                                {
                                    public static C operator -(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static C operator checked -(C a, C b)
                                    {
                                        return a;
                                    }

                                    public void operator +=(int x)
                                    {
                                    }

                                    static C I<C>.operator +(C a, C b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>ref</c> loop variable, the loop variable of an <c>await foreach</c> statement, and the
    /// deconstructed loop variables of a <c>foreach</c> statement join onto the line of their type or <c>var</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void ForEachVariantsJoinTheirLoopVariable()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;
                             using System.Threading.Tasks;

                             class C
                             {
                                 async Task M(int[] xs, IAsyncEnumerable<int> s, (int, int)[] ps)
                                 {
                                     foreach (ref var
                                         x in xs.AsSpan())
                                     {
                                     }

                                     await foreach (var
                                         y in s)
                                     {
                                     }

                                     foreach (var
                                         (p, q) in ps)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M(int[] xs, IAsyncEnumerable<int> s, (int, int)[] ps)
                                    {
                                        foreach (ref var x in xs.AsSpan())
                                        {
                                        }

                                        await foreach (var y in s)
                                        {
                                        }

                                        foreach (var (p, q) in ps)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a declaration expression in an argument and one inside a deconstructing tuple join the
    /// designation onto the line of the type, inside a list element as anywhere else
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-015")]
    public void DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M((int, int) t)
                                 {
                                     N(out int
                                         x);
                                     (int
                                         c, int d) = t;
                                 }

                                 void N(out int x)
                                 {
                                     x = 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M((int, int) t)
                                    {
                                        N(out int x);

                                        (int c, int d) = t;
                                    }

                                    void N(out int x)
                                    {
                                        x = 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the declaration pattern of a <c>case</c> label and of a switch expression arm joins its
    /// designation onto the line of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void DeclarationPatternsInACaseLabelAndASwitchArmJoinTheirDesignation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(object o)
                                 {
                                     switch (o)
                                     {
                                         case int
                                             i:
                                             return i;
                                     }

                                     return o switch
                                            {
                                                string
                                                    s => s.Length,
                                                _ => 0,
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(object o)
                                    {
                                        switch (o)
                                        {
                                            case int i:
                                                return i;
                                        }

                                        return o switch
                                               {
                                                   string s => s.Length,
                                                   _ => 0,
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a declaration pattern inside a property pattern, a positional pattern, a pattern combinator,
    /// and a list pattern joins its designation onto the line of the type, and that the property, positional, and
    /// list pattern, whose only line break was that one, still get one subpattern per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-022")]
    public void DeclarationPatternsInsideOtherPatternsJoinTheirDesignation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(string s, (int, int) t, object o, int[] xs)
                                 {
                                     var a = s is { Length: int
                                         n };
                                     var b = t is (int
                                         x, int y);
                                     var c = o is int
                                         i and > 0;
                                     var d = xs is [int
                                         f, ..];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(string s, (int, int) t, object o, int[] xs)
                                    {
                                        var a = s is
                                                  {
                                                      Length: int n
                                                  };
                                        var b = t is (
                                                         int x,
                                                         int y
                                                     );
                                        var c = o is int i and > 0;
                                        var d = xs is [
                                                          int f,
                                                          ..
                                                      ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>var</c> pattern joins a single designation and a parenthesized designation onto the line
    /// of <c>var</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-SPACE-024")]
    public void VarPatternsJoinTheirDesignation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, (int, int) t)
                                 {
                                     var a = o is var
                                         v;
                                     var b = t is var
                                         (p, q);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, (int, int) t)
                                    {
                                        var a = o is var v;
                                        var b = t is var (p, q);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the typed range variable of a <c>join</c> clause joins its name onto the line of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void TypedRangeVariableOfAJoinClauseJoinsItsName()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys)
                                 {
                                     var q = from x in xs
                                             join int
                                                 y in ys on x equals y
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys)
                                    {
                                        var q = from x in xs
                                                join int y in ys on x equals y
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type that ends in <c>]</c>, <c>&gt;</c>, <c>*</c>, or <c>)</c> is joined with its name and
    /// gets one space in front of it, as the same declaration written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-031")]
    [Requirement("FMT-SPACE-021")]
    public void TypesThatEndInABracketAnAngleBracketAPointerOrAParenthesisAreSpacedFromTheName()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 public List<int>
                                     M()
                                 {
                                     return null;
                                 }

                                 unsafe void N(int[] xs)
                                 {
                                     int[]
                                         a = xs;
                                     int*
                                         p = null;

                                     (int, int)
                                         L()
                                     {
                                         return (1, 2);
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public List<int> M()
                                    {
                                        return null;
                                    }

                                    unsafe void N(int[] xs)
                                    {
                                        int[] a = xs;
                                        int* p = null;

                                        (int, int) L()
                                        {
                                            return (1, 2);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a verbatim identifier joined onto the line of its type is written with one space in front of
    /// it, not glued to the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-031")]
    [Requirement("FMT-SPACE-021")]
    public void VerbatimIdentifierIsSpacedFromTheType()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int
                                         @class = 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int @class = 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that blank lines between a method's return type and its name go with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void BlankLinesBehindAMethodsTypeGoWithTheJoin()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int


                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int Get()
                                    {
                                        return 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the designation behind a list pattern stands behind a pattern that is no type, so its gap is not
    /// this requirement's but FMT-BREAK-067's, which joins it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-067")]
    public void DesignationBehindAListPatternJoinsThePattern()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     if (xs is [1]
                                         f)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        if (xs is [1] f)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that of three declarators of a local, only the first joins the type, and the second and third keep
    /// their lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void LaterDeclaratorsOfALocalKeepTheirLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int
                                         a,
                                         b,
                                         c;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int a,
                                            b,
                                            c;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that only the first declarator of an event field and of a <c>using</c> statement joins the type, and
    /// that the later declarator keeps its line, while a <c>for</c> header joins every line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-056")]
    public void LaterDeclaratorsOfAnEventFieldAndAUsingStatementKeepTheirLinesAndThoseOfAForInitializerDoNot()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.IO;

                             class C
                             {
                                 public event Action
                                     A,
                                     B;

                                 void M(Stream x, Stream y)
                                 {
                                     for (int
                                         i = 0,
                                         j = 0; i < 3; i++)
                                     {
                                     }

                                     using (Stream
                                         e = x,
                                         f = y)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.IO;

                                class C
                                {
                                    public event Action A,
                                        B;

                                    void M(Stream x, Stream y)
                                    {
                                        for (int i = 0, j = 0; i < 3; i++)
                                        {
                                        }

                                        using (Stream e = x,
                                            f = y)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies both sides of the trivia condition: a gap without trivia is joined, and a gap with a line comment refuses the
    /// input instead of keeping its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void BareGapIsJoinedAndAGapWithACommentIsUnsupported()
    {
        // Arrange
        const string bareInput = """
                                 class C
                                 {
                                     public int
                                         A()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;
        const string bareExpected = """
                                    class C
                                    {
                                        public int A()
                                        {
                                            return 1;
                                        }
                                    }
                                    """;
        const string commentInput = """
                                    class C
                                    {
                                        public int // c
                                            B()
                                        {
                                            return 2;
                                        }
                                    }
                                    """;

        // Act & Assert
        AssertRuleResult(bareInput, bareExpected);
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, commentInput, "// c");
    }

    /// <summary>
    /// Verifies that a block comment behind the type on the type's line refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void BlockCommentOnTheLineOfTheTypeIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int /* c */
                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own between the type and the name refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void BlockCommentOnItsOwnLineIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                                     /* c */
                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment on a line of its own between the type and the name refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void DelimitedDocumentationCommentOnItsOwnLineIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                                     /** c */
                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "/** c */");
    }

    /// <summary>
    /// Verifies that a single-line documentation comment on a line of its own between the type and the name refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void SingleLineDocumentationCommentOnItsOwnLineIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                                     /// <summary>c</summary>
                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "/// <summary>c</summary>");
    }

    /// <summary>
    /// Verifies that an <c>#if</c> group between the type and the name refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void ConditionalGroupIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                             #if X
                             #endif
                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "#if X");
    }

    /// <summary>
    /// Verifies that an <c>#if</c> group whose disabled text stands between the type and the name refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void ConditionalGroupWithDisabledTextIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                             #if false
                                     disabled
                             #endif
                                     Get()
                                 {
                                     return 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "#if false");
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the type and the name refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void PragmaDirectiveIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                             #pragma warning disable CS0168
                                     Get()
                                 {
                                     return 1;
                                 }
                             #pragma warning restore CS0168
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "#pragma warning disable CS0168");
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between a local's type and its name refuses the input with the reason of the gap,
    /// which FMT-UNSUP-004 does not give for a directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void PragmaDirectiveBehindTheTypeOfALocalIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int
                             #pragma warning disable CS0219
                                         x = 1;
                             #pragma warning restore CS0219
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "#pragma warning disable CS0219");
    }

    /// <summary>
    /// Verifies that an <c>#if</c> group between the type and the name of a field with one declarator refuses the input with the
    /// reason of the gap, which FMT-UNSUP-010 does not give for a field with one declarator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void ConditionalGroupBehindTheTypeOfAFieldWithOneDeclaratorIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int
                             #if X
                             #endif
                                     _f;
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "#if X");
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between a local's type and its name refuses the input, as every
    /// comment inside a variable declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-004")]
    public void CommentOnItsOwnLineBehindTheTypeOfALocalIsRefused()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int
                                         // c
                                         x = 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(VariableDeclarationCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies that a comment between the type and the name refuses the input in a delegate, an indexer, an operator, a
    /// declaration pattern, and a <c>catch</c> declaration, as in a method, and the first comment is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-UNSUP-017")]
    public void CommentsInTheGapOfEveryOtherDeclarationKindAreUnsupported()
    {
        // Arrange
        const string input = """
                             using System;

                             delegate int // c
                                 D();

                             class C
                             {
                                 int // c
                                     this[int i] => i;

                                 public static C // c
                                     operator +(C a, C b)
                                 {
                                     return a;
                                 }

                                 void M(object o)
                                 {
                                     if (o is int /* c */
                                         i)
                                     {
                                     }

                                     try
                                     {
                                     }
                                     catch (Exception // c
                                         e)
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies that formatting a property of a tree through <see cref="ReihitsuFormatter.FormatNode"/>, as a code fix formats a
    /// detached member, joins the name onto the line of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void FormatNodeJoinsTheTypeAndTheNameOfAProperty()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings("class C\n{\n    int\n        P\n        => 1;\n}", endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual("    int P => 1;",
                            result.ToFullString().TrimEnd('\r', '\n'),
                            $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> joins the name of the target method onto the line of
    /// its type, and leaves the same gap of the method behind the target as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public async Task FormatNodeInDocumentAsyncJoinsTheTypeAndTheNameOfTheTargetMethodOnly()
    {
        const string input = """
                             class C
                             {
                                 public int
                                     Get()
                                 {
                                     return 1;
                                 }

                                 public int
                                     Other()
                                 {
                                     return 2;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int Get()
                                    {
                                        return 1;
                                    }

                                    public int
                                        Other()
                                    {
                                        return 2;
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root?.DescendantNodes().OfType<MethodDeclarationSyntax>().First();

                Assert.IsNotNull(target);

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                target,
                                                                                cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                resultText,
                                $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}