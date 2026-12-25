Role: spec author
Commit: 878ff61 (production code as on `main`)
Verdict: spec written

Change doc: `sdd/changes/2026-12/comments-withhold-fixes.md` (Draft).

## Changed requirements

- **SHARED-FIX-017 (new)**, `sdd/specs/shared/code-fixes.md`, right behind SHARED-FIX-016: no fix that changes a line on which a comment stands that RH5104 reports. It holds the answers 1A to 7A, the Fix All behavior, and one bullet that relates it to every other requirement about comments.
- **SHARED-FIX-003** — the example that pointed to the comment case of RH7004-004 is gone.
- **RH7004-004** — the sentence "a comment behind the declaration stays behind the header of the `using` statement" and its reason are deleted: such a comment always withholds the fix now, and the fix is not offered inside an interpolation hole either. The code that carries the comment can go.
- **Examples and the prose around them only** — every other requirement in the change doc's *Affected requirements* row. Their normative sentences stay, except that three list items that quoted a case which is now withheld were dropped or reworded (RH2001-004, RH2001-007, RH3001-009). The `Uses` rows follow.
- **Documentation** — `general-notes.md` has a new section; the examples of `RH5409.md`, `RH5410.md`, and `RH5411.md` have the comment on its own line, since `RuleDocumentationExampleTests` runs them through the fix. RH5104's page is unchanged.

Non-goals: what a rule reports, the formatter, the CLI, and the result of a fix that is still offered.

## Examples for the tests

- SHARED-FIX-017 — one per bullet, on both sides of each condition: split line against own-line comment and unchanged neighbour line (RH5103), edits within a line (RH2005, RH4115, RH6023), a moved line (RH7103), an indented line (RH3004), an inserted blank line (RH5002), another line of the member against the rewritten line (RH3202), comments RH5104 cannot move (RH5103, RH3202), a documentation comment and a multi-line interpolated string (RH3202, RH5002), RH5104 off, the excepted fixes (RH3201, RH6025, RH8401), and the rename across two documents (RH4109).
- Not shown as examples: the RH5104 fix itself (every example of RH5104-004 shows it), and RH5601 (change doc, entry 6).
- Fix All needs tests for both kinds of provider: one that registers its fixes one by one, and one that applies them to the document without registering them.
- **Many existing tests must change.** With a throwaway prototype of the requirement outside the repository, 862 of 20943 analyzer tests failed, over about 107 rules (most: RH5412 99, RH3004 81, RH3202 37, RH5404 35). A small part of that number came from an error of the prototype with blank lines inside a comment (RH5022, RH7303, RH7310), which was corrected; the whole suite was not run again.
- That error is worth a regression test: a comment that spans a blank line of its own text, with a blank line removed elsewhere, does not withhold the fix, because its lines are unchanged.

## Examples checked

- **How the stale examples were found.** Every marked example of the analyzer and shared specs that holds a comment was run through its fix on `main` and on the prototype; each difference was either edited or is an example of what is reported, which states no fix. The edited specs were swept again on the prototype: each remaining difference from `main` is an example that now says that no code fix is offered, or one that only shows a report. RH8402 needs a configuration file and was run by hand.
- **The *After* blocks** of edited examples are the prototype's output, compared mechanically. For a fix that is still offered, the prototype only withholds and does not change results, so they are `main`'s output as well. Two exceptions: the RH5103-003 example is the old output without the removed comment (the runner stops after ten fixes there), and the second document of the RH4109 example is derived from the rename, because the runner takes one document per project.
- **RH5604 was not run**: the runner normalizes line endings.
- **Compiled:** 222 of the 272 new or changed blocks compile. The other 50 are parsed only, each as its example was before: CS0246 for the undeclared attributes `A`, `B`, `D2` (the attribute-list examples of RH5501 to RH5530 and SHARED-ATTR-017, SHARED-ATTR-020, SHARED-ATTR-029), CS0103 for `Offset` (RH7101-004, RH7101-007), CS9401 for `unsafe` (RH6016-004), and CS0246 for `A` in the second document of the RH4109 example, which its first document declares.
- **Architecture tests:** 367 of 368 pass. `EveryRequirementOfAnEnforcedSpecIsCovered` fails for SHARED-FIX-017 until a test covers it.
- **Documentation examples:** `RuleDocumentationExampleTests` passes on the prototype with the changed pages.

## Output questions

**1 · RH5604 · Code must not contain mixed line endings, and RH5603 · File must not end with a newline — a fix that changes only the line break behind the comment**

Input — the line with the comment ends in a line break of the other kind (`␍` marks a carriage return), and the file ends with a line break:
```csharp
class C␍
{␍
    int _a; // c
    int _b;␍
} // end␍

```

Before (`main`): both fixes are offered. The RH5604 fix gives every line the same line break; the RH5603 fix removes the line break behind `// end`. No other character changes.

After, A (recommended): the line break does not belong to the line, so both fixes are offered, with the results above.

After, B: the line break belongs to the line, so neither fix is offered until both comments are moved. As the RH5604 fix changes the whole file at once, one such comment anywhere in the file is enough to withhold it.

Under both, a fix that removes spaces at the end of such a line is withheld, as already decided.

Why A: neither fix touches the code or the comment, and under B a single remark would block the RH5604 fix for the file.

The draft leaves this open: SHARED-FIX-017 speaks of "the whole text of that line" and does not say whether the line break belongs to it. The answer adds one sentence there.

Every entry under *Visible output changes* in the change doc is to be confirmed as well. Entries 1 to 7 repeat the answers already given; entries 8 (commonly written code that loses its fix) and 9 (documentation texts) are new to the maintainer.

## Internal choices

- **One relation sentence instead of edits in every spec.** SHARED-FIX-017 states that another requirement's "a comment does not withhold the fix" speaks of that requirement's own conditions only. Alternative: qualify each such sentence, which repeats the rule in dozens of places.
- **A changed line is defined by the result**, not by the edit: the line's whole text stands on a line of its own afterwards. Alternative: a list of edits, which misses members.
- **A comment between two statements inside an interpolation hole keeps today's result** (SHARED-STMT-004, SHARED-AFTERBRACE-002). Answer 4A decides it: a comment RH5104 does not report does not count, and `/* f */` was shown. Those two requirements are reached only there now, and their examples stand in such a hole.
- **No requirement is retired.** RH5103-004, RH5011-006, and RH5011-007 also cover directives and comments RH5104 does not report. The issue's claim that the comment cases of the statement fixes can all be deleted holds only in part.
- **Examples of a requirement that withholds nothing by itself** show the comment on a line the fix leaves alone; where none exists, the example says that no code fix is offered and names SHARED-FIX-017.

## Follow-up candidates

_None._
