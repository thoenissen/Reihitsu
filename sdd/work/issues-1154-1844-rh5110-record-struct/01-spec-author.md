Role: spec author
Commit: eed2eb80f5abf68c7506af23ff324488cb2aca4a
Verdict: change doc written (both issues)

Both issues ask for the same change, so one change doc covers both: `sdd/changes/2026-12/rh5110-record-struct.md` (`Status: Draft`).

## thoenissen/Reihitsu#1154

### Changed requirements

- RH5110-001 — A constraint clause off its own line or column is reported — changed: names the record struct; new example.
- RH5110-003 — The fix puts each constraint clause on its own line — clarified: new example with a record struct, no normative change.
- FMT-BREAK-023 — Each generic constraint starts its own line — clarified: only its `Why:`, which said RH5110 does not report a record struct. The formatter does not change.

No new ID, so `requirement-ids.txt` and every `Uses` row stay. `sdd/README.md` (P11) used this input as an example of a gap that exists; it now tells it as a past gap and links the change doc.

### Examples for the tests

- RH5110-001: the block "record structs" (header line; column of `record`; correct form not reported).
- RH5110-003: the block "the declaration that owns the clause is a record struct".
- Change doc, output change 3 (opening brace on the clause's line: reported, no fix) and *Unchanged neighbours* (`/* c */ record struct …` not reported, RH5110-006).

### Examples checked

Fixtures in `/tmp/rs`: `in` (inputs), `out` (written outputs), `rec` (the inputs with `record struct` written as `record`, and `readonly` as `sealed`).

- All inputs and outputs: `scripts/compile-fixture.sh` — every file compiles.
- All inputs: `scripts/apply-fix.sh --diagnostics-only RH5110` — `no-diagnostic` under LF and CRLF, which is the "before".
- RH5110-001 and RH5110-003 outputs: `scripts/format.sh` twice on the inputs — second run changes nothing; the result equals the written outputs apart from the final newline of the file.
- The change is not built, so the new diagnostics and fix results on a record struct itself were not run. On the `record` twins, `scripts/apply-fix.sh RH5110` reports the same clauses and gives the same layout; the opening-brace twin is `no-fix-offered`; the comment twin is `no-diagnostic`; an empty twin keeps its braces.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

### Output questions

**1 · RH5110 · Generic type constraints should be on their own line with proper indentation — record struct**

Input:
```csharp
record struct R<T> where T : class;

record struct S<T>(T Value)
where T : struct
{
    public bool Has => true;
}

record struct E<T> where T : class {
    public bool Has => true;
}

record struct Q<T>
    where T : class;
```

Before (`main`): not reported.

After, A (recommended): `R`, `S`, and `E` are reported, `Q` is not:
```csharp
record struct R<T> {|RH5110:where|} T : class;

record struct S<T>(T Value)
{|RH5110:where|} T : struct
{
    public bool Has => true;
}

record struct E<T> {|RH5110:where|} T : class {
    public bool Has => true;
}

record struct Q<T>
    where T : class;
```
The code fix corrects `R` and `S`. For `E`, whose opening brace shares the clause's line, no fix is offered:
```csharp
record struct R<T>
    where T : class;

record struct S<T>(T Value)
    where T : struct
{
    public bool Has => true;
}
```

After, B: not reported.

Why A: the rule already does exactly this for `record` and `struct`.

Requirement IDs (for the run, not for the question): RH5110-001, RH5110-003.

### Internal choices

- Rule page `documentation/rules/RH5110.md` unchanged: it names no declaration kinds and stays true. thoenissen/Reihitsu#1844 asks for an edit; alternative: add a kind list, which the page has for no other kind.
- The record struct is added to RH5110-001 instead of getting a requirement of its own.
- A misindented clause on its own line is reported too, although both issues show only the header line; RH5110-001 decides line and column together.
- The P11 example in `sdd/README.md` is kept in the past tense; alternative: look for another gap that still exists.
- The change doc lies under `2026-12`; if the merge falls into January, it moves to `2027-01` together with the link in `sdd/README.md`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1844

Same change as thoenissen/Reihitsu#1154: the changed requirements, examples, checks, output question 1 (which is this issue's own question), and internal choices above hold for it. Follow-up candidates: _None._
