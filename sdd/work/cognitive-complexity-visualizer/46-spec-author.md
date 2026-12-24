Role: spec author
Commit: 77060111199cb85d93eeaa09c3f9a3a6d2ab6691
Verdict: spec written

Final narrowing round: decisions 31 and 32, stated by their cause. The change doc has the same change. No intended fix was handed to me beyond the two recorded decisions.

## Changed requirements
- PLAY-022 — The totals are those RH2009 computes for the code alone — clarified: a name is unknown when an error marks it and the compiler gives no declaration for it, whosever mistake it is; a name that no error marks is not, which is the limit of decision 31.
- PLAY-024 — A line says that a total can differ — clarified: its *Why* names that limit, a new example shows it, and the example of a value without a type has its other side, `value.Refresh;`.
- Change doc: the first of the *Three limits*, and two rows in section 5 (`??=` not shown, `value.Refresh;` shown).

## Examples for the tests
None required: the text describes the code as built.

## Examples checked
A console program on a copy of HEAD outside the repository, with `PlaygroundComplexityCounter.CountAsync` and the compiler's errors beside it, about 60 codes. Not run through `compile-fixture.sh`: the examples have the errors they are about.
- PLAY-024, the limit: `??=` gives total 0 and no line, with CS0019 as the only error; `=` gives the line; with `Settings` declared it compiles and gives total 1.
- PLAY-024, a value without a type: `value.Refresh();` no line; `value.Refresh;` and `"a".Refresh();` the line.
- PLAY-022: every member of the findings of `44` and nearly all of finding 7 and the hints of `45` agree with the text. Known names with an error show no line, as the text says: wrong or too few arguments, a type argument not inferred, `new A(null)`, `v.Ext<bool>()` on another receiver, an inaccessible member.
- Two sides the handovers did not settle: swapped names in a positional pattern are unknown for a record and known for a tuple, so the sentence leaves tuples out; an override of a method that is not virtual (CS0506) is no unknown name.

## Output questions
_None._

## Internal choices
- `unmanaged[Unknown]` (CS8890) shows no line although an error marks the name. Only the core library can declare it, so the spec does not mention it. Alternative: one more exception in PLAY-022.
- The guide stays as it is; it says "usually".

## Follow-up candidates
_None._
