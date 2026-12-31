using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the line breaks inside an interpolation of a non-verbatim interpolated string: with C# 10 or
/// earlier, such an interpolation cannot hold a line break, so the formatter writes none into it at any depth, while every
/// other requirement still applies there; with C# 11 or later, and in a verbatim interpolated string, the other requirements
/// break lines as usual
/// </summary>
[TestClass]
public class NonVerbatimInterpolationLineBreakTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The input of the FMT-BREAK-044 example
    /// </summary>
    private const string SpecInput = """
                                     using System;

                                     class C
                                     {
                                         int F(Func<int> f)
                                         {
                                             return f();
                                         }

                                         string M()
                                         {
                                             var a = $"a {F(delegate { return 1; })} b";
                                             var b = $@"a {F(delegate { return 1; })} b";
                                             var c = $"a {$@"x {F(delegate { return 1; })}"} b";
                                             var d = $@"a {$"x {F(delegate { return 1; })}"} b";
                                             var e = F(delegate { return $"x {1}".Length; });

                                             return a + b + c + d + e;
                                         }
                                     }
                                     """;

    /// <summary>
    /// The formatted form of <see cref="SpecInput"/> under C# 10
    /// </summary>
    private const string SpecCSharp10Expected = """
                                                using System;

                                                class C
                                                {
                                                    int F(Func<int> f)
                                                    {
                                                        return f();
                                                    }

                                                    string M()
                                                    {
                                                        var a = $"a {F(delegate { return 1; })} b";
                                                        var b = $@"a {F(delegate
                                                                        {
                                                                            return 1;
                                                                        })} b";
                                                        var c = $"a {$@"x {F(delegate { return 1; })}"} b";
                                                        var d = $@"a {$"x {F(delegate { return 1; })}"} b";
                                                        var e = F(delegate
                                                                  {
                                                                      return $"x {1}".Length;
                                                                  });

                                                        return a + b + c + d + e;
                                                    }
                                                }
                                                """;

    /// <summary>
    /// The formatted form of <see cref="SpecInput"/> under C# 11
    /// </summary>
    private const string SpecCSharp11Expected = """
                                                using System;

                                                class C
                                                {
                                                    int F(Func<int> f)
                                                    {
                                                        return f();
                                                    }

                                                    string M()
                                                    {
                                                        var a = $"a {F(delegate
                                                                       {
                                                                           return 1;
                                                                       })} b";
                                                        var b = $@"a {F(delegate
                                                                        {
                                                                            return 1;
                                                                        })} b";
                                                        var c = $"a {$@"x {F(delegate
                                                                             {
                                                                                 return 1;
                                                                             })}"} b";
                                                        var d = $@"a {$"x {F(delegate
                                                                             {
                                                                                 return 1;
                                                                             })}"} b";
                                                        var e = F(delegate
                                                                  {
                                                                      return $"x {1}".Length;
                                                                  });

                                                        return a + b + c + d + e;
                                                    }
                                                }
                                                """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the FMT-BREAK-044 example under C# 10: the interpolations of <c>a</c>, <c>c</c>, and <c>d</c> keep their
    /// line, the verbatim-only <c>b</c> and the anonymous method of <c>e</c>, which stands outside any interpolation, are
    /// broken
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SpecExampleKeepsNonVerbatimInterpolationsOnOneLineInCSharp10()
    {
        AssertRuleResult(SpecInput, SpecCSharp10Expected, At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies the FMT-BREAK-044 example under C# 11: every interpolation is laid out as the other requirements state
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SpecExampleBreaksEveryInterpolationInCSharp11()
    {
        AssertRuleResult(SpecInput, SpecCSharp11Expected, At(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies the reported scenario under C# 10: the anonymous method in the interpolation keeps its line, and the blank
    /// line in front of the <c>return</c>, which stands outside the interpolation, is still written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void AnonymousMethodInInterpolationKeepsItsLineInCSharp10()
    {
        const string input = """
                             class C
                             {
                                 string M()
                                 {
                                     var b1 = $"J {M(delegate { return 1; })}";
                                     return b1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string M()
                                    {
                                        var b1 = $"J {M(delegate { return 1; })}";

                                        return b1;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected, At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that the condition holds for every version before C# 11, not only C# 10: under C# 7.3 an anonymous method in
    /// the interpolation keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void AnonymousMethodInInterpolationKeepsItsLineInCSharp73()
    {
        AssertKept("var s = $\"a {F(delegate { return 1; })} b\";", LanguageVersion.CSharp7_3);
    }

    /// <summary>
    /// Verifies that an expression-bodied method whose expression holds the interpolation still gets its block body under
    /// C# 10, while the anonymous method in the interpolation keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ExpressionBodiedMethodGetsBlockBodyWhileInterpolationKeepsItsLineInCSharp10()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 int F(Func<int> f)
                                 {
                                     return f();
                                 }

                                 string M() => $"a {F(delegate { return 1; })} b";
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int F(Func<int> f)
                                    {
                                        return f();
                                    }

                                    string M()
                                    {
                                        return $"a {F(delegate { return 1; })} b";
                                    }
                                }
                                """;

        AssertRuleResult(input, expected, At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that an empty anonymous method body in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void EmptyAnonymousMethodInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(delegate { })} b\";");
    }

    /// <summary>
    /// Verifies that a lambda block in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LambdaBlockInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { return 1; })} b\";");
    }

    /// <summary>
    /// Verifies that an empty lambda block in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void EmptyLambdaBlockInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { })} b\";");
    }

    /// <summary>
    /// Verifies that the statements of a lambda block in the interpolation stay on one line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LambdaBlockStatementsInInterpolationKeepTheirLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { var a = 1; return a; })} b\";");
    }

    /// <summary>
    /// Verifies that an embedded <c>if</c> statement in a lambda in the interpolation still gets its braces under C# 10,
    /// on the line of the interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInInterpolationGetsBracesOnItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { if (b) return 1; return 2; })} b\";",
                     "var s = $\"a {F(() => { if (b) { return 1; }return 2; })} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that a switch statement in a lambda in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SwitchStatementInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { switch (x) { case 1: return 1; default: return 2; } })} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that a switch section with a statement and a <c>return</c> on one line in the interpolation is not
    /// multi-line under C# 10, so the switch-case brace phase leaves the switch unbraced and on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SwitchSectionWithStatementAndReturnInInterpolationStaysUnbracedInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { switch (x) { case 1: G(); return 1; default: return 2; } })} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that an expression-bodied local function in a lambda in the interpolation still gets its block body under
    /// C# 10, on the line of the interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LocalFunctionInInterpolationGetsBlockBodyOnItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { int G() => 1; return G(); })} b\";",
                     "var s = $\"a {F(() => { int G() { return 1; } return G(); })} b\";");
    }

    /// <summary>
    /// Verifies that the constraint clause of a local function in the interpolation stays on the line of its declaration
    /// under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LocalFunctionConstraintInInterpolationKeepsItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { int G<T>() where T : class => 1; return G<string>(); })} b\";",
                     "var s = $\"a {F(() => { int G<T>() where T : class { return 1; } return G<string>(); })} b\";");
    }

    /// <summary>
    /// Verifies that the attribute list of a local function in the interpolation stays on the line of its declaration under
    /// C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LocalFunctionAttributeInInterpolationKeepsItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { [A] int G() => 1; return G(); })} b\";",
                     "var s = $\"a {F(() => { [A] int G() { return 1; } return G(); })} b\";");
    }

    /// <summary>
    /// Verifies that a <c>try</c> statement with a <c>catch</c> clause in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void TryCatchInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { try { return 1; } catch { return 2; } })} b\";");
    }

    /// <summary>
    /// Verifies that the unbraced body of a <c>using</c> statement in the interpolation gets its braces on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void UsingStatementInInterpolationGetsBracesOnItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { using (var m = new MemoryStream()) return 1; })} b\";",
                     "var s = $\"a {F(() => { using (var m = new MemoryStream()) { return 1; } })} b\";");
    }

    /// <summary>
    /// Verifies the FMT-BREAK-044 example of a loop: under C# 10, the body in the interpolation that holds a documentation
    /// comment stays unbraced, and the bodies in those that hold none, or an ordinary comment, get their braces on the line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SpecExampleBracesALoopBodyOnlyInAnInterpolationWithoutDocumentationCommentInCSharp10()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 string M(bool b)
                                 {
                                     var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
                                     var t = $"a {F(() => { while (b) return 1; return 2; })} b";
                                     var u = $"a {F(() => { while (b) /* d */ return 1; return 2; })} b";

                                     return y + t + u;
                                 }

                                 int F(System.Func<int> f)
                                 {
                                     return f();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string M(bool b)
                                    {
                                        var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
                                        var t = $"a {F(() => { while (b) { return 1; }return 2; })} b";
                                        var u = $"a {F(() => { while (b) /* d */ { return 1; }return 2; })} b";

                                        return y + t + u;
                                    }

                                    int F(System.Func<int> f)
                                    {
                                        return f();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that the bodies of nested loops in the interpolation get their braces on the line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedLoopBodiesInInterpolationGetBracesOnTheirLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { while (b) while (c) return 1; return 2; })} b\";",
                     "var s = $\"a {F(() => { while (b) { while (c) { return 1; } }return 2; })} b\";",
                     "bool b, bool c");
    }

    /// <summary>
    /// Verifies that the body of a <c>do</c> in the interpolation gets its braces on the line, with the <c>while</c> behind them,
    /// under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DoBodyInInterpolationGetsBracesOnItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { do b = false; while (b); return 2; })} b\";",
                     "var s = $\"a {F(() => { do { b = false; }while (b); return 2; })} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that the bodies of nested loops stay unbraced under C# 10 when a documentation comment stands behind them in the
    /// interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LoopBodyFollowedByDocumentationCommentInInterpolationStaysUnbracedInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { while (b) while (c) return 1; /** d */ return 2; })} b\";", parameters: "bool b, bool c");
    }

    /// <summary>
    /// Verifies that the body of a <c>do</c> stays unbraced under C# 10 when a documentation comment stands in front of its
    /// <c>while</c> in the interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DoBodyInInterpolationWithDocumentationCommentStaysUnbracedInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { do b = false; /** d */ while (b); return 2; })} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that the body of a loop stays unbraced under C# 10 when a documentation comment stands elsewhere in the
    /// interpolation, outside the lambda
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LoopBodyInInterpolationWithDocumentationCommentElsewhereStaysUnbracedInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { while (b) return 1; return 2; }) /** d */} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that a lambda block nested in an expression-bodied lambda in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedLambdaBlockInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => F(() => { return 1; }))} b\";");
    }

    /// <summary>
    /// Verifies that an object initializer in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ObjectInitializerInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new P { A = 1, B = 2 }.A} b\";");
    }

    /// <summary>
    /// Verifies that a nested object initializer in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedObjectInitializerInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new P { Q = { A = 1 } }.Q.A} b\";");
    }

    /// <summary>
    /// Verifies that a collection initializer in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void CollectionInitializerInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new List<int> { 1, 2 }.Count} b\";");
    }

    /// <summary>
    /// Verifies that an anonymous object creation in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void AnonymousObjectInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new { A = 1, B = 2 }.A} b\";");
    }

    /// <summary>
    /// Verifies that a nested anonymous object creation in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedAnonymousObjectInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new { A = 1, B = new { C = 2 } }.B.C} b\";");
    }

    /// <summary>
    /// Verifies that the initializer of a <c>with</c> expression in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void WithInitializerInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {(r with { X = 1 }).X} b\";", parameters: "R r");
    }

    /// <summary>
    /// Verifies that a switch expression in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SwitchExpressionInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {x switch { 1 => \"one\", _ => \"other\" }} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that a switch expression arm with a <c>when</c> clause in the interpolation keeps its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SwitchExpressionArmWithWhenInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {o switch { int i when i > 1 => 1, _ => 2 }} b\";", parameters: "object o");
    }

    /// <summary>
    /// Verifies that the attribute list of a lambda in the interpolation stays on the line of the lambda under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LambdaAttributeInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("Func<int> f = null;\nvar s = $\"a {(f = [A] () => 1)} b\";");
    }

    /// <summary>
    /// Verifies that a verbatim interpolated string nested in an interpolation of a non-verbatim one keeps the anonymous
    /// method in its own interpolation on one line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void VerbatimStringNestedInNonVerbatimInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {$@\"x {F(delegate { return 1; })}\"} b\";");
    }

    /// <summary>
    /// Verifies that a non-verbatim interpolated string nested in an interpolation of a verbatim one keeps the anonymous
    /// method in its own interpolation on one line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NonVerbatimStringNestedInVerbatimInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $@\"a {$\"x {F(delegate { return 1; })}\"} b\";");
    }

    /// <summary>
    /// Verifies that an interpolation of a verbatim interpolated string written <c>@$</c> is laid out as the other
    /// requirements state under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void AtDollarVerbatimInterpolationIsBrokenInCSharp10()
    {
        AssertResult("var s = @$\"a {F(delegate { return 1; })} b\";",
                     "var s = @$\"a {F(delegate\n                {\n                    return 1;\n                })} b\";");
    }

    /// <summary>
    /// Verifies that a property pattern in the interpolation stays on one line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void PropertyPatternInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {x is { Length: 1 }} b\";", parameters: "string x");
    }

    /// <summary>
    /// Verifies that an array initializer in the interpolation stays on one line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ArrayInitializerInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new int[] { 1, 2 }.Length} b\";");
    }

    /// <summary>
    /// Verifies that a query expression in the interpolation stays on one line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void QueryExpressionInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {(from x in xs where x > 1 select x).Count()} b\";", parameters: "int[] xs");
    }

    /// <summary>
    /// Verifies that a comment behind the expression of the interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void CommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {x /* c */} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of the expression of the interpolation stays on its line
    /// under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DelimitedDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {/** d */ x} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that a switch with a multi-line section in a lambda in the interpolation is left as written under C# 10:
    /// the switch-case brace phase inserts no braces, and no line break is written into the interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-PIPE-003")]
    [Requirement("FMT-SWITCH-017")]
    public void SwitchSectionWithTwoStatementsInInterpolationStaysAsWrittenInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { switch (x) { case 1: G(); G(); return 1; default: return 2; } })} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a statement that follows another statement in the
    /// interpolation stays on its line under C# 10: the documentation-comment phase starts no new line there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfStatementInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { var a = 1; /** d */ return a; })} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a declaration statement that follows another statement
    /// in the interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfDeclarationStatementInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { var a = 1; /** d */ var b = 2; return a + b; })} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a statement that follows a local function's block in the
    /// interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentBehindLocalFunctionBlockInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { int G() { return 1; } /** d */ return G(); })} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a local function that follows a statement in the
    /// interpolation stays on its line under C# 10, while the local function still gets its block body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfLocalFunctionInInterpolationKeepsItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { var a = 1; /** d */ int G() => a; return G(); })} b\";",
                     "var s = $\"a {F(() => { var a = 1; /** d */ int G() { return a; } return G(); })} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of an object-initializer member that follows a comma in the
    /// interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfObjectInitializerMemberInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new P { A = 1, /** d */ B = 2 }.A} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of an anonymous-object member that follows a comma in the
    /// interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfAnonymousObjectMemberInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new { A = 1, /** d */ B = 2 }.A} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of an argument that follows a comma in the interpolation
    /// stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfArgumentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {K(1, /** d */ 2)} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a switch label that follows a section in the
    /// interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfSwitchLabelInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { switch (x) { case 1: return 1; /** d */ default: return 2; } })} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that an <c>if</c> body led by a delimited documentation comment in the interpolation stays unbraced and on
    /// its line under C# 10: the inserted <c>{</c> would need a line break in front of the comment, which the interpolation
    /// cannot hold
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfBodyLedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (b) /** d */ return 1; return 2; })} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement whose <c>else</c> body is led by a delimited documentation comment in the
    /// interpolation stays unbraced and on its line under C# 10: the interpolation holds a documentation comment, so neither
    /// the <c>if</c> body nor the <c>else</c> body is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ElseBodyLedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (b) return 1; else /** d */ return 2; })} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> body followed by a statement led by a delimited documentation comment in the interpolation
    /// stays unbraced and on its line under C# 10: the inserted <c>}</c> would need a line break in front of the comment,
    /// which the interpolation cannot hold
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfBodyFollowedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (b) return 1; /** d */ return 2; })} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment directly behind the opening brace of a lambda block in the
    /// interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentBehindOpeningBraceInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { /** d */ return 1; })} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment directly behind the opening brace of an object initializer in the
    /// interpolation stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentBehindInitializerBraceInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {new P { /** d */ A = 1 }.A} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of the closing brace of a lambda block in the interpolation
    /// stays on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfClosingBraceInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { return 1; /** d */ })} b\";");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of the closing brace of the interpolation stays on its line
    /// under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfInterpolationEndKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {K(1, 2) /** d */} b\";");
    }

    /// <summary>
    /// Verifies the spaces next to a delimited documentation comment in the interpolation: under C# 10, those in front of the comment stay
    /// as written and the token pair decides those behind it, while under C# 11 they are laid out as next to an ordinary comment. A
    /// comment that touches code gets one space there in both
    /// </summary>
    /// <param name="arguments">The argument list in the interpolation</param>
    /// <param name="inCSharp10">The argument list as laid out under C# 10</param>
    /// <param name="inCSharp11">The argument list as laid out under C# 11</param>
    [TestMethod]
    [DataRow("(1,    /** d */ 2)", "(1,    /** d */ 2)", "(1, /** d */ 2)", DisplayName = "Behind a comma")]
    [DataRow("(1, /** d */    2)", "(1, /** d */ 2)", "(1, /** d */ 2)", DisplayName = "Several spaces behind the comment")]
    [DataRow("(1    /** d */ , 2)", "(1    /** d */, 2)", "(1 /** d */, 2)", DisplayName = "In front of a comma")]
    [DataRow("(/** d */ 2, 1)", "(/** d */ 2, 1)", "(/** d */ 2, 1)", DisplayName = "Behind an opening parenthesis")]
    [DataRow("(    /** d */2, 1)", "(    /** d */ 2, 1)", "( /** d */ 2, 1)", DisplayName = "Several spaces behind an opening parenthesis")]
    [DataRow("(1,    /** c */    /** d */ 2)", "(1,    /** c */    /** d */ 2)", "(1, /** c */ /** d */ 2)", DisplayName = "Two comments")]
    [DataRow("(1/** d */, 2)", "(1 /** d */, 2)", "(1 /** d */, 2)", DisplayName = "No space in front of the comment")]
    [DataRow("(/** d */2, 1)", "(/** d */ 2, 1)", "(/** d */ 2, 1)", DisplayName = "No space behind the comment")]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-046")]
    public void SpacesNextToDocumentationCommentInInterpolationDependOnTheLanguageVersion(string arguments, string inCSharp10, string inCSharp11)
    {
        var statement = $"var s = $\"a {{K{arguments}}} b\";";

        AssertResult(statement, $"var s = $\"a {{K{inCSharp10}}} b\";");
        AssertResult(statement, $"var s = $\"a {{K{inCSharp11}}} b\";", languageVersion: LanguageVersion.CSharp11);
    }

    /// <summary>
    /// Verifies the spaces next to a delimited documentation comment behind a comma of the interpolation that takes no space next to
    /// code: under C# 10, those in front of the comment stay as written and a comment that touches the code behind it gets one space
    /// there, while under C# 11 the comma is spaced as in front of an ordinary comment
    /// </summary>
    /// <param name="interpolation">The interpolation</param>
    /// <param name="inCSharp10">The interpolation as laid out under C# 10</param>
    /// <param name="inCSharp11">The interpolation as laid out under C# 11</param>
    [TestMethod]
    [DataRow("{a,  /** d */5}", "{a,  /** d */ 5}", "{a, /** d */ 5}", DisplayName = "Alignment clause, comment touches the width")]
    [DataRow("{typeof(int[,    /** d */])}", "{typeof(int[,    /** d */])}", "{typeof(int[, /** d */])}", DisplayName = "Array rank")]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-SPACE-008")]
    public void SpacesNextToDocumentationCommentBehindACompactCommaInInterpolationDependOnTheLanguageVersion(string interpolation,
                                                                                                             string inCSharp10,
                                                                                                             string inCSharp11)
    {
        var statement = $"var s = $\"x {interpolation} y\";";

        AssertResult(statement, $"var s = $\"x {inCSharp10} y\";", "int a");
        AssertResult(statement, $"var s = $\"x {inCSharp11} y\";", "int a", LanguageVersion.CSharp11);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a label's colon in the interpolation gets one space on each side under
    /// C# 10 as well, instead of keeping the spaces in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-SPACE-042")]
    public void DocumentationCommentBehindALabelsColonInInterpolationGetsOneSpaceOnEachSideInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { goto L; L:    /** d */    ; return 1; })} b\";",
                     "var s = $\"a {F(() => { goto L; L: /** d */ ; return 1; })} b\";");
    }

    /// <summary>
    /// Verifies that the spaces on both sides of a delimited documentation comment stay as written under C# 10 where no spacing rule
    /// decides the token pair, next to the braces of the interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void SpacesNextToDocumentationCommentAtTheBracesOfTheInterpolationStayInCSharp10()
    {
        AssertKept("var s = $\"a {    /** d */    x    /** e */    } b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a binary operator in the interpolation stays on its line
    /// under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfBinaryOperatorInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {x /** d */ + 1} b\";", parameters: "int x");
    }

    /// <summary>
    /// Verifies that an <c>if</c> body behind an ordinary delimited comment in the interpolation gets its braces on its line
    /// under C# 10, since the comment trails the <c>)</c> and needs no line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfBodyBehindOrdinaryCommentInInterpolationGetsBracesOnItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { if (b) /* c */ return 1; return 2; })} b\";",
                     "var s = $\"a {F(() => { if (b) /* c */ { return 1; }return 2; })} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that an ordinary delimited comment between two statements in the interpolation stays on its line under
    /// C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void OrdinaryCommentBetweenStatementsInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { var a = 1; /* c */ var b = 2; return a + b; })} b\";");
    }

    /// <summary>
    /// Verifies that a braced <c>if</c> body followed by a statement behind an ordinary delimited comment in the
    /// interpolation gets its braces on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfBodyFollowedByOrdinaryCommentInInterpolationGetsBracesOnItsLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { if (b) return 1; /* c */ return 2; })} b\";",
                     "var s = $\"a {F(() => { if (b) { return 1; /* c */ }return 2; })} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that nested <c>if</c> bodies followed by a statement led by a delimited documentation comment in the
    /// interpolation stay unbraced and on their line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedIfBodyFollowedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) if (b) return 1; /** d */ return 2; })} b\";", parameters: "bool a, bool b");
    }

    /// <summary>
    /// Verifies that a nested <c>if</c> statement with an <c>else</c> body followed by a statement led by a delimited
    /// documentation comment in the interpolation stays unbraced and on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedElseBodyFollowedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) if (b) return 1; else return 2; /** d */ return 3; })} b\";", parameters: "bool a, bool b");
    }

    /// <summary>
    /// Verifies that three nested <c>if</c> bodies followed by a statement led by a delimited documentation comment in the
    /// interpolation stay unbraced and on their line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ThreeNestedIfBodiesFollowedByDocumentationCommentInInterpolationKeepTheirLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) if (b) if (c) return 1; /** d */ return 2; })} b\";", parameters: "bool a, bool b, bool c");
    }

    /// <summary>
    /// Verifies that an outer <c>if</c> body led by a delimited documentation comment in the interpolation stays unbraced, and
    /// the nested <c>if</c> body with it, under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void OuterIfBodyLedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) /** d */ if (b) return 1; return 2; })} b\";", parameters: "bool a, bool b");
    }

    /// <summary>
    /// Verifies that an inner <c>if</c> body led by a delimited documentation comment in the interpolation stays unbraced, and
    /// the outer <c>if</c> body with it, under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void InnerIfBodyLedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) if (b) /** d */ return 1; return 2; })} b\";", parameters: "bool a, bool b");
    }

    /// <summary>
    /// Verifies that nested <c>if</c> and <c>else</c> bodies around a delimited documentation comment in front of the
    /// <c>else</c> in the interpolation stay unbraced and on their line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void DocumentationCommentInFrontOfNestedElseInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) if (b) return 1; /** d */ else return 2; return 3; })} b\";", parameters: "bool a, bool b");
    }

    /// <summary>
    /// Verifies that an <c>else if</c> chain followed by a statement led by a delimited documentation comment in the
    /// interpolation stays unbraced and on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ElseIfChainFollowedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) return 1; else if (c) return 2; /** d */ return 3; })} b\";", parameters: "bool a, bool c");
    }

    /// <summary>
    /// Verifies that an <c>else if</c> chain whose inner body is led by a delimited documentation comment in the
    /// interpolation stays unbraced and on its line under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ElseIfBodyLedByDocumentationCommentInInterpolationKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (a) return 1; else if (c) /** d */ return 2; return 3; })} b\";", parameters: "bool a, bool c");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement stays unbraced and on its line under C# 10 when its interpolation holds a
    /// delimited documentation comment that no brace the transform would insert stands next to
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInInterpolationWithDocumentationCommentElsewhereKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {F(() => { if (b) return 1; return 2; }) /** d */} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement in a verbatim interpolated string nested in an interpolation of a non-verbatim one
    /// stays unbraced and on its line under C# 10 when that interpolation holds a delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInVerbatimStringNestedInNonVerbatimInterpolationWithDocumentationCommentKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {$@\"x {F(() => { if (b) return 1; /** d */ return 2; })}\"} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement in a verbatim interpolated string nested in an interpolation of a non-verbatim one
    /// stays unbraced and on its line under C# 10 when the outer interpolation holds a delimited documentation comment
    /// outside the verbatim string
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInVerbatimStringNestedInNonVerbatimInterpolationWithDocumentationCommentOutsideItKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $\"a {$@\"x {F(() => { if (b) return 1; return 2; })}\" /** d */} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement in a non-verbatim interpolated string nested in an interpolation of a verbatim one
    /// stays unbraced and on its line under C# 10 when the inner interpolation holds a delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInNonVerbatimStringNestedInVerbatimInterpolationWithDocumentationCommentKeepsItsLineInCSharp10()
    {
        AssertKept("var s = $@\"a {$\"x {F(() => { if (b) return 1; /** d */ return 2; })}\"} b\";", parameters: "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement in a non-verbatim interpolated string nested in an interpolation of a verbatim one
    /// still gets its braces on the line of the interpolation under C# 10 when only the verbatim interpolation holds a
    /// delimited documentation comment, outside the non-verbatim string
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInNonVerbatimStringNestedInVerbatimInterpolationGetsBracesWhenOnlyTheVerbatimInterpolationHoldsDocumentationCommentInCSharp10()
    {
        AssertResult("var s = $@\"a {$\"x {F(() => { if (b) return 1; return 2; })}\" /** d */} b\";",
                     "var s = $@\"a {$\"x {F(() => { if (b) { return 1; }return 2; })}\" /** d */} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that nested <c>if</c> bodies in an interpolation that holds no documentation comment still get their braces
    /// on the line of the interpolation under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedIfBodiesInInterpolationGetBracesOnTheirLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { if (a) if (b) return 1; return 2; })} b\";",
                     "var s = $\"a {F(() => { if (a) { if (b) { return 1; } }return 2; })} b\";",
                     "bool a, bool b");
    }

    /// <summary>
    /// Verifies that nested <c>if</c> bodies followed by a statement behind an ordinary delimited comment in the interpolation
    /// still get their braces on the line of the interpolation under C# 10
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void NestedIfBodiesFollowedByOrdinaryCommentInInterpolationGetBracesOnTheirLineInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { if (a) if (b) return 1; /* c */ return 2; })} b\";",
                     "var s = $\"a {F(() => { if (a) { if (b) { return 1; /* c */ } }return 2; })} b\";",
                     "bool a, bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement in an interpolation that holds no documentation comment still gets its braces on
    /// the line of the interpolation under C# 10 when another interpolation of the same string holds one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInInterpolationGetsBracesWhenAnotherInterpolationOfTheStringHoldsDocumentationCommentInCSharp10()
    {
        AssertResult("var s = $\"a {F(() => { if (b) return 1; return 2; })} {/** d */ 1} b\";",
                     "var s = $\"a {F(() => { if (b) { return 1; }return 2; })} {/** d */ 1} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that an <c>if</c> statement in an interpolation that holds no documentation comment still gets its braces on
    /// the line of the interpolation under C# 10 when an interpolation of another string holds one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void IfStatementInInterpolationGetsBracesWhenAnotherStringHoldsDocumentationCommentInCSharp10()
    {
        AssertResult("var t = $\"x {/** d */ 1}\";\nvar s = $\"a {F(() => { if (b) return 1; return 2; })} b\";",
                     "var t = $\"x {/** d */ 1}\";\nvar s = $\"a {F(() => { if (b) { return 1; }return 2; })} b\";",
                     "bool b");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment between two statements in an interpolation of a non-verbatim
    /// interpolated string stays behind the first, and the second starts a new line under C# 11
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BREAK-044")]
    public void StatementBehindDocumentationCommentInInterpolationIsBrokenInCSharp11()
    {
        const string expected = """
                                using System;

                                class C
                                {
                                    int F(Func<int> f)
                                    {
                                        return f();
                                    }

                                    string M()
                                    {
                                        var s = $"a {F(() =>
                                                       {
                                                           var a = 1; /** d */

                                                           return a;
                                                       })} b";

                                        return s;
                                    }
                                }
                                """;

        AssertRuleResult(Build("var s = $\"a {F(() => { var a = 1; /** d */ return a; })} b\";", string.Empty),
                         expected,
                         At(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies that an <c>if</c> body behind a delimited documentation comment in an interpolation of a non-verbatim
    /// interpolated string gets its braces on lines of their own under C# 11, while the comment stays behind the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BREAK-044")]
    public void IfBodyBehindDocumentationCommentInInterpolationIsBracedInCSharp11()
    {
        const string expected = """
                                using System;

                                class C
                                {
                                    int F(Func<int> f)
                                    {
                                        return f();
                                    }

                                    string M(bool b)
                                    {
                                        var s = $"a {F(() =>
                                                       {
                                                           if (b) /** d */
                                                           {
                                                               return 1;
                                                           }

                                                           return 2;
                                                       })} b";

                                        return s;
                                    }
                                }
                                """;

        AssertRuleResult(Build("var s = $\"a {F(() => { if (b) /** d */ return 1; return 2; })} b\";", "bool b"),
                         expected,
                         At(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies that nested <c>if</c> bodies in an interpolation of a non-verbatim interpolated string get their braces on
    /// lines of their own under C# 11, and a delimited documentation comment behind the inner body stays behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BREAK-044")]
    public void NestedIfBodyFollowedByDocumentationCommentInInterpolationIsBracedInCSharp11()
    {
        const string expected = """
                                using System;

                                class C
                                {
                                    int F(Func<int> f)
                                    {
                                        return f();
                                    }

                                    string M(bool a, bool b)
                                    {
                                        var s = $"a {F(() =>
                                                       {
                                                           if (a)
                                                           {
                                                               if (b)
                                                               {
                                                                   return 1; /** d */
                                                               }
                                                           }

                                                           return 2;
                                                       })} b";

                                        return s;
                                    }
                                }
                                """;

        AssertRuleResult(Build("var s = $\"a {F(() => { if (a) if (b) return 1; /** d */ return 2; })} b\";", "bool a, bool b"),
                         expected,
                         At(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies that a lambda block in an interpolation of a non-verbatim interpolated string is broken under C# 11
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void LambdaBlockInInterpolationIsBrokenInCSharp11()
    {
        AssertResult("var s = $\"a {F(() => { return 1; })} b\";",
                     "var s = $\"a {F(() =>\n               {\n                   return 1;\n               })} b\";",
                     languageVersion: LanguageVersion.CSharp11);
    }

    /// <summary>
    /// Verifies that an object initializer in an interpolation of a non-verbatim interpolated string is broken under C# 11
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ObjectInitializerInInterpolationIsBrokenInCSharp11()
    {
        AssertResult("var s = $\"a {new P { A = 1, B = 2 }.A} b\";",
                     "var s = $\"a {new P\n             {\n                 A = 1,\n                 B = 2\n             }.A} b\";",
                     languageVersion: LanguageVersion.CSharp11);
    }

    /// <summary>
    /// Verifies that a switch expression in an interpolation of a non-verbatim interpolated string is broken under C# 11
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-060")]
    public void SwitchExpressionInInterpolationIsBrokenInCSharp11()
    {
        AssertResult("var s = $\"a {x switch { 1 => \"one\", _ => \"other\" }} b\";",
                     "var s = $\"a {x switch\n             {\n                 1 => \"one\",\n                 _ => \"other\"\n             }} b\";",
                     "int x",
                     LanguageVersion.CSharp11);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> keeps the interpolation on one line in a C# 10 project
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public async Task FormatDocumentAsyncKeepsInterpolationOnOneLineInCSharp10Project()
    {
        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, NormalizeLineEndings(SpecInput, endOfLine), LanguageVersion.CSharp10);
                var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(SpecCSharp10Expected, endOfLine),
                                resultText,
                                $"FormatDocumentAsync output mismatch under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>, as a code fix calls it, keeps the interpolation
    /// on one line in a C# 10 project
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public async Task FormatNodeInDocumentAsyncKeepsInterpolationOnOneLineInCSharp10Project()
    {
        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, NormalizeLineEndings(SpecInput, endOfLine), LanguageVersion.CSharp10);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root?.DescendantNodes().OfType<MethodDeclarationSyntax>().First(method => method.Identifier.Text == "M");

                Assert.IsNotNull(target);

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                target,
                                                                                cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(SpecCSharp10Expected, endOfLine),
                                resultText,
                                $"FormatNodeInDocumentAsync output mismatch under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Creates parse options for the given language version
    /// </summary>
    /// <param name="languageVersion">The language version</param>
    /// <returns>The parse options</returns>
    private static CSharpParseOptions At(LanguageVersion languageVersion)
    {
        return CSharpParseOptions.Default.WithLanguageVersion(languageVersion);
    }

    /// <summary>
    /// Creates a document in a project with the given language version
    /// </summary>
    /// <param name="workspace">The workspace</param>
    /// <param name="source">The source text</param>
    /// <param name="languageVersion">The language version of the project</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string source, LanguageVersion languageVersion)
    {
        var project = workspace.AddProject("TestProject", LanguageNames.CSharp)
                               .WithParseOptions(CSharpParseOptions.Default.WithLanguageVersion(languageVersion));

        return project.AddDocument("Test.cs", SourceText.From(source));
    }

    /// <summary>
    /// Builds a formatted class whose method <c>M</c> holds the given statements, followed by a blank line and <c>return s;</c>
    /// </summary>
    /// <param name="statements">The statements, one per line, without indentation</param>
    /// <param name="parameters">The parameter list of <c>M</c></param>
    /// <returns>The source text</returns>
    private static string Build(string statements, string parameters)
    {
        var body = string.Join("\n", statements.Split('\n').Select(line => $"        {line}"));

        return $$"""
                 using System;

                 class C
                 {
                     int F(Func<int> f)
                     {
                         return f();
                     }

                     string M({{parameters}})
                     {
                 {{body}}

                         return s;
                     }
                 }
                 """;
    }

    /// <summary>
    /// Verifies that the statements, already formatted outside their interpolations, come back unchanged
    /// </summary>
    /// <param name="statements">The statements, one per line, without indentation</param>
    /// <param name="languageVersion">The language version</param>
    /// <param name="parameters">The parameter list of <c>M</c></param>
    private static void AssertKept(string statements, LanguageVersion languageVersion = LanguageVersion.CSharp10, string parameters = "")
    {
        AssertRuleResult(Build(statements, parameters), null, At(languageVersion));
    }

    /// <summary>
    /// Verifies that the statements are formatted to the expected statements
    /// </summary>
    /// <param name="statements">The statements, one per line, without indentation</param>
    /// <param name="expectedStatements">The expected statements, one per line, indented relative to the method body</param>
    /// <param name="parameters">The parameter list of <c>M</c></param>
    /// <param name="languageVersion">The language version</param>
    private static void AssertResult(string statements,
                                     string expectedStatements,
                                     string parameters = "",
                                     LanguageVersion languageVersion = LanguageVersion.CSharp10)
    {
        AssertRuleResult(Build(statements, parameters), Build(expectedStatements, parameters), At(languageVersion));
    }

    #endregion // Methods
}