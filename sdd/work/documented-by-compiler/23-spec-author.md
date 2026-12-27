Role: spec author
Commit: d96f74dac3c093778fe51fe47c49cfc3ec96660e
Verdict: spec written

Repair round 1: decisions 22 and 24, findings 1, 2, and 4 of 22-auditor.md.

## Changed requirements

- SHARED-DOC-028 — now "No element is removed next to an ignored or a `/** */` comment" — changed: the condition of decision 22 replaces the predicted effect.
- SHARED-DOC-026 — A partial type has one documentation and one report — clarified: a union that SHARED-DOC-019 leaves unjudged is excepted; example added.
- SHARED-DOC-018 — A removed element takes only the lines it owns — clarified: only its pointer to SHARED-DOC-028.

SHARED-DOC-019, SHARED-DOC-027, RH8107, and RH8202 need no edit: the two rule specs only refer to SHARED-DOC-028. The rule pages stay, because a withheld fix does not change them.

Change doc: entry 2 (row of `Stop`, paragraph on ignored comments), entry 6 (its last sentence, and the fixes that `main` offers and the change withholds, with before and after), the neighbour list (union), its own decision section, one rejected alternative. The paragraph that kept the fix of `/** <returns>Nothing</returns> */` below an ignored comment is gone.

## Examples for the tests

SHARED-DOC-028 (three examples, for RH8107 and as RH8202 twins; `Pause` of the second is the input of finding 1), SHARED-DOC-026 (the RH8035 example).

Fixes `main` offers and the change withholds: the element stands in the first of several joined comments, and one of them is a `/** */` comment. For the Review notes, take `Resume` of entry 6.

## Examples checked

The scripts build, so they were not run. Copies of runners built earlier were run instead: the branch as of the last build before the repair, and `main` as an earlier role built it (its exact commit is not known). All inputs and results compile.

- SHARED-DOC-028, first example: both elements reported. Today's code still offers the fix on `Stop`; this changes with the repair.
- SHARED-DOC-028, second example: all three elements reported. Today's code still offers a fix on `Pause` and `Resume`; this changes with the repair.
- SHARED-DOC-028, third example: all four reported, and the fixes give the shown text under LF and CRLF. The runner applies them one after another; Fix All itself was not run.
- SHARED-DOC-026, RH8035: only `Figure` is reported, under LF and CRLF. `main` reports both parts of `Figure` and nothing on `Shape`.
- Change doc, entry 6: `main` reports nothing on `Pause` and fixes `Resume` as shown.
- `scripts/test.sh --project architecture`: not run, because it builds. No ID, `Uses` row, or code owner changed. It has to run after the parallel build.

## Output questions

_None._ See the first internal choice: the lead has to decide it.

## Internal choices

- **Open for the lead: decision 22 leaves one gap.** Finding 2 says a removal among `///` comments leaves no ordinary comment. That is not so when a `/` stands directly behind the element:

  ```csharp
  class C
  {
      /// <summary>Runs</summary>

      ///<returns>Nothing</returns>/

      /// <remarks>Slow</remarks>
      void Run() { }
  }
  ```

  The branch offers the RH8107 fix, which leaves `////`, an ordinary comment, so the summary documents nothing any more. `main` does not report this input. Without the two blank lines, `main` offers the same fix with the same result. A single `/**<returns>Nothing</returns>* <summary>Runs</summary>*/` becomes `/*** <summary>Runs</summary>*/` on both. The condition of decision 22 catches none of the three. A search of `src/` for a `///` line that is `<returns>` or `<value>` with a `/` or `*` directly behind it found nothing; Scruffy was not searched.
  Recommendation: withhold the fix also when the comment opener (`///` or `/**`) stands directly in front of the element and a `/` or `*` directly behind it. That is a check of the neighbouring characters, not a prediction, and closes the class. The alternative is to keep decision 22 as it is and record the gap in the deferred register. The spec is written on decision 22 alone, so by RH8107-006 the fix is offered here; with the recommendation, SHARED-DOC-028 needs one more condition.
- SHARED-DOC-028 is written as one condition for the whole declaration, so it gives the same answer for each reported element, before and after another fix. The alternative, a condition for each element, would bring the dependence on order of finding 1 back.
- The exception for unjudged unions stands directly behind the rule it limits in SHARED-DOC-026, not in the paragraph on coverage.

## Follow-up candidates

_None_, unless the lead leaves the gap above open: rare shape, `no corpus hit` in `src/`; the summary's text stays in the file but leaves the documentation.
