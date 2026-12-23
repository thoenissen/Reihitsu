Role: spec author
Commit: df8786e
Verdict: spec written

Repair round 2, findings 2 to 4 of `32-auditor.md`. The prompt's work items are the lead's recorded decisions 25 and 26; it named no hoped-for verdict.

## Changed requirements

- RH5308-007 — The fix is withheld for a parenthesized branch in a `for` header or a tuple — added (decision 25). The diagnostic stays.
- FMT-PIPE-024 — Node-level input facts are plain values — changed (decision 26). A context gets every fact about the construct it stands in, decided as for a target: one-line property, list element, joined construct, `for` header, index or array size, element-access arguments, case-label pattern, assigned collection initializer. Depth anchor and chain continuation stay `none`: no caller passes a context they would describe.
- RH5111-004 — changed: the layout the code around the construct demands holds for every kind of construct (FMT-BREAK-099, FMT-BREAK-100, FMT-BREAK-015), with an example.
- RH5111-006 — clarified: in a header or a tuple a wrapped link is joined.
- `src/Reihitsu.Cli/README.MD`: the sentence names the chain of `or` and `and` patterns (finding 4).
- Change doc: affected requirements, *What*, item 23 with before and after for both fixes, and one sentence under the decision on question 15.

`sdd/formatter-architecture.md`, `shared/code-fixes.md`, and the rule pages state nothing that changes.

## For the lead: decision 26 reaches one place outside headers and tuples

The list-element fact is one of the facts a target gets, so the RH5111 fix also changes for an assignment behind a `?.` in an **argument**. `32-auditor.md` marks "Elsewhere" as holding; this shape does not. It fails on `main` too, so this run did not cause it:

```csharp
First(module?.Value
      = (
          limit));
```

The fix gives this today and on `main`:

```csharp
First(module?.Value = (
    limit));
```

The formatter, and the fix once the context gets the facts, give:

```csharp
First(module?.Value = (limit));
```

The output is decided: RH5111-004 demanded the formatter's layout in place before this change, and the fix already gives it for `module.Value = (⏎limit)`. Leaving the fact out would be a special case against decision 26. It is listed in item 23 of the change doc and belongs in the PR.

## Examples for the tests

RH5308-007 (both examples), RH5111-004 (the last example), FMT-PIPE-024 (the last example). RH5308-007 has no test yet, so `EveryRequirementOfAnEnforcedSpecIsCovered` fails until the test implementer adds one.

## Examples checked

Changed results come from a prototype outside the repository: the context gets `CaptureRootConstruct(contextNode)`, and the RH5308 fix a check of the parents. It is not a proposal for the code.

- RH5308-007, first example: `compile-fixture.sh` compiles; `apply-fix.sh RH5308` reports the four marked operators; the prototype offers only the two outer fixes. `main`'s result is the change doc's.
- RH5308-007, second example: compiles; the four marked operators are reported; the fix result is the example's, and formatting it changes nothing.
- RH5111-004, last example: compiles; four diagnostics; the prototype gives the example's output, and formatting it changes nothing. `main` gives the change doc's *Before*.
- FMT-PIPE-024, last example: compiles; the prototype of the RH5111 fix gives the example's output.
- All under LF and CRLF. Ten further shapes (block lambda, nested `? :`, comment, index, and wrapped links in a header; tuple and argument) went through the prototype: the assignments get the layout the formatter gives them. Outside braces that share their line, only the split of the header into its parts differs, which the fix leaves (SHARED-FIX-006).
- Architecture tests: see *Checks*.

## Output questions

_None._

## Internal choices

- The class of RH5308-007 is decided by syntax alone, so it also holds a conditional that cannot stand on one line and whose fix would be right. Alternative: exclude those, which needs the join's prediction.
- The outer conditional's fix keeps the inner one as its part, so an inner conditional that is wrapped in part stays reported without a fix until the document is formatted. This follows from decision 25 and RH5308-004.
- All eight construct facts are given to a context, although no caller's context can hold some of them (such as the case-label pattern). Alternative: name only the reachable ones, a second list to maintain.

## Follow-up candidates

_None._

## Checks

`scripts/test.sh --project architecture`: 366 of 367 passed; the one failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for RH5308-007, as expected until its test exists.

## Correction after `34-test-implementer.md`

The first example of RH5308-007 marked the `?` of the two conditionals in parentheses; the analyzer reports their `:`, since each `?` starts its line in its column. The marks now stand on the `:`; the code of the example is unchanged. The line above that says the four marked operators were reported was wrong for that example: I had compared the number of diagnostics, not their positions.

Checked again in a clone outside the repository, this time comparing positions: `apply-fix.sh --diagnostics-only` on both examples of RH5308-007 and on the last one of RH5111-004 reports exactly the marked spans. The change doc's copies and the example of FMT-PIPE-024 carry no marks, and the change doc's inputs are the same code, so nothing changes there.

## Repair of the findings of `37-spec-checker.md`

- Finding 1: the first paragraph of RH5111-004 points at "the paragraph after the next one" for the constructs that keep their first token in place.
- Finding 2: "A value that spans several lines keeps its own layout" now excepts the line breaks that the code around the construct has joined.
- Finding 3: item 23 of the change doc shows the result after the change for the RH5308 part. `apply-fix.sh RH5308` on the input, run in a clone at 8cc9a52 outside the repository, gives exactly that text; the inner conditionals stay reported without a fix.

No output changes. `scripts/test.sh --no-build --project architecture`, run after the cleaner's builds: 367 passed.

## Repair of finding 5 of `38-auditor.md`

The last sentence of *Why* in RH5308-007 is deleted: outside a header and a tuple, a line break inside a part can be joined too, as RH5308-004 states. The change doc does not repeat the claim (every mention of RH5308 in it read). Only Markdown changes; nothing was built or tested.
