Role: spec author
Commit: uncommitted merge of `46e2083` into `ee0b382`
Verdict: spec written

## New requirement IDs

`main` owns SHARED-DOC-023. The run's five requirements move up by one. Handovers 01 to 11 keep the old numbers.

| Old | New | Title |
|---|---|---|
| SHARED-DOC-023 | SHARED-DOC-024 | Documentation tags are matched exactly |
| SHARED-DOC-024 | SHARED-DOC-025 | Malformed XML documents nothing |
| SHARED-DOC-025 | SHARED-DOC-026 | A partial type has one documentation and one report |
| SHARED-DOC-026 | SHARED-DOC-027 | The elements of every documentation comment are checked |
| SHARED-DOC-027 | SHARED-DOC-028 | Removing an element does not turn a remark into documentation |

SHARED-DOC-023 is now `main`'s "An element in an XML namespace is not a documentation element".

For tests and source, apply the shift only to references this run wrote. References that came from `main` stay: those on RH8205, RH8305, RH8307, and in the formatter tests. Shift each reference once, starting with the highest number when it is done by successive replacements. Files of `HEAD` with a reference: `git grep -l 'SHARED-DOC-02[3-7]' HEAD -- src tests`; `HEAD` holds none of `main`'s.

## Changed requirements

- SHARED-DOC-023 — taken from `main`, text unchanged
- SHARED-DOC-024 — changed: it refers to SHARED-DOC-023 for the namespace instead of RH8205-003, and no longer restates the prefix and the default namespace
- SHARED-DOC-025 to SHARED-DOC-028 — renumbered, content unchanged
- RH8305-001 — merged: `main`'s sentence on which elements are a `<summary>` (FMT-DOC-008) and this run's clause that malformed XML does not matter
- RH8305-002 — `main`'s text. This run's statement on `<x:summary>` and its two lines in the first example are gone, because `main` states both with an example of its own. The requirement no longer differs from `main`
- `Uses` headers, references, and the ledger in the other specs follow the new numbers. RH8305 no longer uses the tag-name requirement; `shared/element-documentation.md` no longer uses RH8205-003

Change doc `documentation-as-compiled.md`:

- new IDs, RH8305-002 removed from the affected requirements, and `formatter-tag-casing.md` added under `Depends on`
- the row "RH8305 on the summaries of `Width` and `B`" is removed, because `main` already ships that change
- the statement that the formatter still lays out `<Summary>` and `<x:summary>` was wrong after the merge; it now refers to `main`'s change doc

No file under `documentation/` had a conflict or needs a change.

## Examples for the tests

None new. A test of this run for `<x:summary>` and `<summary xmlns="urn:x">` under RH8305-002 repeats one of `main`'s and can go.

## Examples checked

No example is new or has a changed output; two declarations were removed from one example of RH8305-002. No example was run against the merged code, which does not compile yet.

`scripts/test.sh --project architecture` ran in a copy outside the repository, with the source and tests of `HEAD` and the merged `sdd/`: 366 passed, 2 failed. This includes the checks of `Uses`, the index, the code owners, and the ledger. The two failures:

- `EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-DOC-028 has no test, because the tests of `HEAD` still carry the old numbers
- `EveryTrackedShellScriptIsExecutable`: the copy tracks no files

Because the tests of `HEAD` carry the old numbers, that run says nothing about whether the other renumbered IDs are tagged on the right tests.

## Output questions

_None._

## Internal choices

- RH8305 refers to FMT-DOC-008 alone for what a `<summary>` is. Alternative: also refer to SHARED-DOC-024, which would state it twice
- `DocumentationCommentUtilities` stays a code owner of the formatter spec, as on `main`, although it also decides SHARED-DOC-023; a type has one owner spec
- SHARED-DOC-012 and RH8202-001 keep "without a namespace prefix, and in no XML namespace". They limit what the requirement covers and stand the same way on `main`; they do not define the namespace again

## Follow-up candidates

_None._
