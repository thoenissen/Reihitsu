using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/>
/// on parentheses around the operand of a spread element written directly behind its <c>..</c>, where the operand starts with
/// a dot: a range without a left operand, whose <c>..</c> written together with the spread's <c>..</c> gives touching
/// dots that the parser composes and rejects, and a real literal without its integer part
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesSpreadOfRangeTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the fix separates the <c>..</c> of a range from the <c>..</c> of the spread element
    /// written directly in front of the removed parentheses, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-008")]
    public async Task FixSeparatesTheRangeFromTheSpreadOperator(string endOfLine)
    {
        await VerifyCodeFixWithEndOfLine(WrapInMethod("        int[] a = [..{|RH3002:(..5)|}];"),
                                         WrapInMethod("        int[] a = [.. ..5];"),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies the further cells of a spread of a parenthesized range without a left operand: behind another element, in a
    /// <c>return</c> statement, and a range without operands, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement as written, with the diagnostic marked</param>
    /// <param name="fixedStatement">The statement once fixed</param>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        int[] a = [1, ..{|RH3002:(..5)|}];", "        int[] a = [1, .. ..5];", "\n", DisplayName = "Behind another element, LF")]
    [DataRow("        int[] a = [1, ..{|RH3002:(..5)|}];", "        int[] a = [1, .. ..5];", "\r\n", DisplayName = "Behind another element, CRLF")]
    [DataRow("        return [..{|RH3002:(..5)|}];", "        return [.. ..5];", "\n", DisplayName = "Return statement, LF")]
    [DataRow("        return [..{|RH3002:(..5)|}];", "        return [.. ..5];", "\r\n", DisplayName = "Return statement, CRLF")]
    [DataRow("        int[] a = [..{|RH3002:(..)|}];", "        int[] a = [.. ..];", "\n", DisplayName = "Range without operands, LF")]
    [DataRow("        int[] a = [..{|RH3002:(..)|}];", "        int[] a = [.. ..];", "\r\n", DisplayName = "Range without operands, CRLF")]
    [Requirement("RH3002-008")]
    public async Task FixSeparatesTheRangeFromTheSpreadOperatorInEachPosition(string statement, string fixedStatement, string endOfLine)
    {
        await VerifyCodeFixWithEndOfLine(WrapInMethod(statement), WrapInMethod(fixedStatement), endOfLine);
    }

    /// <summary>
    /// Verifies the neighbour of the range: the fix separates a real literal written without its integer part from the
    /// <c>..</c> of the spread element in front of the removed parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-008")]
    public async Task FixSeparatesARealLiteralWithoutIntegerPartFromTheSpreadOperator()
    {
        await Verify(WrapInMethod("        int[] a = [..{|RH3002:(.5)|}];"), WrapInMethod("        int[] a = [.. .5];"));
    }

    /// <summary>
    /// Verifies that the fix adds no space where the gap in front of the removed parentheses already separates the two
    /// <c>..</c>: a space, and a block comment on a line of its own
    /// </summary>
    /// <param name="statement">The statement as written, with the diagnostic marked</param>
    /// <param name="fixedStatement">The statement once fixed</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        int[] a = [.. {|RH3002:(..5)|}];", "        int[] a = [.. ..5];", DisplayName = "Space in front of the parentheses")]
    [DataRow("        int[] a = [..\n                  /* c */\n                  {|RH3002:(..5)|}];", "        int[] a = [..\n                  /* c */\n                  ..5];", DisplayName = "Block comment in front of the parentheses")]
    [Requirement("RH3002-008")]
    public async Task FixKeepsTheGapInFrontOfTheParenthesesOfASpreadRange(string statement, string fixedStatement)
    {
        await Verify(WrapInMethod(statement), WrapInMethod(fixedStatement));
    }

    /// <summary>
    /// Verifies that the fix keeps a directive that stands between the <c>..</c> of the spread element and the removed
    /// parentheses, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-008")]
    public async Task FixKeepsADirectiveInFrontOfTheParenthesesOfASpreadRange(string endOfLine)
    {
        await VerifyCodeFixWithEndOfLine(WrapInMethod("        int[] a = [..\n#if DEBUG\n#endif\n            {|RH3002:(..5)|}];"),
                                         WrapInMethod("        int[] a = [..\n#if DEBUG\n#endif\n            ..5];"),
                                         endOfLine);
    }

    /// <summary>
    /// Wraps statements in a method of a class next to the extensions that make a range and a <see cref="double"/> enumerable, so
    /// both can be spread
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $$"""
                 using System;
                 using System.Collections.Generic;

                 static class Enumeration
                 {
                     public static IEnumerator<int> GetEnumerator(this Range range)
                     {
                         for (var i = range.Start.Value; i < range.End.Value; i++)
                         {
                             yield return i;
                         }
                     }

                     public static IEnumerator<int> GetEnumerator(this double value)
                     {
                         yield return (int)value;
                     }
                 }

                 class C
                 {
                     int[] M()
                     {
                 {{statements}}
                         return [];
                     }
                 }
                 """;
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        // Two spreads of parenthesized ranges without a left operand in one collection expression are fixed together
        return new FixAllScenario(WrapInMethod("        int[] a = [..{|#0:(..5)|}, 1, ..{|#1:(..3)|}];"),
                                  WrapInMethod("        int[] a = [.. ..5, 1, .. ..3];"),
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}