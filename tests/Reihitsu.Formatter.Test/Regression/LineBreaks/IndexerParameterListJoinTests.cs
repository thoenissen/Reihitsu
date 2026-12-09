using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of an indexer's wrapped parameter list onto one line (FMT-BREAK-058): every indexer
/// joins a list whose parameters start on different lines, in one pass, unless a parameter still spans lines once the
/// line-break phase has joined it, or a comment, a directive, or disabled text stands between the brackets; every other
/// parameter list keeps one parameter per line
/// </summary>
[TestClass]
public class IndexerParameterListJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the first specification example: wrapped parameter lists of expression-bodied indexers, of indexers with an
    /// accessor list, and of explicit interface implementations are joined, also across a blank line and from a leading
    /// comma, while the methods keep one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void SpecificationExampleWrappedIndexerListsAreJoinedWhileMethodsKeepOneParameterPerLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a,
                                          int b] { get; }

                                 int this[long a,

                                          long b] { get; set; }

                                 void M(int a,
                                        int b);
                             }

                             class C : I
                             {
                                 int this[byte a
                                          , byte b] => a;

                                 int this[
                                     short a,
                                     short b
                                     ]
                                 {
                                     get => a;
                                     set
                                     {
                                     }
                                 }

                                 int I.this[int a,
                                            int b] => a;

                                 int I.this[long a,
                                            long b]
                                 {
                                     get => 1;
                                     set
                                     {
                                     }
                                 }

                                 void M(int a,
                                        int b)
                                 {
                                 }

                                 void I.M(int a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a, int b] { get; }

                                    int this[long a, long b] { get; set; }

                                    void M(int a,
                                           int b);
                                }

                                class C : I
                                {
                                    int this[byte a, byte b] => a;

                                    int this[short a, short b]
                                    {
                                        get => a;
                                        set
                                        {
                                        }
                                    }

                                    int I.this[int a, int b] => a;

                                    int I.this[long a, long b]
                                    {
                                        get => 1;
                                        set
                                        {
                                        }
                                    }

                                    void M(int a,
                                           int b)
                                    {
                                    }

                                    void I.M(int a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second specification example: a parameter that spans lines, a comment, and a directive inside the list
    /// keep it one parameter per line, while a wrap inside a parameter that the phase joins and a comment in front of the
    /// opening bracket do not keep the list from being joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void SpecificationExampleSpanningParameterCommentAndDirectiveKeepTheListWhileOtherWrapsDoNot()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int this[int a,
                                          string s = """
                                              x
                                              """] => a;

                                 int this[long a, // a
                                          long b] => 1;

                                 int this[short a /* a */,
                                          short b] => 1;

                                 int this[byte a,
                             #if DEBUG
                                          byte b
                             #else
                                          int b
                             #endif
                                          ] => 1;

                                 int this[uint
                                              a,
                                          uint b = 1] => 1;

                                 int this /* c */ [ulong a,
                                                   ulong b] => 1;
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int this[int a,
                                             string s = """
                                                        x
                                                        """] => a;

                                    int this[long a, // a
                                             long b] => 1;

                                    int this[short a /* a */,
                                             short b] => 1;

                                    int this[byte a,
                                #if DEBUG
                                             byte b
                                #else
                                             int b
                                #endif
                                             ] => 1;

                                    int this[uint a, uint b = 1] => 1;

                                    int this /* c */ [ulong a, ulong b] => 1;
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the third specification example: a line break inside a parameter that the phase joins — a member-access link
    /// or the line break behind an attribute list — does not keep the list from being joined, in one pass, while a line break
    /// the phase keeps inside a parameter — a binary operator wrap, a tuple type, or an attribute list over several lines —
    /// keeps one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    [Requirement("FMT-PIPE-004")]
    public void SpecificationExampleLineBreakInsideAParameterThatThePhaseJoinsDoesNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class B : Attribute;

                             class C
                             {
                                 int this[byte a, byte b = byte
                                              .MaxValue] => 1;

                                 int this[[A]
                                          ushort a, ushort b] => 1;

                                 int this[sbyte a, [A]
                                              [B]
                                              int b] => 1;

                                 int this[decimal a, int b = 1, int c = int
                                              .MaxValue] => 1;

                                 int this[short a, short b = 1 +
                                              2] => 1;

                                 int this[long a, (int X,
                                                   int Y) b] => 1;

                                 int this[uint a, [A,
                                                   B] uint b] => 1;
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    int this[byte a, byte b = byte.MaxValue] => 1;

                                    int this[[A] ushort a, ushort b] => 1;

                                    int this[sbyte a, [A, B] int b] => 1;

                                    int this[decimal a, int b = 1, int c = int.MaxValue] => 1;

                                    int this[short a,
                                             short b = 1
                                                       + 2] => 1;

                                    int this[long a,
                                             (int X,
                                              int Y) b] => 1;

                                    int this[uint a,
                                             [A,
                                              B] uint b] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the fourth specification example: the indexer of an extension block and both parts of a partial indexer are
    /// joined like any other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void SpecificationExampleExtensionBlockAndPartialIndexersAreJoined()
    {
        // Arrange
        const string input = """
                             static class E
                             {
                                 extension(string s)
                                 {
                                     public int this[int a,
                                                     int b] => a;
                                 }
                             }

                             partial class P
                             {
                                 public partial int this[int a,
                                                         int b] { get; }

                                 public partial int this[int a,
                                                         int b] => a;
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(string s)
                                    {
                                        public int this[int a, int b] => a;
                                    }
                                }

                                partial class P
                                {
                                    public partial int this[int a, int b] { get; }

                                    public partial int this[int a, int b] => a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15));
    }

    /// <summary>
    /// Verifies that a member-access link wrapped inside a <c>nameof</c> default value, which the phase joins, does not keep
    /// the list from being joined in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    [Requirement("FMT-PIPE-004")]
    public void MemberAccessLinkWrappedInsideANameofDefaultValueDoesNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[byte a, string b = nameof(System
                                              .String)] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[byte a, string b = nameof(System.String)] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two attribute lists on one line, wrapped from their parameter, do not keep the list from being joined
    /// in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    [Requirement("FMT-PIPE-004")]
    public void AttributeListsOnOneLineWrappedFromTheirParameterDoNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class B : Attribute;

                             class C
                             {
                                 int this[ulong a, [A] [B]
                                              int b] => 1;
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    int this[ulong a, [A, B] int b] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a default value wrapped behind its <c>=</c>, in a list also wrapped between its parameters, does not
    /// keep the list from being joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void DefaultValueWrappedBehindItsEqualsSignDoesNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[long a,
                                          long b =
                                              1] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[long a, long b = 1] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional default value that the phase keeps over several lines keeps the list one parameter per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void ConditionalDefaultValueThatStaysOverSeveralLinesKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[short a, short b = true ?
                                              1 : 2] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[short a,
                                             short b = true
                                                           ? 1
                                                           : 2] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member-access default value that still spans lines once the phase has joined its first link keeps the
    /// list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void MemberAccessDefaultValueThatStillSpansLinesKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[ushort a, int b = System
                                              .Int32
                                              .MaxValue] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[ushort a,
                                             int b = System.Int32
                                                           .MaxValue] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list with three parameters, each on its own line, is joined, whether the commas end the lines or start
    /// them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void ThreeParametersOnLinesOfTheirOwnAreJoined()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[int a,
                                          int b,
                                          int c] => a;

                                 int this[long a
                                          , long b
                                          , long c] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int a, int b, int c] => a;

                                    int this[long a, long b, long c] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the indexers of a struct, a record, a record struct, a nested class, and an abstract class are joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void IndexersOfEveryKindOfContainerAreJoined()
    {
        // Arrange
        const string input = """
                             struct S
                             {
                                 int this[int a,
                                          int b] => a;
                             }

                             record Rc
                             {
                                 int this[int a,
                                          int b] => a;
                             }

                             record struct Rs
                             {
                                 int this[int a,
                                          int b] => a;
                             }

                             class Outer
                             {
                                 class Inner
                                 {
                                     int this[int a,
                                              int b] => a;
                                 }
                             }

                             abstract class Ab
                             {
                                 public abstract int this[int a,
                                                          int b] { get; set; }
                             }
                             """;
        const string expected = """
                                struct S
                                {
                                    int this[int a, int b] => a;
                                }

                                record Rc
                                {
                                    int this[int a, int b] => a;
                                }

                                record struct Rs
                                {
                                    int this[int a, int b] => a;
                                }

                                class Outer
                                {
                                    class Inner
                                    {
                                        int this[int a, int b] => a;
                                    }
                                }

                                abstract class Ab
                                {
                                    public abstract int this[int a, int b] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parameter lists of a delegate, a record, a constructor, an operator, a local function, a lambda, and
    /// an anonymous method keep one parameter per line, also inside the accessor of an indexer whose own list is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void OtherParameterListsKeepOneParameterPerLineNextToAJoinedIndexer()
    {
        // Arrange
        const string input = """
                             using System;

                             delegate int D(int a,
                                            int b);

                             record R(int A,
                                      int B);

                             class C
                             {
                                 C(int a,
                                   int b)
                                 {
                                 }

                                 public static C operator +(C a,
                                                            C b)
                                 {
                                     return a;
                                 }

                                 int this[int a,
                                          int b]
                                 {
                                     get
                                     {
                                         int Local(int x,
                                                   int y)
                                         {
                                             return x;
                                         }

                                         Func<int, int, int> f = (int x,
                                                                  int y) => x;

                                         Func<int, int, int> g = delegate (int x,
                                                                           int y)
                                                                 {
                                                                     return x;
                                                                 };

                                         return Local(a, b) + f(a, b) + g(a, b);
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                delegate int D(int a,
                                               int b);

                                record R(int A,
                                         int B);

                                class C
                                {
                                    C(int a,
                                      int b)
                                    {
                                    }

                                    public static C operator +(C a,
                                                               C b)
                                    {
                                        return a;
                                    }

                                    int this[int a, int b]
                                    {
                                        get
                                        {
                                            int Local(int x,
                                                      int y)
                                            {
                                                return x;
                                            }

                                            Func<int, int, int> f = (int x,
                                                                     int y) => x;

                                            Func<int, int, int> g = delegate (int x,
                                                                              int y)
                                                                    {
                                                                        return x;
                                                                    };

                                            return Local(a, b) + f(a, b) + g(a, b);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a get-only accessor list behind a wrapped parameter list becomes an expression body on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void GetOnlyIndexerWithAWrappedListBecomesAOneLineExpressionBodiedIndexer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private readonly int[] _values = new int[3];

                                 public int this[int first,
                                                 int second]
                                 {
                                     get => _values[first];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private readonly int[] _values = new int[3];

                                    public int this[int first, int second] => _values[first];
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that blank lines behind the opening bracket and in front of the closing bracket go with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void BlankLinesBehindTheOpeningAndInFrontOfTheClosingBracketGoWithTheJoin()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[

                                     int a,
                                     int b] => a;

                                 int this[long a,
                                          long b

                                     ] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int a, int b] => a;

                                    int this[long a, long b] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the closing bracket, outside the list, does not keep the list from being
    /// joined, and stays behind the bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void LineCommentBehindTheClosingBracketDoesNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[int a,
                                          int b] // c
                                 {
                                     get => a;
                                     set
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int a, int b] // c
                                    {
                                        get => a;
                                        set
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the closing bracket, outside the list, does not keep the list from being joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void BlockCommentBehindTheClosingBracketDoesNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[long a,
                                          long b] /* c */
                                 {
                                     get => 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[long a, long b] /* c */
                                    {
                                        get => 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment between <c>this</c> and the opening bracket, outside the list, does not keep the
    /// list from being joined, while the bracket stays on the line behind the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void LineCommentInFrontOfTheOpeningBracketDoesNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this // c
                                 [short a,
                                  short b] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this // c
                                        [short a, short b] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive and disabled text in front of the opening bracket, outside the list, do not keep the active
    /// list from being joined, and that the disabled list stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void DirectiveAndDisabledTextInFrontOfTheOpeningBracketDoNotKeepTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this
                             #if DEBUG
                                 [byte a,
                                  byte b] => 1;
                             #else
                                 [byte a,
                                  byte b] => 2;
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this
                                #if DEBUG
                                    [byte a,
                                     byte b] => 1;
                                #else
                                        [byte a, byte b] => 2;
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the opening bracket keeps the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void BlockCommentBehindTheOpeningBracketKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[/* c */int a,
                                          int b] => a;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the opening bracket keeps the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void LineCommentBehindTheOpeningBracketKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[ // c
                                     int a,
                                     int b] => a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[ // c
                                             int a,
                                             int b] => a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind a comma, on the comma's line, keeps the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void BlockCommentBehindACommaKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[sbyte a, /* c */
                                          sbyte b] => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a block comment in front of the closing bracket keeps the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void BlockCommentInFrontOfTheClosingBracketKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[byte a,
                                          byte b /* c */] => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a block comment inside a parameter, in a gap the join would not cross, keeps the list one parameter per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void BlockCommentInsideAParameterKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[int /* c */ a,
                                          int b] => a;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line comment on a line of its own between two parameters keeps the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void LineCommentOnALineOfItsOwnBetweenParametersKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[long a,

                                          // own line
                                          long b] => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a pragma directive between two parameters keeps the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void PragmaDirectiveBetweenParametersKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[ulong a,
                             #pragma warning disable CS0168
                                          ulong b] => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a conditional directive without disabled text between two parameters keeps the list one parameter per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void ConditionalDirectiveWithoutDisabledTextBetweenParametersKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[char a,
                             #if DEBUG
                             #endif
                                          char b] => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a fully inactive conditional block, whose disabled text holds a parameter, between two parameters keeps
    /// the list one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void InactiveConditionalBlockBetweenParametersKeepsTheListSplit()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[int a,
                             #if false
                                          int x,
                             #endif
                                          int b] => a;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind the opening bracket keeps the list one parameter per line, in
    /// every documentation mode
    /// (where it is parsed as documentation, the comment itself is placed as the formatter places it today; the list is not
    /// joined in any mode)
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindTheOpeningBracketKeepsTheListSplit(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[/** d */ int a,
                                          int b] => a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[
                                             /** d */ int a,
                                             int b] => a;
                                }
                                """;
        const string expectedWithoutDocumentation = """
                                                    class C
                                                    {
                                                        int this[/** d */int a,
                                                                 int b] => a;
                                                    }
                                                    """;

        // Act & Assert
        AssertRuleResult(input, documentationMode == DocumentationMode.None ? expectedWithoutDocumentation : expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a comma keeps the list one parameter per line, in every
    /// documentation mode
    /// (where it is parsed as documentation, the comment itself is placed as the formatter places it today; the list is not
    /// joined in any mode)
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindACommaKeepsTheListSplit(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[short a, /** d */
                                          short b] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[short a,

                                             /** d */
                                             short b] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, documentationMode == DocumentationMode.None ? null : expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a parameter on its line keeps the list one parameter per
    /// line, in every documentation mode
    /// (where it is parsed as documentation, the comment itself is placed as the formatter places it today; the list is not
    /// joined in any mode)
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentInFrontOfAParameterKeepsTheListSplit(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[ushort a,
                                          /** d */ ushort b] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[ushort a,

                                             /** d */ ushort b] => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, documentationMode == DocumentationMode.None ? null : expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that a list on one line that holds a comment stays on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void OneLineListWithACommentStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[uint a /* c */, uint b] => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that formatting a detached indexer through <see cref="ReihitsuFormatter.FormatNode"/> joins its wrapped
    /// parameter list like the document entry point does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public void FormatNodeJoinsTheWrappedListOfADetachedIndexer()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings("class C\n{\n    int this[int a,\n             int b] => a;\n}", endOfLine), cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<IndexerDeclarationSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual("    int this[int a, int b] => a;", result.ToFullString().TrimEnd('\r', '\n'), $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Threading.CancellationToken)"/> joins the wrapped parameter list of the
    /// target indexer and leaves the list of the indexer behind the target as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-058")]
    public async Task FormatNodeInDocumentAsyncJoinsTheWrappedListOfTheTargetIndexerOnly()
    {
        const string input = """
                             class C
                             {
                                 int this[int a,
                                          int b] => a;

                                 int this[long a,
                                          long b] => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int a, int b] => a;

                                    int this[long a,
                                             long b] => 1;
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root?.DescendantNodes().OfType<IndexerDeclarationSyntax>().First();

                Assert.IsNotNull(target);

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine), resultText, $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Creates the parse options of a fixture with the given documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode</param>
    /// <returns>The parse options</returns>
    private static CSharpParseOptions CreateParseOptions(DocumentationMode documentationMode)
    {
        return CSharpParseOptions.Default.WithDocumentationMode(documentationMode);
    }

    #endregion // Methods
}