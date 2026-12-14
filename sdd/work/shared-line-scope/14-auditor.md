Role: auditor
Commit: ede52ff4401e50a4d75c60dc446a75bf8d963f85
Verdict: #1773: pass; #1443: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. State verified: the checkout is `ede52ff`, `git ls-remote origin refs/heads/main` is `e9b2395b9c6affad024cd09d56f1fabedd719ed6`, and it is an ancestor of HEAD. The diff (`git diff e9b2395 HEAD`) holds the change doc, the spec edits (SHARED-FIX-006/-007, RH5417-003, SHARED-EMPTY-006/-009), `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`, 16 test files, and `sdd/work/shared-line-scope/`, as handovers 01–13 describe. Production code has not changed since `5e04e7f`, the commit of the implementer's full analyzer run. Every fixture below ran through `scripts/apply-fix.sh` under LF and CRLF, in `/tmp/aud/`, with the same result for both line endings.

## Scope

Full audit. Head `ede52ff`, base `e9b2395`.

## thoenissen/Reihitsu#1773

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

Check 1. The list in SHARED-FIX-007 (*The fixes it applies to*) matches the callers that `rg -n "FormatMemberOnLinesOfItsOwnAsync|SeparateMemberAsync" src` finds:

- direct callers: RH2001, RH3202, RH3203, RH5110 (member path), RH5111 (property only), RH5113, RH5401, RH5404, RH5408, RH5417, and RH5419;
- callers through a base class:
  - `ExpressionBodyToBlockCodeFixProviderBase`: RH3205, RH3206, and RH3207. RH3208 also uses this base, but its node is a local function, so it fails the `MemberDeclarationSyntax` check;
  - `GetOnlyMemberExpressionBodyCodeFixProviderBase`: RH3209 and RH3210;
  - `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`: RH5412 to RH5416 and RH5418.

`SeparateMemberAsync` (SHARED-ATTR-026) passes `false` for the brace.

The keep side holds on `ede52ff` for fixes outside the list that I measured, in addition to the tested mechanisms:

- RH5108: `int _a; void M(⏎        int a) { } }` → `int _a; void M(int a) { } }`
- RH2005: `int _a; public int B; }` → `int _a; private int B; }`
- RH2004 keeps `int _a; void M() { } }` on its line.
- RH5104 keeps the members and the brace.
- RH4106: `int _a; private int Value; }` → `… _value; }`

The issue's *Done when* is adjusted by 00-lead row 9 (one test per keep-side mechanism). Those tests exist: RH6024, RH5111 field, RH5105, RH4106, and RH7105. The RH5111 enum-member case was already pinned.

### Guard scope

_N/A — #1773 changes no predicate. The predicate the list describes (callers of the helper) is checked under check 1 above._

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which fixes separate a member on a shared line | `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` and its callers (above). Own statements in other specs: SHARED-ATTR-026 (`TargetAttributePlacementCodeFixProviderBase` → `SeparateMemberAsync`) and RH7101-004 | One owner. The spec list matches the code. |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH6024…FixKeepsTheMemberAndTheClosingBraceOnTheLineOfTheFixedMember` | A spacing fix keeps the member and the brace behind | any line break written | `VerifyEachCodeFixWithEndOfLine` (exact text, per-fix line-ending check) | adequate |
| `RH5111…FixKeepsTheMemberBehindADeclaratorAndSeparatesTheMemberBehindAProperty` | The declarator keeps the line and the property separates | `_a` moved, or `_c` kept | same | adequate; covers both sides (FC-003) |
| `RH5105…`, `RH4106…`, `RH7105…FixKeeps…ClosingBrace…` | Parameter-list, rename, and modifier fixes keep the member and the brace | a line break in front of a member or the brace | `VerifyCodeFixWithEndOfLine` (exact text, plus one raw application) | adequate |

### Failure classes dismissed

See *Whole run*.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._ The process item about thoenissen/Reihitsu#1394 (03-skeptic) is already in `00-lead.md`.

## thoenissen/Reihitsu#1443

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/shared/code-fixes.md` SHARED-FIX-007 (*The closing brace of the list*, the column sentence and its `Why`); `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` `BreakGaps` (`braceIndentation = GetLineIndentation(… closingBrace.Parent.SpanStart …)`) | FC-013, FC-015, FC-044; matrix *What stands in front of an anchor token* | – | PR-introduced | See **Finding 1** below the table. | Refuse the class by its cause: move a brace, and the braces outward behind it, only where the line on which the brace's owner starts begins with a member of the owner's list (the owner itself, or a member in front of it). This is the condition *The line begins with a member* already states for members, checked with the existing `StartsLineBehindComments` and list-membership test. Otherwise the brace stays behind the changed member, as it does on `main`. Amend the spec sentence, its `Why`, and the change doc. Add a test for one failing cell (for example the continuation cell) and its holding neighbour (`int _x; class D`). The owner re-derives the exact form. |

**Finding 1 — what goes wrong**

The brace takes the whitespace at the start of the line on which its owner starts. When that line does not begin with the owner or with a member of the owner's list, that whitespace is not the owner's column. The fix then writes a brace that formatting moves and that RH5204 reports (`--diagnostics-only RH5204` on each result, both line endings). On `main` these inputs kept `} }`, and RH5204 reported nothing on the brace.

Failing members, all RH5417, each inside `class C⏎{⏎` unless the input shows otherwise:

| Owner's line | Input | Result | RH5204 |
|---|---|---|---|
| A sibling's wrapped initializer continues on the owner's line | `    int _a = 1 +⏎        2; class D⏎    {⏎        void N() { } } }` | `D`'s `}` in column 8 | (9,9) |
| Same, with `2; int _b; class D` on the owner's line | — | `D`'s `}` in column 8 | — |
| A statement of a sibling's body | `    void K() {⏎        System.Console.WriteLine(); } class D …` | column 8 | (9,9) |
| The later line of a verbatim string | `    string _s = @"a⏎b"; class D …` | column 0 | (9,1) |
| The tail of a multi-line comment | `    int _x; /* a⏎b */ class D …` | column 0 | (9,1) |
| The one-line header of the declaration around the owner | `class C { class D⏎    {⏎        void N() { } } }` | column 0 | (6,1) |
| Same, for a namespace | `namespace N { class D …` | column 0 | — |

In every case the formatter puts `D` and its `}` in column 4.

Holding members, where the brace lands in column 4:

- the owner starts its line;
- `/* c */ class D`;
- `int _x; class D`, a member of the owner's list that starts the line;
- `} class D`, a sibling's closing brace that starts the line in the member column;
- a comment tail that happens to be indented to the member column.

The member rule (`TryGetMemberColumn`) follows the chain for exactly these lines, or refuses where the line begins with a header. The brace rule has no counterpart. Row 6 of `00-lead.md` decided the column to avoid an RH5204 report, and the `Why` claims that formatting puts the brace in this column. Neither holds for these cells.

The input class is rare: it needs the `} }` shape, which has no corpus hit (03-skeptic), and a type that starts behind other code. No user code is damaged, and every result compiles.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a closing brace shares the changed member's line (`GetClosingBracesToSeparate`) | The gap from the member's last token to the next token: the last token's trailing trivia and the next token's leading trivia, through `TokenGapUtilities.HasLineBreakBetween` | `SharesLineWithSiblingMember`, which uses the same `HasLineBreakBetween` on the same gap | Same span and the same line-break test, comments inside the text included | ok. Boundary tested: `/* c */` moves the brace, `/* a⏎    b */` keeps it |
| Which brace counts (`nextToken.IsKind(CloseBraceToken)`, `nextToken.Parent == owner`, owner `BaseTypeDeclarationSyntax or NamespaceDeclarationSyntax`) | The token directly behind the member, then directly behind each moved brace | Spec: type, extension block, or namespace whose list holds the member; outward, the brace of the declaration around | The kinds include `EnumDeclarationSyntax`. No caller passes an enum member, so this is unreachable. File-scoped namespaces and compilation units end the loop, as specified | ok |
| Whether braces move at all (`separatesClosingBraces`) | `TryGetMemberColumn` on the changed member's chain; `false` from `SeparateMemberAsync` | Spec: only where the chain's line begins with a member; SHARED-ATTR-026 and RH7101-004 keep the brace | Same gate as the member separation | ok. Tests cover a type on one line, a comment tail, RH5511, and RH7101 |
| "After the fix" | Computed on the document the helper receives: before the fix's own edit for most fixes; after the semicolon removal for the empty-type fixes; after the replacement for RH2001 | Spec: the brace shares the line with the member's last token after the fix | Every listed fix keeps its last token's trailing trivia. Traced with RH5113 (`;` on a later line), RH3209, and RH5412 on three inputs: `}⏎    ; }` moves the brace, `}   ; }` moves it, and `} /* a⏎ */ ; }` keeps it (correct after the removal) | ok |
| The moved brace's column | The leading whitespace of the line where `closingBrace.Parent.SpanStart` lies | The column of the same declaration as a member of its list (`TryGetMemberColumn`, *Where the separated code starts*), the formatter, and RH5204 | Diverge when the owner's line begins with other code | finding 1 |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Separating a list's closing brace in a code fix | `rg -n "CloseBraceToken\|HasLineBreakBetween\|SharesLine" src/Reihitsu.Analyzer.CodeFixes` finds only `BlankLineCodeFixUtilities.GetClosingBracesToSeparate`. The other hits are unrelated: `TrailingCommaCodeFixHelper`, `StatementBracesCodeFixProviderBase`, the RH5030/RH5403/RH7004/RH7309/RH7501 block braces, and the empty-type semicolon split | One owner |
| The column a declaration of a member list gets when the fix starts it on a new line | `BlankLineCodeFixUtilities.TryGetMemberColumn` for a separated member; `BreakGaps` `braceIndentation` (the owner's line whitespace) for a moved brace | Two rules for the column of one declaration in its list. They diverge (finding 1, *Architecture findings*) |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5417…ClosingBraceTests`: the brace-moves tests (type, several braces, K&R one-line head, wrapped head, indented `{`, attributes, tab, each type kind, extension block, file-scoped namespace, accessor list, `};`, `/* c */`, `// c`) | Exact output, brace line and column included | brace left `} }`, wrong column, comment relocated, line-ending drift | `VerifyCodeFixWithEndOfLine` (markup + iterative + Fix All, plus one raw application compared exactly) | adequate |
| `…FixPlacesTheLineBreakInFrontOfTheBraceByTheOwnerOfADelimitedDocumentationComment` | `/** c */` follows its owning token in each documentation mode (FC-040) | comment on the wrong side | `Verify` with `ApplyDocumentationModeToTestProject`; exact text | adequate. Diagnose runs under LF only; Parse covers CRLF on the same parse |
| `…FixKeeps…` (other member, three members, multi-line comment, comment-tail chain, directive gap, nested type's outer member) | Brace stays | brace moved | `VerifyCodeFixWithEndOfLine` | adequate; covers the other side of each boundary (FC-003) |
| `…FixAllGivesTwoMembersAndTheClosingBrace…`, `…FixAllAcrossANestedType…`, inherited `FixAllCorrectsEveryDiagnostic` | Fix All equals the single fixes in document order, in one iteration (SHARED-FIX-002) | different text, or more than one iteration | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `RH3202…`, `RH3205…`, `RH3209…`, `RH5412…`, `RH2001…`, `RH5113…`, `RH5110…`, `RH5404…`, `RH5111…` `FixGivesTheClosingBrace…`; `RH5111…FixKeepsTheClosingBraceOfTheTypeBehindAFieldsDeclarator`; `RH5511…`/`RH7101…` keep tests | One representative per caller path and per own formatting step (FC-016) | brace left behind, or moved where it must stay | `VerifyCodeFixWithEndOfLine` | adequate. I ran the untested callers directly: RH3203, RH3206, RH3207, RH3210, RH5401, RH5408, RH5413–RH5416, RH5418, and RH5419 each give the brace its own line in column 0, both line endings, 1 iteration |
| `RH5412…VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn` (changed expected value) | `class A; /* note */⏎}` | brace kept behind the comment | `VerifyCodeFixWithEndOfLine` | adequate; expected value decided by row 10 |

Visible output (check 10): every changed or new expected value of a code-fix result is decided as a rare shape. The decisions are rows 1–3, 6–8, and 10 of `00-lead.md`, recorded in the change doc's `Decisions`. The `/** c */` and `};` cells follow *A comment in the gap* and the sentence "whatever stands behind the last brace so moved … stays", which the lead accepted with the change doc. No rule page changed. `rg` over the rule pages of the listed rules found no example that shows the brace case.

### Failure classes dismissed

See *Whole run*.

### Architecture findings

**Components:** `BlankLineCodeFixUtilities.TryGetMemberColumn`, which gives the column of a member the fix starts on a new line, and `BreakGaps`, which gives the column of the moved brace from its owner's line.

**Shared decision:** the column of a declaration in its member list. The moved brace belongs to its owner, which is itself a member of the list around.

The two components state that column by two rules: the chain rule, which follows wrapped siblings and refuses where the line begins with a header, and the owner's start-line whitespace. The inputs under finding 1 show them disagreeing. The same rule also stands twice in SHARED-FIX-007 (*Where the separated code starts* / *The line begins with a member* against the column sentence of *The closing brace of the list*).

The class is rare and lives in code-fix code, so `findings.md`, *Refuse the class first*, applies. The lead decides.

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

### Failure classes dismissed

- FC-001, FC-002: traced under *Guard scope*. The "after the fix" qualifier holds on every listed fix.
- FC-003: both sides of every new boundary are tested: one-line against multi-line comment gap, member chain against header chain, changed member against another member in front of the brace, and keep side against separate side for RH5111.
- FC-004, FC-019, FC-020, FC-021: the gap was traced with nothing, `/* */`, `/** */` in both documentation modes, `//` behind the brace, and a directive (which forces a line break, so the brace is not moved). Comments stay with the token that owns them, and nothing is dropped.
- FC-005: a directive can never stand on the shared line.
- FC-006: every `apply-fix` result compiled (0 invalid-result).
- FC-007: one pass converges in every test and fixture. The other-diagnostic part is finding 1.
- FC-008: Fix All is `DocumentOrderFixAllProvider` (unchanged), and it is tested across nesting.
- FC-009: every offered fix changes the document.
- FC-010, FC-011, FC-012, FC-028, FC-029, FC-038 to FC-043: no formatter phase and no entry point changed, and no shape is declared.
- FC-014: no new rule.
- FC-016: the sibling fixes were run directly (see *Assertion adequacy*).
- FC-017: helpers compare the exact text under LF and CRLF.
- FC-018, FC-036: renames are only on the keep side, and the Renamer path is untouched.
- FC-022, FC-023: no literal or identifier is edited. A verbatim string appears only as a cell of finding 1.
- FC-024, FC-025: the expression-bodied kinds were reached through RH3202, RH3203, and RH3205–RH3207.
- FC-026: `} } }` is handled through a dictionary keyed by token, and it is tested.
- FC-027: owners are class, struct, interface, record, record struct, union (as member), extension block, namespace, file-scoped namespace, and compilation unit; nesting was checked outward.
- FC-030: editing outside the member is the specified behavior.
- FC-031: the summaries of `FormatMemberOnLinesOfItsOwnAsync`, `BreakGaps`, and `GetClosingBracesToSeparate` describe the new code. No `TODO`, no commented-out code, and no tracker number in the diff's source.
- FC-032: production code is unchanged since the full run on `5e04e7f`.
- FC-033, FC-034, FC-035: the issue's own shape (`void M() { } }`) is tested, and expected values come from the spec examples.
- FC-037: not applicable.
- FC-044, FC-013, FC-015: finding 1.
- FC-045: not applicable.
- FC-046: the outward loop is linear in nesting depth, with one `ReplaceSyntax`.

### Other checks

- Check 9 (scope): `scripts/lane-check.sh behavior-change` reported `LANE CHECK: confirmed`. No edit lies outside the two issues.
- Check 11 (cost of special cases): the brace move serves a rare shape. The maintainer's round-9 item-11 decision, cited by thoenissen/Reihitsu#1443 and 03-skeptic, asks for it, so leaving the brace as written is not available to the run. The outward loop is part of the same loop, decided by row 3. No declared shape is involved.
- Fixtures in `/tmp/aud/` are outside the repository. The only file I changed in the repository is this handover.
