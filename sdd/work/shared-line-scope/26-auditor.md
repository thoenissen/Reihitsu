Role: auditor
Commit: 834d38b20dd34234a7cbc7078c15eda4deb1a235
Verdict: #1773: pass; #1443: pass

My prompt named row 13 of `00-lead.md`, which is the lead's recorded decision. It carried no other intended fix, suspected cause, or hoped-for verdict.

State verified:

- The checkout is `834d38b2`.
- `origin/main` is `e9b2395b9c6affad024cd09d56f1fabedd719ed6` and is an ancestor of HEAD.
- `git diff dac72f55 HEAD -- src tests sdd/specs sdd/changes` holds exactly what handovers 21–25 describe:
  - SHARED-FIX-007 (*The closing brace of the list*, its `Why`, the example text, and a new order example);
  - the `Why` of SHARED-FIX-002;
  - RH5417-003;
  - the change doc;
  - `BlankLineCodeFixUtilities.cs` (19+/16−);
  - the RH5417 closing-brace test class: 7 tests changed and 2 added.
- `git diff 6d52f34f HEAD -- src tests sdd/specs sdd/changes` is empty, so the implementer's full analyzer run (16615/16615) and the cleaner's run (RH5417 213/213, Release 0 warnings) cover this tree.

Fixtures are in `/tmp/aud26/`, outside the repository. Every `apply-fix.sh` run below gave the same result under LF and CRLF, with 0 invalid-result and 0 line-ending-drift.

## Scope

- Head: `834d38b2`.
- Base: `e9b2395`.

This audits the change that answers the second audit (`20-auditor.md`), `dac72f55..834d38b2`, as row 13 decides. It is not a repair round. The delta is the only thing audited, and evidence from 14 and 20 that this delta does not reach is reused.

Status of the previous findings:

- **#1: closed.** Its failing cells now either move into the column of the owner's chain line, which is where formatting the document puts the owner, or keep `main`'s output:
  - continuation, statement, and verbatim tail move into the chain line's column;
  - one-line header and comment tail keep `main`'s output.

  No new column rule exists that could put a brace where RH5204 reports it (see *Guard scope*).
- **#2: closed.** Measured in both orders:
  - RH5417 (`/tmp/aud26/doc/d_cont.cs`);
  - RH3202 (`/tmp/aud26/r3202/doc`, `n1`);
  - RH5113 (`/tmp/aud26/r5113/doc`, `n1`).

  With the first member's fix suppressed, the fix of the inner member now moves both braces. Applying the first member's fix after that separates `D` behind them, which gives the document-order result. `EveryOrderOfTheSingleFixesGives…` pins this for RH5417, including the reverse order.
- **#3: closed.** The summary of `FormatMemberOnLinesOfItsOwnAsync(Document, MemberDeclarationSyntax, Func<…>, CancellationToken)` now states the owner-chain condition and refers to `GetClosingBracesToSeparate`.

## thoenissen/Reihitsu#1773

This pass touches no spec text, code path, or test of the keep side. The verdict of 14 stands: **pass**.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

### Guard scope
_N/A — no predicate of #1773 changed in this pass._

### Policy ownership
_N/A — unchanged since 14._

### Assertion adequacy
_N/A — no test of #1773 added or changed in this pass._

### Failure classes dismissed
See *Whole pass*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1443

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

**Check 1 (against the specs).**

`GetClosingBracesToSeparate` now gates and places each brace with `TryGetMemberColumn(sourceText, root, (MemberDeclarationSyntax)owner, out var indentation)`. That is the same function and the same original document that the changed member's own gate uses. This is what SHARED-FIX-007 (*The closing brace of the list*) states: the owner's chain is found as *The line begins with a member* finds it, the brace moves only where that line begins with a member of the owner's list, and it takes that line's whitespace.

The cast is safe. The loop admits only `BaseTypeDeclarationSyntax` (extension blocks included) and `NamespaceDeclarationSyntax`, and both derive from `MemberDeclarationSyntax`.

Traced or measured:

| Cell | How checked | Result |
|---|---|---|
| Owner starts its line | existing tests | unchanged |
| Continuation | test; `/tmp/aud26/doc/d_cont.cs` | `D`'s brace in column 4, `C`'s in column 0 |
| A member that does not start its line | test | same |
| Statement of a sibling's body | test | same |
| A sibling's `}` | test | same |
| A member nested in a sibling | test; `/tmp/aud26/cells/nest.cs` | same |
| Verbatim tail | test; `cells/verb.cs` | same |
| Chain line indented with a tab | `cells/tabs.cs` | the brace of `D` gets `\t`, as written |
| A global statement's continuation in front of a top-level type | `cells/glob.cs` | brace in column 0 |
| One-line header of the enclosing type | test; `doc/a_hdr.cs`, `doc/b_hdrwrap.cs` | stays (`main`) |
| Comment tail | test; `doc/c_ctail.cs` | stays (`main`) |
| `using` in front of a namespace | trace: `GetLineStartToken` → `UsingDirectiveSyntax`, no enclosing member | stays (`main`) |
| Inner brace moves, outer owner refused | test; `doc/e_hdrK.cs` (`namespace NS { class C`) | `D`'s brace moves, ` } }` stays behind it |

In every moving cell the formatter places the owner in the column of the chain line. 22 checked this on the inputs with `format.sh`, and my results match those columns.

**Check 3 (class of #2): order independence.** Finding #2 varied two things:

- what begins the owner's line;
- whether a fix of a sibling changes the owner's chain.

The brace is now decided on the owner's chain, which ends on the same line in every order:

- **The chain starts on a member line L.** A fix of a sibling separates the owner, or the member in front of it, with L's whitespace (`BreakGaps` writes `indentation` from the sibling's chain, which is L). So the owner's chain after that fix starts on a line with the same whitespace.
- **The chain is refused.** No fix of a sibling gives the owner a line that begins with a member. Measured in `/tmp/aud26/k1` with the inner member suppressed:
  - for `a_hdr`, `b_hdrwrap`, and `c_ctail`, `K`'s fix leaves `} class D` on one line, and the chain then goes back to `K`'s refused line;
  - `d_cont` and `e_hdrK` separate `D` at L's whitespace, the case the bullet above covers.

  RH5404 on an enclosing one-line type formats that whole type, braces included, so it cannot leave a brace behind.

All members hold.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a brace moves (`GetClosingBracesToSeparate`, `TryGetMemberColumn` on the owner) | The owner's start line (the `[` of the first attribute list where there is one). From there, each earlier line on which a member of `owner.Parent` starts that holds the current line's first token, until a line begins with a member or its first token lies in no earlier member | The changed member's gate, `TryGetMemberColumn(member)` in `FormatMemberOnLinesOfItsOwnAsync` | Same function, same document, same span rule | ok |
| The moved brace's column | The whitespace of the same chain line (`out indentation` of the same call) | The whitespace `BreakGaps` writes in front of a member a sibling's fix separates: the sibling's chain line, which is the owner's chain line | Same line, so a later fix of a sibling leaves the owner with the column the brace already has (order independence, check 3) | ok |
| same | same | Formatter column of the owner, and RH5204 | Agree on every measured moving cell. Where the author's indentation is off, the brace copies it "as written", as the member rule does under *Where the separated code starts* | ok |
| Outward run | Each owner checked against its own chain; the first refusal breaks the loop | Spec: the brace that is refused and every brace behind it stay, and inner moved braces keep their lines | Same | ok; tested on both sides |
| Gate on the changed member (`separatesClosingBraces`) | Unchanged | Spec: where the changed member's chain is refused, the brace stays like the members | Same. Example: `    class D { void N() { } } }`, where `N`'s chain is refused although `D`'s would move | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The column and gate of a declaration in its member list | `rg -n "TryGetMemberColumn\|BeginsWithMemberOf\|GetClosingBracesToSeparate\|GetLineIndentation\(" src --glob '*.cs'` finds `BlankLineCodeFixUtilities.TryGetMemberColumn`, which is called by: `FormatMemberOnLinesOfItsOwnAsync` (member); `GetClosingBracesToSeparate` (brace owner); and `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, lines 77 and 171. `BeginsWithMemberOf` is now called only from `TryGetMemberColumn`. The other `GetLineIndentation` hits are `GetMovedStatementIndentation` and the using-directive helpers in `UsingDirectiveOrderingUtilities`, which are unrelated | One owner. The second column rule that 14 and 20 recorded as an architecture finding is deleted |
| Separating a list's closing brace | `GetClosingBracesToSeparate` only | One owner |
| The statement of the brace rule in specs | `rg` over `sdd/specs` and the change doc finds SHARED-FIX-007 (normative). RH5417-003 restates it in short and points to SHARED-FIX-007. SHARED-EMPTY-006 and SHARED-EMPTY-009 refer to it. "Owner's line as it stands" survives only in the change doc's *Alternatives* | Consistent |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 7 changed `FixGives…TheColumnOf…` tests (continuation, member not starting its line, statement, sibling `}`, nested member, verbatim tail, nested-type outward run) | Each brace on its own line, in the chain line's column, with exact text | The brace stays `} } }`, or lands in a wrong column, or the line endings drift | `VerifyCodeFixWithEndOfLine`: markup, iterative, Fix All, one raw application; exact text under LF and CRLF | adequate. The expected values were derived from row 13 and the formatter, written before the code, and failed on `ef5039ca` (FC-035) |
| `FixAllGivesTheClosingBraceOfATypeThatStartsBehindASiblingsWrappedParameterListALineOfItsOwn` | Fix All gives the document-order result in one iteration (SHARED-FIX-002) | A different text, or a second iteration | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `EveryOrderOfTheSingleFixesGives…` (`KN`, `NK`) | Both orders give the Fix All text, and the result is clean | `NK` leaves `} } }` (it failed on the code before this pass) | `ApplyCodeFixesAtInOrderAsync`: applies at the selected opening brace, and asserts if no fix is offered there. Then `Assert.AreEqual` on the exact text, and `Verify(actual)`, which expects no diagnostic | adequate. Only RH5417 is tested; RH3202 and RH5113 reach the brace through the same `BreakGaps` → `GetClosingBracesToSeparate` path, and I measured both in both orders |
| Kept tests (comment tail in both columns, one-line type and namespace header, inner-moves/outer-stays behind a namespace header, holding neighbours) | Refused cells keep `main`'s output | A brace moved | `VerifyCodeFixWithEndOfLine` | adequate (FC-003: the refused side next to the moving side) |

Visible output (check 10). Each changed or new expected value is a code-fix result of a rare shape, and it is decided:

- by row 13 of `00-lead.md`;
- in the change doc's *Decisions* (*A brace moves only where its owner's chain starts on a line that begins with a member*);
- under *Visible output changes*: the continuation example; the named cases of a statement, a sibling's `}`, a nested member, and a verbatim tail; and the order example.

The cell "a member that does not start its line" (`2; int _b; class D`) begins with the same continuation token, so row 13's rule gives it exactly one output. No rule page changed.

### Failure classes dismissed
See *Whole pass*.

### Architecture findings
_None._ The finding of 14 and 20 (two column rules for one declaration) is resolved: the brace uses the member rule's single owner.

### Hints

- RH5404 on refused results is pre-existing (20, *Hints*). It is unchanged.
- Process: the worklist in `00-lead.md` says the PR's `Review notes` must list rows 1–3 as Before/After. Rows 6, 7, 8, 10, and 13 are also rare-shape decisions. `squad/maintainer.md` (*Rare shapes are the lead's*) asks for each of them under `Review notes`, with Before and After.

### Follow-up candidates
_None._

## Whole pass

### Failure classes dismissed

- FC-001, FC-002: gate and column come from one call on one span (*Guard scope*).
- FC-003: both sides are tested, for each cause kind and for the outward run. The order test covers the moving side. The refused side is order independent by construction, as measured in `/tmp/aud26/k1`.
- FC-004, FC-019, FC-020, FC-021: no gap handling changed. Only the column string and the gate source changed. `CreateLineStartLeadingTrivia` keeps the brace's own comments, as before.
- FC-005: a directive cannot stand on a shared line.
- FC-006: every `apply-fix` result compiled (0 invalid-result).
- FC-007: one iteration per diagnostic in every fixture. No moved brace lands in a column that RH5204 reports.
- FC-008: `DocumentOrderFixAllProvider` is unchanged, and Fix All is tested on the chain shape.
- FC-009: every offered fix changes the document.
- FC-010 to FC-012, FC-028, FC-029, FC-038 to FC-043: no formatter phase, entry point, or declared shape was touched.
- FC-013: moved braces agree with the formatter's column on every measured cell.
- FC-014, FC-018, FC-036: no new rule, and no rename.
- FC-015, FC-044: one owner. The brace now reads the result the member rule computes, so nothing is modelled.
- FC-016: `TryGetMemberColumn` itself is unchanged, so its other consumer (`EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`) is unaffected. Its brace path goes through the same changed loop, and the full analyzer run covers it.
- FC-017: exact text, LF and CRLF, a raw application, and explicit orders.
- FC-022, FC-023: a verbatim string appears only as the owner-line cell, and it is tested. No literal or identifier is edited.
- FC-024 to FC-027: owner kinds are unchanged since 14. The extension block casts safely, and global statements were measured.
- FC-030: the brace move is specified behavior.
- FC-031: the summaries of `FormatMemberOnLinesOfItsOwnAsync`, `BreakGaps`, and `GetClosingBracesToSeparate` describe the new code. The summary of `TryGetMemberColumn` is generic and still accurate. Test summaries match their expected values. There is no `TODO`, no commented-out code, and no tracker number in the diff's source.
- FC-032: no code changed after the implementer's full run on `6d52f34f`.
- FC-033 to FC-035: the issue's shape is still tested, and the expected values do not come from patched code.
- FC-037, FC-045: not applicable.
- FC-046: the chain walk strictly moves to earlier lines, so it terminates. It runs once per brace and is linear in nesting depth times chain length.

### Other checks

- Check 9 (scope): `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed`. No edit lies outside the two issues.
- Check 11 (cost of special cases): this pass deletes the owner-line rule and reuses the existing member rule, at 19+/16− production lines. No special case grows, and no declared shape is involved.
- The only repository file I changed is this handover.
