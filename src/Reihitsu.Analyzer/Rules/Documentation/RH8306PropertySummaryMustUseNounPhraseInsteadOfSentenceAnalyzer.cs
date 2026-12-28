using System.Collections.Generic;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8306: Property or indexer summary must use a noun phrase instead of a sentence
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8306";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Verbs that introduce a behavior-narrating sentence and therefore must not start the summary of a property or indexer
    /// </summary>
    private static readonly HashSet<string> _sentenceLeadingVerbs = [
                                                                        with(StringComparer.OrdinalIgnoreCase),
                                                                        "Gets",
                                                                        "Sets",
                                                                        "Returns",
                                                                        "Represents",
                                                                        "Indicates",
                                                                        "Specifies",
                                                                        "Determines",
                                                                        "Holds",
                                                                        "Stores"
                                                                    ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the text content of the XML element that is judged. An XML comment and a processing instruction show nothing, not
    /// even a gap, so they are left out
    /// </summary>
    /// <param name="element">XML element</param>
    /// <returns>The concatenated text content with inline elements and CDATA sections collapsed to a single separator</returns>
    private static string GetTextContent(XmlElementSyntax element)
    {
        var builder = new StringBuilder();

        foreach (var node in element.Content)
        {
            if (node is XmlTextSyntax textSyntax)
            {
                foreach (var token in textSyntax.TextTokens)
                {
                    builder.Append(token.Text);
                }
            }
            else if (node is not (XmlCommentSyntax or XmlProcessingInstructionSyntax))
            {
                builder.Append(' ');
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Determines whether the specified character terminates a sentence
    /// </summary>
    /// <param name="value">Character</param>
    /// <returns><see langword="true"/> if the character is a sentence terminator</returns>
    private static bool IsSentenceTerminator(char value)
    {
        return value is '.' or '!' or '?';
    }

    /// <summary>
    /// Determines whether the specified type is Boolean or nullable Boolean
    /// </summary>
    /// <param name="type">Type</param>
    /// <returns><see langword="true"/> if the type is Boolean or nullable Boolean</returns>
    private static bool IsBooleanType(ITypeSymbol type)
    {
        if (type?.SpecialType == SpecialType.System_Boolean)
        {
            return true;
        }

        return type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } namedType
               && namedType.TypeArguments.Length == 1
               && namedType.TypeArguments[0].SpecialType == SpecialType.System_Boolean;
    }

    /// <summary>
    /// Gets the first whitespace separated word of the specified text
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns>The first word, or an empty string when the text contains no word</returns>
    private static string GetFirstWord(string text)
    {
        var start = 0;

        while (start < text.Length
               && char.IsWhiteSpace(text[start]))
        {
            start++;
        }

        var end = start;

        while (end < text.Length
               && char.IsWhiteSpace(text[end]) == false)
        {
            end++;
        }

        return text.Substring(start, end - start);
    }

    /// <summary>
    /// Determines whether the summary text reads as a sentence rather than a noun phrase
    /// </summary>
    /// <param name="text">Summary text</param>
    /// <param name="isBoolean"><see langword="true"/> when the summary belongs to a Boolean or nullable Boolean property or indexer</param>
    /// <returns><see langword="true"/> if the text is written as a sentence</returns>
    private static bool IsSentence(string text, bool isBoolean)
    {
        var trimmed = text.Trim();

        if (trimmed.Length == 0)
        {
            return false;
        }

        var finalCharacter = trimmed[trimmed.Length - 1];

        if (IsSentenceTerminator(finalCharacter)
            && (finalCharacter != '?'
                || isBoolean == false))
        {
            return true;
        }

        return _sentenceLeadingVerbs.Contains(GetFirstWord(trimmed));
    }

    /// <summary>
    /// Analyze a property or indexer declaration. Each summary that reads as a sentence is reported, whichever
    /// documentation comment holds it and whatever its position among the others. A part of a partial property or indexer is
    /// judged on its own, whatever the other part carries. Nothing is reported in a part of a type marked as generated code
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not BasePropertyDeclarationSyntax declaration
            || PartialTypeDocumentation.IsInMarkedPart(declaration, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        var symbol = context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) as IPropertySymbol;
        var isBoolean = IsBooleanType(symbol?.Type);
        var summaryElements = DirectDocumentationSyntaxChecker.GetDirectTags(declaration, "summary")
                                                              .OfType<XmlElementSyntax>()
                                                              .Where(summaryElement => IsSentence(GetTextContent(summaryElement), isBoolean));

        foreach (var summaryElement in summaryElements)
        {
            context.ReportDiagnostic(CreateDiagnostic(summaryElement.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, SyntaxKind.PropertyDeclaration, SyntaxKind.IndexerDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}