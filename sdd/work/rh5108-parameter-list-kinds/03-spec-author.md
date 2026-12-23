Role: spec author
Commit: 34f7288 (production code equals `main` at dedcf313)
Verdict: change doc written

The maintainer answered every output question with the recommended option (`00-lead.md`, *Maintainer answers*). The draft was written on those options, so no requirement, example, or rule-page text had to change. Only the change doc changed. `01-spec-author.md` stays valid except for its statements that the answers are open.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1158

### Changed requirements

None since `01-spec-author.md`: RH5108-001 changed, RH5108-003 clarified by an example. In the change doc `sdd/changes/2026-12/rh5108-parameter-list-kinds.md`:

- `Status: Accepted`, and the answers under *Decisions*, *The maintainer's answers*.
- Visible output change 2: one sentence that RH5201 or RH5203 can report a line behind the list once the fix has joined it (`00-lead.md`, *Decisions taken*, 1).
- *Alternatives considered*: the lambda and the interface alternatives are rejected, no longer "not recommended".
- *Visible output changes*, introduction: says that the "after" code was derived before the change was built, instead of "The change is not built yet", which stops being true in this run.

### Examples for the tests

As in `01-spec-author.md`: RH5108-001 and RH5108-003, now final.

### Examples checked

- Change 2, new sentence: a compiling fixture with a lambda whose `.ToList()` stands under `.Select(...)`, and one whose second `Math.Max` argument stands under the first. `scripts/apply-fix.sh --diagnostics-only` with RH5201 and RH5203, LF and CRLF: no diagnostic with the list wrapped; with the first parameter joined by hand and the lines behind it kept, RH5201 reports `.ToList()` and RH5203 reports the argument. The RH5108 fix itself was not run, as it does not reach these lists yet.
- The spec examples did not change and were not run again; `01-spec-author.md` holds their results.

### Output questions

_None._ All are answered.

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1843

### Changed requirements

None since `01-spec-author.md`. The answer on the class and struct primary constructors is recorded in the same change doc, as change 1.

### Examples for the tests

As in `01-spec-author.md`: `class P` and `struct S` in the examples of RH5108-001 and RH5108-003.

### Examples checked

No example changed.

### Output questions

_None._ Answered.

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- The change doc, the spec, and the rule page were searched for text that describes an open, draft, or recommended state; none is left. Both "After" texts of change 5 stand word for word on the rule page.
- `scripts/test.sh --project architecture`: 367 passed, on the tree with the change doc as committed.
