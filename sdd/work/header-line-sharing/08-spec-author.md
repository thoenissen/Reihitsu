Role: spec author
Commit: 7666159
Verdict: spec written

Repair round 1, findings 1 to 4 of `07-spec-checker.md`; all four are repaired. No diagnostic, fix result, rule page, production code, or test changes through this. The prompt carried no intended fix and no hoped-for verdict.

## thoenissen/Reihitsu#2252

### Changed requirements

- RH5114-001 — A using directive on the line of the header element in front of it is reported — changed (finding 4): the MUST NOT names the opening brace of a namespace instead of "any other token". A directive behind a using directive whose semicolon is missing is therefore not decided, as decision 4 of `00-lead.md` says.

### Examples for the tests

None new. RH5114-001's examples are unchanged.

### Examples checked

- RH5114-001, `namespace N { using System;`: `apply-fix` reports `no-diagnostic` under LF and CRLF, as the example shows.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2251

### Changed requirements

- SHARED-ATTR-008 — The separate-line fix breaks the line after the list — clarified (finding 1): it covers a list that SHARED-ATTR-004 reports; the gap behind a list that only SHARED-ATTR-031 reports stays as written.
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of a list behind a directive — changed (findings 2 and 3): the fix is withheld when the gap in front of the list holds anything but whitespace, skipped text included; elsewhere on a changed line, only a comment that SHARED-FIX-017 counts withholds it. Two examples added.

Change doc: SHARED-ATTR-008 is listed under the clarified requirements, and the section about a comment on the line states the withheld fix at skipped text.

### Examples for the tests

SHARED-ATTR-032: the skipped `)` in front of the list (new), and the documentation comment behind the list (new in the spec; `CommentThatDocumentsTheDeclarationBehindTheListDoesNotWithholdTheFix` already covers it).

### Examples checked

The prebuilt `apply-fix` and `compile-fixture` apps were run with `--no-build`, under LF and CRLF where the app does both.

- SHARED-ATTR-032, documentation comment behind the list: RH5501 `fixed`, the diff is the example's; input and output compile.
- SHARED-ATTR-032, skipped `)`: parsed only. `apply-fix` ends with `parse-error`, so neither the diagnostic nor the withheld fix was run; `compile-fixture` prints `(1,15): error CS1022: Type or namespace definition, or end-of-file expected`. The test has to confirm it.
- SHARED-ATTR-008 and SHARED-ATTR-032, `// c`, a blank line, and `#if`/`#endif` below a list behind a directive: RH5501 `fixed`; everything below the list stays as written.
- SHARED-ATTR-032, a comment at the start of the line, in front of the directive (`/* c */ using System; [assembly: ...]`): `no-fix-offered`, as "on the line of the list's opening bracket" says.

### Output questions

_None._

### Internal choices

- SHARED-ATTR-008 is listed as clarified, not changed: until this run, SHARED-ATTR-004 reported every list that the fix handles, so its outcome for those lists is the same. Alternative: list it as changed.
- SHARED-ATTR-032 states the withheld fix by its cause, the whole gap being replaced, so it repeats SHARED-FIX-017 for a comment in that gap. Alternative: name skipped text alone.

### Follow-up candidates

- The separate-line fix may delete text the parser skipped behind a list, on `main` as well: `[assembly: System.CLSCompliant(true)] ) class C`. Read in the code, not run: `SyntaxTriviaUtilities.ContainsUnjoinableTrivia` does not count skipped text, and `PlaceAttributeListAsync` replaces the whole gap behind the `]`. The new fix has the same path when a list is reported on both sides (`using System; [assembly: ...] ) class C`). Caller: the code fixes of the own-line attribute placement rules, on a file with a syntax error. It damages user code if confirmed (the `)` is lost); no corpus hit. SHARED-FIX-003 is the requirement it would violate.

## Whole run

- No build and no test run, because the test implementer builds in the same tree. `scripts/test.sh --project architecture` is left to the later roles. No requirement, `Uses` row, or code owner is added or removed; the new reference to SHARED-FIX-003 is already under `Uses`.
