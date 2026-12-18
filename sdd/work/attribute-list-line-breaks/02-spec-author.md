Role: spec author
Commit: 9dc9262
Verdict: #1549: spec written; #2237: spec written

I wrote the full draft on the lead's decisions 1 to 4 (`00-lead.md`, *Decisions taken*): Q1 A, Q2 A, Q3 A, Q4 A. Both issues share one change doc, `sdd/changes/2026-12/attribute-list-line-breaks.md`, with `Status: Draft`. Its `Decisions` section records the four answers as lead decisions on rare shapes. The status is left for the lead.

No message carried an intended fix or a cause. The coordinator's message passed on the lead's decisions; those are what the spec is written on.

**One correction to what Q1 showed.** In my shape-question handover, Q1's option A put the block of `b = [A] (int x) => { ... }` under the `[`. FMT-INDENT-028, which this run leaves unchanged, anchors a lambda's block at its `(`, explicitly not at an attribute list in front of it. So the braces stand under `(`: four columns further right than Q1 showed (column 31, not 27). That position is decided by an unchanged requirement, not by the decision. The change doc and FMT-BREAK-027 show the correct column.

## thoenissen/Reihitsu#1549

### Changed requirements
- FMT-BREAK-068 — Line breaks behind `[`, around the target's colon, and in front of `]` are joined — added (in `formatter/line-breaks-attributes-accessors.md`)
- FMT-BREAK-024 — Simple auto-property accessor lists are on one line — clarified: the FMT-BREAK-068 join is named among the joins that do not count, with `int S { [return:⏎A] get; set; }`
- FMT-BREAK-062 — a parameter's attribute lists joined onto its line do not wrap its list — changed, third bullet: a line break behind `[` or in front of `]` counts only where a comment keeps it; the ones FMT-BREAK-068 joins do not count
- FMT-BREAK-031, FMT-BREAK-063 — the new join is added to their lists of joins — pointer only
- FMT-STRUCT-028 — A declaration's attribute list holds one attribute — changed: a line break in the specifier goes into every created list, and FMT-BREAK-068 removes it (also lambdas, see #2237)
- SHARED-ATTR-017 — The split fix starts each further list on a new line — changed: a specifier gap that holds a line break is written as `name: ` (nothing in front of the colon, one space behind it); new RH5518 example
- SHARED-ATTR-023 — the split fix is withheld for a line break in another line ending (retitled) — changed: the "line break in the target specifier" bullet is deleted; the RH5518 example now shows the fix offered for a line break between attributes
- RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006 — title ("for a line break in another line ending") and the sentence in `Why:` — clarified, no behavior of their own

### Examples for the tests
FMT-BREAK-068 (both examples), FMT-BREAK-024 (the `int S { [return:⏎A] get; set; }` case in the text), FMT-BREAK-062 (the third-bullet cases `void P([⏎A] int a, int b)`, `void P([A⏎] int a, int b)`, and `void P([ // c⏎A] int a, int b)`), SHARED-ATTR-017 (the new RH5518 example), and SHARED-ATTR-023 (the changed RH5518 example). The RH5514 example under Q4 of the change doc gives a test of the shared split through a method rule.

### Examples checked
- **FMT-BREAK-068 example 1 (input and output).** `compile-fixture.sh` says both compile. `format.sh` on the input today differs from the spec output only in the joined gaps: `M`, `N`, `K`, `L`, `U`, `P`, `S`, `T`. Every other line matches. `format.sh` on the output today leaves it unchanged, including `int S { [return: A] get; set; }` and `[param: A] (int x) => x`. Two passes give the same result.
- **FMT-BREAK-068 example 2 (the other side).** Both blocks compile. `format.sh` on the input today gives exactly the spec output.
- **SHARED-ATTR-017 new RH5518 example.** `apply-fix.sh --diagnostics-only RH5518` reports both lists at the marked spans. `apply-fix.sh RH5518` today gives `no-fix-offered`, which is expected because the fix is not built. The block is parsed only: `A` and `B` are not declared, as in every example of that spec.
- **SHARED-ATTR-023 changed example.** The text is unchanged from `main`, where it already showed the fix offered.

### Output questions
_None._ All four were decided by the lead.

### Internal choices
- **The specifier is written as `name: ` when it holds a line break.** SHARED-ATTR-017 writes a gap of the specifier that holds a line break as nothing in front of the colon and one space behind it. A gap without a line break keeps its whitespace. That keeps `[method:A, B]` → `[method:A]` as today. Alternative: normalize every specifier, which would change today's fix output for specifiers written on one line.
- **The gaps FMT-BREAK-068 joins.** The requirement names four gaps: behind `[`, between the target name and its colon, behind the colon, and in front of `]`. A line break between two attributes, or inside an attribute, is left to other requirements. On a declaration it is dropped by the split; on a parameter it is kept. This is the boundary of decision 3.
- **The column of a comment-held line is not specified.** FMT-BREAK-068 says only that the indentation phase decides it. I did not tie it to FMT-INDENT-034, because a parameter list aligns its lines differently.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Changed requirements
- FMT-BREAK-027 — Attribute lists of declarations start their own line — changed. Every own list of a parenthesized lambda (an `AttributeListSyntax` whose parent is the lambda) stays on the lambda's line, whatever its target and body. The "unspecified" clause for other targets is deleted. The `Why:` and a lambda example are added. The example's other side is a local function's list, which starts its own line.
- FMT-BREAK-013 — A multi-line element splits its list — changed: the sentence about the line break behind a lambda's list is replaced by "a lambda's own lists do not make it span several lines: `P([A] (int x) => x, 1)` stays on one line"
- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — changed: the lambda exception paragraphs (four paragraphs plus two bullets), the maintainer-decision sentence in `Why:`, and the two lambda-exception examples are deleted. The first example's `this[[A] (int x) => x,⏎1]` now becomes `this[[A] (int x) => x, 1]`.
- FMT-BREAK-062 — changed: the two bullets about a lambda's own list are merged into one paragraph, under which every target stays on the lambda's line. `M([A]⏎(int a) => a, y)` and `M([return: A]⏎…)` now stay on one line. One `Why:` sentence is added, and the lambda example's output is updated.
- FMT-STRUCT-029 — the lists of one target on a parameter or a lambda are merged (retitled) — changed: a lambda's own lists are merged by target. No specifier and `method:` name the method target; `return:` names the return value. A sentence is added to `Why:`, and a new lambda example.
- FMT-STRUCT-028 — changed: a lambda's lists are never split (FMT-STRUCT-029). This replaces "leaves the attribute lists of a lambda unspecified".
- SHARED-ATTR-027 — A lambda's own attribute lists are not checked — added (used by RH5513, RH5514, RH5527, RH5528)
- SHARED-ATTR-013 — a pointer to SHARED-ATTR-027 — clarified
- SHARED-ATTR-024 — examples only: the lambda lists are replaced by local functions inside lambda blocks; the text says "such as the list of a local function in a lambda's block"
- RH5513-001, RH5514-001, RH5527-001, RH5528-001 — changed: a lambda's own list is not checked (SHARED-ATTR-027). The lambda lines in the examples are now unmarked, and one sentence is added to each `Why:`.
- Rule pages `documentation/rules/RH5513.md` and `RH5514.md`: "and lambdas" is removed from what the rule reports, and one sentence says a lambda's attributes stay on its line. The RH5527 and RH5528 pages do not mention lambdas and are unchanged.

### Examples for the tests
FMT-BREAK-027 (the lambda example), FMT-STRUCT-029 (the lambda example), FMT-BREAK-062 (the changed lambda example), FMT-BREAK-013 (the `P([A] (int x) => x, 1)` sentence), FMT-BREAK-014 (`var v = this[[A] (int x) => x,⏎1]`), SHARED-ATTR-027 (both blocks), SHARED-ATTR-024 (the three rewritten blocks, at C# 10 and C# 11), and RH5513-001, RH5514-001, RH5527-001, RH5528-001 (the unmarked lambda lines). Items 5 (RH5111, RH3202) and 1 to 2 of the change doc give the code-fix and diagnostic outputs.

These existing tests pin today's lambda layout or the withheld split fix. The test implementer should check them: `IndexListLambdaAttributeLineBreakTests`, `IndexListLambdaAttributeSurroundingConstructTests`, `IndexListElementJudgedAsThePhaseLeavesItTests`, `AttributeListStructuralFinalOutputTests`, `NonVerbatimInterpolationLineBreakTests`, `LongExpressionCostTests` (all in `Reihitsu.Formatter.Test`), and the RH5513, RH5514, RH5518, RH5527, RH5307, and RH5205 analyzer tests. I found them with `rg`; I have not run them.

### Examples checked
- **FMT-BREAK-027 lambda example.** Both blocks compile. `format.sh` on the input today differs from the spec output only in the lambda lines `a`, `b`, `r`, `s`, `P(...)`, and `w`. `k` and `L` match. The block column of `b` follows FMT-INDENT-028, which is unchanged; the other lines were checked against `format.sh` on the same code without the lists, which gives `P(...)` on one line and the blank lines shown. Two passes are idempotent.
- **FMT-STRUCT-029 lambda example.** Both blocks compile. `format.sh` on the output today differs only in the lambda lines, which it splits today.
- **FMT-BREAK-062 lambda example.** Both blocks compile. `format.sh` on the output today differs only in the `M([A] …)` and `M([return: A] …)` lines.
- **FMT-BREAK-014 first example.** The `var v` pair compiles. `format.sh` on the input today differs from the spec output only in `var v`. The other first example of FMT-BREAK-014 (unchanged) is parsed only, with CS0103 `m` and CS0246 `List<,>`, which `main` has as well.
- **SHARED-ATTR-027.** `apply-fix.sh --diagnostics-only` for RH5513, RH5514, RH5527, RH5528, and RH5524. Block 2 matches its marks today: RH5513 on the local function's `[A]`, RH5524 on `[B]`. Block 1 is reported today on the lambda lines, which is the change; it is not built yet.
- **SHARED-ATTR-024.** `apply-fix.sh --diagnostics-only RH5513|RH5527 --lang-version 10` and `11`: all three blocks match their marks and the stated language versions. `compile-fixture.sh` on the same code with `class A : Attribute { }` compiles apart from the C# 12 feature of the declaration form I used first. The spec blocks declare no `A`, as before, so they are parsed only.
- **RH5513-001, RH5514-001, RH5527-001, RH5528-001.** `apply-fix.sh --diagnostics-only` reports every marked span today, plus the now-unmarked lambda lines, which is the change.
- **Architecture tests** (`scripts/test.sh --project architecture`): 301 of 302 pass. The one failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-BREAK-068 and SHARED-ATTR-027, which have no tagged test yet. The test implementer adds those tests. The second run was made without the timing-log prefix.

### Output questions
_None._

### Internal choices
- **One shared requirement for the exemption.** SHARED-ATTR-027 states it once and is used by the four rules of the method and return-value targets. It is not built into SHARED-ATTR-001 or 013 for every rule. A `[field: A]` on a lambda, which the compiler warns about, keeps its rule's behavior. Alternative: exempt lambdas for every attribute rule, which would change other rules' diagnostics without a decision.
- **FMT-BREAK-014's two lambda-exception examples are deleted.** They showed only the deleted exception. The first example still shows a lambda in an index list. Alternative: rewrite them for the new output, where they would test nothing specific to this requirement.
- **No RH5513 or RH5527 requirement of their own.** The exemption is referenced from RH5513-001 to RH5528-001, following the rule that a shared rule is referenced, not restated.
- **RH5205-004 is left unchanged** (no fix for a lambda with an attribute list). Its reason still holds: the lambda's column depends on the code in front of it on its line.
- **Merging across `method:` and no specifier.** On a lambda, FMT-STRUCT-029 treats the two as one target (`[A] [method: B]` becomes `[A, B]`), as SHARED-ATTR-015 already treats a declaration's lists. This follows decision 2 ("lists of one target are merged").

### Follow-up candidates
- `line-breaks-lists-expressions.md`, FMT-BREAK-011 text: "The opening parenthesis of a parenthesized lambda is the lambda's first token unless a modifier or a return type stands in front of it". An attribute list in front of it also makes `[` the first token. That is a wording gap, not a behavior difference, and I did not change it because it is outside this run's requirements. No user code is damaged, and there is no corpus hit (rare). It is a wording point for the lead, not a behavior candidate.

## Whole run

- Files changed: `sdd/changes/2026-12/attribute-list-line-breaks.md` (new), `sdd/specs/formatter/{line-breaks-attributes-accessors,line-breaks-lists-expressions,line-breaks,structural-transforms}.md`, `sdd/specs/shared/attribute-targets.md`, `sdd/specs/analyzer/RH55{02,04,06,08,10,12,13,14,16,18,20,22,26,27,28,31}.md`, `sdd/specs/requirement-ids.txt` (FMT-BREAK-068 and SHARED-ATTR-027 added in sorted order), `documentation/rules/RH5513.md`, `documentation/rules/RH5514.md`.
- `sdd/specs/README.md` is unchanged: no code owner is added or removed.
- No resource texts are changed: no diagnostic message or fix title changes.
