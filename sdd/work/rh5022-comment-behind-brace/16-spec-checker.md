Role: spec checker
Commit: 8ec473a
Verdict: findings

No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict that I used. Checked `git diff origin/main...HEAD`, the repair `git diff 413e0bc HEAD` in detail.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | SHARED-BLANK-011, FMT-BLANK-007, FMT-BLANK-010 against `BlankLineTokenCleanupRewriter.RemoveBlankLinesAboveGluedComment` (FMT-BLANK-018); change doc, *What*, second paragraph on the rare class | The specs say that the formatter leaves the blank line when a comment follows the run; FMT-BLANK-007 and FMT-BLANK-010 both end in "A blank line that SHARED-BLANK-011 keeps stays". The formatter removes it when that comment is glued to the token. FMT-BLANK-018 is no separate licence: it decides these lines "as it decides the blank lines directly before that token", which is FMT-BLANK-007 with the new exception. Decision 18 leaves the code as `main` has it, but no requirement says so. Either SHARED-BLANK-011 (and the change doc) excludes the glued comment, or the removal reads the same check (implementer and test implementer) | spec author |

Finding 1, run with `scripts/format.sh`; both outputs compile (`scripts/compile-fixture.sh`), so no user code breaks:

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c

/* d */ }
}
```

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
    /* d */ }
}
```

`scripts/apply-fix.sh RH5022` on the same input reports the line and offers no fix (`no-fix-offered`, LF and CRLF), as SHARED-BLANK-011 says, so the fix and the formatter disagree here. The formatter also removes the line with no brace in front: `a++;`, blank line, `/* b */ /// c`, blank line, `/* d */ }`.

## Checked
1. Change doc: ok. Required; `Accepted`; `Visible output changes` and `Decisions` present; no task list. The new class (reported, not rewritten) is recorded in `Decisions`; it follows answer 1 and withholds a rewrite for a rare class.
2. Specs match the diff: finding 1. The rest of the repair is stated by SHARED-BLANK-011, SHARED-BLANK-010 (missing brace), RH5022-004, FMT-BLANK-007, FMT-BLANK-010, SHARED-FIX-007, and SHARED-DIAG-010.
3. IDs: ok. SHARED-BLANK-011 is the next free number, one ledger line at its sorted position, none removed.
4. Code owners: ok. No type added or renamed; the new members sit in listed owners; `SpecConsistencyTests` pass within the run of check 7.
5. User documentation: ok. No rule page changed; the repair only withholds a fix, which a page does not note.
6. Open questions: ok. `11` and `12` leave no output question; F5 and the earlier candidates are under `Follow-up candidates`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.
8. Tags: ok. The tests of `13-test-implementer.md` carry the listed requirements; the cost tests carry none, as listed. Every example named by `11` and `12` is tagged.
9. Left behind: ok. Only `sdd/work/rh5022-comment-behind-brace/`.

Note for the lead, not a finding: the missing-brace repair also ends a report `main` makes (`class C`, blank lines, `int x; }`), so "`main` reports nothing for the missing brace" in decision 13 is not exact, as `11-spec-author.md` already says. SHARED-BLANK-010 states the behavior.
