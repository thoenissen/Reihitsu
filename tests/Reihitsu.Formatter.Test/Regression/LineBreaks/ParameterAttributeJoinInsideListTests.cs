using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a parameter list whose only line break stood behind a parameter's attribute list: once the line-break
/// phase joins the attribute lists onto the parameter's line, the list is laid out on the lines its parameters have
/// (FMT-BREAK-062), and so is every list around a lambda that holds such a parameter list; a line break the phase keeps in the
/// parameter still gives one parameter per line
/// </summary>
[TestClass]
public class ParameterAttributeJoinInsideListTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Wraps the given members in a class. Every line that does not start with a directive is indented by one level
    /// </summary>
    /// <param name="members">The members, starting at column zero</param>
    /// <returns>The source text</returns>
    private static string InClass(string members)
    {
        var lines = members.Replace("\r\n", "\n")
                           .Split('\n')
                           .Select(line => line.Length == 0 || line.StartsWith('#') ? line : "    " + line);

        return $"class C\n{{\n{string.Join("\n", lines)}\n}}";
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: the parameter lists of a delegate, a record, a constructor, a method, and a local
    /// function, with the line break behind the attribute list of their first or a later parameter, behind the opening
    /// parenthesis, and with a blank line behind the attribute list, return to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void SpecExampleParameterListsReturnToOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             delegate void Del([A]
                                 int a, int b);

                             record R([property: A]
                                 int Id, int Other);

                             class C
                             {
                                 public C([A]
                                     int a, int b)
                                 {
                                 }

                                 void P([A]
                                     ref int a, int b)
                                 {
                                 }

                                 void Q(int a, [A]
                                     int b)
                                 {
                                 }

                                 void S(
                                     [A]
                                     int a, int b)
                                 {
                                 }

                                 void U([A]

                                     int a, int b)
                                 {
                                 }

                                 void M()
                                 {
                                     void L([A]
                                         int a, int b)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                delegate void Del([A] int a, int b);

                                record R([property: A] int Id, int Other);

                                class C
                                {
                                    public C([A] int a, int b)
                                    {
                                    }

                                    void P([A] ref int a, int b)
                                    {
                                    }

                                    void Q(int a, [A] int b)
                                    {
                                    }

                                    void S([A] int a, int b)
                                    {
                                    }

                                    void U([A] int a, int b)
                                    {
                                    }

                                    void M()
                                    {
                                        void L([A] int a, int b)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a lambda's parameter list, and the argument lists and the index list around the
    /// lambda, at every depth, return to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void SpecExampleLambdaAndTheListsAroundItReturnToOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M(Func<int, int> f, int b)
                                 {
                                 }

                                 int N(Func<int, int> f, int b)
                                 {
                                     return b;
                                 }

                                 int this[Func<int, int, int> f, int b] => b;

                                 void O(int y)
                                 {
                                     M(([A]
                                         int a) => a, y);
                                     M(z => N(([A]
                                         int a) => a, 1), y);
                                     Func<int, int, int> g = ([A]
                                         int a, int b) => a;
                                     var v = this[([A]
                                         int x, int z) => x, y];
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void M(Func<int, int> f, int b)
                                    {
                                    }

                                    int N(Func<int, int> f, int b)
                                    {
                                        return b;
                                    }

                                    int this[Func<int, int, int> f, int b] => b;

                                    void O(int y)
                                    {
                                        M(([A] int a) => a, y);
                                        M(z => N(([A] int a) => a, 1), y);

                                        Func<int, int, int> g = ([A] int a, int b) => a;
                                        var v = this[([A] int x, int z) => x, y];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a lambda's own <c>param:</c> or <c>typevar:</c> list, in front of its parameter list
    /// and in front of its return type, as the first and as a later argument, and an own list without a target or with
    /// <c>return:</c>, are all kept on the lambda's line, and the argument lists around the lambdas return to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-027")]
    public void SpecExampleLambdaOwnListsOfEveryTargetAreKeptOnTheLambdasLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M(Func<int, int> f, int b)
                                 {
                                 }

                                 void N(int b, Func<int, int> f)
                                 {
                                 }

                                 void O(int y)
                                 {
                                     M([param: A]
                                         (int a) => a, y);
                                     M([typevar: A]
                                         (int a) => a, y);
                                     M([param: A]
                                         int (int a) => a, y);
                                     N(y, [param: A]
                                         (int a) => a);
                                     M([A]
                                         (int a) => a, y);
                                     M([return: A]
                                         (int a) => a, y);
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void M(Func<int, int> f, int b)
                                    {
                                    }

                                    void N(int b, Func<int, int> f)
                                    {
                                    }

                                    void O(int y)
                                    {
                                        M([param: A] (int a) => a, y);
                                        M([typevar: A] (int a) => a, y);
                                        M([param: A] int (int a) => a, y);
                                        N(y, [param: A] (int a) => a);
                                        M([A] (int a) => a, y);
                                        M([return: A] (int a) => a, y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the case of FMT-BREAK-062 that the line breaks behind a lambda's own <c>param:</c> list and behind its list of
    /// another target are both removed, so the lambda and the argument list around it stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreaksBehindTwoOwnListsOfDifferentTargetsAreBothRemoved()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([param: A]
                                    [B]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([param: A] [B] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a line break between two attribute lists of one parameter, of one target that the
    /// merge joins or of different targets, and a line break inside a list that the merge drops, leave the parameter list on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void SpecExampleLineBreakBetweenTwoAttributeListsLeavesListOnOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class B : Attribute;

                             class D : Attribute;

                             record R([property: A]
                                 [B] int Id, int Other);

                             class C
                             {
                                 void P([A]
                                     [B] int x, int y)
                                 {
                                 }

                                 void Q([A] [B]
                                     int x, int y)
                                 {
                                 }

                                 void S([A,
                                     D] [B] int x, int y)
                                 {
                                 }

                                 void M(Func<int, int, int> f, int b)
                                 {
                                 }

                                 void N(int y)
                                 {
                                     M(([A]
                                         [B] int x, int z) => x, y);
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class D : Attribute;

                                record R([property: A] [B] int Id, int Other);

                                class C
                                {
                                    void P([A, B] int x, int y)
                                    {
                                    }

                                    void Q([A, B] int x, int y)
                                    {
                                    }

                                    void S([A, D, B] int x, int y)
                                    {
                                    }

                                    void M(Func<int, int, int> f, int b)
                                    {
                                    }

                                    void N(int y)
                                    {
                                        M(([A, B] int x, int z) => x, y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side of the condition: a line break inside an attribute list, a comment
    /// in the gap, and a line break between two parameters keep one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void SpecExampleLineBreakThatRemainsKeepsOneParameterPerLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A()
                                 {
                                 }

                                 public A(int a, int b)
                                 {
                                 }
                             }

                             class B : Attribute;

                             class C
                             {
                                 void P([A(1,
                                     2)] int a, int b)
                                 {
                                 }

                                 void Q([A,
                                     B] int a, int b)
                                 {
                                 }

                                 void R([A]
                                     int a,
                                     int b)
                                 {
                                 }

                                 void S([A] // c
                                     int a, int b)
                                 {
                                 }

                                 void T([A]
                                     /* c */ int a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A()
                                    {
                                    }

                                    public A(int a, int b)
                                    {
                                    }
                                }

                                class B : Attribute;

                                class C
                                {
                                    void P([A(1,
                                              2)] int a,
                                           int b)
                                    {
                                    }

                                    void Q([A,
                                            B] int a,
                                           int b)
                                    {
                                    }

                                    void R([A] int a,
                                           int b)
                                    {
                                    }

                                    void S([A] // c
                                           int a,
                                           int b)
                                    {
                                    }

                                    void T([A]
                                           /* c */ int a,
                                           int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the reported input: a method's parameter list whose only line break stands behind its first parameter's attribute
    /// list, and an argument list around a lambda whose parameter list has that line break, return to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ReportedInputReturnsToOneLine()
    {
        // Arrange
        var input = InClass("""
                            void P([A]
                                int a, int b)
                            {
                            }

                            void N(int y)
                            {
                                M(([A]
                                    int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void P([A] int a, int b)
                               {
                               }

                               void N(int y)
                               {
                                   M(([A] int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parameter list of an operator returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void OperatorParameterListReturnsToOneLine()
    {
        // Arrange
        var input = InClass("""
                            public static C operator +([A]
                                C a, C b)
                            {
                                return a;
                            }
                            """);
        var expected = InClass("""
                               public static C operator +([A] C a, C b)
                               {
                                   return a;
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parameter list of an abstract method, which has no body, returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void AbstractMethodParameterListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract void M([A]
                                     int a, int b);
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract void M([A] int a, int b);
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parameter list of an interface method returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void InterfaceMethodParameterListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 void M([A]
                                     int a, int b);
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    void M([A] int a, int b);
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parameter list of a partial method declaration returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void PartialMethodParameterListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             partial class C
                             {
                                 partial void M([A]
                                     int a, int b);
                             }
                             """;
        const string expected = """
                                partial class C
                                {
                                    partial void M([A] int a, int b);
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the primary constructor parameter list of a class returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ClassPrimaryConstructorParameterListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             class P([A]
                                 int a, int b);
                             """;
        const string expected = "class P([A] int a, int b);";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the primary constructor parameter list of a struct returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void StructPrimaryConstructorParameterListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             struct S([A]
                                 int a, int b);
                             """;
        const string expected = "struct S([A] int a, int b);";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the primary constructor parameter list of a record struct returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void RecordStructPrimaryConstructorParameterListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             record struct R([A]
                                 int a, int b);
                             """;
        const string expected = "record struct R([A] int a, int b);";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>params</c> parameter whose attribute list ends a line leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ParamsParameterBehindAttributeListReturnsToOneLine()
    {
        // Arrange
        var input = InClass("""
                            void M(int s, [A]
                                params int[] b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M(int s, [A] params int[] b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the receiver parameter of an extension method, whose <c>this</c> stands behind the attribute list, leaves
    /// its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ExtensionMethodReceiverBehindAttributeListReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             static class E
                             {
                                 static void M([A]
                                     this int a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    static void M([A] this int a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that parameters with default values leave their list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ParameterWithDefaultValueBehindAttributeListReturnsToOneLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                                int a = 1, int b = 2)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A] int a = 1, int b = 2)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute lists of two parameters of one list, each ending a line, leave the list of three parameters on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void TwoAttributedParametersReturnToOneLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                                int a, [A]
                                int b, int c)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A] int a, [A] int b, int c)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute list of the last of three parameters, ending a line, leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void LastParameterBehindAttributeListReturnsToOneLine()
    {
        // Arrange
        var input = InClass("""
                            void M(int a, int b, [A]
                                int c)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M(int a, int b, [A] int c)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the base argument list of a primary constructor that holds a lambda whose parameter list returns to one
    /// line stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void PrimaryConstructorBaseArgumentListAroundTheLambdaStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class D() : B(([A]
                                 int a) => a, 1);
                             """;
        const string expected = "class D() : B(([A] int a) => a, 1);";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a constructor initializer's argument list that holds a lambda whose parameter list returns to one line stays
    /// on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ConstructorInitializerArgumentListAroundTheLambdaStaysOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            public C(int a)
                                : this(([A]
                                    int a) => a, 1)
                            {
                            }
                            """);
        var expected = InClass("""
                               public C(int a)
                                   : this(([A] int a) => a, 1)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument lists of an object creation and of a target-typed object creation that hold a lambda whose
    /// parameter list returns to one line stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ObjectCreationArgumentListsAroundTheLambdaStayOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void M(int y)
                            {
                                var c = new D(([A]
                                    int a) => a, y);
                                D d = new(([A]
                                    int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void M(int y)
                               {
                                   var c = new D(([A] int a) => a, y);
                                   D d = new(([A] int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute join and a member-access join inside the same argument list, one in each element, leave the
    /// list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    [Requirement("FMT-BREAK-062")]
    public void AttributeJoinBesideMemberAccessJoinsLeavesListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(string s)
                            {
                                M(([A]
                                    int a) => a
                                    .ToString(), s
                                    .Length);
                            }
                            """);
        var expected = InClass("""
                               void N(string s)
                               {
                                   M(([A] int a) => a.ToString(), s.Length);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute join and the join of a parameter's type and name, in one parameter, leave the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void AttributeJoinBesideTypeAndNameJoinLeavesListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                                int
                                a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A] int a, int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda with an attribute list of its own, whose parameter list returns to one line, keeps that attribute
    /// list on its line, so the argument list around it returns to one line as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-027")]
    public void LambdaWithItsOwnAttributeListLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([X] ([A]
                                    int a, int b) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([X] ([A] int a, int b) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the attribute list, on its line, keeps the line break in the gap and one parameter
    /// per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void BlockCommentBehindTheAttributeListKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A] /* c */
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A] /* c */
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own between the attribute list and the parameter's type keeps the line
    /// break in the gap and one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void BlockCommentOnItsOwnLineInTheGapKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                                /* c */
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A]

                                      /* c */
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind the attribute list keeps the line break in the gap and one
    /// parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void DelimitedDocumentationCommentInTheGapKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A] /** c */
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A]

                                      /** c */
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment on a line of its own between the attribute list and the parameter's type
    /// keeps the line break in the gap and one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void DelimitedDocumentationCommentOnItsOwnLineInTheGapKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                                /** c */
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A]

                                      /** c */
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda whose parameter list returns to one line but whose block body spans several lines still spans
    /// several lines, so the argument list around it stays one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void LambdaWithABlockBodyKeepsTheArgumentListWrapped()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M(([A]
                                    int a) =>
                                {
                                    return a;
                                }, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M(([A] int a) =>
                                     {
                                         return a;
                                     },
                                     y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive with disabled text between the attribute list and the parameter's type keeps the
    /// line break in the gap and one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void DisabledTextInTheGapKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                            #if false
                                [B]
                            #endif
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A]
                               #if false
                                   [B]
                               #endif
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the attribute list and the parameter's type keeps the line break in the
    /// gap and one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void PragmaDirectiveInTheGapKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                            #pragma warning disable CS0168
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A]
                               #pragma warning disable CS0168
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive between two attribute lists of one parameter keeps both lists apart, unmerged, and
    /// one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void DirectiveBetweenTwoAttributeListsKeepsOneParameterPerLine()
    {
        // Arrange
        var input = InClass("""
                            void M([A]
                            #if true
                                [B]
                            #endif
                                int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void M([A]
                               #if true
                                      [B]
                               #endif
                                      int a,
                                      int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that line breaks inside an attribute argument list that the phase removes, behind its opening parenthesis and in
    /// front of its closing parenthesis, leave the parameter list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void LineBreaksRemovedInsideAttributeArgumentListLeaveListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void P([A(
                                1)] int a, int b)
                            {
                            }

                            void Q([A(1
                                )] int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void P([A(1)] int a, int b)
                               {
                               }

                               void Q([A(1)] int a, int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the case of FMT-BREAK-062 that a line break behind the opening bracket of an attribute list, also behind its
    /// target's colon, is joined and does not count, so the parameter list stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-068")]
    public void LineBreakBehindTheOpeningBracketIsJoinedAndLeavesTheListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void P([
                                A] int a, int b)
                            {
                            }

                            void Q([param:
                                A] int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void P([A] int a, int b)
                               {
                               }

                               void Q([param: A] int a, int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the case of FMT-BREAK-062 that a line break in front of the closing bracket of an attribute list, also behind an
    /// attribute argument list, is joined and does not count, so the parameter list stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-068")]
    public void LineBreakInFrontOfTheClosingBracketIsJoinedAndLeavesTheListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void P([A
                                ] int a, int b)
                            {
                            }

                            void Q([A(1)
                                ] int a, int b)
                            {
                            }
                            """);
        var expected = InClass("""
                               void P([A] int a, int b)
                               {
                               }

                               void Q([A(1)] int a, int b)
                               {
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda whose own attribute list targets <c>param</c>, with the line break behind that list, gets the list
    /// joined onto the lambda's line, and the argument list around the lambda returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    public void ParamTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([param: A]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([param: A] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda whose own attribute list targets <c>typevar</c>, with the line break behind that list, gets the
    /// list joined onto the lambda's line, and the argument list around the lambda returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    public void TypevarTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([typevar: A]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([typevar: A] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda with an explicit return type, whose own attribute list targets <c>param</c> and is followed by a
    /// line break, gets the list joined onto the lambda's line, and the argument list around the lambda returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    public void ParamTargetedAttributeListOfALambdaWithAnExplicitReturnTypeJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([param: A]
                                    int (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([param: A] int (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda in a later argument, as the middle and as the last argument, whose own attribute list targets
    /// <c>param</c> and is followed by a line break, gets the list joined, and the argument list returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    public void ParamTargetedAttributeListOfALambdaInALaterArgumentJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M(y, [param: A]
                                    (int a) => a);
                                M(y, [param: A]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M(y, [param: A] (int a) => a);
                                   M(y, [param: A] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda whose own attribute list has no target, with the line break behind that list, gets the list
    /// joined onto the lambda's line, and the argument list around the lambda returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-027")]
    public void UntargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([A]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([A] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda whose own attribute list targets <c>return</c>, with the line break behind that list, gets the list
    /// joined onto the lambda's line, and the argument list around the lambda returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-027")]
    public void ReturnTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([return: A]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([return: A] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda whose own attribute list targets <c>method</c>, with the line break behind that list, gets the list
    /// joined onto the lambda's line, and the argument list around the lambda returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-027")]
    public void MethodTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                M([method: A]
                                    (int a) => a, y);
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   M([method: A] (int a) => a, y);
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda in an index list, whose own attribute list targets <c>param</c> and is followed by a line break,
    /// gets the list joined, and the index list stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-062")]
    public void ParamTargetedAttributeListOfALambdaInAnIndexListJoinLeavesTheIndexListOnOneLine()
    {
        // Arrange
        var input = InClass("""
                            void N(int y)
                            {
                                var v = this[[param: A]
                                    (int a) => a, y];
                            }
                            """);
        var expected = InClass("""
                               void N(int y)
                               {
                                   var v = this[[param: A] (int a) => a, y];
                               }
                               """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}