using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.BlankLines.Utilities;

namespace Reihitsu.Formatter.Pipeline.BlankLines.Rewriter;

/// <summary>
/// Subphase that inserts blank lines after break statements, and in front of a switch section behind a section that ends in
/// a <see langword="break"/> (FMT-BLANK-004) or with a closing brace (FMT-BLANK-025). A formatting root that is itself a statement or switch section
/// has no sibling in front of it, and the node-level entry points write back its leading trivia as it stands in the
/// document (FMT-PIPE-018)
/// </summary>
internal sealed class BlankLineBreakSpacingRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Shared blank-line query and edit collaborator
    /// </summary>
    private readonly BlankLineEditor _editor;

    /// <summary>
    /// Cancellation token of the current blank-line subphase
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="editor">Shared blank-line query and edit collaborator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public BlankLineBreakSpacingRewriter(BlankLineEditor editor, CancellationToken cancellationToken)
    {
        _editor = editor;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the specified switch section ends in a <see langword="break"/> statement, which requires a blank
    /// line before the section that follows it
    /// </summary>
    /// <param name="section">The switch section</param>
    /// <returns><see langword="true"/> if the section ends in a <see langword="break"/> statement</returns>
    internal static bool EndsInBreak(SwitchSectionSyntax section)
    {
        return section.Statements.LastOrDefault() is BreakStatementSyntax;
    }

    /// <summary>
    /// Determines whether the last statement of the specified switch section ends with a closing brace, which requires a
    /// blank line before the section that follows it (FMT-BLANK-025)
    /// </summary>
    /// <param name="section">The switch section</param>
    /// <returns><see langword="true"/> if the last token of the section's last statement is a closing brace</returns>
    private static bool EndsWithClosingBrace(SwitchSectionSyntax section)
    {
        return section.Statements.LastOrDefault()?.GetLastToken().IsKind(SyntaxKind.CloseBraceToken) == true;
    }

    /// <summary>
    /// Ensures the blank line required before a statement that directly follows a <see langword="break"/> statement
    /// </summary>
    /// <param name="statement">The current statement</param>
    /// <param name="previousKind">The kind of the preceding statement</param>
    /// <returns>The statement with a blank line inserted before it, or the original if none is required or one already exists</returns>
    private StatementSyntax EnsureBlankLineAfterBreak(StatementSyntax statement, SyntaxKind previousKind)
    {
        return previousKind == SyntaxKind.BreakStatement
                   ? _editor.EnsureBlankLineBeforeStatement(statement)
                   : statement;
    }

    /// <summary>
    /// Applies break-spacing rules to a statement list
    /// </summary>
    /// <param name="statements">Statements to process</param>
    /// <returns>Updated statement list and a modified flag</returns>
    private (SyntaxList<StatementSyntax> Statements, bool Modified) ApplyBreakSpacing(SyntaxList<StatementSyntax> statements)
    {
        if (statements.Count <= 1)
        {
            return (statements, false);
        }

        var modified = false;
        var newStatements = new StatementSyntax[statements.Count];

        for (var statementIndex = 0; statementIndex < statements.Count; statementIndex++)
        {
            newStatements[statementIndex] = statements[statementIndex];
        }

        for (var statementIndex = 1; statementIndex < statements.Count; statementIndex++)
        {
            var currentStatement = newStatements[statementIndex];
            var updatedStatement = EnsureBlankLineAfterBreak(currentStatement, newStatements[statementIndex - 1].Kind());

            if (updatedStatement == currentStatement)
            {
                continue;
            }

            newStatements[statementIndex] = updatedStatement;
            modified = true;
        }

        return (SyntaxFactory.List(newStatements), modified);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc />
    public override SyntaxNode VisitBlock(BlockSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (BlockSyntax)base.VisitBlock(node);

        if (node == null)
        {
            return null;
        }

        var result = ApplyBreakSpacing(node.Statements);

        return result.Modified
                   ? node.WithStatements(result.Statements)
                   : node;
    }

    /// <inheritdoc />
    public override SyntaxNode VisitSwitchSection(SwitchSectionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (SwitchSectionSyntax)base.VisitSwitchSection(node);

        if (node == null)
        {
            return null;
        }

        var result = ApplyBreakSpacing(node.Statements);

        return result.Modified
                   ? node.WithStatements(result.Statements)
                   : node;
    }

    /// <inheritdoc />
    public override SyntaxNode VisitSwitchStatement(SwitchStatementSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (SwitchStatementSyntax)base.VisitSwitchStatement(node);

        if (node == null)
        {
            return null;
        }

        var sections = node.Sections;

        if (sections.Count <= 1)
        {
            return node;
        }

        var modified = false;
        var newSections = new SwitchSectionSyntax[sections.Count];

        for (var sectionIndex = 0; sectionIndex < sections.Count; sectionIndex++)
        {
            newSections[sectionIndex] = sections[sectionIndex];
        }

        for (var sectionIndex = 1; sectionIndex < sections.Count; sectionIndex++)
        {
            var previousSection = newSections[sectionIndex - 1];
            var section = newSections[sectionIndex];
            SwitchSectionSyntax updatedSection;

            if (EndsInBreak(previousSection))
            {
                updatedSection = _editor.EnsureBlankLineBeforeSection(section);
            }
            else if (EndsWithClosingBrace(previousSection))
            {
                var firstToken = section.GetFirstToken();
                var updatedToken = _editor.EnsureBlankLinesAtSeparationPoints(firstToken,
                                                                              previousSection.GetLastToken()
                                                                                             .TrailingTrivia
                                                                                             .Any(SyntaxTriviaUtilities.EndsLine));

                updatedSection = updatedToken == firstToken
                                     ? section
                                     : section.ReplaceToken(firstToken, updatedToken);
            }
            else
            {
                continue;
            }

            if (updatedSection == section)
            {
                continue;
            }

            newSections[sectionIndex] = updatedSection;
            modified = true;
        }

        return modified
                   ? node.WithSections(SyntaxFactory.List(newSections))
                   : node;
    }

    #endregion // CSharpSyntaxVisitor
}