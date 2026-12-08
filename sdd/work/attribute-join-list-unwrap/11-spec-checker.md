Role: spec checker
Commit: c64271b
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `src/Reihitsu.Core/AttributeTargetUtilities.cs` (`BuildMergedList`) against `sdd/specs/formatter/structural-transforms.md` FMT-STRUCT-029 and `sdd/changes/2026-12/attribute-join-list-unwrap.md` | The diff changes merge behavior: the merged list's `]` loses its leading whitespace and line breaks in the merge itself (decisions 13, 16), so `[A⏎    ] [B]` is clean after one pass, on indexer and type-parameter owners as well (outputs that stay the same on `main` after two passes). No requirement states it: FMT-STRUCT-029 says only "the merge writes no whitespace" and that one line break remains behind the merged list; the change doc does not mention the one-pass guarantee. Three tests are tagged for it (FMT-STRUCT-029, FMT-SPACE-004). The side effect of decision 17 (`[A⏎⏎    ] [B]` now one line) is also not written down. Add a sentence to FMT-STRUCT-029 (or its Why) and to the change doc, and a note on the second case. | spec author |

## Checked
1. Change doc: ok (Accepted; new requirement FMT-BREAK-062 changes intended behavior; Visible output changes present; Decisions record answers 1A/2A and the decisions that follow them).
2. Specs match the diff: finding 1. Otherwise FMT-BREAK-062, FMT-BREAK-012/027/061 pointers, and the changed FMT-STRUCT-029 example match; `LineBreakListRewriter` is a code owner in `line-breaks.md`; the removal of FMT-BREAK-013 from the Uses of `structural-transforms.md` matches the removed body reference.
3. IDs: ok (FMT-BREAK-062 is the next free number, sorted after 061, none removed or reused).
4. Code owners: ok. The architecture project passes (SpecConsistencyTests included); `AttributeTargetUtilities` is not a header owner of a touched spec and no owner was renamed; `sdd/specs/README.md` is unchanged, needs no update.
5. User documentation: ok (no rule page affected; no diagnostic change).
6. Open questions: ok (00-lead.md records no open question; the decisions are covered by answers 1A/2A; follow-up candidates are under `Follow-up candidates`).
7. Coverage: `scripts/test.sh --project architecture` gave "Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282"; FMT-BREAK-062 has covering `[Requirement]` tests.
8. Test tags: ok (the 34 new FMT-BREAK-062 tests, the renamed tests, and the three code-fix tests carry their tags; the cost test is a FC-046 test and carries none, which is not a finding).
9. Nothing left behind: ok (`sdd/work/` holds only this run's directory; the lead deletes it before publishing).
