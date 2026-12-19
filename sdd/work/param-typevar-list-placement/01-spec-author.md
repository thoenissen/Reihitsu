Role: spec author
Commit: 22f556a
Verdict: #1557: change doc written; #1131: spec written

The prompt carried no intended fix or suspected cause beyond the maintainer answers recorded in `00-lead.md`, which this draft carries out.

Change doc: `sdd/changes/2026-12/param-typevar-lists-on-declarations.md` (`Status: Draft`), covering both issues. It reverses the decision *A `param:` or `typevar:` list keeps the parameter shape on every owner* of `sdd/changes/2026-11/attribute-list-structural.md` (on `main` before this run) and replaces the first pass's placement statements.

## thoenissen/Reihitsu#1557

### Changed requirements

- FMT-BREAK-027 — Attribute lists of declarations start their own line — changed: a `param:`/`typevar:` list on a type, delegate, member, enum member, local function, or accessor in an accessor list over several lines starts its own line, and the declaration starts its own line behind it; the node the list is attached to decides the placement, not the specifier. The first pass's exception (stay on the line of the token behind it, gap decided by the list in front) and its two examples are removed; one new example replaces them. The `unspecified` clause for such lists is gone.
- FMT-BREAK-032 — The attribute lists of an accessor follow its accessor list's layout — changed: over several lines every accessor list is split, `param:`/`typevar:` included, and none is merged; on the declaration's line, unchanged (merged by target, `param:` included). Example replaced.
- FMT-STRUCT-028 — A declaration's attribute list holds one attribute — changed: the `param:`/`typevar:` exception is removed; such a list is split. New example.
- FMT-STRUCT-029 — The lists of one target on a parameter or a lambda are merged — changed: the paragraph merging `param:`/`typevar:` lists on every owner is replaced by "on every other owner no list is merged, whatever its specifier"; the "never split on any owner" clause and the "FMT-BREAK-027 places the merged list" sentence are removed; Why rewritten; last example replaced.
- SHARED-ATTR-028 — A `param:` or `typevar:` list on another owner is not checked — added (ledger updated).
- RH5523-001, RH5524-001, RH5529-001 — changed: such a list on a non-parameter / non-type-parameter owner is not reported; one negative example each; `Uses` gains SHARED-ATTR-028.
- FMT-BREAK-024 — clarified (example only): the sentence on line breaks the phase removes "behind a `param:` or `typevar:` list, or between two lists it merges" is removed (no such removal happens in a layout over several lines any more); `U`/`V` now read `[param: A]⏎set;` and `[param: A]⏎[param: B]⏎set;`.
- FMT-BREAK-068 — pointer only: reverted to `main`'s sentence plus "whatever the list's specifier".
- FMT-PIPE-034 — example only: the setter in an accessor list over several lines (`Q`) is dropped, since nothing is merged there any more; the example keeps `P` on the declaration's line.
- SHARED-ATTR-015 — pointer only: names SHARED-ATTR-028.
- `sdd/formatter-architecture.md`, `StructuralTransformPhase` row: the clause "and of `param:`/`typevar:` lists on any non-accessor owner" is removed (decisions column only; guard column untouched).

Rule pages under `documentation/rules/` are left alone: the normal case of RH5523, RH5524, and RH5529 (lists of a parameter or type parameter) does not change, and no page mentions a `param:`/`typevar:` list on another owner.

### Examples for the tests

FMT-BREAK-027 (new example), FMT-BREAK-032 (new example), FMT-STRUCT-028 (new `param:`/`typevar:` example), FMT-STRUCT-029 (replaced last example), FMT-BREAK-024 (`U`, `V` in the second bullet), FMT-PIPE-034 (reduced example), SHARED-ATTR-028, RH5523-001, RH5524-001, RH5529-001 (new negative examples). The change doc's section 5 lists code-fix outputs: RH5412 (and RH5413–RH5416, RH5418, same base), RH5417, RH7101.

Facts for the test implementer, not a plan: these test files hold a `param:` or `typevar:` list today — `ParamAndTypevarListOnOtherOwnerPlacementTests.cs`, `RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests.cs`, `RH5513MethodAttributesMustFollowPlacementRulesFormatterTests.cs`, `AttributedAccessorListInsideJoinTests.cs`, `AttributeListStructuralFinalOutputTests.cs`, `AttributeListStructuralTransformTests.cs`, `AccessorAttributeMergeCommaTests.cs`, `NoElasticPhaseOutputTests.cs`, `RH5524…AnalyzerTests.cs`, `RH5529…AnalyzerTests.cs`, `RH5529…FormatterTests.cs`, `TypeParameterSplitAttributeListSinglePassTests.cs`, `AttributeTargetUtilitiesTests.cs`, and others (`rg -l "\[(param|typevar): " tests`); which of them assert an owner other than a parameter, type parameter, or lambda was not checked.

### Examples checked

Fixtures under `/tmp/ptv/` (outside the repository). "Proxy" = the same input with `return:` in place of every `param:`/`typevar:` list of a non-parameter owner, formatted today; `return:` lists already get the layout the answers give.

- FMT-BREAK-027 — `compile-fixture.sh`: input and output compile. `format.sh` today: differs from the output exactly in the eight `param:`/`typevar:` placements (the change); every other line, including `void M([param: B] int a)` and `int P { get; [param: A] set; }`, matches. Proxy: matches the output (only the file's final newline differs, which the cleanup phase removes); second pass stable.
- FMT-BREAK-032 and FMT-BREAK-024 (`U`, `V`) — one fixture (`P`, `R`, `S`, `U`, `V`): compiles; today differs only in `S`, `U`, `V`'s accessor lists (the change); `P`, `R` match; proxy matches the output.
- FMT-STRUCT-028 and FMT-STRUCT-029 — one fixture (`M`, `N`, `O`): compiles; today keeps `[param: A, B] [typevar: F, A] …` and `[param: A,⏎B] void N()` (the change); the parameter lists `[param: A, B] int a` match; proxy matches the output.
- FMT-PIPE-034 — `P` alone, part of the FMT-BREAK-032 fixture: matches today.
- SHARED-ATTR-028, RH5523-001, RH5524-001, RH5529-001 — fixtures compile; `apply-fix.sh --diagnostics-only` today reports, besides the marked parameter and type-parameter lists, every `param:`/`typevar:` list on `D`, `M`, `N`, and the setter (the change, not built); the marked spans are reported today as marked.
- Change doc sections 1–5 — "before" blocks are today's `format.sh` / `apply-fix.sh` output; "after" blocks checked by proxy (sections 1–3, RH5412, RH5417, RH7101). RH3202, RH3203, RH3207, RH3208, RH5110, RH5404 fixes run on such declarations leave the attribute lists as written.
- `scripts/test.sh --project architecture`: 301 passed, 1 failed — `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-ATTR-028 has no covering test yet (expected until the test implementer runs). Spec structure, `Uses`, ledger, and work-folder pointer checks pass.

### Output questions

_None._ Answers 1A–4A decide every listed formatter and RH5523/RH5524 output. Two outputs the answers do not name follow from them:
- RH5529 on a `typevar:` list of a type or method: answered pattern of 4A/2A (reporting it would ask for a merge the formatter takes back under 2A); recorded in the change doc's `Decisions` for the lead to confirm and record in `00-lead.md`.
- The code-fix outputs of section 5 (RH5412-family, RH5417, RH7101) follow the formatter's output that those fixes format through; their own requirements are unchanged.

### Internal choices

- SHARED-ATTR-028 forbids every rule of `shared/attribute-targets.md` from reporting such a list, not only the parameter and type-parameter rules — this keeps the owner-target rules (RH5513 etc.) at today's behavior, so an implementation that resolves such a list to its owner's target cannot start reporting it. Alternative: scope it to the parameter/type-parameter rules and leave other rules unspecified.
- One change doc for both issues (#1131 changes only references).
- FMT-BREAK-024's sentence on line breaks removed "afterwards" deleted rather than reworded, since no such removal remains.
- `structural-transforms.md` `Uses` drops SHARED-ATTR-015 (added by the first pass for a Why sentence this change removes); `line-breaks-attributes-accessors.md` keeps SHARED-ATTR-003/-004/-006 and adds -028.
- The deferred entries `param-and-return-accessor-attribute-lists-share-a-line` and `rh5523-param-list-on-other-owners-unspecified` are not touched; `00-lead.md` decision 8 deletes them at publish.

### Follow-up candidates

- No attribute rule reports a `param:` or `typevar:` list on a declaration that shares its line with the declaration or holds several attributes (`[param: A] void M()`, `[param: A, B]⏎void M()`), while the formatter now rewrites both. By P11 this is a new-rule candidate, not a formatter question (the list names no target of the owner's rules). No damage. Corpus: no hit in `src/` (`rg "\[\s*(param|typevar)\s*:" src`); `thoenissen/Scruffy` not checked here (GitHub code search returned 0 hits, which I do not trust as evidence) — treat as rare unless the lead finds a file.

## thoenissen/Reihitsu#1131

### Changed requirements

No requirement of its own. Its `Uses` work stays as the first pass left it, with one addition and one removal: `line-breaks-attributes-accessors.md` lists SHARED-ATTR-003, -004, -006, -014, -018, -027, and now -028, each referenced from FMT-BREAK-027's Why; `structural-transforms.md` no longer lists SHARED-ATTR-015 (see #1557, internal choices). The issue's Q2 (lambda lists) is on `main` already.

### Examples for the tests

None.

### Examples checked

Covered by the architecture run under *Whole run*.

### Output questions

_None._

### Internal choices

See #1557.

### Follow-up candidates

_None._

## Whole run

- `SQUAD_ROLE=spec-author REIHITSU_TIMING_LOG=… scripts/test.sh --project architecture`: 301 passed, 1 failed (SHARED-ATTR-028 uncovered, expected).
