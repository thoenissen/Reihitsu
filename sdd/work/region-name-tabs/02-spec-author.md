Role: spec author
Commit: 816c3b3
Verdict: change doc written

The spec diff, the change doc, and the general notes are written on the answers 1A, 2A, 3A. One output question is open. It does not block the tests of the other cases: the case is stated nowhere in the specs, and no example shows it.

## Changed requirements

- RH5601-001 — Every tab in the code is reported — changed (which tab on a directive's line counts, by the directive that holds it)
- RH5601-002 — Tabs in literals, comments, the text of directives, and disabled text are not reported — changed, new title
- RH5601-004 — The fix replaces the tab with four spaces — clarified (example only)
- FMT-TAB-002 — Tabs inside directives become four spaces each — changed
- FMT-TAB-003 — Tabs in literals, comments, and disabled text are kept — changed (region text excepted)
- FMT-REGION-002 — `#endregion` repeats the region description — clarified (wording only)
- FMT-REGION-004 — Regions without a description keep their text — changed (tabs excepted)
- FMT-REGION-008 — A region description is kept as written — changed (tabs excepted)
- FMT-PIPE-002 — User-authored content survives — clarified (names the normalization)
- FMT-PIPE-019 — After the preparation phase, no phase sees or writes a tab in whitespace or a foreign line ending — changed (region text included)
- SHARED-DIAG-003 — Only the text of a literal or a comment is content — clarified (a comment behind a directive is a comment, the text of a region directive is not); it now agrees with RH5601-002
- SHARED-FIX-015 — No fix is offered in a file that holds a tab RH5601 reports — changed (what counts follows RH5601-001 and RH5601-002)

No requirement ID is added. Also changed: `sdd/changes/2026-12/region-name-tabs.md` (new, Draft), `documentation/rules/general-notes.md` (the sentence of answer 3A), a non-goal of `sdd/specs/formatter/cleanup.md`, and the tab row of `sdd/formatter-architecture.md`.

## Examples for the tests

RH5601-001, RH5601-002, RH5601-004, FMT-TAB-002, SHARED-FIX-015, and the sections 1 to 3 of the change doc. FMT-REGION-004 and FMT-REGION-008 are covered by the first new example of FMT-TAB-002, FMT-PIPE-019 by the output of the preparation phase for the same input.

`#warning` in an example raises CS1030, a warning.

## Examples checked

Fixtures lay outside the repository. All 24 blocks that hold a changed directive line compile (`scripts/compile-fixture.sh`: 24 compiled, 0 with errors). The change is not built, so an *after* was checked on the nearest input the present code decides the same way.

- RH5601-001, RH5601-002 — `apply-fix.sh --diagnostics-only RH5601`: today every tab of the examples is reported (12, 10, and 5 in the new blocks of directives and regions). The tabs marked in the new examples of other directives are exactly those `format.sh` replaces, apart from the tab at the end of the `#pragma warning restore` line, which it removes; it keeps the others.
- RH5601-002, the end of a line — RH5602 reports both tabs; its fix is not offered today, and with spaces in their place it gives the output in the change doc.
- RH5601-004 — `apply-fix.sh RH5601`: gives the output shown for the region name today; it also changes the comment, which is the change.
- FMT-TAB-002 — `format.sh` twice: the example of the other directives matches and is stable today. The region example matches and is stable with four spaces in place of the tabs in the region text; today those tabs stay.
- SHARED-FIX-015 — `apply-fix.sh RH5103`: no fix is offered today for any of the blocks; with spaces in place of the tabs in the `#pragma` comment and the `#warning` message, the fix gives the output shown.
- Change doc — the sections 1 to 3 with the commands above; each *before* matches.
- Not checked again: the examples this change does not touch.

`scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

**1 · RH5601 · Tab characters must not be used — a tab behind `#:` or `#!`**

The answer 2A names four kinds of directive text as a complete list. The text behind `#:` and `#!`, the two directives of a file-based program, is none of them. `→` marks a tab.

Input:

```csharp
#!/usr/bin/env→dotnet
#:package→Foo
#:property A=1→2

class C
{
}
```

Before (`main`): all three tabs are reported, and the fix writes four spaces for each, so it changes the value of the property. The formatter keeps all three.

```csharp
#!/usr/bin/env{|RH5601:→|}dotnet
#:package{|RH5601:→|}Foo
#:property A=1{|RH5601:→|}2

class C
{
}
```

After, A (recommended): none is reported or changed, and none withholds another fix. The formatter is unchanged.

```csharp
#!/usr/bin/env→dotnet
#:package→Foo
#:property A=1→2

class C
{
}
```

After, B: unchanged from today; all three are reported and withhold the other fixes, and the formatter keeps them.

After, C: only the tab behind the first word of a `#:` line is reported, and RH5601's fix and the formatter both write four spaces for it. The other two are neither reported nor changed.

```csharp
#!/usr/bin/env→dotnet
#:package{|RH5601:→|}Foo
#:property A=1→2

class C
{
}
```

`#:` and `#!` are the complete list, and the option also covers them in a branch the build does not compile. The neighbours are decided by 2A: `#warning a→b` is not reported, and the tab in `#pragma warning→disable CS1591` is.

Why A: the text configures how the program is built and started, like the file name of a `#line`, and RH5601 then reports exactly the tabs the formatter replaces.

Requirement IDs: RH5601-001, RH5601-002, SHARED-FIX-015; with C also FMT-TAB-002. Facts: the compiler reads the whole text behind `#:` as one token and that behind `#!` as one message (syntax tree printed with the feature `FileBasedProgram`), so the tab behind `package` is not whitespace between two tokens. `GetReportedTabs`, which decides RH5601's report, returned every tab in it, and `FormatSyntaxTree` kept every one. In a branch the build does not compile, `apply-fix.sh RH5601` replaced and `format.sh` kept them; such a file compiles. The CLI skips a file with an active `#:` or `#!` because of CS9298 and CS9314, so there only the analyzer and the code fixes reach it.

## Internal choices

- A tab in front of a message or of skipped text (`#warning→a`, `#pragma→foo`) stays reported, and a tab in front of a `//` behind skipped text (`#pragma foo a→// b`) is not: both follow the reason of answer 2A, that RH5601 reports what the formatter replaces. The change doc records both. Alternative: ask them.
- The boundary is stated by what the compiler reads: whitespace next to a token of the directive counts, and the text of a token, a comment, a message, or skipped text does not. RH5601-002 names the four kinds as its reach and leaves any other directive text unspecified, because of the open question.
- FMT-PIPE-028 is unchanged: it already says that the preparation phase treats a region directive at node level like any other directive. No code fix reaches a region name with a tab, since such a tab withholds every fix but RH5601's.
- SHARED-FIX-003 gets no exception, and the rule page of RH5601 stays unchanged; both as decided.

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
