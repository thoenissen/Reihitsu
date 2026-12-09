Role: spec author
Commit: 9153cbc
Verdict: change doc written (#1775, `Status: Accepted`); #1961 and #1957: nothing to write (unchanged from `02-spec-author.md`)

Amendment on the maintainer's batch-2 answers (Q3 = A, Q4 = B) and the lead's decision 5 (case b follows 2A), recorded in `00-lead.md`. The prompt carried no intended fix or verdict beyond those answers. The draft in `02-spec-author.md` already followed reading (i) for case a and the 2A reading for case b, so no requirement changes direction. This round records the decisions, adds the examples the answers and the skeptic call for, and corrects one error in the change doc.

## Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — clarified (amendment to the draft):
  - *Sharing a line* now says "the gap may be empty or hold whitespace and comments". This covers skeptic item 4, the empty gap `int _a;int M() => 1;`.
  - New example: RH3202 with an ordinary comment and a documentation comment in one gap, `} /* c */` ⏎ `/** d */ int _b;` (skeptic item 3).
- SHARED-ATTR-026 — The separate-line fix separates the member from a member on its line — clarified (amendment to the draft):
  - The indentation sentence now names what starts the line behind the break: the first token behind the gap, or a comment that token owns. The old wording ("the code behind each line break") did not say where a documentation comment goes under the depth indentation.
  - New example (Q3 = A, on the attribute fixes and on both sides): RH5511 `int _x; /** c */ [A] C() { } /** d */ int _y;`, plus a sentence for documentation mode `None`.
  - New example (skeptic item 7): RH5517 on enum members, `A, [X] B, C` → `A, [X]` ⏎ `B, C`. The comma belongs to no member, so nothing is separated.
- SHARED-GETONLY-008 — unchanged in this round. Case b (one-line type with a comment in the gap: fix offered, members stay) is already in the draft and matches decision 5.
- Change doc `sdd/changes/2026-12/shared-line-break-owner.md`:
  - `Status: Accepted`.
  - *Decisions*: the documentation-comment decision is now recorded as the maintainer's answer 3A, with the RH5511 attribute example and the rejected 3B. The case-b decision gives the rejected alternative. The multi-line decision is recorded as the maintainer's answer 4B, rejecting 4A.
  - *Alternatives considered* gains 3B and 4A.
  - *Visible output changes* gains the RH5511 documentation-comment example and the mixed-gap RH3202 example, each with before and after.
  - Correction: RH3208 is removed from the list of fixes that separate members. `RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider` overrides `ApplyCodeFixAsync` and never calls `FormatMemberOnLinesOfItsOwnAsync`. It reports only local functions, which are statements, so the base's `node is MemberDeclarationSyntax` branch is never taken. Its gap behind is SHARED-AFTERBRACE's: the existing example `} /* a */ L();` there stays. This also settles skeptic item 8: a top-level local function is a statement in a `GlobalStatementSyntax`, not a member this rule separates, and it is outside the run.
- Rule pages: none changed (corner cases, as before).

## Examples for the tests

- SHARED-ATTR-026: all six examples. The new ones are the documentation comment on both sides (under `Diagnose`; one test under `None` pins the other side, comments stay behind the token in front) and the enum.
- SHARED-FIX-007: the RH3202 comment, documentation-comment, and mixed-gap examples.
- SHARED-GETONLY-008: as listed in `02-spec-author.md`.

The skeptic's breaking inputs that the spec decides without an example of their own:
- item 4, empty gap;
- item 5, a line that begins with a comment and then a member: the separated code starts with the whitespace in front of `/* x */`;
- item 6, a sibling's continuation on the attribute path: separated at depth.

Existing tests whose asserted output changes, beyond `02-spec-author.md`'s list: RH3202 `VerifyFixKeepsDelimitedDocumentationBehindPreviousMemberWhenMethodSharesItsLine`. Under answer 3A it becomes `private int _a;` ⏎ `/** d */ public int M()` with the body at depth, the shape of the SHARED-FIX-007 documentation-comment example.

`scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` (`SHARED-ATTR-026: no test covers it`), expected until the test implementer tags a test.

## Examples checked

Fixtures are under `/tmp/sa4/` (inputs `in/`, expected outputs `after/`). Each `scripts/compile-fixture.sh` run below printed `1 compiled, 0 with errors`. Under `apply-fix.sh`, LF and CRLF gave the same result.

- SHARED-ATTR-026, documentation comment, RH5511:
  - Input and output compile.
  - Before: `scripts/apply-fix.sh RH5511 /tmp/sa4/in/attrdoc` at 9153cbc (code = `main`) gives `int _x; /** c */ [A]` ⏎ `C() { } /** d */ int _y;`, which is the change doc's *Before*.
  - Format: `scripts/format.sh` run twice on copies of the input and of the expected output. Both runs are idempotent and the two results are identical, so the expected output agrees with formatting the whole document (apart from its blank lines and body expansion, SHARED-FIX-006).
- SHARED-FIX-007, mixed gap, RH3202: same three checks.
  - Before: `} /* c */ /** d */ int _b;`.
  - Format: idempotent, identical results.
  - Ownership: a Roslyn probe (`/tmp/sa4/probe/probe.cs`) under `Parse` and `Diagnose` shows `/* c */` in the trailing trivia of `;` and the documentation comment in the leading trivia of `int`. In the attribute input, `/** c */` is in the leading trivia of `[`.
- SHARED-ATTR-026, enum, RH5517:
  - Input compiles.
  - `scripts/apply-fix.sh RH5517 /tmp/sa4/in/enum` gives exactly the example's output (today's behavior, unchanged by the run).
- Examples from the earlier draft are unchanged and were checked in `02-spec-author.md`.

## Output questions

_None._ Batch 2 answered both pending cases.

## Internal choices

- The enum example is placed under SHARED-ATTR-026 as its boundary. The alternative was a sentence only. It pins the cell that the skeptic flagged as reachable through "whatever that line begins with".
- The mixed-gap example is placed under SHARED-FIX-007 rather than repeated per rule. The alternative was one example per caller.
- RH3208 is removed from the change doc's caller list (see above). The alternative was to keep it and specify a shared-line rule for local functions, which no issue asks for and which is SHARED-AFTERBRACE's ground.

## Follow-up candidates

None new. The two in `00-lead.md` stand: the fix-side input that the issue manager adds to thoenissen/Reihitsu#2074 (now also the maintainer's answer 4B), and the structural finding from `03-skeptic.md`.
