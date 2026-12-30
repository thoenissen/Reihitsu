Role: spec checker
Commit: 3057376
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#2145

### Findings

_None._

### Checked

1. Change doc: ok. Required (new rule), `Accepted`, has `Visible output changes`, no task list; answers 1A-4A, 9A, 11A are under `Decisions`.
2. Specs match the diff: ok. RH5117-001 to 004 state what the analyzer and the fix do (both read); the edits of RH5206, FMT-BREAK-060, and the shared Non-goals agree with it. No remaining statement in `sdd/specs/` found by `rg` that says no rule reports shared arms.
3. IDs: ok. RH5117-001 to 004 are new and sorted in the ledger.
4. Code owners: ok. Both types exist; the index row matches the header.
5. User documentation: ok. `documentation/rules/RH5117.md` follows `create-rule-doc` (footer, no formatter, no exceptions); its correction equals the fix (`RuleDocumentation*` tests pass); package README row, `.editorconfig`, `Reihitsu.sln`, and resource texts match the change doc's table.
6. Open questions: ok. Questions 1-4, 9, and 11 have answers. One note, not counted as a finding: that RH5117 reports in a file with a syntax error while RH5118 does not was filed by spec author and skeptic as an internal choice and decided by the lead (decision 5). No maintainer answer or unchanged requirement names it; the statement of RH5117-001, which has no exception, gives that one output, and `NoFixIsOfferedInAFileWithASyntaxError` asserts the report.
7. Coverage: ok, see `Whole run`.
8. Tags: ok. The `Tests` table matches the `[Requirement]` attributes in the diff; RH5117-001 to 004 are each tagged.

## thoenissen/Reihitsu#2144

### Findings

_None._

### Checked

1. Change doc: ok. Answers 5A-8A, 9A, 10A, 11A, and 12B are under `Decisions`; the RH5106 text change is listed.
2. Specs match the diff: ok. RH5118-001 to 004 state what the analyzer and the fix do (both read). The RH5101 and RH5102 refactoring keeps RH5101-004 and RH5102-004; the new tests pin them. RH5106 title, resource texts, rule page heading, and package README row agree; `rg` finds no use of the old title. The edits of RH5101, RH5102, RH5106, RH5307, FMT-BREAK-059, and FMT-PIPE-035 agree with the diff.
3. IDs: ok. RH5118-001 to 004 are new and sorted in the ledger.
4. Code owners: ok. Both types exist; the index row matches the header. `ConstructPartsCodeFixUtilities` stays without a spec owner, as a general-purpose utility.
5. User documentation: ok. `documentation/rules/RH5118.md` follows `create-rule-doc`; its correction equals the fix (`RuleDocumentation*` tests pass).
6. Open questions: ok. Questions 5-8 and 10-12 have answers; the RH5101/RH5102 comment case outside the issues is under `Follow-up candidates` in `00-lead.md`, not in a spec.
7. Coverage: ok, see `Whole run`.
8. Tags: ok. The `Tests` table matches the attributes in the diff, the RH5101-004 and RH5102-004 tests included; RH5118-001 to 004 are each tagged.

## Whole run

- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation|FullyQualifiedName~AnalyzerPackageMetadataTests|FullyQualifiedName~RH5117|FullyQualifiedName~RH5118"`: `Passed!  - Failed:     0, Passed:   129`.
- Check 9: ok. The only `sdd/work/` in the diff is this run's.
- Lane: behavior-change, the widest the diff needs; nothing to widen.
- For the lead, outside the checks: the sighting that decision 6 names for the deferred register, and the removal of the entry that decision 3 names, are not in the diff yet (`00-lead.md` puts the removal at publishing).
