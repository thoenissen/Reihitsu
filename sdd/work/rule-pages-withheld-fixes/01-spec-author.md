Role: spec author
Commit: 3638117
Verdict: text written

Lane: docs. `scripts/lane-check.sh docs --head worktree` printed `LANE CHECK: confirmed — claimed docs, diff needs docs`. The diff touches no C# file, so no text-only proof is needed. No spec change: every withheld fix taken off a page is already a requirement of the rule's spec, or of the shared spec the rule's spec lists under `Uses`. No requirement was added, so no covering test is needed and the lane does not widen.

Prompt: the prompt named no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ Every removed behavior is already specified (table below).

## Rule pages changed (35)

Where a deletion left the *How to fix it* section of a page with a code fix (`Code Fix ✓`) with no word about the fix, I appended "The code fix does this for you." This is the normal-case statement that `create-rule-doc` asks for ("Say whether the code fix does it for you").

| Page | Removed | Stated by | Replacement |
|---|---|---|---|
| RH2001 | fix only offered for shapes convertible safely; `init` accessors by hand | RH2001-005 (and RH2001-006 to -011, -014 for the other withheld shapes) | "The code fix does this for you." |
| RH3005 | no fix for `dynamic` or a user-declared operator; swap by hand | RH3005-005 | "The code fix does this for you." |
| RH4001 | no fix when a file with the target name exists in the same folder | RH4001-006 | none (the page already describes the fix) |
| RH4002, RH4003, RH4004, RH4005, RH4006, RH4010, RH4011, RH4101, RH4102, RH4103, RH4104, RH4105, RH4106, RH4107, RH4108, RH4109, RH4110, RH4111, RH4112, RH4113, RH4114, RH4115, RH4117, RH4120, RH4121, RH4128 | no fix when the corrected name would collide | SHARED-CASING-009, listed under `Uses` in each of these specs | "The code fix does this for you." |
| RH4012 | the same collision sentence | SHARED-CASING-009 (in `Uses` of `RH4012.md`) | none (the page already says the fix renames the union and its references) |
| RH5103 | no fix when a stray semicolon separates the statements | RH5103-004 (empty statement in the gap) | "The code fix does this for you." |
| RH5401 | fix offered only when the property fits on one line; multi-line expression without fix, by hand | RH5401-004 | "The code fix does this for you." after the first sentence |
| RH5417 | "applies … to methods, constructors, destructors, operators, conversion operators, and accessors" narrowed to "applies this change automatically"; removed the paragraph that says local functions, lambdas, and anonymous methods get no fix, and its two-block lambda example | RH5417-004 | none |
| RH7301 | no fix when the `#region` has no description | RH7301-005 | none (the page already describes the fix) |
| RH8202 | no fix when the `<value>` tag was never closed | RH8202-004 | none (the page already describes the fix) |

## Rule pages deliberately left

- RH2008, RH2009, RH2111, RH4009, RH4116, RH4118, RH5033 to RH5049, RH7305, RH7305A, RH7311, RH8203, RH8306, RH8501: "No code fix is offered, because …" on rules that have no code fix at all (`Code Fix ❌`). This is the rule-wide *How to fix it* answer, not a fix withheld in some cases.
- RH5001 to RH5021, RH5029 ("the blank line is placed above that comment"), RH5102 and RH5109 ("removes them and keeps the list on one line instead"), RH2005 ("it leaves the name alone"), RH8202 line 20 ("the code fix only deletes the tag"), RH8309 (order of same-kind elements): these describe what the fix writes in the normal case, not when it is withheld.
- RH5102:24, RH5304:29 ("accepted and not rewritten"): accepted layouts, not fix limitations.
- RH3001:24, RH6002:28, RH7310:12, RH5017:24, RH5023:24, RH8203:16, RH8303:24, RH8306:37-39, RH1002:24 and similar: these narrow what is *reported* (exceptions and corner cases). The issue's *Done when* covers withheld fixes and other limitations of the code fix only, so they stay. See the follow-up candidate below.
- RH5417: kept "Expression-bodied members … are not affected by this rule". It describes the rule's scope, not the fix.

## Examples for the tests

_None._ No requirement was added or changed. The page examples (`### Violation` / `### Correction`) are untouched, so `RuleDocumentationExampleTests` is unaffected. The deleted RH5417 lambda blocks were prose blocks, not a Correction.

## Examples checked

_None run._ No spec example was written or changed. The footer of every changed page is untouched (`RuleDocumentationConventionTests`). No page mentions the formatter.

## Output questions

**1 · Rule pages · sentences that state when the code fix is withheld**

Input: the help-link page of a rule whose fix is withheld for some inputs, for example `documentation/rules/RH5103.md`, *How to fix it*.

Before (`main`):
```text
Move each statement to its own line.

No code fix is offered when a stray semicolon separates the statements. Split the line by hand there.
```

After, A (recommended):
```text
Move each statement to its own line. The code fix does this for you.
```

After, B: unchanged from today.

The same edit applies to the 35 pages in the table above, and the list is complete: RH2001, RH3005, RH4001, the 27 naming pages (collision sentence), RH5103, RH5401, RH5417, RH7301, RH8202. Neighbouring shapes that stay unchanged under A: "No code fix is offered, because …" on rules that have no fix at all (e.g. RH5033), and sentences that describe what the fix writes (e.g. RH5001's comment sentence).

Why A: the general notes already say that a diagnostic without a fix is intended, and `create-rule-doc` keeps rule-specific withheld fixes off rule pages and in the spec, where each one is already a requirement.

Note for the lead: `create-rule-doc` and `sdd/policy.md` (*Code-fix coverage*, last bullet) already state this rule, and the maintainer wrote both. If you judge that this decides the page content, record it as resolved. I raise it because rule pages are a visible surface and `maintainer.md` lets only a spec requirement or a maintainer answer resolve a question.

## Internal choices

- Appended "The code fix does this for you." where the deletion left a `Code Fix ✓` page without a word about the fix. The alternative was to only delete. I recommend appending, because `create-rule-doc` requires *How to fix it* to say whether the fix does it.
- RH5417: I dropped the list of member kinds the fix applies to, because that list states the limitation by omission. The alternative was to keep the list.
- No spec change: each removed behavior is already stated (table above), so the docs lane holds.

## Follow-up candidates

- Rule pages still state rule-specific exceptions to *what is reported* (corner cases), which `create-rule-doc` also keeps off pages: for example RH3001:24 (`bool?` and user-defined `operator !` skipped), RH1002:24, RH7310:12, RH8203:16, RH8306:37-39. This is a documentation cleanup, not code behavior, so the code-behavior part of the follow-up filter does not apply. Each sentence would first need checking against its spec, and some of them may describe the rule's normal scope instead of a corner case. I recommend one `agent-filed` docs issue, or the deferred register if the lead prefers.
