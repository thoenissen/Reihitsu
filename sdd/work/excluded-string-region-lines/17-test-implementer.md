Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Repair round 2, finding 4 of handover 16. Five new cases (a data row counts as one case), all green on the shipped code, as a missing test for existing behavior has to be. The prompt carried no intended fix and no hoped-for verdict. The expected values come from FMT-PIPE-044 and FMT-PIPE-035.

## Tests

All in `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests.cs`, through `FormatNodeInDocumentAsync` with the members as parts; each case runs LF, then CRLF, two passes each.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NestedConditionalGroupInsideAPartStaysAsWrittenNextToAnOpeningOfAString` (`#elif`, `#else`, `#endif`, every directive of the group) | FMT-PIPE-035, FMT-PIPE-044; FC-017, FC-020 | `AssertFormatsAroundMembers` | pass, 4 |
| `NestedConditionalGroupInsideAPartLosesWhitespaceAtTheEndOfItsLinesNextToARegularString` | FMT-PIPE-035, FMT-PIPE-044; FC-003 | same | pass, 1 |

## The tests can fail

A throwaway clone outside the repository, one build, with a switch in `KeptParts.GetDirectivesInFront` that removes the named arms. The whole class (16 cases) ran each time:

| Arms removed | Cases that fail |
|---|---|
| none | none |
| `#elif` | `#elif`; every directive of the group |
| `#else` | `#else`; every directive of the group |
| `#endif` | `#endif`; every directive of the group |
| all three | the four cases next to an opening |

The two failures without the `#elif` arm were read: the only difference is the three spaces lost at the end of the `#elif` line, as finding 4 describes. The messages of the other runs were not read. Each case asserts LF first, so a removed arm stops it there; that CRLF fails too was not shown separately.

## Not covered, and why

- The regular-string case passes with every arm removed: the whitespace at the end of the line goes either way. It pins the other side of the opening, not an arm.
- Active `#elif`, `#else`, and `#endif`: finding 4 knows no visible output that depends on their arms, and none is specified, so there is nothing to assert.
- Inactive `#if`: it takes the default arm, as `#pragma` does, which the existing cases pin. The group case holds its line too.
- The code fixes (RH5110 and the others on the layout-only mode): `rg GetDirectivesInFront` finds one call, in `KeptParts`, which every one of them reaches through the entry point tested here; their kept lines are pinned by the tests of handover 12.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~LayoutOnlyModeKeptDirectiveLine"
scripts/test.sh --project architecture
```

The class: all 16 cases pass. Architecture: all 368 pass.

## Follow-up candidates

_None._
