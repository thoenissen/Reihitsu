Role: spec author
Commit: fd3d225
Verdict: #1557: spec written; #1131: spec written

My prompt carried no intended fix or suspected cause. The lead handover's intake notes were treated as facts to re-check, not as verdicts.

## thoenissen/Reihitsu#1557

### Changed requirements

- FMT-BREAK-027 — Attribute lists of declarations start their own line — clarified. The normative text gains one sentence. On every owner other than a parameter, a type parameter, or a parenthesized lambda, a `param:` or `typevar:` list is an exception from the first sentence and stays on the line of the token behind it, when that token is the owner's first token behind its attribute lists (a modifier, a keyword, a type, or a name) or another `param:`/`typevar:` list. This covers a type, a delegate, a member, an enum member, a local function, and an accessor, also in an accessor list laid out over several lines. A list of another target in front of such a list still starts its own line. The old clause that left this placement unspecified is replaced by a narrower coverage clause. That clause leaves out only the case where the token behind such a list is a list of another target; see *Output questions*. The `Why:` gains the reason: one predicate of the list decides both its shape (FMT-STRUCT-029) and its placement. A new example covers type, delegate, enum member, method with modifier, local function, two such lists in a row, a list of another target in front, a comment behind, and setters in a multi-line accessor list (the issue's own `get;⏎[param: A]⏎set;` case is `R`).
- FMT-BREAK-024 — Simple auto-property accessor lists are on one line — clarified (text only). The bullet that ended "where `U`'s and `V`'s `param:` list stands in that layout is FMT-BREAK-027's to decide, which leaves it unspecified" now states the output: `[param: A] set;` and `[param: A, B] set;`.
- FMT-STRUCT-029 — The lists of one target on a parameter or a lambda are merged — clarified (text only). "On an owner other than a parameter, a type parameter, or a lambda, where the merged list ends up is not specified (FMT-BREAK-027)" now reads: FMT-BREAK-027 places the merged `param:`/`typevar:` list.

There are no new IDs and no ledger change, and no code owner changed. No change doc is written: this is a clarification of existing behavior, and the lane is tests.

### Examples for the tests

- FMT-BREAK-027: the new example block ("a `param:` or `typevar:` list stays on the line of the token behind it on any owner"). Also the inline cases in the normative text: `[param: A]⏎void M()` → `[param: A] void M()`, `[param: A]⏎set;` in an accessor list over several lines → `[param: A] set;`, and `[B] [param: A] void O()` → `[B]⏎[param: A] void O()`. The issue asks for a full-pipeline test for the accessor owner that also asserts stability on a second pass. The example's `Q` and `R` cover that.
- FMT-BREAK-024: `int U { get; [param: A]⏎set; }` and `int V { get; [param: A]⏎[param: B] set; }`, each laid out over several lines with the list on the `set` line (`[param: A] set;`, `[param: A, B] set;`).
- Do not derive a test from the mixed case under *Output questions* until it is decided.

### Examples checked

- FMT-BREAK-027, new example: I extracted both blocks from the spec text into `/tmp/sa-ex2/{in,out}`. I ran `scripts/format.sh` on a copy of `in`: the output matches `out` byte for byte apart from the final newline, which the cleanup phase removes. A second `scripts/format.sh` pass on the result formatted 0 of 1 files, so it is stable. `scripts/compile-fixture.sh /tmp/sa-ex2`: all fixtures compile.
- FMT-BREAK-027, inline cases: I formatted fixtures with `scripts/format.sh`, twice: `/tmp/sa-fx/a` (Accessor.cs, Method.cs) and `/tmp/sa-fx/b` (Owners.cs, Accessors.cs, with constructor, operator, indexer, event, field, property, typevar-on-getter, an indexer setter with a block body, `init`, `add`/`remove`). The first pass gave the outputs stated; the second pass changed nothing (`diff -r` empty). Owners not shown in the spec example behave alike, for example `[param: A] int _f;`, `[param: A] public C()`, `[param: A] int this[int i] => i;`, `[param: A] add => ...`, `[typevar: A] get => _v;`, and `[param: A] set⏎{⏎}`.
- FMT-BREAK-024 (U, V): `/tmp/sa-fx/b/Accessors.cs` `Q`/`R` gave `[param: A] set;` and `[param: A, B] set;` in a list over several lines.
- Analyzer agreement, `scripts/apply-fix.sh --diagnostics-only` on the fixtures before and after formatting. Before: RH5523 reports every `param:` list that ends its line, on methods and accessors, and RH5524 reports the second `param:` list on a method and a setter. After formatting, RH5523, RH5524, RH5513, RH5514, RH5529, RH5530, and RH5531 report nothing. So today's formatter output and the rules agree.

### Output questions

**Q1 — A `param:`/`typevar:` list followed by a list of another target, on an owner other than a parameter, type parameter, or lambda.**

The clarified FMT-BREAK-027 leaves this case out. Its first sentence (each declaration list starts its own line) and the `param:` exception (the list stays on the line of the token behind it) give different outputs here.

Input:

```csharp
class C
{
    private int _v;

    [param: A] [B] void R()
    {
    }

    [param: A]
    [B]
    void U()
    {
    }

    int T
    {
        get => _v;
        [param: A] [B, C]
        set => _v = value;
    }
}
```

Today's output (reading A), verified with `scripts/format.sh` and stable on a second pass:

```csharp
class C
{
    private int _v;

    [param: A] [B]
    void R()
    {
    }

    [param: A] [B]
    void U()
    {
    }

    int T
    {
        get => _v;
        [param: A] [B]
        [C]
        set => _v = value;
    }
}
```

Reading B: every list of another target starts its own line, so the `param:` list stands alone on its line:

```csharp
class C
{
    private int _v;

    [param: A]
    [B]
    void R()
    {
    }

    [param: A]
    [B]
    void U()
    {
    }

    int T
    {
        get => _v;
        [param: A]
        [B]
        [C]
        set => _v = value;
    }
}
```

- Why it looks wrong: `[B]` does not start its own line. That contradicts FMT-BREAK-027's first sentence for a declaration list, so two lists share a line on a declaration.
- Requirement IDs: FMT-BREAK-027, and FMT-BREAK-032 for the accessor case.
- What each reading means for the analyzers:
  - Reading A matches the rules today. RH5523 compares the `param:` list with `[B]` (same line, not reported). RH5513 compares `[B]` with `void` (not reported).
  - Reading B would need RH5523 to stop reporting. It reports `[param: A]` when the token behind it, `[B]`, is on a later line; this was verified on `[param: A]⏎[B]⏎void U()` before formatting. So reading B changes analyzer output too.
- Recommendation: reading A. Each list is placed against the token behind it by its own target, as the rules compare it (SHARED-ATTR-004), and the formatter and analyzers already agree.
- Follow-up filter facts:
  - It damages no user code; only layout differs.
  - No corpus hit: neither this repository's `src/` nor `thoenissen/Scruffy` (cloned, 988 `.cs` files) holds any `param:` or `typevar:` attribute list at all.
  - So this is a rare shape (`squad/maintainer.md`, *Rare shapes are the lead's*).
- Wording once decided:
  - Under A, the coverage clause at the end of FMT-BREAK-027 becomes: "…and the line break behind such a list is removed also when the token behind it is a list of another target, which then does not start its own line: `[param: A]⏎[B]⏎void R()` becomes `[param: A] [B]⏎void R()`." The first clause, on a list with a comment or directive between its brackets, stays.
  - The example gains `R`/`U`/`T` above.
  - Under B, the production code and RH5523 change, which is outside the tests lane.

### Internal choices

- I extended FMT-BREAK-027 instead of adding a new FMT-BREAK requirement. The placement is the same decision FMT-BREAK-027 already makes for parameters and a lambda's lists: a list naming the parameter target stays on the line of what follows. Keeping it in FMT-BREAK-027 also keeps FMT-BREAK-012/-062's cause-based pointer ("a line break behind an attribute list that FMT-BREAK-027 keeps on its owner's line") complete. The alternative was a new ID with its own `Why:`.
- The rule page is unchanged. What is reported, and how to fix it, does not change for the user.

### Follow-up candidates

- RH5523 and RH5524 also check a `param:` list on owners other than a parameter, and their specs do not say so. RH5523-001 and RH5524-001 name only the lists of a parameter, yet the analyzers report `[param: A]⏎void M()` and `[param: A]⏎set;` (RH5523) and `[param: A] [param: B] void N()` and the same on a setter (RH5524), verified with `scripts/apply-fix.sh --diagnostics-only`. SHARED-ATTR-002 does not list `param:`/`typevar:` among the specifiers that name a target off a parameter. Only SHARED-ATTR-015 mentions them in passing. This is a spec gap of existing, consistent behavior, not wrong output. No damage, no corpus hit, so it goes to the deferred register under the follow-up filter. RH5529 was not checked against two `typevar:` lists off a type parameter.

## thoenissen/Reihitsu#1131

### Changed requirements

- FMT-BREAK-027 — clarified (`Why:` only, for this issue). "The RH55xx attribute placement rules report the same shapes" is replaced by references to the shared requirements those rules apply:
  - the comparison of a list's closing bracket with the token behind it (SHARED-ATTR-004);
  - a parameter's list checked by the parameter target whatever its specifier (SHARED-ATTR-003);
  - the accessor lists of a property on one line not asked onto lines of their own (SHARED-ATTR-006).
- FMT-STRUCT-029 — clarified (`Why:` only). "The RH55xx list-shape rules decide by the same target" now cites SHARED-ATTR-015.
- `Uses` rows: `sdd/specs/formatter/line-breaks-attributes-accessors.md` gains SHARED-ATTR-003, SHARED-ATTR-004, and SHARED-ATTR-006, next to the existing -014, -018, and -027. `sdd/specs/formatter/structural-transforms.md` gains SHARED-ATTR-015.

### Examples for the tests

None. The changes are in `Why:` text and `Uses` rows; no requirement's behavior is new. The architecture tests enforce the `Uses` rows.

### Examples checked

`scripts/test.sh --project architecture` (in the timing log): 302 passed, 0 failed (SpecStructureTests, SpecConsistencyTests, RequirementCoverageTests, WorkFolderPointerTests).

### Output questions

_None._

### Internal choices

- The issue's premise has partly moved on:
  - The "lists of different targets are never merged" text is no longer in FMT-BREAK-027. The merge is FMT-STRUCT-029, the formatter's own requirement.
  - The issue's Q1 (FMT-BREAK-012) is already done, as its 2026-11-16 comment says.
  - The issue's Q2 (a line break behind a lambda's `[Obsolete]`) is superseded by the accepted change doc `sdd/changes/2026-12/attribute-list-line-breaks.md`. Under that doc, every own list of a lambda stays on its line, and FMT-BREAK-027 states that. So no lambda change is made, and no SHARED-ATTR-001 reference is added for the lambda target.
  - What remained is the `Uses` work, done as above.
  - The comments on #1131 that carry the agent footer are proposals, not maintainer clarifications (`sdd/policy.md`, *Issue intake*).
- I did not add the full list the issue proposes (SHARED-ATTR-001, -002, -003, -015, -018, -020) to the line-break spec.
  - The line-break placement depends only on the owner kind (parameter, type parameter, lambda) and on a `param:`/`typevar:` specifier, so it relies on no further target resolution.
  - The merge's targets and guards are stated by FMT-STRUCT-029 (for accessors through FMT-BREAK-032), which is the formatter's own requirement.
  - Alternative: replace FMT-STRUCT-029's own statement of targets and merge guards with references to SHARED-ATTR-001/-002/-015/-020. I rejected it because those texts are phrased for rules and code fixes (for example, the fix guard of SHARED-ATTR-020 and the `type:` rule of SHARED-ATTR-015 have a different scope). A reference would claim equivalence that has not been verified case by case.
- SHARED-ATTR-018 stays referenced only where FMT-BREAK-032 states that the code fixes' merge is not part of the phase.

### Follow-up candidates

_None._

## Whole run

- Files changed: `sdd/specs/formatter/line-breaks-attributes-accessors.md`, `sdd/specs/formatter/structural-transforms.md`.
- `scripts/test.sh --project architecture`: passed (302/302).
- Fixtures were kept outside the repository: `/tmp/sa-fx/`, `/tmp/sa-ex/`, `/tmp/sa-ex2/`, and the corpus clone in `/tmp/sa-corpus/`.
