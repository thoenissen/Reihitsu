# Failure classes

Known ways a change in this repository goes wrong. The skeptic names the classes that can reach a change, the test implementer covers them, and the auditor checks every one. IDs are immutable; a class that no longer applies is marked retired, not removed. A new class is added only by a pull request that names the failure it prevents, and its **Origin** says where it was learned; it never cites a run note, which is temporary ([`notes/README.md`](notes/README.md)). Where the members of a class are known, a [matrix](#class-matrices) lists them: the skeptic and the auditor enumerate a defect's class from it and report all failing members together ([`findings.md`](findings.md#architecture-findings)).

**Origin** says where the class was learned: *RC reviews* — the 1.0-RC review rounds, which traced nearly every critical finding to the trivia, semantics, convergence, idempotency, parity, and closure classes; *audits* — findings of the former preflight audit and Behavior Contract gate, and of the audits of squad runs; *reproduction* — the former reproduction gate; *precheck* — the change that introduced the formatter's Unsupported outcome ([`unsupported-precheck.md`](../sdd/changes/2026-11/unsupported-precheck.md)).

## Guards and predicates

| ID | Failure class | Origin |
|---|---|---|
| FC-001 | A guard narrowed to fix one symptom inspects a smaller span than the decision it protects; the region it no longer covers still decides something wider | audits |
| FC-002 | A qualifier of the requirement ("terminal", "direct", "inside", "trailing") never became an explicit condition of the predicate | audits |
| FC-003 | A changed condition is tested on one side of its boundary only — "no trivia" and "trivia on one line" are two tests | audits |
| FC-015 | A policy has more than one owner: a private copy next to the shared helper (usually in `Reihitsu.Core`) drifts from it | RC reviews |
| FC-016 | A fix closes the reported instance while sibling shapes or other private copies keep the same hazard | RC reviews |
| FC-044 | A guard models a result that the compiler, the Renamer, or another build configuration computes — which members a rename rebinds or which interface member it implements, which elements a documentation expansion binds, which code an `#if` group excludes, which column a later phase writes — so every audit finds the next input the model misses; reading the computed result or refusing the class by a cheap check on its cause ends it (`findings.md`, *Architecture findings*) | audits |

## Trivia and directives

| ID | Failure class | Origin |
|---|---|---|
| FC-004 | An edit that joins lines, collapses a gap, or moves, reorders, or deletes tokens or members drops or relocates a comment, doc comment, directive, or disabled text in that gap, instead of keeping it or refusing | RC reviews |
| FC-005 | A guard that covers comments is taken to cover directives too | RC reviews |
| FC-019 | A rule touching token gaps or line joins is tested without a comment and without a directive in the gap | RC reviews |
| FC-020 | `#if`/`#else`/`#elif`/`#endif`, `#pragma`, `#region` in a gap the edit touches — between modifiers, parameters, members, accessors, attribute lists, base-list entries — including fully inactive `#if false` blocks | RC reviews |
| FC-021 | An end-of-line comment on a line being joined, a comment between modifiers, a comment on the header line of a rewritten construct, a `/* */` ending mid-line, a comment before the opening or the closing delimiter | RC reviews |

## Rewrites and semantics

| ID | Failure class | Origin |
|---|---|---|
| FC-006 | A rewrite does not compile or changes meaning: target-typed expressions (`FormattableString`, overload selection), user-defined operators, literal contents, language-version gates, `partial` types, explicit interface implementations, `file` types, modifier order | RC reviews |
| FC-022 | Raw and interpolated raw string literals, verbatim strings, or comment-looking text inside a literal | RC reviews |
| FC-023 | Verbatim identifiers (`@class`), digit-only, `_`, or Unicode identifiers | RC reviews |
| FC-024 | `partial` types and members, explicit interface implementations, `file` types, static interface members | RC reviews |
| FC-025 | One of the seven expression-bodied member kinds (method, property, indexer, constructor, finalizer, operator, local function), with or without `async`, `Task<T>`, `ValueTask<T>` | RC reviews |
| FC-026 | Several identical tokens on one line, so a token is re-resolved to the wrong one after an earlier edit; nested and `else if` chains for brace edits | RC reviews |
| FC-027 | Only the single-line form, a plain sibling, or one nesting level was considered: the multi-line form, a complex sibling (lambda, query, nested initializer), nested syntax of the same kind, or another enclosing scope (statement, equals-value clause, arrow expression, argument, attribute, initializer) behaves differently | audits |
| FC-028 | Detached-node formatting (`FormatNode`) and document-scoped formatting (`FormatNodeInDocumentAsync`) disagree | audits |
| FC-029 | Paired key/value layout is tested on some of its four combinations of single-line and multi-line key and value | audits |
| FC-036 | A rename is treated as behavior-preserving, although it reaches `nameof`, reflection, serialization, source generators, public API, and named arguments | audits |
| FC-045 | A rule reads an expression's converted type where its own type decides, or the reverse, and is tested only where the two agree or at one of the inputs where they differ; the matrix [*Converted type and declared type*](#converted-type-and-declared-type) states where they differ | audits |

## Code fixes

| ID | Failure class | Origin |
|---|---|---|
| FC-007 | A code fix needs more than one pass to silence its own diagnostic, or raises another RH diagnostic in the edited span | RC reviews |
| FC-008 | Fix All misbehaves on overlapping spans or on positions that went stale after the first application | RC reviews |
| FC-009 | A registered code action cannot change the document, yet is offered | RC reviews |
| FC-018 | A naming fix renames the declaration without retargeting its references through the Renamer | RC reviews |
| FC-030 | A code fix formats more than the node it fixes, dragging unrelated edits and inherited formatter defects into the fix | RC reviews |

## Formatter stability

| ID | Failure class | Origin |
|---|---|---|
| FC-010 | A phase run on its own output is not a no-op, often only on CRLF input | RC reviews |
| FC-011 | A loop-until-stable has no decreasing measure, or a guard that refuses an edit still reports "changed" upstream — a hang | RC reviews |
| FC-012 | Two neighboring phases undo each other (insert ↔ collapse) | RC reviews |
| FC-013 | Analyzer and formatter disagree: formatter output is flagged by a rule that [SHARED-DIAG-010](../sdd/specs/shared/diagnostics.md) (P31) covers — a layout rule whose code fix lays code out as the formatter does. An order or content rule may report what the formatter keeps, and analyzer-clean code that the formatter changes is not this class where [P11](../sdd/README.md#the-formatter-may-do-more-than-the-analyzers-p11) calls the rewrite intended | RC reviews |
| FC-014 | A new rule's concern is of a kind the formatter judges — layout, or an order or a syntax form that a formatter phase rewrites, such as using order, expression bodies, trailing commas, braces of empty types, or field splitting — but no formatter phase owns it for the rule's construct, leaving permanent diagnostics for CLI users. Order or content that the formatter does not judge, such as the order of members or the content of comments, is not this class: the formatter keeps it without judging it, so [SHARED-DIAG-010](../sdd/specs/shared/diagnostics.md) lets a rule about it report what the formatter keeps | RC reviews |

## Unsupported shapes

These classes reach a change that declares a shape unsupported, or changes the precheck's check of one ([`unsupported-syntax.md`](../sdd/specs/formatter/unsupported-syntax.md)).

| ID | Failure class | Origin |
|---|---|---|
| FC-038 | A phase produces a declared shape — for example, a split, join, move, or relocation carries a comment into the span the shape covers — so the formatter refuses its own output on the next pass (FMT-UNSUP-005) | precheck |
| FC-039 | The check stops descending at the outer match or excepted region, so a nested occurrence — a declaration inside an initializer value or a lambda body — is missed, or the outer node's exception leaks inward to it; the precheck's case of FC-027 | precheck |
| FC-040 | Retired: the outcome depends on whether the documentation mode parses `///` and `/** */` comments, so the CLI and a code fix answer differently for the same text. No known caller passes the formatter a tree in the mode `None` ([*Supported inputs*](../sdd/policy.md#supported-inputs)), so the documentation mode makes no difference between them; other parse options, such as preprocessor symbols, still can | precheck |
| FC-041 | The check is not local to its input: it reads text outside a node-level input, so a target that holds only part of the shape is refused, or the same node, as the precheck's input, gets a different answer as a target than as a detached node or a document root (FMT-UNSUP-003); the precheck's case of FC-028 | precheck |
| FC-042 | A guard that only serves a declared shape survives in a phase, a code fix, or a spec clause, so the shape is handled twice and the guard drifts from the precheck; the precheck's case of FC-015 | precheck |
| FC-043 | A code fix asks `FindUnsupportedSyntax` about another node than the formatter receives from it — the target instead of the context, or the replaced code instead of the node it builds — so it is offered and then changes nothing, or is withheld where the formatter would format (SHARED-FIX-010); the precheck's case of FC-009 | precheck |

## Cost

| ID | Failure class | Origin |
|---|---|---|
| FC-046 | A rule, a code fix, or a helper on the analyzer path walks or compares nodes at a cost that grows quadratically or worse with its input, or faster than the code it replaces, or recurses once per nesting level — in its own code or in a recursive Roslyn API it calls per node, such as `ReplaceNodes` — so a long list or a deep nesting makes it time out or exhaust the stack; a time-bounded test that guards it passes because its input is too small to exceed the bound, or because parsing dominates the measured time | audits |

## Tests and evidence

| ID | Failure class | Origin |
|---|---|---|
| FC-017 | An assertion is weaker than the guarantee: balanced token counts for exact output, one pass for convergence, LF only for line-ending stability, a single formatter pass for idempotency | audits |
| FC-031 | A changed method keeps an XML summary or inline comment that describes its previous behavior — the most common last finding once everything else is right | audits |
| FC-032 | A project result gathered before a compiled change is taken as still valid; a formatter change can flip analyzer results because the code fixes delegate to the formatter | audits |
| FC-033 | A reproduction stays green because the harness normalized the scenario away — line endings, surface, code-fix path, or the trivia the example omitted | reproduction |
| FC-034 | A regression test reproduces a simplified cousin of the reported shape instead of the shape itself | RC reviews |
| FC-035 | Expected test values were taken from a patched copy of the code, so the test cannot falsify the implementation that produced them | audits |
| FC-037 | A comment-only change is "proven" by a line-based `grep`, which cannot tell a comment from a directive or from comment-looking text inside a literal; only `scripts/verify-text-only.sh` proves it | audits |

## Class matrices

A matrix spans the neighboring shapes of a known class along its axes; every combination of one member per axis is a cell. A defect found in one cell is checked in every cell, and every failing cell is reported in the same finding. A cell holds when, under LF and under CRLF alike, the output meets the requirement the decision serves and a second application — a second formatting pass, a second code-fix iteration — leaves it unchanged. Stability alone does not show it: a cell can be stable and wrong. Each matrix names the requirement its cells are checked against. Each matrix names the components that share the decision, because a class whose members fail between two components can be an architecture finding; whether it is one of the run is decided by [`findings.md`](findings.md#architecture-findings), *Architecture findings*.

### Matrices for every change

The matrices below are not learned from one defect: each spans an axis that audits of squad runs kept finding one member at a time, after the skeptic had enumerated the class only partly. Each one states the change it applies to. When that holds, the skeptic lists every cell as a candidate input under `Breaking inputs` (question 5 of [`roles/skeptic.md`](roles/skeptic.md)), the test implementer covers every cell that no existing test pins ([`coverage-first.md`](coverage-first.md)), and the auditor checks every cell. A cell is checked against the requirements of the change under the rule of [Class matrices](#class-matrices), and where the change is a code fix, also against SHARED-FIX-003: no comment, directive, disabled text, or literal is dropped, reordered, or relocated, or the fix is withheld for the input.

**A class that comes back is decided in `findings.md`.** A class whose next cell turns up in the same run, in a cell an earlier enumeration did not name, is decided under *Refuse the class first* and *A repeated class* in [`findings.md`](findings.md#architecture-findings); this catalog states no trigger of its own.

#### Both sides of a removed token

Classes: FC-003, FC-004, FC-021. Applies when a code fix or a formatter phase removes or replaces a token — a brace, a parenthesis, a comma, a semicolon, a keyword, a modifier, a `this.` qualifier, an operator. The components are the rewrite and every phase or helper that later lays out the gap it leaves.

| Axis | Members |
|---|---|
| Side | the leading trivia of the removed token; its trailing trivia; the trailing trivia of the token in front of it; the leading trivia of the token behind it |
| Trivia | every member of [Trivia in a gap](#trivia-in-a-gap) |
| Line | the trivia on the line of the removed token; on a line of its own |

#### Trivia in a gap

Classes: FC-004, FC-005, FC-019, FC-020, FC-021. Applies to every gap a change joins, collapses, splits, or moves tokens across, and to every gap a guard of the change inspects. The components are the edit and the guard that decides whether the edit is safe.

| Axis | Members |
|---|---|
| Trivia | none; a `/* */` comment; a `/** */` comment; a directive — an `#if` with its `#endif`, which also holds disabled text when its condition is false, and a `#pragma` |
| Line | on one line with the tokens around it; on a line of its own; an end-of-line `//` comment on a line the change joins (FC-021) |

#### Parents of the handled node

Classes: FC-016, FC-027. Applies when a rule or a code fix handles a Roslyn node type. The components are the analyzer, the code fix, and the formatter phase that lays the node out.

| Axis | Members |
|---|---|
| Parent | every kind of node that can hold the handled node, taken from the dispatch code and the Roslyn syntax type hierarchy, never from the issue's examples — for an expression, among others: an expression statement, an equals-value clause, an arrow expression clause, an argument, an attribute argument, an initializer, a lambda body, an interpolation, a `return` and a `yield return` |
| Nesting | the node at the top of its parent; the node nested inside another node of its own kind |
| Form | on one line; spanning several lines |

#### Documentation-comment ownership

Classes: FC-004, FC-021. Applies when a change moves, removes, splits, merges, or rewrites a declaration, its first token, its modifiers, or its attribute lists. The decision is which token owns the documentation comment, and so which member it documents. The components are the rewrite, `DocumentationCommentFormattingPhase`, and any helper that builds the declaration's leading trivia.

| Axis | Members |
|---|---|
| Comment | a `///` comment; a `/** */` comment |
| Position | in front of the declaration's first attribute list; between two attribute lists; between the attribute lists and the first modifier; between two modifiers; in front of a declaration without attributes and modifiers |

A cell holds when the comment documents the same member after the change as before it, or the change is refused for the input.

#### Tokens that touch once elastic trivia is removed

Classes: FC-006. Applies when a code fix builds a node with `SyntaxFactory` and its elastic trivia is replaced or removed before the result is written — by `ReihitsuFormatter`, or by trivia the fix sets itself. The decision is the separator between two built tokens. The components are the fix that builds the node and the formatter phase that writes its spaces.

| Axis | Members |
|---|---|
| Pair | two words — a keyword or an identifier next to a keyword or an identifier (`return x`, `new T`, `static void`, `is not`, `await x`); a word next to a numeric literal (`case 0`); two operators that combine into another token (`- -x`, `+ +x`, `a - -b`, `& &`) |
| Built side | both tokens built by the fix; one built and one from the source |

A cell holds when the result compiles and holds the same tokens as the node the fix built.

#### Picking the last element

Classes: FC-003, FC-026. Applies when a rule or a code fix picks one element of a list by its position — the last statement of a block, the last member, argument, using directive, switch section, or attribute, or the first one.

| Axis | Members |
|---|---|
| Elements | one; two; three or more, so that first, middle, and last are three different elements |
| Picked element | the one the rule picks; the same element written twice in the list (FC-026) |

Every fixture of such a rule except the one- and two-element boundary cells has at least three elements, so the middle element can never be mistaken for the picked one; one and two elements are the boundaries next to it.

#### Converted type and declared type

Classes: FC-003, FC-045. Applies when a rule or a code fix changes whether it reads an expression's converted type or the expression's own type. The decision is which type the rule reports or the fix rewrites on. The components are the analyzer and the code fix that read the type.

| Axis | Members |
|---|---|
| Own type | `object`; `dynamic`; another type; none — such as the `null` literal, or a lambda without a natural type |
| Converted type | `object`; `dynamic`; another type, different from the own type, such as `int` converted to `long` |

The two types differ wherever the converted type is not the same type as the own type — also at an identity conversion between unequal types, such as `object` converted to `dynamic` or a tuple converted to a tuple type whose element names differ — and wherever the expression has no type of its own. Every cell where they differ is required; a cell that no compiling input reaches, such as `object` converted implicitly to another type, is left out. One further cell, where the converted type is the same type as the own type, is the boundary (FC-003). A cell holds when the rule reports, and the fix rewrites, as the requirement states for the type it names.

#### Cost on the analyzer path

Classes: FC-046. Applies when a change adds or changes, in a rule, a code fix, or a helper on the analyzer path, a walk over nodes, a recursion, a comparison of node pairs, or a call of a recursive Roslyn API per node. The components are the analyzer or the code fix, every helper it calls per node, and every recursive Roslyn API among them.

| Axis | Members |
|---|---|
| Size axis | list length; expression nesting depth; the nesting depth of parentheses, brackets, and braces; the depth of every recursive Roslyn API the change calls per node, such as `ReplaceNodes` |
| Size | a small input; the deep end of the axis |

The deep end is deep enough that a quadratic path or a recursion per nesting level shows, and shallow enough that the parser reads it without reporting CS8078 ("An expression is too long or complex to compile"), so the fixture fails in the rule and not in the parser. A cell holds when the deep end finishes without exhausting the stack and in a time that grows along the axis no faster than in the code the change replaces, where there is such code, and never quadratically or worse. A time-bounded test is sized so the regression it guards exceeds the bound by a wide margin, also on a loaded or instrumented machine, and so the parser does not dominate the measured time.

#### What stands in front of an anchor token

Classes: FC-013, FC-015. Applies when an analyzer and the formatter both compute a column from one token, such as the `where` of RH5110. The decision is the column of the token, and of every line aligned to it. The components are the analyzer, the formatter phase that writes the column, and any helper either of them measures it with.

| Axis | Members |
|---|---|
| In front of the token on its line | nothing, so the token starts the line; every token and every trivia that can stand there, taken from the grammar of the construct, never from the issue's examples — among others, the closing token of the construct before it and a `/* */` comment |
| Line | the token on the line its construct starts on; on a line of its own |

A cell holds when the formatter's output is analyzer-clean, and the formatter keeps the token's column in analyzer-clean code unless [P11](../sdd/README.md#the-formatter-may-do-more-than-the-analyzers-p11) calls the rewrite intended (FC-013).

#### A directive in the span an ordering fix moves

Classes: FC-004, FC-020. Applies when a change touches what an ordering fix moves or when it refuses a move — the moved or the crossed span (SHARED-ORDER-003), the trivia that travels, or `OrderingMoveSafety`. The decision is whether the move is offered, and what moves with the declaration. The components are the ordering fix and `OrderingMoveSafety`. The matrix covers the fixes that move one declaration in front of an earlier sibling, as the scope statement of [`ordering-move-safety.md`](../sdd/specs/shared/ordering-move-safety.md) names them; their directive guards are that spec's. A fix that reorders larger units states its directive refusals in its own spec and takes its cells from there, also when a change touches only `OrderingMoveSafety` — RH7309, which reorders region blocks, from RH7309-005.

| Axis | Members |
|---|---|
| Fix | a member reordering fix; an accessor reordering fix — as that scope statement names them |
| Directive | `#region` with its `#endregion`; `#if` with its `#endif`, and with an `#elif` or an `#else` between them; a `#pragma warning` pair; a `#nullable` pair; a directive without a partner — a lone `#pragma warning` or `#nullable`, `#line`, `#error`, `#warning` |
| Place | the moved span; the crossed span; for a member fix that reorders instance fields, each place outside both spans that SHARED-ORDER-008 names — in a declaration of the type in front of its body, in front of a declaration of the type, and in the reordered body in front of the moved fields |
| Token | the leading trivia of a declaration's first token; a later token of the declaration, such as one among its modifiers or in its body |
| Partner | in the same span; in the other span; outside both spans |

The `Partner` axis applies to the pairs, and a combination no input forms is left out. A cell holds as SHARED-ORDER-003, SHARED-ORDER-004, SHARED-ORDER-005, SHARED-ORDER-006, SHARED-ORDER-008, and SHARED-ORDER-011 state for the cell's fix: the move is offered, with every directive kept with its partner and every region's scope, exactly where those requirements keep it available, and is not offered everywhere else. A member fix and an accessor fix give different outputs for the same directive — a balanced conditional pair in the moved span refuses a member move (SHARED-ORDER-008) and keeps an accessor move (SHARED-ORDER-006) — so a cell's expected output is derived from the requirements of its fix, never carried over from the other fix.

### Tab width across formatter phases

Classes: FC-012, FC-015, FC-016. Learned in the run that aligned interpolation holes of multi-line raw strings, where three consecutive audits each found failing cells that the audit before had not enumerated; [No formatter phase predicts a later phase's columns](../sdd/changes/2026-10/phase-prediction-removal.md) then removed the predictions those cells failed between.

**Decision.** The column of a token behind a tab, and of every line aligned to it. The preparation phase replaces every tab in the whitespace of the code and between directive tokens with four spaces before any other phase runs (`PreparationPhase/TabReplacement`, FMT-TAB-001, FMT-TAB-002), so no later phase sees a tab there or counts its width (FMT-PIPE-019), and `IndentationPhase` places every line in spaces, the content, hole, and closing lines of a multi-line raw string included (FMT-RAW-001, FMT-RAW-007). A tab still reaches a column in two places, and a component that counts it differently from what the output holds is the defect: a tab inside a comment, a literal, or disabled text is kept (FMT-TAB-003) and counts as one column wherever it stands in front of a token; and the node-level entry points keep the whitespace in front of their target as it stands, counting a tab there as one column, while a tab inside the target becomes four spaces (FMT-PIPE-017, FMT-PIPE-018). Wherever two components count the same tab differently, a token ends up three columns away from where another component measured it, and the next pass or the next fix iteration moves it (FMT-PIPE-004, SHARED-FIX-007). Wherever a move is clamped at a tab, the line moves less than it must: the token is off by the clamped amount, and the output can be stable and still wrong.

**Check.** The cells hold as [Class matrices](#class-matrices) says, checked against these requirements: after one pass, every token of the line stands at the column its requirement gives it — FMT-RAW-007 on a hole line, FMT-INDENT-029 for a chain link, the alignment requirement of any other anchored line — measured on the output, after the tab replacement; and through a node-level entry point, the target's first token keeps its column in the document and every other line of the target follows it as FMT-PIPE-017 states.

| Axis | Members |
|---|---|
| Entry point | a whole document; a node-level target with the tab inside it; a node-level target with the tab in the whitespace in front of it |
| Shift of the literal | right; none (aligned literal); left by fewer than the spaces in front of the tab; left by exactly those spaces; left by more than those spaces |
| What the tab stands in front of | the line's first token; a comment in front of the token on the same line; the opening quotes of a nested raw string; a `/** */` comment in the middle of a line, ahead of a chain link or of the opening quotes of a raw string (`var x = a→/** c */.B()` / `.C();`) |
| Anchoring | none; another line aligned to the line's column — a comment line above it that follows the token below, a wrapped argument, the next link of a chain, or the content and closing quotes of the nested raw string |

The failing cells, in the order they were found. The first four failed between `CleanupPhase`, which then replaced tabs last, and `IndentationPhase` and `RawStringAlignmentPhase`, which predicted that replacement; the last was found when those predictions were removed:

| Found by | Entry point | Shift | Tab in front of | Anchoring | What went wrong |
|---|---|---|---|---|---|
| first audit | whole document | none | the first token | comment line above; wrapped argument | A hole line that no construct places kept its tab, and its column was registered with the tab counted as one |
| repair round 1 | whole document | none | a comment | wrapped argument | The tab count stopped at the first non-whitespace character, while the cleanup phase replaced tabs in every whitespace trivia in front of the token |
| repair round 1 | whole document | none; right | the opening quotes of a nested raw string | content and closing quotes | The raw-string phase measured the opening quotes with the tab counted as one, the indentation phase with the tab counted as four |
| repair round 2 | whole document | left by more than the spaces in front of the tab | the first token | none; wrapped argument | The raw-string phase moved the line by rewriting only the spaces in front of the tab, so a leftward move was clamped at the tab |
| phase-prediction removal | whole document | none | a `/** */` comment in the middle of a line, ahead of a chain link or of a raw string's opening quotes | the next link of the chain | `.C()` in `var x = a→/** c */.B()` / `.C();` stood in column 26 after one pass and in 29 after the second, and `.ToUpper` behind a raw string in `var s = x→/** d */.Foo(` in 34, then 37: two phases counted the tab in front of the comment differently. `TabReplacementTests` pins the one-pass columns, the chain link also through `FormatNode` and `FormatNodeInDocumentAsync` |

Every tab test before the last repair of the raw-string run shifted right or not at all. That repair pinned the leftward boundary, a shift of exactly the spaces in front of the tab, next to the shift beyond it (FC-003). The cell with no anchor in the fourth row was stable but wrong, which a stability check alone passes.
