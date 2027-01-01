Role: auditor
Commit: 8b86eadbdfcdde8c89d80769b6e5ed51b4cff9c2
Verdict: pass, text cleanup

## Scope

Full audit of the whole diff. Head `8b86eadbd`; `origin/main` is `80f77a3d0` (`git ls-remote`, same as the prompt) and is merged. The compiled part of the diff is one provider and one test class, as the handovers describe. `scripts/lane-check.sh bug-fix`: confirmed.

Own sweep, outside the repository: 17 fixtures, `scripts/apply-fix.sh RH2005`, LF and CRLF: 10 runs fixed, 24 withheld, 0 invalid-result, 0 not-converged. Six fixtures had to be fixed and were; in the one with a `required` field next to others, only that field stays.

- Withheld: `required` in an `#elif` branch; in a nested `#if`; for two declarators; as a label; behind an attribute list with an unrelated `#if`; in an excluded tail of the file; read in an interpolation hole; next to `/**/` in excluded code; on a generic `abstract record`; behind a verbatim interpolated string, and behind a `/* */` comment, that the active branch opens over an `#else` line (SHARED-FIX-012).
- Offered: the word in an interpolation format clause, a raw interpolated string, a verbatim, raw, and UTF-8 literal, on `#region`, `#if`, `#elif`, and behind `#endif`, and as `r\u0065quired`. Each of these results also compiles with `NEVER` defined (`scripts/compile-fixture.sh`).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH2005.md`, RH2005-006, last sentence of the paragraph "Nothing else withholds the fix" | none (check 7, text) | – | PR-introduced | "A `required` that only becomes code in another build because an excluded branch there opens a string or a comment": read as written, the branch is excluded in the other build, and such a branch opens nothing there. The gap of SHARED-FIX-012 is a branch that the analyzed build excludes and the other build compiles | For example: "because a branch that the analyzed build excludes opens a string or a comment there". Owner: spec author |

Finding 1 is confined to specification prose: no requirement ID, example, code, diagnostic, or rule metadata depends on the sentence.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The field is `required` in this build | `fieldDeclaration.Modifiers`, the whole list | The analyzer's `HasPublicAccessibility` and the edit in `DeclarationModifierUtilities.AddAccessibilityModifier` read the same list | yes | holds |
| Another build can make the field `required`, excluded word | All disabled text of the file, whole word, as soon as a conditional directive exists | RH2005-006, first bullet. `\b` counts the characters of identifiers as word characters; where it differs (a spacing combining mark behind the word), it only withholds more | yes | holds |
| Another build can make the field `required`, active word | Every token of the file outside trivia, text `required`, interpolated string text left out | RH2005-006, second bullet. `@required` and an escaped spelling have another token text, and neither is the modifier | yes | holds |
| The file has one build only | `#if`, `#elif`, `#else`, `#endif` anywhere in the file, the end-of-file token included; the walk skips only nodes without directives | `SyntaxTriviaUtilities.IsConditionalDirective` | yes | holds |
| Hidden code in an active string or comment | The base provider decides it before this guard | SHARED-FIX-012 | the two guards together cover the strings and comments of the active branch | holds |
| A field in another file | not inspected | A field's modifiers stand in one file, so no other file can add one | yes | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a conditional directive is | `SyntaxTriviaUtilities.IsConditionalDirective` | one owner, reused |
| Whether a file holds a conditional directive | the RH2005 provider, `CanAnotherBuildRequireField`; the RH8401 provider, `HoldsConditionalDirective` | both ask the one owner over the same walk; no rule is copied, so nothing can drift |
| A name in excluded code | `ExcludedCodeUtilities.HasExcludedCodeOccurrenceAsync` | justified difference: it lexes the text, so it skips comments and literals, which RH2005-006 counts, and it searches every document that can refer to a symbol |
| `required` withholds a fix | the RH2005 provider | one owner. The RH2004 fix writes an accessibility the code already has, so it adds no CS9032 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 23 `VerifyNoFixIsOffered…` tests | The diagnostic is reported and no action is registered | Any registered action, a missing or an extra diagnostic | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate; each failed before the change (`04-test-implementer.md`), so no other guard makes one pass |
| `VerifyFixAllSkipsTheRequiredField` | `A` and `D` change, `B` stays and is reported, Fix All equals the single fixes | `B` changed, a second Fix All iteration, another text or line ending | `Verify` with 1 Fix All and 2 single iterations, `ApplyCodeFixesAtInOrderAsync`, `VerifyNoCodeFixIsOffered` | adequate; seen failing without the modifier check (`06-test-implementer.md`) |
| The 8 `VerifyFixIsOffered…` tests that use `VerifyCodeFixWithEndOfLine` | The fix is offered and changes only the accessibility | A withheld fix, any other change of the text | exact text, LF and CRLF | adequate; they pin the other side of each condition: no directive, an unconditional directive, `@required`, comment, documentation comment, literal, interpolated text, directive line, longer word, other case |
| `VerifyFixIsOfferedForAnExcludedRequiredInAnotherFileOfTheType` | Only the field's own file counts | A withheld fix | `Verify` with a second document | adequate |

Visible output is decided for every one of them: SHARED-FIX-003, unchanged, demands the withheld fix where the result does not compile, and SHARED-FIX-002 the Fix All result. The harmless fields refused with them (for example the tests for an excluded comment, an excluded literal, and an unrelated directive) are a rare input class that `sdd/policy.md`, *Code-fix coverage*, lets a fix refuse: a writable public field is itself a violation of RH2005, and the skeptic found none in the corpus. The offered results are those of RH2005-003, unchanged. Undecided outputs: none.

Issue goals: the input of thoenissen/Reihitsu#2577 is a test, and its open case, a `required` field in a `private` type, is decided by the compiler's answer (CS9032, `01-skeptic.md`) and tested.

## Failure classes dismissed

- FC-001, FC-002, FC-003: checked, see *Guard scope*; both sides of each condition are tested.
- FC-004, FC-019, FC-021: the change only withholds the fix; no edit, and so no gap, changes.
- FC-005, FC-020: checked; directives and disabled text are what the guard reads, in every position of the sweep.
- FC-006: checked; no invalid result in the sweep, in both builds.
- FC-007, FC-009, FC-030: the applied edit is unchanged.
- FC-008: checked; no applied fix adds or removes the word or a directive, so the guard gives the same answer for every diagnostic of a batch.
- FC-010 to FC-014, FC-028, FC-029, FC-032, FC-038 to FC-043: no formatter or precheck code changes, and the fix does not format.
- FC-015: see *Policy ownership*.
- FC-016, FC-027: checked; the guard reads tokens of the whole file, not node kinds. Class, nested class, record, generic record, several declarators, and label, enum member, parameter, and hole positions hold.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*; the issue's own input is a test, and the expected texts come from the spec examples.
- FC-018, FC-036: no rename.
- FC-022: checked; verbatim, raw, UTF-8, interpolated, and raw interpolated strings, and a format clause.
- FC-023: checked; `@required` active and excluded, a Unicode letter behind the word, an escaped spelling.
- FC-024: checked; a `partial` type in two files.
- FC-025, FC-026, FC-045: no such construct is handled.
- FC-031: the new comments and the summary describe the code.
- FC-037: no text-only claim.
- FC-044: the guard models no other build; it refuses by the word and the presence of a directive.
- FC-046: the guard walks the file once more per diagnostic, without recursion. For a file with a conditional directive, `HasExcludedCodeOccurrenceAsync` already walks the trivia of at least the same file per diagnostic, next to a reference search, so the cost grows no faster than before; a file without directives ends at the root. Read, not measured.

Check 11 (special cases): the exclusion of interpolated string text is one token-kind test, a cheap narrowing that `sdd/policy.md`, *Code-fix coverage*, allows; no type or mechanism was added.

Other checks: scope, comments, tracker references, and the `Regex` timeout convention are kept.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None_ beyond the two of `01-skeptic.md`, which `00-lead.md` already records.
