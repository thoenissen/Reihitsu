using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for comments next to <c>is</c> and <c>as</c> in
/// <see cref="RH5049CommentsMustNotBePlacedAfterBinaryOperatorAnalyzer"/>
/// </summary>
[TestClass]
public class RH5049TypeTestAndConversionAnalyzerTests : AnalyzerTestsBase<RH5049CommentsMustNotBePlacedAfterBinaryOperatorAnalyzer>
{
    #region Methods

    /// <summary>
    /// Puts an expression into a method
    /// </summary>
    /// <param name="expression">Expression, which may hold markup</param>
    /// <returns>The source</returns>
    private static string InMethod(string expression)
    {
        return $$"""
                 internal enum Color
                 {
                     Red
                 }

                 internal record Point(int X, int Y);

                 internal class Example
                 {
                     private void Run(object o, int[] items, int i)
                     {
                         _ = {{expression}};
                     }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example of comments behind a binary operator, <c>is</c>, and <c>as</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5049-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExample(string endOfLine)
    {
        const string source = """
                              enum Color
                              {
                                  Red
                              }

                              class C
                              {
                                  bool M(bool a, bool b, object o, int x)
                                  {
                                      var sum = 1 + {|RH5049:// second|}
                                                2;
                                      var value = o ??
                                          {|RH5049:// fallback|}
                                          x;
                                      var text = o as {|RH5049:/* text */|} string;
                                      var isRed = o is {|RH5049:/* color */|} Color.Red;
                                      var isNull = o is {|RH5049:/* null */|} null;
                                      var isAny = o is {|RH5049:/* any */|} { };
                                      var isSet = o is not /* null */ null;
                                      var isNumber = o is int or
                                          // wide
                                          long;
                                      _ = (sum, value, text, isRed, isNull, isAny, isSet, isNumber);

                                      return a
                                             // why b
                                             && b;
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that a comment directly behind <c>is</c> or <c>as</c> is reported in front of a type or <c>var</c>, with or without
    /// a name behind it
    /// </summary>
    /// <param name="expression">Expression whose comment is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5049-001")]
    [DataRow("o is {|RH5049:/*c*/|} string")]
    [DataRow("o is {|RH5049:/*c*/|} string text")]
    [DataRow("o is {|RH5049:/*c*/|} var value")]
    [DataRow("o as {|RH5049:/*c*/|} string")]
    public async Task VerifyCommentInFrontOfATypeIsReported(string expression)
    {
        await Verify(InMethod(expression));
    }

    /// <summary>
    /// Verifies that a comment directly behind <c>is</c> is reported in front of a constant, a relational, or a negated pattern
    /// </summary>
    /// <param name="expression">Expression whose comment is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5049-001")]
    [DataRow("o is {|RH5049:/*c*/|} null")]
    [DataRow("o is {|RH5049:/*c*/|} 1")]
    [DataRow("o is {|RH5049:/*c*/|} Color.Red")]
    [DataRow("i is {|RH5049:/*c*/|} > 1")]
    [DataRow("o is {|RH5049:/*c*/|} not null")]
    public async Task VerifyCommentInFrontOfAConstantRelationalOrNegatedPatternIsReported(string expression)
    {
        await Verify(InMethod(expression));
    }

    /// <summary>
    /// Verifies that a comment directly behind <c>is</c> is reported in front of a pattern with braces, brackets, or parentheses
    /// </summary>
    /// <param name="expression">Expression whose comment is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5049-001")]
    [DataRow("o is {|RH5049:/*c*/|} { }")]
    [DataRow("o is {|RH5049:/*c*/|} Point { }")]
    [DataRow("o is {|RH5049:/*c*/|} Point(1, 2)")]
    [DataRow("items is {|RH5049:/*c*/|} [1]")]
    [DataRow("o is {|RH5049:/*c*/|} (int or long)")]
    public async Task VerifyCommentInFrontOfAPatternWithDelimitersIsReported(string expression)
    {
        await Verify(InMethod(expression));
    }

    /// <summary>
    /// Verifies that a comment in front of <c>is</c> or <c>as</c>, and one behind an operator inside a pattern, is not reported
    /// </summary>
    /// <param name="expression">Expression whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5049-001")]
    [DataRow("o is not /*c*/ null")]
    [DataRow("o is null or /*c*/ 1")]
    [DataRow("o is not null and /*c*/ 1")]
    [DataRow("i is > /*c*/ 1")]
    [DataRow("o /*c*/ is string")]
    [DataRow("o /*c*/ is null")]
    [DataRow("o /*c*/ as string")]
    public async Task VerifyCommentInFrontOfIsOrBehindAPatternOperatorIsNotReported(string expression)
    {
        await Verify(InMethod(expression));
    }

    #endregion // Tests
}