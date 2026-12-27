Role: spec author
Commit: eb8aa4db
Verdict: change doc written

Files: `sdd/changes/2026-12/nested-documentation-elements.md` (`Draft`), `sdd/specs/analyzer/RH8310.md`, `documentation/rules/RH8310.md`, the RH8310 row of `src/Reihitsu.Analyzer.Package/README.MD`, and the specs named below. The answers 1A, 2A, 3A, and 4A stand under the change doc's `Decisions`.

## Changed requirements

- RH8310-001 — A nested element whose content starts beside the start tag and ends below it is reported — added
- RH8310-002 — Other layouts are not reported — added
- RH8310-003 — An element the formatter keeps as written is not reported — added
- RH8310-004 — Each element is judged on its own — added
- RH8310-005 — The fix lays the nested element out as the formatter does — added
- RH8310-006 — The fix is withheld for a comment that does not start its own line — added
- FMT-PIPE-032 — The documentation entry point lays out one documentation element — clarified (the RH8310 fix passes a nested element; one example added)
- RH8307-001 — clarified (`Why:` points to RH8310); its non-goal points there too
- SHARED-DOC-008 — clarified (the rule range it names ends at RH8310)
- Non-goals and introductions that name the layout rules: RH8107, RH8202, RH8204, RH8205, RH8304, RH8305, RH8308, `shared/element-documentation.md`, `formatter/documentation-comments.md`

Type names the spec requires: `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer` and `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagCodeFixProvider`.

Not written, because they belong to the implementer: the resource entries of the new rule, the `.editorconfig` severity line, and the `Reihitsu.sln` entry of the rule page.

## Examples for the tests

RH8310-001 to RH8310-006, and the new example of FMT-PIPE-032.

## Examples checked

RH8310 does not exist in the tree. The examples ran on a throwaway copy outside the repository that holds a prototype of the rule and calls the existing fix. Nothing of the copy is committed. Every C# block of `RH8310.md` (25), of the change doc (11), of the rule page (2), the new FMT-PIPE-032 pair, and one further input were one directory of 41 files.

- All examples: `scripts/compile-fixture.sh` — 41 compiled, 0 with errors.
- RH8310-001 to RH8310-006, the change doc, the rule page, and FMT-PIPE-032: `scripts/apply-fix.sh --diagnostics-only RH8310` — under LF, the reported spans equal the `{|RH8310:…|}` marks of every block; blocks that are "not reported" give `no-diagnostic`.
- RH8310-005, change doc sections 1, 2, 3, and 5, the rule page, and FMT-PIPE-032: `scripts/apply-fix.sh RH8310` — each result (LF) equals the block the text shows as fixed. LF and CRLF: 46 arms fixed, 4 `no-fix-offered`, 32 `no-diagnostic`, no other status.
- RH8310-006 and change doc section 6: `no-fix-offered`, behind a token and behind `/* c */`.
- RH8310-005, the fix of the inner element alone: the runner always takes the outer diagnostic first, so the two results were not run as shown. The same shape with `<remarks>` as the outer element, which RH8310 does not report, was run instead: `<remarks><para>First⏎second</para></remarks>` keeps both `<remarks>` tags in place, and `<remarks><para>Only⏎</para></remarks>` becomes one line.
- Fix All was not run: the runner applies single fixes in document order, which SHARED-FIX-002 makes the expected Fix All result.
- The formatter on the fixed files of RH8310-001, RH8310-005, and the rule page (`scripts/format.sh --force`, twice; the second run changed nothing): it changes no line inside an element the fix laid out. It changes only the top-level elements around them and the line starts of FMT-DOC-020.
- `scripts/test.sh --project architecture`: 365 passed, 3 failed, all three only because the rule and its tests do not exist yet — `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, and `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

The run can continue; no test of the spec examples depends on the answer. It is asked with the batch before the test implementer.

**1 · RH8310 · Content after opening tag of nested XML element must be on same line as closing tag — the texts**

The title is answered (1A). The message, the code fix's title, and the rule page were not shown in that question.

| Text | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| Diagnostic message | none | `Content after opening tag of nested XML element must be on same line as closing tag` (the title) | as A |
| Code fix title | none | `Normalize XML documentation element text layout` (the title of the RH8307 fix) | `Normalize nested XML documentation element text layout` |
| Rule page | none | `documentation/rules/RH8310.md` as written in this commit | as A |

The rows are complete, apart from the package README row, which repeats the title.

The rule page's description: "This rule reports an XML documentation element inside another element, such as `<para>`, `<item>`, or `<code>` inside `<remarks>`, whose content starts on the same line as its opening tag but whose closing tag is on a later line."

Why A: both fixes do the same thing to an element, and the message of RH8307 is its title too.

## Internal choices

- RH8310-005 refers to RH8307-004 for the layout. The alternative, a shared spec that both rules use, would move a requirement for one sentence.
- RH8310-006 states its cause as any text in front of the comment's first `///`, a comment included, which is what the existing guard checks. RH8307-005 names only a token; that gap is already in the deferred register (`rh8305-rh8307-doc-comment-behind-delimited-comment-unstated.md`) and is not touched here.
- One consequence of 3A and SHARED-FIX-006 is written out in RH8310-005 and in the change doc: for `<item><description>Only⏎</description></item>`, the fix of the inner element alone gives one line and clears both diagnostics, while the outer fix, Fix All, and the formatter give three lines. Each requirement gives exactly one output, so it is not a question.
- An element of a comment whose XML is malformed for another reason, such as a bare `&`, is reported (RH8310-001): the formatter lays it out, and 2A covers every element it lays out.
- The RH8307 rule page is unchanged: it stays true, and what RH8307 reports does not change. The alternative is a pointer to RH8310 there.
- The RH8310 page does not name the inline elements or `<code>` content as exceptions, as `create-rule-doc` asks.
- The list of rules in SHARED-DOC-025 names neither RH8205 nor RH8307 today, so RH8310 was not added to it; RH8310-001 states the case itself.

## Follow-up candidates

_None._
