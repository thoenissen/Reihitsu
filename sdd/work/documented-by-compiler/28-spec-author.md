Role: spec author
Commit: 5a64aa4f3c17730ecfa663c3ed956a981265324f
Verdict: spec written

Repair round 1: decisions 27 and 28, finding 1 and the notes of 27-spec-checker.md. The prompt carried no intended fix beyond these decisions.

## Changed requirements

- SHARED-DOC-028 — now "No element is removed where that can change what the compiler reads as documentation" — changed: second, independent condition (the character behind the element), its reason, one example; the sentence on "no other case" covers both conditions.
- SHARED-DOC-018 — A removed element takes only the lines it owns — clarified: only its pointer to SHARED-DOC-028.
- SHARED-DOC-026 — A partial type has one documentation and one report — clarified: names RH8035, RH8036, and RH8108 instead of "nothing is reported".
- SHARED-DOC-019 — A union whose documentation holds a parameter element is not judged — clarified: excepts RH8030, as RH8030-001 already states.

RH8107-006 and RH8202-003 only refer to SHARED-DOC-028 and stay, and so do the rule pages, because a withheld fix does not change them.

Change doc: new entry 11 (the fixes `main` offers and the change withholds, before and after), entry 6 (two sentences qualified, both refer to entry 11), and the decision section on withheld fixes, which has a new title.

## Examples for the tests

SHARED-DOC-028, the new example (`Run`, `Stop`, `Pause`, `Wait`), for RH8107 and as RH8202 twin: all reported, no fix. The other side of the boundary, the `*` of the closing `*/`, is `Pause` of the last example, and `Resume` of entry 11 (`/** <summary>Resumes</summary> <returns>Nothing</returns> */`, fix offered).

By the text of the condition, `**/` behind the element also withholds the fix: its first `*` does not start the `*/`. No example shows it.

For the Review notes: `Resume` of entry 6 and `Run` of entry 11 are one example each of the two classes that lose a fix.

## Examples checked

The scripts build, so they were not run. Copies of runners built earlier were run instead: the branch as of ca075eb and `main` as of 09564af, both under LF and CRLF.

- SHARED-DOC-028, new example: compiles; all four elements reported at the marked spans. Today's code still offers the fixes; this changes with the repair.
- Change doc, entry 11: the input compiles, and all five elements are reported on the branch. `main`, run on each member alone, gives the shown text. The results of `Run` and `Stop` compile, and RH8020 of the branch then reports both methods as undocumented; it does not report `Wait` and `Resume`. The result of `Pause` does not compile (CS1519, CS1003, CS1031).
- The same shapes with `<value>` on properties (RH8202; those of `Run`, `Stop`, and `Wait`): `main` and the branch offer the fix with the same result.
- An element followed by `/` in a later documentation comment, first element of its line: not reported on `main`, reported and fixed to `////` on the branch today.
- `scripts/test.sh --project architecture`: not run, because it builds. No ID, `Uses` row, or code owner changed; one title did. It has to run after the parallel build.

## Output questions

_None._

## Internal choices

- The `Why:` says that the removal *can* take the spaces with the element. It does so when the element is the first on its line behind `///` or `*`; behind `/**` it keeps them, so `/**<returns>Nothing</returns> *` is a harmless input that is withheld too. The alternative, a condition that tells the two apart, would be the prediction decision 22 removed.
- New finding, already covered by decision 27: with `/` behind an element behind a `*`, the fix ends the comment too early and the result does not compile, on `main` as well. It is part of the `Why:` and of the examples.
- Entry 11 is an entry of its own, not a part of entry 6, because it also concerns a declaration with one comment.

## Follow-up candidates

_None._
