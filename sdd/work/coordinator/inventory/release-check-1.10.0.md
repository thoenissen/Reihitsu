# Release check 1.10.0

Read-only check. Nothing in the repository or on GitHub was changed. Worktrees were detached under the scratchpad and removed afterwards.

## 1. Checked commit

- **Checked:** `366b24df126d36fe21fd683ce31cfee267feb70b` (`origin/main`, "Formatter: refuse code on the closing line of a comment that spans several lines (#2506)").
- **Previous tag:** `v1.9.0`, an ancestor of the checked commit. The range holds 51 squash merges, #2440 to #2506. No dependabot or version bump commits are in it.
- **Shipped project files:** no `.csproj` of Analyzer, CodeFixes, Formatter, Core, or Cli changed. Only `Reihitsu.Playground.csproj` changed. Roslyn and .NET minimums are unchanged.
- **CLI options:** unchanged. `--help` is the same as in 1.9.0. The README only adds tuple types to the "stays on one line" sentence.

## 2. Scope

Rule files changed between the tag and the checked commit (`git diff --name-status v1.9.0 366b24df -- documentation/rules`):

- **Added:** `RH6025.md` and `RH8205.md`.
- **Modified:** RH3201, RH5020, RH5049, RH5105–RH5109, RH5111, RH5302, RH5308, RH5401, RH5408–RH5411, RH5419, RH5530, RH5531, RH7303, RH8017, RH8018, RH8102, RH8103, RH8106, RH8109, RH8110, RH8202, RH8306, RH8402, and `general-notes.md`.
- No rule was removed or renamed.

### Goes into the notes

#### New rules

| ID | Title | Code fix | Fix All | Formatter corrects | PR |
|---|---|---|---|---|---|
| RH6025 | Comments must not touch code | ✔ (inserts one space) | ✔ | ✔ | #2451 |
| RH8205 | XML documentation tags must be written in lower case | ✔ (lower-cases start and end tag) | ✔ | ❌ | #2480 |

Both rules are Warning and on by default.

#### Changes to existing rules

- **Spacing rules (#2440).** A gap that touches a comment is no longer reported. RH6002, RH6016, and RH6021 still report and fix the side that has no comment, and RH6021 now offers a fix there. RH6002 is fast on very long lists.
- **RH5104 (#2441).** Reports every ordinary comment that shares a line with code, whatever its kind: `M(); /// tail` and comments around a multi-line interpolated string. A comment that documents a declaration is never reported, also in builds without a documentation file.
- **RH3201 (#2443, #2488).** An empty comment line between comment lines of any kind is a paragraph break and is no longer reported. An empty `//` behind code or a directive is now reported. `/***` counts as `/* */`.
- **RH5022 and RH5031 (#2442).** RH5022 reports the blank line below `{ // note`. In front of `#region`, `{ // note` behaves like `{`.
- **RH8106 (#2460).** Leaves `<returns>` on `void` members to RH8107.
- **RH5108 (#2466).** Checks every parenthesized parameter list: primary constructors, lambdas, anonymous methods, extension blocks, and interfaces.
- **RH8306 (#2459).** Also checks indexers, and checks each part of a partial property or indexer. The title and message changed.
- **RH8309 (#2457).** Checks `/** */` comments. A custom element moves with the element before it. A comment that documents nothing is no longer reported.
- **RH5111 (#2468).** Reports compound assignments and assignments nested in a declaration. The message now says "assignment operator".
- **RH8203 (#2461).** Matches base constructors the way the compiler does. This adds some diagnostics and removes others.
- **RH5302 and RH5308 (#2467, #2471).** RH5302 reports `&&` or `||` alone on its line. RH5308 reports the `?` or `:` alone on its line, and a one-line nested conditional in parentheses inside a multi-line conditional. A conditional and the conditionals nested in it get one diagnostic and one fix, which now also works in tuples and in `for` headers.
- **RH5401, RH5408, and RH5419 (#2465).** Report a property or indexer head that is wrapped across lines. RH5408 also reports wrapped accessors in front of a multi-line initializer.
- **Region rules (#2464, #2462).**
  - RH7302, RH7306, RH7307, RH7308, and RH7311 accept region names that RH7401–RH7412 require.
  - RH7303 reports every region inside an element: in a parameter list, an initializer, between modifiers, in a type header, and in top-level statements.
  - RH7304 and RH7310 no longer report a region inside an element. The type-region rules pair directives the way the compiler does.
- **Documentation rules on every declaration (#2463).** RH8102, RH8103, RH8109, RH8110, and RH8202 check every declaration that can be documented. They report a `<param>` or `<typeparam>` on a declaration that has none, and judge each part of a partial type on its own. RH8102 accepts `<param name="value">` in the right position.
- **Partial parts (#2458).** RH8101, RH8105, RH8108, RH8020–RH8025, RH8028, RH8029, and RH8203 judge each partial part by its own comment.
- **Comment region rules (#2453).** RH5035, RH5038, RH5039, RH5043, RH5044, RH5046, RH5047, and RH5049 changed in three ways:
  - Chain links are handled as one anchor.
  - `is` and `as` always count as reported positions.
  - A construct owns only what its delimiters enclose.
- **RH8017 and RH8018 (#2472).** Every static constructor is RH8018 (private).
- **RH5105–RH5109 (#2474).** Check the `[...]` parameter list of an indexer with accessors. The titles of RH5105 and RH5106 now say "parenthesis or bracket".
- **RH8107 and RH8202 (#2478).** Report every element, not one per comment. The RH8202 fix removes only its own element.
- **RH5501–RH5531 (#2479).** An attribute list is judged by the declaration it is attached to. RH5530 and RH5531 report on one-line accessor bodies and merge repeated lists. `param:` and `typevar:` lists are checked by the declaration's rules.
- **Documentation comments that document nothing (#2486, #2452).**
  - RH8301–RH8305, RH8307, and RH8308 report only comments that document a declaration.
  - RH5020 reports a missing blank line above the other comments. RH5306 no longer reports a list pattern that holds one.
  - RH7207 reads a comment behind a using directive as part of that directive's line.
- **`/***` banners (#2488).** RH5034 reports such a comment between a documentation comment and its declaration.
- **RH8402 (#2496).** Ignores trailing whitespace in header lines.

#### Safer code fixes

- **Tabs (#2454).** While a file holds a tab that RH5601 reports, no code fix except RH5601's is offered in that file. This holds even when RH5601 is turned off. A tab in a string, in disabled text, or in a non-directive comment no longer withholds a fix.
- **Comments on a changed line (#2487).** No fix is offered when it would change a line that holds a comment RH5104 reports. This covers every rule, Fix All, and renames, also when RH5104 is turned off or suppressed. A line the fix only moves or indents does not count. The RH5104 fix now puts the comment above the whole statement or member, and is withheld where the moved comment would land with another member, pass another comment, leave its `#if` branch, or become documentation.
- **Directives that would become invalid.**
  - RH8302 (#2489), RH3201 (#2501), and RH5104 (#2503): no fix is offered where the change would make a directive invalid.
  - RH5104 (#2505): no fix where the comment is the only thing that keeps two tokens apart (`return/* c */ a;`).
- **RH7501 (#2500).** No fix when a comment stands in front of the closing brace on its line.
- **Using sorting (#2498, #2496).** The RH7201–RH7207 fixes keep a leading comment on its own line, and are now also offered for `/** v */ using System;`. They are withheld when the using block holds a foreign line ending.
- **Fixes that format their result (#2506).** They are withheld when the formatted code holds code on the closing line of a multi-line comment.
- **Now offered:**
  - Fixes no longer withheld because of a `/***` comment: RH7501, RH5412–RH5416, and RH5418 (#2488).
  - Fixes the formatter now lays out: RH5401 and RH5419 (#2453), RH5111 (#2468), and the RH5308 fix in tuples and `for` headers (#2471).
- **Withheld:**
  - RH7309 when a region directive between the regions it reorders has its partner elsewhere (#2462).
  - RH5111 next to a tab inside the code in front of a `?.` (#2451).
  - RH3201 where removing the comment would change which comments document a declaration (#2488).

#### Formatter

- **Space next to comments.**
  - Exactly one space after a comment that follows `(`, `[`, `<`, or `->` (#2445).
  - The formatter now inserts the space RH6025 requires around comments (#2451).
- **Line ends.**
  - Trailing whitespace is removed on directive lines (#2444), in every comment line, and in disabled text (#2496).
  - A line break inside a `/* */` comment and in disabled text gets the file's line ending (#2496).
- **Final line break.** It is removed also behind a trailing directive or a `///` comment, for example a final `#endif` (#2456).
- **Tuple types, function-pointer types, array brackets.** Each is joined onto one line (#2465).
- **Documentation comment behind code.** It moves only when it documents a declaration; otherwise it stays as written (#2452, #2486).
- **Documentation element layout (#2490).**
  - An end tag behind content gets its own line.
  - Inline elements and `<code>` keep their line breaks as written.
  - An element directly behind another one starts its own line when one of the two spans lines.
- **Blank lines around directives above members (#2495).** A blank line goes in front of `#pragma`/`#nullable` and behind `… restore`.
- **Using sorting (#2498).** A comment that starts its line stays on its own line above the directive.
- **Region names (#2464).** Their casing is kept.
- **Joins inside list elements (#2453).** Line breaks in front of `switch`, in front of a one-line `{ … }`, and after an argument name are joined.
- **New refusal (#2506).** Code on the closing line of a comment that spans several lines is unsupported syntax: `/* license⏎*/ using System;`. The file is left unchanged.
- **Omit #2491 from the notes.** #2491 places a switch-section `{` below a multi-line comment behind the label. That input now falls under the #2506 refusal (probe P13). FMT-BREAK-103 was rewritten to match, so the change has no visible output left in this release.

#### CLI

- **Exit code `2` for the new #2506 refusal.** The message reads `unsupported syntax: code behind the closing line of a comment that spans several lines`. `--suppress-unsupported` turns it into a warning.
- **`--check` and the final line break.** `--check` now fails for a file whose only difference is the final line break behind a directive or a `///` comment (#2456).

#### Bug fixes

- **#2442:** the formatter no longer writes code that does not compile for `/* b */ /// c` followed by a blank line and an `#if`.
- **#2454:** the RH5404 family no longer changes a raw string's value in a column-0 declaration. The RH5110 fix no longer deletes a comment or directive between `}` and `;`.
- **#2451:** RH5111 aligns a member behind `?.` correctly with unusual spacing.
- **#2452:** removing a trailing enum comma, and sorting usings in front of a type, no longer leave whitespace that only a second run removed.
- **#2462:** Fix All of RH7303 and RH7310 leaves no stray blank lines.

### Stays out

| Category | PRs |
|---|---|
| Specs and tests only, no output change | #2450, #2455, #2473, #2499 |
| CI, build, scripts | #2475, #2476, #2477 |

#2476 reorders the `CancellationToken` parameter of the public `ReihitsuFormatter` methods. The formatter is not a public API (`sdd/policy.md`, *Supported inputs*).

**Recommendation for Playground #2481:** leave it out, or give it one closing sentence at most. The sort table judges a PR by what a user of the analyzer or the CLI notices, and the Playground ships in neither the package nor the CLI. What RH2009 reports did not change. Earlier releases named the Playground only in the auto-generated "What's changed" list.

## 3. Probes

The probes ran the checked CLI (Release build) and the v1.9.0 CLI with `--dry-run`, and the checked commit's `scripts/apply-fix.sh`. Inputs are under the scratchpad (deleted).

### CLI probes

| # | Input (essence) | 1.10.0 (checked) | 1.9.0 | Spec | Verdict |
|---|---|---|---|---|---|
| P01 | `a = a/* c */+ b;// d` | `a = a /* c */ + b; // d` | `a = a/* c */ + b;// d` | RH6025 / formatter spacing | good |
| P02 | `/* license⏎*/ using System;` | refused, exit 2, `(1,1)` | formatted | FMT-UNSUP-026 | good (new refusal) |
| P03 | `var x = 1; /* a⏎ b */ var y = 2;` | refused, exit 2 | formatted | FMT-UNSUP-026 | good |
| P04 | `#pragma warning disable/restore` around a member without blank lines | blank line before the disable and after the restore | unchanged | #2495 | good |
| P05 | file ending in `#endif⏎` | final line break removed; `--dry-run` exit 1 | unchanged | #2456 | good |
| P06 | trailing whitespace on `#if`, `#endif`, `//`, and `/* */` lines | all trimmed; inner `y  */` kept | unchanged | #2444, #2496 | good |
| P07 | `<summary>Text <b>bold⏎still bold</b> end</summary>` | `<summary>` and `</summary>` on their own lines; `<b>…</b>` kept as written; `<param>…</param><returns>` kept together (both one-line) | the `<b>` element was broken apart | #2490 | good |
| P08 | `M(); /// tail` and `/** banner */ M();` | left as written | moved `/// tail` to its own line with a blank line | #2452, #2486 | good |
| P09 | `/*****` banner | treated as an ordinary comment | same | #2488 | good |
| P10 | ordinary documented class with a trailing `//` | no change except the repo's final line break | same | — | good (ordinary code untouched) |
| P11 | `? (b ? 1 : 2)` and `a⏎&&⏎b` | same as 1.9.0 | same | formatter unchanged | good |
| P12 | wrapped indexer parameter list and wrapped tuple type | joined | same | #2465 | good |
| P13 | `case 1: /* a⏎ b */ { … }` | refused, exit 2 | formatted with `{` behind `*/` | FMT-UNSUP-026 | good (supersedes #2491) |
| Q1 | `#region   Äpfel und Birnen` | casing kept; `#endregion // Äpfel und Birnen` | same | #2464 | good |
| R1 | `/* a⏎ */ // b` | not refused | — | FMT-UNSUP-026 | good |
| R2 | `M(/* first⏎ second */ a);` | refused | — | FMT-UNSUP-026 | good |
| R3 | multi-line `/** … */` with the declaration on the next line | unchanged | — | FMT-UNSUP-026 | good |
| R4 | commented-out code ending in `M(); */` | unchanged | — | FMT-UNSUP-026 | good |

**Idempotency:** I wrote all 13 CLI probes, wrote them a second time, and ran `--check`. The second write changed nothing, and `--check` reported 0 of 13 files to format, with 3 skipped as unsupported.

### `apply-fix.sh` probes

Each fixture ran under both the LF and the CRLF arm.

| Rule | Fixture | Result | Expected / spec |
|---|---|---|---|
| RH6025 | `a/* c */+ b;// d` | fixed, 2 iterations: `a /* c */ + b; // d` | #2451 |
| RH6025 | `M(/* c */ a /* d */);` | no-diagnostic | tight-side exception |
| RH6025 | ordinary class | no-diagnostic | — |
| RH6025 | tab-indented file | no-fix-offered | #2454 |
| RH6025 | tab inside a string literal | fixed | #2454 (a tab in a string does not withhold) |
| RH6025 | `$"{a,/* c */5}"` | fixed | comma has no exception |
| RH8205 | `<Summary>`, `<SEE cref/>`, `/** <Param> */`, `<Summary>…</summary>` | fixed, 4 iterations | #2480 |
| RH8205 | `List<Item>`, `<c><Foo/></c>`, `<custom>` | untouched | #2480 |
| RH8205 | ordinary class | no-diagnostic | — |
| RH5104 | `M(); /// tail` | reported (1.9.0: not reported); fixed to `/// tail⏎M();` | #2441 |
| RH5104 | `return/* c */ a;` | no-fix-offered | RH5104 / #2505 |
| RH5104 | `a++; /** x */ #pragma warning disable CS0618` | reported (1.9.0: not); no-fix-offered | RH5104-011 |
| RH5104 | trailing `// inline note` | reported and fixed, as in 1.9.0 | — |
| RH6002 | `M(a ,b); // note` / `M(a ,b);` | the line with the comment is withheld; the other line is fixed | #2487 |
| RH6002 | `M(a /* c */ ,b)` | 1 diagnostic (the side without a comment) | #2440 |
| RH8302 | `/* b */ /// c⏎/// d⏎⏎#pragma…` and an ordinary blank line below a summary | 2 diagnostics; the directive case is withheld, the ordinary one is fixed | #2489 |
| RH3201 | `/* b */ /// c⏎//⏎#pragma…` | no-fix-offered | RH3201-010 |
| RH3201 | `M(); //` | fixed | #2443 |
| RH7303 | regions in a parameter list and in a method body | both fixed (lines removed), 2 iterations | #2462 |
| RH5308 | `? (b ? 1 : 2)` in a multi-line conditional | fixed | #2471 |
| RH5302 | `a⏎&&⏎b` | fixed to `&& b` | #2467 |
| RH5107 | indexer `[int a⏎, int b]` | fixed | #2474 |
| RH5530 | `int Q { [A] get => 1; }` | fixed; `int P { [A] get; set; }` left alone | #2479 |

No fixture ended as invalid-result, analyzer-failure, not-converged, no-progress, or line-ending-drift.

## 4. Corpus

Shallow clones (`--depth 1`): thoenissen/Scruffy `0a4f3f0514e6`, serilog/serilog, and jbogard/MediatR. Each was formatted in write mode with `--force` by both CLIs on separate copies.

| Repo | Exit (1.10 / 1.9) | Files formatted (1.10 / 1.9) | Refused (1.10 / 1.9) | Files differing between versions | `--check` after the 1.10 write |
|---|---|---|---|---|---|
| Scruffy | 0 / 0 | 155 / 155 of 965 | 0 / 0 | 0 | 0 files need formatting |
| serilog | 2 / 2 | 754 / 741 of 815 | 8 / 8 (identical list and messages) | 24 | 0 files need formatting (exit 2 from the 8 refusals) |
| MediatR | 2 / 2 | 141 / 141 of 160 | 1 / 1 (identical) | 1 | 0 files need formatting |

- **No new refusals.** No file in the three repositories holds the #2506 shape.
- **Idempotency.** It holds on all three repositories.

All differences are expected. In serilog and MediatR they are, by count:

- final line break behind a trailing `#endif` removed: 14 (#2456);
- trailing whitespace in `//` and `///` comment lines and in license headers trimmed: about 10 (#2496);
- end tag moved to its own line: 3 (`... <see langword="false" />. </returns>`), plus `</param><filterpriority>` split, because `</param>` closes a multi-line element (#2490);
- blank line in front of `#pragma warning disable` and behind `restore` between members: 3 (#2495).

No suspicious difference was found.

**New rules on real code.** I ran `apply-fix.sh --diagnostics-only` file by file in batches of 80. A single run over all of Scruffy ran out of memory.

| Corpus | RH6025 | RH8205 |
|---|---|---|
| Scruffy (all 965 `.cs` files) | 0 | 0 |
| serilog (815 files) | 0 | 0 |

A grep found no candidate for either rule in serilog. The rules are quiet on these codebases.

## 5. Formatter completeness

The measurement tool did not change semantically in the range: #2476 only replaced `All` with `TrueForAll` and `Any` with `Exists`, and passed the cancellation token by name. The numbers are comparable.

| Corpus | 1.10.0 (checked) | 1.9.0 (state.md) |
|---|---|---|
| src/ | 981 / 1050 (93.4 %) | 953 / 1018 (93.6 %) |
| Scruffy | 851 / 958 (88.8 %) @0a4f3f0514e6 | 848 / 953 (89.0 %) |
| **Total** | `TRIVIA-FREE: 1832 / 2008 passed (91.2 %), 6363 accepted gaps` | `TRIVIA-FREE: 1801 / 1971 passed (91.4 %)` |

The small drop comes from the corpora, not the formatter:

- **Scruffy at the same commit:** v1.9.0 gives `851 / 958 passed (88.8 %), 3505 accepted gaps`, the same as the checked commit. The drop comes from new Scruffy files.
- **The checked commit's `src/`:** v1.9.0 gives `981 / 1050 (93.4 %)`, the same as the checked commit. The drop comes from new repository files.

The formatter's completeness is unchanged in this release, which fits a release about comments and trivia.

## 6. Self-hosting

`scripts/format.sh --check src tests` on the checked commit exits 0: `0 of 2615 file(s) need formatting.`

## 7. Verdict

| Feature | Verdict | Evidence |
|---|---|---|
| RH6025 (new) | good | P01; fix probes; 0 reports on Scruffy and serilog |
| RH8205 (new) | good | fix probes; 0 reports on Scruffy and serilog |
| RH5104, every comment kind, and its fix guards | good | RH5104 probes |
| Spacing rules skip comment gaps | good | RH6002 probe |
| Fixes withheld for an RH5601 tab | good | RH6025 tab vs. tab-in-string |
| Fixes withheld on a line with a comment | good | RH6002 probe |
| Directive guards (RH8302, RH3201, RH5104) | good | probes |
| Documentation comments that document nothing, and `/***` | good | P08, P09 |
| Documentation element layout | good | P07, corpus |
| Directive line ends, comment line ends, final line break | good | P05, P06, corpus |
| Blank lines around `#pragma` | good | P04, corpus |
| Refusal of code on a multi-line comment's closing line | good | P02, P03, P13, R1–R4; no corpus hits |
| Documentation rules, partial parts, RH8306/8309/8107/8202 | good | not probed individually; tests in the range |
| RH7303 | good | probe |
| Attribute placement (RH5530/5531) | good | probe |
| Indexer parameter lists | good | probe |
| RH5302/RH5308 | good | probes |
| Formatter completeness | good | numbers unchanged on the same corpora |
| Self-hosting | good | exit 0 |
| Idempotency | good | probes and 3 corpora |

No gaps or blockers.

### Heads-up lines for the notes

- **New refusal.** `reihitsu-format` leaves a file unchanged and exits with `2` when code stands on the closing line of a comment that spans several lines, for example `/* license⏎*/ using System;` or `M(/* a⏎ b */ x);`. Code fixes that format such code are not offered. Remedy: move the code to the next line, or pass `--suppress-unsupported`. It occurred in none of the three corpus repositories.
- **More fixes are withheld.**
  - While a file holds a tab that RH5601 reports, only RH5601's fix is offered there. Fix the tabs first.
  - A fix that would change a line with a trailing comment (one RH5104 reports) is not offered, renames included. Move the comment with RH5104's fix first.
- **Two new rules, both Warning and on by default.** RH6025 "Comments must not touch code" (fix and Fix All; the formatter corrects it) and RH8205 "XML documentation tags must be written in lower case" (fix and Fix All).
- **Rules that report code they did not report before.**
  - RH5104 now reports `///` and `/** */` comments behind code.
  - RH5108 covers primary constructors and lambdas, and RH5105–RH5109 cover indexers.
  - RH5111 reports compound assignments, RH5302 and RH5308 report an operator alone on its line, and RH5401, RH5408, and RH5419 report wrapped property heads.
  - RH7303 reports regions inside any element.
  - The documentation rules check every declaration and partial part; RH8306 also checks indexers.
  - RH8107 and RH8202 report every element; RH5530 and RH5531 report one-line accessor bodies; RH8203 gains some diagnostics and loses others.
- **One-time formatter diff.** It touches:
  - trailing whitespace in comments, directives, and disabled text;
  - the final line break behind a trailing `#endif` or `///`;
  - blank lines around `#pragma` and `#nullable` between members;
  - the end tags of documentation elements on their own line;
  - a space inserted around comments that touch code.

  On serilog it changed 24 of 815 files. Scruffy, which is already formatted with Reihitsu, was unchanged.
- **Unchanged:** CLI options, Roslyn and .NET minimums, and shipped dependencies.

## 8. Findings

None. The check found no gap or blocker.

Two notes for the notes writer, not findings:

- Leave #2491 out of the Formatter section, because #2506 supersedes its visible output (P13).
- Leave the Playground (#2481) out, or give it one closing sentence.
