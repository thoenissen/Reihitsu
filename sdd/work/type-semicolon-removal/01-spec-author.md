Role: spec author
Commit: 6b84e6f
Verdict: spec written

The prompt asked for a draft built on the issue comment's proposal. That proposal is agent text (it carries the footer), so I treated it as one: every visible output change it causes is listed in the change doc for the maintainer to confirm. The prompt held no suspected cause or intended code fix. The sibling-scope question (Q1 below) is a shape question. I did not hand it over alone: the proposal as a whole still needs the maintainer's confirmation in the same batch, and dropping the siblings removes only one clause from FMT-STRUCT-031 and one example, so a redraft would be small.

Files:
- `sdd/changes/2026-12/type-semicolon-removal.md` (new, `Status: Draft`)
- `sdd/specs/formatter/structural-transforms.md`: intro sentence, `Uses` (+FMT-BLANK-011, +FMT-INDENT-039), FMT-STRUCT-018's last sentence, and the new FMT-STRUCT-031 and FMT-STRUCT-032
- `sdd/specs/formatter/indentation.md`: `Uses` (+FMT-STRUCT-032), one clause in FMT-INDENT-034, and the new FMT-INDENT-039
- `sdd/specs/requirement-ids.txt`: FMT-INDENT-039, FMT-STRUCT-031, FMT-STRUCT-032

## Changed requirements

- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — added
- FMT-STRUCT-032 — Trivia between the closing brace and the semicolon keeps the semicolon — added
- FMT-INDENT-039 — A semicolon kept behind a declaration's closing brace takes the brace's column — added
- FMT-STRUCT-018 — An empty body with trivia keeps its braces — changed. "The semicolon then stays behind the closing brace" now reads: the semicolon stays only when FMT-STRUCT-032 keeps it, otherwise FMT-STRUCT-031 removes it. Example: `class Inside { // reserved };` loses its `;`.
- FMT-INDENT-034 — clarified only. Its list of lines it places now leaves out the `;` behind a declaration's closing brace, which FMT-INDENT-039 places. The requirement already applied only where no other requirement places a line.

`scripts/test.sh --project architecture`: 281 of 282 pass. The one failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, which names exactly FMT-INDENT-039, FMT-STRUCT-031 and FMT-STRUCT-032 (no tests yet). Spec structure, `Uses`, ledger and code owners all pass.

Not done, so the code-owner check stays green: the new transform type does not exist yet. Whoever adds it also adds it to the `Code owners` of `formatter/structural-transforms.md` and to that row of `sdd/specs/README.md`.

## Examples for the tests

- FMT-STRUCT-031: all four examples. Each removal under LF and CRLF, with a second pass for idempotency. The C# 11 empty-class sentence. The code-fix results in the change doc: RH5110 on a type with an own-line `;` and with `};`, and RH5404 on `class H { class I { int _x; }; }`.
- FMT-STRUCT-032: the four-class example. `class D` stays unchanged.
- FMT-INDENT-039: the nested namespace example.
- FMT-STRUCT-018: the changed sentence (an empty type with a comment in its body, followed by `};`). This is covered by FMT-STRUCT-031's third example.

## Examples checked

Fixtures are in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/ex` and `.../ex2` (`in.cs` / `out.cs` per example).

- `scripts/compile-fixture.sh` on every example input and output, spec and change doc: 18 fixtures, all compile. This includes the extension block and the namespace followed by `;`.
- FMT-STRUCT-031, all four examples, and the change doc's combined namespace/enum/struct/extension example:
  - `scripts/format.sh` on today's code reproduces each "Before" exactly.
  - Formatting the expected outputs twice changes nothing, so every unchanged part matches today's output.
  - Today's output differs from the expected output only by the removed `;` lines and by `};` versus `}`.
- FMT-STRUCT-032 and FMT-INDENT-039:
  - Today's output equals the expected output except that the `;` and `// c` are indented one level deeper. The blank line above `// c` is already there today.
  - Formatting the expected output today re-indents only those lines.
- Change doc, C# 11: `scripts/format.sh --lang-version 11` leaves `class C⏎{⏎};` unchanged today.
- Change doc, empty class with a trailing comment: `class C⏎{⏎} // c⏎;` gives `} // c⏎    ;` today.
- Change doc, the FMT-STRUCT-017 precedent: `class C⏎{⏎}⏎⏎;⏎class D` gives `class C;⏎class D` today, and the blank line goes with the semicolon.
- Code fixes, `scripts/apply-fix.sh`:
  - RH5110 on `class C<T> where T : class⏎{…}⏎;` writes `}⏎    ;` today, and on `{ T _x; };` it writes `};`.
  - RH5404 on `class H { class I { int _x; }; }` writes the nested `};` today.
  - RH5505, RH5506 and RH5509 leave the type's `;` as written today, so their results do not change.
  - The "After" outputs of RH5110 and RH5404 compile, and are stable under `scripts/format.sh` apart from the final newline the CLI strips.

## Output questions

All of these are in addition to the change doc's visible-output list, which the lead asks in full.

**Q1 — Which declarations: extension blocks and block-scoped namespaces too (shape)**
- Input:
  ```csharp
  namespace N
  {
      static class X
      {
          extension(int i)
          {
              public int P => i;
          };
      }
  }
  ;
  ```
- Today the extension block's `};` stays, and the namespace's `;` is indented to `    ;`.
- Requirement: FMT-STRUCT-031.
- Reading A (drafted): both semicolons are removed. The output ends in `}` / `}` with no `;`.
- Reading B: only types and enums. The output keeps `        };` for the extension block and `    ;` for the namespace, as today.
- Recommendation: A. It is the same token behind the same kind of brace, with the same indented own-line layout the issue reports. Extension blocks are `TypeDeclarationSyntax` in Roslyn. An enum is a type, so it is included either way.

**Q2 — The issue comment's example shows a blank line that the draft does not write**
- Input:
  ```csharp
  class G
  {
      int _x;
  }
  ;
  class H
  {
      int _y;
  };
  ```
- Requirements: FMT-STRUCT-031, FMT-STRUCT-026.
- Reading A (drafted): no blank line is inserted:
  ```csharp
  class G
  {
      int _x;
  }
  class H
  {
      int _y;
  }
  ```
  Today the formatter does not insert a blank line between two type declarations (`}⏎class H` stays as written). FMT-STRUCT-017 inserts none when it drops such a semicolon either (`class C;⏎class D`).
- Reading B (the comment's example): a blank line between `}` and `class H`.
- Recommendation: A. A blank line between types is not decided by this change.

**Q3 — Blank lines between the brace and an own-line semicolon go with it**
- Input: `class A⏎{⏎    int _x;⏎}⏎⏎;⏎class B…`
- Requirement: FMT-STRUCT-031.
- Reading A (drafted): `}⏎class B`. The blank line goes with the semicolon, as FMT-STRUCT-017 does today. A blank line behind the semicolon's line stays.
- Reading B: `}⏎⏎class B`. The blank line in front of the semicolon is kept.
- Recommendation: A, for consistency with FMT-STRUCT-017's existing output.

**Q4 — A comment that only trails the brace keeps the semicolon**
- Input:
  ```csharp
  class B
  {
      int _x;
  } // c
  ;
  ```
  and `} /* note */;`
- Requirements: FMT-STRUCT-032, FMT-INDENT-039.
- Reading A (drafted, the comment's proposal): the `;` is kept. Results: `} // c⏎;` with `;` in the brace's column, and `} /* note */;` unchanged.
- Reading B: the `;` is removed. Results: `} // c` and `} /* note */`. The comment stays where it was written.
- Recommendation: A, with one guard matching FMT-STRUCT-018's check of the same gap. B is also safe, so this is a genuine choice.

## Internal choices

- **Three requirements.** I wrote removal (FMT-STRUCT-031), the guard (FMT-STRUCT-032) and the column (FMT-INDENT-039) as separate requirements, because they rest on different reasons. The alternative was one transform requirement plus a change to FMT-INDENT-034's continuation definition. That would leave the column without a `Why:` of its own.
- **The column is the brace's column, not "not a continuation line".** FMT-INDENT-034 already applies only where no other requirement places a line. I added only a pointer clause to it, not a new exception.
- **The token is named by syntax.** It is "the semicolon token that follows the closing brace" of a type, enum, extension block or block-scoped namespace. A comment behind it moves by replacing the brace's trailing trivia with the semicolon's. The alternative was to list the comment shapes.
- **The change doc is filed under `2026-12`,** the month the change is expected to merge.
- **No rule page changes.** No rule reports the semicolon. RH5404-003 and RH5110's fix requirement already say "as the formatter formats it", so neither spec changes.

## Follow-up candidates

_None._ The RH5404 analyzer skips `class C { int _x; };`, but that is already thoenissen/Reihitsu#1959 (open, `agent-filed`). Note for the lead: the expected fix output in #1959 (`};` on the last line) becomes `}` once this change lands, so whichever run takes #1959 should use this change's output.
