using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The first phase: refuses an input that holds a shape <c>sdd/specs/formatter/unsupported-syntax.md</c> declares unsupported,
/// decided on exactly the node the phases receive and from that node alone, and changes nothing (FMT-UNSUP-001 to
/// FMT-UNSUP-003). <see cref="FindUnsupportedSyntax"/> is the one statement of the unsupported shapes; the phase,
/// <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/>, and
/// <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode, SyntaxNode)"/> all ask it (FMT-UNSUP-007);
/// SHARED-FIX-010 states which query form a code fix asks
/// </summary>
internal sealed partial class PrecheckPhase : IFormattingPhase
{
    #region Constants

    /// <summary>
    /// The reason given for a comment inside a variable declaration (FMT-UNSUP-004)
    /// </summary>
    internal const string VariableDeclarationCommentReason = "a comment between a variable declaration's own tokens";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a conditional operator and its branch (FMT-UNSUP-008)
    /// </summary>
    internal const string ConditionalOperatorCommentReason = "a comment or directive between a conditional operator and its branch";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a list element and the comma behind it, with the
    /// comma on a later line (FMT-UNSUP-009)
    /// </summary>
    internal const string ListSeparatorCommentReason = "a comment or directive between a list element and the comma behind it";

    /// <summary>
    /// The reason given for a directive or disabled text inside a field declaration with several declarators (FMT-UNSUP-010)
    /// </summary>
    internal const string FieldDeclarationDirectiveReason = "a directive inside a field declaration with several declarators";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a binary operator and its right operand (FMT-UNSUP-011)
    /// </summary>
    internal const string BinaryOperatorCommentReason = "a comment or directive between a binary operator and its right operand";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the arrow of an expression body and its expression
    /// (FMT-UNSUP-012)
    /// </summary>
    internal const string ExpressionBodyArrowCommentReason = "a comment or directive between the arrow of an expression body and its expression";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the arrow of an expression body and the token in
    /// front of it (FMT-UNSUP-013)
    /// </summary>
    internal const string ExpressionBodyArrowLeadingCommentReason = "a comment or directive between the arrow of an expression body and the code in front of it";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of an argument list, an element access, a
    /// conditional element access, or a null-forgiving operator, or between the <c>?</c> and the <c>[</c> of a conditional
    /// element access (FMT-UNSUP-014)
    /// </summary>
    internal const string AttachedPartCommentReason = "a comment or directive in front of an argument list, an element access, or a null-forgiving operator";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between two tokens of a link operator <c>?.</c>,
    /// <c>!.</c>, or <c>!?.</c> (FMT-UNSUP-015)
    /// </summary>
    internal const string LinkOperatorCommentReason = "a comment or directive inside a ?. or !. operator";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the <c>.</c> of a simple member access or a member
    /// binding and its member name (FMT-UNSUP-016)
    /// </summary>
    internal const string LinkDotNameCommentReason = "a comment or directive between a . and its member name";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between <c>return</c>, <c>throw</c>, <c>await</c>, or
    /// <c>new</c> and what follows it (FMT-UNSUP-017)
    /// </summary>
    internal const string KeywordOperandCommentReason = "a comment or directive between return, throw, await, or new and what follows it";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the <c>is</c> of a pattern match and its pattern
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string IsPatternCommentReason = "a comment or directive between is and its pattern";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between <c>and</c>, <c>or</c>, or <c>not</c> and its
    /// pattern (FMT-UNSUP-017)
    /// </summary>
    internal const string PatternCombinatorCommentReason = "a comment or directive between and, or, or not and its pattern";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>when</c> of a switch arm (FMT-UNSUP-017)
    /// </summary>
    internal const string SwitchArmWhenCommentReason = "a comment or directive in front of the when of a switch arm";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>=&gt;</c> of a switch arm (FMT-UNSUP-017)
    /// </summary>
    internal const string SwitchArmArrowCommentReason = "a comment or directive in front of the => of a switch arm";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>:</c> of a base list (FMT-UNSUP-017)
    /// </summary>
    internal const string BaseListCommentReason = "a comment or directive in front of the : of a base list";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind a modifier (FMT-UNSUP-017)
    /// </summary>
    internal const string ModifierCommentReason = "a comment or directive behind a modifier";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>when</c> of a catch clause (FMT-UNSUP-017)
    /// </summary>
    internal const string CatchFilterCommentReason = "a comment or directive in front of the when of a catch clause";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind a <c>;</c> of a <c>for</c> header (FMT-UNSUP-017)
    /// </summary>
    internal const string ForHeaderCommentReason = "a comment or directive behind a ; of a for header";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>in</c> of a <c>foreach</c> statement
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string ForEachExpressionCommentReason = "a comment or directive behind the in of a foreach statement";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>in</c> of a <c>foreach</c> statement
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string ForEachInCommentReason = "a comment or directive in front of the in of a foreach statement";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between <c>stackalloc</c> and what follows it
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string StackallocCommentReason = "a comment or directive between stackalloc and what follows it";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text next to a keyword of a query clause (FMT-UNSUP-017)
    /// </summary>
    internal const string QueryKeywordCommentReason = "a comment or directive next to a keyword of a query clause";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a relational pattern's operator and its value
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string RelationalPatternCommentReason = "a comment or directive between a relational pattern's operator and its value";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a prefix operator and its operand (FMT-UNSUP-017)
    /// </summary>
    internal const string PrefixOperatorCommentReason = "a comment or directive between a prefix operator and its operand";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of a postfix <c>++</c> or <c>--</c>
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string PostfixOperatorCommentReason = "a comment or directive in front of a postfix ++ or --";

    /// <summary>
    /// The reason given for a comment in front of the <c>;</c> of a statement (FMT-UNSUP-017)
    /// </summary>
    internal const string StatementSemicolonCommentReason = "a comment in front of the ; of a statement";

    /// <summary>
    /// The reason given for a comment in front of the <c>;</c> of the expression body of a method, a constructor, a finalizer,
    /// an operator, or a conversion operator (FMT-UNSUP-017)
    /// </summary>
    internal const string ExpressionBodySemicolonCommentReason = "a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator";

    /// <summary>
    /// The reason given for a comment in front of the <c>;</c> that ends a declaration or a directive (FMT-UNSUP-017)
    /// </summary>
    internal const string DeclarationSemicolonCommentReason = "a comment in front of the ; of a declaration or a directive";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the keywords of a <c>yield return</c>, a
    /// <c>yield break</c>, a <c>goto case</c>, or a <c>goto default</c> statement (FMT-UNSUP-017)
    /// </summary>
    internal const string StatementHeadKeywordCommentReason = "a comment or directive between the keywords of yield return, yield break, goto case, or goto default";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the label or the value of a <c>goto</c>
    /// statement (FMT-UNSUP-017)
    /// </summary>
    internal const string GotoTargetCommentReason = "a comment or directive in front of the label or the value of a goto statement";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the keywords of an extern alias directive's or a
    /// using directive's head, or in front of the name of a using alias (FMT-UNSUP-017)
    /// </summary>
    internal const string DirectiveHeadKeywordCommentReason = "a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the name of an extern alias directive or of the
    /// name a using directive imports (FMT-UNSUP-017)
    /// </summary>
    internal const string DirectiveNameCommentReason = "a comment or directive in front of the name of an extern alias or a using directive";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text next to the <c>..</c> of a range (FMT-UNSUP-017)
    /// </summary>
    internal const string RangeOperatorCommentReason = "a comment or directive next to the .. of a range";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>..</c> of a spread element or a slice pattern
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string SpreadOrSliceCommentReason = "a comment or directive behind the .. of a spread element or a slice pattern";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text next to the <c>.</c> or <c>::</c> of a name (FMT-UNSUP-017)
    /// </summary>
    internal const string NameSeparatorCommentReason = "a comment or directive next to the . or :: of a name";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>[</c> of an array rank specifier
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string ArrayRankSpecifierCommentReason = "a comment or directive in front of the [ of an array rank specifier";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>?</c> of a nullable type (FMT-UNSUP-017)
    /// </summary>
    internal const string NullableTypeCommentReason = "a comment or directive in front of the ? of a nullable type";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>*</c> of a pointer type (FMT-UNSUP-017)
    /// </summary>
    internal const string PointerTypeCommentReason = "a comment or directive in front of the * of a pointer type";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>&lt;</c> of a type argument list
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string TypeArgumentListCommentReason = "a comment or directive in front of the < of a type argument list";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a declaration's type and its name (FMT-UNSUP-017)
    /// </summary>
    internal const string DeclarationTypeNameCommentReason = "a comment or directive between a declaration's type and its name";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>delegate</c>, <c>event</c>, <c>implicit</c>,
    /// <c>explicit</c>, <c>operator</c>, or <c>checked</c> keyword of a declaration head (FMT-UNSUP-017)
    /// </summary>
    internal const string DeclarationHeadKeywordCommentReason = "a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the keyword of a type declaration or behind the
    /// <c>class</c> or <c>struct</c> keyword of a record (FMT-UNSUP-017)
    /// </summary>
    internal const string TypeDeclarationKeywordCommentReason = "a comment or directive between a type declaration's keyword and its name";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>namespace</c> keyword of a namespace
    /// declaration (FMT-UNSUP-017)
    /// </summary>
    internal const string NamespaceKeywordCommentReason = "a comment or directive between namespace and its name";

    /// <summary>
    /// The reason given for a directive or disabled text behind the <c>using</c> keyword of a using declaration
    /// (FMT-UNSUP-017); a comment there gives the reason of a comment inside a variable declaration (FMT-UNSUP-004)
    /// </summary>
    internal const string UsingDeclarationKeywordCommentReason = "a comment or directive between using and its declaration's type";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the designation of a recursive or list pattern
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string PatternDesignationCommentReason = "a comment or directive in front of the designation of a pattern";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between an indexer's <c>this</c> and the <c>[</c> of its
    /// parameter list (FMT-UNSUP-017)
    /// </summary>
    internal const string IndexerParameterListCommentReason = "a comment or directive between this and the [ of an indexer";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of the <c>(</c> of a parameter list, behind the
    /// token of the list's owner in front of it (FMT-UNSUP-017)
    /// </summary>
    internal const string ParameterListOpenParenCommentReason = "a comment or directive in front of the ( of a parameter list";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between a cast and its operand (FMT-UNSUP-017)
    /// </summary>
    internal const string CastCommentReason = "a comment or directive between a cast and its operand";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>=&gt;</c> of a lambda (FMT-UNSUP-017)
    /// </summary>
    internal const string LambdaArrowCommentReason = "a comment or directive behind the => of a lambda";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the last token of a lambda's parameter list and
    /// its <c>=&gt;</c> (FMT-UNSUP-017)
    /// </summary>
    internal const string LambdaParameterListCommentReason = "a comment or directive in front of the => of a lambda";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of <c>with</c> (FMT-UNSUP-017)
    /// </summary>
    internal const string WithCommentReason = "a comment or directive in front of with";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of or behind the <c>=</c> of an anonymous-object
    /// member (FMT-UNSUP-017)
    /// </summary>
    internal const string AnonymousMemberEqualsCommentReason = "a comment or directive in front of or behind the = of an anonymous-object member";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text in front of or behind the <c>=</c> of a <c>let</c> clause
    /// (FMT-UNSUP-017)
    /// </summary>
    internal const string LetClauseEqualsCommentReason = "a comment or directive in front of or behind the = of a let clause";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text inside a list of omitted type arguments (FMT-UNSUP-018)
    /// </summary>
    internal const string OmittedTypeArgumentCommentReason = "a comment or directive inside a list of omitted type arguments";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind an assignment operator or behind the <c>=</c> of an
    /// equals-value clause (FMT-UNSUP-020)
    /// </summary>
    internal const string AssignmentCommentReason = "a comment or directive behind an assignment operator or the = of a declaration";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>=&gt;</c> of a switch-expression arm
    /// (FMT-UNSUP-021)
    /// </summary>
    internal const string SwitchArmExpressionCommentReason = "a comment or directive behind the => of a switch arm";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text behind the <c>=</c> of an attribute argument or of a using
    /// alias (FMT-UNSUP-022)
    /// </summary>
    internal const string NameEqualsCommentReason = "a comment or directive behind the = of an attribute argument or a using alias";

    /// <summary>
    /// The reason given for an active region directive inside a member, in the header of a type, or anywhere in a file with
    /// top-level statements (FMT-UNSUP-023)
    /// </summary>
    internal const string RegionInsideMemberReason = "a region directive inside a member";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between two tokens of a declaration's type, a parameter's
    /// type, a lambda's return type, a conversion operator's type, the name of an explicit interface specifier, or a <c>ref</c>
    /// or <c>scoped</c> type wherever it stands (FMT-UNSUP-024)
    /// </summary>
    internal const string DeclarationTypeCommentReason = "a comment or directive inside a declaration's type";

    /// <summary>
    /// The reason given for a comment, a directive, or disabled text between the <c>{</c> of an accessor list the line-break
    /// phase joins onto its declaration's line and the token in front of it (FMT-UNSUP-025)
    /// </summary>
    internal const string AccessorListGapCommentReason = "a comment or directive in front of the { of an accessor list";

    /// <summary>
    /// The reason given for a delimited comment that spans several lines with a token with text behind its closing <c>*/</c>, on
    /// that line (FMT-UNSUP-026)
    /// </summary>
    internal const string CommentClosingLineReason = "code behind the closing line of a comment that spans several lines";

    /// <summary>
    /// The reason given for text the parser skips (FMT-UNSUP-027)
    /// </summary>
    internal const string SkippedTextReason = "text the parser skips";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Finds the unsupported shape that starts first in the text of a node, deciding from the tokens and trivia inside the node
    /// alone (FMT-UNSUP-001, FMT-UNSUP-003)
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The shape with its location in the node's syntax tree, or <see langword="null"/> when the node holds none</returns>
    internal static UnsupportedSyntax FindUnsupportedSyntax(SyntaxNode node)
    {
        SyntaxTrivia? firstComment = null;
        SyntaxTrivia? firstOperatorTrivia = null;
        SyntaxTrivia? firstFieldDirective = null;
        SyntaxTrivia? firstBinaryOperatorTrivia = null;
        SyntaxTrivia? firstArrowTrivia = null;
        SyntaxTrivia? firstArrowLeadingTrivia = null;
        SyntaxTrivia? firstLinkOperatorTrivia = null;
        SyntaxTrivia? firstLinkDotNameTrivia = null;

        foreach (var descendant in node.DescendantNodesAndSelf())
        {
            switch (descendant)
            {
                case VariableDeclarationSyntax declaration:
                    {
                        firstComment = SelectFirst(firstComment, FindCommentInDeclaration(declaration, declaration == node));
                    }
                    break;

                case ConditionalExpressionSyntax conditional:
                    {
                        firstOperatorTrivia = SelectFirst(firstOperatorTrivia, FindTriviaBehindConditionalOperator(conditional));
                    }
                    break;

                case FieldDeclarationSyntax fieldDeclaration:
                    {
                        firstFieldDirective = SelectFirst(firstFieldDirective, FindDirectiveInFieldDeclaration(fieldDeclaration));
                    }
                    break;

                case BinaryExpressionSyntax binary:
                    {
                        firstBinaryOperatorTrivia = SelectFirst(firstBinaryOperatorTrivia, FindTriviaBehindBinaryOperator(binary));
                    }
                    break;

                case ArrowExpressionClauseSyntax arrowExpressionClause:
                    {
                        firstArrowTrivia = SelectFirst(firstArrowTrivia, FindTriviaBehindExpressionBodyArrow(arrowExpressionClause));
                        firstArrowLeadingTrivia = SelectFirst(firstArrowLeadingTrivia,
                                                              FindTriviaInFrontOfExpressionBodyArrow(node, arrowExpressionClause));
                    }
                    break;

                case ExpressionSyntax link when link is MemberAccessExpressionSyntax or MemberBindingExpressionSyntax:
                    {
                        firstLinkOperatorTrivia = SelectFirst(firstLinkOperatorTrivia, FindTriviaInsideLinkOperator(node, link));
                        firstLinkDotNameTrivia = SelectFirst(firstLinkDotNameTrivia, FindTriviaBetweenLinkDotAndName(link));
                    }
                    break;
            }
        }

        // Of two shapes that start at the same trivia, the one listed first wins: FMT-UNSUP-004 keeps its reason for a comment,
        // and FMT-UNSUP-009 for a directive, in front of a comma between two declarators; FMT-UNSUP-009 gives its own for a
        // comment in front of every other comma inside a variable declaration, and FMT-UNSUP-010 gives its own for every other
        // directive inside a field declaration with several declarators. FMT-UNSUP-011, FMT-UNSUP-012, and FMT-UNSUP-013 are listed
        // last, so FMT-UNSUP-004 and FMT-UNSUP-010 keep their reason for a comment or directive behind a binary operator, and
        // FMT-UNSUP-010 keeps its reason for a directive on either side of the arrow of an expression body, that they refuse as well.
        // FMT-UNSUP-014 is listed after them, so FMT-UNSUP-004 and FMT-UNSUP-010 keep their reason for a comment or directive in
        // the gap of an attached part that they refuse as well. FMT-UNSUP-015 and FMT-UNSUP-016 are listed last, so FMT-UNSUP-004
        // and FMT-UNSUP-010 keep their reason for a comment or directive inside a link operator or between a link's dot and its
        // member name that they refuse as well. FMT-UNSUP-017, FMT-UNSUP-018, FMT-UNSUP-020, FMT-UNSUP-021, FMT-UNSUP-022,
        // FMT-UNSUP-024, FMT-UNSUP-025, FMT-UNSUP-026, FMT-UNSUP-027, and FMT-UNSUP-023 are listed after every other shape, in this order,
        // so FMT-UNSUP-004, FMT-UNSUP-009, and FMT-UNSUP-010 keep their reason for a comment or directive they refuse as well, every other shape keeps
        // its reason for one inside a declaration's type, except in the gaps for which GetJoinedGapReason gives that type's, and a region directive gives the reason of every other shape it stands in
        var candidates = CreateDeclarationCandidates(node, firstComment, firstFieldDirective);

        candidates.AddRange([
                                (firstOperatorTrivia, ConditionalOperatorCommentReason),
                                (firstBinaryOperatorTrivia, BinaryOperatorCommentReason),
                                (firstArrowTrivia, ExpressionBodyArrowCommentReason),
                                (firstArrowLeadingTrivia, ExpressionBodyArrowLeadingCommentReason),
                                (FindTriviaInAttachedPartGap(node), AttachedPartCommentReason),
                                (firstLinkOperatorTrivia, LinkOperatorCommentReason),
                                (firstLinkDotNameTrivia, LinkDotNameCommentReason)
                            ]);

        AddLastCandidates(node, candidates);

        return CreateFirstUnsupportedSyntax(node, candidates);
    }

    /// <summary>
    /// Creates the candidates of the shapes that can start at the same trivia inside a variable or field declaration, in the
    /// order that decides which reason wins: FMT-UNSUP-004 before FMT-UNSUP-009 before FMT-UNSUP-010 when the trivia stands in
    /// front of a comma between two declarators, and the reverse order otherwise
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <param name="firstComment">The first comment inside a variable declaration (FMT-UNSUP-004)</param>
    /// <param name="firstFieldDirective">The first directive inside a field declaration with several declarators (FMT-UNSUP-010)</param>
    /// <returns>The candidates in their order of precedence</returns>
    private static List<(SyntaxTrivia? Trivia, string Reason)> CreateDeclarationCandidates(SyntaxNode node,
                                                                                           SyntaxTrivia? firstComment,
                                                                                           SyntaxTrivia? firstFieldDirective)
    {
        var (firstSeparatorTrivia, isDeclaratorComma) = FindTriviaInFrontOfComma(node);

        return isDeclaratorComma
                   ? [
                         (firstComment, VariableDeclarationCommentReason),
                         (firstSeparatorTrivia, ListSeparatorCommentReason),
                         (firstFieldDirective, FieldDeclarationDirectiveReason)
                     ]
                   : [
                         (firstFieldDirective, FieldDeclarationDirectiveReason),
                         (firstSeparatorTrivia, ListSeparatorCommentReason),
                         (firstComment, VariableDeclarationCommentReason)
                     ];
    }

    /// <summary>
    /// Creates the unsupported shape of the candidate whose trivia starts first; of two candidates that start at the same
    /// trivia, the one listed first wins
    /// </summary>
    /// <param name="node">The node the candidates were found in</param>
    /// <param name="candidates">The first trivia of every shape, or <see langword="null"/> for a shape the node does not hold, with the shape's reason</param>
    /// <returns>The shape with its location in the node's syntax tree, or <see langword="null"/> when the node holds none</returns>
    private static UnsupportedSyntax CreateFirstUnsupportedSyntax(SyntaxNode node, List<(SyntaxTrivia? Trivia, string Reason)> candidates)
    {
        (SyntaxTrivia? Trivia, string Reason) first = (null, null);

        foreach (var candidate in candidates)
        {
            if (candidate.Trivia != null
                && (first.Trivia == null || candidate.Trivia.Value.FullSpan.Start < first.Trivia.Value.FullSpan.Start))
            {
                first = candidate;
            }
        }

        return first.Trivia == null
                   ? null
                   : new UnsupportedSyntax(first.Reason, Location.Create(node.SyntaxTree, first.Trivia.Value.FullSpan));
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between a comma token of a node and the token in front of it, where
    /// the comma stands on a later line of the text than the line that token ends on (FMT-UNSUP-009). The gap starts behind the
    /// last token with text in front of the comma, so an omitted element without text belongs to it, and a line break counts
    /// wherever it stands in the gap's text, also inside a multi-line comment. The node's tokens are walked once in text order,
    /// carrying the last token with text and the tokens without text behind it, so the cost grows linearly with the number of
    /// tokens. A comma with no token with text in front of it inside the node is skipped, because the node alone does not decide
    /// its gap
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The first such trivia, or <see langword="null"/>, and whether its comma separates two declarators of a variable declaration</returns>
    private static (SyntaxTrivia? Trivia, bool IsDeclaratorComma) FindTriviaInFrontOfComma(SyntaxNode node)
    {
        SyntaxToken? previousToken = null;
        var zeroWidthTokens = new List<SyntaxToken>();

        foreach (var token in node.DescendantTokens())
        {
            if (token.Span.IsEmpty)
            {
                zeroWidthTokens.Add(token);

                continue;
            }

            if (token.IsKind(SyntaxKind.CommaToken)
                && previousToken != null)
            {
                var firstTrivia = FindTriviaInGap(previousToken.Value, zeroWidthTokens, token);

                if (firstTrivia != null)
                {
                    return (firstTrivia, token.Parent is VariableDeclarationSyntax);
                }
            }

            previousToken = token;
            zeroWidthTokens.Clear();
        }

        return (null, false);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text in the gap between two tokens, when the gap's text holds a line break.
    /// The gap is the trailing trivia of the first token, the trivia of every token without text between them, and the leading
    /// trivia of the second, in text order
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="zeroWidthTokens">The tokens without text between the two tokens, in text order</param>
    /// <param name="nextToken">The token behind the gap</param>
    /// <returns>The first such trivia, or <see langword="null"/> when there is none or the gap holds no line break</returns>
    private static SyntaxTrivia? FindTriviaInGap(SyntaxToken previousToken, List<SyntaxToken> zeroWidthTokens, SyntaxToken nextToken)
    {
        SyntaxTrivia? firstTrivia = null;
        var hasLineBreak = false;

        VisitGapTrivia(previousToken.TrailingTrivia, ref firstTrivia, ref hasLineBreak);

        foreach (var token in zeroWidthTokens)
        {
            VisitGapTrivia(token.LeadingTrivia, ref firstTrivia, ref hasLineBreak);
            VisitGapTrivia(token.TrailingTrivia, ref firstTrivia, ref hasLineBreak);
        }

        VisitGapTrivia(nextToken.LeadingTrivia, ref firstTrivia, ref hasLineBreak);

        return hasLineBreak
                   ? firstTrivia
                   : null;
    }

    /// <summary>
    /// Visits one trivia list of a gap between two tokens: records whether its text holds a line break, and the first comment,
    /// directive, or disabled text when none has been found yet
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="firstTrivia">The first comment, directive, or disabled text of the gap found so far, or <see langword="null"/></param>
    /// <param name="hasLineBreak">Whether the gap's text visited so far holds a line break</param>
    private static void VisitGapTrivia(SyntaxTriviaList triviaList, ref SyntaxTrivia? firstTrivia, ref bool hasLineBreak)
    {
        foreach (var trivia in triviaList)
        {
            var text = trivia.ToFullString();

            hasLineBreak |= text.Contains('\n') || text.Contains('\r');

            if (firstTrivia == null
                && (SyntaxTriviaUtilities.IsCommentTrivia(trivia) || SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(trivia)))
            {
                firstTrivia = trivia;
            }
        }
    }

    /// <summary>
    /// Gets the one of two trivia that starts first in the text
    /// </summary>
    /// <param name="current">The trivia found so far, or <see langword="null"/></param>
    /// <param name="candidate">The trivia found next, or <see langword="null"/></param>
    /// <returns>The trivia that starts first, or <see langword="null"/> when there is none</returns>
    private static SyntaxTrivia? SelectFirst(SyntaxTrivia? current, SyntaxTrivia? candidate)
    {
        return candidate != null
               && (current == null || candidate.Value.FullSpan.Start < current.Value.FullSpan.Start)
                   ? candidate
                   : current;
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between an operator of a conditional expression and the branch behind
    /// it: in the trailing trivia of the <c>?</c> or the <c>:</c>, or in the leading trivia of the branch's first token
    /// (FMT-UNSUP-008)
    /// </summary>
    /// <param name="conditional">The conditional expression</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaBehindConditionalOperator(ConditionalExpressionSyntax conditional)
    {
        return FindTriviaBehindToken(conditional.QuestionToken, conditional.WhenTrue)
                   ?? FindTriviaBehindToken(conditional.ColonToken, conditional.WhenFalse);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between the operator of a binary expression and its right operand: in
    /// the trailing trivia of the operator, or in the leading trivia of the right operand's first token (FMT-UNSUP-011). The
    /// syntax tree decides what a binary expression is, so an <c>is</c> the parser reads as a type test counts, and a pattern
    /// match, an assignment, or a range does not
    /// </summary>
    /// <param name="binary">The binary expression</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaBehindBinaryOperator(BinaryExpressionSyntax binary)
    {
        return FindTriviaBehindToken(binary.OperatorToken, binary.Right);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between the arrow of an expression body and its expression: in the
    /// trailing trivia of the <c>=&gt;</c>, or in the leading trivia of the expression's first token (FMT-UNSUP-012). An arrow
    /// clause is the expression body of a member, an accessor, or a local function; the arrow of a lambda or of a
    /// switch-expression arm is no arrow clause
    /// </summary>
    /// <param name="arrowExpressionClause">The arrow clause</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaBehindExpressionBodyArrow(ArrowExpressionClauseSyntax arrowExpressionClause)
    {
        return FindTriviaBehindToken(arrowExpressionClause.ArrowToken, arrowExpressionClause.Expression);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between the arrow of an expression body and the token in front of it:
    /// in the trailing trivia of that token, or in the leading trivia of the <c>=&gt;</c> (FMT-UNSUP-013). The gap lies between
    /// two tokens, so a node that holds the arrow but not the token in front of it, such as the arrow clause itself, does not
    /// hold it (FMT-UNSUP-003)
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <param name="arrowExpressionClause">The arrow clause</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInFrontOfExpressionBodyArrow(SyntaxNode node, ArrowExpressionClauseSyntax arrowExpressionClause)
    {
        var arrowToken = arrowExpressionClause.ArrowToken;
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(arrowToken);

        if (previousToken == default
            || node.Span.Contains(previousToken.Span) == false)
        {
            return null;
        }

        return FindFirstUnsupportedOperatorTrivia(previousToken.TrailingTrivia)
                   ?? FindFirstUnsupportedOperatorTrivia(arrowToken.LeadingTrivia);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text in a gap of an attached part (FMT-UNSUP-014): in front of the
    /// first token of an argument list, an attribute's included, an element access, a conditional element access, or a
    /// null-forgiving operator, or between the <c>?</c> and the <c>[</c> of a conditional element access
    /// (<see cref="AttachedPartGapUtilities.IsAttachedPartGap"/>), in the trailing trivia of the token in front of the gap or
    /// in the leading trivia of the token behind it. The gap lies between two tokens, so a gap whose token in front lies
    /// outside the node is not looked at (FMT-UNSUP-003). The node's tokens are walked once in text order
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInAttachedPartGap(SyntaxNode node)
    {
        foreach (var token in node.DescendantTokens())
        {
            if (AttachedPartGapUtilities.IsAttachedPartGap(token) == false)
            {
                continue;
            }

            var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

            if (previousToken == default
                || node.Span.Contains(previousToken.Span) == false)
            {
                continue;
            }

            var trivia = FindFirstUnsupportedOperatorTrivia(previousToken.TrailingTrivia)
                             ?? FindFirstUnsupportedOperatorTrivia(token.LeadingTrivia);

            if (trivia != null)
            {
                return trivia;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between two tokens of the link operator of a member access or a
    /// member binding (FMT-UNSUP-015): in the trailing trivia of an operator token other than its <c>.</c>, or in the leading
    /// trivia of an operator token other than its first. The chain model's <see cref="FluentChain.GetLinkOperatorTokens"/>
    /// is the one definition of which tokens form the operator, so every gap the line-break phase can join inside a link
    /// operator is refused; the precheck looks at every member access and member binding of its input, which is more than
    /// the links of the chains the phase normalizes. A plain <c>.</c> is one token and has no such gap. The operator's first token lies in front of the
    /// node of a member binding, so an operator whose first token lies outside the input is not looked at (FMT-UNSUP-003)
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <param name="link">The member access or member binding</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInsideLinkOperator(SyntaxNode node, ExpressionSyntax link)
    {
        var tokens = FluentChain.GetLinkOperatorTokens(link);

        if (tokens.Count < 2
            || node.Span.Contains(tokens[0].Span) == false)
        {
            return null;
        }

        for (var tokenIndex = 1; tokenIndex < tokens.Count; tokenIndex++)
        {
            var trivia = FindFirstUnsupportedOperatorTrivia(tokens[tokenIndex - 1].TrailingTrivia)
                             ?? FindFirstUnsupportedOperatorTrivia(tokens[tokenIndex].LeadingTrivia);

            if (trivia != null)
            {
                return trivia;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between the <c>.</c> of a simple member access or a member binding
    /// and its member name (FMT-UNSUP-016): in the trailing trivia of the <c>.</c>, or in the leading trivia of the name's first
    /// token. The <c>.</c> and the name belong to the link's own node, so an input that holds the link holds the whole gap, and
    /// one that holds only the name holds none of it (FMT-UNSUP-003). The <c>-&gt;</c> of a pointer member access is no link
    /// </summary>
    /// <param name="link">The member access or member binding</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaBetweenLinkDotAndName(ExpressionSyntax link)
    {
        var (dotToken, name) = link switch
                               {
                                   MemberAccessExpressionSyntax memberAccess when memberAccess.IsKind(SyntaxKind.SimpleMemberAccessExpression) => (memberAccess.OperatorToken, memberAccess.Name),
                                   MemberBindingExpressionSyntax memberBinding => (memberBinding.OperatorToken, memberBinding.Name),
                                   _ => (default, null)
                               };

        if (name == null)
        {
            return null;
        }

        return FindTriviaBehindToken(dotToken, name);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text behind the <c>=</c> of an attribute argument or a using alias
    /// (FMT-UNSUP-022)
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The first such trivia, or <see langword="null"/> when there is none or the node is neither of the two</returns>
    private static SyntaxTrivia? FindTriviaBehindNameEquals(SyntaxNode node)
    {
        return node switch
               {
                   AttributeArgumentSyntax { NameEquals: { } nameEquals } attributeArgument => FindTriviaBehindToken(nameEquals.EqualsToken,
                                                                                                                     attributeArgument.Expression),
                   UsingDirectiveSyntax { Alias: { } alias } usingDirective => FindTriviaBehindToken(alias.EqualsToken,
                                                                                                     usingDirective.NamespaceOrType),
                   _ => null
               };
    }

    /// <summary>
    /// Adds the candidates of the shapes listed after every other shape, in this order: a gap the line-break phase joins
    /// (FMT-UNSUP-017), a list of omitted type arguments (FMT-UNSUP-018), the gap behind an assignment operator or the
    /// <c>=</c> of an equals-value clause (FMT-UNSUP-020), the gap behind the <c>=&gt;</c> of a switch-expression arm
    /// (FMT-UNSUP-021), the gap behind the <c>=</c> of an attribute argument or a using alias (FMT-UNSUP-022), the inside of a
    /// declaration's type or a <c>ref</c> or <c>scoped</c> type (FMT-UNSUP-024), the gap in front of the <c>{</c> of an accessor list (FMT-UNSUP-025), a comment
    /// with code behind its closing line (FMT-UNSUP-026), so a comment another shape refuses gives that shape's reason, text the parser
    /// skips (FMT-UNSUP-027), at which no other shape starts, and a region
    /// directive inside a member (FMT-UNSUP-023), which is listed after every other shape, so a region directive in front of
    /// the <c>{</c> of an accessor list FMT-UNSUP-025 refuses gives that shape's reason. In front of a nullable type's
    /// <c>?</c>, a pointer type's <c>*</c>, or a type argument list's <c>&lt;</c>, a trivia that is also one inside a
    /// declaration's type gives FMT-UNSUP-024's reason instead of FMT-UNSUP-017's
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <param name="candidates">The candidates in their order of precedence</param>
    private static void AddLastCandidates(SyntaxNode node, List<(SyntaxTrivia? Trivia, string Reason)> candidates)
    {
        var (firstJoinedGapTrivia, joinedGap) = FindTriviaInJoinedGap(node);

        SyntaxTrivia? firstOmittedTypeArgumentTrivia = null;
        SyntaxTrivia? firstAssignmentTrivia = null;
        SyntaxTrivia? firstSwitchArmTrivia = null;
        SyntaxTrivia? firstNameEqualsTrivia = null;
        SyntaxTrivia? firstDeclarationTypeTrivia = null;
        SyntaxTrivia? firstAccessorListGapTrivia = null;

        foreach (var descendant in node.DescendantNodesAndSelf())
        {
            firstDeclarationTypeTrivia = SelectFirst(firstDeclarationTypeTrivia, FindTriviaInsideDeclarationType(descendant));
            firstNameEqualsTrivia = SelectFirst(firstNameEqualsTrivia, FindTriviaBehindNameEquals(descendant));

            switch (descendant)
            {
                case TypeArgumentListSyntax typeArgumentList:
                    {
                        firstOmittedTypeArgumentTrivia = SelectFirst(firstOmittedTypeArgumentTrivia,
                                                                     FindTriviaInOmittedTypeArgumentList(typeArgumentList));
                    }
                    break;

                case AssignmentExpressionSyntax assignment:
                    {
                        firstAssignmentTrivia = SelectFirst(firstAssignmentTrivia, FindTriviaBehindToken(assignment.OperatorToken, assignment.Right));
                    }
                    break;

                case EqualsValueClauseSyntax equalsValueClause:
                    {
                        firstAssignmentTrivia = SelectFirst(firstAssignmentTrivia,
                                                            FindTriviaBehindToken(equalsValueClause.EqualsToken, equalsValueClause.Value));
                    }
                    break;

                case SwitchExpressionArmSyntax arm:
                    {
                        firstSwitchArmTrivia = SelectFirst(firstSwitchArmTrivia, FindTriviaBehindToken(arm.EqualsGreaterThanToken, arm.Expression));
                    }
                    break;

                case BasePropertyDeclarationSyntax declaration when declaration is PropertyDeclarationSyntax or IndexerDeclarationSyntax:
                    {
                        firstAccessorListGapTrivia = SelectFirst(firstAccessorListGapTrivia, FindTriviaInFrontOfAccessorList(declaration));
                    }
                    break;
            }
        }

        candidates.AddRange([
                                (firstJoinedGapTrivia, GetJoinedGapReason(joinedGap, firstJoinedGapTrivia == firstDeclarationTypeTrivia)),
                                (firstOmittedTypeArgumentTrivia, OmittedTypeArgumentCommentReason),
                                (firstAssignmentTrivia, AssignmentCommentReason),
                                (firstSwitchArmTrivia, SwitchArmExpressionCommentReason),
                                (firstNameEqualsTrivia, NameEqualsCommentReason),
                                (firstDeclarationTypeTrivia, DeclarationTypeCommentReason),
                                (firstAccessorListGapTrivia, AccessorListGapCommentReason),
                                (FindCommentWithCodeBehindClosingLine(node), CommentClosingLineReason),
                                (FindSkippedText(node), SkippedTextReason),
                                (FindRegionDirectiveInsideMember(node), RegionInsideMemberReason)
                            ]);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between a token and the node behind it: in the trailing trivia of
    /// the token, or in the leading trivia of the node's first token, read in that order. It is the one statement of this read
    /// for every gap between a token and the node behind it: a conditional operator and its branch (FMT-UNSUP-008), a binary
    /// operator and its right operand (FMT-UNSUP-011), the arrow of an expression body and its expression (FMT-UNSUP-012), the
    /// <c>.</c> of a link and its name (FMT-UNSUP-016), and an assignment operator, a <c>=</c>, or a switch arm's <c>=&gt;</c> and
    /// the node behind it (FMT-UNSUP-020 to FMT-UNSUP-022). The token and the node belong to one node, so an input that holds
    /// the token holds the whole gap, and one that holds only the node behind it holds none of it (FMT-UNSUP-003)
    /// </summary>
    /// <param name="token">The operator, the <c>.</c>, the <c>=</c>, or the <c>=&gt;</c></param>
    /// <param name="behind">The node behind the token</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaBehindToken(SyntaxToken token, SyntaxNode behind)
    {
        return FindFirstUnsupportedOperatorTrivia(token.TrailingTrivia)
                   ?? FindFirstUnsupportedOperatorTrivia(behind.GetFirstToken().LeadingTrivia);
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text inside a type argument list whose every argument is omitted
    /// (FMT-UNSUP-018): in the trailing trivia of its <c>&lt;</c> or of a comma, or in the leading trivia of a comma or of its
    /// <c>&gt;</c>
    /// </summary>
    /// <param name="typeArgumentList">The type argument list</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInOmittedTypeArgumentList(TypeArgumentListSyntax typeArgumentList)
    {
        if (typeArgumentList.Arguments.All(static argument => argument is OmittedTypeArgumentSyntax) == false)
        {
            return null;
        }

        foreach (var token in typeArgumentList.DescendantTokens())
        {
            var trivia = (token == typeArgumentList.LessThanToken ? null : FindFirstUnsupportedOperatorTrivia(token.LeadingTrivia))
                             ?? (token == typeArgumentList.GreaterThanToken ? null : FindFirstUnsupportedOperatorTrivia(token.TrailingTrivia));

            if (trivia != null)
            {
                return trivia;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the first comment, directive, or disabled text of a trivia list
    /// </summary>
    /// <param name="trivia">The trivia list</param>
    /// <returns>The first such trivia, or <see langword="null"/> when the list holds none</returns>
    private static SyntaxTrivia? FindFirstUnsupportedOperatorTrivia(SyntaxTriviaList trivia)
    {
        var found = trivia.FirstOrDefault(static item => SyntaxTriviaUtilities.IsCommentTrivia(item)
                                                         || SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(item));

        return found == default ? null : found;
    }

    /// <summary>
    /// Finds the first comment in the span of a variable declaration outside the places FMT-UNSUP-004 excepts: the leading
    /// trivia of the span's first token, the trailing trivia of the <c>;</c> or <c>)</c> that ends it, and the inside of an
    /// initializer value. The first and last token of each initializer value are taken once per declaration, because finding them
    /// walks the value's outermost spine. A declaration inside a value is a declaration of its own and is not looked at here
    /// </summary>
    /// <param name="declaration">The variable declaration</param>
    /// <param name="isInputRoot">Whether the declaration is the input itself, so that the statement or member around it is not part of the input</param>
    /// <returns>The first such comment, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindCommentInDeclaration(VariableDeclarationSyntax declaration, bool isInputRoot)
    {
        var (tokens, terminator) = GetSpanTokens(declaration, isInputRoot);

        var values = declaration.Variables
                                .Select(static variable => variable.Initializer?.Value)
                                .Where(static value => value != null)
                                .Select(static value => (value.Span, FirstToken: value.GetFirstToken(), LastToken: value.GetLastToken()))
                                .ToList();
        var isFirst = true;

        foreach (var token in tokens)
        {
            var valueIndex = values.FindIndex(candidate => candidate.Span.Contains(token.Span));
            var checksLeadingTrivia = isFirst == false
                                      && (valueIndex < 0 || token == values[valueIndex].FirstToken);
            var checksTrailingTrivia = token != terminator
                                       && (valueIndex < 0 || token == values[valueIndex].LastToken);

            isFirst = false;

            var comment = (checksLeadingTrivia ? FindFirstComment(token.LeadingTrivia) : null)
                              ?? (checksTrailingTrivia ? FindFirstComment(token.TrailingTrivia) : null);

            if (comment != null)
            {
                return comment;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the first directive or disabled text in a field declaration with more than one declarator, from its first token
    /// through its <c>;</c>, initializer values included, outside the leading trivia of its first token (FMT-UNSUP-010). The
    /// declarators are those of the build being parsed: a declarator in disabled text does not count
    /// </summary>
    /// <param name="fieldDeclaration">The field declaration</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindDirectiveInFieldDeclaration(FieldDeclarationSyntax fieldDeclaration)
    {
        if (fieldDeclaration.Declaration.Variables.Count < 2)
        {
            return null;
        }

        var isFirst = true;

        foreach (var token in fieldDeclaration.DescendantTokens())
        {
            var directive = (isFirst ? null : FindFirstDirectiveOrDisabledText(token.LeadingTrivia))
                                ?? FindFirstDirectiveOrDisabledText(token.TrailingTrivia);

            isFirst = false;

            if (directive != null)
            {
                return directive;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the first directive or disabled text of a trivia list
    /// </summary>
    /// <param name="trivia">The trivia list</param>
    /// <returns>The first directive or disabled text, or <see langword="null"/> when the list holds none</returns>
    private static SyntaxTrivia? FindFirstDirectiveOrDisabledText(SyntaxTriviaList trivia)
    {
        var found = trivia.FirstOrDefault(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia);

        return found == default ? null : found;
    }

    /// <summary>
    /// Gets the tokens of a variable declaration's span, from its first token through its terminator (FMT-UNSUP-004)
    /// </summary>
    /// <param name="declaration">The variable declaration</param>
    /// <param name="isInputRoot">Whether the declaration is the input itself</param>
    /// <returns>The tokens in text order, and the terminator, or the default token when the span has none in the input</returns>
    private static (List<SyntaxToken> Tokens, SyntaxToken Terminator) GetSpanTokens(VariableDeclarationSyntax declaration, bool isInputRoot)
    {
        var tokens = new List<SyntaxToken>();
        SyntaxToken terminator = default;

        switch (isInputRoot ? null : declaration.Parent)
        {
            case BaseFieldDeclarationSyntax:
            case LocalDeclarationStatementSyntax:
                {
                    tokens.AddRange(declaration.Parent.DescendantTokens());
                    terminator = tokens[tokens.Count - 1];
                }
                break;

            case ForStatementSyntax forStatement:
                {
                    terminator = forStatement.FirstSemicolonToken;
                }
                break;

            case UsingStatementSyntax usingStatement:
                {
                    terminator = usingStatement.CloseParenToken;
                }
                break;

            case FixedStatementSyntax fixedStatement:
                {
                    terminator = fixedStatement.CloseParenToken;
                }
                break;
        }

        if (tokens.Count == 0)
        {
            tokens.AddRange(declaration.DescendantTokens());

            if (terminator != default)
            {
                tokens.Add(terminator);
            }
        }

        return (tokens, terminator);
    }

    /// <summary>
    /// Gets the first comment of a trivia list
    /// </summary>
    /// <param name="trivia">The trivia list</param>
    /// <returns>The first comment, or <see langword="null"/> when the list holds none</returns>
    private static SyntaxTrivia? FindFirstComment(SyntaxTriviaList trivia)
    {
        var comment = trivia.FirstOrDefault(SyntaxTriviaUtilities.IsCommentTrivia);

        return comment == default ? null : comment;
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    /// <remarks>
    /// Returns its input unchanged, or throws <see cref="SyntaxNotSupportedException"/> for the first unsupported shape in it,
    /// which the pipeline turns into the unsupported outcome before any other phase runs (FMT-UNSUP-001)
    /// </remarks>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var unsupported = FindUnsupportedSyntax(root);

        if (unsupported != null)
        {
            throw new SyntaxNotSupportedException(unsupported);
        }

        return root;
    }

    #endregion // IFormattingPhase
}