Role: spec author
Commit: d36cc5d
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It listed four changes from `00-lead.md` (Maintainer answers; Decisions 2, 3, 5), and each was checked against the files.

## Changed requirements

- SHARED-MODORDER-001 — The checked declarations — changed (example only): the class `C` of the "judged apart" example gains `internal {|RH7106:protected|} int R { get; protected {|RH7106:private|} set; }`, a property and its own accessor both misordered, with a closing sentence saying each is reported (decision 3). Normative text unchanged.
- Change doc `sdd/changes/2026-11/modorder-declaration-kinds.md`:
  - `Status: Accepted`.
  - `Why` is rewritten and no longer cites P11 or a decision on #1338. It now rests on the rule pages' "declaration modifiers" and on SHARED-MODORDER-001's reason that a reader compares a modifier list with the lists around it (decisions 2 and 5).
  - The P11 mention in the parameters/anonymous-functions decision is removed.
  - A new decision, "The maintainer chose to report all four kinds", records answer A to question 1.
  - `Alternatives considered` gains the two options the maintainer rejected (B and C).
- No new requirement IDs. No `Uses` rows or code owners changed. Rule pages untouched.

## Examples for the tests

SHARED-MODORDER-001 (judged-apart example, now including `R`), plus everything listed in `01-spec-author.md`.

## Examples checked

- SHARED-MODORDER-001 judged-apart example (markup stripped): `scripts/compile-fixture.sh <dir> --lang-version preview` compiles it. `scripts/apply-fix.sh RH7106 <dir>` on d36cc5d fixes only `B` and `R` at property level (`protected internal int R { get; protected private set; }`). That matches today's output for the parts this run does not change. The accessor reports are the change.

## Output questions

_None._

Note for the lead and test implementer: the struct line in question 1's input (`02-skeptic.md`), `public int Q { readonly private get => 0; set { } }`, compiles. But the shape used in the question's prose and in the recorded answer, `static public int Q { readonly private get => 0; set { } }` in a struct, does **not** compile: CS8657, "Static member 'S.R.get' cannot be marked 'readonly'", verified with `compile-fixture.sh`. An accessor of a static property cannot be `readonly`, so RH7105 cannot fire on both a struct property and its accessor that way.

The answer's meaning (a property and its accessor are reported separately) is unaffected. The spec and the change doc state it with the compiling RH7106 example above, not the static/readonly one. No test should use the static/readonly shape.

## Internal choices

- The decision 3 example uses RH7106 on both lists (`internal protected` property, `protected private set`) rather than RH7105. Under RH7105 the only accessor modifiers are `readonly` plus `private`/`internal` in a struct, and that combination conflicts with a static property (CS8657) and a readonly property (redundant readonly). Alternative: an `unsafe`/`extern` property in a struct, which needs `/unsafe` or carries CS0626.
- The rejected alternatives B and C are recorded as "rejected: the maintainer chose to report all four kinds", followed by the run's reason. The maintainer gave no reason of their own.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
