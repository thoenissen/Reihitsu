Role: spec author
Commit: 592ae5c9
Verdict: change doc written

An amendment to 02-spec-author.md: decisions 5 and 6 of 00-lead.md. The change doc's status is `Accepted`. No requirement changes what is reported or fixed, and no example changed. Everything not named here stands as 02 states it.

## Changed requirements

Both issues, wording only:

- RH5111-003 — The diagnostic is on the whole construct — clarified: the last sentence speaks of every construct inside another reported one, not only of an assignment, and says that it is reported when its own operator or value is misplaced (03, finding 2).
- RH5111-004 — The fix lays out the construct — clarified: the containing construct stays as written whichever kind it is; the two cases are examples now (03, finding 3).
- SHARED-DIAG-010 — A layout rule does not report a shape the formatter keeps — clarified: the RH5111 exception holds for every kind of construct the rule covers, an enum member and a parameter default included (03, finding 1).
- Change doc: FMT-UNSUP-020 is named under *Affected requirements* and in *What* (03, the optional finding); the decision *One diagnostic per wrapped construct* follows the wording of RH5111-003.

## Examples for the tests

As in 02-spec-author.md. The declarator inside an assigned lambda, which RH5111-003 now covers by its wording, already has its example under RH5111-004.

## Examples checked

No example was added or changed, so none was run again; the results in 02 and 03 stand. `scripts/test.sh --project architecture`: 367 passed. After that run, only the word order of the SHARED-DIAG-010 sentence changed, without a requirement ID.

`timing.log` holds one failed run of this role: a first wording of SHARED-DIAG-010 referenced RH5111-001 without a `Uses` entry; the reference was removed.

## Output questions

_None._

## Internal choices

- SHARED-DIAG-010 says "in every kind of construct it covers" instead of the skeptic's "of a construct RH5111 reports"; the meaning is the same, and the sentence does not say "reports … keeps reported".

## Follow-up candidates

_None._
