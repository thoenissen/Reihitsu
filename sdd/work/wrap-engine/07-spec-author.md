Role: spec author
Commit: the commit that adds this file (parent 522f145)
Verdict: spec written

Small amendment for decisions 11(c) and 12. Nothing else in the specs or the change doc changed.

## Changed requirements
- FMT-BREAK-079 — changed example only; the same in section 1 of `sdd/changes/2026-12/wrap-by-width.md`. `Join` takes a further argument, `names.Count`, so the line of `.Select(…)` still has 86 characters behind the chain's break. The sentence in the spec names the 86.
- FMT-BREAK-077 — clarified (decision 12). *A line that another break moves*: a line waits while a line in front of it that is over the maximum still has a break to make that can move it, also when that line breaks at another break point first. A line in front that is within the maximum, or whose break points are all held back, keeps no line waiting. New third example, one more sentence in `Why:`, and the reason the wrap ends.

FMT-PIPE-042 is unchanged; its statement on why the repetition ends holds:
- A line waits only for lines in front of it, so the first line over the maximum with a break to make never waits, and every repetition breaks at least one line.
- An `orderby` clause gives its line breaks back only because of a break in front of it. FMT-BREAK-077 said "for good" for every break, which was not true of these clauses; it now states this.

## Examples for the tests
- **FMT-BREAK-079, update:** `WrapByWidthTests.SpecExampleTheOutermostBreakPointBreaksFirst`, input and expected text. `Join` gets `int count` and the argument `names.Count`, on a line of its own in the output.
- **FMT-BREAK-077, third example, pin:** two lists side by side on the first line, and a second line that only the later break moves.
- **FMT-BREAK-077, the other side of the condition, pin:** the second line breaks because the line in front breaks nowhere. In the first statement that line is over the maximum with its calls held back by `+`, in the second it is within the maximum. Input at 80:

  ```csharp
  class C
  {
      void M(dynamic registry, string section, int revision)
      {
          registry.Add(Read(section, revision) + Read(section, revision) + Read(section, 1),
                       Read("a section with a name as long as this one is", revision));
          registry.Add(Read(section, revision),
                       Read("a section with a name as long as this one is", revision));
      }

      string Read(string section, int index)
      {
          return section;
      }
  }
  ```

  Output: in both statements the second line becomes

  ```csharp
                       Read("a section with a name as long as this one is",
                            revision));
  ```

- **Decision 11(a) and (b)** need no spec change; the test implementer follows `00-lead.md`.

## Examples checked
All with the maximum 80, in a directory outside the repository.

- Every example of FMT-BREAK-077 to FMT-BREAK-088 and FMT-PIPE-042, and every input and `After:` block of sections 1 to 15 of the change doc: 39 pairs after the amendment. `scripts/format.sh --max-line-length 80` twice: every output equals the stated one, the second run changes 0 files. `scripts/compile-fixture.sh` on the inputs and on the outputs: 39 compiled, 0 with errors, each.
- Before the amendment, only FMT-BREAK-079 and its copy differed. Every line length the texts of the other examples name is right, and no other example claims a line to be too long that is not.
- The new example of FMT-BREAK-077 tells the rule apart: in a copy of the formatter whose lines wait only for the breaks of the same repetition, `Read(section, 1)` breaks as well.
- The `var v3` statement of `06-implementer.md` at 150: that copy changes the file again in the second run, the formatter in the repository does not. This confirms the reference to FMT-PIPE-004 in the `Why:`.
- The pinned input above: compiled and formatted with the output shown.
- `scripts/test.sh --project architecture`: 331 of 331 pass.

Not run: the "Before" block of section 7, which states the output of `main`, and sections 16 and 17 of the change doc, which hold no example of these requirements.

## Output questions
_None._

## Internal choices
- The change doc does not repeat the waiting rule. Section 15 already states its visible effect ("A line that is too long only until the line above it is wrapped keeps its own lists on one line"). Alternative: a second example there.
- `MovedLines` may let a line wait that does not move. The spec does not mention it, because such a line is then measured in the same columns and breaks the same way.

## Follow-up candidates
_None._
