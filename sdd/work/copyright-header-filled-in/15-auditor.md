Role: auditor
Commit: b2007ab8cc94010f6cbd0ebc0e0dcf720e4f9554
Verdict: findings

## Scope

Full audit, first of the run. Head b2007ab8, base `origin/main` efa8befc, which is `refs/heads/main` on the remote and merged into the head. The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/analyzer/RH0001.md` RH0001-006 (sentence on settings of placeholders), `sdd/specs/analyzer/RH8402.md` RH8402-010; `CopyrightHeaderTemplateResolver._placeholderPattern` and `_fillablePlaceholderPattern` | FC-015, FC-002 | – | same requirement | The changed sentence of RH0001-006 demands a setting for every placeholder `{name}` in `copyrightText` and now refers to RH8402-010, which the run adds and which says that every name without a brace can be a placeholder, "such as `my key`". The code demands a setting only for names of ASCII letters, digits, and `_` that do not start with a digit. Counterexample, run with `apply-fix.sh --diagnostics-only RH0001`: `{ "copyright": { "copyrightText": "// {my key}" } }` gives no diagnostic, where the specs demand "The placeholder 'my key' … has no matching setting"; the RH8402 fix writes `// {my key}` to the file. Failing members, run in one text: `{company-name}` (hyphen), `{2026}` (starts with a digit), `{é}` (no ASCII letter); by the pattern also a dot and the empty name `{}`. Holding: `{company}` without a setting is reported; `{company-name}` with a setting is filled in; `{{a}}` and `{a{b}}` name the same inner placeholder in both patterns. The gap is older than the run, but the run wrote the definition that makes the sentence false and the second pattern next to the first, and no test pins the difference. `00-lead.md` holds it as a register candidate. | Keep the output and state it: RH0001-006 demands a setting only for a placeholder whose name is an identifier (an ASCII letter or `_`, then ASCII letters, digits, or `_`); other text in braces is ordinary text of the header unless a setting has that name. Add an example and a tagged test for `"// {my key}"` without a setting, and drop the register candidate. Recommended over reporting every name, because braces with other text can be meant as text, and such a configuration would stop working (RH8402 silent, `reihitsu-format` exits with 2). This is a visible output, so it needs a row under `Decisions taken` and a line under `Review notes`. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the filled-in header a comment header (`IsCommentHeader`) | The whole header without white space at its ends; `//` form: each line at the five line terminators; `/* */` form: all trivia of the parsed text | The same method decides RH0001 and the RH8402 fix; the fix writes the same `ResolveHeader` text | What is judged and what is written differ only in white space at the ends. Lines are split where C# ends a `//` comment | ok |
| `HoldsOnlyComments` | All leading trivia of the end-of-file token, and that no other token and no parse error exists | What C# reads. Run: code, a stray `}`, `#:package`, U+0000, U+180E, U+200B between comments are reported; tests cover directives, conflict marker, unclosed comment, U+FEFF, U+001A | Reads the compiler's result, models nothing (FC-044) | ok |
| Withhold the fix (`RegisterCodeFixesCoreAsync`) | The header filled in for the document's file name | RH0001 checks the same header with `{fileName}` as written | Reached only by the file's name; insertion, replacement, and `#!` pass the same guard; a missing configuration gives an empty header, no fix | ok |
| What a fillable placeholder is | Any brace pair without a brace inside, in the text and in each value | `_placeholderPattern`, which decides whether a setting is missing | Names differ | finding 1 |
| Placeholder inside its own value | Names of the settings whose values are open on the way to it | None | Left again behind the value, so siblings are filled in (`// 12{a} 21{b}`) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Comment header check | `CopyrightHeaderTemplateResolver.IsCommentHeader`; callers `ConfigurationManager`, RH8402 code fix. The private method of `ConfigurationManager` is gone | one owner |
| Filling in placeholders | `CopyrightHeaderTemplateResolver.FillInPlaceholders` through `ResolveHeader`; callers RH8402 analyzer, RH8402 code fix, `ConfigurationManager` | one owner |
| What the name of a placeholder is | `_placeholderPattern`, `_fillablePlaceholderPattern`, both in that class; stated in RH8402-010 only | finding 1 |
| Line terminators, white space at line ends | `LineEndingUtilities`, reused | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH0001, the header tests from `HeaderLineOfAPlaceholderValueWithoutLineCommentIsReported` to `HeaderBehindAByteOrderMarkIsReported` | Exactly the comment headers in one of the two forms are valid | A missing, extra, or differently worded or placed diagnostic | `VerifyConfiguration`, exact message and position; both sides of each boundary | adequate |
| RH0001 `PlaceholderValueInFrontOfTheCopyrightTextIsFilledIn`, `PlaceholderInsideAPlaceholderValueIsFilledInInAnyOrderOfTheSettings`, `HeaderThatIsACommentOnceThePlaceholdersInsideItsValuesAreFilledInIsValid`, `ValueThatNoWrittenOutPlaceholderNamesDoesNotCount` | The order of the settings does not matter | Another result in one order | Given and reversed order | adequate |
| RH0001 `PlaceholderWhoseNameHoldsASpaceIsFilledIn` | Such a name is filled in | No diagnostic for a value with a line break | exact | adequate; the case without a setting is missing (finding 1) |
| RH0001 `PlaceholderWithoutAStringSettingIsNoCommentHeader` | Both problems are reported | One of them missing | exact | adequate |
| RH8402 `FixIsWithheld…` (5) | No action for the file, still reported, other files fixed | A registered action, a changed file, an unfixed `D.cs` | `VerifyFixIsWithheldForFileName`: counts actions, single and Fix All, LF and CRLF | adequate |
| RH8402 `FixWrites…` (3), `PlaceholderInTheNameOfTheFileStaysAsItIs` | The exact header is written and then accepted | Another text, or a second diagnostic | exact text, LF and CRLF | adequate |
| RH8402 tests of RH8402-010 through `VerifyHeaderInAnyOrderOfTheSettings`, and `FileWithTheHeaderOfTheOtherReadingIsReported` | One header in either order; the other reading is reported | Another text in one order | exact text, both orders, LF and CRLF | adequate |

Visible output (check 10): every changed or new expected value follows from batches 1 to 4 or from rows 1, 2, 4, 6, 9 of `Decisions taken`, except finding 1. The rule pages are unchanged and still true.

## Failure classes dismissed

- FC-001, FC-003, FC-016, FC-044 — traced under *Guard scope*; both sides of each boundary have tests.
- FC-004, FC-005, FC-019, FC-020, FC-021 — which text the fix replaces is unchanged; directives inside a header are reported.
- FC-006 — the header written is comments only; the file-name case is withheld.
- FC-007, FC-008, FC-009 — an offered fix always writes a non-empty header; analyzer and fix use the same text; Fix All is tested next to a withheld file. An accepted header that the formatter changes is older and registered.
- FC-017 — see *Assertion adequacy*.
- FC-018, FC-022 to FC-030, FC-036, FC-045 — no node, name, or type is rewritten.
- FC-010 to FC-014, FC-038 to FC-043 — no formatter or precheck code is changed or newly called.
- FC-031 — the changed summaries and comments describe the new code; `ConfigurationManager` keeps no text about the moved check.
- FC-032 — no result from before the merge is relied on; the Release build of the head is green, and the validator still runs.
- FC-033, FC-034, FC-035 — the issue's three configurations are tested in their shape, and were run here: all three are reported. Expected values come from the spec examples.
- FC-037 — no text-only claim.
- FC-046 — recursion per setting: a chain of 20000 settings that each name the next finishes (5.6 s for the whole tool, 4.6 s with 500). Nine settings that all name each other finish (5.1 s, 4.5 s with seven); more is row 10 of `Decisions taken`. The parse runs once per configuration or fix, only for the `/* */` form.
- Matrices — none applies: no token is removed, no gap joined, no node handled, no column computed. *Cost on the analyzer path* is under FC-046.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None_ beyond those in `00-lead.md`; its second one becomes finding 1.
