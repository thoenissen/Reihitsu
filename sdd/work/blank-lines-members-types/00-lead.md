# Lead — blank-lines-members-types

- Issues: thoenissen/Reihitsu#2177 (agent-filed), thoenissen/Reihitsu#2065 (agent-filed). Milestone 1.9.0.
- Slug: `blank-lines-members-types`
- Branch: `claude/ecstatic-brown-tgpkwx` (session-designated). Draft PR: thoenissen/Reihitsu#2309.
- Lane: **behavior change** for both. Both ask the formatter to insert blank lines it does not insert today, which `sdd/specs/formatter/blank-lines.md` lists as a non-goal (between members), so a change doc is required. One shared mechanism (the blank-line phase), one change doc for both, as the maintainer's comments ask.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check (main @ 94398a0c, `scripts/format.sh`)

Input (the maintainer's decided example on #2177):

```csharp
using System;namespace N;class C{private int _a;private int _b;public int P{get;}void M(int x){switch(x){case 1:{M(2);break;}default:{M(3);break;}}}}class D{}
```

Today's output: no blank line behind `using System;`, behind `namespace N;`, between `_b` and `P`, between `P` and `M`, between the two switch sections, or between `C` and `class D;`. Block-scoped namespace with `class A{}` `class B{}` and members: no blank line between the types nor between members either. **The goals do not hold yet — the run goes on.**

## Maintainer's clarifications (summary)

Both issues carry a comment recording the maintainer's decision from the 1.9.0 question round (2026-12-11, question 1, answer A with one change; also recorded in the coordinator's `state.md` Decisions). Summary:

- One blank line is inserted where none is written: behind the using block; behind a file-scoped namespace declaration line; between two type declarations (#2065), top-level and nested; between every two members of a type (a nested type is a member); and between two switch sections when the first one ends with `}`. The switch-section case belongs to #2177.
- Exception: two consecutive fields get no blank line, and a blank line the author wrote between two **undocumented** fields is removed. A field with a documentation comment in front of it still gets its blank line (RH8303). Between a field and any other member the blank line is inserted.
- An existing blank line is kept (other than the field exception).
- Unchanged: no blank line behind an opening `{` or in front of a closing `}`, and none between enum members.
- The decided output for the input above is:

```csharp
using System;

namespace N;

class C
{
    private int _a;
    private int _b;

    public int P { get; }

    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }

            default:
                {
                    M(3);

                    break;
                }
        }
    }
}

class D;
```

## Maintainer answers

- 2026-12-11 (1.9.0 question round, before this run): question 1, answer A with the field exception — as summarized above. Applies to both issues.

- 2026-12-20 batch 1: S6 → **A** (the whole-node fixes RH5205, RH3208, RH3202/RH3203, RH3004 with an expression-bodied lambda write the switch-section blank line as the formatter does). Q1, Q2, Q3, Q5, Q6, S1–S5 still open (a reply "b" was asked back).
- 2026-12-20 batch 1 answers: Q1 A, Q2 A, Q3 A, Q6 A, S2 B, S1 A, Q5 A, S6 A (confirmed).
  - S4 → B with a rule of its own: field-like events with the same modifiers stay together, but e.g. static and non-static are separated. Confirmed by C1.
  - S3 → all three separated: constants, static fields, instance fields are the three groups to separate. Confirmed by C1.
  - S5 → C, plus a blank line in front of the `#if` as well. Confirmed by C2.
- 2026-12-20 confirmations:
  - C1 → **A**: groups of consecutive field declarations by kind only — constants; static fields; instance fields; instance field-like events; static field-like events. Accessibility, `readonly`, `volatile` do not start a group. Inside a group no blank line (an author's blank line between undocumented members of one group is removed, Q6A/S2B/Q5A apply); between groups, and between a group and any other member, one blank line. Example decided:
    `public const int A = 1; private const int B = 2;` | `public static int s_a; private static readonly int s_b = 1;` | `public int _c; private readonly int _d;` | `public event EventHandler E1; private event EventHandler E2;` | `public static event EventHandler S1;` — `|` = one blank line.
  - C2 → **A**: where a member gap gets a blank line, it goes in front of the opening `#if`; none between `#if` and the member it guards; one behind `#endif`. Where the gap gets none (two fields of one group, using directives), none around the directive either. Same for switch sections (in front of `#if` when the section above ends with `}`). The decided C2 output is in the chat batch and in 04's prompt.
- 2026-12-20 batch 2: O2 → **A** (a conditional group is placed by its directives alone; separated on both sides between a field and a method). O1: the maintainer leans to B ("then the blank line in front of the pragma is missing? rather B?") — asked back as O1' with the comment case and `#nullable` neighbours.
- 2026-12-20 O1 → **C** ("leave it for now"): a member gap whose directive directly in front of the member is `#pragma` or `#nullable` is left as written — no blank line inserted or removed around it. S5's comment case is unchanged (the blank line above a comment between `#pragma` and the member comes from the comment rule). `#if`/`#endif` per C2.
- 2026-12-20 P1 → **A** (`#line`/`#warning`/`#error` in front of a member: as written, like `#pragma`/`#nullable`). P2 → **A** (`using …;` / `#nullable enable` / `namespace N;`: as written; only the blank line behind the namespace head is added). P3 → **B** (`}` / `#if … #endif` / `#pragma` / member: the `#if` group follows C2 — blank line in front of `#if` and behind `#endif`; only the `#pragma` directly above the member stays as written).
- 2026-12-20 R1 → **A** (a split field declaration with a comment in front: the author's blank line behind the last split field is removed when the next field is of the same group). The maintainer adds: separating field groups by access may be considered later → follow-up F5.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 13 | Test implementer 21 | Expected output of `DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` (`}` / `#if NEVER … #endif` / `#pragma` / `#region R` / `#pragma` / member) | Blank line behind `#endif`; region blank lines per FMT-BLANK-013 | Answered pattern of P3 B and C2 with a region inside the directive run (auditor 24 hint) | Covered by answered patterns; FMT-BLANK-013 unchanged | c1c07cfc |
| 12 | Auditor 19 hint | Behind the using block, a disabled `#if X` group holding a type gets no blank line in front of `#if` (blank behind `#endif`), an active `#if !X` group gets one in front | Follows the answers; no question | C2's decided example (disabled `#if NET` holding a using gets none in front) and O2 A (switched-off code is never read) give the disabled case exactly one output; the active case is a type behind the using block (FMT-BLANK-023 + C2) | Covered by answered patterns; listed in the PR's Review notes | adee848c |
| 11 | Before audit | Re-run the spec checker after the post-merge sweep (17, 18)? | No; the auditor reads the whole diff against the specs | 17/18 changed only test expectations and example outputs that the run's requirements decide, plus one README sentence | Internal process | — |
| 10 | Spec author 18 | Update examples in main's change docs token-pair-spacing.md / max-line-length.md? | No | A change doc records its decision as made; the specs carry the current examples | Internal record | 3b2162bf |
| 9 | Implementer 12 | RH5404 nested type that cannot keep its code, then another member: blank line between them? (replaces row 7) | Yes — the test's expected output gets the blank line; spec author narrows RH5404-003's "no blank line is inserted between two members" to members that keep their code, and lists the case in the change doc | Answered pattern of S6 A (a fix that lays out a node as formatting the document gives writes the formatter's blank lines); FMT-PIPE-035 lays out such a part "as if it were no part"; RH5404-003's Why gives "the result formatting the document gives"; the alternative (~85 lines, breaks FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode) is rejected | Covered by the S6 answered pattern; listed in the PR's Review notes with input and output | (13/14) |
| 8 | Test implementer 11 | RH7310 SHARED-FIX-007 example keeps blank lines between undocumented instance fields of one group, which FMT-BLANK-022 now removes | Spec author changes the example's members to different groups/kinds; test fixture follows | The RH7310 fix keeps blank lines as written (not changed code); the example only illustrates blank-line handling and does not depend on member kind | No input's output changes; the fix's behavior is unchanged | (13/14) |
| 7 | Test implementer 11 | RH5404 nested-type fix now writes a blank line between parts | Code wrong; test stands | RH5404-003 and FMT-PIPE-035 (unchanged) keep blank lines between parts as written | Unchanged requirement decides it | (12) |
| 6 | Implementer 10 | 27 stale expectations in untouched test files (PhaseCombination, LineEnding Unicode rows, Union structural, RH5111, RH5404, RH7310, RH7101, RH3005) | Test implementer updates them (inputs where a test asserts formatting changes nothing) | Each output follows a decided answer: members (FMT-BLANK-021, 1.9.0 answer), field groups (C1A, Q6A) | Outputs decided by maintainer answers | (11) |
| 5 | Cleaner 09 | 3 failing tests in BlankLinePhaseDocumentationCommentTests (doc comment kept behind a field's code; extra line break) | Code is wrong; tests stand | FMT-BLANK-012 is unchanged and FMT-BLANK-021/022 give the same outputs (two fields of one group) | Unchanged requirement decides it | (10) |
| 4 | Implementer 08 | New type `BlankLineMemberSpacingRewriter`, `CollapseLeadingBlankLines` widened to internal | Accept | The issues' own fix (not a structural change under escalation 9); widening reuses an owner instead of copying it | Internal structure | c36345a5 |
| 3 | Spec author 06 | Using tail `using …; #if X / using …; / #endif / #nullable enable / namespace N;` | Blank line behind `#endif`, none between `#nullable enable` and `namespace N;` — answered pattern of P3 B + C2 + P2 A | P3's reason ("the `#if` group follows C2; only the non-conditional directive directly above the code stays as written") gives exactly one output; C2 decided the blank behind the using block's `#endif` | Covered by an answered pattern; listed in the PR's Review notes | 9e59d63e |
| 2 | Skeptic | File the extern-alias / file-attribute-list blank lines as a follow-up? | Drop | The question as asked in the 1.9.0 round stated its list of places is complete, so the maintainer's answer already decides these gaps stay as written (02-skeptic.md) | Decided by the maintainer's answer; nothing changes | — |
| 1 | Intake | Do the recorded decision comments (agent footer) count as maintainer answers? | Yes | The coordinator's `state.md` Decisions line of 2026-12-11 records the same answer as the maintainer's, from the 1.9.0 question round; the comments only copy it onto the issues | Internal: which record holds the answer | — |

## Follow-up candidates

- ~~Blank lines behind extern alias directives and behind file-level attribute lists (01-spec-author.md)~~ — dropped, decision 2.
- F1: RH5020 reports a `/* */` comment that starts its line with code behind it, while the formatter removes the blank line above it in front of a statement — formatter/analyzer disagreement already on `main` (02-skeptic.md). → **register** (no damage, no corpus file named, not asked for).
- F2: FMT-BLANK-020's first example shows `// end of list` in the column of `]`; formatter and `CommentBeforeBraceBlankLineTests` put it in the elements' column — stale spec example on `main` (03-spec-author.md). → **issue** (spec text defect, not code behavior; the filter does not apply).
- F3: switch section behind a `break`-ending section with an `#if` in front still gets no blank line (FMT-BLANK-006, RH5011-002), while `}`-ending sections now get them (04-spec-author.md). → **register** (no damage, no corpus file named).
- F5: consider separating field groups also by accessibility (maintainer's idea, 2026-12-20, after R1); today's groups are kind-only per C1 A. → **issue** (the maintainer asked for it).
- F4: blank-line placement around `#pragma`/`#nullable` in front of a member, left as written for now by the maintainer (O1 → C); carries O1' (options B, D, A) and P2 (B, C) as its question; cause: a directive that is neither conditional nor region directly above the code behind the gap. → **issue** (corpus: `src/Reihitsu.Analyzer.CodeFixes/Base/CasingCodeFixProviderBase{T}.cs:750`, `#pragma warning disable RH2104` directly above `private readonly struct FixAllCandidate`).

## Worklist / next step

- Done: claim, intake check, spec author (01, spec written; change doc Draft; output questions Q1–Q6 for the batch before the test implementer).
- Done: skeptic (02): #2065 proceeds; #2177 needs output questions. Batch = Q1, Q2, Q3, Q5, Q6 (01-spec-author.md) + S1–S6 (02-skeptic.md; S5 replaces Q4). Skeptic's internal spec recommendations go to the spec author with the answers.
- Paused by the maintainer 2026-12-13; resumed 2026-12-20.
- Asked 2026-12-20: batch 1 = Q1, Q2, Q3, Q5, Q6 (01) and S1–S6 (02), labels as drafted; S5 replaces Q4. Waiting for the answers.
- 2026-12-20: maintainer asked to merge main (29 commits, incl. #2316 RH5110 changes only the reported code — S6 likely stale). Merge conflict in structural-transforms.md → spec author (03) resolves, re-checks spec/change doc and re-runs every batch-1 question. Done (03, merge 279babc3): Q1, Q2, Q3, Q5, Q6, S1–S5 still hold as asked; S6 re-issued from 03 (RH5205 on a lambda with a braced switch section; same labels). Waiting for the batch-1 answers.
- Process changed on main: timing-log prefix in every role prompt; follow-up filter (sdd/policy.md) and deferred register (squad/deferred/) decide `issue`/`register`; reduced audit option; validator build-free case.
- Done: spec author 04 (95c5fc83): answers applied, FMT-BLANK-026 new, change doc still Draft; open O1 (#pragma in front of a member), O2 (switched-off #if field between a field and a method) — asked 2026-12-20 as batch 2.
- Done: spec author 05 (ffabbb95): O1 C, O2 A applied, change doc Accepted. 05 widened O1-C three ways (other non-conditional directives; all four gaps incl. using tail; whole gap incl. an #if before the pragma). Not decided by the answer → asked 2026-12-20 as P1–P3.
- Done: spec author 06 (9e59d63e): P1–P3 applied, change doc Accepted, no open questions.
- Done: test implementer 07 (64075cb7, 84e17f37): tests written, ~230 formatter + 39 analyzer + 2 CLI expectations updated (blank lines only).
- Done: implementer 08 (c36345a5, 8b05228b, self-hosting reformat 5183cc50 — 9 files, blank lines only; S5 pragma+comment case and `}` switch sections).
- Done: cleaner 09 (67b7a9a7): format and Release build clean; 3 existing formatter tests fail → implementer 10 (fresh), with full formatter/analyzer/CLI project runs.
- Done: implementer 10 (555d3448): 2 of 3 fixed; whole-project runs show 27 stale tests in untouched files (see 10). → test implementer 11 (fresh).
- Done: test implementer 11 (b34e378f): 23 updated; open: RH5404 ×2 (code), RH7310 ×2 (spec example); RH3005 spec examples lack the const/field blank line; RH7103 warning in BlankLineEditor.cs:346 (cleaner).
- Done: implementer 12 (0cd260fe): no code change; RH5404 test disputed → decision 9.
- Done: spec author 13 (e85f6254): SHARED-FIX-007/RH7310-004 examples, RH3005 examples, RH5404-003 narrowed + change doc entry.
- Done: test implementer 14 (a33a859e): all formatter/analyzer/CLI/architecture tests pass (Debug).
- Done: cleaner 15 (6d289535): Release build clean; self-hosting rows pass (only WorkingDocumentsDirectoryContainsNoFiles fails, from sdd/work/).
- Done: spec checker 16 (aa014cda): consistent, no findings.
- Merged origin/main (3 commits: #2307 spacing, #2308 max line length, #2310 trivia-free) cleanly.
- Done: test implementer 17 (ec3bb3bc): 5 stale tests from main updated (FMT-BLANK-022); all projects green.
- Done: spec author 18 (3b2162bf): FMT-SPACE-038 output, scripts/README.md trivia-free wording.
- Build (Release) green on b5d2344e, 0 warnings. Auditor 19 (full, audited SHA adee848c, base a315c7b8): findings — #1 (high) blank line behind a split commented field declaration removed, undecided → asked as output question R1 (2026-12-20); #2 (medium) missing FMT-BLANK-026 test for the region-skip branch → repair round 1 (test implementer).
- Repair round 1 started (R1 A). Spec author 20 (a8ea65eb) done. Test implementer 21 (c1c07cfc) done. Cleaner 22 (77568632) clean; spec checker 23 (a182b85d) consistent. Auditor 24 (b21d5583): pass, text cleanup — finding #3 (low): FMT-BLANK-022's split-declaration sentence omits the no-directive condition. Audited SHA f9f846ba. Spec author 25 spawned (a duplicate spawn was stopped before it wrote anything; tree verified clean). Spec author 25 (ca1d2226) reworded; TEXT-ONLY PROOF: PASS (base f9f846ba). Validator 26 (d75577b7): PASS on de013228 (default set + line-count rows). Next: lane check, issue manager 27 (F2, F4, F5), note + register entries (F1, F3), delete sdd/work, trigger commit, PR body.
- Next: repair round 1: spec author (change doc/FMT-BLANK-022 per answer) + test implementer (#2, and #1 per answer) [+ implementer if B] → cleaner → spec checker → auditor (repair only) → validator.
- Old: spec author 18 (main's new spec examples stale under the run) → cleaner if needed → build → auditor.
- Old (was: spec author 13) (SHARED-FIX-007 RH7310 example, RH3005 examples) → test implementer 14 (RH7310 fixture, RH5404 nested-type expectation) → cleaner → spec checker (note from 08: `sdd/formatter-architecture.md` BlankLinePhase row does not name the new subphase).
- Old: spec author (fresh, 04) amends the change doc and spec with the answers + 02 internal recommendations, sets Status: Accepted; then test implementer.
- Old next: record answers; continue/spawn spec author with the answers plus the skeptic's internal recommendations (02 *Internal choices*) and Status: Accepted; then test implementer.
