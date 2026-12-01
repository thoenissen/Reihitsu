Role: spec author
Commit: 1d0deee
Verdict: spec written

The issue's goals are proposals (`agent-filed`). The issue asks for a change doc and option A, and the issue comment proposes pinning the behavior. I ignored both and worked from the spec and the formatter's real output. On 1d0deee, `scripts/format.sh` gives option A for every input of the issue, so no behavior changes and no change doc is written (`sdd/README.md`, *When a change doc is required*: this is a clarification). FMT-BREAK-011 (the `[` joins `this`) and FMT-BREAK-024 (an auto accessor list goes on the declaration's line) already imply option A when read together. Two points were not written down:

- whether the accessors of an interface member or an abstract member, which are not auto accessors in C#'s own terms, count as "auto accessors";
- whether the list is judged on the declaration as written or as the phase joins it.

The clarification states both.

## Changed requirements

FMT-BREAK-024 — Simple auto-property accessor lists are on one line — clarified (`sdd/specs/formatter/line-breaks.md`). The changes:

- A new paragraph after the normative sentence says two things:
  - An accessor without a body or an expression body counts as an auto accessor wherever it is declared, including interface members and abstract members.
  - The declaration is judged on the lines the phase gives it. A line break that the phase joins inside the declaration, in front of an indexer's opening bracket or in front of its closing bracket (FMT-BREAK-011), does not keep the accessor list off the declaration's line. This holds whether the list was written on one line or over several lines.
- Two sentences added to `Why:`.
- Two new examples (an interface and an abstract class).

There is no new ID, no `Uses` change, and no change to the rule page. RH5408's page and spec describe what is reported, and that does not change.

## Examples for the tests

FMT-BREAK-024. The two new examples:

- The interface example has three indexers:
  - `int this⏎[int a] { get; }`
  - `int this⏎[string a]⏎{⏎get;⏎}`
  - `int this[long a⏎] { get; }`
- The abstract-class example is `public abstract int this⏎[int a] { get; set; }`.

Each one becomes a regression test with the idempotency check. The issue's own input is the first indexer.

These cases already exist: `AutoAccessorListLayoutTests.MultiLineAutoIndexerCollapses` covers an interface indexer that is not wrapped, and `IndexerParameterListLayoutTests` covers the bracket join without an accessor list. Neither covers the wrapped declaration together with an auto accessor list.

## Examples checked

- **FMT-BREAK-024, interface example:**
  - Input and output written as fixtures.
  - `scripts/format.sh` run on a copy of the input: the result equals the example output. A second run changes nothing (0 of 2 files).
  - `scripts/compile-fixture.sh` compiles both input and output.
- **FMT-BREAK-024, abstract-class example:** the same commands with the same results. It matches and compiles.

`scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Option A is today's output, and the clarified FMT-BREAK-024 together with FMT-BREAK-011 requires it.

## Internal choices

- **Clarify FMT-BREAK-024 instead of adding a new requirement.**
  - Why: the behavior belongs to FMT-BREAK-024's own construct. A new ID would split one rule across two owners.
  - Alternative: a new FMT-BREAK requirement for wrapped indexer declarations.
- **No change doc.**
  - Why: nothing changes in the formatter's output, a diagnostic, or a code fix's result.
  - This departs from the issue's proposal, which asked for one. The lead's decision 2 already records this.
- **Leave the other side of the new qualifier unspecified.** FC-002 asks for an example on each side of "judged on the lines the phase gives it". The other side is a declaration that stays over several lines after the phase's joins. I gave it no example, because its output is an open question (see the follow-up candidate below) and may not go into the spec. The requirement only says that a joined wrap does not keep the list off the line. It says nothing about the reverse.

## Follow-up candidates

1. **Formatter: an auto accessor list behind a declaration that stays over several lines.** This is outside the run's issue, which only covers a wrap that the phase joins.

   Input (via the CLI or whole-document formatting):

   ```csharp
   interface I
   {
       int this[int a,
                int b] { get; }

       int
           P { get; }
   }
   ```

   Real output on 1d0deee: the accessor list is spread over several lines in both members, even though it was written on the declaration's last line.

   ```csharp
   interface I
   {
       int this[int a,
                int b]
       {
           get;
       }

       int
           P
       {
           get;
       }
   }
   ```

   Why it looks wrong: FMT-BREAK-024 asks for the list to be "on one line together with the declaration", which cannot happen when the declaration spans lines. FMT-BREAK-025 does not cover this case either, since it only covers accessor bodies, comments, and directives. So no requirement decides the output.
   - The wrapped parameter list is already pinned by the untagged test `AutoAccessorListLayoutTests.AutoIndexerWithMultiLineParameterListIsLaidOut`.
   - The wrap between `int` and `P` is kept, and no requirement joins it.
   - RH5408-002 does not report either shape.

   Requirements touched: FMT-BREAK-024, FMT-BREAK-025, RH5408-002.

   Reading A (today), lay the list out over several lines:

   ```csharp
   int this[int a,
            int b]
   {
       get;
   }
   ```

   Reading B, keep the list on the line the declaration ends on:

   ```csharp
   int this[int a,
            int b] { get; }
   ```

   Recommendation: B for the indexer. It keeps the one-line accessor list that FMT-BREAK-024 aims for, and the wrapped parameter list keeps its own layout. Separately, the wrap between a property's type and its name should be joined, which is a question of its own. Both are for the maintainer to decide.
