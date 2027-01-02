using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the <c>=</c> of an anonymous-object member declarator: a line break in front of or behind the <c>=</c>
/// is joined, so the name, the <c>=</c>, and the start of the value stand on one line, while the anonymous object takes the layout
/// of an object initializer, each under LF and CRLF line endings with a second pass
/// </summary>
[TestClass]
public class AnonymousMemberEqualsJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the reported shape: a one-line anonymous object whose member wraps in front of its <c>=</c> is laid out over
    /// several lines, and the <c>=</c> and the value join the member's name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    public void OneLineAnonymousObjectWithAWrapInFrontOfTheEqualsJoinsTheEquals()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var o = new { X
                                                       = 1 };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var o = new
                                                {
                                                    X = 1
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a one-line anonymous object whose member wraps behind its <c>=</c>, or both in front of and behind it: every
    /// wrap of the member is joined
    /// </summary>
    /// <param name="statement">The statement with the wrapped member</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    [DataRow("        var o = new { X =\n                          1 };", DisplayName = "Behind the equals")]
    [DataRow("        var o = new { X\n                          =\n                          1 };", DisplayName = "In front of and behind the equals")]
    public void EveryWrapOfTheMemberIsJoined(string statement)
    {
        AssertRuleResult(WrapInMethod(statement),
                         WrapInMethod("        var o = new\n                {\n                    X = 1\n                };"));
    }

    /// <summary>
    /// Verifies that a blank line in front of or behind the <c>=</c> goes with the join
    /// </summary>
    /// <param name="statement">The statement with the blank line in the gap</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-030")]
    [DataRow("        var o = new { X\n\n                          = 1 };", DisplayName = "Blank line in front of the equals")]
    [DataRow("        var o = new { X =\n\n                          1 };", DisplayName = "Blank line behind the equals")]
    public void BlankLinesInTheGapGoWithTheJoin(string statement)
    {
        AssertRuleResult(WrapInMethod(statement),
                         WrapInMethod("        var o = new\n                {\n                    X = 1\n                };"));
    }

    /// <summary>
    /// Verifies that a raw string literal that spans several lines starts on the <c>=</c> line of the member and keeps its own
    /// layout under its opening quotes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void MultiLineRawStringValueStartsOnTheEqualsLine()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 void M()
                                 {
                                     var o = new
                                             {
                                                 S =
                                                     """
                                                     a
                                                     """
                                             };
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    void M()
                                    {
                                        var o = new
                                                {
                                                    S = """
                                                        a
                                                        """
                                                };
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a nested anonymous object as the value of a member: the outer and the inner member each join their <c>=</c>, and
    /// the inner object's braces stand under its <c>new</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-BREAK-021")]
    public void NestedAnonymousObjectJoinsTheEqualsOnEveryLevel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var o = new { X
                                                       = new { Y
                                                                   = 2 } };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var o = new
                                                {
                                                    X = new
                                                        {
                                                            Y = 2
                                                        }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the join does not depend on the parent of the anonymous object: as a returned value, an argument, the
    /// expression of a <c>select</c> clause, and the value of a switch arm, the member joins its <c>=</c>
    /// </summary>
    /// <param name="statement">The statement with the wrapped member</param>
    /// <param name="joined">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [DataRow("        return new { X\n            = 1 };", "        return new\n               {\n                   X = 1\n               };", DisplayName = "Return")]
    [DataRow("        Use(new { X\n            = 1 });\n\n        return null;", "        Use(new\n            {\n                X = 1\n            });\n\n        return null;", DisplayName = "Argument")]
    [DataRow("        return from v in a\n               select new { V\n                   = v };", "        return from v in a\n               select new\n                      {\n                          V = v\n                      };", DisplayName = "Select clause")]
    [DataRow("        return x switch\n               {\n                   0 => new { X\n                       = 1 },\n                   _ => null,\n               };", "        return x switch\n               {\n                   0 => new\n                        {\n                            X = 1\n                        },\n                   _ => null,\n               };", DisplayName = "Switch arm")]
    public void TheJoinHoldsForEveryParent(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Wraps statements in a method <c>M</c> of a class <c>C</c> with the usings and members they use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System.Linq;\n\nclass C\n{{\n    object M(int x, int[] a)\n    {{\n{statements}\n    }}\n\n    static void Use(object value)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}