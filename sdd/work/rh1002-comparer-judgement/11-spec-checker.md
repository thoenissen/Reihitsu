Role: spec checker
Commit: fd6572f
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used. Diff checked: `git diff origin/main...HEAD -- . ':(exclude)sdd/work'`. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 281, Skipped: 0, Total: 281`.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
_None._

## Checked

### thoenissen/Reihitsu#1290
1. ok: `struct-equality-comparer-judgement.md` (SHARED-EQUAL-002, -004, -005, RH1001-003) is Accepted, has `Visible output changes`, no task list; its Decisions record P16, 3A, 4A and batch-3 A.
2. ok: SHARED-EQUAL-002 and RH1001-003 reference SHARED-DIAG-005, match the diff (`EqualityComparerArgumentUtilities`, RH1001 initializer judgement); SHARED-EQUAL-005 matches the Roslyn reference-type criterion (answer 4); format (Why, examples, markup) ok.
3. ok: SHARED-EQUAL-005 added to the ledger in sorted position.
4. ok: code owners unchanged and exist (SpecConsistencyTests pass).
5. ok: RH1001 page: `with(comparer)` exemption; no page note about a corner case (default(T) left off the pages).
6. ok: no open output question; batch 1/3 answers recorded in 00-lead.md.
7. ok: SHARED-EQUAL-002 and -005 covered by `[Requirement]` tests.
8. ok: tags of the RH1001/RH1002 tests match the 05/08 tables; SHARED-EQUAL-005 example tests (`...OnlyWhenKnownToBeReferenceType`, `...ChainIsNoComparerOnlyWhenItReachesClassType`) tagged.
9. ok: only this run's sdd/work/ is on the branch.

### thoenissen/Reihitsu#1295
1. ok: `struct-equality-nullable-tuples-collection-expressions.md` Accepted; decisions 5A, 2A and round 7b recorded.
2. ok: SHARED-EQUAL-001 and -003, RH1001-001/-002/-003/-005, RH1002-001 match the diff (nullable/tuple look-through, collection expression on `[`).
3. ok: SHARED-EQUAL-003 added in sorted position.
4. ok.
5. ok: RH1001 and RH1002 pages state nullable/tuple keys and collection expressions.
6. ok: anonymous types/records question answered (3A), follow-up candidate recorded in 00-lead.md.
7. ok: SHARED-EQUAL-003 covered.
8. ok: all new tests listed in 05 carry their IDs (SHARED-EQUAL-003, RH1001-001/-002/-003/-005, RH1001-004 alias); each requirement under "Examples for the tests" is tagged.
9. ok.

### thoenissen/Reihitsu#1296
1. ok: `rh1002-more-methods-and-query-clauses.md` Accepted; decisions 1A and P21 recorded.
2. ok: RH1002-001, -002, -005 and new RH1002-006 match the diff (method list, factories, `group`/`join` keyword location).
3. ok: RH1002-006 added in sorted position.
4. ok.
5. ok: RH1002 page lists the new methods, factories, and clauses; the how-to-fix addition is a user hint, not a withheld-fix note.
6. ok.
7. ok: RH1002-006 covered.
8. ok: query tests tagged RH1002-006 and RH1002-005.
9. ok.

### thoenissen/Reihitsu#1297
1. ok: covered by the first change doc (SHARED-EQUAL-004 new; decision 3A recorded).
2. ok: SHARED-EQUAL-004 matches the key-comparer-parameter check in the diff.
3. ok: SHARED-EQUAL-004 added in sorted position.
4. ok.
5. ok: RH1002 page says "IEqualityComparer<T> for the compared keys".
6. ok.
7. ok: SHARED-EQUAL-004 covered.
8. ok: `VerifyValueComparerDoesNotExemptTheOperation` and `...ForEveryDictionaryFactoryAndNamedArgument` tagged.
9. ok.

## Notes
- Check 1: the lane is behavior change with change docs; #1297 alone would be a bug fix, but the lead recorded answer 1 (one run, all in the behavior-change lane), and its requirement SHARED-EQUAL-004 is new, so the change doc covers it.
