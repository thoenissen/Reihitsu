Role: spec author
Commit: 6238b9b
Verdict: spec written

The prompt carried a hoped-for content for the clarification (decision 6 in `00-lead.md`: "a created list holds only its specifier, with its trailing whitespace, and its attribute"). I did not take it as given; the sentence below is derived from `TargetAttributeListShapeCodeFixProviderBase.ApplySplitCodeFixAsync` (`[{target.ToFullString()}{attribute}]`) and from running the code fix. It agrees with decision 6 and adds one detail the code shows: whitespace between the target name and its colon is part of the specifier as written, so it is kept too.

## Changed requirements

- SHARED-ATTR-017 — The split fix starts each further list on a new line — clarified. New normative sentence: between its brackets, each created list holds nothing but the reported list's specifier (as written, from the target name through the whitespace behind its colon) and its one attribute (as written, from its first token through its last); whitespace and line breaks behind `[`, around a comma, or in front of `]` belong to no created list. One `Why:` sentence and one example (*what each list holds between its brackets*) added. No visible output changes, no change doc, no new ID, no rule page change.

## Examples for the tests

SHARED-ATTR-017, the new example "what each list holds between its brackets". It covers skeptic cells 1–4, 7, 9 and 11 in two lists: `[ A(1) ,B( 2 ) ]` (space behind `[`, space in front of a comma, no space behind it, space in front of `]`, whitespace inside an attribute) and `[method :  A,⏎        B⏎    ]` (whitespace inside the specifier, line break and indentation in front of an attribute and in front of `]`). Cells 5, 6, 8 and 10 stay as the skeptic listed them.

## Examples checked

- SHARED-ATTR-017, new example: `scripts/apply-fix.sh RH5514 /tmp/sa1555/decl` gave `fixed` under LF and CRLF, with the diff equal to the example's output (`[A(1)]` / `[B( 2 )]`, `[method :  A]` / `[method :  B]`); `scripts/compile-fixture.sh` on the input and on the output, each with `AAttribute`/`BAttribute` declarations appended, compiled. As written in the spec (no attribute declarations, like the other examples of the requirement) the example is parsed only; the test needs the two attribute classes, which the RH5514 tests already declare.
- Also run: `[ method: A, B ]` gave `[method: A]` / `[method: B]`; `[A(1) ,B( 2 )]` gave `[A(1)]` / `[B( 2 )]`, LF and CRLF.
- The other examples of SHARED-ATTR-017 are unchanged.

## Output questions

_None._ The clarification states today's code-fix output; it decides nothing about the formatter (FMT-STRUCT-028 is untouched, and its trivia in front of `]` stays outside its requirement, as decision 5 and the follow-up candidate record).

## Internal choices

- Clarified inside SHARED-ATTR-017 rather than adding a new requirement, as decision 6 asks; the sentence is part of what the split fix writes, which SHARED-ATTR-017 owns. Alternative: a new SHARED-ATTR-025 requirement.
- The sentence names the specifier "as written, from the target name through the whitespace behind its colon", which keeps whitespace between the name and the colon (`[method :  A]`); this is today's output and pinned by the example. Whitespace in front of the target name is either the `[`'s trivia (dropped) or behind a line break, where SHARED-ATTR-023 withholds the fix, so the boundary is stated by token (behind `[`) rather than as a list of cases.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
