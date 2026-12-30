namespace Reihitsu.Formatter.Pipeline.Core.Enumerations;

/// <summary>
/// The gaps between two tokens that the line-break phase joins onto one line (FMT-BREAK-009, FMT-BREAK-016, FMT-BREAK-017,
/// FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-066, FMT-BREAK-067, FMT-BREAK-070 to
/// FMT-BREAK-072, FMT-BREAK-076, FMT-BREAK-102, FMT-BREAK-105), and the gaps in front of the opening delimiter of a parameter list that the line-break phase joins onto the
/// declaration's line (FMT-BREAK-011, FMT-BREAK-045). The precheck refuses each of them when it holds a comment, a directive,
/// or disabled text (FMT-UNSUP-017) — in front of a statement's, a declaration's, or a directive's <c>;</c> and of the <c>;</c>
/// of an expression body only a comment —, except the gaps inside a <c>ref</c> or <c>scoped</c> type, which it refuses wherever
/// the type stands (FMT-UNSUP-024), the gap in front of a query continuation's <c>into</c> (FMT-BREAK-105), which it refuses
/// nowhere, and the gaps inside a function-pointer type and between the brackets of an array rank
/// specifier (FMT-BREAK-102), whose refusal <see cref="Precheck.PrecheckPhase.GetJoinedGapReason(JoinedGap)"/> states
/// </summary>
internal enum JoinedGap
{
    /// <summary>
    /// No such gap
    /// </summary>
    None,

    /// <summary>
    /// Between <c>return</c>, <c>yield return</c>, <c>throw</c>, <c>await</c>, or <c>new</c> and what follows it
    /// </summary>
    KeywordOperand,

    /// <summary>
    /// Between <c>stackalloc</c> and what follows it: the element type, or the <c>[</c> of <c>stackalloc []</c>
    /// </summary>
    StackallocOperand,

    /// <summary>
    /// Between the <c>is</c> of a pattern match and its pattern
    /// </summary>
    IsPattern,

    /// <summary>
    /// Between the <c>is</c> of a type test and its type; joined by FMT-BREAK-041, refused by FMT-UNSUP-011
    /// </summary>
    TypeTest,

    /// <summary>
    /// Between <c>and</c>, <c>or</c>, or <c>not</c> and its pattern
    /// </summary>
    PatternCombinator,

    /// <summary>
    /// In front of the <c>when</c> of a switch-expression arm
    /// </summary>
    SwitchArmWhen,

    /// <summary>
    /// In front of the <c>=&gt;</c> of a switch-expression arm
    /// </summary>
    SwitchArmArrow,

    /// <summary>
    /// In front of the <c>:</c> of a base list
    /// </summary>
    BaseList,

    /// <summary>
    /// Behind a modifier of a declaration that is no parameter
    /// </summary>
    Modifier,

    /// <summary>
    /// Behind a modifier of a parameter or of a function-pointer parameter; joined by FMT-BREAK-015
    /// </summary>
    ParameterModifier,

    /// <summary>
    /// In front of the <c>when</c> of a catch filter clause
    /// </summary>
    CatchFilter,

    /// <summary>
    /// Behind a <c>;</c> of a <c>for</c> statement's header
    /// </summary>
    ForHeader,

    /// <summary>
    /// Behind the <c>in</c> of a <c>foreach</c> statement
    /// </summary>
    ForEachExpression,

    /// <summary>
    /// In front of the <c>in</c> of a <c>foreach</c> statement
    /// </summary>
    ForEachIn,

    /// <summary>
    /// Between a cast and its operand
    /// </summary>
    Cast,

    /// <summary>
    /// Behind the <c>=&gt;</c> of a lambda with an expression body
    /// </summary>
    LambdaArrow,

    /// <summary>
    /// In front of the <c>=&gt;</c> of a lambda, behind the last token of its parameter list, whatever the lambda's body
    /// </summary>
    LambdaParameterList,

    /// <summary>
    /// In front of <c>with</c>
    /// </summary>
    With,

    /// <summary>
    /// In front of or behind the <c>=</c> of an anonymous-object member declarator; joined by FMT-BREAK-016
    /// </summary>
    AnonymousMemberEquals,

    /// <summary>
    /// In front of or behind the <c>=</c> of a <c>let</c> clause; joined by FMT-BREAK-016
    /// </summary>
    LetClauseEquals,

    /// <summary>
    /// Next to a keyword of the innermost query clause that holds both tokens; joined by FMT-BREAK-048
    /// </summary>
    QueryKeyword,

    /// <summary>
    /// In front of the <c>into</c> that starts a query continuation; joined by FMT-BREAK-105, apart from an interpolated string
    /// (FMT-BREAK-106)
    /// </summary>
    QueryContinuation,

    /// <summary>
    /// Between the operator of a relational pattern and its value; joined by FMT-BREAK-049
    /// </summary>
    RelationalPattern,

    /// <summary>
    /// Between the operator of a prefix unary expression and its operand; joined by FMT-BREAK-050
    /// </summary>
    PrefixOperator,

    /// <summary>
    /// In front of the <c>;</c> that ends a statement, an empty statement excepted; joined by FMT-BREAK-051, which refuses
    /// the join across a directive or disabled text, and refused by FMT-UNSUP-017 for a comment only
    /// </summary>
    StatementSemicolon,

    /// <summary>
    /// In front of the <c>;</c> of the expression body of a method, a constructor, a finalizer, an operator, or a conversion
    /// operator, which the conversion into a block turns into a statement's <c>;</c>; refused by FMT-UNSUP-017 for a comment
    /// only, and joined by FMT-BREAK-009 where the formatter keeps the expression body, which refuses the join across a
    /// directive or disabled text
    /// </summary>
    ExpressionBodySemicolon,

    /// <summary>
    /// In front of the <c>;</c> that ends a declaration or a directive and is no statement's: of a using directive, an extern
    /// alias directive, a file-scoped namespace's head, a field, an event field, a delegate, a property behind its initializer
    /// or its expression body, an indexer's expression body, a method, a constructor, a finalizer, an operator, or a conversion
    /// operator without a body, an accessor without a body or with an expression body, and a type declared with a <c>;</c>;
    /// joined by FMT-BREAK-009, which refuses the join across a directive or disabled text, and refused by FMT-UNSUP-017 for a
    /// comment only (FMT-UNSUP-004 refuses it first in a field and an event field)
    /// </summary>
    DeclarationSemicolon,

    /// <summary>
    /// Between the <c>yield</c> of a <c>yield return</c> or <c>yield break</c> statement and its second keyword, and between the
    /// <c>goto</c> of a <c>goto case</c> or <c>goto default</c> statement and its second keyword (FMT-BREAK-070)
    /// </summary>
    StatementHeadKeyword,

    /// <summary>
    /// In front of the label of a <c>goto</c> statement or the value of a <c>goto case</c> statement (FMT-BREAK-070)
    /// </summary>
    GotoTarget,

    /// <summary>
    /// Between the keywords of an extern alias directive's or a using directive's head — <c>extern alias</c>, <c>global using</c>, <c>using static</c>, <c>using unsafe</c> — and in front of the name of a
    /// using alias (FMT-BREAK-070)
    /// </summary>
    DirectiveHeadKeyword,

    /// <summary>
    /// In front of the name of an extern alias directive, and in front of the name a using directive without an alias imports
    /// (FMT-BREAK-070)
    /// </summary>
    DirectiveName,

    /// <summary>
    /// On either side of the <c>..</c> of a range expression (FMT-BREAK-071)
    /// </summary>
    RangeOperator,

    /// <summary>
    /// Behind the <c>..</c> of a spread element or a slice pattern, in front of its expression or its pattern (FMT-BREAK-072)
    /// </summary>
    SpreadOrSlice,

    /// <summary>
    /// On either side of the <c>.</c> of a qualified name, the <c>::</c> of an alias-qualified name, or the <c>.</c> that ends
    /// an explicit interface specifier; joined by FMT-BREAK-052
    /// </summary>
    NameSeparator,

    /// <summary>
    /// In front of a postfix <c>++</c> or <c>--</c>; joined by FMT-BREAK-053
    /// </summary>
    PostfixOperator,

    /// <summary>
    /// In front of the <c>[</c> of an array rank specifier; joined by FMT-BREAK-054
    /// </summary>
    ArrayRankSpecifier,

    /// <summary>
    /// In front of the <c>?</c> of a nullable type; joined by FMT-BREAK-076
    /// </summary>
    NullableType,

    /// <summary>
    /// In front of the <c>*</c> of a pointer type; joined by FMT-BREAK-076
    /// </summary>
    PointerType,

    /// <summary>
    /// In front of the <c>&lt;</c> of a type argument list, whether its type arguments are written or omitted; joined by
    /// FMT-BREAK-076
    /// </summary>
    TypeArgumentList,

    /// <summary>
    /// Inside a function-pointer type, from its <c>delegate</c> through the <c>&lt;</c> of its parameter list, the brackets of its
    /// calling conventions included; joined by FMT-BREAK-102
    /// </summary>
    FunctionPointerType,

    /// <summary>
    /// Between the <c>[</c> and the <c>]</c> of an array rank specifier that holds no size; joined by FMT-BREAK-102
    /// </summary>
    ArrayBrackets,

    /// <summary>
    /// Between the last token of a declaration's type, or the <c>var</c> of a <c>var</c> pattern, and the token behind it that
    /// starts what the declaration declares; joined by FMT-BREAK-056
    /// </summary>
    DeclarationTypeName,

    /// <summary>
    /// Behind the <c>delegate</c>, <c>event</c>, <c>implicit</c>, <c>explicit</c>, <c>operator</c>, or <c>checked</c> keyword of
    /// a declaration head; joined by FMT-BREAK-057
    /// </summary>
    DeclarationHeadKeyword,

    /// <summary>
    /// Behind the <c>class</c>, <c>struct</c>, <c>interface</c>, <c>enum</c>, <c>record</c>, or <c>union</c> keyword of a type
    /// declaration, and behind the <c>class</c> or <c>struct</c> keyword of a record; joined by FMT-BREAK-066
    /// </summary>
    TypeDeclarationKeyword,

    /// <summary>
    /// Behind the <c>namespace</c> keyword of a namespace or a file-scoped namespace declaration; joined by FMT-BREAK-066
    /// </summary>
    NamespaceKeyword,

    /// <summary>
    /// Behind the <c>using</c> keyword of a using declaration; joined by FMT-BREAK-066. A comment there is refused with the
    /// reason of a comment inside a variable declaration (FMT-UNSUP-004), which is listed in front of FMT-UNSUP-017
    /// </summary>
    UsingDeclarationKeyword,

    /// <summary>
    /// Behind the <c>ref</c> or <c>readonly</c> keyword of a <c>ref</c> type, or behind the <c>scoped</c> keyword of a
    /// <c>scoped</c> type; joined by FMT-BREAK-066 and refused by FMT-UNSUP-024, not by FMT-UNSUP-017, wherever the
    /// type stands
    /// </summary>
    RefTypeKeyword,

    /// <summary>
    /// Between the last token of a recursive pattern or of a list pattern and the first token of its designation; joined by
    /// FMT-BREAK-067
    /// </summary>
    PatternDesignation,

    /// <summary>
    /// Between an indexer's <c>this</c> and the <c>[</c> of its parameter list; joined by FMT-BREAK-011 in the line-break
    /// phase's parameter-list layout, not by <c>ContinuationJoinRewriter</c>
    /// </summary>
    IndexerParameterList,

    /// <summary>
    /// In front of the <c>(</c> of a parameter list, behind the token of the list's owner in front of it: of a method, a
    /// constructor, a finalizer, an operator, a conversion operator, a delegate, a local function, an anonymous method, a type
    /// with a primary constructor, a union, an extension block, or a parenthesized lambda with an explicit return type; joined
    /// by FMT-BREAK-011 and FMT-BREAK-045 in the line-break phase's parameter-list layout, not by <c>ContinuationJoinRewriter</c>
    /// </summary>
    ParameterListOpenParen
}