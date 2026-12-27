Role: auditor
Commit: 0da63d7c9cdeeca4a3fea90ace0cc1c359bf5590
Verdict: pass

## Scope

Repair delta against b2007ab8, after repair round 2. Head 0da63d7c, base `origin/main` efa8befc, which is `refs/heads/main` on the remote and merged into the head. The diff is what handovers 16 to 19 describe: the change doc, the specs of RH0001 and RH8402, one XML comment, and tests of the two rules. No production code changed. The repair rewords the requirement the finding is about and changes no output, so the scope did not grow and a delta audit is enough. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous finding:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | RH0001-006 now demands a setting only for a name of ASCII letters, ASCII digits, and `_` that does not start with a digit, which is exactly `_placeholderPattern`. RH8402-010 keeps the wider name, which is exactly `_fillablePlaceholderPattern`, and points to RH0001-006. All members the finding listed are examples of the requirement or follow from its sentence, and five of the six have tests: `{my key}`, `{company-name}`, `{2026}`, `{é}`, `{}`. The dot (`{a.b}`), run here, is not reported either. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does a placeholder need a setting (unchanged code, newly specified) | `copyrightText` only, name `[A-Za-z_][A-Za-z0-9_]*`, without `{fileName}` | `_fillablePlaceholderPattern`: any name without a brace, in `copyrightText` and in every value | They answer two questions, and the spec states both. Every name of the first is a name of the second, and both read the inner braces of `{{my_key}}`. Run with `apply-fix.sh --diagnostics-only RH0001`, LF and CRLF, without a setting: `{Company1}` reported; `{a.b}`, `{ company }`, `{a:b}`, and a name with a tab not reported. The RH8402 fix writes `// { company }` and is then clean | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which placeholder needs a setting | Code: `CopyrightHeaderTemplateResolver.GetPlaceholders`, one caller, `ConfigurationManager.ValidateCopyrightConfiguration`. Spec: RH0001-006; RH8402-002 and RH8402-010 refer to it | one owner |
| What the name of a placeholder is | Code: `_fillablePlaceholderPattern`. Spec: RH8402-010; RH0001-006 refers to it | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH0001 `PlaceholderWhoseNameNeedsASettingIsReportedWithoutOne` (4) | Such a name without a setting is reported | No diagnostic, or another name in it | `VerifyConfiguration`, exact message and position | adequate |
| RH0001 `PlaceholderWhoseNameNeedsNoSettingIsValidWithoutOne` (7) | Every other name is not reported | Any diagnostic; fails when the pattern takes every name | same, no diagnostic expected | adequate; covers the first and a later character of the name |
| RH0001 `PlaceholderWhoseNameNeedsNoSettingIsFilledInWithOne` (5) | The same names are filled in with a setting | No diagnostic, because the text as written is a valid header | same, value with a line break | adequate; keeps the input of the test it replaces |
| RH8402 `PlaceholderWhoseNameNeedsNoSettingStaysAsWrittenWithoutOne` (5) | The header holds the text as written | Another text written, or a second report | `VerifyHeaderInAnyOrderOfTheSettings`: exact text, LF and CRLF | adequate |

Visible output (check 10): every expected value of these tests is today's output on `main`, whose pattern is identical. Row 11 of `Decisions taken` decides it as recommended, under the maintainer's go-ahead, and the change doc says that the maintainer was not shown the case. The rule pages are unchanged and still true. Row 11 has to appear under `Review notes` of the pull request.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — the qualifiers of the new sentence (ASCII, first character, `copyrightText` only) each match the pattern or its one call; both sides are tested.
- FC-015, FC-016 — see *Policy ownership*; no third pattern or private copy.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the expected values follow from the requirement and equal the output of `main`.
- FC-031 — the changed summary of `_placeholderPattern` states what the pattern matches.
- FC-032, FC-037 — the only production change is that comment; `18-cleaner.md` quotes `TEXT-ONLY PROOF: PASS` for it and the test results after it.
- All other classes and the matrices — the repair changes no compiled production code; the dismissals of `15-auditor.md` stand.

## Architecture findings

_None._

## Hints

- `"// {copyrightText}"` is reported as a placeholder without a setting, as on `main`, although the section has a property of that name. RH0001-006 decides it: only every *other* property of the section is the value of a placeholder. No change needed.

## Follow-up candidates

_None_ beyond the one in `00-lead.md`.
