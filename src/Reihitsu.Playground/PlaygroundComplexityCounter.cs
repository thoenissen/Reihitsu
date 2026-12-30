using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Design;

namespace Reihitsu.Playground;

/// <summary>
/// Counts the cognitive complexity of a code by running the RH2009 analyzer over it, so the members that are judged, their
/// numbers, the limit, and what is reported are what the rule decides, and writes the notes about them (PLAY-018 to PLAY-022)
/// </summary>
internal static class PlaygroundComplexityCounter
{
    #region Constants

    /// <summary>
    /// The types of .NET the page knows (PLAY-022): the attribute that marks code as generated, which the compiler looks up
    /// by its full name, and the types that have a C# keyword, with the base types they need
    /// </summary>
    private const string KnownTypes = """
                                      namespace System
                                      {
                                          public class Object;
                                          public abstract class ValueType;
                                          public abstract class Attribute;
                                          public sealed class String;
                                          public struct Void;
                                          public struct Boolean;
                                          public struct Byte;
                                          public struct SByte;
                                          public struct Char;
                                          public struct Decimal;
                                          public struct Double;
                                          public struct Single;
                                          public struct Int16;
                                          public struct UInt16;
                                          public struct Int32;
                                          public struct UInt32;
                                          public struct Int64;
                                          public struct UInt64;
                                          public struct IntPtr;
                                          public struct UIntPtr;
                                      }

                                      namespace System.CodeDom.Compiler
                                      {
                                          public sealed class GeneratedCodeAttribute(string tool, string version) : Attribute;
                                      }
                                      """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The compilation of <see cref="KnownTypes"/>, which the counted code references. It is not part of that code, so
    /// nothing in it is judged
    /// </summary>
    private static readonly MetadataReference _knownTypes = CreateCompilation("KnownTypes",
                                                                              PlaygroundFormatter.Parse(KnownTypes),
                                                                              []).ToMetadataReference();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Counts the cognitive complexity of a code compiled as a file of its own. A member that the compiler treats as
    /// generated is left out: the compiler drops the diagnostic of RH2009 on it, also where it runs the analyzer (PLAY-021)
    /// </summary>
    /// <param name="tree">The syntax tree of the code</param>
    /// <returns>The cognitive complexity</returns>
    internal static async Task<PlaygroundComplexity> CountAsync(SyntaxTree tree)
    {
        var judgments = new List<CognitiveComplexityJudgment>();

        // A diagnostic that the code itself suppresses comes back too, because RH2009 judges the member all the same. The
        // filter lets an exception of the analyzer through instead of leaving the member without a total
        var options = new CompilationWithAnalyzersOptions(new AnalyzerOptions([]),
                                                          onAnalyzerException: null,
                                                          concurrentAnalysis: false,
                                                          logAnalyzerExecutionTime: false,
                                                          reportSuppressedDiagnostics: true,
                                                          analyzerExceptionFilter: static _ => false);
        var analyzer = new RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer(judgments.Add);
        var compilation = CreateCompilation("Playground", tree, [_knownTypes]).WithAnalyzers([analyzer], options);
        var diagnostics = await compilation.GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        var reportedSpans = diagnostics.Select(diagnostic => diagnostic.Location.SourceSpan).ToHashSet();

        return new PlaygroundComplexity(CreateRows(tree.ToString(), judgments.Where(judgment => reportedSpans.Contains(judgment.NameToken.Span))));
    }

    /// <summary>
    /// Creates a compilation of one file
    /// </summary>
    /// <param name="name">The name of the assembly</param>
    /// <param name="tree">The syntax tree of the file</param>
    /// <param name="references">The references</param>
    /// <returns>The compilation</returns>
    private static CSharpCompilation CreateCompilation(string name, SyntaxTree tree, IEnumerable<MetadataReference> references)
    {
        // A browser runs the page on one thread, so neither the compiler nor the analysis may wait for another one
        return CSharpCompilation.Create(name,
                                        [tree],
                                        references,
                                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, concurrentBuild: false));
    }

    /// <summary>
    /// Writes the notes of the judged members and puts each on the line of its token, those of one line in the order of their
    /// tokens (PLAY-017)
    /// </summary>
    /// <param name="text">The text of the code</param>
    /// <param name="judgments">The judged members</param>
    /// <returns>The notes of each line, up to the last one that has a note</returns>
    private static List<IReadOnlyList<PlaygroundComplexityNote>> CreateRows(string text, IEnumerable<CognitiveComplexityJudgment> judgments)
    {
        var notes = new List<(int Position, PlaygroundComplexityNote Note)>();

        foreach (var judgment in judgments)
        {
            notes.Add((judgment.NameToken.SpanStart, new PlaygroundComplexityNote(GetTotalText(judgment), judgment.IsReported)));
            notes.AddRange(judgment.Complexity.Increments.Select(increment => (increment.Token.SpanStart, new PlaygroundComplexityNote(GetIncrementText(increment), false))));
        }

        var rows = new List<IReadOnlyList<PlaygroundComplexityNote>>();
        var row = new List<PlaygroundComplexityNote>();
        var lineStart = 0;

        foreach (var (position, note) in notes.OrderBy(entry => entry.Position))
        {
            // The page starts a new line behind each line feed and nowhere else
            for (var lineFeed = text.IndexOf('\n', lineStart, position - lineStart);
                 lineFeed >= 0;
                 lineFeed = text.IndexOf('\n', lineStart, position - lineStart))
            {
                rows.Add(row);
                row = [];
                lineStart = lineFeed + 1;
            }

            row.Add(note);
        }

        if (row.Count > 0)
        {
            rows.Add(row);
        }

        return rows;
    }

    /// <summary>
    /// Writes the total of a member, and above the limit whether RH2009 reports it (PLAY-019, PLAY-020)
    /// </summary>
    /// <param name="judgment">The judged member</param>
    /// <returns>The text</returns>
    private static string GetTotalText(CognitiveComplexityJudgment judgment)
    {
        var total = $"{GetName(judgment.NameToken)}: total {judgment.Complexity.Total}";

        if (judgment.ExceedsLimit == false)
        {
            return total;
        }

        if (judgment.IsReported)
        {
            return $"{total}, above the limit of {judgment.Limit}";
        }

        return judgment.Complexity.Increments.Any(increment => increment.NestingLevel > 0)
                   ? $"{total}, not reported: only lambdas nest"
                   : $"{total}, not reported: nothing is nested";
    }

    /// <summary>
    /// Writes an increment with its structure and, when it holds nesting points, the nesting level (PLAY-018)
    /// </summary>
    /// <param name="increment">The increment</param>
    /// <returns>The text</returns>
    private static string GetIncrementText(CognitiveComplexityIncrement increment)
    {
        var structure = increment.Token.Kind() switch
                        {
                            SyntaxKind.QuestionToken => "?:",
                            SyntaxKind.ElseKeyword when increment.Token.Parent is ElseClauseSyntax { Statement: IfStatementSyntax } => "else if",
                            SyntaxKind.IdentifierToken => "recursion",
                            _ => increment.Token.Text
                        };
        var nesting = increment.NestingLevel > 0 ? $" (nesting {increment.NestingLevel})" : string.Empty;

        return $"+{increment.Points} {structure}{nesting}";
    }

    /// <summary>
    /// Gets the name of a member as the code writes it: the token that names it, with what stands next to the token and tells
    /// the member from another one with the same token (PLAY-019)
    /// </summary>
    /// <param name="nameToken">The token that names the member</param>
    /// <returns>The name</returns>
    private static string GetName(SyntaxToken nameToken)
    {
        var member = nameToken.Parent;
        var name = member switch
                   {
                       DestructorDeclarationSyntax destructor => destructor.TildeToken.Text + nameToken.Text,
                       ConversionOperatorDeclarationSyntax conversion => $"{nameToken.Text} {GetCheckedPrefix(conversion.CheckedKeyword)}{GetText(conversion.Type)}",
                       OperatorDeclarationSyntax operatorDeclaration => GetCheckedPrefix(operatorDeclaration.CheckedKeyword) + nameToken.Text,
                       _ => nameToken.Text
                   };
        var explicitInterface = member switch
                                {
                                    MethodDeclarationSyntax method => method.ExplicitInterfaceSpecifier,
                                    BasePropertyDeclarationSyntax property => property.ExplicitInterfaceSpecifier,
                                    OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.ExplicitInterfaceSpecifier,
                                    ConversionOperatorDeclarationSyntax conversion => conversion.ExplicitInterfaceSpecifier,
                                    _ => null
                                };

        return explicitInterface == null
                   ? name
                   : $"{GetText(explicitInterface.Name)}.{name}";
    }

    /// <summary>
    /// Gets the <c>checked</c> of an operator with the space behind it
    /// </summary>
    /// <param name="checkedKeyword">The keyword, missing for an operator without it</param>
    /// <returns>The text; empty without the keyword</returns>
    private static string GetCheckedPrefix(SyntaxToken checkedKeyword)
    {
        return checkedKeyword.IsKind(SyntaxKind.CheckedKeyword)
                   ? $"{checkedKeyword.Text} "
                   : string.Empty;
    }

    /// <summary>
    /// Gets the text of a type on one line, without comments
    /// </summary>
    /// <param name="type">The type</param>
    /// <returns>The text</returns>
    private static string GetText(TypeSyntax type)
    {
        return type.ReplaceTokens(type.DescendantTokens(), static (_, token) => token.WithoutTrivia())
                   .NormalizeWhitespace()
                   .ToString();
    }

    #endregion // Methods
}