using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// Finds code that another rule reports for standing on one line, for which the RH5120, RH5121, and RH5122 code fixes are
/// withheld (RH5120-008, RH5121-007, RH5122-007)
/// </summary>
internal static class ReportedSingleLineCodeUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a statement is, or stands at any depth inside, code that another rule reports for standing on one
    /// line and whose fix a line break inside the statement would take away (RH5120-008, RH5121-007, RH5122-007): a block that
    /// RH5403 or RH5417 reports, or a body of an <c>if</c> or <c>else</c> that RH5405 reports on the line on which its header ends
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <returns><see langword="true"/> if the statement stands in such code; otherwise, <see langword="false"/></returns>
    public static bool IsInsideCodeReportedForOneLine(StatementSyntax statement)
    {
        return statement.AncestorsAndSelf()
                        .OfType<StatementSyntax>()
                        .Any(static ancestor => ancestor switch
                                                {
                                                    BlockSyntax block => RH5403StatementMustNotBeOnSingleLineAnalyzer.IsReported(block)
                                                                         || RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.IsReported(block),
                                                    _ => ancestor.Parent is IfStatementSyntax or ElseClauseSyntax
                                                         && RH5405BracesMustNotBeOmittedAnalyzer.IsReported(ancestor)
                                                         && StartsOnHeaderLine(ancestor)
                                                });
    }

    /// <summary>
    /// Determines whether a body starts on the line on which its header ends, as SHARED-BRACE-002 decides it: no line break
    /// outside a comment stands between the two
    /// </summary>
    /// <param name="body">The body</param>
    /// <returns><see langword="true"/> if the body starts on the line of its header; otherwise, <see langword="false"/></returns>
    private static bool StartsOnHeaderLine(StatementSyntax body)
    {
        var firstToken = body.GetFirstToken();

        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(firstToken.GetPreviousToken(), firstToken) == false;
    }

    #endregion // Methods
}