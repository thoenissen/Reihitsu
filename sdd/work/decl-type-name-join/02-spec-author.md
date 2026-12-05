Role: spec author
Commit: 8a0dc53
Verdict: #1829: change doc written; #2102: change doc written

One change doc covers both issues, because they share one cause: the line-break phase left the gap behind a declaration's type unjoined. The spec diff below is shared, and the section for thoenissen/Reihitsu#2102 points to the section for thoenissen/Reihitsu#1829. The draft follows the maintainer's batch-1 answers recorded in `00-lead.md`: 1A, 2A, 3A.

## thoenissen/Reihitsu#1829

### Changed requirements

- FMT-BREAK-056 — A declaration's type and the name it declares are joined — added.
- FMT-BREAK-057 — The keyword of a delegate, an event, or an operator head joins the token behind it — added.
- FMT-SPACE-021 — One space between a type or pattern and the name it declares — changed. It now also covers the return type of a method, a local function, a delegate, and an operator, and the type of a property, an indexer, and an event with an accessor list. The sentence that left these unspecified is removed, and a second example is added.
- RH5419-004 — The fix is withheld where the indexer cannot be put on one line — changed:
  - "a line break in front of `this` that the formatter keeps" is removed from the causes.
  - A bare line break between the type and `this`, or between the type and the explicit interface specifier, is now listed as not withholding the fix (FMT-BREAK-056).
  - In the withheld example, the `int⏎this[decimal …]` entry becomes `int // note⏎this[decimal …]`.
  - A new example shows the fix offered for `int⏎this[…]` and `int⏎I.this[…]`.
- FMT-BREAK-015 — clarified:
  - FMT-BREAK-056 joins the owner list (`N(out int⏎x)`, `(int⏎c, int d) = t`).
  - Parameters and tuple elements of a tuple type stay FMT-BREAK-015's.
- FMT-BREAK-031 — clarified: FMT-BREAK-056 and FMT-BREAK-057 are added to the list of joins.
- FMT-BREAK-041 — clarified: the `Why:` sentence about the `foreach` loop variable, the example caption, and the example output (`foreach (var y in xs)`) now say that FMT-BREAK-056 joins that gap.
- FMT-BREAK-048 — clarified: the range variable's type-and-name gap is FMT-BREAK-056's.
- FMT-STRUCT-021 — examples only, plus the `Why:` wording: the field split still repeats the line break behind the type, and the line-break phase now joins it in every field. The example output is joined, and `FMT-INDENT-034` is dropped from the `Uses` row because it is no longer referenced.
- `Uses` rows:
  - `line-breaks.md` gains FMT-SPACE-021, FMT-SPACE-024, FMT-STRUCT-021, and FMT-UNSUP-010.
  - `horizontal-spacing.md` gains FMT-BREAK-056.
  - `structural-transforms.md` gains FMT-BREAK-056.
  - `RH5419.md` gains FMT-BREAK-056.
- Ledger: FMT-BREAK-056 and FMT-BREAK-057 are inserted after FMT-BREAK-055.
- Change doc: `sdd/changes/2026-12/declaration-head-joins.md`, `Status: Draft`. Its *Decisions* section records 1A, 2A, 3A, and the two choices taken under the standing instruction (see *Internal choices*).
- `sdd/formatter-architecture.md`: the `LineBreakPhase` row's *Decisions it owns* now names the two new joins and says that a comment keeps the gap apart instead of refusing the input. The guard column is unchanged.
- Rule pages: none changed. RH5419 only stops withholding its fix in a corner case, and the formatter behavior has no rule page (`spec-author.md`, step 4).

### Examples for the tests

- FMT-BREAK-056: all four examples.
  1. The main example covers every declaration kind.
  2. The boundary example covers the first declarator, a designation behind `o is { }`, and `int?⏎n`, which also needs FMT-SPACE-021.
  3. The comment example is left unchanged.
  4. The property and field-split example.
- FMT-BREAK-057: its example (`delegate`, `event`, `operator⏎-`, `implicit⏎operator⏎int`).
- FMT-SPACE-021: the new member example (`int?I.M()`, `int[]P`, `int[]this`, `Action?E`, `C?operator`, `(int, int)L()`, `delegate int?D()`).
- RH5419-004: the new "does not withhold" example, and the changed withheld entry `int // note⏎this[decimal …]`.
- FMT-STRUCT-021: the changed example, whose output is now joined. The same output holds for the RH7101 fix.
- Code-fix results listed in the change doc: RH3202 (method head joined, and `int? Find()` spaced), RH7101, RH5419, and RH5401.
  - RH5401: `int⏎P⏎=> 1` is withheld today. After the change it should be offered and give `int P => 1;`. This is predicted from RH5401-004's text, which withholds only for a wrapped expression; the RH5401 spec is not changed.

### Examples checked

Each example was written as its own fixture under `/tmp/sa/` (`ex/`, `cd/`, `sp2/`, `st*/`, `r19*/`, `x41/`). The checks were `scripts/compile-fixture.sh`, `scripts/format.sh` on a copy, and `scripts/apply-fix.sh` for the code fixes.

- FMT-BREAK-056 and FMT-BREAK-057:
  - Every input and every output compiles.
  - Each output stays unchanged under today's formatter, so the parts the join does not touch match the requirements this run leaves unchanged. In the main example, the blank line in front of `var q` was added after this check showed it.
  - Each input differs from its output under today's formatter only at the gaps the new requirements join. Diffs: `ex/o00` against `ex/b01`, `ex/o02` against `ex/b03`, `ex/o05` against `ex/b06`, `ex/o07` against `ex/b08`.
  - The comment example (`ex/b04`) is unchanged today.
- FMT-SPACE-021 new example (`sp2`):
  - Input and output both compile.
  - Today the input stays unchanged (`int?Get()` and the like keep no space), which confirms the visible change.
  - The output stays unchanged.
- FMT-BREAK-041 changed example output (`x41`): stays unchanged today.
- FMT-STRUCT-021 changed example output (`st1`): stays unchanged today.
- RH5419:
  - `r19` (`int // note⏎this[...]`) compiles, and today `apply-fix.sh RH5419` gives `no-fix-offered`, which matches the example.
  - `r19b` (`int⏎this[...]` and `int⏎I.this[...]`) compiles, and today gives `no-fix-offered`. The example shows the result after the change, which is not built yet. The output block is a one-line indexer that the formatter keeps.
- Change doc (`cd/b00` to `cd/b22`):
  - Every block compiles.
  - Every *Before* matches today's `format.sh` or `apply-fix.sh` output. `cd/b03` gains only the blank line in front of `if`, as the doc states.
  - Every *After* stays unchanged under today's formatter.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-BREAK-056 and FMT-BREAK-057, which have no tests yet; the test implementer adds them. An earlier `Uses` finding, FMT-UNSUP-010 missing from `line-breaks.md`, is fixed.

### Output questions

_None._ Under the maintainer's standing instruction, the two further output decisions this draft needed were taken on the recommended option. Both are recorded in the change doc's *Decisions* and listed under *Internal choices* so the lead can record them:

1. A typed range variable of a `from` or `join` clause (`from int⏎y`) and a `var` pattern (`o is var⏎v`) are included in the join. They follow 1A's principle: a type, or `var`, written directly in front of the name it declares. Today both are kept as written.
2. FMT-SPACE-021 is extended to members' types. Without this, the join's minimal separator gives `int?Get()`. It also changes one-line input: `public int?Get()` becomes `public int? Get()`.

### Internal choices

- Two new requirements instead of new rows in FMT-BREAK-041. Every gap in FMT-BREAK-041 is refused by FMT-UNSUP-017 when it holds a comment, while these gaps keep the comment (3A).
- FMT-BREAK-056 is the one owner of its gaps inside list elements, as FMT-BREAK-049 to FMT-BREAK-054 are; FMT-BREAK-015 lists it. The alternative was to let FMT-BREAK-015 keep the gaps inside list elements. Both give the same output.
- The type-to-`operator` gap belongs to FMT-BREAK-056, because it sits behind the return type. The keyword gaps belong to FMT-BREAK-057.
- The two decisions taken under the standing instruction, listed under *Output questions* above: the range variable and `var` pattern are included, and FMT-SPACE-021 is extended.
- The RH5401 spec is left unchanged. Its withholding condition already names only a wrapped expression.
- No new code owner is named, because the implementing types do not exist yet. The implementer adds the owning type to the `line-breaks.md` header if a new rewriter is created.

### Follow-up candidates

1. **Formatter · a line break between a type declaration's keyword and its name.** This is outside the run, which covers members, locals, and delegate, event, and operator heads.
   Input:
   ```csharp
   namespace
       N
   {
       class
           C
       {
       }
   }
   ```
   Before (`main`): unchanged. The name stays on a continuation line. The same holds for `struct`, `interface`, `enum`, `record⏎class`, and `record class⏎R`.
   After, A (recommended):
   ```csharp
   namespace N
   {
       class C
       {
       }
   }
   ```
   After, B: keep as written.
   Why A: with FMT-BREAK-057, a type declaration would be the only head still split at its keyword.

2. **Formatter · a designation behind a recursive or list pattern on the next line.**
   Input:
   ```csharp
   class C
   {
       void M(object o)
       {
           if (o is { }
               r)
           {
           }
       }
   }
   ```
   Before (`main`): unchanged.
   After, A (recommended): `if (o is { } r)`.
   After, B: keep as written.
   Why A: the designation is declared by the pattern in front of it, as `int i` is declared by its type.

3. **Formatter · spacing between `checked` and the operator token of a checked operator.**
   Input: `public static C operator checked+(C a, C b)`.
   Before (`main`): unchanged, written `checked+`.
   After, A (recommended): `operator checked +(C a, C b)`.
   After, B: keep `checked+`.
   Why A: `operator +` already gets its space. A join under FMT-BREAK-057 (`checked⏎+`) now produces `checked+` too, as one-line input does today.

4. **Out of scope, not a new issue.** After this run, the case in thoenissen/Reihitsu#1830 (`public int⏎P { get; set; }`) is joined to `public int P { get; set; }`, because FMT-BREAK-024 judges the property on the joined line. That issue's question remains only for a comment in the gap (`public int // c⏎P { get; set; }`). The issue manager may note this on thoenissen/Reihitsu#1830.

## thoenissen/Reihitsu#2102

Everything is shared with thoenissen/Reihitsu#1829, above. This issue's cases are covered by FMT-BREAK-056's main example:

- fields, `int` locals, and `var` locals;
- `foreach` loop variables;
- the "comment or directive in the gap" item. Its handling is stated in FMT-BREAK-056's comment paragraph: the line break is kept, a comment in a variable declaration is refused under FMT-UNSUP-004 as before, and nothing new is declared unsupported (3A).

### Changed requirements

See thoenissen/Reihitsu#1829.

### Examples for the tests

See thoenissen/Reihitsu#1829, FMT-BREAK-056.

### Examples checked

See thoenissen/Reihitsu#1829.

### Output questions

_None._

### Internal choices

_None beyond those under thoenissen/Reihitsu#1829._

### Follow-up candidates

_None beyond those under thoenissen/Reihitsu#1829._

## Whole run

`scripts/test.sh --project architecture`: 281 passed and 1 failed. The only failure is the expected coverage failure for FMT-BREAK-056 and FMT-BREAK-057, which have no tests yet.
