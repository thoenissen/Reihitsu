Role: auditor
Commit: a99abecc40b0e8dddcb2a421bf7eab61d68df465
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The two issues share one mechanism and one diff, so the tables that cover the whole diff are under `Whole run`.

## thoenissen/Reihitsu#1271

### Scope

Full audit of head `a99abecc` against `origin/main` `909710e6` (confirmed with `git ls-remote`; it is the merge base, so it is merged). The diff is what the handovers describe: 6 production files, 9 test files, 1 rule page, 6 spec files, 1 change doc.

### Findings

_None._

### Requirements of the issue

| Requirement | Result |
|---|---|
| Instance 1, `Inner = { P = 1,⏎ Q = 2 }` | RH5301 on the assignment; fixed in one application |
| Instance 2, `{   P = 1,⏎ Q = 2⏎ }` | RH5301 on `P = 1`; fixed in one application |
| Instance 3, a collection inside `Inner =⏎{ … }` | RH5304 on the inner assignment; fixed in one application |
| A fix where it is safe; specs and rule page; a regression test per input | Present |
| Unreachable recursion of #1244 | Removed (decision 3) |

### Hints

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2052

### Scope

As for #1271.

### Findings

_None._

### Requirements of the issue

The issue's own example: RH5301 reports `Items = {⏎}`, `Inner = {⏎X = 1⏎}`, and `Headers = {⏎["a"] = …⏎}`, each on the assignment; the three fixes converge. The preferred layout, the new rule, and the fix withheld next to every comment are dropped or narrowed by decisions 4 and 12; the change doc names the first two under *Alternatives considered*.

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

### How it was checked

Besides tracing the code, fixtures outside the repository, all under LF and CRLF:

- **Independent oracle.** A generator wrote 350 random nestings of `new C { … }`, `Inner = { … }`, `[0] = { … }`, `L = { … }`, `new List<int> { … }`, and wrapped `{ k, v }` elements, with parts in place, off their column, on one line, in their column behind other code, behind a comma at the start of the line, and with `{` below the `=`. It computed the expected spans from the specs alone. `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, and RH5304 gave exactly these spans: 0 mismatches over 2224 expected diagnostics (both endings counted).
- **Fixes.** `scripts/apply-fix.sh` for the three rules over the same 350 files, 26 hand-written ones (directives, all comment kinds, interpolations, lambdas, raw and verbatim strings, several constructs on one line, chained creations), and 120 generated files with random comments, `#pragma`, and `#if` groups: every arm ended `fixed`, `no-diagnostic`, or `no-fix-offered`; no `not-converged`, `no-progress`, `invalid-result`, or line-ending drift. The text without whitespace is the same before and after in all 900 arms compared, so no comment, directive, or literal is lost or reordered.
- **Formatter parity.** After `scripts/format.sh`, no rule reports a file the formatter accepts. The files still reported are exactly the ones it refuses as unsupported. A second pass over the first 227 files changes nothing.
- **Cost.** 2,000 and 8,000 wrapped assignments in one creation, each with a misplaced brace, in place and as misplaced members, and 300 nested ones: the whole run, tool start included, takes 5.7 s and 8.4 s for the two sizes.
- `scripts/build.sh`: 0 warnings, 0 errors. `scripts/lane-check.sh behavior-change`: confirmed.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `IsBehindOtherCode`: code in front of a token on its line | The end line of the nearest token with text in front, against the token's start line | The formatter puts each brace, member, and element on a line of its own (FMT-BREAK-021) | Yes, also behind the last line of a verbatim string, behind a comma, and behind only the end of a comment | ok |
| `TryGetAnchorColumn`: which initializers are checked, and from where | The parent of the initializer; for an assignment, the lines of both braces | RH5301-001, RH5301-005; RH5304's own one-line condition | Yes; the parser gives an object initializer no other parent (an initializer nested in a `with` is a syntax error) | ok |
| `IsReportedAsMisplacedMember`: no second diagnostic | Outer anchor, outer braces, the member's column | The member loop of the same analyzer | The same three helpers in the same order, so both always agree; an initializer inside an exempt interpolation has an exempt outer one | ok |
| `TryGetFormatTarget`: node the fix formats | The node with the reported span, and the property the analyzer set | The analyzer's reason (RH5301-004) | Yes; a creation and an assignment never share a span, and the Fix All provider hands the property on, also to diagnostics found again | ok |
| `FindUnsupportedSyntax(formatTarget)` | The formatted node | What `FormatNodeInDocumentAsync` receives | The same node (FC-043) | ok |
| Line conditions removed from RH5303, RH5304, and `FindFirstComplexElementMisalignment` | – | `IsAlignedAt` | Covered by it; confirmed by the oracle | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| First code on its line, in its column | `InitializerLayoutAnalysisUtilities.IsAlignedAt`; called by RH5301, RH5303, and RH5304 only | One owner. `SyntaxTokenPositionUtilities.IsFirstOnLine` and `StartsLine` answer other questions: neither counts a token behind the end of a multi-line comment as first |
| Reason of an RH5301 diagnostic | `MisplacedMemberPropertyKey`: set by the analyzer, read by the fix | One owner |
| The layout itself | `ReihitsuFormatter.FormatNodeInDocumentAsync` | The fix writes no trivia of its own |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5301 assigned-initializer tests (kind, target, wrong part, depth) | RH5301-001 to -004 | A missing, extra, or moved span; other fixed text; a second iteration | Exact spans and text, LF and CRLF, one Fix All iteration | ok |
| `AMisplacedAssignmentWithAMisplacedBrace…` (two) and `TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation` | The target follows the reason | The other target gives another text | Exact text; `07-test-implementer.md` saw the last one fail with the wrong target | ok |
| Six `OneFixAllCorrects…` tests | SHARED-FIX-002 | A second iteration | `NumberOfFixAllIterations = 1`; the first member fails on `main` | ok |
| Not-reported tests | RH5301-001, RH5301-005 | Any diagnostic | `Verify` without expected spans | ok |
| `NoFix…` and below-the-`=` tests | SHARED-FIX-010, SHARED-FIX-017 | An offered fix for any marked span | `VerifyNoCodeFixIsOffered` checks spans and every diagnostic | ok |
| `…CodeInFrontTests` of RH5301 and RH5303, new RH5304 tests | SHARED-INIT-001, SHARED-INIT-002 | A silent or moved span | Exact spans and text; seen failing with the check removed (07, RH5303) | ok |
| Two cost tests | Linear analysis time | A ratio above 20 at ten times the size | `AnalysisCostVerifier`, parsing excluded | ok |
| Formatter tests | SHARED-DIAG-010 | A diagnostic on formatter output | `VerifyFormatter`, exact text | ok |

### Visible output

Every expected value the diff adds is decided: by answers 1A to 9A; by decisions 5, 6, 13, and 14, which follow an answered pattern and are recorded; or by unchanged requirements (SHARED-FIX-002, -010, -017, FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-022, FMT-INDENT-023). The rule page states 1A and 2A.

### Failure classes dismissed

- **Checked and holding:** FC-001, FC-002, FC-015 (tables above); FC-003 (one line and two lines, in the column and off it); FC-004, FC-005, FC-019, FC-020, FC-021, FC-022 (commented, directive, and literal fixtures); FC-007, FC-008, FC-009, FC-043 (fix runs, Fix All tests); FC-013 (formatted output); FC-017, FC-033, FC-034 (assertion table; both issues' inputs as written); FC-026 (the span decides the node); FC-027 (nesting, siblings, and enclosing scopes in the fixtures); FC-030 (the code around the assignment stays, RH5301-004); FC-031 (every changed summary and comment describes the new code); FC-046 (cost run).
- FC-006, FC-018, FC-023 to FC-025, FC-036, FC-045 — the change writes no syntax, renames nothing, and reads no type.
- FC-010 to FC-012, FC-016, FC-028, FC-029 — no formatter phase or entry point changes.
- FC-014 — the formatter already owns the layout (FMT-INDENT-023).
- FC-038 to FC-042 — no unsupported shape is declared, and no guard serves one.
- FC-032 — the build and the runs above are of the audited head.
- FC-035 — the expected values come from the specs, and the oracle here was written from the specs alone.
- FC-037 — not a text-only change.
- FC-044 — no guard models a computed result.
- Matrices: *Trivia in a gap*, *Parents of the handled node*, and *Cost on the analyzer path* were walked with the fixtures above, and *What stands in front of an anchor token* with the oracle. The others do not apply: no token is removed, no declaration moves, no list position is picked, no type is read, no node is built, no tab is counted, and no ordering fix is touched.

### Cost of special cases, comments, scope

No special case for a rare class in the fix. No `TODO`, no tracker number, no commented-out code. Every changed path belongs to the run; the `CreateDiagnostic` overload is decision 19, and the removed recursion is decision 3.

### Architecture findings

_None._

### Hints

- RH5301 moves from the batch fixer to `DocumentOrderFixAllProvider`, which SHARED-FIX-002 needs. The known cost of that provider for thousands of diagnostics in one document now reaches RH5301; `squad/deferred/fix-all-cost-many-constructs-per-document.md` has a sighting row for each earlier rule that made this move. The Fix All time of RH5301 was not measured here.

### Follow-up candidates

_None._
