Role: spec author
Commit: e9b2395 (production code; statements derived from main at that commit, branch head 9ad7f70)
Verdict: change doc written

## Changed requirements
- FMT-UNSUP-025 — Comments and directives in front of an accessor list's opening brace are unsupported — added (`sdd/specs/formatter/unsupported-syntax.md`; ledger updated; Uses gains FMT-BREAK-024, FMT-BREAK-025)
- FMT-BREAK-024 — Simple auto-property accessor lists are on one line — changed: the sentence that left trivia in the gap undecided is replaced by "the formatter refuses it (FMT-UNSUP-025)"; Uses gains FMT-UNSUP-025
- FMT-STRUCT-015 — Get-only members that keep their accessor list — changed: "after the signature" and the opening brace's leading trivia leave the places that keep the list; such trivia is refused (FMT-UNSUP-025); the `Commented` example moves its comment behind `{`; Uses gains FMT-UNSUP-025
- SHARED-GETONLY-003 — clarified: for a comment in the gap the formatter refuses the input; the member is still reported (RH3209/RH3210 withhold the fix as today)
- SHARED-GETONLY-007 — clarified: the same for a directive or disabled text
- Change doc: `sdd/changes/2026-12/unsupported-accessor-list-gap.md` (Status: Draft), with Special cases (Deleted / Checked and kept)
- `sdd/formatter-architecture.md`: precheck row gains "the eighteenth ... (FMT-UNSUP-025)"
- No rule page changes (rules lose a fix only for the refused shape; general-notes covers it).

## Examples for the tests
FMT-UNSUP-025 (four examples: three refused with locations, one other side with its output), FMT-STRUCT-015 (changed example), and the change doc's section 4 (RH5111, RH5417 one-line and multi-line, RH7101 withheld). The reason text the precheck must give: `a comment or directive in front of the { of an accessor list`.

## Examples checked
- FMT-UNSUP-025 refused example 1 (issue's input, made `abstract` so the indexer compiles): `scripts/compile-fixture.sh` compiles; `scripts/format.sh` on main gives the change doc's *before* (every list spread). Location `/* q */` at (3,11) counted by hand.
- FMT-UNSUP-025 refused example 2 (directive, bodied, attributed): compiles; format.sh on main gives the doc's *before*. `#if X` at (8,1).
- FMT-UNSUP-025 refused example 3 (interface): compiles; format.sh on main gives the doc's *before*. `/* p */` at (3,11).
- FMT-UNSUP-025 other-side example: input and output both compile; format.sh on main gives exactly the shown output, and a second run changes nothing.
- FMT-STRUCT-015 changed example: format.sh on main leaves it unchanged (only the final newline removed); parsed only, as before this change — compile errors CS0246 (`Obsolete` without `using System`) and CS0106 (`readonly` on a getter of a class property), both pre-existing in the example.
- Change doc get-only example (`int G /* g */ { get { return _r; } }`): compiles; format.sh gives the shown *before*.
- Change doc section 4: `scripts/apply-fix.sh RH5111|RH5417|RH7101` on main: each `fixed`, diffs as shown; fixtures compile. Also run on main: RH3209, RH3210, RH2001 `no-fix-offered`; RH7107, RH5113, RH2004, RH4111, RH5404 (type on one line), RH5110 fixed without touching the property's layout (they do not format the declaration, so they are not listed).
- CLI line and exit code: `scripts/format.sh` on a file with an existing unsupported shape prints `error: <path>(l,c): unsupported syntax: <reason>. The file was left unchanged.` and exits 2.
- `scripts/test.sh --project architecture`: 301 passed, 1 failed — only `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-UNSUP-025 (no test yet; the test implementer's).

## Output questions
Every change the change doc lists under *Visible output changes* (sections 1, 2, and 4) is the maintainer's; the lead turns them into the run's batch. Points worth asking explicitly:
1. Scope inside the answer: the shape covers every property and indexer accessor list — also lists with accessor bodies (`int B /* b */ { get { return _r; } set { _r = value; } }`), get-only members (`int G /* g */ { get { return _r; } }`, kept by FMT-STRUCT-015 today), lists with an attributed accessor (`int W /* w */ { [Obsolete] get; set; }`, unchanged today), and interface/abstract members. Before/after are in sections 1 and 2. Recommendation: A — refuse all of them (the answer names "an accessor list's `{`" of properties and indexers; narrowing to the lists FMT-BREAK-024 joins would make the precheck restate the line-break conditions). Alternative B — refuse only lists of auto accessors without attributes and without comments inside: `B`, `G`, and `W` stay formatted as today.
2. The reason text: `a comment or directive in front of the { of an accessor list` (CLI: `error: <path>(3,11): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`), built like the existing `in front of the ( of a parameter list`. Recommendation: accept.
Filter facts: no damage to user code today (the formatter keeps every comment); no corpus hit in this repository's `src/` (heuristic scan of one-line and own-line gaps); Scruffy not checked — rare shape. Declaring a shape is escalation 10 regardless.

## Internal choices
- A requirement of its own (FMT-UNSUP-025), not a row of FMT-UNSUP-017: that requirement lists gaps the line-break phase joins, and this gap is joined only for some lists. Alternative: a row of FMT-UNSUP-017.
- An event's accessor list is not part of the shape: it is always spread, no special case serves its gap (verified: `event Action E /* e */ { add {...} remove {...} }` is formatted with `{` on its own line), so declaring it deletes nothing (`sdd/policy.md`, *Special cases do not grow the source*), and the answer names properties and indexers only. Listed as "not refused" in the change doc, so the maintainer sees it.
- A region directive in the gap gives FMT-UNSUP-025's reason, not FMT-UNSUP-023's, as FMT-UNSUP-024 does.
- Special cases: Deleted — `AccessorListLayout.Apply`'s `WouldJoinAcrossUnjoinableTrivia` refusal (the declaration it receives holds both tokens of the gap). Checked and kept — `GetOnlyMemberExpressionBodyRewriteUtilities.HasLayoutOnlySeams`'s gap seams (RH3209/RH3210's fixes convert the member as written and format the converted member, which no longer holds the gap; without the seam they would delete the comment), `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` (decides what RH5408 reports), and the gap normalization in `LineBreakBlockRewriter` (generic, serves events).
- SHARED-GETONLY-003/007 clarified rather than rewritten: their behavior is unchanged.

## Follow-up candidates
_None._

Note: the prompt carried no intended fix, suspected cause, or hoped-for verdict.
