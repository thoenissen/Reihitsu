using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.SwitchCaseBraces.Rewriter;

/// <summary>
/// Rewrites switch statements to add braces to their case sections when any section is multi-line
/// </summary>
internal sealed class SwitchCaseBraceRewriter : KeptPartSkippingRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public SwitchCaseBraceRewriter(FormattingContext context, CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a switch section is a fall-through section (no statements, or only labels)
    /// </summary>
    /// <param name="section">The switch section to check</param>
    /// <returns><see langword="true"/> if the section is a fall-through; otherwise, <see langword="false"/></returns>
    private static bool IsFallThroughSection(SwitchSectionSyntax section)
    {
        return section.Statements.Count == 0;
    }

    /// <summary>
    /// Determines whether a switch section is multi-line.
    /// A section is multi-line if its label contains a multi-line delimited pattern, it has more
    /// than one non-terminal statement, a single non-terminal statement that spans multiple lines,
    /// a non-terminal statement followed by return or throw on a later line, or any statement
    /// containing a multi-line switch expression
    /// </summary>
    /// <param name="section">The switch section to check</param>
    /// <returns><see langword="true"/> if the section is multi-line; otherwise, <see langword="false"/></returns>
    private static bool IsMultiLineSection(SwitchSectionSyntax section)
    {
        if (LabelContainsMultiLinePattern(section))
        {
            return true;
        }

        var statements = GetNonTerminalStatements(section);

        if (statements.Count > 1)
        {
            return true;
        }

        if (statements.Count == 1)
        {
            return SpansMultipleLines(statements[0])
                   || HasMultiLineBodyEndingInReturnOrThrow(section);
        }

        return ContainsMultiLineSwitchExpression(section);
    }

    /// <summary>
    /// Determines whether a switch section is empty (contains no statements other than <c>break</c>)
    /// </summary>
    /// <param name="section">The switch section to check</param>
    /// <returns><see langword="true"/> if the section holds no statement other than <c>break</c>; otherwise, <see langword="false"/></returns>
    private static bool IsEmptySection(SwitchSectionSyntax section)
    {
        return section.Statements.Any(statement => statement.IsKind(SyntaxKind.BreakStatement) == false) == false;
    }

    /// <summary>
    /// Determines whether a switch section has multiple statements on separate lines and ends in
    /// return or throw. A trailing break is intentionally excluded because it remains outside an
    /// inserted brace block
    /// </summary>
    /// <param name="section">The switch section to check</param>
    /// <returns><see langword="true"/> if the section ends in return or throw on a later line; otherwise, <see langword="false"/></returns>
    private static bool HasMultiLineBodyEndingInReturnOrThrow(SwitchSectionSyntax section)
    {
        if (section.Statements.Count < 2)
        {
            return false;
        }

        var lastStatement = section.Statements[section.Statements.Count - 1];

        if (lastStatement is not ReturnStatementSyntax and not ThrowStatementSyntax)
        {
            return false;
        }

        var firstStatementSpan = section.Statements[0].GetLocation().GetLineSpan();
        var lastStatementSpan = lastStatement.GetLocation().GetLineSpan();

        return firstStatementSpan.StartLinePosition.Line != lastStatementSpan.EndLinePosition.Line;
    }

    /// <summary>
    /// Determines whether an ordinary goto statement targets a label owned by another section of
    /// the same switch. Adding blocks in that case would make the target unreachable
    /// </summary>
    /// <param name="node">The switch statement to check</param>
    /// <returns><see langword="true"/> if a goto targets a label in another section; otherwise, <see langword="false"/></returns>
    private static bool HasCrossSectionGotoTarget(SwitchStatementSyntax node)
    {
        var labelSections = new Dictionary<string, SwitchSectionSyntax>();

        foreach (var (section, labeledStatement) in node.Sections.SelectMany(section => GetExecutableScopeDescendants(section).OfType<LabeledStatementSyntax>()
                                                                                                                              .Where(labeledStatement => labeledStatement.Ancestors()
                                                                                                                                                                         .OfType<SwitchSectionSyntax>()
                                                                                                                                                                         .FirstOrDefault()
                                                                                                                                                         == section)
                                                                                                                              .Select(labeledStatement => (section, labeledStatement))))
        {
            labelSections[labeledStatement.Identifier.ValueText] = section;
        }

        foreach (var section in node.Sections)
        {
            foreach (var gotoStatement in GetExecutableScopeDescendants(section).OfType<GotoStatementSyntax>())
            {
                if (gotoStatement.IsKind(SyntaxKind.GotoStatement)
                    && gotoStatement.Expression is IdentifierNameSyntax identifierName
                    && labelSections.TryGetValue(identifierName.Identifier.ValueText, out var targetSection)
                    && targetSection != section)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a local declared directly in one section of the switch is used by simple
    /// name in another section. C# scopes such a local to the whole switch block, so a block around
    /// the declaring section would hide it from the other section. A name that a declaration inside the
    /// other section binds, such as a lambda parameter that shadows the local, is not a use of it
    /// </summary>
    /// <param name="node">The switch statement to check</param>
    /// <returns><see langword="true"/> if another section uses a directly declared local; otherwise, <see langword="false"/></returns>
    private static bool HasCrossSectionLocalUse(SwitchStatementSyntax node)
    {
        var declaringSections = new Dictionary<string, List<SwitchSectionSyntax>>();

        foreach (var section in node.Sections)
        {
            foreach (var name in GetDirectlyDeclaredLocalNames(section))
            {
                if (declaringSections.TryGetValue(name, out var sections) == false)
                {
                    sections = [];
                    declaringSections[name] = sections;
                }

                sections.Add(section);
            }
        }

        if (declaringSections.Count == 0)
        {
            return false;
        }

        foreach (var section in node.Sections)
        {
            foreach (var simpleName in section.DescendantNodes().OfType<SimpleNameSyntax>())
            {
                if (declaringSections.TryGetValue(simpleName.Identifier.ValueText, out var sections)
                    && sections.Exists(declaringSection => declaringSection != section)
                    && IsBoundInsideSection(simpleName, section) == false)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a simple name in a switch section is bound by a declaration of that section
    /// that encloses it, in the part of the enclosing construct that the declaration's scope covers:
    /// <list type="bullet">
    /// <item><description>a parameter of a lambda, anonymous method, or local function, or a variable that the function's expression body designates, for a name in the function's body — not in its attribute lists, parameter list, return type, or constraint clauses;</description></item>
    /// <item><description>a local that a block declares directly, for a name in that block, and one that a section of a nested switch declares directly, for a name in a section of that switch — not in its governing expression;</description></item>
    /// <item><description>the variable of a <c>foreach</c>, <c>using</c>, or <c>fixed</c> statement, for a name in its embedded statement;</description></item>
    /// <item><description>the variable of a <c>for</c> statement, for a name in its condition, incrementors, or embedded statement;</description></item>
    /// <item><description>the variable of a <c>catch</c> clause, for a name in its filter or block;</description></item>
    /// <item><description>a variable that the condition of a <c>while</c> statement designates, for a name in that condition or its embedded statement, and one that the condition of a <c>do</c> statement designates, for a name in that condition;</description></item>
    /// <item><description>a variable that the pattern or the <c>when</c> clause of a switch-expression arm designates, for a name in that arm.</description></item>
    /// </list>
    /// Such a name does not refer to a local of another section, which C# lets a lambda or local function
    /// shadow. A shadowing form not listed here still counts as a use, which leaves the switch unbraced
    /// </summary>
    /// <param name="simpleName">The simple name to inspect</param>
    /// <param name="section">The switch section that holds the name</param>
    /// <returns><see langword="true"/> if a declaration inside the section binds the name; otherwise, <see langword="false"/></returns>
    private static bool IsBoundInsideSection(SimpleNameSyntax simpleName, SwitchSectionSyntax section)
    {
        var name = simpleName.Identifier.ValueText;
        SyntaxNode child = simpleName;

        for (var ancestor = simpleName.Parent; ancestor != null && ancestor != section; child = ancestor, ancestor = ancestor.Parent)
        {
            if (IsBoundByAncestor(ancestor, child, name))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a declaration of an ancestor binds a name that stands in the given child of the ancestor
    /// </summary>
    /// <param name="ancestor">The ancestor whose declarations are inspected</param>
    /// <param name="child">The child of <paramref name="ancestor"/> that holds the name</param>
    /// <param name="name">The name</param>
    /// <returns><see langword="true"/> if a declaration of the ancestor binds the name there; otherwise, <see langword="false"/></returns>
    private static bool IsBoundByAncestor(SyntaxNode ancestor, SyntaxNode child, string name)
    {
        return ancestor switch
               {
                   SimpleLambdaExpressionSyntax simpleLambda => (child == simpleLambda.Body)
                                                                && (simpleLambda.Parameter.Identifier.ValueText == name
                                                                    || IsDesignatedIn(simpleLambda.ExpressionBody, name)),
                   ParenthesizedLambdaExpressionSyntax parenthesizedLambda => (child == parenthesizedLambda.Body)
                                                                              && (HasParameter(parenthesizedLambda.ParameterList, name)
                                                                                  || IsDesignatedIn(parenthesizedLambda.ExpressionBody, name)),
                   AnonymousMethodExpressionSyntax anonymousMethod => (child == anonymousMethod.Body)
                                                                      && HasParameter(anonymousMethod.ParameterList, name),
                   LocalFunctionStatementSyntax localFunction => (child == localFunction.Body || child == localFunction.ExpressionBody)
                                                                 && (HasParameter(localFunction.ParameterList, name)
                                                                     || IsDesignatedIn(localFunction.ExpressionBody?.Expression, name)),
                   BlockSyntax block => GetDirectlyDeclaredLocalNames(block.Statements).Contains(name),
                   SwitchStatementSyntax switchStatement => child is SwitchSectionSyntax
                                                            && switchStatement.Sections.Any(nestedSection => GetDirectlyDeclaredLocalNames(nestedSection).Contains(name)),
                   ForEachStatementSyntax forEachStatement => child == forEachStatement.Statement
                                                              && forEachStatement.Identifier.ValueText == name,
                   ForEachVariableStatementSyntax forEachVariableStatement => child == forEachVariableStatement.Statement
                                                                              && IsDesignatedIn(forEachVariableStatement.Variable, name),
                   ForStatementSyntax forStatement => (child == forStatement.Statement
                                                       || child == forStatement.Condition
                                                       || forStatement.Incrementors.Contains(child))
                                                      && forStatement.Declaration?.Variables.Any(variable => variable.Identifier.ValueText
                                                                                                             == name) == true,
                   UsingStatementSyntax usingStatement => child == usingStatement.Statement
                                                          && usingStatement.Declaration?.Variables.Any(variable => variable.Identifier.ValueText
                                                                                                                   == name) == true,
                   FixedStatementSyntax fixedStatement => child == fixedStatement.Statement
                                                          && fixedStatement.Declaration.Variables.Any(variable => variable.Identifier.ValueText
                                                                                                                  == name),
                   CatchClauseSyntax catchClause => (child == catchClause.Block || child == catchClause.Filter)
                                                    && catchClause.Declaration?.Identifier.ValueText == name,
                   WhileStatementSyntax whileStatement => (child == whileStatement.Condition || child == whileStatement.Statement)
                                                          && IsDesignatedIn(whileStatement.Condition, name),
                   DoStatementSyntax doStatement => child == doStatement.Condition
                                                    && IsDesignatedIn(doStatement.Condition, name),
                   SwitchExpressionArmSyntax switchExpressionArm => IsDesignatedIn(switchExpressionArm.Pattern, name)
                                                                    || IsDesignatedIn(switchExpressionArm.WhenClause, name),
                   _ => false,
               };
    }

    /// <summary>
    /// Determines whether a parameter list declares a parameter of the given name
    /// </summary>
    /// <param name="parameterList">The parameter list, or <see langword="null"/></param>
    /// <param name="name">The name to look for</param>
    /// <returns><see langword="true"/> if the list declares the name; otherwise, <see langword="false"/></returns>
    private static bool HasParameter(ParameterListSyntax parameterList, string name)
    {
        return parameterList?.Parameters.Any(parameter => parameter.Identifier.ValueText == name) == true;
    }

    /// <summary>
    /// Determines whether an expression body declares a variable of the given name
    /// </summary>
    /// <param name="expressionBody">The expression body, or <see langword="null"/></param>
    /// <param name="name">The name to look for</param>
    /// <returns><see langword="true"/> if the expression body declares the name; otherwise, <see langword="false"/></returns>
    private static bool IsDesignatedIn(SyntaxNode expressionBody, string name)
    {
        return expressionBody != null
               && GetDesignatedNames(expressionBody).Contains(name);
    }

    /// <summary>
    /// Gets the names of the locals that a switch section declares directly: through a statement the
    /// section owns, or such a statement behind a label, outside any nested body
    /// </summary>
    /// <param name="section">The switch section to inspect</param>
    /// <returns>The names of the directly declared locals</returns>
    private static IEnumerable<string> GetDirectlyDeclaredLocalNames(SwitchSectionSyntax section)
    {
        return GetDirectlyDeclaredLocalNames(section.Statements);
    }

    /// <summary>
    /// Gets the names of the locals that a list of statements declares directly, in the scope that owns
    /// the list: through a statement of the list, or such a statement behind a label, outside any nested
    /// body. Statements whose header variables C# scopes to the statement itself (loops, <c>using</c>,
    /// <c>fixed</c>, nested blocks, and the embedded statements and <c>else</c> branch of an <c>if</c>)
    /// declare nothing here
    /// </summary>
    /// <param name="statements">The statements to inspect</param>
    /// <returns>The names of the directly declared locals</returns>
    private static IEnumerable<string> GetDirectlyDeclaredLocalNames(SyntaxList<StatementSyntax> statements)
    {
        return statements.SelectMany(GetDirectlyDeclaredLocalNamesOfStatement);
    }

    /// <summary>
    /// Gets the names of the locals that a statement declares directly in the scope that owns it, also behind a label,
    /// outside any nested body; see <see cref="GetDirectlyDeclaredLocalNames(SyntaxList{StatementSyntax})"/>
    /// </summary>
    /// <param name="statement">The statement to inspect</param>
    /// <returns>The names of the directly declared locals</returns>
    private static IEnumerable<string> GetDirectlyDeclaredLocalNamesOfStatement(StatementSyntax statement)
    {
        while (statement is LabeledStatementSyntax labeledStatement)
        {
            statement = labeledStatement.Statement;
        }

        return statement switch
               {
                   LocalDeclarationStatementSyntax localDeclaration => GetDeclaredNames(localDeclaration.Declaration),
                   LocalFunctionStatementSyntax localFunction => [localFunction.Identifier.ValueText],
                   ExpressionStatementSyntax expressionStatement => GetDesignatedNames(expressionStatement.Expression),
                   ReturnStatementSyntax { Expression: not null } returnStatement => GetDesignatedNames(returnStatement.Expression),
                   ThrowStatementSyntax { Expression: not null } throwStatement => GetDesignatedNames(throwStatement.Expression),
                   YieldStatementSyntax { Expression: not null } yieldStatement => GetDesignatedNames(yieldStatement.Expression),
                   IfStatementSyntax ifStatement => GetDesignatedNames(ifStatement.Condition),
                   SwitchStatementSyntax switchStatement => GetDesignatedNames(switchStatement.Expression),
                   LockStatementSyntax lockStatement => GetDesignatedNames(lockStatement.Expression),
                   _ => []
               };
    }

    /// <summary>
    /// Gets the names a variable declaration declares, followed by the names its initializers designate
    /// </summary>
    /// <param name="declaration">Variable declaration</param>
    /// <returns>The declared and designated names</returns>
    private static IEnumerable<string> GetDeclaredNames(VariableDeclarationSyntax declaration)
    {
        return declaration.Variables
                          .Select(variable => variable.Identifier.ValueText)
                          .Concat(GetDesignatedNames(declaration));
    }

    /// <summary>
    /// Gets the names that <c>out var</c>, deconstruction, and pattern designations declare in a node,
    /// skipping lambda and anonymous-method bodies, switch-expression arms, and the clauses of a query
    /// behind its first <c>from</c> expression, which scope their designations to themselves
    /// </summary>
    /// <param name="node">The node to inspect</param>
    /// <returns>The designated names</returns>
    private static IEnumerable<string> GetDesignatedNames(SyntaxNode node)
    {
        return node.DescendantNodesAndSelf(static descendant => descendant is not AnonymousFunctionExpressionSyntax
                                                                           and not SwitchExpressionArmSyntax
                                                                           and not QueryBodySyntax)
                   .OfType<SingleVariableDesignationSyntax>()
                   .Select(static designation => designation.Identifier.ValueText);
    }

    /// <summary>
    /// Gets descendants that belong to a switch section's executable scope. Local functions and
    /// anonymous functions own independent label scopes and are not traversed
    /// </summary>
    /// <param name="section">The switch section whose descendants should be enumerated</param>
    /// <returns>The descendants in the section's executable scope</returns>
    private static IEnumerable<SyntaxNode> GetExecutableScopeDescendants(SwitchSectionSyntax section)
    {
        return section.DescendantNodes(static node => node is not LocalFunctionStatementSyntax && node is not AnonymousFunctionExpressionSyntax);
    }

    /// <summary>
    /// Determines whether a switch section's label contains a multi-line delimited pattern
    /// (recursive, list, or parenthesized). Combinator chains and guard clauses that merely wrap
    /// across lines do not count
    /// </summary>
    /// <param name="section">The switch section to check</param>
    /// <returns><see langword="true"/> if a label contains a multi-line delimited pattern; otherwise, <see langword="false"/></returns>
    private static bool LabelContainsMultiLinePattern(SwitchSectionSyntax section)
    {
        return section.Labels
                      .SelectMany(label => label.DescendantNodes())
                      .Any(node => node is RecursivePatternSyntax or ListPatternSyntax or ParenthesizedPatternSyntax
                                   && SpansMultipleLines(node));
    }

    /// <summary>
    /// Determines whether any statement in a switch section contains a switch expression that
    /// spans multiple lines, including switch expressions nested inside terminal statements
    /// such as <c>return</c> or <c>throw</c>
    /// </summary>
    /// <param name="section">The switch section to check</param>
    /// <returns><see langword="true"/> if the section contains a multi-line switch expression; otherwise, <see langword="false"/></returns>
    private static bool ContainsMultiLineSwitchExpression(SwitchSectionSyntax section)
    {
        return section.Statements
                      .SelectMany(statement => statement.DescendantNodes().OfType<SwitchExpressionSyntax>())
                      .Any(SpansMultipleLines);
    }

    /// <summary>
    /// Checks whether a syntax node spans multiple lines
    /// </summary>
    /// <param name="node">The syntax node to check</param>
    /// <returns><see langword="true"/> if the node spans multiple lines; otherwise, <see langword="false"/></returns>
    private static bool SpansMultipleLines(SyntaxNode node)
    {
        return SyntaxNodeUtilities.IsSingleLine(node) == false;
    }

    /// <summary>
    /// Gets the non-terminal statements from a switch section (excludes break, return, and throw)
    /// </summary>
    /// <param name="section">The switch section</param>
    /// <returns>A list of non-terminal statements</returns>
    private static List<StatementSyntax> GetNonTerminalStatements(SwitchSectionSyntax section)
    {
        return section.Statements
                      .Where(statement => IsTerminalStatement(statement) == false)
                      .ToList();
    }

    /// <summary>
    /// Determines whether a statement is a terminal statement (break, return, or throw)
    /// </summary>
    /// <param name="statement">The statement to check</param>
    /// <returns><see langword="true"/> if the statement is terminal; otherwise, <see langword="false"/></returns>
    private static bool IsTerminalStatement(StatementSyntax statement)
    {
        return statement is BreakStatementSyntax
               || statement is ReturnStatementSyntax
               || statement is ThrowStatementSyntax;
    }

    /// <summary>
    /// Determines whether a switch section carries a preprocessor directive or disabled text in the
    /// section-level trivia of its labels or statements — the trivia that brace insertion carries across
    /// the new braces. What the carry keeps and drops is owned by <c>BlockWrapTriviaUtilities</c>; a directive
    /// is blocked because the carry would either discard it or move it onto a line it does not own
    /// </summary>
    /// <param name="section">The switch section to inspect</param>
    /// <returns><see langword="true"/> if the section carries a directive or disabled text; otherwise, <see langword="false"/></returns>
    private static bool SectionCarriesDirectives(SwitchSectionSyntax section)
    {
        return section.Labels.Cast<SyntaxNode>()
                             .Concat(section.Statements)
                             .Any(static node => node.GetLeadingTrivia().Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia)
                                                 || node.GetTrailingTrivia().Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia));
    }

    /// <summary>
    /// Determines whether a conditional directive stands between the braces of a switch
    /// </summary>
    /// <param name="node">The switch statement to check</param>
    /// <returns><see langword="true"/> if such a directive stands there; otherwise, <see langword="false"/></returns>
    private static bool HasConditionalDirectiveBetweenBraces(SwitchStatementSyntax node)
    {
        return node.ContainsDirectives
               && SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary(node,
                                                                               TextSpan.FromBounds(node.OpenBraceToken.Span.End,
                                                                                                   node.CloseBraceToken.SpanStart));
    }

    /// <summary>
    /// Determines whether a switch section declares a local directly or owns a labeled statement directly. C# scopes both
    /// to the whole switch block, so a block around the section would hide them from the rest of the switch
    /// </summary>
    /// <param name="section">The switch section to inspect</param>
    /// <returns><see langword="true"/> if the section declares such a name; otherwise, <see langword="false"/></returns>
    private static bool DeclaresLocalOrLabel(SwitchSectionSyntax section)
    {
        return section.Statements.Any(static statement => statement is LabeledStatementSyntax)
               || GetDirectlyDeclaredLocalNames(section).Any();
    }

    /// <summary>
    /// Determines whether any section in the switch that has a body spans multiple lines. A fall-through section and a
    /// section whose only statements are <see langword="break"/> statements never make the switch multi-line, whatever
    /// their labels span (FMT-SWITCH-004, FMT-SWITCH-006)
    /// </summary>
    /// <param name="sections">The switch sections to inspect</param>
    /// <returns><see langword="true"/> if at least one section with a body is multi-line; otherwise, <see langword="false"/></returns>
    private static bool HasAnyMultiLineSection(SyntaxList<SwitchSectionSyntax> sections)
    {
        foreach (var section in sections)
        {
            if (IsFallThroughSection(section)
                || IsEmptySection(section))
            {
                continue;
            }

            if (IsMultiLineSection(section))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the line that a switch section ends on is already ended by the leading trivia of the token behind
    /// the section — the next section's first token or the switch's closing brace — because the section's last token carries
    /// no line break and an earlier phase of this pass started that token's line. The braced section then keeps the line
    /// breaks of that gap instead of writing one more of its own
    /// </summary>
    /// <param name="section">The switch section, as part of its switch statement</param>
    /// <returns><see langword="true"/> if the token behind the section ends the section's last line</returns>
    private static bool IsLastLineEndedByFollowingToken(SwitchSectionSyntax section)
    {
        var lastToken = section.GetLastToken();

        if (lastToken.TrailingTrivia.Any(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia)))
        {
            return false;
        }

        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(lastToken);

        return nextToken.LeadingTrivia
                        .FirstOrDefault(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false)
                        .IsKind(SyntaxKind.EndOfLineTrivia);
    }

    /// <summary>
    /// Gets the statements that go into the block the braces wrap, with the trivia carried across the new braces: the open
    /// brace's line ends in front of the first statement's comments, and the last statement's line ends behind its trailing trivia as written
    /// </summary>
    /// <param name="statements">The statements of the section</param>
    /// <param name="statementsForBlock">The number of leading statements that go into the block</param>
    /// <param name="eolTrivia">The line break of the document</param>
    /// <returns>The statements of the block</returns>
    private static List<StatementSyntax> GetBlockStatements(SyntaxList<StatementSyntax> statements, int statementsForBlock, SyntaxTrivia eolTrivia)
    {
        var blockStatements = new List<StatementSyntax>(statementsForBlock);

        for (var statementIndex = 0; statementIndex < statementsForBlock; statementIndex++)
        {
            var stmt = statements[statementIndex];

            // The open brace's line ends in front of the first statement's comments, which keep their layout and the
            // blank lines in front of them; the blank-line phase, which runs after this phase, decides those
            if (statementIndex == 0)
            {
                stmt = stmt.WithLeadingTrivia(SyntaxFactory.TriviaList(eolTrivia)
                                                           .AddRange(BlockWrapTriviaUtilities.GetCarriedLeadingTrivia(stmt.GetLeadingTrivia(),
                                                                                                                      keepBlankLinesAboveFirstComment: true)));
            }

            // The last statement's line ends behind its trailing trivia as written, so the close brace starts the next line
            if (statementIndex == statementsForBlock - 1)
            {
                var lastToken = stmt.GetLastToken();
                stmt = stmt.ReplaceToken(lastToken,
                                         lastToken.WithTrailingTrivia(BlockWrapTriviaUtilities.GetCarriedTrailingTrivia(lastToken.TrailingTrivia,
                                                                                                                        eolTrivia,
                                                                                                                        endsLine: true)));
            }

            blockStatements.Add(stmt);
        }

        return blockStatements;
    }

    /// <summary>
    /// Determines whether a directive keeps a switch section unbraced (FMT-SWITCH-010). A directive or disabled text in the
    /// trivia that is carried across the new braces would be dropped or moved. A conditional directive marks a place where
    /// another build has other code, so the section also stays unbraced where the braces could change that build: with such
    /// a directive inside the section, in front of an <c>#if</c> when the section ends in a statement that code there can
    /// continue, and with one anywhere in the switch when the section declares a local or a label. What a conditional group
    /// contains is not read
    /// </summary>
    /// <param name="section">The switch section, as part of its switch statement; it has at least one statement</param>
    /// <param name="hasConditionalDirectiveInSwitch">Whether a conditional directive stands between the braces of the switch</param>
    /// <returns><see langword="true"/> if a directive keeps the section unbraced; otherwise, <see langword="false"/></returns>
    private bool CanDirectiveBreakBraces(SwitchSectionSyntax section, bool hasConditionalDirectiveInSwitch)
    {
        if (SectionCarriesDirectives(section))
        {
            return true;
        }

        // The other conditions read conditional directives between the braces of the switch only
        return hasConditionalDirectiveInSwitch
               && ((section.ContainsDirectives
                    && SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary(section, section.Span))
                   || SyntaxTriviaUtilities.CanBeContinuedBehindIfDirective(section.Statements.Last(), _context.IsRootFollowedByIfDirective)
                   || DeclaresLocalOrLabel(section));
    }

    /// <summary>
    /// Adds braces around the non-terminal statements of a switch section.
    /// If braces already exist, or a directive keeps the section unbraced, the section is returned as-is. The section's last
    /// line is ended by the section itself, unless the token behind it already starts its line through line breaks in its leading trivia
    /// (<see cref="IsLastLineEndedByFollowingToken"/>); the gap behind the section then keeps exactly those line breaks
    /// </summary>
    /// <param name="section">The switch section</param>
    /// <param name="hasConditionalDirectiveInSwitch">Whether a conditional directive stands between the braces of the switch</param>
    /// <returns>The section with braces added, or the section as written</returns>
    private SwitchSectionSyntax AddBraces(SwitchSectionSyntax section, bool hasConditionalDirectiveInSwitch)
    {
        var statements = section.Statements;

        // Already has a block as the first statement — nothing to do
        if (statements.Count > 0 && statements[0] is BlockSyntax)
        {
            return section;
        }

        if (CanDirectiveBreakBraces(section, hasConditionalDirectiveInSwitch))
        {
            return section;
        }

        var eolTrivia = SyntaxFactory.EndOfLine(_context.EndOfLine);
        var isLastLineEndedByFollowingToken = IsLastLineEndedByFollowingToken(section);

        // The last label's line ends behind its trailing trivia, which keeps its comments and the gaps in front
        // of and between them as written (for example "case 1:    // note"); the open brace starts the next line
        var labels = section.Labels;
        var lastLabel = labels.Last();
        section = section.WithLabels(labels.Replace(lastLabel,
                                                    lastLabel.WithTrailingTrivia(BlockWrapTriviaUtilities.GetCarriedTrailingTrivia(lastLabel.GetTrailingTrivia(),
                                                                                                                                   eolTrivia,
                                                                                                                                   endsLine: true))));

        // Separate trailing break from the statements that go into the block
        StatementSyntax trailingBreak = null;

        if (statements.Count > 0
            && BlankLineSpacingPolicy.IsTerminalDirectSwitchSectionBreak(statements[statements.Count - 1]))
        {
            trailingBreak = statements[statements.Count - 1];
        }

        var statementsForBlock = trailingBreak != null
                                     ? statements.Count - 1
                                     : statements.Count;

        var blockStatements = GetBlockStatements(statements, statementsForBlock, eolTrivia);

        var openBrace = SyntaxFactory.Token(SyntaxKind.OpenBraceToken)
                                     .WithLeadingTrivia(SyntaxFactory.TriviaList())
                                     .WithTrailingTrivia(SyntaxFactory.TriviaList());

        var closeBraceTrailing = trailingBreak != null || isLastLineEndedByFollowingToken
                                     ? SyntaxFactory.TriviaList()
                                     : SyntaxFactory.TriviaList(eolTrivia);

        var closeBrace = SyntaxFactory.Token(SyntaxKind.CloseBraceToken)
                                      .WithLeadingTrivia(SyntaxFactory.TriviaList())
                                      .WithTrailingTrivia(closeBraceTrailing);

        var block = SyntaxFactory.Block(openBrace,
                                        SyntaxFactory.List(blockStatements),
                                        closeBrace);

        var sectionStatements = new List<StatementSyntax>
                                {
                                    block
                                };

        if (trailingBreak != null)
        {
            // The close brace's line ends in front of the break's comments, which keep their layout and the blank
            // lines in front of them; the blank-line phase, which runs after this phase, decides those
            trailingBreak = trailingBreak.WithLeadingTrivia(SyntaxFactory.TriviaList(eolTrivia)
                                                                         .AddRange(BlockWrapTriviaUtilities.GetCarriedLeadingTrivia(trailingBreak.GetLeadingTrivia(),
                                                                                                                                    keepBlankLinesAboveFirstComment: true)));

            var lastBreakToken = trailingBreak.GetLastToken();
            trailingBreak = trailingBreak.ReplaceToken(lastBreakToken,
                                                       lastBreakToken.WithTrailingTrivia(BlockWrapTriviaUtilities.GetCarriedTrailingTrivia(lastBreakToken.TrailingTrivia,
                                                                                                                                           eolTrivia,
                                                                                                                                           endsLine: isLastLineEndedByFollowingToken == false)));

            sectionStatements.Add(trailingBreak);
        }

        return section.WithStatements(SyntaxFactory.List(sectionStatements));
    }

    /// <summary>
    /// Builds the rewritten sections for a switch statement that has a multi-line section, adding braces
    /// to every section that has a body
    /// </summary>
    /// <param name="sections">The original switch sections</param>
    /// <param name="hasConditionalDirectiveInSwitch">Whether a conditional directive stands between the braces of the switch</param>
    /// <returns>The rewritten sections</returns>
    private List<SwitchSectionSyntax> BuildSections(SyntaxList<SwitchSectionSyntax> sections, bool hasConditionalDirectiveInSwitch)
    {
        var newSections = new List<SwitchSectionSyntax>(sections.Count);

        foreach (var section in sections)
        {
            newSections.Add(BuildSection(section, hasConditionalDirectiveInSwitch));
        }

        return newSections;
    }

    /// <summary>
    /// Builds the rewritten form of a single switch section of a switch that has a multi-line section:
    /// a fall-through or <c>break</c>-only section stays as written, every other section is braced by <c>AddBraces</c>,
    /// which keeps an existing block and a section whose braces a directive could break as written
    /// </summary>
    /// <param name="section">The original switch section</param>
    /// <param name="hasConditionalDirectiveInSwitch">Whether a conditional directive stands between the braces of the switch</param>
    /// <returns>The rewritten section</returns>
    private SwitchSectionSyntax BuildSection(SwitchSectionSyntax section, bool hasConditionalDirectiveInSwitch)
    {
        if (IsFallThroughSection(section))
        {
            return section;
        }

        return IsEmptySection(section) ? section : AddBraces(section, hasConditionalDirectiveInSwitch);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitSwitchStatement(SwitchStatementSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        // Before C# 11, an interpolation of a non-verbatim interpolated string cannot hold a line break (CS8967),
        // so braces on their own lines cannot be placed there: the switch stays as written
        if (StringInterpolationUtilities.IsInsideSingleLineInterpolation(node, _context.LanguageVersion))
        {
            return node;
        }

        node = (SwitchStatementSyntax)base.VisitSwitchStatement(node);

        if (node == null)
        {
            return null;
        }

        var sections = node.Sections;

        if (sections.Count == 0)
        {
            return node;
        }

        // Without a multi-line section the switch needs no braces, and existing braces are not removed
        if (HasAnyMultiLineSection(sections) == false)
        {
            return node;
        }

        // A goto into another section, or a local shared between sections, ties the sections
        // together: braces would hide the target or the local, so the whole switch stays as written
        if (HasCrossSectionGotoTarget(node)
            || HasCrossSectionLocalUse(node))
        {
            return node;
        }

        var newSections = BuildSections(sections, HasConditionalDirectiveBetweenBraces(node));

        return node.WithSections(SyntaxFactory.List(newSections));
    }

    #endregion // CSharpSyntaxVisitor
}