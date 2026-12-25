Role: spec author
Commit: ef441b88203b2edf4bc6c862cc9385c9123b9ee7
Verdict: spec written

The change doc is `Status: Accepted`. No output question is open.

## Changed requirements

- FMT-BLANK-026 — In the gap in front of a member, a header element, or a switch section, a directive stays with the code it guards — changed for 7A, 8A, 9A and decisions 1 to 3: *Below a comment* is stated by its cause and leaves no shape open; only active directives count; a conditional group is whole when its `#if` and `#endif` both stand in the gap; the head's rule has no comment clause any more.
- FMT-BLANK-006, -016, -021, -023, -024, -025 and FMT-STRUCT-031 — as in `02-spec-author.md`, not touched again.

Change doc: `sdd/changes/2026-12/pragma-blank-line-placement.md`. No new ID, so the ledger is unchanged. No rule page changes.

## Examples for the tests

FMT-BLANK-026, 32 examples (18 from before, 14 new), and what `02-spec-author.md` lists beside them. The new ones, with the input that starts them:

| Answer | Examples |
|---|---|
| 7A | two directives below a `//` comment, below a documentation comment, with a second comment below, across a region directive; across an `#if` and an `#endif`; behind the using block and the head; in front of a switch section |
| 8A | `disable`, group, `restore` behind the using block; a comment below a directive next to the group, both gaps; other side: `disable` behind that group, and `disable` in front of a group behind the head |
| 9A | `disable` with a documentation comment below it; `restore` with a comment below it; `disable` with an `#if` below it; other side: behind the using block, and nothing below the directive |
| Decision 2 | inactive `restore`/`disable` and two nested inactive groups |
| Decision 3 | an active group that holds only a directive and a comment; an `#endif` whose `#if` stands in front of the head |

8A's second input (`namespace N;`, group, `restore`, `using System;`) is the lower half of the example that was already there with `restore` in front of the group.

## Examples checked

- `scripts/compile-fixture.sh` on every input and output of FMT-BLANK-026 and every input, before, and after of the change doc's formatter sections: 151 of 151 compile.
- `scripts/format.sh --force` on the same inputs and outputs. All 29 "before" blocks of the change doc are today's output. Today's formatter leaves every shown output unchanged, except the 4 spec and 4 change-doc examples in which a `restore` follows an `#endif`: there it still inserts the blank line behind the `#endif`, which 5A and 8A remove.
- A throwaway line-based model of the amended text, outside the repository, applied to today's output gives every shown output and is stable on it. In the same 8 examples it does so once the blank line today's formatter writes behind the `#endif`, which would count as authored, is taken out.
- The code-fix examples of the change doc are unchanged and were not run again.
- Search of the specs and rule pages for a directive behind a using directive or a file-scoped head: no other example holds a shape of 7A, 8A, or 9A.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

### Cases decided by an answer's reason (for the PR; replaces the list in `02-spec-author.md`)

Notation: one gap, top to bottom; `S` a switching and `R` a restoring directive; `c`, `d` a comment on its own line, documentation comments included; `G` a whole conditional group; `code` the member, section, or element behind; `|` a blank line the formatter inserts. Without a gap named, the case is between two members and in front of a switch section.

| # | Input | Output | Follows |
|---|---|---|---|
| 1 | `}` `S` `R` code | `}` \| `S` `R` \| code | 1B |
| 2 | `}` `S` `S` code; `}` `R` `R` code | `}` \| `S` `S` code; `}` `R` `R` \| code | 1B |
| 3 | `}` `#if` `R` code; `}` `#if` `S` code; also behind the using block and the head | `}` \| `#if` `R` \| code; `}` \| `#if` `S` code | 1B |
| 4 | `}` `S` `#region` code; `}` `#endregion` `R` code | the region's own blank lines, and `}` \| `S`; `R` \| code | 1B |
| 5 | `}` `S` `/* n */ void N()`, or `/** d */ void N()` | `}` \| `S` code | 1B |
| 6 | `#pragma checksum`, `#pragma warning enable`, and any other form not in 2A's list | as `S` | 2A |
| 7 | `using System;` or `namespace N;`, then `S` `c` code | \| `S` \| `c` code | 4A, 1B (all four gaps) |
| 8 | `#endif` `S` `c` code | `#endif` \| `S` \| `c` code | 5A, 4A |
| 9 | `c` `#endif` `R` code | `c` `#endif` `R` \| code | 5A |
| 10 | `}` `c` `R` `d` code; `}` `c` `S` `d` code | `}` \| `c` `R` \| `d` code; the same with `S` | 4A, 6A |
| 11 | `}` `c` `S` `S` code; `}` `c` `R` `R` code; `}` `c` `S` `R` code; `}` `c` `S` `R` `S` code | only `}` \| `c` | 7A |
| 12 | `}` `c` `#region` `R` code, also with `S` below `R` | `}` \| `c` and the region's own blank lines; none behind `R` | 6A, 7A |
| 13 | `/* c */` on its own line above `R` | as `// c` | 6A |
| 14 | `}` `c` `S` `#if` `R` code | `}` \| `c` `S` \| `#if` `R` code (as today) | 7A, 4A |
| 15 | `}` `c` `G` `R` code | `}` \| `c` `G` `R` \| code (today: behind the `#endif` instead of behind `R`) | 7A ("up to the next `#endif`"), 5A |
| 16 | `using System;` `G` `S` `namespace N;` | `G` \| `S` `namespace N;` (as today) | 5A |
| 17 | `using System;` `G` `S` `c` `namespace N;` | `G` \| `S` \| `c` `namespace N;` (today: only above `c`) | 4A, 5A; see below |
| 18 | `using System;` `G` `R` `c` `namespace N;` | `G` `R` \| `c` `namespace N;` (as today) | 4A, 5A |
| 19 | `namespace N;` `S` `G` code; the same with `R` | \| `S` \| `G` code (today: only below `S`); `namespace N;` `R` \| `G` code | 4A, 1B; see below |
| 20 | `namespace N;` `c` `S` `G` code | \| `c` `S` \| `G` code (today: only above `c`) | 9A |
| 21 | `namespace N;` `c` `G` `S` `d` code | only directly behind the head (as today) | 8A |
| 22 | `using System;` or `namespace N;`, then an active group holding only `S` `c` | no blank line inside the group (as today behind the head) | 8A |
| 23 | `namespace N;` `#endif` `R` code, the `#if` in front of the head | `#endif` `R` \| code; with `S`, `#endif` \| `S` code | 5A |
| 24 | `using System;` or `namespace N;` with two groups in a row | none between the groups (as today) | 8A |

On 17 and 19: the summary of 8A in `00-lead.md` speaks of a directive "next to" the group and of a comment below it staying with the directive. I read that as the directive on the group's inner side, in front of it behind the using block and below it behind the head, because those are the shapes the question showed, and its reason is that the group stays in one piece with the using block or with the code behind. In 17 and 19 the directive stands on the outer side, so the group stays in one piece either way. The question also called its comment cases "as today", and today both 17 and 19 have a blank line below `S`. 4A and 5A then give one output. Both are shown in the change doc and in an example of FMT-BLANK-026.

### Other choices

- `#error` is specified with `#warning`, although the CLI skips a file with an active `#error`, so no example shows it (as in `02-spec-author.md`).
- One example covers several members where they show one rule; the test implementer may split them.

## Follow-up candidates

_None._
