Role: spec author
Commit: 3faed90
Verdict: spec written

Repair round 1. I worked from `00-lead.md` (decision 15), `13-auditor.md` (finding 1), `04-spec-author.md`, and `07-spec-author.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decision 15.

## Changed requirements

- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — changed.
  - *Another build* now has two causes. The first is new: a conditional directive (`#if`, `#elif`, `#else`, `#endif`) inside the declaration, meaning in the trivia of a token behind the declaration's first token, up to the closing brace, with the closing brace's leading trivia included. The second is the gap with its three cases, unchanged.
  - The bullet states both sides of "inside":
    - A directive in the leading trivia of the first token stands in front of the declaration and does not count.
    - A directive of no conditional group, such as `#pragma` or `#region`, does not count.
    - A branch with or without disabled text counts.
  - The removal list now reads "With no conditional directive inside the declaration, …".
  - The sentence "never stands on the brace's line" was replaced. A kept semicolon on the brace's line, which only the declaration condition keeps, stays on that line.
  - The Why now has the cause, the auditor's `a1` shape as the example, the argument for why a declaration without a directive behind its first token is safe, the refusal by cause with the rare class (`{⏎#if DEBUG⏎…⏎#endif⏎};`), and why the empty-type fixes need no declaration condition of their own.
  - Two new examples: a keep block (`A`, `B`, `C`, `D`, `E`) and a removal block (the `#if` in front of the first token, and `#pragma` inside).
- FMT-STRUCT-018 — An empty body with trivia keeps its braces — new example only. `[System.Obsolete]⏎#if !X⏎[System.Serializable]⏎#endif⏎class E⏎{⏎}⏎;` keeps the semicolon and the braces. The normative text is unchanged: *A kept semicolon* already covers it.
- FMT-INDENT-040 — clarified, with no column change.
  - The sentence "never stands on the brace's line" now says that a kept semicolon on the brace's line begins no line, and the requirement does not place it.
  - The Why now says "the code in front of it" instead of "the declaration".
- `structural-transforms.md` Uses row: added SHARED-EMPTY-004, which the new Why sentence references.
- Change doc `sdd/changes/2026-12/type-semicolon-other-builds.md`. I left `Status: Accepted` as it was; the lead decides whether the amendment needs anything, see *Internal choices*.
  - *What*: the FMT-STRUCT-031 bullet adds the declaration condition.
  - *Why*: the sentence "states that precondition" is corrected. The precondition now includes "reads that brace as the end of this declaration", with the two causes and the refusal by cause. The rare-class sentence adds "or would pair the braces as the analyzed build does".
  - *Visible output changes*:
    - New subsection *A closing brace that another build reads as the end of other code (bug fix)*. It covers the auditor's `a1`, `a2`, `c1`, and `c3` as `A`, `D`, `B`, and `C`, and a nested shape with no disabled text (the `c2` class, rewritten without a lambda).
    - *Rare shapes left as written* gains `A` (`};` kept on the brace's line), `E` (an empty type with a balanced group in its body), and `F` (a group between attribute lists).
    - *Code fixes* gains three cases: RH5412 is withheld for `F`; RH5110 keeps a nested type's kept semicolon; RH5110 and RH5404 keep the formatted declaration's own `};`.
  - *Decisions*: one new entry, "A conditional directive inside the declaration keeps the semicolon" (not a maintainer answer; it cites question 3's reason for not declaring).
  - *Alternatives considered*: three new entries: reading only the gap, computing the other build's brace pairing, and keeping only for disabled text.

Not changed:
- FMT-STRUCT-017 and FMT-STRUCT-018's normative text and Why. They refer to "where FMT-STRUCT-031 keeps the semicolon" without restating the condition.
- RH5110-005, RH5404-004, and SHARED-EMPTY-004/007. They concern the gap, or tie to FMT-STRUCT-018 generically.
- Rule pages. No change for the user in the normal case.

## Examples for the tests

- FMT-STRUCT-031, the new keep example (`A` to `E`). Each of `A` to `D` is one of the auditor's members; the test implementer may split them as the auditor's fixtures `a1`, `a2`, `c1`, `c3`. Also `E` (`};`).
- FMT-STRUCT-031, the new removal example (first-token `#if`, `#pragma`).
- FMT-STRUCT-018, the attribute-list group example (`E`).
- Change doc *Visible output changes*:
  - the nested shape without disabled text (`Outer`/`A`, the `c2` class);
  - the rare `A`/`E`/`F` block;
  - RH5412 withheld on `F`;
  - RH5110 nested (`C<T>`/`A`, `#if DEBUG` in `A`'s body) keeps `    ;`;
  - RH5110 and RH5404 own `};` kept.

## Examples checked

Fixtures are in `/tmp/sa14`, outside the repository. "Both builds" means `scripts/compile-fixture.sh` on the directory and on a copy with `#if X` and `#if !X` swapped and `#if DEBUG` changed to `#if !DEBUG`. "Before" is `scripts/format.sh` on a copy of the input at head 3faed90; I ran a second pass every time, and it changed nothing. The "After" of a kept semicolon is not built yet. It equals the input, or the "Before" with the semicolon line restored, so its unchanged parts match today's output.

- **FMT-STRUCT-031 keep example** (`/tmp/sa14/spec/in/keep.cs`):
  - The input compiles in both builds.
  - "Before" removes the five semicolons and nothing else.
  - The "Before" fails in the `X` build with CS1002 at lines 8, 22, 39, and 51 (`A` to `D`); `/tmp/sa14/spec/bflip`.
  - `E`'s "Before" (`}`) compiles in both builds; it is a rare shape.
- **FMT-STRUCT-031 removal example** (`/tmp/sa14/spec/in/remove.cs`):
  - The input compiles in both builds.
  - The `scripts/format.sh` output equals the example's output exactly. This side is already built and unchanged.
- **FMT-STRUCT-018 example** (`/tmp/sa14/spec/in/empty.cs`):
  - It compiles in both builds.
  - "Before" is `…#endif⏎class E;`. The "After" is the input.
- **Change doc bug-fix block** (`/tmp/sa14/doc/in/bug.cs`, the keep example without `E`): same results as above. "Before" as shown; the `X` build gets four CS1002 errors.
- **Change doc nested block** (`/tmp/sa14/doc/in/nested.cs`):
  - It compiles in both builds.
  - "Before" removes `    ;` and moves the initializer's braces to column 15, as on `main` (the auditor's pre-existing hint).
  - The "Before" fails in the `X` build with CS1002 at (12,6).
  - The "After" is the "Before" with `    ;` restored, in the column of `A`'s brace (FMT-INDENT-040).
- **Change doc rare block** (`/tmp/sa14/doc/in/rare.cs`):
  - Input and "Before" compile in both builds.
  - "Before" is exactly as shown: `A` loses `;`, `E` loses `⏎;`, `F` becomes `class F;`.
- **RH5412 on `F`**: `scripts/apply-fix.sh RH5412 /tmp/sa14/fix5412` gives `…#endif⏎class F;` (shown as `class E;` in the fixture) under LF and CRLF. That is the change doc's "Before".
- **RH5110 nested**:
  - `scripts/apply-fix.sh RH5110 /tmp/sa14/fix5110` gives the change doc's "Before" (`    ;` removed) under LF and CRLF.
  - The input compiles in both builds (`/tmp/sa14/fix5110f`).
- **RH5110 own `};`**: `scripts/apply-fix.sh RH5110 /tmp/sa14/fix5110b` gives `class C<T>⏎    where T : class⏎{⏎#if DEBUG⏎    T _x;⏎#endif⏎}`. The input compiles.
- **RH5404 own `};`**:
  - `scripts/apply-fix.sh RH5404 /tmp/sa14/fix5404` on `class C { int _y;⏎#if DEBUG⏎    int _x;⏎#endif⏎};` gives the "Before" in the doc. The input compiles.
  - Without `int _y;`, RH5404 reports nothing, so that member was added.
- **Architecture tests**: `scripts/test.sh --project architecture` first failed on the Uses row (SHARED-EMPTY-004 missing). After I added it: Passed 295, Failed 0.

An earlier attempt placed a `#if` group behind a modifier (`[A]⏎#if !X⏎public⏎#endif⏎class …`). The CLI refuses that shape as unsupported ("a comment or directive behind a modifier"), so I replaced it with a group between attribute lists, and the spec does not name a modifier as a place.

## Output questions

_None._ Every output that changes is one of two kinds:
- an output on the keep side restores a build that FMT-PIPE-003 requires (bug fix);
- an output that leaves a rare construct as written, or a withheld RH5412 fix, falls under decision 15.

The `};` that stays on the brace's line is the input as written; no layout rule changes.

## Internal choices

- **Status.** I left the change doc's `Status: Accepted` as it was. Decision 15 says nothing visible is in question, so the amendment adds no question. The alternative was setting it back to `Draft`; the lead owns that.
- **Wording of "inside the declaration".** I stated it as "in the trivia of a token behind its first token, up to the closing brace, the closing brace's leading trivia included", following decision 15. I added that a directive belonging to no conditional group does not count. The alternative was "within the declaration's span", which would also take in the gap, where the existing three gap cases must keep deciding: for example, `}⏎#if X⏎#endif⏎;` is still removed.
- **Empty-type fixes.** I recorded their consequence through SHARED-EMPTY-004 in FMT-STRUCT-031's Why and the change doc. I did not add a declaration condition to SHARED-EMPTY-007. An empty type's body or brace directives already keep its braces through FMT-STRUCT-018's first sentence, so only header groups reach the fixes newly, and those go through the kept semicolon. The alternative was a parallel SHARED-EMPTY clause, which would restate the rule.
- **FMT-INDENT-040.** I touched only the sentence that repeated the old condition, and the Why's "declaration".

## Follow-up candidates

_None_ new.
- The initializer-brace column in the nested example (column 15 when a conditional group starts inside the initializer) exists on `main` and is outside the run. The auditor already noted it as a hint, so I do not file it again.
- The RH5404-003 wording candidate and the RH6003 candidate in `00-lead.md` stand.
