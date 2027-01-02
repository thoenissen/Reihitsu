using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the cost of applying <see cref="RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider"/>,
/// <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider"/>, and
/// <see cref="RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider"/> to a long constraint clause whose constraints
/// hold comments. The cost of the check whether a comment withholds the fix and of the layout must grow in proportion to the
/// number of constraints, not with its square. <see cref="LinearCostVerifier"/> states how the cost is measured. Each document
/// is parsed and compiled before it is measured, so parsing does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class ConstraintClauseLayoutCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the long clause and the cost of the base clause
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of pairs of constraints of the base clause
    /// </summary>
    private const int BaseLength = 100;

    /// <summary>
    /// The number of applications of the fix to the long clause in one sample; a sample of the base clause applies the fix
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as often, so both samples cover about the same number of
    /// constraints
    /// </summary>
    private const int LongRepetitions = 1;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the RH5128 fix of a clause whose constraints hold comments moves the first constraint to the colon, keeps the
    /// code of each constraint, and costs time in proportion to the number of constraints
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5128FixGrowsLinearlyWithTheNumberOfConstraints()
    {
        await VerifyLinearCostAsync(new RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider(),
                                    RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer.DiagnosticId,
                                    CreateFirstConstraintBelowSource,
                                    clause => clause.Constraints[0].GetLocation());
    }

    /// <summary>
    /// Verifies that the RH5129 fix of a clause whose constraints hold comments puts every constraint on a line of its own, keeps the
    /// code of each constraint, and costs time in proportion to the number of constraints
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5129FixGrowsLinearlyWithTheNumberOfConstraints()
    {
        await VerifyLinearCostAsync(new RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider(),
                                    RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                    CreateSharedLineSource,
                                    GetConstraintsLocation);
    }

    /// <summary>
    /// Verifies that the RH5130 fix of a clause whose constraints hold comments moves the reported comma to the end of its constraint, keeps the
    /// code of each constraint, and costs time in proportion to the number of constraints
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5130FixGrowsLinearlyWithTheNumberOfConstraints()
    {
        await VerifyLinearCostAsync(new RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider(),
                                    RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer.DiagnosticId,
                                    CreateCommaBelowSource,
                                    clause => clause.Constraints.GetSeparator(0).GetLocation());
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a class with a method that has a constraint clause
    /// </summary>
    /// <param name="constraints">The text behind the colon of the clause</param>
    /// <returns>The source</returns>
    private static string CreateSource(string constraints)
    {
        return $"class C\n{{\n    void M<T>()\n        where T :{constraints}\n    {{\n    }}\n}}\n\ninterface I;\n\ninterface J<T>;\n";
    }

    /// <summary>
    /// Creates the text of a constraint with a comment line above the last element of its tuple
    /// </summary>
    /// <param name="column">The column in which the constraint starts</param>
    /// <returns>The text of the constraint</returns>
    private static string CreateTupleConstraint(int column)
    {
        var indentation = new string(' ', column + 3);

        return $"J<(int,\n{indentation}// note\n{indentation}int)>";
    }

    /// <summary>
    /// Creates a source with pairs of a name and a constraint that spans lines, one constraint per line, with the first one
    /// below the colon
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateFirstConstraintBelowSource(int length)
    {
        return CreateSource("\n                  " + CreateFixedConstraints(length));
    }

    /// <summary>
    /// Creates a source with pairs of a name and a constraint that spans lines, with one pair per line
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateSharedLineSource(int length)
    {
        return CreateSource(" " + string.Join(",\n                  ", Enumerable.Repeat($"I, {CreateTupleConstraint(21)}", length)));
    }

    /// <summary>
    /// Creates a source with pairs of a name and a constraint that spans lines, one constraint per line, with the first comma at
    /// the start of a line
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateCommaBelowSource(int length)
    {
        return CreateSource($" I\n                , {CreateTupleConstraint(18)},\n                  {CreateFixedConstraints(length - 1)}");
    }

    /// <summary>
    /// Creates the source every fix gives
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateFixedSource(int length)
    {
        return CreateSource(" " + CreateFixedConstraints(length));
    }

    /// <summary>
    /// Creates the text of pairs of a name and a constraint that spans lines, with one constraint per line
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The text of the constraints</returns>
    private static string CreateFixedConstraints(int length)
    {
        return string.Join(",\n                  ", Enumerable.Repeat($"I,\n                  {CreateTupleConstraint(18)}", length));
    }

    /// <summary>
    /// Gets the location from the first through the last constraint of a clause
    /// </summary>
    /// <param name="clause">Constraint clause</param>
    /// <returns>The location</returns>
    private static Location GetConstraintsLocation(TypeParameterConstraintClauseSyntax clause)
    {
        return Location.Create(clause.SyntaxTree, clause.Constraints.Span);
    }

    /// <summary>
    /// Writes every line break of a source as the given line ending
    /// </summary>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string ToEndOfLine(string source, string endOfLine)
    {
        return source.Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="diagnosticId">ID of the reported diagnostic</param>
    /// <param name="getLocation">Gets the location of the diagnostic from the constraint clause</param>
    /// <returns>The document and the diagnostic</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync(AdhocWorkspace workspace,
                                                                                           string source,
                                                                                           string endOfLine,
                                                                                           string diagnosticId,
                                                                                           Func<TypeParameterConstraintClauseSyntax, Location> getLocation)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               VersionStamp.Create(),
                                                               $"Length{source.Length}",
                                                               $"Length{source.Length}",
                                                               LanguageNames.CSharp,
                                                               metadataReferences: HostMetadataReferences.Create()))
                                .AddDocument(documentId, "Test.cs", SourceText.From(ToEndOfLine(source, endOfLine)));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        await document.GetSemanticModelAsync(CancellationToken.None).ConfigureAwait(false);

        var clause = root.DescendantNodes()
                         .OfType<TypeParameterConstraintClauseSyntax>()
                         .First();
        var descriptor = new DiagnosticDescriptor(diagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, getLocation(clause)));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="codeFixProvider">Code fix provider under test</param>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync(CodeFixProvider codeFixProvider, (Document Document, Diagnostic Diagnostic) input)
    {
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the constraint clause.");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to resolve the changed document.");
        var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

        return text.ToString();
    }

    /// <summary>
    /// Verifies the result of a fix on a short and a long clause and that its cost grows in proportion to the number of constraints
    /// </summary>
    /// <param name="codeFixProvider">Code fix provider under test</param>
    /// <param name="diagnosticId">ID of the reported diagnostic</param>
    /// <param name="createInputSource">Creates the source with the given number of pairs of constraints</param>
    /// <param name="getLocation">Gets the location of the diagnostic from the constraint clause</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyLinearCostAsync(CodeFixProvider codeFixProvider,
                                             string diagnosticId,
                                             Func<int, string> createInputSource,
                                             Func<TypeParameterConstraintClauseSyntax, Location> getLocation)
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace,
                                                       createInputSource(BaseLength),
                                                       endOfLine,
                                                       diagnosticId,
                                                       getLocation).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace,
                                                       createInputSource(BaseLength * LinearCostVerifier.GrowthFactor),
                                                       endOfLine,
                                                       diagnosticId,
                                                       getLocation).ConfigureAwait(false);

                Assert.AreEqual(ToEndOfLine(CreateFixedSource(BaseLength), endOfLine),
                                await ApplyAsync(codeFixProvider, baseInput).ConfigureAwait(false));
                Assert.AreEqual(ToEndOfLine(CreateFixedSource(BaseLength * LinearCostVerifier.GrowthFactor), endOfLine),
                                await ApplyAsync(codeFixProvider, longInput).ConfigureAwait(false));

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  $"{diagnosticId} {endingName}",
                                                                  $"Applying the {diagnosticId} fix to clauses with {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} pairs of constraints under {endingName} line endings must take time in proportion to the number of constraints",
                                                                  "application",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, LongRepetitions, true),
                                                                  () => ApplyAsync(codeFixProvider, baseInput),
                                                                  () => ApplyAsync(codeFixProvider, longInput))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Methods
}