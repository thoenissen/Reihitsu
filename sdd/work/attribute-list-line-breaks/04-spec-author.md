Role: spec author
Commit: fc4363c
Verdict: #1549: spec written; #2237: spec written

This is the amendment after the maintainer's answers 1A and 2A and the lead's rows 8–10 in `00-lead.md`. The prompt passed on those decisions. They are recorded in `00-lead.md` and are what the amendment is written on, so the prompt carried no intended fix, cause, or hoped-for verdict of its own. The change doc `sdd/changes/2026-12/attribute-list-line-breaks.md` now has `Status: Accepted`, as the lead instructed.

## thoenissen/Reihitsu#1549

### Changed requirements
- SHARED-ATTR-017 — The split fix starts each further list on a new line — **reverted to `main`**. Row 9 dropped the addendum: the exception for a specifier that holds a line break and the new RH5518 example are removed.
- SHARED-ATTR-023 — The split fix is withheld for a line break it would copy or keep in another line ending — **reverted to `main`**: title, the "line break in the target specifier" bullet, `Why:`, and its examples.
- RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006 — **reverted to `main`**: title and `Why:`. Twelve of the files now match `main` exactly. RH5514 and RH5528 keep only their lambda changes (#2237).
- `shared/attribute-targets.md` `Uses` — FMT-BREAK-068 is removed again; only the SHARED-ATTR-017 change used it.
- FMT-BREAK-068, FMT-BREAK-024, FMT-BREAK-062, FMT-BREAK-031, FMT-BREAK-063, FMT-STRUCT-028 — unchanged from 02. The formatter still writes `[method: A]⏎[method: B]` for `[method:⏎A, B]` (split, then join); only the fix stays withheld.

### Examples for the tests
As in 02, except that the SHARED-ATTR-017 RH5518 example and the changed SHARED-ATTR-023 example are gone. The RH5518 test of SHARED-ATTR-023's specifier bullet on `main` keeps its expected value (`no-fix-offered`).

### Examples checked
- SHARED-ATTR-017 and SHARED-ATTR-023: the text is identical to `main`'s (taken from `git show origin/main:`), so `main`'s tests cover it.
- The twelve rule specs: `git checkout origin/main --`. RH5514 and RH5528 were edited back by hand, and `git diff origin/main` shows no remaining hunk in their withholding requirement.

### Output questions
_None._

### Internal choices
_None._ Row 9 is the lead's decision. It is recorded in the change doc as decision 4.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Changed requirements
- SHARED-ATTR-027 — A lambda's own attribute lists are not checked — **changed (widened, row 10)**. Every rule that uses `shared/attribute-targets.md` (RH5501–RH5531) must not report a list whose parent is a lambda. This holds whatever its specifier, whether it shares its line or starts a line of its own, however many attributes it holds, and whether another of the lambda's lists names the same target. The boundary is the parent node, not the target. The `Why:` now cites SHARED-DIAG-010, and the example adds `field:`, `property:`, `event:`, `assembly:`, `module:`, `param:`, and `typevar:` lines.
- SHARED-ATTR-001 — clarified: "A rule MUST check only the lists that resolve to its target, and none of a lambda's own lists (SHARED-ATTR-027)".
- SHARED-ATTR-013, SHARED-ATTR-015, SHARED-ATTR-024 — each now has a plain pointer to SHARED-ATTR-027, no longer "a rule that uses SHARED-ATTR-027".
- SHARED-ATTR-022 — examples only. I missed this in 02: three blocks still marked a lambda's own `[A, B]` as reported by RH5514 (`class C2 { Func<int> f = {|RH5514:[A, B]|} () => 1; }`, `void O() { … }`, and the "`{` on a line above" fix example). They now use a local function: `() => { {|RH5514:[A, B]|} int L() => 1; return L(); }`, and `{|RH5514:[A, B]|} int L() => 1;` → `[A]⏎        [B] int L() => 1;`. Each example makes the same point it made before.
- `shared/attribute-targets.md` `Uses` — SHARED-DIAG-010 added.
- FMT-BREAK-027 and FMT-BREAK-062 (`line-breaks-lists-expressions.md`) — clarified. The closed list "none, `return:`, `method:`, `param:`, `typevar:`, or a specifier the compiler does not know" left out `field:` and the other known targets. It now reads "whatever its specifier — none, a known target such as `method:`, `return:`, `param:`, `typevar:`, or `field:`, or one the compiler does not know". FMT-BREAK-027's and FMT-STRUCT-029's `Why:` now say "no attribute rule reports a lambda's own lists (SHARED-ATTR-027)".
- RH5513-001, RH5514-001, RH5527-001, RH5528-001 — unchanged from 02. They already cite SHARED-ATTR-027.
- Other rule specs (RH5501–RH5504, RH5515–RH5520, RH5523, RH5524, RH5529) are unchanged. None of them names a lambda's own list, and SHARED-ATTR-001 now carries the exemption for every rule.
- Rule pages — unchanged from 02. No other RH55xx page names lambdas (`grep -il lambda documentation/rules/RH55*.md` finds only RH5513 and RH5514), and the widened exemption is a corner case, so per step 4 no page changes.

### Change doc
- `Status: Accepted`. `Affected requirements` no longer lists SHARED-ATTR-017, SHARED-ATTR-023, or the 14 rule IDs. It now adds SHARED-ATTR-001, SHARED-ATTR-015, and SHARED-ATTR-022.
- *What*: the exemption paragraph names every rule the widening reaches. The split-fix paragraph now says the fix stays withheld (SHARED-ATTR-023 unchanged), and *Unchanged* says so too.
- *Why*: it records the maintainer's earlier deferral (`index-list-lambda-attribute-line-break.md`, "D later"), which the skeptic found. It also cites a verified external fact: the ASP.NET Core docs sample `aspnetcore/fundamentals/minimal-apis/samples/7.0/WebRPauth/Program.cs`, line 68, writes `app.MapGet("/auth", [Authorize] () => "This endpoint requires authorization.");` (fetched from `dotnet/AspNetCore.Docs` main).
- *Visible output changes*: item 4 is now formatter-only, and its diagnostics and fixes are as on `main`. New item 7 covers a lambda's own list of another target (`field:`, `param:`; the other targets named), with before/after formatter output and diagnostics.
- *Decisions*: 1 and 2 are recorded as maintainer answers (OQ 1 → A, OQ 2 → A), with the answer text from `00-lead.md`. 3 is a lead rare-shape decision. 4 is the dropped addendum (row 9). 5 is the widened exemption (row 10, a lead rare-shape decision). The old internal choice "the exemption is one shared requirement" is removed.
- *Alternatives*: "keep the split fix withheld" is no longer rejected. Rejected now: the addendum's fix, the method/return-only exemption, and other targets on their own line.

### Examples for the tests
SHARED-ATTR-027 (both blocks; block 1 now covers every target), SHARED-ATTR-022 (the three rewritten blocks), and change doc item 7. Plus everything 02 listed for #2237. Tests that should keep their expected value: the RH5517, RH5518, RH5515, RH5519, RH5501, RH5503, RH5523, RH5524, and RH5529 tests, if any has a lambda's own list. I did not search the test projects for them.

### Examples checked
- **SHARED-ATTR-027 block 1** (with `class A : Attribute; class B : Attribute;` added): `compile-fixture.sh` compiles. `apply-fix.sh --diagnostics-only` for every rule RH5501–RH5531 today reports RH5501 (`s`), RH5503 (`o`), RH5513 (`a`, `b`, `m`), RH5514 (`b`), RH5515 (`p`), RH5517 and RH5518 (`f`), RH5519 (`e`), RH5523 (`v`), RH5524 (`q`), RH5527 (`r`, `u`), RH5528 (`u`), and RH5529 (`t`). After the change, none of these is reported; that change is not built yet. The spec block declares no `A`/`B`, like every block of that spec, so it is parsed only.
- **SHARED-ATTR-027 block 2**: unchanged from 02.
- **SHARED-ATTR-022 block 1**: `apply-fix.sh RH5514` gives `no-fix-offered` (LF and CRLF). `--diagnostics-only` reports the six marked lists exactly: C, C2, C3, N, O, and P.
- **SHARED-ATTR-022 "line above" example**: `apply-fix.sh RH5514` gives exactly `[A]⏎        [B] int L() => 1;`, LF and CRLF.
- **Change doc item 7**: `compile-fixture.sh` compiles. `format.sh` gives the shown *before*, and the diagnostics are RH5517 (10,28) and (11,28), RH5518 (11,28), RH5524 (12,39), and RH5523 (13,28). The *after* is not built.
- **Architecture tests** (`scripts/test.sh --project architecture`): 301 of 302 pass. The remaining failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-BREAK-068 and SHARED-ATTR-027, which have no tagged test yet; that is the test implementer's. A first run also failed `UsesListsExactlyTheReferencedRequirements` (SHARED-DIAG-010), which is now fixed.

### Output questions
_None._ Answers 1A and 2A, and rows 9 and 10, cover every case.

### Internal choices
- **The exemption is stated in SHARED-ATTR-001 and SHARED-ATTR-027, not in each rule spec.** The only rule specs that cite it are the four whose -001 text names lambdas. The alternative was to add SHARED-ATTR-027 to all 31 rule specs. That would restate a shared rule in every one, which `sdd/README.md` advises against.
- **The boundary is the parent node.** SHARED-ATTR-027 names "an `AttributeListSyntax` whose parent is the lambda expression", for any lambda kind; only a parenthesized one compiles (CS8916). The alternative was to name `ParenthesizedLambdaExpressionSyntax` only, which would leave the non-compiling simple-lambda form undecided.
- **A local function stands in for the lambda in SHARED-ATTR-022's examples**, so they still show a `{` of a lambda body still open on the line. The alternative was to delete the C2 and O lines.

### Follow-up candidates
_None new._ The FMT-BREAK-011 wording and RH5205-004 candidates are already in `00-lead.md`.

## Whole run
- Files changed in this pass: `sdd/changes/2026-12/attribute-list-line-breaks.md`, `sdd/specs/shared/attribute-targets.md`, `sdd/specs/formatter/line-breaks-attributes-accessors.md`, `sdd/specs/formatter/line-breaks-lists-expressions.md`, `sdd/specs/formatter/structural-transforms.md`, `sdd/specs/analyzer/RH55{02,04,06,08,10,12,14,16,18,20,22,26,28,31}.md` (reverted).
- `sdd/specs/README.md` and `requirement-ids.txt` are unchanged in this pass. No resource texts are changed.
- Fixtures: `/tmp/sa04/{ex1,ex1c,it7,it7f,b22a,b22b}`.
- Rows 8–10's corpus facts ("no corpus hit" for the other targets) are the lead's. I did not search Scruffy again.
- Nothing from memory was used.
