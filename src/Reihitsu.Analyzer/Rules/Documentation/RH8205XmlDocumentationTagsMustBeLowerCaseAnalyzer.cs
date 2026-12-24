using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8205: XML documentation tags must be written in lower case
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8205";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The known documentation tags
    /// </summary>
    private static readonly HashSet<string> _knownTagNames = [
                                                                 with(StringComparer.OrdinalIgnoreCase),
                                                                 "a",
                                                                 "b",
                                                                 "br",
                                                                 "c",
                                                                 "code",
                                                                 "completionlist",
                                                                 "description",
                                                                 "example",
                                                                 "exception",
                                                                 "i",
                                                                 "include",
                                                                 "inheritdoc",
                                                                 "item",
                                                                 "list",
                                                                 "listheader",
                                                                 "para",
                                                                 "param",
                                                                 "paramref",
                                                                 "permission",
                                                                 "remarks",
                                                                 "returns",
                                                                 "see",
                                                                 "seealso",
                                                                 "summary",
                                                                 "term",
                                                                 "typeparam",
                                                                 "typeparamref",
                                                                 "u",
                                                                 "value"
                                                             ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the name is a known documentation tag that is not written in lower case
    /// </summary>
    /// <param name="name">Name of a tag that belongs to an element without a namespace</param>
    /// <returns><see langword="true"/> if the name is a known tag in another casing</returns>
    private static bool IsKnownTagInOtherCasing(XmlNameSyntax name)
    {
        var tagName = name.LocalName.Text;

        return _knownTagNames.Contains(tagName)
               && string.Equals(tagName, tagName.ToLowerInvariant(), StringComparison.Ordinal) == false;
    }

    /// <summary>
    /// Determines whether the parser closes an element with an end tag whose name equals the name of the start tag ignoring
    /// case. <see cref="DocumentationCommentUtilities.HasOwnEndTag"/> compares the names exactly, as XML does; here, tags that
    /// differ only in casing belong together, because the casing is what the rule reports
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if the element is closed by an end tag of its name</returns>
    private static bool IsClosedByItsName(XmlElementSyntax element)
    {
        return element.EndTag is { IsMissing: false } endTag
               && string.Equals(element.StartTag.Name.ToString(), endTag.Name.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines whether an element with the given attributes lies in a default XML namespace
    /// </summary>
    /// <param name="attributes">Attributes of the element</param>
    /// <param name="isParentInNamespace">Whether the element around it lies in a default XML namespace</param>
    /// <returns><see langword="true"/> if the innermost default namespace declaration is not empty</returns>
    private static bool IsInDefaultNamespace(SyntaxList<XmlAttributeSyntax> attributes, bool isParentInNamespace)
    {
        foreach (var attribute in attributes)
        {
            if (attribute is XmlTextAttributeSyntax { Name: { Prefix: null, LocalName.Text: "xmlns" } } declaration)
            {
                return declaration.TextTokens.Any(static token => token.Span.IsEmpty == false);
            }
        }

        return isParentInNamespace;
    }

    /// <summary>
    /// Determines whether the content of an element is sample code, which is shown as written
    /// </summary>
    /// <param name="name">Name of an element without a namespace</param>
    /// <returns><see langword="true"/> if the element is a <c>code</c> or <c>c</c> element in any casing</returns>
    private static bool HoldsSampleCode(XmlNameSyntax name)
    {
        var tagName = name.LocalName.Text;

        return string.Equals(tagName, "code", StringComparison.OrdinalIgnoreCase)
               || string.Equals(tagName, "c", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets the name in the start tag of an element, or the name of an empty element
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The name, or <see langword="null"/> if the node is no element</returns>
    private static XmlNameSyntax GetName(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlElementSyntax element => element.StartTag.Name,
                   XmlEmptyElementSyntax emptyElement => emptyElement.Name,
                   _ => null
               };
    }

    /// <summary>
    /// Gets the attributes of an element
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The attributes; none if the node is no element</returns>
    private static SyntaxList<XmlAttributeSyntax> GetAttributes(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlElementSyntax element => element.StartTag.Attributes,
                   XmlEmptyElementSyntax emptyElement => emptyElement.Attributes,
                   _ => default
               };
    }

    /// <summary>
    /// Gets the name to report of an element without a namespace. An empty element needs no end tag, so the elements around it
    /// do not matter
    /// </summary>
    /// <param name="node">Element</param>
    /// <param name="unclosedNames">Names of the elements around it that no end tag of their name closes</param>
    /// <returns>
    /// The name in the start tag or, if only the end tag has the other casing, the name in the end tag; <see langword="null"/>
    /// if the element is not reported
    /// </returns>
    private static XmlNameSyntax GetNameToReport(XmlNodeSyntax node, ImmutableHashSet<string> unclosedNames)
    {
        var name = GetName(node);

        if (node is XmlElementSyntax element)
        {
            if (IsClosedByItsName(element) == false
                || unclosedNames.Contains(name.ToString()))
            {
                return null;
            }

            if (IsKnownTagInOtherCasing(name) == false)
            {
                name = element.EndTag.Name;
            }
        }

        return IsKnownTagInOtherCasing(name) ? name : null;
    }

    /// <summary>
    /// Adds the elements of an XML content to the pending elements. Text and other nodes that are no element are left out
    /// </summary>
    /// <param name="pendingElements">Pending elements</param>
    /// <param name="content">Content of the documentation comment or of an element</param>
    /// <param name="isInNamespace">Whether the content lies in a default XML namespace</param>
    /// <param name="unclosedNames">Names of the elements around the content that no end tag of their name closes</param>
    private static void PushElements(Stack<(XmlNodeSyntax Element, bool IsParentInNamespace, ImmutableHashSet<string> UnclosedNames)> pendingElements,
                                     SyntaxList<XmlNodeSyntax> content,
                                     bool isInNamespace,
                                     ImmutableHashSet<string> unclosedNames)
    {
        foreach (var node in content.Where(static node => node is XmlElementSyntax or XmlEmptyElementSyntax))
        {
            pendingElements.Push((node, isInNamespace, unclosedNames));
        }
    }

    /// <summary>
    /// Gets the names of a documentation comment to report, one per element. The elements are visited from the outside to the
    /// inside, and what the elements around an element decide is handed down, so that no element reads its ancestors again. The
    /// pending elements are kept in a stack instead of the call stack, because their nesting depth is not limited
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <returns>The names to report</returns>
    private static IEnumerable<XmlNameSyntax> GetNamesToReport(DocumentationCommentTriviaSyntax documentationComment)
    {
        var pendingElements = new Stack<(XmlNodeSyntax Element, bool IsParentInNamespace, ImmutableHashSet<string> UnclosedNames)>();

        PushElements(pendingElements, documentationComment.Content, false, ImmutableHashSet.Create<string>(StringComparer.OrdinalIgnoreCase));

        while (pendingElements.Count > 0)
        {
            var (node, isParentInNamespace, unclosedNames) = pendingElements.Pop();
            var name = GetName(node);
            var isInNamespace = IsInDefaultNamespace(GetAttributes(node), isParentInNamespace);
            var hasNoNamespace = name.Prefix == null && isInNamespace == false;

            if (hasNoNamespace
                && GetNameToReport(node, unclosedNames) is { } nameToReport)
            {
                yield return nameToReport;
            }

            if (node is XmlElementSyntax element
                && (hasNoNamespace && HoldsSampleCode(name)) == false)
            {
                PushElements(pendingElements,
                             element.Content,
                             isInNamespace,
                             IsClosedByItsName(element) ? unclosedNames : unclosedNames.Add(name.ToString()));
            }
        }
    }

    /// <summary>
    /// Analyzes the documentation comments that document a declaration. The tree is analyzed as a whole, so that the
    /// position the documentation of a declaration starts at is looked up once for all comments in front of it
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = context.Tree.GetRoot(context.CancellationToken);

        foreach (var token in syntaxRoot.DescendantTokens())
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            if (token.HasLeadingTrivia == false
                || DocumentingCommentUtilities.GetDocumentingCommentsStart(token,
                                                                           SyntaxTriviaUtilities.IsDocumentationCommentTrivia) is not int documentingCommentsStart)
            {
                continue;
            }

            foreach (var trivia in token.LeadingTrivia)
            {
                if (trivia.FullSpan.Start < documentingCommentsStart
                    || trivia.GetStructure() is not DocumentationCommentTriviaSyntax documentationComment)
                {
                    continue;
                }

                foreach (var name in GetNamesToReport(documentationComment))
                {
                    context.ReportDiagnostic(CreateDiagnostic(name.GetLocation()));
                }
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeActionWithDocumentationModeCheck(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}