Role: test implementer
Commit: <set below>
Verdict: tests written

Repair round 1, finding #2 of 06-auditor.md, decision 7 of 00-lead.md, after the spec author's clarification of SHARED-CASING-004 (08-spec-author.md, 6008e8c). Tags only; no assertion changed, no test added. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Naming/RH4111PrivatePropertyCasingAnalyzerTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PropertyWithoutAccessibilityModifierInUnionIsReportedAsPrivate` | SHARED-CASING-004, RH4111-001 (tags added; was untagged) | `Verify(source)` | pass |
| `PropertyWithoutAccessibilityModifierInExtensionBlockIsReportedAsPrivate` | SHARED-CASING-004, RH4111-001 (tags added; was untagged) | `Verify(source)` | pass |

Both tests match the new RH4111 example of SHARED-CASING-004 (union and extension-block parts) and take the same two tags as their record-struct and nested-in-interface siblings, as 08-spec-author.md names.

## Scenarios (bug fix)

Not applicable: no reported bug.

## Not covered, and why

- Other tags the clarification might move: checked every RH4106–RH4109 and RH4111–RH4114 test whose fixture holds a record struct, union, extension block, or interface (`grep` for `record struct`, `union `, `extension(`, `interface`). The record-struct and nested-in-interface tests already carry SHARED-CASING-004 (02-test-implementer.md). The interface-public tests (RH4109 `ContainingTypeDoesNotChangeTheAccessibilityGroup`, RH4114 `PublicPropertiesOfEveryKindAreCheckedWhileOtherGroupsAreNot` and siblings) cover a case the old wording already named, so the clarification does not change whether they derive from the requirement; left as they are. No union or extension-block field test exists, and none is needed: neither container declares instance fields (08-spec-author.md, internal choices).
- No new example test: the new RH4111 example is covered in full by the four tagged tests (record struct, union, extension block, class nested in an interface with the interface property unreported).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH4111PrivatePropertyCasingAnalyzerTests|FullyQualifiedName~RH4106PrivateFieldCasingAnalyzerTests"
```

Result: 94 passed, 0 failed (tree included the implementer's uncommitted RH7104 repair).

## Follow-up candidates

_None._
