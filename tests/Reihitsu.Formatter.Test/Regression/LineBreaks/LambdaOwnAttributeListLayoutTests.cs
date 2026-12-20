using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the attribute lists of a lambda itself, in front of its parameter list: every such list stays on the
/// lambda's line whatever its specifier and whatever the lambda's body (FMT-BREAK-027), a line break written behind it is removed
/// unless a comment, a directive, or disabled text keeps it, the lambda is then an element on one line of every list that holds
/// it (FMT-BREAK-013, FMT-BREAK-062), and the lambda's own lists of one target are merged and never split (FMT-STRUCT-029)
/// </summary>
[TestClass]
public class LambdaOwnAttributeListLayoutTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The declarations every fixture of a method body uses
    /// </summary>
    private const string Prefix = """
                                  using System;

                                  class A : Attribute;

                                  class B : Attribute;

                                  class C
                                  {
                                      void M()
                                      {

                                  """;

    /// <summary>
    /// The end of every fixture of a method body
    /// </summary>
    private const string Suffix = """

                                      }
                                  }
                                  """;

    /// <summary>
    /// The expected output of the fixtures that place an attributed lambda in every parent
    /// </summary>
    private const string ParentsExpected = """
                                           using System;
                                           using System.Collections.Generic;

                                           class A : Attribute;

                                           class B : Attribute;

                                           class C
                                           {
                                               Func<int, int> F = [A] (int x) => x;

                                               Func<int, int> G()
                                               {
                                                   return [A] (int x) => x;
                                               }

                                               Func<int, int> H(bool b, int i, Func<int, int> f)
                                               {
                                                   f = [A] (int x) => x;
                                                   Use([A] (int x) => x, 1);
                                                   Use2(1, [A] (int x) => x);

                                                   var a = new Func<int, int>[] { [A] (int x) => x, (int x) => x };
                                                   Func<int, int>[] c = [null, [A] (int x) => x];
                                                   var d = b ? [A] (int x) => x : [B] (int x) => x;
                                                   var e = i switch
                                                           {
                                                               0 => [A] (int x) => x,
                                                               _ => null,
                                                           };
                                                   var g = (Func<int, int>)([A] (int x) => x);
                                                   Func<int, Func<int, int>> n = [A] (int y) => [B] (int x) => x + y;
                                                   var s = $"{((Func<int, int>)([A] (int x) => x))(1)}";

                                                   Use([A] (int y) => Use2(y, [B] (int x) => x), 2);

                                                   return [A] (int x) => x;
                                               }

                                               IEnumerable<Func<int, int>> Y()
                                               {
                                                   yield return [A] (int x) => x;
                                               }

                                               int Use(Func<int, int> f, int i)
                                               {
                                                   return i;
                                               }

                                               int Use2(int i, Func<int, int> f)
                                               {
                                                   return i;
                                               }
                                           }
                                           """;

    /// <summary>
    /// The expected output of the fixture that writes a line break behind the list of an attributed lambda in every parent: the
    /// collection expression still counts the removed line break and gets one element per line (FMT-BREAK-063)
    /// </summary>
    private const string ParentsLineBreakExpected = """
                                                    using System;
                                                    using System.Collections.Generic;

                                                    class A : Attribute;

                                                    class B : Attribute;

                                                    class C
                                                    {
                                                        Func<int, int> F = [A] (int x) => x;

                                                        Func<int, int> G()
                                                        {
                                                            return [A] (int x) => x;
                                                        }

                                                        Func<int, int> H(bool b, int i, Func<int, int> f)
                                                        {
                                                            f = [A] (int x) => x;
                                                            Use([A] (int x) => x, 1);
                                                            Use2(1, [A] (int x) => x);

                                                            var a = new Func<int, int>[] { [A] (int x) => x, (int x) => x };
                                                            Func<int, int>[] c = [
                                                                                     null,
                                                                                     [A] (int x) => x
                                                                                 ];
                                                            var d = b ? [A] (int x) => x : [B] (int x) => x;
                                                            var e = i switch
                                                                    {
                                                                        0 => [A] (int x) => x,
                                                                        _ => null,
                                                                    };
                                                            var g = (Func<int, int>)([A] (int x) => x);
                                                            Func<int, Func<int, int>> n = [A] (int y) => [B] (int x) => x + y;
                                                            var s = $"{((Func<int, int>)([A] (int x) => x))(1)}";

                                                            Use([A] (int y) => Use2(y, [B] (int x) => x), 2);

                                                            return [A] (int x) => x;
                                                        }

                                                        IEnumerable<Func<int, int>> Y()
                                                        {
                                                            yield return [A] (int x) => x;
                                                        }

                                                        int Use(Func<int, int> f, int i)
                                                        {
                                                            return i;
                                                        }

                                                        int Use2(int i, Func<int, int> f)
                                                        {
                                                            return i;
                                                        }
                                                    }
                                                    """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the lambda example of FMT-BREAK-027: the lists of a lambda stay on its line, whatever their target and whatever
    /// the lambda's body, a line break written behind such a list is removed and a comment keeps it, the block of a lambda aligns
    /// under its <c>(</c>, and the list of a local function starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-013")]
    public void SpecExampleLambdaListsStayOnTheLambdasLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void P(Func<int, int> f, int i)
                                 {
                                 }

                                 void M()
                                 {
                                     Func<int, int> a = [A] (int x) => x;
                                     Func<int, int> b = [A] (int x) => { return x; };
                                     Func<int, int> r = [return: A] (int x) => x;
                                     Func<int, int> s = [method: A] static (int x) => x;
                                     P([A] (int x) => x, 1);
                                     Func<int, int> w = [A]
                                         (int x) => x;
                                     Func<int, int> k = [A] // k
                                         (int x) => x;
                                     [A] int L(int x) => x;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void P(Func<int, int> f, int i)
                                    {
                                    }

                                    void M()
                                    {
                                        Func<int, int> a = [A] (int x) => x;
                                        Func<int, int> b = [A] (int x) =>
                                                               {
                                                                   return x;
                                                               };
                                        Func<int, int> r = [return: A] (int x) => x;
                                        Func<int, int> s = [method: A] static (int x) => x;

                                        P([A] (int x) => x, 1);

                                        Func<int, int> w = [A] (int x) => x;
                                        Func<int, int> k = [A] // k
                                            (int x) => x;
                                        [A]
                                        int L(int x)
                                        {
                                            return x;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the lambda example of FMT-STRUCT-029: the lambda's own lists are merged by target, a list without a specifier and
    /// a <c>method:</c> list naming the method target and <c>return:</c> lists the return value, and a list of another target
    /// between them does not keep them apart
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-027")]
    public void SpecExampleLambdaListsOfOneTargetAreMerged()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       Func<int, int> g = [A, B] (int x) => x;
                                       Func<int, int> h = [A] [B] (int x) => x;
                                       Func<int, int> m = [A] [method: B] (int x) => x;
                                       Func<int, int> t = [return: A] [B] (int x) => x;
                                       Func<int, int> u = [return: A, B] (int x) => x;
                                       Func<int, int> v = [return: A] [B] [return: B] (int x) => x;
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          Func<int, int> g = [A, B] (int x) => x;
                                          Func<int, int> h = [A, B] (int x) => x;
                                          Func<int, int> m = [A, B] (int x) => x;
                                          Func<int, int> t = [return: A] [B] (int x) => x;
                                          Func<int, int> u = [return: A, B] (int x) => x;
                                          Func<int, int> v = [return: A, B] [B] (int x) => x;
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change document's example of several lists of one target written on separate lines: the merged list stays on
    /// the lambda's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-027")]
    public void ListsOfOneTargetOnSeparateLinesAreMergedOntoTheLambdasLine()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       Func<int, int> g = [A]
                                           [B]
                                           (int x) => x;
                                       Func<int, int> h = [A] [B]
                                           (int x) => x;
                                       Func<int, int> t = [return: A]
                                           [B] (int x) => x;
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          Func<int, int> g = [A, B] (int x) => x;
                                          Func<int, int> h = [A, B] (int x) => x;
                                          Func<int, int> t = [return: A] [B] (int x) => x;
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change document's example of a lambda's own list of another target: a <c>field:</c> list stays on the
    /// lambda's line and is not split, and the <c>param:</c> lists keep the layout they had
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-029")]
    public void ListsOfOtherTargetsStayOnTheLambdasLine()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       Func<int, int> f = [field: A] (int x) => x;
                                       Func<int, int> g = [field: A, B] (int x) => x;
                                       Func<int, int> q = [param: A] [param: B] (int x) => x;
                                       Func<int, int> v = [param: A]
                                           (int x) => x;
                                       Func<int, int> p = [property: A]
                                           (int x) => x;
                                       Func<int, int> u = [unknown: A, B]
                                           (int x) => x;
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          Func<int, int> f = [field: A] (int x) => x;
                                          Func<int, int> g = [field: A, B] (int x) => x;
                                          Func<int, int> q = [param: A, B] (int x) => x;
                                          Func<int, int> v = [param: A] (int x) => x;
                                          Func<int, int> p = [property: A] (int x) => x;
                                          Func<int, int> u = [unknown: A, B] (int x) => x;
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed lambda written on one line stays on one line in every parent that holds it: a field initializer,
    /// an expression body converted into a block, an assignment, a first and a later argument, an array initializer, a collection
    /// expression, both branches of a conditional, a switch-expression arm, a parenthesized cast operand, the body of another
    /// attributed lambda, an interpolation, a <c>return</c>, and a <c>yield return</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-013")]
    public void AttributedLambdaWrittenOnOneLineStaysOnOneLineInEveryParent()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 Func<int, int> F = [A] (int x) => x;

                                 Func<int, int> G() => [A] (int x) => x;

                                 Func<int, int> H(bool b, int i, Func<int, int> f)
                                 {
                                     f = [A] (int x) => x;
                                     Use([A] (int x) => x, 1);
                                     Use2(1, [A] (int x) => x);
                                     var a = new Func<int, int>[] { [A] (int x) => x, (int x) => x };
                                     Func<int, int>[] c = [null, [A] (int x) => x];
                                     var d = b ? [A] (int x) => x : [B] (int x) => x;
                                     var e = i switch
                                     {
                                         0 => [A] (int x) => x,
                                         _ => null,
                                     };
                                     var g = (Func<int, int>)([A] (int x) => x);
                                     Func<int, Func<int, int>> n = [A] (int y) => [B] (int x) => x + y;
                                     var s = $"{((Func<int, int>)([A] (int x) => x))(1)}";
                                     Use([A] (int y) => Use2(y, [B] (int x) => x), 2);
                                     return [A] (int x) => x;
                                 }

                                 IEnumerable<Func<int, int>> Y()
                                 {
                                     yield return [A] (int x) => x;
                                 }

                                 int Use(Func<int, int> f, int i) => i;

                                 int Use2(int i, Func<int, int> f) => i;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, ParentsExpected);
    }

    /// <summary>
    /// Verifies that a line break written behind an attributed lambda's list is removed in every parent that holds the lambda,
    /// that no list FMT-BREAK-012 lays out around the lambda counts it, and that a collection expression around it still counts it
    /// and gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-BREAK-063")]
    public void LineBreakBehindTheListIsRemovedInEveryParent()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 Func<int, int> F = [A]
                                     (int x) => x;

                                 Func<int, int> G() => [A]
                                     (int x) => x;

                                 Func<int, int> H(bool b, int i, Func<int, int> f)
                                 {
                                     f = [A]
                                         (int x) => x;
                                     Use([A]
                                         (int x) => x, 1);
                                     Use2(1, [A]
                                         (int x) => x);
                                     var a = new Func<int, int>[] { [A]
                                         (int x) => x, (int x) => x };
                                     Func<int, int>[] c = [null, [A]
                                         (int x) => x];
                                     var d = b ? [A]
                                         (int x) => x : [B]
                                         (int x) => x;
                                     var e = i switch
                                     {
                                         0 => [A]
                                             (int x) => x,
                                         _ => null,
                                     };
                                     var g = (Func<int, int>)([A]
                                         (int x) => x);
                                     Func<int, Func<int, int>> n = [A]
                                         (int y) => [B]
                                         (int x) => x + y;
                                     var s = $"{((Func<int, int>)([A]
                                         (int x) => x))(1)}";
                                     Use([A]
                                         (int y) => Use2(y, [B]
                                         (int x) => x), 2);
                                     return [A]
                                         (int x) => x;
                                 }

                                 IEnumerable<Func<int, int>> Y()
                                 {
                                     yield return [A]
                                         (int x) => x;
                                 }

                                 int Use(Func<int, int> f, int i) => i;

                                 int Use2(int i, Func<int, int> f) => i;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, ParentsLineBreakExpected);
    }

    /// <summary>
    /// Verifies that a lambda's list stays on its line in front of every token that can follow it — a modifier, an explicit return
    /// type, <c>async</c>, another list of another target, and the parameter list — and that the block of a lambda aligns under its
    /// <c>(</c> or its <c>async</c> behind the list, also in an argument list that a block-bodied lambda lays out one argument per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-INDENT-028")]
    public void ListStaysInFrontOfEveryTokenBehindItAndTheBlockAlignsBehindIt()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Threading.Tasks;

                             class A : Attribute;
                             class B : Attribute;
                             class Authorize : Attribute;

                             class C
                             {
                                 void M(App app)
                                 {
                                     Func<int, int> a = [A]
                                         static (int x) => x;
                                     Func<int, int> b = [A]
                                         int (int x) => x;
                                     Func<int, int> c = [A] static int (int x) => { return x; };
                                     Func<Task<int>> d = [A]
                                         async () => { await Task.Yield(); return 1; };
                                     Func<int, int> e = [A]
                                         [return: B]
                                         (int x) => x;
                                     Func<int, int> m = [A] (int x) => { return x; };
                                     Use([A] (int x) => { return x; }, 1);
                                     app.MapGet("/admin", [Authorize] () => "secret");
                                     app.MapGet("/user", [Authorize] async (int id) =>
                                     {
                                         await Task.Yield();
                                         return id;
                                     });
                                 }

                                 int Use(Func<int, int> f, int i) => i;
                             }

                             class App
                             {
                                 public void MapGet(string p, Delegate d)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Threading.Tasks;

                                class A : Attribute;

                                class B : Attribute;

                                class Authorize : Attribute;

                                class C
                                {
                                    void M(App app)
                                    {
                                        Func<int, int> a = [A] static (int x) => x;
                                        Func<int, int> b = [A] int (int x) => x;
                                        Func<int, int> c = [A] static int (int x) =>
                                                                          {
                                                                              return x;
                                                                          };
                                        Func<Task<int>> d = [A] async () =>
                                                                {
                                                                    await Task.Yield();

                                                                    return 1;
                                                                };
                                        Func<int, int> e = [A] [return: B] (int x) => x;
                                        Func<int, int> m = [A] (int x) =>
                                                               {
                                                                   return x;
                                                               };

                                        Use([A] (int x) =>
                                                {
                                                    return x;
                                                },
                                            1);
                                        app.MapGet("/admin", [Authorize] () => "secret");
                                        app.MapGet("/user",
                                                   [Authorize] async (int id) =>
                                                               {
                                                                   await Task.Yield();

                                                                   return id;
                                                               });
                                    }

                                    int Use(Func<int, int> f, int i)
                                    {
                                        return i;
                                    }
                                }

                                class App
                                {
                                    public void MapGet(string p, Delegate d)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the first of two lists of one target that ends with a trailing comma is merged with the second, and the
    /// merged list stays on the lambda's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void FirstListWithATrailingCommaIsMergedWithTheSecond()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       Func<int, int> g = [A,] [B] (int x) => x;
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          Func<int, int> g = [A, B] (int x) => x;
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment between two lists of one target or behind the last of them keeps the lists from being merged,
    /// and that the lists stay on the lambda's line as written
    /// </summary>
    /// <param name="statement">The statement in the method's body</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-027")]
    [DataRow("Func<int, int> f = [A] /* c */ [B] (int x) => x;", DisplayName = "Block comment between the lists")]
    [DataRow("Func<int, int> f = [A] [B] /* c */ (int x) => x;", DisplayName = "Block comment behind the last list")]
    [DataRow("Func<int, int> f = [A] /* c */ (int x) => x;", DisplayName = "Block comment behind a single list")]
    public void CommentOnTheLambdasLineKeepsTheListsAsWritten(string statement)
    {
        // Arrange
        var input = $"{Prefix}        {statement}{Suffix}";

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind a lambda's list keeps the line break behind it, in front of
    /// the parameter list and in front of another list of one target, and that the output is a fixed point
    /// </summary>
    /// <param name="statement">The statement in the method's body</param>
    /// <param name="front">The text at the end of the line in front of the kept line break</param>
    /// <param name="behind">The text at the start of the line behind the kept line break</param>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("Func<int, int> f = [A] /* c */\n            (int x) => x;", "[A] /* c */", "(int x) => x;", DisplayName = "Block comment behind the list")]
    [DataRow("Func<int, int> f = [A]\n            /* c */ (int x) => x;", "[A]", "/* c */ (int x) => x;", DisplayName = "Block comment on the line of the parameter list")]
    [DataRow("Func<int, int> f = [A] // c\n            [B] (int x) => x;", "[A] // c", "[B] (int x) => x;", DisplayName = "End-of-line comment between two lists of one target")]
    [DataRow("Func<int, int> f = [A]\n#pragma warning disable CS0618\n            (int x) => x;", "#pragma warning disable CS0618", "(int x) => x;", DisplayName = "Pragma directive behind the list")]
    [DataRow("Func<int, int> f = [A]\n#if !NEVER\n            [B]\n#endif\n            (int x) => x;", "#endif", "(int x) => x;", DisplayName = "Active conditional directive around a second list")]
    [DataRow("Func<int, int> f = [A]\n#if NEVER\n            [B]\n#endif\n            (int x) => x;", "[A]", "#if NEVER", DisplayName = "Disabled text holding a second list")]
    public void TriviaBehindTheListKeepsItsLineBreak(string statement, string front, string behind)
    {
        // Arrange
        var input = $"{Prefix}        {statement}{Suffix}";

        // Act & Assert
        AssertLineBreakIsKept(input, front, behind);
    }

    #endregion // Methods
}