Role: skeptic
Commit: 2354ada
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict; it named the issue, slug, lane, handovers, and diff (29cc728..083ff78). Sources of the deleted handovers were read with `gh api repos/thoenissen/Reihitsu/contents/<path>?ref=<parent of the removal commit>`: comma-comment-layout at 5195585 (parent of cf0c9ad, PR #1749), ordering-move-directives at 83f0e54 (parent of bed8516, PR #1940), raw-string-tab-alignment at 0dab68a (parent of 2fa82c2, PR #1923), region-column-nested-rows at ced20d4 (parent of 0914631, PR #1995).

## Premise

Real, slightly overstated. On `main` (29cc728) `sdd/changes/2026-11/comma-behind-comment-unsupported.md:102` pointed at `sdd/work/comma-comment-layout/04-skeptic.md`, §1, a path that no longer exists in the tree (`sdd/README.md` line 149: `work/<slug>/` is deleted before the PR is ready). The content is not strictly "lost": GitHub still serves it from PR #1749's commits (fetched above), but nothing in the merged tree says where, so a reader of the change doc cannot follow the pointer. No caller question arises: the change is text of change docs, no surface of `Reihitsu.*` reads it.

Editing a merged change doc against `sdd/README.md` line 110 ("not edited to track later changes"): these edits track no later change; they restore the doc's own record. Agreed with the spec author.

Restored facts, each checked against its source:

- **Comma definition.** Matches 04-skeptic §1's definition sentence and FMT-UNSUP-009's first paragraph, which is word-for-word the same at the merge of PR #1749 (c6d199c) and today (`sdd/specs/formatter/unsupported-syntax.md:381`).
- **Measurement commits.** 04-skeptic's `Commit:` is 1ebfddac (still served by `gh api .../commits/1ebfdda`); `gh api .../compare/6ab3d75...1ebfddac`: ahead 10, behind 0, the 10 changed files are all under `sdd/`; 6ab3d75 is an ancestor of `main` (`compare/6ab3d75...29cc728`: `ahead`).
- **Initializer variant at the statement column, `, d` active and held, enum lists unchanged** — all in 04-skeptic (§1, §2 *Checked and kept*, §3, and its `Before (main)` block). `DEBUG` undefined in the CLI parse still holds: `src/Reihitsu.Cli/FormatCommandHandler.cs:144` builds `CSharpParseOptions.Default.WithLanguageVersion(languageVersion)`, no preprocessor symbols.
- **Ordering question labels.** Each bullet's label matches its heading: 1668-1, 1668-2 in `01-spec-author.md` (lines 220, 269; 1668-2 marked "only if 1668-1 is B"); 970-1, 970-2 in `01-spec-author.md` (58, 114); 970-3, 970-4 in `02-skeptic.md` (122, 190). The answers match `00-lead.md`'s *Maintainer answers*.
- **Raw-string count.** `00-lead.md` of that run: "Batch 1 ..., questions 1-4 of `01-spec-author.md`"; its skeptic added no question (`02-skeptic.md` line 125). Four, all from the spec author: correct.

Three defects remain; see *Internal choices* (two wording errors) and *Issue goals* (one missed member of the class).

## Mechanism and candidates

_N/A._ (no code defect). The text class is "a change doc or spec that points at a file of a deleted `sdd/work/` folder". Its members, searched with `rg` over `sdd/changes`, `sdd/specs`, `documentation` for `sdd/work/`, for `\b[0-9]{2}-(lead|spec-author|skeptic|...)\b`, and for `handover [0-9]`:

| Member | Found by the issue's grep | In the diff |
|---|---|---|
| `comma-behind-comment-unsupported.md:102` | yes | yes |
| `ordering-move-refuses-conditional-groups.md:230` | yes | yes |
| `ordering-move-warning-nullable-pairs.md:214` | yes | yes |
| `raw-string-tab-indentation.md:335` | yes | yes |
| `region-column-nested-rows.md:735` — "(handover 05, output question 1)" | **no** (no `sdd/work/` in it) | **no** |

Other "output question N of the run" phrasings (`rh7105-closed-safe-modifiers.md`, `rh2001-auto-property-only.md`, `rh2001-rename-binding.md`, `own-line-comment-before-every-brace.md`, `conditional-access-assignment-fix-layout.md`) state the answer and its content inline and name no file: not members. `squad/` and `documentation/` hold no pointer into a specific run's work folder (only the `<nn>-<role>.md` templates of the process files).

## Breaking inputs

_N/A_ for failure classes: no code, test, or compiled file changes (the spec author's text-only proof passes). The member missed by the diff:

- `sdd/changes/2026-11/region-column-nested-rows.md:735` ends with "(handover 05, output question 1)". The source, `sdd/work/region-column-nested-rows/05-spec-author.md` at ced20d4, *Output questions* §1 "Formatter · comments next to the other braces of a multi-line array initializer" (inputs `var e = new[] /* c */ { 1,⏎2 };` and `int[] a = { /* first */ 1,⏎2 /* last */ };`), was asked as **batch 3** and answered **A**: per that run's `00-lead.md` line 18, "a comment next to any brace of a multi-line array initializer (`new[] /* c */ {`, `{ /* first */ 1,`, `2 /* last */ }`) keeps its line; the brace or element next to it moves". The change doc names batches 1b, 1c, and 2 elsewhere but never batch 3 (`grep -n -i "batch 3"` finds nothing), so this pointer is the doc's only record of a maintainer answer to an output question, which `sdd/README.md` (*Change docs*) says the `Decisions` section records. The paragraph's own text already states the rule; what is missing is that batch 3 answered it, and the question's subject.

No existing test applies (change-doc text).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Change docs under `sdd/changes/2026-11/` | must change: the four in the diff, plus `region-column-nested-rows.md:735` |
| Specs under `sdd/specs/` | must stay (FMT-UNSUP-009 is cited, not changed) |
| Analyzer, code fix, Fix All | not involved |
| Formatter, `Reihitsu.Core`, CLI | not involved |
| Rule pages | not involved |
| Tests | not involved |

## Refuse option

- **Leave the pointers.** Costs nothing now; the four answers' subjects (ordering, raw) and the comma definition and measurements then stay readable only through PR-branch commits that the merged tree does not name. The comma paragraph loses the most (the definition of an answered escalation 10); the ordering and raw docs lose little, since their answers already carry their content. Not recommended: the fix is a few sentences of text.
- **A durable pointer instead of the facts** (e.g. PR #1749 plus the commit 5195585 and the path). Cheaper to write, but depends on GitHub keeping PR refs and still fails the issue's grep goal. Not recommended.
- Declaring a shape unsupported is not an option: no formatter or code-fix shape is involved.

## Output questions

_None._ Change-doc text is internal (`squad/maintainer.md`).

## Internal choices

1. **Wrong question counts in the two ordering docs (recommend: fix).** Both docs came from one run, PR #1940, over #970 and #1668 (`gh api commits?path=...`: both added by 1788f94; that run's `00-lead.md` lists six answers in batch 1: 970-1..4 and 1668-1..2). The new text says "the two output questions of this run" (`ordering-move-refuses-conditional-groups.md:230`) and "the four output questions of this run" (`ordering-move-warning-nullable-pairs.md:214`); the run had six, and the second doc itself names thoenissen/Reihitsu#1668 (lines 204, 241). Recommend "this change's two output questions" / "this change's four output questions", or naming the issue. Alternative: keep "of this run" without a count, as before — accurate but vaguer.
2. **The answered scope "every comma token" is not stated (recommend: add).** The maintainer's answer, as recorded in PR #1749's `00-lead.md`, was "comment, directive, or disabled text between a comma and the token in front of it, comma on a later text line; every comma token; definition per 04-skeptic §1", and §1's *Lists* bullet is the choice of a uniform rule over every comma rather than only the lists with a special case. The new sentence says "between a comma token and the token in front of it", which a reader can take as any comma but does not say the scope was decided. Recommend stating that the shape covers every comma token of the input, whatever list it separates or ends, a trailing comma included (FMT-UNSUP-009's third bullet says the same). This also explains the paragraph's own enum measurement: enum lists were declared although nothing was deleted there.
3. **Attribution of the comma facts (recommend: soften, optional).** The new text says "The skeptic measured with `scripts/format.sh` ...:" and lists, among the measurements, that `DEBUG` is undefined in the CLI's parse (a code fact) and that parameter and constraint variants were laid out correctly (04-skeptic states this in §3 without a fixture output; its `Before (main)` block shows only the argument, initializer, and `#if DEBUG` variants). 04-skeptic's own header says its outputs come "from `scripts/format.sh` on scratch fixtures (run twice, stable) and from reading the code regions named". Recommend "established with `scripts/format.sh`, run twice and stable, and by reading the code". No other consequence.
4. **"which FMT-UNSUP-009 states" in a history record (recommend: keep).** The requirement's first paragraph is identical at c6d199c and today, so the clause is true; it would need no edit unless FMT-UNSUP-009's core sentence changes, and the definition is written out in full anyway.
5. The spec author's handover lists the remaining `sdd/work/` hits in `introduce-sdd.md` as lines 16, 151, 190, 208, 220; `grep -rn "sdd/work/" sdd/changes sdd/specs` also finds line 232. It is descriptive too, so the issue's second goal holds as the handover says; only the line list is incomplete.

## Issue goals

- **"The paragraph states the shape's definition and the measured facts directly, with no path under `sdd/work/`."** Keep; met by the diff, subject to internal choices 2 and 3. No visible output.
- **"`grep -rn "sdd/work/" sdd/changes sdd/specs` finds only text that describes the working folder."** Change: the grep is a proxy that misses `region-column-nested-rows.md:735` ("handover 05"), the one member whose pointer is the only record of a maintainer answer (batch 3, A). Recommend the goal read "no change doc or spec points at a file of a deleted work folder", and take that line into the run as an adjacent fix on the pattern of decision 1 (same defect, same kind of file, one sentence, lane check unchanged since it is another `sdd/changes/**` path). No visible output.
- **The issue's *Files or areas* claim** that no other change doc carries such a pointer is wrong (four more exist); decision 1 already handles three of them.
- **"the definition it names is lost"** is overstated: it is still served from PR #1749's commits. The goal stands anyway, since the merged tree does not lead there.

## Architecture findings

_None._

## Follow-up candidates

- Already in `00-lead.md`: the lane check classifies every edit under `sdd/changes/**` as a change doc, so a text-only correction of a merged change doc needs the behavior-change lane. Confirmed by the spec author's lane-check output; nothing to add.
- Possible process follow-up (squad process, not product): nothing stops a change doc or spec from citing a handover while the run is open, and the removal commit deletes the target. A check at the deletion step (the lead's publishing step, or an architecture test over `sdd/changes` and `sdd/specs` for `sdd/work/<slug>/` paths and `handover <nn>`) would catch it. Change-doc text only; no output question.
