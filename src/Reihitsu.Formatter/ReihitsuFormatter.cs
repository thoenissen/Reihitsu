using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Pipeline;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.DocumentationComments;
using Reihitsu.Formatter.Pipeline.Precheck;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;
using Reihitsu.Formatter.Pipeline.UsingDirectives;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter;

/// <summary>
/// Reihitsu code formatter
/// </summary>
public static partial class ReihitsuFormatter
{
    #region Constants

    /// <summary>
    /// The configurable structural transforms the node-level entry points skip. Code fixes format the node they changed
    /// through those entry points, so a transform listed here would rewrite code the fix was not asked to change; document-level
    /// formatting runs every transform
    /// </summary>
    private const ConfigurableStructuralTransforms CodeFixDisabledStructuralTransforms = ConfigurableStructuralTransforms.AccessorExpressionBody;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Formats an entire document by applying all formatting rules and wraps the lines over the maximum line length.
    /// Version-dependent rules follow the language version of the document's parse options, clamped to the newest supported version
    /// </summary>
    /// <param name="document">The Roslyn Document to format</param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new Document with formatting applied, or the document unchanged when the formatter refuses it
    /// as unsupported, which the result reports (FMT-UNSUP-001), or when it has a syntax error, is generated, or holds code that
    /// another build hides (FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-033), which the result does not report
    /// </returns>
    public static async Task<FormattingResult<Document>> FormatDocumentAsync(Document document,
                                                                             int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                                             CancellationToken cancellationToken = default)
    {
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        if (syntaxTree == null)
        {
            return new FormattingResult<Document>(document, null);
        }

        var root = await syntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);

        if (ReihitsuFormatterHelpers.GetDocumentSkipReason(syntaxTree, false, cancellationToken) != DocumentSkipReason.None)
        {
            return new FormattingResult<Document>(document, null);
        }

        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var context = new FormattingContext(endOfLine, languageVersion: LanguageVersionResolver.Resolve(syntaxTree.Options))
                      {
                          MaximumLineLength = maximumLineLength
                      };
        var result = FormattingPipeline.ExecuteDocument(root, context, phaseObserver: null, cancellationToken: cancellationToken);

        return result.Unsupported != null
                   ? new FormattingResult<Document>(document, result.Unsupported)
                   : new FormattingResult<Document>(document.WithSyntaxRoot(result.Output), null);
    }

    /// <summary>
    /// Formats a syntax tree by applying all formatting rules and wraps the lines over the maximum line length.
    /// Use this overload when no Workspace/Document context is available.
    /// Version-dependent rules follow the language version of the tree's parse options, clamped to the newest supported version
    /// </summary>
    /// <param name="syntaxTree">The syntax tree to format</param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="isNotGenerated">Whether the caller states that the tree is not generated, so that a marker in the file header does not count (FMT-PIPE-006)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new SyntaxTree with formatting applied, or the tree unchanged when the formatter refuses it as
    /// unsupported, which the result reports (FMT-UNSUP-001), or when it has a syntax error, is generated, or holds code that
    /// another build hides (FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-033), which the result does not report
    /// </returns>
    public static FormattingResult<SyntaxTree> FormatSyntaxTree(SyntaxTree syntaxTree,
                                                                int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                                bool isNotGenerated = false,
                                                                CancellationToken cancellationToken = default)
    {
        if (ReihitsuFormatterHelpers.GetDocumentSkipReason(syntaxTree, isNotGenerated, cancellationToken) != DocumentSkipReason.None)
        {
            return new FormattingResult<SyntaxTree>(syntaxTree, null);
        }

        var root = syntaxTree.GetRoot(cancellationToken);

        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var context = new FormattingContext(endOfLine, languageVersion: LanguageVersionResolver.Resolve(syntaxTree.Options))
                      {
                          MaximumLineLength = maximumLineLength
                      };
        var result = FormattingPipeline.ExecuteDocument(root, context, phaseObserver: null, cancellationToken: cancellationToken);

        return result.Unsupported != null
                   ? new FormattingResult<SyntaxTree>(syntaxTree, result.Unsupported)
                   : new FormattingResult<SyntaxTree>(syntaxTree.WithRootAndOptions(result.Output, syntaxTree.Options), null);
    }

    /// <summary>
    /// Formats a specific syntax node and its descendants.
    /// Useful for code fix providers that need to format only a
    /// newly generated or modified node rather than the full document
    /// </summary>
    /// <param name="node">The syntax node to format</param>
    /// <param name="indentLevel">
    /// The indentation level of the node within its containing document. When it is negative, the node is laid out at the
    /// depth the indentation phase gives its first token at its position in its tree, which is 0 for a node without a parent
    /// </param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new SyntaxNode with formatting applied, or the node unchanged when the formatter refuses it as
    /// unsupported, which the result reports with a location in the node's syntax tree (FMT-UNSUP-001, FMT-UNSUP-002)
    /// </returns>
    /// <remarks>
    /// Unlike the document- and tree-level entry points, this overload intentionally omits the
    /// syntax-error and auto-generated guards. It operates on a caller-supplied node — typically a
    /// freshly generated or detached subtree produced by a code fix — that has no file header to
    /// inspect and is not expected to carry whole-file error diagnostics. Callers are responsible for
    /// passing a node that is safe to format. Like every node-level entry point, it keeps single-statement
    /// accessor blocks instead of converting them to expression bodies, and keeps the accessor list of get-only
    /// properties and indexers instead of converting them to expression-bodied members, and applies no region requirement
    /// (FMT-PIPE-028). Version-dependent rules follow the language version
    /// of the tree that Roslyn reports as the node's syntax tree, whether or not the node has a parent; a node that reports a tree
    /// with the default parse options is formatted for the newest supported version. A node that is part of a tree is formatted as
    /// a root without a parent: the code in front of it and behind it, and the construct it stands in, are not read, so it gets the
    /// result the same node without a parent gets at the same depth, and its caller decides what stands around the result
    /// </remarks>
    public static FormattingResult<SyntaxNode> FormatNode(SyntaxNode node,
                                                          int indentLevel = -1,
                                                          int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                          CancellationToken cancellationToken = default)
    {
        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(node);
        var baseIndentLevel = indentLevel >= 0 ? indentLevel : SyntaxIndentationUtilities.ComputeIndentLevel(node);
        var context = new FormattingContext(endOfLine, baseIndentLevel, LanguageVersionResolver.Resolve(node.SyntaxTree.Options))
                      {
                          PreserveRootDocumentationBoundary = node is not CompilationUnitSyntax,
                          DisabledStructuralTransforms = CodeFixDisabledStructuralTransforms,
                          FormatsRegionDirectives = false,
                          NormalizesDisabledText = false,
                          MaximumLineLength = maximumLineLength
                      };

        var detachedNode = ReihitsuFormatterHelpers.Detach(node, cancellationToken);
        var result = FormattingPipeline.Execute(detachedNode, context, cancellationToken);

        return result.Unsupported != null
                   ? new FormattingResult<SyntaxNode>(node, MapToCallerTree(result.Unsupported, detachedNode, node))
                   : result;
    }

    /// <summary>
    /// Formats a specific syntax node using document-derived indentation and line-ending context.
    /// Only the targeted node is rewritten back into the document; callers that intend document-wide
    /// formatting should use <see cref="FormatDocumentAsync(Document, int, CancellationToken)"/> instead
    /// </summary>
    /// <param name="document">The Roslyn Document containing the target node</param>
    /// <param name="targetNode">The syntax node to format. Must belong to the document's syntax tree</param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new Document with only the targeted node formatted, or the document unchanged when the
    /// formatter refuses the target as unsupported, which the result reports (FMT-UNSUP-001, FMT-UNSUP-002)
    /// </returns>
    /// <remarks>
    /// Single-statement accessor blocks inside the target are kept rather than converted to expression bodies, and
    /// get-only properties and indexers keep their accessor list rather than becoming expression-bodied members,
    /// including when the target is the document root, because this entry point serves code fixes; for the same reason, it
    /// applies no region requirement (FMT-PIPE-028).
    /// Version-dependent rules follow the effective language version of the document's project, clamped to the newest
    /// supported version. The target is formatted as a root without a parent; what the phases need from the document around it
    /// is captured before they run, as plain values: its depth, the column of its first token, the column at which the line of
    /// its first token begins (FMT-PIPE-024), whether the target is the `if` of an `else` on its `else`'s line (FMT-PIPE-036), the construct it stands in, and whether disabled text follows it, which keeps the braces of an empty type at its end (FMT-STRUCT-018).
    /// The target's leading trivia is written back as it stands in the document, in every case — its blank lines, its comments
    /// and documentation comments, and the whitespace in front of its first token — so that token keeps its line and column, and
    /// the target's other lines are laid out from that column (FMT-PIPE-017, FMT-PIPE-018), except that for the `if` of an `else if` on its `else`'s line, the lines placed by the depth are laid out from the start of that line instead (FMT-PIPE-036).
    /// The target's trailing trivia is kept, but the line break that ends it is written in the detected line ending and the
    /// whitespace in front of that line break is removed, as on every other line of the target (FMT-PIPE-010)
    /// </remarks>
    public static Task<FormattingResult<Document>> FormatNodeInDocumentAsync(Document document,
                                                                             SyntaxNode targetNode,
                                                                             int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                                             CancellationToken cancellationToken = default)
    {
        return FormatNodeInDocumentAsync(document, targetNode, [], maximumLineLength, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Formats a specific syntax node in its document as
    /// <see cref="FormatNodeInDocumentAsync(Document, SyntaxNode, int, CancellationToken)"/> does, in the layout-only mode
    /// (FMT-PIPE-035): the target's parts keep their own code, and the target's own tokens are laid out around the parts as
    /// they are kept
    /// </summary>
    /// <param name="document">The Roslyn Document containing the target node</param>
    /// <param name="targetNode">The syntax node to format. Must belong to the document's syntax tree</param>
    /// <param name="parts">
    /// The spans of the target's parts, none of which overlaps another: each part is the run of the target's tokens that lie
    /// inside its span, from its first through its last token. An empty list formats the whole target
    /// </param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new Document with only the targeted node formatted around its parts, or the document
    /// unchanged when the formatter refuses the target as unsupported, which the result reports (FMT-UNSUP-001, FMT-UNSUP-002)
    /// </returns>
    /// <remarks>
    /// A part keeps its code apart from the line breaks the line-break phase removes inside it by a join, and moves as one
    /// piece with its first token, apart from a line that hangs from a token such a join moves, which follows that token.
    /// Whether a construct of the target stays on one line, and the columns of the lines laid out from a token behind a part,
    /// are decided on the parts as kept, and the blank lines between two parts stay as written. A part one of whose later
    /// lines would start left of the line on which the target starts is laid out as if it were no part, and so is the
    /// target's embedded statement when its later lines are not written from it (RH5120-009). The caller formats no document that holds a tab in its code (SHARED-FIX-015)
    /// </remarks>
    public static Task<FormattingResult<Document>> FormatNodeInDocumentAsync(Document document,
                                                                             SyntaxNode targetNode,
                                                                             IReadOnlyList<TextSpan> parts,
                                                                             int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                                             CancellationToken cancellationToken = default)
    {
        return FormatNodeInDocumentAsync(document, targetNode, parts, false, false, maximumLineLength, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Formats a target node inside a containing node, then rewrites only the target node back into the document. The
    /// formatter phases format the containing node, so the target is laid out in the code around it, which is useful when
    /// the phases need that code to lay the target out; the containing node decides no column of the target's first
    /// token, which keeps its line and its column in the document (FMT-PIPE-017, FMT-PIPE-018)
    /// </summary>
    /// <param name="document">The Roslyn Document containing both nodes</param>
    /// <param name="targetNode">The syntax node whose formatted result should be applied</param>
    /// <param name="contextNode">A containing syntax node used while formatting the target</param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new Document with only the targeted node formatted, or the document unchanged when the
    /// formatter refuses the input of its phases as unsupported, which the result reports (FMT-UNSUP-001, FMT-UNSUP-002);
    /// the query form that gives the same answer without formatting is the one SHARED-FIX-010 names
    /// </returns>
    /// <remarks>
    /// Single-statement accessor blocks are kept rather than converted to expression bodies, and get-only properties
    /// and indexers keep their accessor list rather than becoming expression-bodied members, because this entry point
    /// serves code fixes; for the same reason, no region requirement is applied (FMT-PIPE-028). Version-dependent rules
    /// follow the effective language version of the document's project, clamped to the newest supported version. The
    /// target's leading trivia is written back as it stands in the document, and everything in front of the target on
    /// its line stays as it is, so the target's first token keeps its line and its column in the document, also where
    /// the context's layout would put it on another line or in another column; the target's other lines are laid out
    /// as the formatter lays them out from that column, so a line aligned to an anchor on the target's first line stays
    /// on that anchor (FMT-PIPE-017, FMT-PIPE-018). A target that the structural phase splits into several fields is
    /// replaced by all of them, laid out as the phases lay them out, and no field shares a line with another member
    /// (FMT-PIPE-029); for such a target, the phases receive the context without the members of the type that do not share
    /// a line with the target, so a shape the formatter refuses in one of them does not refuse the input (FMT-PIPE-039). The
    /// target's trailing trivia is kept, but the line break that ends it is written in the detected
    /// line ending and the whitespace in front of that line break is removed, as on every other line of the target
    /// (FMT-PIPE-010). The generated-code marker is not checked (FMT-PIPE-006). When the target is the context node,
    /// formatting is delegated to
    /// <see cref="FormatNodeInDocumentAsync(Document, SyntaxNode, int, CancellationToken)"/>
    /// </remarks>
    public static async Task<FormattingResult<Document>> FormatNodeInDocumentWithContextAsync(Document document,
                                                                                              SyntaxNode targetNode,
                                                                                              SyntaxNode contextNode,
                                                                                              int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                                                              CancellationToken cancellationToken = default)
    {
        if (targetNode == contextNode)
        {
            return await FormatNodeInDocumentAsync(document,
                                                   targetNode,
                                                   maximumLineLength,
                                                   cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        if (syntaxTree == null
            || targetNode.SyntaxTree != syntaxTree
            || contextNode.SyntaxTree != syntaxTree
            || contextNode.FullSpan.Contains(targetNode.FullSpan) == false)
        {
            return new FormattingResult<Document>(document, null);
        }

        var root = await syntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);

        // The generated-code marker is not checked, as in FormatNodeInDocumentAsync (FMT-PIPE-006)
        if (ReihitsuFormatterHelpers.HasSyntaxErrors(syntaxTree))
        {
            return new FormattingResult<Document>(document, null);
        }

        if (targetNode is FieldDeclarationSyntax fieldDeclaration
            && SplitsFieldDeclaration(fieldDeclaration))
        {
            return FormatSplitFieldInContext(document, root, fieldDeclaration, contextNode, maximumLineLength, cancellationToken);
        }

        var targetTokenAnnotation = new SyntaxAnnotation();
        var originalFirstToken = targetNode.GetFirstToken();

        // Everything in front of the target's first token is kept as it stands in the document, because only the target
        // is written back, so that token keeps its line and its column there, and the indentation phase lays out the
        // target's other lines from that column, wherever the phases leave the token in the context (FMT-PIPE-017,
        // FMT-PIPE-024)
        var contextResult = FormatContext(document,
                                          targetNode,
                                          contextNode,
                                          ReihitsuFormatterHelpers.ComputeDocumentColumn(originalFirstToken),
                                          (targetTokenAnnotation, null),
                                          maximumLineLength,
                                          cancellationToken);

        if (contextResult.Unsupported != null)
        {
            return new FormattingResult<Document>(document, contextResult.Unsupported);
        }

        var formattedTarget = FindCorrespondingNode(targetNode, contextResult.Output, targetTokenAnnotation);

        if (formattedTarget == null)
        {
            return new FormattingResult<Document>(document, null);
        }

        // The target's leading trivia is written back as it stands in the document, in every case: its blank lines, its
        // comments and directives in their columns, and the whitespace in front of its first token (FMT-PIPE-018). The
        // target's first token therefore stays where the document has it, the column its other lines were laid out from
        var formattedFirstToken = formattedTarget.GetFirstToken();
        var updatedFirstToken = formattedFirstToken.WithLeadingTrivia(originalFirstToken.LeadingTrivia)
                                                   .WithoutAnnotations(targetTokenAnnotation);

        formattedTarget = formattedTarget.ReplaceToken(formattedFirstToken, updatedFirstToken);

        var formattedLastToken = formattedTarget.GetLastToken();
        var originalLastToken = targetNode.GetLastToken();
        var trailingTrivia = TargetWriteBackUtilities.EndTargetLineAsFormatted(originalLastToken.TrailingTrivia,
                                                                               originalLastToken,
                                                                               ReihitsuFormatterHelpers.DetectEndOfLine(root));

        formattedTarget = formattedTarget.ReplaceToken(formattedLastToken, formattedLastToken.WithTrailingTrivia(trailingTrivia));

        return new FormattingResult<Document>(document.WithSyntaxRoot(root.ReplaceNode(targetNode, formattedTarget)), null);
    }

    /// <summary>
    /// Rewrites the using block of one scope of a document as the using-directive phase rewrites it, and nothing else of the
    /// document (FMT-PIPE-030), apart from the whitespace behind the token in front of the block where a line break replaces
    /// it (FMT-USING-013). The phase reads the scope where it stands in the document and is the only phase that runs, so
    /// its output, the scope's indentation in front of a directive it moves onto a line of its own included, is the block's
    /// final layout
    /// </summary>
    /// <param name="document">The Roslyn Document containing the scope</param>
    /// <param name="scope">The compilation unit, namespace, or file-scoped namespace whose using block is organized. Must belong to the document's syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A new Document with the scope's using block organized, or the unchanged document when the block does not change</returns>
    /// <remarks>
    /// Neither syntax errors (FMT-PIPE-005) nor the generated-code marker (FMT-PIPE-006) are checked. The directives of a
    /// namespace nested in the scope are not changed
    /// </remarks>
    public static async Task<Document> OrganizeUsingDirectivesInDocumentAsync(Document document,
                                                                              SyntaxNode scope,
                                                                              CancellationToken cancellationToken = default)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null
            || scope.SyntaxTree != root.SyntaxTree)
        {
            return document;
        }

        var context = new FormattingContext(ReihitsuFormatterHelpers.DetectEndOfLine(root),
                                            languageVersion: LanguageVersionResolver.Resolve(document.Project.ParseOptions));

        var organizedRoot = UsingDirectiveOrderingPhase.OrganizeScope(root, scope, context, cancellationToken);

        return ReferenceEquals(organizedRoot, root)
                   ? document
                   : document.WithSyntaxRoot(organizedRoot);
    }

    /// <summary>
    /// Lays out one element of a single-line documentation comment as the documentation-comment phase lays it out, and
    /// nothing else of the document (FMT-PIPE-032). The element is laid out where it stands in the document: every line it
    /// gains starts with the indentation in front of the <c>///</c> on the line of its start tag and ends with the
    /// document's line ending, so the phase's output is the element's final text. No line of
    /// the element keeps whitespace at its end, also when the element is not rebuilt
    /// </summary>
    /// <param name="document">The Roslyn Document containing the element</param>
    /// <param name="element">The element, closed by an end tag of its own, in a <c>///</c> comment that starts its own line. Must belong to the document's syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A new Document with the element laid out, or the unchanged document when the element is already in a canonical shape and none of its lines ends in whitespace</returns>
    /// <remarks>
    /// Neither syntax errors (FMT-PIPE-005) nor the generated-code marker (FMT-PIPE-006) are checked, and no input is
    /// refused as unsupported (FMT-UNSUP-002)
    /// </remarks>
    public static async Task<Document> FormatDocumentationElementInDocumentAsync(Document document,
                                                                                 XmlElementSyntax element,
                                                                                 CancellationToken cancellationToken = default)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null
            || element.SyntaxTree != root.SyntaxTree)
        {
            return document;
        }

        var syntaxTree = DocumentationCommentFormattingPhase.LayOutElement(root.SyntaxTree,
                                                                           element,
                                                                           ReihitsuFormatterHelpers.DetectEndOfLine(root),
                                                                           cancellationToken);

        return ReferenceEquals(syntaxTree, root.SyntaxTree)
                   ? document
                   : document.WithText(await syntaxTree.GetTextAsync(cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Determines whether the structural phase splits the field declaration into one declaration per declarator: it has more
    /// than one declarator, is a member of a class, struct, record, interface, or union, has no disabled text in its leading
    /// trivia, and has no documentation comment (FMT-STRUCT-022, FMT-STRUCT-030, FMT-PIPE-031). Whether the formatter refuses
    /// the declaration as unsupported is not part of the answer; <see cref="FindUnsupportedSyntax(SyntaxNode)"/> answers that
    /// </summary>
    /// <param name="fieldDeclaration">The field declaration</param>
    /// <returns><see langword="true"/> if the formatter splits the declaration; otherwise, <see langword="false"/></returns>
    public static bool SplitsFieldDeclaration(FieldDeclarationSyntax fieldDeclaration)
    {
        return FieldDeclarationSplitTransform.Splits(fieldDeclaration);
    }

    /// <summary>
    /// Gets the reason whole-document formatting (<see cref="FormatDocumentAsync"/>, <see cref="FormatSyntaxTree"/>) leaves the
    /// tree unchanged before its phases run: a syntax error (FMT-PIPE-005), else a generated marker in the file header
    /// (FMT-PIPE-006), else a hiding carrier (FMT-PIPE-033). The command-line tool, the pipeline trace, and the playground ask it
    /// to name such a document as skipped, each with its own message. The unsupported-shape precheck is not asked; the
    /// formatting result reports it (FMT-UNSUP-001)
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The first reason that applies, or <see cref="DocumentSkipReason.None"/> when whole-document formatting runs its phases</returns>
    public static DocumentSkipReason GetDocumentSkipReason(SyntaxTree syntaxTree, CancellationToken cancellationToken = default)
    {
        return GetDocumentSkipReason(syntaxTree, false, cancellationToken);
    }

    /// <summary>
    /// Gets the reason <see cref="FormatSyntaxTree"/> leaves the tree unchanged before its phases run, as
    /// <see cref="GetDocumentSkipReason(SyntaxTree, CancellationToken)"/> does, for a caller that knows whether the tree is not
    /// generated, such as the command-line tool with the user's <c>generated_code</c> setting
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <param name="isNotGenerated">Whether the caller states that the tree is not generated, so that a marker in the file header does not count (FMT-PIPE-006)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The first reason that applies, or <see cref="DocumentSkipReason.None"/> when the phases run</returns>
    public static DocumentSkipReason GetDocumentSkipReason(SyntaxTree syntaxTree, bool isNotGenerated, CancellationToken cancellationToken = default)
    {
        return ReihitsuFormatterHelpers.GetDocumentSkipReason(syntaxTree, isNotGenerated, cancellationToken);
    }

    /// <summary>
    /// Gets the syntax errors for which whole-document formatting leaves the tree unchanged (FMT-PIPE-005): its error-level
    /// diagnostics, in the order the parser reports them. The tree has a syntax error exactly when this list is not empty
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <returns>The syntax errors; empty when the tree has none</returns>
    public static IReadOnlyList<Diagnostic> GetSyntaxErrors(SyntaxTree syntaxTree)
    {
        return ReihitsuFormatterHelpers.GetSyntaxErrors(syntaxTree).ToList();
    }

    /// <summary>
    /// Determines whether the tree holds a hiding carrier (FMT-PIPE-033): a multi-line string literal or delimited comment that
    /// starts inside a conditional group and holds a line another build reads as an <c>#elif</c>, <c>#else</c>, or <c>#endif</c>
    /// directive. Whole-document formatting leaves such a tree unchanged (<see cref="GetDocumentSkipReason(SyntaxTree, CancellationToken)"/>); a code fix asks
    /// it when it registers, about every document it changes (SHARED-FIX-012)
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the tree holds a hiding carrier; otherwise, <see langword="false"/></returns>
    public static bool HoldsHidingCarrier(SyntaxTree syntaxTree, CancellationToken cancellationToken = default)
    {
        return ReihitsuFormatterHelpers.HoldsHidingCarrier(syntaxTree.GetRoot(cancellationToken));
    }

    /// <summary>
    /// Finds the shape for which the formatter refuses the node as the input of its phases, by the precheck's own predicate,
    /// without formatting the node; text outside the node does not decide it (FMT-UNSUP-003, FMT-UNSUP-007). A code fix asks
    /// it when it registers; SHARED-FIX-010 states which query form a fix asks
    /// </summary>
    /// <param name="node">The node the formatter would receive</param>
    /// <returns>The unsupported shape that starts first in the node's text, with its location in the node's syntax tree, or <see langword="null"/> when the formatter does not refuse the node</returns>
    public static UnsupportedSyntax FindUnsupportedSyntax(SyntaxNode node)
    {
        return PrecheckPhase.FindUnsupportedSyntax(node);
    }

    /// <summary>
    /// Finds the shape for which <see cref="FormatNodeInDocumentWithContextAsync"/> refuses a target in a context, by the
    /// precheck's own predicate, without formatting them: it answers for the input that entry point gives the phases, which,
    /// for a target the field split splits, is the context without the members that do not share a line with the target
    /// (FMT-PIPE-039, FMT-UNSUP-002, FMT-UNSUP-007). SHARED-FIX-010 states which query form a code fix asks when it
    /// registers
    /// </summary>
    /// <param name="targetNode">The target the entry point would receive</param>
    /// <param name="contextNode">The containing node the entry point would receive</param>
    /// <returns>
    /// The unsupported shape that starts first in the input of the phases, with its location in the caller's syntax tree, or
    /// <see langword="null"/> when the entry point does not refuse the target in the context
    /// </returns>
    public static UnsupportedSyntax FindUnsupportedSyntax(SyntaxNode targetNode, SyntaxNode contextNode)
    {
        if (targetNode.SyntaxTree != contextNode.SyntaxTree
            || contextNode.FullSpan.Contains(targetNode.FullSpan) == false)
        {
            return null;
        }

        if (IsSplitFieldInContext(targetNode, contextNode) == false)
        {
            return PrecheckPhase.FindUnsupportedSyntax(contextNode);
        }

        var phaseInput = CreatePhaseInput(targetNode, targetNode, contextNode, out var leftOutSpans);
        var unsupported = PrecheckPhase.FindUnsupportedSyntax(phaseInput);

        return unsupported == null
                   ? null
                   : MapToCallerTree(unsupported, phaseInput, contextNode, leftOutSpans);
    }

    /// <summary>
    /// Formats a specific syntax node in its document in the layout-only mode, as
    /// <see cref="FormatNodeInDocumentAsync(Document, SyntaxNode, IReadOnlyList{TextSpan}, int, CancellationToken)"/> does, and,
    /// where the caller asks for it, keeps the lines above each part with the part (FMT-PIPE-037): the comment,
    /// documentation-comment, and directive lines between the line in front of the part and the part's first line keep their
    /// text and move with the part by its shift, apart from the lines that keep their column. Where the caller asks for it as
    /// well, every line break inside a part stays, so no line break of a part is joined or moved (FMT-PIPE-038)
    /// </summary>
    /// <param name="document">The Roslyn Document containing the target node</param>
    /// <param name="targetNode">The syntax node to format. Must belong to the document's syntax tree</param>
    /// <param name="parts">
    /// The spans of the target's parts, none of which overlaps another: each part is the run of the target's tokens that lie
    /// inside its span, from its first through its last token. An empty list formats the whole target
    /// </param>
    /// <param name="keepsLinesAboveParts">Whether the lines above each part stay with the part</param>
    /// <param name="keepsLineBreaksInParts">Whether every line break inside a part stays in its gap (FMT-PIPE-038)</param>
    /// <param name="maximumLineLength">The maximum line length, or the default of 150 when the caller passes none (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new Document with only the targeted node formatted around its parts, or the document
    /// unchanged when the formatter refuses the target as unsupported, which the result reports (FMT-UNSUP-001, FMT-UNSUP-002)
    /// </returns>
    /// <remarks>
    /// A part whose lines above it would, by its shift, start a moving line left of the line on which the target starts keeps
    /// its code, and its lines above are laid out as the phases lay out the gap in front of it. The caller formats no document
    /// that holds a tab in its code (SHARED-FIX-015)
    /// </remarks>
    internal static async Task<FormattingResult<Document>> FormatNodeInDocumentAsync(Document document,
                                                                                     SyntaxNode targetNode,
                                                                                     IReadOnlyList<TextSpan> parts,
                                                                                     bool keepsLinesAboveParts,
                                                                                     bool keepsLineBreaksInParts,
                                                                                     int maximumLineLength = FormattingContext.DefaultMaximumLineLength,
                                                                                     CancellationToken cancellationToken = default)
    {
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        if (syntaxTree == null)
        {
            return new FormattingResult<Document>(document, null);
        }

        var root = await syntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);

        // The generated-code marker is not checked: a code fix runs only where an analyzer reported, so the analyzers'
        // decision on generated code governs (FMT-PIPE-006)
        if (ReihitsuFormatterHelpers.HasSyntaxErrors(syntaxTree))
        {
            return new FormattingResult<Document>(document, null);
        }

        var originalFirstToken = targetNode.GetFirstToken();

        // The target's leading trivia is written back as it stands in the document, so every character in front of its first
        // token is kept, and the indentation phase lays out the target so that the token keeps its column there; no line is
        // moved after the last phase (FMT-PIPE-017, FMT-PIPE-018). For the if of an else if on its else's line, the lines the
        // phase places by the depth are laid out from the start of that line instead (FMT-PIPE-036), and for a statement on
        // its label's line from the first label on that line (FMT-PIPE-041)
        int? rootFirstTokenColumn = targetNode == root
                                        ? null
                                        : ReihitsuFormatterHelpers.ComputeDocumentColumn(originalFirstToken);
        int? rootLineStartColumn = targetNode == root
                                       ? null
                                       : ReihitsuFormatterHelpers.ComputeDocumentLineStartColumn(originalFirstToken);
        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var baseIndentLevel = SyntaxIndentationUtilities.ComputeIndentLevel(targetNode);
        var context = new FormattingContext(endOfLine, baseIndentLevel, LanguageVersionResolver.Resolve(document.Project.ParseOptions))
                      {
                          PreserveRootDocumentationBoundary = targetNode != root,
                          DisabledStructuralTransforms = CodeFixDisabledStructuralTransforms,
                          AddsBraces = IsEmbeddedStatementAPart(targetNode, parts) == false,
                          RootFirstTokenColumn = rootFirstTokenColumn,
                          RootChainBoundary = FluentChainBoundary.From(targetNode),
                          RootConstruct = ReihitsuFormatterHelpers.CaptureRootConstruct(targetNode),
                          FormatsRegionDirectives = false,
                          NormalizesDisabledText = false,
                          IsRootInDocumentKeepingInactiveDirectives = LineEndingUtilities.KeepsDisabledText(root),
                          RootLineStartColumn = rootLineStartColumn,
                          RootDepthAnchorColumn = ReihitsuFormatterHelpers.ComputeDepthAnchorColumn(targetNode),
                          IsRootFollowedByDisabledText = ReihitsuFormatterHelpers.ComputeFollowedByDisabledText(targetNode),
                          IsRootFollowedByIfDirective = SyntaxTriviaUtilities.StartsConditionalGroup(targetNode.GetLastToken(includeZeroWidth: true)
                                                                                                               .GetNextToken(includeZeroWidth: true)),
                          MaximumLineLength = maximumLineLength
                      };
        var lastTokenAnnotation = new SyntaxAnnotation();
        var (detachedTarget, result) = await FormatAroundPartsAsync(targetNode,
                                                                    targetNode == root ? [] : parts,
                                                                    keepsLinesAboveParts,
                                                                    keepsLineBreaksInParts,
                                                                    context,
                                                                    targetNode == root ? null : lastTokenAnnotation,
                                                                    cancellationToken).ConfigureAwait(false);

        if (result.Unsupported != null)
        {
            return new FormattingResult<Document>(document, MapToCallerTree(result.Unsupported, detachedTarget, targetNode));
        }

        var formattedTarget = KeptParts.RemoveMarks(result.Output);

        if (targetNode == root)
        {
            return new FormattingResult<Document>(document.WithSyntaxRoot(formattedTarget), null);
        }

        // The target's leading trivia is written back as it stands in the document, in every case: its blank lines, its
        // comments and documentation comments in their text and columns, and the whitespace in front of its first token
        // (FMT-PIPE-018)
        var formattedFirstToken = formattedTarget.GetFirstToken();

        formattedTarget = formattedTarget.ReplaceToken(formattedFirstToken, formattedFirstToken.WithLeadingTrivia(originalFirstToken.LeadingTrivia));
        formattedTarget = WriteBackTrailingTrivia(formattedTarget, targetNode.GetLastToken(), lastTokenAnnotation, endOfLine);

        return new FormattingResult<Document>(document.WithSyntaxRoot(root.ReplaceNode(targetNode, formattedTarget)), null);
    }

    /// <summary>
    /// Determines whether the caller passes the target's embedded statement as a part of its own, for which the layout-only mode
    /// adds no braces anywhere in the target (FMT-PIPE-045). It is read from the parts the caller passes, so it holds as well
    /// where the statement cannot keep its code
    /// </summary>
    /// <param name="targetNode">The target</param>
    /// <param name="parts">The spans of the parts the caller passes</param>
    /// <returns><see langword="true"/> if the embedded statement is a part; otherwise, <see langword="false"/></returns>
    private static bool IsEmbeddedStatementAPart(SyntaxNode targetNode, IReadOnlyList<TextSpan> parts)
    {
        return SyntaxNodeUtilities.GetEmbeddedStatement(targetNode) is { } embeddedStatement
               && parts.Contains(embeddedStatement.Span);
    }

    /// <summary>
    /// Moves the location of a shape the pipeline found in the copy of a node it received to the same text in the caller's
    /// syntax tree. The copy is the node detached as the root of a tree of its own, so it has the node's text from position 0,
    /// apart from the members left out of it, whose text the copy does not hold, except that a line break of the copy may stand
    /// in for the first characters of such a member (FMT-PIPE-039)
    /// </summary>
    /// <param name="unsupported">The shape, located in the copy</param>
    /// <param name="phaseInput">The copy the pipeline received</param>
    /// <param name="callerNode">The node in the caller's syntax tree</param>
    /// <param name="leftOutSpans">The full spans, in the caller's syntax tree and in ascending order, of the members left out of the copy, each without the characters a line break of the copy stands in for, or <see langword="null"/> when none is</param>
    /// <returns>The shape, located in the caller's syntax tree</returns>
    private static UnsupportedSyntax MapToCallerTree(UnsupportedSyntax unsupported,
                                                     SyntaxNode phaseInput,
                                                     SyntaxNode callerNode,
                                                     IReadOnlyList<TextSpan> leftOutSpans = null)
    {
        if (phaseInput.SyntaxTree == callerNode.SyntaxTree)
        {
            return unsupported;
        }

        var span = unsupported.Location.SourceSpan;
        var offset = callerNode.FullSpan.Start - phaseInput.FullSpan.Start;
        var start = MapPastLeftOutSpans(span.Start + offset, leftOutSpans, isEnd: false);
        var end = span.Length == 0
                      ? start
                      : MapPastLeftOutSpans(span.End + offset, leftOutSpans, isEnd: true);

        return new UnsupportedSyntax(unsupported.Reason, Location.Create(callerNode.SyntaxTree, TextSpan.FromBounds(start, end)));
    }

    /// <summary>
    /// Moves a position of the copy of a context, already offset to the caller's syntax tree as if the copy held every member,
    /// behind the text the copy lacks in front of it: that of each left-out member, without the characters a line break of the
    /// copy stands in for. A start at the place where such a text is missing belongs to the text behind it, an end there to the
    /// text in front of it
    /// </summary>
    /// <param name="position">The position, offset to the caller's syntax tree</param>
    /// <param name="leftOutSpans">The full spans, in the caller's syntax tree and in ascending order, of the members left out of the copy, each without the characters a line break of the copy stands in for, or <see langword="null"/> when none is</param>
    /// <param name="isEnd">Whether the position ends a span</param>
    /// <returns>The position in the caller's syntax tree</returns>
    private static int MapPastLeftOutSpans(int position, IReadOnlyList<TextSpan> leftOutSpans, bool isEnd)
    {
        if (leftOutSpans == null)
        {
            return position;
        }

        var shift = 0;

        foreach (var leftOutSpan in leftOutSpans)
        {
            var startInCopy = leftOutSpan.Start - shift;

            if (startInCopy < position
                || (startInCopy == position && isEnd == false))
            {
                shift += leftOutSpan.Length;
            }
            else
            {
                break;
            }
        }

        return position + shift;
    }

    /// <summary>
    /// Detaches a node-level formatting target from its document as the root of a tree of its own, and marks its last token
    /// so that <see cref="WriteBackTrailingTrivia"/> can find that token where the phases leave it
    /// </summary>
    /// <param name="targetNode">The target node</param>
    /// <param name="lastTokenAnnotation">The annotation for the target's last token, or <see langword="null"/> to mark nothing</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The detached target</returns>
    private static SyntaxNode DetachWithAnnotatedLastToken(SyntaxNode targetNode,
                                                           SyntaxAnnotation lastTokenAnnotation,
                                                           CancellationToken cancellationToken)
    {
        var detachedTarget = ReihitsuFormatterHelpers.Detach(targetNode, cancellationToken);

        if (lastTokenAnnotation == null)
        {
            return detachedTarget;
        }

        var lastToken = detachedTarget.GetLastToken();
        var annotatedTarget = detachedTarget.ReplaceToken(lastToken, lastToken.WithAdditionalAnnotations(lastTokenAnnotation));

        return detachedTarget.SyntaxTree.WithRootAndOptions(annotatedTarget, detachedTarget.SyntaxTree.Options).GetRoot(cancellationToken);
    }

    /// <summary>
    /// Writes the target's trailing trivia back behind the formatted target's last token, which lost it when the target was
    /// formatted as a root of its own (FMT-PIPE-010). The trivia is the author's text behind the target, so each comment in it
    /// is written once: when the phases leave the target's original last token inside the result, behind which they inserted
    /// tokens such as the closing brace of a block wrapped around a body (FMT-STRUCT-001), the comments that token still
    /// carries stay where they are, and only the rest of the trivia, the line break that keeps the code behind the target on
    /// its line among it, is written behind the result's last token, with the line that trivia ends ended as the phases end
    /// every other line of the target. The mark on the original last token is removed
    /// </summary>
    /// <param name="formattedTarget">The formatted target</param>
    /// <param name="originalLastToken">The target's last token as it stands in the document</param>
    /// <param name="lastTokenAnnotation">The annotation that marks the original last token in <paramref name="formattedTarget"/></param>
    /// <param name="endOfLine">The line ending detected for the document</param>
    /// <returns>The formatted target with the trailing trivia written back</returns>
    private static SyntaxNode WriteBackTrailingTrivia(SyntaxNode formattedTarget,
                                                      SyntaxToken originalLastToken,
                                                      SyntaxAnnotation lastTokenAnnotation,
                                                      string endOfLine)
    {
        var formattedLastToken = formattedTarget.GetLastToken();
        var markedTokens = formattedTarget.GetAnnotatedTokens(lastTokenAnnotation).ToList();
        var trailingTrivia = originalLastToken.TrailingTrivia;

        if (formattedLastToken.HasAnnotation(lastTokenAnnotation) == false)
        {
            var keptCommentCount = markedTokens.Sum(static token => token.TrailingTrivia.Count(SyntaxTriviaUtilities.IsCommentTrivia));

            trailingTrivia = RemoveLeadingComments(trailingTrivia, keptCommentCount);
        }

        trailingTrivia = TargetWriteBackUtilities.EndTargetLineAsFormatted(trailingTrivia, originalLastToken, endOfLine);

        return formattedTarget.ReplaceTokens(markedTokens.Append(formattedLastToken).Distinct(),
                                             (original, rewritten) =>
                                             {
                                                 var unmarkedToken = rewritten.WithoutAnnotations(lastTokenAnnotation);

                                                 return original == formattedLastToken
                                                            ? unmarkedToken.WithTrailingTrivia(trailingTrivia)
                                                            : unmarkedToken;
                                             });
    }

    /// <summary>
    /// Removes the first comments of a trivia list, each together with the whitespace in front of it
    /// </summary>
    /// <param name="trivia">The trivia list</param>
    /// <param name="commentCount">The number of comments to remove</param>
    /// <returns>The trivia list without those comments</returns>
    private static SyntaxTriviaList RemoveLeadingComments(SyntaxTriviaList trivia, int commentCount)
    {
        if (commentCount == 0)
        {
            return trivia;
        }

        var remainingTrivia = new List<SyntaxTrivia>(trivia.Count);
        var removedCount = 0;

        foreach (var item in trivia)
        {
            if (removedCount < commentCount
                && SyntaxTriviaUtilities.IsCommentTrivia(item))
            {
                while (remainingTrivia.Count > 0
                       && remainingTrivia[remainingTrivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia))
                {
                    remainingTrivia.RemoveAt(remainingTrivia.Count - 1);
                }

                removedCount++;

                continue;
            }

            remainingTrivia.Add(item);
        }

        return SyntaxFactory.TriviaList(remainingTrivia);
    }

    /// <summary>
    /// Runs the pipeline on a copy of the context in which the target is marked, without the members FMT-PIPE-039 leaves out
    /// when the field split splits the target, with the facts the context entry point gives the phases, each read from the
    /// context as it stands in the document: the document column of the context's first token and the line-start column of its
    /// line, the facts about the construct the context stands in, the code-fix structural transforms, the project's language
    /// version, no region requirement, the target-position fact, and whether disabled text follows the context (FMT-PIPE-017,
    /// FMT-PIPE-024, FMT-PIPE-028, FMT-STRUCT-018)
    /// </summary>
    /// <param name="document">The Roslyn Document containing both nodes</param>
    /// <param name="targetNode">The target node, contained in the context</param>
    /// <param name="contextNode">The containing node that is formatted</param>
    /// <param name="targetFirstTokenColumn">The column the indentation phase lays out the target's other lines from, or <see langword="null"/> when the target's lines are laid out as the phases place them</param>
    /// <param name="annotations">The annotation that marks the target's first token, and the one that marks the target node, or <see langword="null"/> for the latter</param>
    /// <param name="maximumLineLength">The maximum line length the caller passes (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The formatted copy of the context, or the copy unchanged with the unsupported shape it is refused for, located in the
    /// document's syntax tree (FMT-UNSUP-002)
    /// </returns>
    private static FormattingResult<SyntaxNode> FormatContext(Document document,
                                                              SyntaxNode targetNode,
                                                              SyntaxNode contextNode,
                                                              int? targetFirstTokenColumn,
                                                              (SyntaxAnnotation Token, SyntaxAnnotation Node) annotations,
                                                              int maximumLineLength,
                                                              CancellationToken cancellationToken)
    {
        var root = contextNode.SyntaxTree.GetRoot(cancellationToken);

        // Only the target is written back, and its leading trivia as it stands in the document (FMT-PIPE-018), so the
        // whitespace in front of the context's first token is never rewritten and each of its characters counts as one
        // column; the indentation phase keeps that token in its column (FMT-PIPE-017)
        int? rootFirstTokenColumn = contextNode == root
                                        ? null
                                        : ReihitsuFormatterHelpers.ComputeDocumentColumn(contextNode.GetFirstToken());
        int? rootLineStartColumn = contextNode == root
                                       ? null
                                       : ReihitsuFormatterHelpers.ComputeDocumentLineStartColumn(contextNode.GetFirstToken());
        var context = new FormattingContext(ReihitsuFormatterHelpers.DetectEndOfLine(root),
                                            SyntaxIndentationUtilities.ComputeIndentLevel(contextNode),
                                            LanguageVersionResolver.Resolve(document.Project.ParseOptions))
                      {
                          PreserveRootDocumentationBoundary = contextNode != root,
                          DisabledStructuralTransforms = CodeFixDisabledStructuralTransforms,
                          RootFirstTokenColumn = rootFirstTokenColumn,
                          RootConstruct = ReihitsuFormatterHelpers.CaptureRootConstruct(contextNode),
                          FormatsRegionDirectives = false,
                          NormalizesDisabledText = false,
                          IsRootInDocumentKeepingInactiveDirectives = LineEndingUtilities.KeepsDisabledText(root),
                          TargetAnnotation = annotations.Token,
                          TargetFirstTokenColumn = targetFirstTokenColumn,
                          RootLineStartColumn = rootLineStartColumn,
                          IsRootFollowedByDisabledText = ReihitsuFormatterHelpers.ComputeFollowedByDisabledText(contextNode),
                          IsRootFollowedByIfDirective = SyntaxTriviaUtilities.StartsConditionalGroup(contextNode.GetLastToken(includeZeroWidth: true)
                                                                                                                .GetNextToken(includeZeroWidth: true)),
                          MaximumLineLength = maximumLineLength
                      };
        var originalFirstToken = targetNode.GetFirstToken();
        var annotatedTarget = targetNode.ReplaceToken(originalFirstToken, originalFirstToken.WithAdditionalAnnotations(annotations.Token));

        if (annotations.Node != null)
        {
            annotatedTarget = annotatedTarget.WithAdditionalAnnotations(annotations.Node);
        }

        // The copy of the context is the root of a tree of its own, so no phase reaches the code around it (FMT-PIPE-023)
        var contextCopy = CreatePhaseInput(targetNode, annotatedTarget, contextNode, out var leftOutSpans);
        var result = FormattingPipeline.Execute(contextCopy, context, cancellationToken);

        return result.Unsupported != null
                   ? new FormattingResult<SyntaxNode>(contextCopy, MapToCallerTree(result.Unsupported, contextCopy, contextNode, leftOutSpans))
                   : result;
    }

    /// <summary>
    /// Finds a node in a formatted context by following a marked token through the target's internal ancestor path
    /// </summary>
    /// <param name="targetNode">The original target node</param>
    /// <param name="formattedContext">The formatted containing node</param>
    /// <param name="targetTokenAnnotation">The annotation attached to the target's first token</param>
    /// <returns>The corresponding formatted node, or <see langword="null"/> when the marker or structure changed</returns>
    private static SyntaxNode FindCorrespondingNode(SyntaxNode targetNode,
                                                    SyntaxNode formattedContext,
                                                    SyntaxAnnotation targetTokenAnnotation)
    {
        var originalTokenParent = targetNode.GetFirstToken().Parent;

        if (originalTokenParent == null)
        {
            return null;
        }

        var ancestorKinds = new System.Collections.Generic.List<int>();
        var current = originalTokenParent;

        while (true)
        {
            ancestorKinds.Add(current.RawKind);

            if (current == targetNode)
            {
                break;
            }

            current = current.Parent;

            if (current == null)
            {
                return null;
            }
        }

        var annotatedTokens = formattedContext.GetAnnotatedTokens(targetTokenAnnotation)
                                              .Take(2)
                                              .ToArray();

        if (annotatedTokens.Length != 1)
        {
            return null;
        }

        current = annotatedTokens[0].Parent;

        for (var index = 0; index < ancestorKinds.Count; index++)
        {
            var ancestorKind = ancestorKinds[index];

            if (current == null || current.RawKind != ancestorKind)
            {
                return null;
            }

            if (index == ancestorKinds.Count - 1)
            {
                return current;
            }

            current = current.Parent;
        }

        return null;
    }

    #endregion // Methods
}