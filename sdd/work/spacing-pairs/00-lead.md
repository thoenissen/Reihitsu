# Lead — spacing-pairs

- Issues (prompt order): thoenissen/Reihitsu#1440, thoenissen/Reihitsu#2179, thoenissen/Reihitsu#2153 — all three carry `agent-filed`.
- Slug: `spacing-pairs`. Branch: `claude/hopeful-brown-na6rt1` (session-designated). Draft PR: thoenissen/Reihitsu#2307.
- Lane: **behavior-change**. All three request new formatter spacing behavior in `HorizontalSpacingPhase` (`sdd/specs/formatter/horizontal-spacing.md`), with a change doc; one shared mechanism, so one run.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check (2026-12-13, `scripts/format.sh` on `main` 94398a0)

Input: `sdd/work/spacing-pairs/intake-input.cs.txt`. Result: no goal holds yet.

- `arr [0]`, `typeof (C)`, `new List<int> ()`, `global :: System.String.Empty`, `M (a, ...)`: unchanged (author gap kept).
- `public(int, int) G;`, `static(int A,int B)M()` → `static(int A, int B) M()`, local `static(int, int) K()`: no space behind the modifier.
- `new int[] {1, 2}` → `{1, 2 }`; `new byte[]{1,2}` → `new byte[] {1, 2 }`; `new[]{1,2}` → `new[] {1, 2 }` (asymmetric).
- `o is string{Length:1}` → `o is string {Length: 1 }`.
- `N(a)switch{...}` → `N(a)switch` (no space).
- `s[ .. 1]` → `s[.. 1]`; `text[from .. to]` unchanged.
- `when!b`, `when-a > 0`, `when(b)` (catch filter and switch arm): unchanged.

## Maintainer's clarifications (issue comments marked "Maintainer decision (1.9.0 question round)", question 6, answer A)

Note: these comments carry the agent footer; they record the maintainer's answers of the 1.9.0 question round and are taken as the decided outputs.

- #1440: one space behind a member's or local function's modifier in front of a tuple type (`public (int, int) G;`, `static (int, int) F() => default;`, local `static (int, int) K() => default;`). Already decided and kept: one space inside both braces of a one-line initializer (`new int[] { 1, 2 }`, `new[] { 1, 2 }`), no space before the `[` of an element access or the `(` of an invocation (`arr[0]`, `typeof(C)`, `new List<int>()`), no space around `::` (`global::System`). Items of the issue body already shipped per the 2026-11-16 inventory comment: `?:` (FMT-SPACE-018), name colons (019), `when`-related (020 — check), constraint colons (009), relational-pattern and modifier gaps (023, 024).
- #2179: property-pattern brace `o is string { Length: 1 }`; modifier + tuple type `static (int A, int B) M()`, `public (int, int) G;`; `)` or `]` before `switch`: `N(i) switch`; range operator tight: `s[..1]`, `text[from..to]`, while a spread element in a collection expression keeps its space (`[.. items]`). Initializer braces as under #1440.
- #2153: one space behind every `when` keyword — case label, switch-expression arm, catch filter: `case 2 when !b:`, `case 3 when -i > 0:`, `catch (System.Exception) when (b)`, `int when (b) => 10,`. `when` is a listed non-goal of the horizontal-spacing spec, so a change doc is needed.
- A change doc for `sdd/specs/formatter/horizontal-spacing.md` covers the run.

## Maintainer answers

(none in this run yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step finished: claim, intake check, lane claimed.
- Next: spawn spec author.
