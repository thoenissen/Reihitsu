Role: test implementer
Commit: 4c47127853467bc902efc82be9f99dbe182a276e
Verdict: tests written

The commit is the head this change was made on. Only requirement tags changed, by decision 1 in `00-lead.md`; no test was added, removed, or changed in what it asserts.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PartialMemberDocumentationTests`, 34 tags | SHARED-DOC-022, formerly tagged SHARED-DOC-020; other tags unchanged | unchanged | not run |
| `PartialMemberOpenDocumentationTests`, 9 tags | SHARED-DOC-022, formerly tagged SHARED-DOC-020; other tags unchanged | unchanged | not run |

- All 43 occurrences were `[Requirement]` attributes; no comment in the two files named the ID.
- Neither file held SHARED-DOC-022 before, and replacing it with SHARED-DOC-020 again gives both files byte for byte as they were at the commit above. So nothing else changed, line endings included.
- The run's test files are the four that differ from `main` (e810b121): these two, `PartialMemberDocumentationTestsBase`, and `PartialMemberInheritdocTests`. None of them holds SHARED-DOC-020.
- The tracked test files that still hold SHARED-DOC-020 are those of RH8102, RH8103, RH8109, RH8110, and RH8202; each equals `main`.

## Not covered, and why

No build, format, or test run: the lead assigned them to the cleaner, on the tree that also holds the ID in the production comments. No new test: no requirement text or example changed.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation.PartialMember"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
