Role: skeptic
Commit: 83b4b99
Verdict: output question

The change itself is sound: proceed with the draft once the three questions are answered. Nothing in it is wrong enough to narrow it.

## Premise

Real. `StartsWith` in `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer` cuts the file at the end of the header's last line and compares by prefix, so the rest of that line is read and ignored. Any project with a `copyrightText` reaches it, through a build or `dotnet format`.

- On `main`, `scripts/apply-fix.sh RH8402 <dir> --config <file>` gave `no-diagnostic` for all 20 fixtures of a three-line `//` header and all 5 of `// Licensed under MIT.`, each under LF and CRLF, ` extra` included.
- It is a gap in coverage, not a regression: RH8402-003 on `main` excludes the case.
- The comment on the issue describes today's output correctly: a run with one `copyright` comment is replaced as a whole.
- The two maintainer decisions (round 8, items 20 and 21) exist only as agent text: the issue, its comment, #1353, and the closing comment of #1316. #912 lists the item numbers without their content. By `sdd/policy.md`, *Issue intake*, that is not a maintainer answer, so "The maintainer decided this" in RH8402-003 and RH8402-006, and both `Decisions` entries of the change doc, need this run's answers behind them.

## Mechanism and candidates

_N/A_ (behavior change).

## Breaking inputs

Classes: FC-002, FC-003 (the boundary behind the header), FC-007 (convergence of the fix on newly reported files), FC-009, FC-015 (line terminators: `LineEndingUtilities.IsLineTerminator` already owns the set), FC-033 (`apply-fix.sh` rewrites a lone `\r` to the arm's line ending, so it cannot test one). Of *Matrices for every change*, only *Trivia in a gap* applies — the gap between the header and what follows.

The new verdicts below come from a throwaway prototype of the comparison in a separate worktree, since deleted. They show what the unchanged fix does; they are not expected values for tests, which come from the spec. In all runs: no `not-converged`, `no-progress`, `invalid-result`, or `parse-error`; every `fixed` took one iteration. All fixtures compile. The 80 existing RH8402 tests pass with the prototype.

Configuration A, the spec's three-line header; `H` is that header, file `C.cs`:

| Input behind `H` | Result | Existing test |
|---|---|---|
| ` extra⏎namespace N;` and `x⏎namespace N;` | reported, fixed | none found |
| ` extra` at the end of the file | reported, fixed | none found |
| ` extra⏎⏎namespace N;` | reported, fixed, blank line kept | none found |
| ` extra`, then a `///` comment or a `#pragma` on the next line | reported, fixed, both kept | none found |
| ` extra⏎⏎/* Module: orders */⏎// see docs⏎using System;` | reported, fixed, **both comments deleted** | none found |
| `⏎// extra` | not reported | none found |
| `⏎namespace N;`; end of file; white space, then either | not reported | `SpecificationHeaderWithPlaceholders`, `WhitespaceAtTheEndOfAHeaderLineIsNotReported` |
| U+0085, U+2028, U+2029, then `namespace N;` | not reported | none found |
| lone `\r`, then `namespace N;` | not run (see FC-033); needs a unit test | none found |
| U+FEFF or U+001A, then a line break; U+001A at the end of the file | reported, fixed | `InvisibleCharacterAtTheEndOfAHeaderLineIsReported` pins the first header line only, not the last |

The same header with a line break at its end: a correct file with code or `// extra` on the next line is not reported; ` extra`, and a file that ends directly behind `// </copyright>`, are reported and fixed. The `FixWithHeaderEndingInLineBreak…` tests already pin that a correct file with code on the next line is accepted (their fixed state has no diagnostic).

Configuration `/* Copyright (c) Example. */`; the same results for a multi-line `/* */` header and for one that ends with a line break (that one also reports a file without a line break at its end, as `main` does):

| Input behind the header, on its line | Result |
|---|---|
| ` namespace N;`, `namespace N;` without a space, U+FEFF and code | reported, no fix |
| ` /* note */ namespace N;`, ` /* a⏎ b */ namespace N;`, ` /** … */ class X` | reported, no fix |
| ` // note`, ` /* note */`, ` /* a⏎ b */`, then a line break | reported, fixed, note deleted |
| ` /// <summary>…`, ` /** … */`, then a line break | reported, fixed; the documentation comment is kept on its own line |
| white space or a form feed, then a line break; end of file | not reported |
| ` #pragma …` | not an input: CS1040 |

No test found for any of them, except the valid header (`ValidConfiguredHeaderWithSingleLineBlockComment`) and an *old* header with code on its line (`FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine`). A header that ends with two line breaks needs the blank line: not reported with it, reported and fixed without it.

Configuration without the word `copyright`:

| Header and input | Result |
|---|---|
| `// Licensed under MIT.` and ` extra`, with or without `// File note` below | reported; the header is written above, the old line stays |
| the same with `// Copyright (c) Old Corp.` on the next line | reported; the whole run is replaced |
| `/* Licensed under MIT. */` and code, a comment, or a documentation comment on its line (12 shapes) | reported; the header is written above, so it stands there twice; **a fix is offered also with code on the line** |

Documentation mode `None`: the verdict reads only characters, so one test of the new condition in that mode is enough (RH8402-007).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer (`StartsWith`) | must change |
| Code fix | must stay; it converges on every newly reported file |
| Fix All | must stay |
| `CopyrightHeaderTemplateResolver`, RH0001 | must stay |
| `Reihitsu.Core` | must stay; `IsLineTerminator` and `EndsWithLineTerminator` exist |
| Formatter, CLI | not involved. `scripts/format.sh` leaves `/* Copyright (c) Example. */ namespace N;` as it is; RH8402 is a content rule, so SHARED-DIAG-010 is not touched |
| Rule page | must stay; it says the file starts with exactly this header |
| Tests | must change (new ones); no existing expected value changes |

## Refuse option

Keep the prefix comparison: no code, but `// Copyright (c) Example. All rights reserved.` stays accepted for `// Copyright (c) Example.`. The requested change is a handful of lines in one method, no type, no mechanism, and it is analyzer code, outside *Special cases do not grow the source*. Not worth refusing.

Withholding the fix for files that start with the exact header text costs more than the change, because the code fix has to repeat the analyzer's comparison. Declaring a shape unsupported is not an option: no formatter special case exists here.

## Output questions

The spec author's three questions are the right ones, and I agree with A in each. I ran their outputs and they hold. Changes to make before they are posted:

**Question 1** — use a wider input. The one in the draft hides that the fix also deletes comments behind a blank line, which is the most that is lost:

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright> extra

/* Module: orders */
// see docs
using System;
```

Before: not reported. After, A (recommended):

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright>
using System;
```

After, B: reported; no fix offered.

The question should also say that this is today's output for every old header, such as `// Copyright (c) Old Corp.` in place of the first three lines, so that the answer confirms RH8402-006 too and not only the new case.

**Question 2** — add for the maintainer: RH5104 already reports the comment in `/* Copyright (c) Example. */ namespace N;`, and its fix writes `namespace N;` on the next line (run), after which RH8402 reports nothing. So A leaves no dead end.

**Question 3** — keep it in the batch. RH8402-005 already gives output A, but the result holds the header twice, and headers without the word `copyright` are not rare (`// Licensed to the .NET Foundation …`). It lacks the other side of its boundary: with the configured header `// Licensed under MIT.`, the file `// Licensed under Apache.` is reported today and keeps its line below the new header (RH8402-005; not run); it stays so under all three options. For option B, the delimited header with code on its line would get no fix at all, because the comment shares its line with code.

## Internal choices

- **SHARED-FIX-003 names its exceptions itself** ("One rule states an exception: the RH2004 fix", "with one more exception: …"). RH8402-006 now overrides it from the outside, so the two specs contradict each other when read alone. Recommendation: one clause in SHARED-FIX-003 that names the run RH8402-006 replaces.
- **U+FEFF and U+001A on the header's last line** make an accepted file reported, and the user cannot see why. The output is decided: RH8402-003 takes white space from FMT-CLEAN-012, which calls both characters text, and an existing test reports them on another header line. The change doc does not list it. Recommendation: one sentence under change 1, and extend the existing test to the last line.
- **Boundary as a list (question 12):** none is a problem. The six terminators are exactly `LineEndingUtilities.IsLineTerminator`, and "any other character" and "the run" are stated by their cause.
- **Condition in RH8402-003 instead of a new requirement:** agreed.

## Issue goals

- "RH8402-003 states the condition": keep; done in the draft.
- "Should this include a code fix? Unsure": the existing fix applies unchanged; question 1 confirms it.
- The comment's goal (state the mixed run in RH8402-006): keep; no output changes.

## Architecture findings

_None._

## Follow-up candidates

- **RH8402 fix in front of `#!`.** RH8402-005 writes the header in front of a directive that starts the file. In a file-based app (`#!/usr/bin/env dotnet` on line 1) the result does not compile: `// c⏎#!/usr/bin/env dotnet` gives CS9378, "'#!' must be the first characters on the first line of the file" (`scripts/compile-fixture.sh`). It damages user code. Not run through the fix: `apply-fix.sh` answers `parse-error`, because it does not compile file-based programs. `no corpus hit`. No issue found for "shebang".
