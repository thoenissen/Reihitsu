using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Enumerations;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// The one statement of the gaps the line-break phase joins behind a keyword, <c>is</c>, a pattern combinator, a modifier, a
/// cast, a loop header, or a lambda's <c>=&gt;</c>, in front of an arm's <c>when</c> or <c>=&gt;</c>, a base list, a filter, a
/// lambda's <c>=&gt;</c>, a <c>foreach</c> statement's <c>in</c>, or <c>with</c>, and around the <c>=</c> of an
/// anonymous-object member and of a <c>let</c> clause (FMT-BREAK-016, FMT-BREAK-017, FMT-BREAK-041), next to a query clause's
/// keyword (FMT-BREAK-048), behind a relational pattern's or a prefix operator (FMT-BREAK-049, FMT-BREAK-050), in front of a
/// statement's <c>;</c> (FMT-BREAK-051), on both sides of a name's separator (FMT-BREAK-052), and in front of a postfix
/// <c>++</c> or <c>--</c> and of an array rank specifier (FMT-BREAK-053, FMT-BREAK-054), which the precheck refuses when they
/// hold a comment, a directive, or disabled text (FMT-UNSUP-017), of the gap in front of the <c>;</c> of an expression body the
/// formatter keeps (FMT-BREAK-009), which the precheck refuses as well, and of the gaps of a declaration's head — between a declaration's type and the name it declares (FMT-BREAK-056), behind the <c>delegate</c>,
/// <c>event</c>, <c>implicit</c>, <c>explicit</c>, <c>operator</c>, or <c>checked</c> keyword of a declaration head
/// (FMT-BREAK-057), between an indexer's <c>this</c> and its <c>[</c>, and in front of the <c>(</c> of a parameter list behind
/// the token of its owner (FMT-BREAK-011, FMT-BREAK-045), and behind the keyword of a type declaration, a namespace, a using
/// declaration, or a <c>ref</c> or <c>scoped</c> type (FMT-BREAK-066) —, which the precheck refuses as well, the gaps inside a
/// <c>ref</c> or <c>scoped</c> type as the inside of a declaration's type (FMT-UNSUP-024), and of the gap in front of the
/// designation of a recursive or list pattern (FMT-BREAK-067), which the precheck refuses as well, and of the gap in front of
/// the <c>;</c> that ends a declaration or a directive (FMT-BREAK-009), the gaps of a <c>yield</c>'s, a <c>goto</c>'s, or a
/// directive's head (FMT-BREAK-070), the gaps next to a range's <c>..</c> (FMT-BREAK-071), the gap behind a spread's or a
/// slice's <c>..</c> (FMT-BREAK-072), and the gaps in front of a nullable type's <c>?</c>, a pointer type's <c>*</c>, and a
/// type argument list's <c>&lt;</c> (FMT-BREAK-076), which the precheck refuses as well, and of the gaps inside a function-pointer
/// type and between the brackets of an array rank specifier without a size (FMT-BREAK-102), whose refusal
/// <see cref="Precheck.PrecheckPhase.GetJoinedGapReason(JoinedGap)"/> states, and of the gap in front of the <c>into</c> of a query
/// continuation (FMT-BREAK-105), which the precheck does not refuse. Each gap lies between two neighbouring tokens and is
/// decided by the syntax tree alone, from the roles of those two tokens
/// </summary>
internal static class JoinedGapUtilities
{
    #region Methods

    /// <summary>
    /// Determines the joined gap between two neighbouring tokens
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token behind the gap</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/> when the two tokens hold no joined gap between them</returns>
    public static JoinedGap GetGap(SyntaxToken previousToken, SyntaxToken token)
    {
        var gap = GetGapBehind(previousToken);

        if (gap == JoinedGap.None)
        {
            gap = GetGapInFrontOf(token);
        }

        if (gap == JoinedGap.None)
        {
            gap = GetTypeInteriorGap(token);
        }

        return gap == JoinedGap.None
               && IsQueryKeywordGap(previousToken, token)
                   ? JoinedGap.QueryKeyword
                   : gap;
    }

    /// <summary>
    /// Determines whether the gap between two neighbouring tokens lies next to a keyword of the innermost query clause that
    /// holds both tokens (FMT-BREAK-048), on either side of the keyword. The horizontal spacing phase reads the same gaps for
    /// the space it writes there (FMT-SPACE-030)
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if one of the two tokens is a keyword of the innermost query clause that holds both; otherwise, <see langword="false"/></returns>
    public static bool IsQueryKeywordGap(SyntaxToken previousToken, SyntaxToken token)
    {
        return IsQueryKeywordOfClauseHolding(previousToken, token)
               || IsQueryKeywordOfClauseHolding(token, previousToken);
    }

    /// <summary>
    /// Determines whether a token is a modifier of a declaration, a parameter, a function-pointer parameter, an accessor, a
    /// lambda, or an anonymous method
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is such a modifier; otherwise, <see langword="false"/></returns>
    public static bool IsModifier(SyntaxToken token)
    {
        var modifiers = token.Parent switch
                        {
                            MemberDeclarationSyntax member => member.Modifiers,
                            LocalDeclarationStatementSyntax localDeclaration => localDeclaration.Modifiers,
                            LocalFunctionStatementSyntax localFunction => localFunction.Modifiers,
                            BaseParameterSyntax parameter => parameter.Modifiers,
                            AccessorDeclarationSyntax accessor => accessor.Modifiers,
                            AnonymousFunctionExpressionSyntax anonymousFunction => anonymousFunction.Modifiers,
                            _ => default
                        };

        return modifiers.IndexOf(token) >= 0;
    }

    /// <summary>
    /// Gets the declaration whose type ends with a token, for the declarations whose type stands directly in front of what
    /// they declare (FMT-BREAK-056): a variable declaration; a property, an indexer, and an event declared with an accessor
    /// list; a method, a local function, a delegate, and an operator; a <c>foreach</c> statement that declares one loop
    /// variable; a <c>catch</c> declaration that has a name; a declaration expression; a declaration pattern; and a <c>from</c> or
    /// <c>join</c> clause whose range variable has a type. A parameter, a tuple element, a lambda's return type, and a conversion
    /// operator, whose type stands behind its <c>operator</c> keyword, are none of these
    /// </summary>
    /// <param name="token">The token that may be the last token of a declaration's type</param>
    /// <returns>The declaration, or <see langword="null"/> when the token ends no such type</returns>
    public static SyntaxNode GetDeclarationOfTypeEndingWith(SyntaxToken token)
    {
        // A node that holds the token ends with it when its span ends where the token's does (only a missing token of code with
        // syntax errors, which the formatter leaves alone, has no width); comparing the spans keeps the walk up the ancestors
        // linear, where asking each ancestor for its last token would descend it again
        for (var node = token.Parent; node != null && node.Span.End == token.Span.End; node = node.Parent)
        {
            if (node.Parent != null
                && GetDeclaredType(node.Parent) == node)
            {
                return node.Parent;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the type of a declaration whose type stands directly in front of what it declares (FMT-BREAK-056): the declared type
    /// of a variable declaration, of a property, an indexer, and an event declared with an accessor list, of a <c>foreach</c>
    /// statement that declares one loop variable, of a <c>catch</c> declaration that has a name, of a declaration expression,
    /// of a declaration pattern, and of a <c>from</c> or <c>join</c> clause whose range variable has a type, and the return type
    /// of a method, a local function, a delegate, and an operator. The precheck reads the same declarations for the inside of
    /// their types (FMT-UNSUP-024)
    /// </summary>
    /// <param name="declaration">The node that may be such a declaration</param>
    /// <returns>The type, or <see langword="null"/> when the node is no such declaration or has no such type</returns>
    public static TypeSyntax GetDeclaredType(SyntaxNode declaration)
    {
        return declaration switch
               {
                   VariableDeclarationSyntax variableDeclaration => variableDeclaration.Type,
                   BasePropertyDeclarationSyntax property => property.Type,
                   MethodDeclarationSyntax method => method.ReturnType,
                   LocalFunctionStatementSyntax localFunction => localFunction.ReturnType,
                   DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.ReturnType,
                   OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.ReturnType,
                   ForEachStatementSyntax forEach => forEach.Type,
                   CatchDeclarationSyntax catchDeclaration when catchDeclaration.Identifier.IsKind(SyntaxKind.None) == false => catchDeclaration.Type,
                   DeclarationExpressionSyntax declarationExpression => declarationExpression.Type,
                   DeclarationPatternSyntax declarationPattern => declarationPattern.Type,
                   FromClauseSyntax fromClause => fromClause.Type,
                   JoinClauseSyntax joinClause => joinClause.Type,
                   _ => null
               };
    }

    /// <summary>
    /// Determines the joined gap behind a token, decided by the role of the token in front of the gap
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetGapBehind(SyntaxToken previousToken)
    {
        var gap = GetKeywordGapBehind(previousToken);

        if (gap == JoinedGap.None)
        {
            gap = GetPunctuationGapBehind(previousToken);
        }

        if (gap == JoinedGap.None)
        {
            gap = GetModifierGap(previousToken);
        }

        return gap == JoinedGap.None
               && GetDeclarationOfTypeEndingWith(previousToken) != null
                   ? JoinedGap.DeclarationTypeName
                   : gap;
    }

    /// <summary>
    /// Determines the joined gap behind a keyword that takes an operand: <c>return</c>, <c>throw</c>, <c>await</c>,
    /// <c>new</c>, <c>stackalloc</c>, <c>is</c>, <c>and</c>, <c>or</c>, <c>not</c>, and the <c>in</c> of a <c>foreach</c>
    /// statement; behind the <c>var</c> of a <c>var</c> pattern, which stands in front of its designation as a type does
    /// (FMT-BREAK-056); and behind the <c>delegate</c>, <c>event</c>, <c>implicit</c>, <c>explicit</c>, <c>operator</c>, or
    /// <c>checked</c> keyword of a declaration head (FMT-BREAK-057); and behind the keyword of a type declaration, a record's
    /// <c>class</c> or <c>struct</c>, the <c>namespace</c> of a namespace, the <c>using</c> of a using declaration, and the
    /// <c>ref</c>, <c>readonly</c>, or <c>scoped</c> keyword of a <c>ref</c> or <c>scoped</c> type (FMT-BREAK-066); and behind the
    /// keywords of a <c>yield</c>'s, a <c>goto</c>'s, or a directive's head (FMT-BREAK-070)
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetKeywordGapBehind(SyntaxToken previousToken)
    {
        return (previousToken.Kind(), previousToken.Parent) switch
               {
                   (
                       SyntaxKind.ReturnKeyword,
                       ReturnStatementSyntax { Expression: not null } or YieldStatementSyntax { Expression: not null }
                   ) => JoinedGap.KeywordOperand,
                   (SyntaxKind.ThrowKeyword, ThrowStatementSyntax { Expression: not null } or ThrowExpressionSyntax) => JoinedGap.KeywordOperand,
                   (
                       SyntaxKind.AwaitKeyword,
                       AwaitExpressionSyntax or CommonForEachStatementSyntax or UsingStatementSyntax or LocalDeclarationStatementSyntax
                   ) => JoinedGap.KeywordOperand,
                   (
                       SyntaxKind.NewKeyword,
                       ObjectCreationExpressionSyntax or ArrayCreationExpressionSyntax or ImplicitArrayCreationExpressionSyntax
                   ) => JoinedGap.KeywordOperand,
                   (
                       SyntaxKind.StackAllocKeyword,
                       StackAllocArrayCreationExpressionSyntax or ImplicitStackAllocArrayCreationExpressionSyntax
                   ) => JoinedGap.StackallocOperand,
                   (SyntaxKind.IsKeyword, IsPatternExpressionSyntax) => JoinedGap.IsPattern,
                   (SyntaxKind.IsKeyword, BinaryExpressionSyntax) => JoinedGap.TypeTest,
                   (SyntaxKind.AndKeyword or SyntaxKind.OrKeyword, BinaryPatternSyntax) => JoinedGap.PatternCombinator,
                   (SyntaxKind.NotKeyword, UnaryPatternSyntax) => JoinedGap.PatternCombinator,
                   (SyntaxKind.InKeyword, CommonForEachStatementSyntax) => JoinedGap.ForEachExpression,
                   (SyntaxKind.VarKeyword, VarPatternSyntax) => JoinedGap.DeclarationTypeName,
                   (SyntaxKind.DelegateKeyword, DelegateDeclarationSyntax) => JoinedGap.DeclarationHeadKeyword,
                   (SyntaxKind.EventKeyword, EventFieldDeclarationSyntax or EventDeclarationSyntax) => JoinedGap.DeclarationHeadKeyword,
                   (
                       SyntaxKind.ImplicitKeyword or SyntaxKind.ExplicitKeyword,
                       ConversionOperatorDeclarationSyntax
                   ) => JoinedGap.DeclarationHeadKeyword,
                   (
                       SyntaxKind.OperatorKeyword or SyntaxKind.CheckedKeyword,
                       OperatorDeclarationSyntax or ConversionOperatorDeclarationSyntax
                   ) => JoinedGap.DeclarationHeadKeyword,
                   (SyntaxKind.NamespaceKeyword, BaseNamespaceDeclarationSyntax) => JoinedGap.NamespaceKeyword,
                   (SyntaxKind.UsingKeyword, LocalDeclarationStatementSyntax) => JoinedGap.UsingDeclarationKeyword,
                   (SyntaxKind.RefKeyword or SyntaxKind.ReadOnlyKeyword, RefTypeSyntax) => JoinedGap.RefTypeKeyword,
                   (SyntaxKind.ScopedKeyword, ScopedTypeSyntax) => JoinedGap.RefTypeKeyword,
                   (_, BaseTypeDeclarationSyntax typeDeclaration) when IsTypeDeclarationKeyword(previousToken,
                                                                                                typeDeclaration) => JoinedGap.TypeDeclarationKeyword,
                   (SyntaxKind.YieldKeyword, YieldStatementSyntax) => JoinedGap.StatementHeadKeyword,
                   (SyntaxKind.GotoKeyword, GotoStatementSyntax gotoStatement) => gotoStatement.CaseOrDefaultKeyword.IsKind(SyntaxKind.None)
                                                                                      ? JoinedGap.GotoTarget
                                                                                      : JoinedGap.StatementHeadKeyword,
                   (SyntaxKind.CaseKeyword, GotoStatementSyntax) => JoinedGap.GotoTarget,
                   (SyntaxKind.ExternKeyword, ExternAliasDirectiveSyntax) => JoinedGap.DirectiveHeadKeyword,
                   (SyntaxKind.AliasKeyword, ExternAliasDirectiveSyntax) => JoinedGap.DirectiveName,
                   (_, UsingDirectiveSyntax usingDirective) => GetUsingDirectiveHeadGap(previousToken, usingDirective),
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap behind a keyword of a using directive's head (FMT-BREAK-070): behind its <c>global</c>, behind
    /// a <c>using</c> or a <c>static</c> that another keyword of the head follows, and behind the head's last keyword in front of
    /// the name of a using alias, the gap lies between two keywords of the head; behind the head's last keyword of a directive
    /// without an alias, it lies in front of the name the directive imports
    /// </summary>
    /// <param name="token">The token in front of the gap, whose parent is the using directive</param>
    /// <param name="usingDirective">The using directive</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/> when the token is no keyword of the directive's head</returns>
    private static JoinedGap GetUsingDirectiveHeadGap(SyntaxToken token, UsingDirectiveSyntax usingDirective)
    {
        if (token == usingDirective.GlobalKeyword)
        {
            return JoinedGap.DirectiveHeadKeyword;
        }

        if (token != usingDirective.UsingKeyword
            && token != usingDirective.StaticKeyword
            && token != usingDirective.UnsafeKeyword)
        {
            return JoinedGap.None;
        }

        var lastHeadKeyword = GetLastHeadKeyword(usingDirective);

        return token != lastHeadKeyword || usingDirective.Alias != null
                   ? JoinedGap.DirectiveHeadKeyword
                   : JoinedGap.DirectiveName;
    }

    /// <summary>
    /// Determines whether a token is the keyword of a type declaration that stands in front of its name (FMT-BREAK-066): the
    /// <c>class</c>, <c>struct</c>, <c>interface</c>, <c>record</c>, or <c>union</c> keyword of a type declaration, the
    /// <c>class</c> or <c>struct</c> keyword of a record, or the <c>enum</c> keyword of an enum. An extension block has no name
    /// behind its keyword, so its keyword is none of these
    /// </summary>
    /// <param name="token">The token in front of the gap, whose parent is the type declaration</param>
    /// <param name="typeDeclaration">The type declaration</param>
    /// <returns><see langword="true"/> if the token is such a keyword; otherwise, <see langword="false"/></returns>
    private static bool IsTypeDeclarationKeyword(SyntaxToken token, BaseTypeDeclarationSyntax typeDeclaration)
    {
        return typeDeclaration switch
               {
                   ExtensionBlockDeclarationSyntax => false,
                   RecordDeclarationSyntax record => token == record.Keyword || token == record.ClassOrStructKeyword,
                   TypeDeclarationSyntax type => token == type.Keyword,
                   EnumDeclarationSyntax enumDeclaration => token == enumDeclaration.EnumKeyword,
                   _ => false
               };
    }

    /// <summary>
    /// Determines the joined gap behind a punctuation token: a <c>;</c> of a <c>for</c> header, the <c>)</c> of a cast, the
    /// <c>=&gt;</c> of a lambda with an expression body, the <c>=</c> of an anonymous-object member or a <c>let</c> clause, the
    /// operator of a relational pattern or of a prefix unary expression, the separator of a name, the <c>..</c> of a range in
    /// front of its right operand (FMT-BREAK-071), and the <c>..</c> of a spread element or a slice pattern in front of its
    /// expression or pattern (FMT-BREAK-072)
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetPunctuationGapBehind(SyntaxToken previousToken)
    {
        return (previousToken.Kind(), previousToken.Parent) switch
               {
                   (SyntaxKind.SemicolonToken, ForStatementSyntax) => JoinedGap.ForHeader,
                   (SyntaxKind.CloseParenToken, CastExpressionSyntax) => JoinedGap.Cast,
                   (SyntaxKind.EqualsGreaterThanToken, LambdaExpressionSyntax { ExpressionBody: not null }) => JoinedGap.LambdaArrow,
                   (SyntaxKind.EqualsToken, _) => GetEqualsGap(previousToken),
                   (_, RelationalPatternSyntax relationalPattern) when previousToken
                                                                       == relationalPattern.OperatorToken => JoinedGap.RelationalPattern,
                   (_, PrefixUnaryExpressionSyntax prefixUnary) when previousToken == prefixUnary.OperatorToken => JoinedGap.PrefixOperator,
                   (SyntaxKind.DotToken or SyntaxKind.ColonColonToken, _) => GetNameSeparatorGap(previousToken),
                   (SyntaxKind.DotDotToken, RangeExpressionSyntax { RightOperand: not null }) => JoinedGap.RangeOperator,
                   (SyntaxKind.DotDotToken, SpreadElementSyntax or SlicePatternSyntax { Pattern: not null }) => JoinedGap.SpreadOrSlice,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap in front of a token, decided by the role of the token behind the gap; among them the gap in
    /// front of the designation of a recursive or list pattern (FMT-BREAK-067), whose one token is the token behind the gap,
    /// the gap in front of a range's <c>..</c> behind its left operand (FMT-BREAK-071), and the gaps in front of the <c>?</c>
    /// of a nullable type, the <c>*</c> of a pointer type, and the <c>&lt;</c> of a type argument list, each decided by the node
    /// that owns the token (FMT-BREAK-076), and the gap in front of the <c>into</c> of a query continuation (FMT-BREAK-105)
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetGapInFrontOf(SyntaxToken token)
    {
        var parent = token.Parent;

        return token.Kind() switch
               {
                   SyntaxKind.WhenKeyword => GetWhenGap(parent),
                   SyntaxKind.EqualsGreaterThanToken => GetArrowGap(parent),
                   SyntaxKind.ColonToken => parent is BaseListSyntax
                                                ? JoinedGap.BaseList
                                                : JoinedGap.None,
                   SyntaxKind.WithKeyword => parent is WithExpressionSyntax
                                                 ? JoinedGap.With
                                                 : JoinedGap.None,
                   SyntaxKind.EqualsToken => GetEqualsGap(token),
                   SyntaxKind.InKeyword => parent is CommonForEachStatementSyntax
                                               ? JoinedGap.ForEachIn
                                               : JoinedGap.None,
                   SyntaxKind.IntoKeyword => parent is QueryContinuationSyntax
                                                 ? JoinedGap.QueryContinuation
                                                 : JoinedGap.None,
                   SyntaxKind.SemicolonToken => GetSemicolonGap(token),
                   SyntaxKind.DotToken or SyntaxKind.ColonColonToken => GetNameSeparatorGap(token),
                   SyntaxKind.PlusPlusToken or SyntaxKind.MinusMinusToken => parent is PostfixUnaryExpressionSyntax
                                                                                 ? JoinedGap.PostfixOperator
                                                                                 : JoinedGap.None,
                   SyntaxKind.OpenBracketToken => GetOpenBracketGap(parent),
                   SyntaxKind.OpenParenToken => GetParameterListOpenParenGap(token),
                   SyntaxKind.DotDotToken => parent is RangeExpressionSyntax { LeftOperand: not null }
                                                 ? JoinedGap.RangeOperator
                                                 : JoinedGap.None,
                   SyntaxKind.QuestionToken or SyntaxKind.AsteriskToken or SyntaxKind.LessThanToken => GetTypePartGap(parent),
                   SyntaxKind.IdentifierToken or SyntaxKind.UnderscoreToken => GetPatternDesignationGap(token),
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap in front of a <c>when</c> keyword
    /// </summary>
    /// <param name="parent">The parent of the keyword</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetWhenGap(SyntaxNode parent)
    {
        return parent switch
               {
                   WhenClauseSyntax { Parent: SwitchExpressionArmSyntax } => JoinedGap.SwitchArmWhen,
                   CatchFilterClauseSyntax => JoinedGap.CatchFilter,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap in front of a <c>=&gt;</c>
    /// </summary>
    /// <param name="parent">The parent of the token</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetArrowGap(SyntaxNode parent)
    {
        return parent switch
               {
                   SwitchExpressionArmSyntax => JoinedGap.SwitchArmArrow,
                   LambdaExpressionSyntax => JoinedGap.LambdaParameterList,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap in front of a <c>[</c>
    /// </summary>
    /// <param name="parent">The parent of the token</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetOpenBracketGap(SyntaxNode parent)
    {
        return parent switch
               {
                   ArrayRankSpecifierSyntax => JoinedGap.ArrayRankSpecifier,
                   BracketedParameterListSyntax { Parent: IndexerDeclarationSyntax } => JoinedGap.IndexerParameterList,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap in front of a <c>?</c>, a <c>*</c>, or a <c>&lt;</c> (FMT-BREAK-076)
    /// </summary>
    /// <param name="parent">The parent of the token</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/> when the token belongs to no nullable type, pointer type, or type argument list</returns>
    private static JoinedGap GetTypePartGap(SyntaxNode parent)
    {
        return parent switch
               {
                   NullableTypeSyntax => JoinedGap.NullableType,
                   PointerTypeSyntax => JoinedGap.PointerType,
                   TypeArgumentListSyntax => JoinedGap.TypeArgumentList,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap in front of a token inside a function-pointer type, behind its <c>delegate</c> and through the
    /// <c>&lt;</c> of its parameter list, or between the brackets of an array rank specifier that holds no size (FMT-BREAK-102)
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetTypeInteriorGap(SyntaxToken token)
    {
        return token.Parent switch
               {
                   FunctionPointerTypeSyntax functionPointer when token != functionPointer.DelegateKeyword => JoinedGap.FunctionPointerType,
                   FunctionPointerCallingConventionSyntax
                   or FunctionPointerUnmanagedCallingConventionListSyntax
                   or FunctionPointerUnmanagedCallingConventionSyntax => JoinedGap.FunctionPointerType,
                   FunctionPointerParameterListSyntax parameterList when token == parameterList.LessThanToken => JoinedGap.FunctionPointerType,
                   ArrayRankSpecifierSyntax rankSpecifier when token != rankSpecifier.OpenBracketToken
                                                               && rankSpecifier.Sizes.All(static size => size.IsKind(SyntaxKind.OmittedArraySizeExpression)) => JoinedGap.ArrayBrackets,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the keyword of a using directive head that is the last one
    /// </summary>
    /// <param name="usingDirective">The using directive</param>
    /// <returns>The last keyword of the head</returns>
    private static SyntaxToken GetLastHeadKeyword(UsingDirectiveSyntax usingDirective)
    {
        if (usingDirective.UnsafeKeyword.IsKind(SyntaxKind.None) == false)
        {
            return usingDirective.UnsafeKeyword;
        }

        return usingDirective.StaticKeyword.IsKind(SyntaxKind.None) == false
                   ? usingDirective.StaticKeyword
                   : usingDirective.UsingKeyword;
    }

    /// <summary>
    /// Determines the joined gap in front of the designation of a recursive or list pattern (FMT-BREAK-067)
    /// </summary>
    /// <param name="token">The identifier or discard token</param>
    /// <returns><see cref="JoinedGap.PatternDesignation"/>, or <see cref="JoinedGap.None"/> for any other token</returns>
    private static JoinedGap GetPatternDesignationGap(SyntaxToken token)
    {
        return token.Parent is SingleVariableDesignationSyntax or DiscardDesignationSyntax
               && token.Parent.Parent is RecursivePatternSyntax or ListPatternSyntax
                   ? JoinedGap.PatternDesignation
                   : JoinedGap.None;
    }

    /// <summary>
    /// Determines the joined gap in front of the <c>(</c> of a parameter list (FMT-BREAK-011, FMT-BREAK-045): the token in front
    /// of it belongs to the list's owner — the name of a method, a constructor, a finalizer, a delegate, a local function, a type
    /// with a primary constructor, or a union, the <c>&gt;</c> of a type parameter list, an operator's token, the last token of a
    /// conversion operator's type or of a lambda's explicit return type, the <c>delegate</c> of an anonymous method, or the
    /// <c>extension</c> keyword. A parenthesized lambda without a return type starts with its parameter list, or stands behind
    /// its modifier or its attribute list, so the gap in front of its <c>(</c> is not this one
    /// </summary>
    /// <param name="openParen">The <c>(</c></param>
    /// <returns><see cref="JoinedGap.ParameterListOpenParen"/>, or <see cref="JoinedGap.None"/> for any other <c>(</c></returns>
    private static JoinedGap GetParameterListOpenParenGap(SyntaxToken openParen)
    {
        return TightTokenUtilities.OpensParameterList(openParen)
               || openParen.Parent is ParameterListSyntax { Parent: ParenthesizedLambdaExpressionSyntax { ReturnType: not null } }
                   ? JoinedGap.ParameterListOpenParen
                   : JoinedGap.None;
    }

    /// <summary>
    /// Determines the joined gap next to the separator of a name: the <c>.</c> of a qualified name, the <c>::</c> of an
    /// alias-qualified name, or the <c>.</c> that ends an explicit interface specifier (FMT-BREAK-052). The <c>.</c> of a member
    /// access or a member binding is a link of a chain, not a name's separator
    /// </summary>
    /// <param name="separator">The <c>.</c> or <c>::</c></param>
    /// <returns><see cref="JoinedGap.NameSeparator"/>, or <see cref="JoinedGap.None"/> for any other <c>.</c> or <c>::</c></returns>
    private static JoinedGap GetNameSeparatorGap(SyntaxToken separator)
    {
        return separator.Parent is QualifiedNameSyntax or AliasQualifiedNameSyntax or ExplicitInterfaceSpecifierSyntax
                   ? JoinedGap.NameSeparator
                   : JoinedGap.None;
    }

    /// <summary>
    /// Determines the joined gap in front of a <c>;</c>, the one statement of which <c>;</c> is a joined gap: the <c>;</c> that
    /// ends a statement (FMT-BREAK-051) — an expression statement, a local declaration, a <c>return</c>, <c>throw</c>,
    /// <c>break</c>, <c>continue</c>, <c>goto</c>, <c>yield</c>, or <c>do</c> statement, or a local function with an expression
    /// body or without a body —; the <c>;</c> of the expression body of a method, a constructor, a finalizer, an operator, or a
    /// conversion operator, which the conversion into a block turns into a statement's <c>;</c>; and the <c>;</c> that ends a
    /// declaration or a directive (FMT-BREAK-009) — a using directive, an extern alias directive, a file-scoped namespace's head,
    /// a field, an event field, a delegate, a property or an indexer behind its initializer or its expression body, a method, a
    /// constructor, a finalizer, an operator, or a conversion operator without a body, an accessor, and a type declared with a
    /// <c>;</c> instead of a body. An empty statement's <c>;</c> is the whole statement, the <c>;</c> of a <c>for</c> header ends
    /// no statement, and the <c>;</c> behind the closing brace of a type, an enum, or a namespace ends no declaration of its own
    /// (FMT-STRUCT-031), so none of them is one of these gaps
    /// </summary>
    /// <param name="semicolon">The <c>;</c></param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetSemicolonGap(SyntaxToken semicolon)
    {
        return semicolon.Parent switch
               {
                   ExpressionStatementSyntax
                   or LocalDeclarationStatementSyntax
                   or ReturnStatementSyntax
                   or ThrowStatementSyntax
                   or BreakStatementSyntax
                   or ContinueStatementSyntax
                   or GotoStatementSyntax
                   or YieldStatementSyntax
                   or DoStatementSyntax
                   or LocalFunctionStatementSyntax { Body: null } => JoinedGap.StatementSemicolon,
                   BaseMethodDeclarationSyntax { ExpressionBody: not null } => JoinedGap.ExpressionBodySemicolon,
                   UsingDirectiveSyntax
                   or ExternAliasDirectiveSyntax
                   or FileScopedNamespaceDeclarationSyntax
                   or BaseFieldDeclarationSyntax
                   or DelegateDeclarationSyntax
                   or PropertyDeclarationSyntax
                   or IndexerDeclarationSyntax
                   or BaseMethodDeclarationSyntax
                   or AccessorDeclarationSyntax => JoinedGap.DeclarationSemicolon,
                   TypeDeclarationSyntax typeDeclaration when typeDeclaration.OpenBraceToken.IsKind(SyntaxKind.None) => JoinedGap.DeclarationSemicolon,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines whether a token is a keyword of the innermost query clause that holds it and another token (FMT-BREAK-048).
    /// A keyword counts by the clause it belongs to in the syntax tree, not by its token kind: the <c>into</c> of a
    /// <c>join</c> clause and the <c>ascending</c> or <c>descending</c> of an ordering are keywords of the <c>join</c> or
    /// <c>orderby</c> clause that holds them, and a query continuation is a clause whose only keyword is its <c>into</c>. A
    /// keyword stands directly in its clause, so no clause nested inside the keyword's clause holds the keyword, and the
    /// keyword's clause is the innermost one that holds both tokens exactly when it holds the other token
    /// </summary>
    /// <param name="keyword">The token that may be a keyword</param>
    /// <param name="otherToken">The other token of the gap</param>
    /// <returns><see langword="true"/> if the token is a keyword of the innermost query clause that holds both; otherwise, <see langword="false"/></returns>
    private static bool IsQueryKeywordOfClauseHolding(SyntaxToken keyword, SyntaxToken otherToken)
    {
        var clause = GetQueryClauseOfKeyword(keyword);

        return clause != null
               && clause.Span.Contains(otherToken.Span);
    }

    /// <summary>
    /// Gets the query clause a token is a keyword of (FMT-BREAK-048): the <c>into</c> of a <c>join</c> clause belongs to the
    /// <c>join</c> clause, and the <c>ascending</c> or <c>descending</c> of an ordering to the <c>orderby</c> clause
    /// </summary>
    /// <param name="keyword">The token that may be a keyword</param>
    /// <returns>The clause, or <see langword="null"/> when the token is no keyword of a query clause</returns>
    private static SyntaxNode GetQueryClauseOfKeyword(SyntaxToken keyword)
    {
        return keyword.Parent switch
               {
                   FromClauseSyntax fromClause when keyword == fromClause.FromKeyword || keyword == fromClause.InKeyword => fromClause,
                   JoinClauseSyntax joinClause when keyword == joinClause.JoinKeyword
                                                    || keyword == joinClause.InKeyword
                                                    || keyword == joinClause.OnKeyword
                                                    || keyword == joinClause.EqualsKeyword => joinClause,
                   JoinIntoClauseSyntax { Parent: JoinClauseSyntax joinClause } joinInto when keyword == joinInto.IntoKeyword => joinClause,
                   LetClauseSyntax letClause when keyword == letClause.LetKeyword => letClause,
                   WhereClauseSyntax whereClause when keyword == whereClause.WhereKeyword => whereClause,
                   OrderByClauseSyntax orderByClause when keyword == orderByClause.OrderByKeyword => orderByClause,
                   OrderingSyntax { Parent: OrderByClauseSyntax orderByClause } ordering when keyword
                                                                                              == ordering.AscendingOrDescendingKeyword => orderByClause,
                   SelectClauseSyntax selectClause when keyword == selectClause.SelectKeyword => selectClause,
                   GroupClauseSyntax groupClause when keyword == groupClause.GroupKeyword || keyword == groupClause.ByKeyword => groupClause,
                   QueryContinuationSyntax continuation when keyword == continuation.IntoKeyword => continuation,
                   _ => null
               };
    }

    /// <summary>
    /// Determines the joined gap next to the <c>=</c> of an anonymous-object member declarator or of a <c>let</c> clause
    /// </summary>
    /// <param name="equalsToken">The <c>=</c></param>
    /// <returns>The gap, or <see cref="JoinedGap.None"/> for any other <c>=</c></returns>
    private static JoinedGap GetEqualsGap(SyntaxToken equalsToken)
    {
        return equalsToken.Parent switch
               {
                   NameEqualsSyntax { Parent: AnonymousObjectMemberDeclaratorSyntax } => JoinedGap.AnonymousMemberEquals,
                   LetClauseSyntax => JoinedGap.LetClauseEquals,
                   _ => JoinedGap.None
               };
    }

    /// <summary>
    /// Determines the joined gap behind a modifier
    /// </summary>
    /// <param name="token">The token in front of the gap</param>
    /// <returns><see cref="JoinedGap.ParameterModifier"/> for a modifier of a parameter or a function-pointer parameter, <see cref="JoinedGap.Modifier"/> for every other modifier, or <see cref="JoinedGap.None"/></returns>
    private static JoinedGap GetModifierGap(SyntaxToken token)
    {
        if (IsModifier(token) == false)
        {
            return JoinedGap.None;
        }

        return token.Parent is BaseParameterSyntax
                   ? JoinedGap.ParameterModifier
                   : JoinedGap.Modifier;
    }

    #endregion // Methods
}