Role: spec author
Commit: e0c17c0
Verdict: #1557: change doc written (amended, `Status: Accepted`); #1131: nothing to amend

The prompt carried no intended fix, suspected cause, or hoped-for verdict; it named decisions 12 and 13 of `00-lead.md`, which this amendment carries out. The maintainer statements quoted as background agree with answers 1A–4A, on which the change doc already rests.

## thoenissen/Reihitsu#1557

### Changed requirements

- RH5523-001, RH5524-001 — changed wording (decision 12): "MUST NOT report a `param:` list attached to a node that is neither a parameter nor a type parameter". Before, "not a parameter", which wrongly took in a `param:` list on a type parameter, which both rules keep reporting.
- RH5529-001 — changed wording (decision 12): "a `typevar:` list attached to a node that is neither a parameter nor a type parameter". Before, "not a type parameter".
- SHARED-ATTR-028 — wording: the sentence "A list attached to a parameter or a type parameter is checked by its owner's target whatever its specifier (SHARED-ATTR-003)" is replaced. It now says such a list is not exempted, whatever its specifier, and that SHARED-ATTR-003 resolves the owner's lists that have no specifier, a specifier of SHARED-ATTR-002, or the specifier naming the owner's own target. SHARED-ATTR-003 itself is unchanged.
- FMT-BREAK-027 — example extended (decision 13): method `V`, `[param: A]⏎⏎void V()`, keeps the list and the blank line on lines of their own. The example's lead sentence now says so (FMT-BREAK-030). In the Why, "check a parameter's list by the parameter target whatever its specifier" becomes "check the lists of a parameter by the parameter target", because it overclaimed for a crossed specifier.
- Change doc `sdd/changes/2026-12/param-typevar-lists-on-declarations.md`:
  - `Status: Accepted`, as the lead instructed.
  - Section 1 gains `V` in input, before (`[param: A] void V()`), and after, plus one sentence on the blank line.
  - Section 5 gains these code-fix outputs:
    - RH5417 on a method;
    - RH5408;
    - RH5401;
    - RH5419;
    - RH5404 with the list on a line of its own.

    The existing RH5417 bullet is now titled "on a setter". The closing paragraph is corrected: RH5404 and RH5417 leave the lists as written only when the lists already share the declaration's line. The list of fixes that leave them as written in both placements is RH3202, RH3203, RH3207, RH3208, RH5105, RH5108, RH5109, RH5110, and RH5113.
  - The sentence "The inputs compile" now reads "once the attribute classes they use are declared". The doc's blocks do not declare `A`, `B`, `F`, or `R`.
  - A new decision, *A crossed specifier on a parameter or a type parameter keeps today's diagnostics*, records decision 12 (rare shape, the lead's) with its input and diagnostics.

Rule pages: left alone. The normal case of RH5523, RH5524, and RH5529 does not change.

### Examples for the tests

- FMT-BREAK-027: the extended example, with method `V`. It replaces the old output pinned by `ParamAndTypevarListOnOtherOwnerPlacementTests.BlankLineBehindAParamListIsRemovedWithTheLineBreak`.
- Change doc section 5: the new code-fix outputs for RH5417 (method), RH5408, RH5401, RH5419, and RH5404, plus the unchanged same-line cases of RH5404 and RH5417 named in its closing paragraph.
- Change doc decision *A crossed specifier …*: its input with today's diagnostics, which stay. Pin them so the implementation of SHARED-ATTR-028 cannot drop them.
- The earlier examples (`01-spec-author.md`) stand.

### Examples checked

Fixtures are under `/tmp/amend/`, outside the repository. "Proxy" means the same input with `return:` in place of each `param:`/`typevar:` list on a non-parameter owner, which today's formatter lays out as the answers require.

- **FMT-BREAK-027 (extended example):**
  - `compile-fixture.sh`: the input and the output both compile.
  - `format.sh`, two passes: stable.
  - Today's output differs from the spec's output only in the `param:`/`typevar:` placements, including `V`, where today gives `[param: A] void V()` with the blank line removed. It also lacks the final newline (cleanup).
  - The proxy, mapped back, equals the spec's output except for the final newline.
  - The spec blocks were extracted and diffed against the fixture files: identical.
- **Change doc section 1:** blocks extracted from the doc. Formatting the input today gives the doc's "before" exactly, apart from the final newline. The proxy gives "after". Both stable on a second pass. The input parses but compiles only with `A`, `B`, and `R` declared, as the reworded sentence states.
- **Change doc section 5:** each fixture was run with `apply-fix.sh <rule>` under LF and CRLF, in a `param:` variant and a `return:` proxy variant (`class A : Attribute;`, members inside `class C`). Every run was `fixed` in 1 iteration, with no `invalid-result` or `line-ending-drift`. The `param:` output is the doc's "before" and the proxy output its "after":
  - RH5408: `[param: A] int P { get; set; }` / `[param: A]⏎int P { get; set; }`.
  - RH5401: `[param: A] int P => 1;` / `[param: A]⏎int P => 1;`.
  - RH5419: `[param: A] int this[int i] => i;` / `[param: A]⏎int this[int i] => i;`.
  - RH5404: `[param: A] class D⏎{…}` / `[param: A]⏎class D⏎{…}`.
  - RH5417 (method): `[param: A] void M()⏎{…}` / `[param: A]⏎void M()⏎{…}`.
  - RH5417 and RH5404 with `[param: A, B] [param: A]` on the declaration's line: the lists stay as written in both variants.
  - RH3207 on a finalizer, in both placements: the lists stay as written.
  - RH3202, RH3203, RH3208, RH5105, RH5108, RH5109, RH5110, and RH5113 in both placements: taken from the skeptic's runs, not re-run here.
- **Crossed-specifier decision:** the fixture compiles. `apply-fix.sh --diagnostics-only` reports RH5523 at (13,12) (`U`), RH5524 at (6,20) (`T`'s `[param: B]`), and RH5529 at (8,25) (`a`'s `[typevar: B]`); `b`'s list is not reported. This matches the decision text.
- **RH5523-001, RH5524-001, RH5529-001, SHARED-ATTR-028:** only the wording changed. The examples are unchanged, and the first pass checked them.

### Output questions

_None._ Decision 12 is the lead's (rare shape) and decision 13 follows answers 1A–3A.

### Internal choices

- **Where decision 12 is recorded:** in the change doc's `Decisions` section, with SHARED-ATTR-028's wording leaving crossed specifiers outside the exemption. Alternative: add a sentence and an example to SHARED-ATTR-003 stating that a crossed specifier resolves to the target it names. That would specify today's behavior as a clarification and need a covering test.
- **The blank-line case is an extension of FMT-BREAK-027's existing example,** referencing FMT-BREAK-030, not a new requirement. It follows from FMT-BREAK-027 together with FMT-BREAK-030.
- **The FMT-BREAK-027 Why overclaim is fixed in this amendment,** although neither row names it. It is the same statement decision 12 corrects in SHARED-ATTR-028.

### Follow-up candidates

_None_ beyond those already recorded in `00-lead.md`.

## thoenissen/Reihitsu#1131

Nothing to amend: decisions 12 and 13 concern #1557. Its `Uses` rows are unchanged. `line-breaks-attributes-accessors.md` now references FMT-BREAK-030, which shares the phase's prefix; the architecture run's `Uses` checks pass.

## Whole run

- `SQUAD_ROLE=spec-author REIHITSU_TIMING_LOG=… scripts/test.sh --project architecture`: 301 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, because SHARED-ATTR-028 has no covering test yet. This is expected until the test implementer runs. The spec-structure, `Uses`, ledger, and work-folder pointer checks pass.
