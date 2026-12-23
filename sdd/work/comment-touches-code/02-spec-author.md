Role: spec author
Commit: a3000cc (production code as on `dedcf31`)
Verdict: change doc written

Change doc: `sdd/changes/2026-12/comment-touches-code.md` (Draft). Written on answers 1A, 2A, 3A, 4A, 5A, 6C. No input of this run carried an intended fix.

## Changed requirements

- SHARED-TOUCH-001 — A comment touches code where nothing stands between it and a token — added (new spec `shared/comment-spacing.md`)
- SHARED-TOUCH-002 — A token that takes no space on a side next to code may touch a comment on that side — added (answers 1, 2, 3)
- SHARED-TOUCH-003 — Where the author's spacing is kept, the token's usual form decides — added (answers 4, 5)
- SHARED-TOUCH-004 — A comma never has an exception behind it — added (answer 6)
- RH6025-001 to RH6025-004 — reported; not reported; one diagnostic per comment; the fix — added (new spec `analyzer/RH6025.md`)
- FMT-SPACE-046 — A comment that touches code gets one space — added
- FMT-SPACE-008 — a comma that takes no space is spaced like any other in front of a comment — changed
- FMT-SPACE-001, FMT-SPACE-002, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-042, FMT-SPACE-045 — changed, they give way to FMT-SPACE-046 or FMT-SPACE-008
- FMT-SPACE-016, FMT-SPACE-019, FMT-SPACE-030, FMT-SPACE-033 — changed, only the outputs shown for a comment
- FMT-STRUCT-026, FMT-SWITCH-007 — changed, a trailing comment without a gap gets its space from FMT-SPACE-046
- SHARED-SPACING-001 — clarified: its example is "not reported by any rule that uses this spec"
- FMT-BREAK, FMT-CLEAN, RH5602, RH6021 — wording only

Also written: `documentation/rules/RH6025.md`, the RH6025 row in `src/Reihitsu.Analyzer.Package/README.MD`, the two index rows, and nine ledger lines.

## Examples for the tests

RH6025-001 to RH6025-004, SHARED-TOUCH-001 to SHARED-TOUCH-004, FMT-SPACE-046 (two examples), FMT-SPACE-008 (last example), FMT-SPACE-001, FMT-SPACE-013, FMT-SPACE-033, FMT-SPACE-042, FMT-SPACE-045 (the last example and the one with `$"{a,/* d */ 3}"`), FMT-STRUCT-026 (the example with `// y`).

Existing tests that pin the old output are stale with these, among them any that pin FMT-SWITCH-007's "a gap of none stays none". I did not search the test projects.

## Examples checked

The rule and FMT-SPACE-046 are not built. I checked against a throwaway prototype outside the repository that finds the touching sides and inserts the spaces; it shares my reading of the requirements, so it proves the examples consistent, not the requirements right. A formatter "after" is today's `scripts/format.sh` output with the prototype's spaces added.

- RH6025-001 to RH6025-004, SHARED-TOUCH-001 to SHARED-TOUCH-004: `scripts/compile-fixture.sh` on inputs and outputs, all compile; markup and outputs match the prototype. `apply-fix.sh` cannot run them yet.
- Rule page: the correction equals the prototype's fix of the violation; both compile.
- FMT-SPACE-046, FMT-SPACE-008 (new example), FMT-SPACE-001, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-033, FMT-SPACE-042, FMT-SPACE-045 (last two examples): `scripts/format.sh` plus prototype gives the shown output, a second round changes nothing, and all compile.
- FMT-SPACE-045, the pointer example: unchanged; parsed only, CS9401 (the script compiles without `/unsafe`).
- FMT-STRUCT-026: output matches; parsed only, CS0103 for `Foo`, as before the change.
- Change doc: the RH3202, RH5111, and RH7101 "before" results are `scripts/apply-fix.sh` output; their "after" is derived, not run. The formatter refuses the second and third block, as the doc says.
- `scripts/test.sh --project architecture`: 364 pass, 3 fail, all because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType` (the two RH6025 types), `EveryRequirementOfAnEnforcedSpecIsCovered` (the nine new requirements).
- Every `csharp` block of every spec was scanned for a comment that touches code. The remaining hits are inputs, or examples of rules whose fix does not format the gap.

## Output questions

### 1 · RH6025 · Comments must not touch code — the texts

The earlier questions called the title a working title; the message and the code-fix title were not shown.

Input:

```csharp
int x = 1;// c
```

Before (`main`): not reported.

After, A (recommended): `// c` is reported with the message `Comments must not touch code`, which is also the rule's title; the code fix is called `Fix comment spacing`.

After, B: the same title and code-fix title, with the message `A comment must be separated from the code next to it by a space`.

Why A: the neighbouring spacing rules use their title as the message, and `Fix colon spacing` and `Fix binary operator spacing` as fix titles.

The change doc is written on A.

## Cases that follow an answered pattern

Not named in the questions, each decided by the reason of an answer; for the lead to record next to it. The formatter keeps the author's spacing at the tokens of the first row; I found them by running today's spacing policy over `src/`, `tests/`, and a file of C# constructs.

| Input | Output | Answer whose reason decides it |
|---|---|---|
| `int/* c */* p`, `delegate/* c */*<int>`, `class/* c */?` as a constraint, `o is P/* c */(1, 2)` | `int /* c */* p`, `delegate /* c */*<int>`, `class /* c */?`, `o is P /* c */(1, 2)` | 4A: the tight form is the usual one |
| `v[1../* c */]` | `v[1.. /* c */]` | 3A: without a right operand, `..` ends its value, as it starts it in `v[/* c */ ..2]` |
| `-/* c */-a` | `-/* c */ -a` | 3A: a prefix operator takes no space; that of `- -a` only keeps two operators apart |

## Internal choices

- One shared spec, SHARED-TOUCH, holds the exceptions for the rule and the formatter; the alternative, stating them in RH6025 and again in FMT-SPACE, would let the two drift apart.
- Its code owner is `—`, because the type does not exist yet; whoever builds the shared decision adds it there and in `sdd/specs/README.md`.
- FMT-SPACE-046 is a requirement of its own; the alternative, widening FMT-SPACE-013, does not reach gaps with a line break or a comment the right token carries.
- The RH6025 fix inserts text and does not format, so it works in files the formatter refuses, as question 2 said.
- `/** d */int _b;` stays as written in the formatter too, because the comment documents a declaration and the rule does not report it.
- `sdd/formatter-architecture.md` (the horizontal-spacing row) is not updated: it names the types that carry the decision, which the implementer chooses.

## Follow-up candidates

_None._
