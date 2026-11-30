Role: auditor
Commit: 577ec2f770452186f9c37f90199a43b9e230b970
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head 577ec2f770452186f9c37f90199a43b9e230b970 is checked out, with a clean tree. `origin/main` is 2857c2008c8e34ed450bd5358e9509e772325873; I fetched it again and it matches the prompt. It is an ancestor of the head, so the branch is merged with it. The diff against that base is what the handovers describe: one production file (`src/Reihitsu.Analyzer/Data/ConfigurationManager.cs`), five test files, the RH0001 spec, SHARED-LIMIT-001, `requirement-ids.txt`, the change doc, the rule page `documentation/rules/RH0001.md`, and `sdd/work/`. `scripts/lane-check.sh behavior-change` says: confirmed.

Issue: thoenissen/Reihitsu#1867 (`agent-filed`). Requirements under audit are RH0001-008 and RH0001-009 (new), RH0001-002 (its exception), the `Why:` of RH0001-007, and SHARED-LIMIT-001.

FC-032 check: the cleaner split `ParseDesign` and `ParseConfiguration` after the implementer's full run. The cleaner's focused run did not include RH2009 or RH2111. I re-ran `scripts/test.sh --project analyzer --filter "…RH2009…|…RH2111…|…RH0001…"` at head: Passed 381, Failed 0.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | None. | – |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a root name a repeated section? (`readSectionNames.Contains`, `ConfigurationManager.ParseConfiguration`) | The decoded property name (`GetString()`), compared with `StringComparer.Ordinal` against the names that `ParseSection` reported as known | `ParseSection`'s `switch` (`copyright`, `design`, `naming`; default unknown). Only a `true` return records the name | Same name string, same comparison (`switch` on string is ordinal). A known section with an invalid value (`1`, `null`) returns `true`, so it is recorded; the later object counts as the repeat (RH0001-009, maintainer answer (d)). An unknown section is never recorded, so each occurrence is reported as unknown (RH0001-008) | holds |
| Is a `copyright` name a repeated setting? (`readSettingNames.Add`, `ParseCopyright`) | The decoded name, ordinal, recorded before its value is parsed. The `fileName` check runs first and `continue`s | RH0001-008: "every placeholder setting" and `copyrightText` are settings, and `fileName` is reserved at each occurrence. `Placeholders` is a `Dictionary<string,string>` with the default (ordinal) comparer, so `company`/`Company` are two keys there too | Each name except `fileName` is a setting, so recording it before the parse matches "known". The ordinal check for `fileName` matches the reserved check that existed before. An invalid first value (number) is still recorded, and the later one is the repeat | holds |
| Is a `design` name a repeated setting? (`ParseDesign` / `ParseDesignSetting`) | The decoded name, ordinal. It is recorded only when `ParseDesignSetting` returns `true` (the five limits), whether or not the value is valid | The `switch` in `ParseDesignSetting`; RH0001-007's list of five settings | Same strings. The unknown and case-differing names (`MaximumMethodLines`) return `false` and are never recorded | holds |
| Is a `naming` name a repeated setting? (`ParseNaming`) | The decoded name, ordinal. It is recorded after the `switch` only for `allowedNamespaceDeclarations`; the `default` branch `continue`s first | The `switch` in `ParseNaming`; RH0001-005 | Same. An invalid first value (`"B"`) is recorded | holds |
| Which names are compared at all | Only property names that the four loops read. `SkipValue` (`JsonDocument.ParseValue`) consumes unknown sections, wrong-typed object values, the content of a repeated occurrence, and array entries without reading their names | RH0001-008: "only the names of the root object and of the section objects RH0001-009 reads" | Agree. No loop descends into a skipped value. A repeated section is skipped before `Parse*`, so nothing inside it is read or merged (RH0001-009, answer (c)) | holds |
| Location of the repeat diagnostic | `GetPropertyNameSpan`: from `TokenStartIndex + 1`, with the length of the raw `ValueSpan` (the escaped spelling), then converted from bytes to characters | The existing unknown-name and reserved diagnostics use the same helper (RH0001-002) | Same span helper. The escape test asserts 33 columns over `allowedNamespaceDeclarations`. The non-ASCII and CRLF tests pin the byte-to-character conversion and the line | holds |
| Merging of a later section (`??=` → `=`) | `configuration.Copyright/Design/Naming` assignment in each `Parse*` | The root loop never calls `Parse*` twice for one name | The `=` cannot replace an earlier section. `Parse*` runs only for the first occurrence, and a first occurrence that is not an object returns before the assignment, so the section stays `null` (RH0001-009, answer (d)) | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Reading `reihitsu.json` | `rg "reihitsu\.json\|Utf8JsonReader\|JsonDocument\|GetConfiguration\("` over `src/`: only `ConfigurationManager` parses. RH0001, RH4009, RH8402 (analyzer and code fix), and `ConfiguredLimitUtilities` call `GetConfiguration`. `LaneClassifier` names the file only as a path | one owner |
| Report a repeat and ignore the occurrence | `ConfigurationManager.SkipRepeatedOccurrence`, called from all four loops; `rg "appears more than once" src` finds only those four call sites | one owner |
| "Seen names" per object (ordinal set) | One `HashSet<string>(StringComparer.Ordinal)` per object in `ParseConfiguration`, `ParseCopyright`, `ParseDesign`, and `ParseNaming`. A set belongs to one object, and "known" belongs to each loop's own dispatch, which already existed per loop. Parity across the four loops is proven per loop by tests: repeat, three occurrences, unknown or reserved neighbour, and invalid first | holds (see *Hints*) |
| Which occurrence takes effect for consumers | Consumers read `Configuration.*` unchanged (`ConfiguredLimitUtilities.cs:22`, `RH4009…Analyzer.cs:48`, `RH8402…Analyzer.cs:70-73`, `RH8402…CodeFixProvider.cs:37`). None re-reads the file | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH0001…NamingSettingWrittenTwice / ThreeTimes / DesignSettingWrittenTwice (5 rows) / DesignSettingWrittenThreeTimes / CopyrightTextWrittenTwice / PlaceholderSettingWrittenTwice | Each later occurrence is reported once, on its name; the first occurrence is not reported | A missing or extra diagnostic, the wrong occurrence, or a span shifted by one column | `VerifyConfiguration` (the full diagnostic set) + new `InvalidConfiguration(…, endColumn)` (`WithSpan`, start and end) | adequate |
| RH0001…SettingNameWrittenWithJsonEscapeIsRepeatedSetting | Names compare after decoding; the span covers the escaped spelling | Raw-text comparison (no diagnostic), or a span over the decoded length (28 instead of 33) | `WithSpan`; the fixture is a raw literal holding the six characters `e` (`rg -c u0065` = 1), so C# does not decode it (FC-033) | adequate |
| RH0001…InvalidValueOfLaterSettingIsNotValidated / InvalidValueOfFirstSettingIsValidatedNextToLaterValidValue / InvalidFirstCopyrightText… / InvalidFirstNamingSetting… / FirstSectionThatIsNotObject… (3 rows) | The first occurrence is validated, the later one is not | A range or type error on the later value, a missing error on the first, or "required" missing for `copyrightText` | full set; spans on the names, start column on the values (existing helper) | adequate |
| RH0001…Design/Naming/CopyrightSectionWrittenTwice, DesignSectionWrittenThreeTimes, LaterCopyrightSectionIsNotMergedIntoFirst, UnknownSettingInLaterDesignSection…, LaterDesignSectionThatIsNotObject…, SettingRepeatedInsideLaterSection…, ProblemsInLaterNaming/CopyrightSection… | A later section is reported only as a repeat; nothing inside it is reported or merged | A diagnostic from inside the later section, or a placeholder error missing in the first section (a merge would satisfy it) | full set | adequate |
| RH0001…SettingRepeatedOnLaterLineIsReportedOnThatLine (LF, CRLF) | Line and column on a later line under both line endings | A wrong line or column under CRLF | `WithSpan` | adequate |
| RH0001 neighbour tests (SameNameInDifferentObjects, UnknownSetting/SectionWrittenTwice, SettingNameDifferingInCase, PlaceholderSettingsDifferingInCase, RepeatedArrayEntry, ReservedFileNameWrittenTwice, NameRepeatedInside{UnknownSection,WrongTypedValue,ArrayEntry}) | No over-reporting at each FC-002 qualifier | Any "appears more than once" | full set | adequate |
| RH2008…FirstOccurrenceOfRepeatedSettingHoldsTheLimit (6 rows) / LaterOccurrenceOfRepeatedSettingDoesNotTakeEffect (3 rows) | The value in effect is the first occurrence's, or the default when that one is invalid or absent | `N` (3 lines) reported or not against the limit 2. Every row flips if the later occurrence or a merge took effect | `VerifyLines`, full set with the limit in the message | adequate |
| RH2009…FirstOccurrenceOfRepeatedComplexityLimitHoldsTheLimit | 10 in effect, not 16 | `Score` (16) is not reported under 16 | `VerifyComplexity`, the limit in the message | adequate |
| RH2111…LimitOfLaterDesignSectionDoesNotTakeEffect (2 rows) / FirstOccurrenceOfRepeatedTypeLimitHoldsTheLimit | No merge; the first repeated value is in effect | `D` reported under 2, or `C`/`D` reported against 2 rather than 1 | `VerifyLines`, the limit in the message | adequate |
| RH4009…FirstOfRepeatedAllowListsTakesEffect / FirstOfThreeRepeated… / AllowListOfFirstNamingSectionTakesEffect / InvalidFirstAllowListLeavesRuleInactive | The first list, or no list, is in effect | `A` reported and `B` not (later list), or `C` reported (later `["B"]` in effect) | new `VerifyWithConfiguration` (full set) | adequate |

Not covered by a new test, and accepted: RH8402 silenced by a repeat. Under `coverage-first.md`, `RH8402…ConfigurationWithProblem` pins that any RH0001 problem silences RH8402, and the RH0001 tests above pin that a repeat is such a problem. The test-project limits (`maximumTestMethodLines`, `maximumTestTypeLines`) have their repeat diagnostic pinned by the `DesignSettingWrittenTwice…` rows. Their value is read through the same `ConfigurationCategoryDesign` object as the pinned production limits.

## Failure classes dismissed

- FC-001, FC-002, FC-003: traced under *Guard scope* above. Each qualifier ("known", "after its first", "decoded", "case-sensitive", "in one object") is an explicit condition, and both sides of each boundary are tested. They are not dismissed; they hold.
- FC-015, FC-016: traced under *Policy ownership*. All four loops carry the check, and each has its own cells. They hold.
- FC-017, FC-033, FC-034: traced under *Assertion adequacy*. They hold.
- FC-026 and the matrix *Picking the last element*: the first occurrence is picked by position. One occurrence is pinned by the existing valid-configuration tests. Two and three occurrences with distinct values (40/50/80, A/B/C) are tested for settings and sections. "Same element twice" is `CopyrightSectionWrittenTwiceIsReportedOnSecondName` (equal sections). They hold.
- FC-031: the summaries of `ParseConfiguration`, `ParseCopyright`, `ParseDesign`, and `ParseNaming` describe the first-occurrence rule. `ParseCopyrightPlaceholderValue` lost its `fileName` branch and its `propertySpan` parameter, and its summary and `<param>` list match. The new `ParseSection`, `ParseDesignSetting`, and `SkipRepeatedOccurrence` are documented correctly. It holds.
- FC-032: re-run after the cleaner's split (see *Scope*). It holds.
- FC-035: the expected values come from spec examples, and the 48 tests failed on the unchanged code (06-test-implementer.md). It holds.
- FC-004, FC-005, FC-019, FC-020, FC-021, and the matrices *Both sides of a removed token*, *Trivia in a gap*, *Documentation-comment ownership*: no C# tokens or trivia are edited. The input is JSON, and the default `Utf8JsonReader` rejects comments.
- FC-006, FC-022 to FC-025, FC-027, FC-029, FC-036, and the matrices *Parents of the handled node* and *Tokens that touch*: no C# rewrite, node type, or rename. FC-022 applies only as the escaped-name fixture, which is covered above.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: RH0001 has no code fix. The RH8402 code fix is unchanged and runs only on RH8402 diagnostics, which any RH0001 problem silences.
- FC-010 to FC-014, FC-028, FC-038 to FC-042, and *Tab width*: no formatter or CLI path reads `reihitsu.json`. FC-013 and FC-014 do not apply to a JSON configuration rule.
- FC-037: not a text-only claim.
- FC-044: no modelled compiler result. The repeat check reads the decoded name that `Utf8JsonReader` computes.

## Architecture findings

_None._ One component (`ConfigurationManager`) owns reading the configuration. Its shared step is in `SkipRepeatedOccurrence`, and its consumers read the result without re-deriving it.

## Hints

- **The four loops use three shapes for "record a known name".** The root and `design` loops use a `bool`-returning helper (`ParseSection`, `ParseDesignSetting`). `naming` uses an inline `switch` whose `default` `continue`s before the `Add`. `copyright` uses `Add`-before-parse. The behavior agrees, and each loop's tests prove it. The asymmetry exists only because the cleaner split the two methods that hit RH2008. The shapes do not differ in behavior, so this is not a finding.
- **RH4009-001 does not mention RH0001-009.** Its "missing" covers a first occurrence that is not an array only through RH0001-009's RH4009 example. SHARED-LIMIT-001 states the first-occurrence rule for limits explicitly. The behavior is specified in exactly one place (RH0001-009), so this is consistent; a reader of RH4009 alone does not see it.
- **`08-cleaner.md` carries `Commit: see git log`, not a SHA.** This is a handover-format slip. The cleaner's commit is aea7c07.

## Follow-up candidates

_None new._ The lone-UTF-16-surrogate crash (AD0001) is already recorded in `00-lead.md`. This change does not newly expose it: every property name already went through `GetString()` before the change.
