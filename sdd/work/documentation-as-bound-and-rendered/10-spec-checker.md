Role: spec checker
Commit: 373ae36
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The two inputs open for batch 3 in `00-lead.md` are not reported.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 6 | `sdd/changes/2026-12/documentation-as-bound-and-rendered.md`, *Visible output changes* and its "Nothing changes for these neighbours" list | A visible output change is not listed and has no recorded answer: RH8031 now reports the `extension` keyword when a top-level `<Include>` brings in a summary that is without text only under the new definition, such as `<summary><para/></summary>` or `<summary>&#x200B;</summary>`. The doc names only "an empty summary" and lists it as unchanged, and decision 9 of `00-lead.md` rests on "it is today's output", which holds for `<summary></summary>` alone. RH8031-001 already states the new output | spec author (the lead asks, or records the answered pattern that gives it) |

## Output questions

**1 · RH8031 · Extension declarations must have summary text — a summary without text that `<Include>` brings in**

`docs.xml` holds `<doc><markup><summary><para/></summary></markup></doc>`. Input:

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <Include file='docs.xml' path='doc/markup/*'/>
    extension(string value) { }
}
```

| | RH8031 on the block |
|---|---|
| Before (`main`) | not reported |
| On this branch | on `extension` |

- *On this branch* was run with a temporary test (LF; the helper stops at the first failing line ending), now deleted, for `<para/>`, `&#x200B;`, and an empty summary: all three are reported on `extension`.
- *Before* was read from the removed `ExtensionDocumentation.HasContent`, not run: a child element or a zero-width space counted as content, and an empty summary did not.

## Checked
1. Change doc required, present, `Accepted`, no task list, has `Visible output changes`: finding 1.
2. Specs match the diff: ok. The diff of `src/` was read against SHARED-DOC-009, -010, -012, -014, -024, RH8030-001 to -003, RH8031-001 to -003, RH8101-001, and RH8306-001; no contradiction found.
3. IDs: ok. RH8030-003 is the only new ID, next free, at its sorted position; none removed.
4. Code owners and index: ok (`DocumentationText` in the shared spec and `specs/README.md`; `SpecConsistencyTests` part of the architecture run).
5. User documentation: ok. The pages of RH8030, RH8031, RH8032, RH8101, RH8104, and RH8306 were read; none contradicts the specs, and none needs a change.
6. Open questions routed: finding 1; otherwise ok. The questions of the spec author and the skeptic are answered, and the one follow-up candidate is under `Follow-up candidates`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Requirement tags: ok. The added test methods carry the tags the tables of `05-test-implementer.md` and `09-test-implementer.md` list; the cost tests are listed against FC-046 only and are untagged. Every requirement under `Examples for the tests` is tagged on an added test.
9. Nothing left behind: ok; `sdd/work/` holds only the folder of this run.

The temporary test of finding 1 was built into the Release analyzer test assembly; a run with `--no-build` before the next build would still find it.
