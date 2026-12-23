Role: spec author
Commit: 8218337
Verdict: change doc written

Answer 14 A and decision 18 are written. No output question is open. No intended fix was named. Everything stands here once for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230.

## Changed requirements

- FMT-BREAK-101 — An operator in an index or an array size is not broken because of its length — changed: title, the size of an array (`new int[…]`, `stackalloc int[…]`, a fixed-size buffer), and a bullet for decision 18
- FMT-BREAK-083, FMT-BREAK-089, FMT-BREAK-091, FMT-BREAK-092 — changed: each reference to FMT-BREAK-101 names an array size as well

FMT-BREAK-077 names FMT-BREAK-101 by its ID alone and stays true, unchanged. No ID was added, so the ledger is unchanged.

Change doc: *What*, new item 28, the decision on an index (decision 18), a new decision for answer 14, the decision on a number on the right, and two rejected alternatives. CLI README: the sentence on an index. No rule page changes.

## Examples for the tests

- FMT-BREAK-101, the third example (sizes, several dimensions, `stackalloc`, a call in a size, an operator in a call's argument in a size, and the `? :` of decision 18) and the fourth (a fixed-size buffer). Item 28 holds the third one.

## Examples checked

- The outputs come from a worktree outside the repository at 8218337 with the implementer's uncommitted `WidthConstruct.cs` and `WidthConstructSurroundings.cs` copied in: `scripts/format.sh --max-line-length 80` gives the shown outputs, and a second run changes nothing. The committed implementation has to be checked again by the tests.
- *Before* of item 28: `scripts/format.sh --max-line-length 80` of `origin/main` (1787428) leaves the input unchanged.
- FMT-BREAK-101, third example, and item 28: input and output compile (`scripts/compile-fixture.sh`: 2 compiled). The blocks in both documents are identical to the checked files.
- FMT-BREAK-101, fourth example: `compile-fixture.sh` reports CS9401, since it compiles without `/unsafe`; a project of its own with `AllowUnsafeBlocks` builds it without an error. A test that compiles it needs that option.
- `scripts/test.sh --project architecture` in the worktree with the changed documents: 367 passed. One wording edit in the change doc (the last sentence of the decision on answer 14) followed that run.

## Output questions

_None._

## Internal choices

- Decision 18 is a bullet of FMT-BREAK-101, by its cause: any construct that breaks inside a `? :` directly in an index or a size, not only a call. Alternative: a sentence in FMT-BREAK-091.
- The comma between two sizes is stated as no break point, since FMT-BREAK-077 names no list of sizes; no output follows from it that the code does not give today.
- The fixed-size buffer is in item 28 as text only, because its lines do not change and `unsafe` code does not compile in the fixture project. Its example is in the spec.

## Follow-up candidates

_None._
