using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5127: Attribute arguments should either all be on one line or each on its own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5127";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a line break stands between the first and the last token of an argument, in a gap or in the text of a
    /// string. A line break in the text of a delimited comment does not count (RH5127-002)
    /// </summary>
    /// <param name="argument">Argument</param>
    /// <returns><see langword="true"/> if the argument holds a line break; otherwise, <see langword="false"/></returns>
    private static bool HoldsLineBreak(AttributeArgumentSyntax argument)
    {
        if (SyntaxNodeUtilities.IsSingleLine(argument))
        {
            return false;
        }

        SyntaxToken? previousToken = null;

        foreach (var token in argument.DescendantTokens())
        {
            if ((previousToken != null && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken.Value, token))
                || SyntaxNodeUtilities.IsSingleLineSpan(argument.SyntaxTree, token.Span) == false)
            {
                return true;
            }

            previousToken = token;
        }

        return false;
    }

    /// <summary>
    /// Reports an attribute argument list that is multi-line and in which two neighbouring arguments share a line (RH5127-001
    /// to RH5127-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnAttributeArgumentList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var argumentList = (AttributeArgumentListSyntax)context.Node;
        var arguments = argumentList.Arguments;
        var separatesArguments = false;
        var sharesLine = false;

        for (var argumentIndex = 1; argumentIndex < arguments.Count; argumentIndex++)
        {
            var comma = arguments.GetSeparator(argumentIndex - 1);

            if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(arguments[argumentIndex - 1].GetLastToken(), comma)
                || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(comma, arguments[argumentIndex].GetFirstToken()))
            {
                separatesArguments = true;
            }
            else
            {
                sharesLine = true;
            }
        }

        if (sharesLine == false)
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax (RH5127-006), so the verdict covers the entire
        // tree rather than the analyzed argument list. Attribute argument lists nest in each other only in a file that does
        // not compile; where that file has malformed syntax, asking first also keeps the arguments of nested lists from being
        // walked once per level
        if (errorVerdicts.ContainsError(argumentList.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        if (separatesArguments || arguments.Any(HoldsLineBreak))
        {
            context.ReportDiagnostic(CreateDiagnostic(argumentList.GetLocation()));
        }
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnAttributeArgumentList(nodeContext, errorVerdicts),
                                         SyntaxKind.AttributeArgumentList);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    #endregion // DiagnosticAnalyzer
}