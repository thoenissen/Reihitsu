Role: spec author
Commit: 23c86ba68df05c79a9223677ba669666cf2718bd
Verdict: spec written

Written: `sdd/specs/analyzer/RH5119.md` (new), `sdd/changes/2026-12/extern-alias-line-rule.md` (Status: Draft), `documentation/rules/RH5119.md` (new), the RH5119 row in `src/Reihitsu.Analyzer.Package/README.MD` and in `sdd/specs/README.md`, four ledger lines, and two sentences in `sdd/specs/analyzer/RH5114.md`.

## Changed requirements

- RH5119-001 — An extern alias directive on the line of the header element in front of it is reported — added (answers 1A, 2A, 3A)
- RH5119-002 — The diagnostic is on the directive — added
- RH5119-003 — The fix moves the directive onto its own line — added (answers 1A, 2A)
- RH5119-004 — No fix across text the parser skipped — added

RH5114 has no changed requirement: its non-goal about extern alias directives now points to RH5119, and the sentence above the extern alias example of RH5114-001 says that RH5119 reports the second extern alias directive.

## Examples for the tests

RH5119-001, RH5119-002, RH5119-003, RH5119-004. The issue asks for comments and CRLF in the gap, and for formatter output that the rule does not report.

## Examples checked

Every C# block of the spec (22) and of the change doc (16) was written to its own file with the markup removed.

- RH5119-001, -002, -003 — `scripts/compile-fixture.sh`: parsed only; the one remaining error is CS0430 ("The extern alias 'X' was not specified in a /reference option"), because no reference defines the alias. No other error in any block.
- RH5119-004 — `scripts/compile-fixture.sh`: CS0430, and CS1022 for the `)`, which the example needs. Parsed with the Roslyn version the repository references: both directives are in the tree, and the `)` is skipped-tokens trivia behind the first semicolon.
- RH5119-001 to -003, reported spans and fix results — RH5119 does not exist yet, so the same blocks with `using X = System.Int32;` in place of `extern alias X;` ran through `scripts/apply-fix.sh RH5114` (LF and CRLF). RH5114 gives the results shown for the fix examples whose split line is the first directive's line: file, namespace, file-scoped namespace, opening brace, code behind the directive. For the input with two differently indented lines, RH5114 writes column 0 (SHARED-USING-010) where RH5119-003 states two spaces; see *Internal choices*. RH5114 also reports a using directive behind an alias, so the block `extern alias X; using System;` has no counterpart in this check.
- `scripts/apply-fix.sh --diagnostics-only` on the spec's blocks: RH5104 reports each comment that shares a line with code; RH5114 reports only the using directives behind an extern alias directive; RH5204 reports the moved line of the opening-brace example and the lines indented by two spaces; RH5501 reports nothing.
- `scripts/format.sh` on the spec's blocks: in 20 of 22, every extern alias directive starts its line. It refuses the comment that spans lines (unsupported syntax) and the block with the syntax error.
- `scripts/test.sh --project architecture`: 365 passed, 3 failed, all because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`. The tests of `Reihitsu.Analyzer.Test` that read rule pages and the package README were not run.

## Output questions

**1 · RH5119 (new rule) · Extern alias directives must be placed on separate lines — texts and severity**

Input:
```csharp
extern alias X; extern alias Y;

class C
{
}
```

Before (`main`): no such rule.

After, A (recommended): `extern alias Y;` is reported as a warning, and the rule is enabled by default.

| Text | After, A |
|---|---|
| Title and message | `Extern alias directives must be placed on separate lines` |
| Code fix | `Move extern alias directive to a new line` |

The table is complete. The rule page repeats the title.

After, B: other texts, another severity, or off by default, as you name them.

Why A: the texts are those of RH5114 (`Using directives must be placed on separate lines`, `Move using directive to a new line`) with the other directive's name, and RH5114 is a warning that is enabled by default.

## Internal choices

- RH5119-003 states the indentation as that of the line the fix splits, in the words of the recorded answer 1A, and not as SHARED-USING-010 does for using directives (the line of the block's first directive). The results differ only where the split line is another line with another indentation. Question 1 also said "as the RH5114 fix does", which is true for its input and not for this one. Alternative: extend SHARED-USING-010 to extern alias directives; the change doc shows the case under visible output change 1.
- No requirement for a split line that begins inside a comment: that comment shares the line with code, RH5104 reports it (checked for `/** … */` in front of `namespace N;` too), and SHARED-FIX-017 withholds the fix. Alternative: repeat it in RH5119.
- RH5119-004 is a requirement of the rule, as SHARED-ATTR-032 states the same for the attribute rules. It withholds a fix for a rare class, so it is no output question. Alternative: a statement in `shared/` for all fixes, which is wider than the issue.
- The change doc records the RH5114 edits as text only, since what RH5114 reports is unchanged.

## Follow-up candidates

_None._

## Not written

The resource entries, their wrapper properties, and the `documentation\rules\RH5119.md` line in `Reihitsu.sln`, next to the line of RH5118.
