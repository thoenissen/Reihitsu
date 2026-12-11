Role: spec author
Commit: 2118ce7 (statements derived from this commit's working tree)
Verdict: spec written

Amendment on the maintainer's batch-2 answers "1a 2b" (`00-lead.md`, *Maintainer answers*), the skeptic's findings in `03-skeptic.md`, and the lead's acceptance. Answer 2B supersedes the withdrawn answered-pattern 5(b): for an `else if` that shares its line with its `else`, the lines placed by the depth are laid out from the start of that line. My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

Change doc `sdd/changes/2026-12/else-if-target-under-else.md`: `Status: Accepted`, retitled *A node-level `else if` target is laid out from the start of its line* (file name kept). It now lists eight visible output changes, all RH5403 code-fix results: the five earlier ones, with the one-line `if (x) { } else if` result moved from column 19 to column 8; the skeptic's reaching paths 2 (`h_trailing_else`) and 3 (`v_two_elseif`); and the cuddled `} else if` (`r_cuddle`). *Decisions* records answer 2B, answer 1A of batch 2, the other-side shapes (`else while`, `else /* a⏎ b */ if`), and the fact decision below. *Alternatives considered* gains batch-2 options Q2 A, Q2 C, and Q1 B as rejected by the maintainer.

## Changed requirements

- FMT-PIPE-036 — retitled *The `if` of an `else if` target is laid out from the start of its line* — changed:
  - The normative sentence now lays out the lines placed by the depth from the line-start column (FMT-PIPE-024), not from the `else` keyword's column. It states the two sides: an `else` that starts its line, and code in front of the `else`.
  - The first-condition bullet names `else while (y) { … }`.
  - The second-condition bullet names `else /* a` ⏎ `b */ if (…)`: the comment trails the `else`, so the `if` is laid out from its keyword, as in today's column 21.
  - *Why* is updated.
  - The column-19 example is replaced by two column-8 examples (`} else if`, and `if (x) { } else if` on one line). A trailing-`else` example (path 2) is added.
- FMT-PIPE-017 — changed: its exception sentence now says "relative to the start of the line on which the `else` and the `if` stand".
- FMT-PIPE-023 — changed: the sentence under the `else if (y) // note` example (column 8 is unchanged).
- FMT-PIPE-024 — changed:
  - The *Else column* row is replaced by the *Else-if line* row: whether the root is the `if` of an `else` clause whose `else` stands on the root's first-token line. It applies to `FormatNodeInDocumentAsync`'s target only.
  - The indentation bullet now reads the line-start column for the lines placed by the depth when the fact holds.
  - The "No fact describes the code in front of the root…" paragraph and *Why* are adjusted.
- RH5403-003 — clarified: a prose line for `} else if` and the one-line `if (x) { } else if` (braces in column 8). The normative sentence is unchanged, and `Uses` already lists FMT-PIPE-036.

## Examples for the tests

- FMT-PIPE-036: all examples. The changed results are `a_elseif`, `b_chain`, `h_trailing_else` (new), `r_cuddle` (new), `c_sameline` (now column 8), `f_comment`, and `d_anchor`. The other-side examples are `g_stmt` and `e_ownline`. Two prose other-side cases have no example block: `else while` (braces column 13, under `while`) and `else /* a` ⏎ `b */ if` (braces column 21, under `if`). They are in `/tmp/sa04/in` and `/tmp/sa04/out` as `j_else_while` and `m_mlcomment`.
- Change-doc item 4 (`v_two_elseif`, path 3): a chain test. The skeptic's row 15 asks for a Fix All cell over it.
- FMT-PIPE-023: the `else if (y) // note` example (column 8; unchanged by this amendment).
- RH5403-003: the `else if` example and the new prose cases `} else if` and `if (x) { } else if`.
- These tests still pin today's column 13 and must change: `ReihitsuFormatterDetachedRootTests.ElseIfTargetKeepsTheLineCommentBehindItsCondition` and `…BlockCommentBehindItsCondition`, as in `02-spec-author.md`.
- `scripts/test.sh --project architecture`: 281 passed. The only failure is `EveryRequirementOfAnEnforcedSpecIsCovered` (`FMT-PIPE-036: no test covers it`), which is expected before the test implementer.

## Examples checked

Fixtures are outside the repository, under `/tmp/sa04`. The inputs are in `in/` (12 files). The new outputs are in `out/`. Today's results are in `before/`, patched from the LF diffs of `scripts/apply-fix.sh RH5403 /tmp/sa04/in`. The whole-document results are in `doc/`. The change-doc and spec code blocks were generated from these files (`/tmp/sa04/gen/changedoc.py`), so they match byte for byte.

- `scripts/compile-fixture.sh /tmp/sa04/in` gave 12 compiled. `scripts/compile-fixture.sh /tmp/sa04/out` gave 12 compiled.
- `scripts/apply-fix.sh RH5403 /tmp/sa04/in` gave 24 fixed (LF and CRLF), with 0 invalid-result and 0 line-ending-drift. Every change-doc *before* block is that output.
- Kept outputs `e_ownline`, `g_stmt`, `j_else_while`, and `m_mlcomment`: `out/` is byte-identical to `before/`.
- Changed outputs `a_elseif`, `b_chain`, `c_sameline`, `d_anchor`, `f_comment`, `h_trailing_else`, `r_cuddle`, and `v_two_elseif`: not built yet. The outputs compile, and the lines outside the moved braces, bodies, and trailing `else` match today's result.
- `scripts/format.sh /tmp/sa04/doc` puts the braces in column 8 for `r_cuddle`, `h_trailing_else`, `v_two_elseif`, and `c_sameline`. That is the same column as the new outputs; for `c_sameline`, document formatting also breaks the `if (x) { }` line.
- `scripts/apply-fix.sh --diagnostics-only RH5204` reports nothing on every changed output in `out/`. It reports 2–5 diagnostics on each of them in `before/`. The kept outputs are reported in both, which is the 2A follow-up class.

## Output questions

**1 · Code fix of RH5403 · Statement must not be on a single line — an `else if` chain behind a loop header on one line**

This question does not block the run. The spec is written on A, the literal answer 2B and the rule the lead recorded ("the start column of that line"). It is the one shape I found where 2B's two reasons disagree: "where the `else`'s line starts" and "as whole-document formatting places them". `a++; if (x) { } else if (y) { … }` and `L: if (x) { } else if (y) { … }` agree on column 8 (`/tmp/sa04/edge`, `/tmp/sa04/edoc`).

Input:
```csharp
class C
{
    void M(bool b, bool x, bool y)
    {
        while (b) if (x) { } else if (y) { M(b, y, x); }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool b, bool x, bool y)
    {
        while (b) if (x) { } else if (y)
                                  {
                                      M(b, y, x);
                                  }
    }
}
```

After, A (recommended, as written): the start of the line, column 8.
```csharp
        while (b) if (x) { } else if (y)
        {
            M(b, y, x);
        }
```

After, B: column 12, where whole-document formatting puts the `else if`'s braces today (`scripts/format.sh` on `/tmp/sa04/edoc/w_loop.cs`). That run also breaks the `if (x)` line.
```csharp
        while (b) if (x) { } else if (y)
            {
                M(b, y, x);
            }
```

RH5204 reports both brace lines of A and of today's result, and nothing in B (`scripts/apply-fix.sh --diagnostics-only RH5204 /tmp/sa04/wq`, `w_8`, `w_12`, `w_18`). All three compile.

Why A: it is the rule the maintainer stated, and B would need one more fact: the statement levels between the line's first token and the owning `if`. Whole-document formatting of `while (b) if (…)` is also the subject of the 2A follow-up, which moves those braces under the `if`, so "as whole-document formatting places them" has no settled value for this shape. The shape is rare: a whole `if`/`else if` chain on a loop header's line.

Requirement IDs: FMT-PIPE-036.

## Internal choices

- **The *Else column* fact, re-derived after 2B.** I agree with the skeptic that the column is the existing *Line-start column*, and no column of the `else` is needed. I disagree that no new fact is needed. The phases see a detached root (FMT-PIPE-023), and an `else if` root (`else if (y)`, line start 8) and `a++; if (y)` (line start 8, kept under the `if` by answer 1A) are both a parentless `IfStatementSyntax`. Their leading trivia is empty in both, because the space trails `else` or `;`. Something must tell them apart, so I replaced the column row with a yes/no row, *Else-if line*. It is a document fact about the root's parent, like *Chain continuation*, not a predicted phase decision. Alternative rejected: no fact (the phases cannot decide). Also rejected: passing the line-start value as the first-token column, which breaks `d_anchor`.
- **The `else /* a⏎ b */ if` note.** `02-spec-author.md` claimed that this keeps "offset zero" under FMT-PIPE-017. That was wrong. The comment is trailing trivia of the `else`, outside the detached root, so the `if` is placed at the depth and shifted by its offset: braces in column 21, under `if`. That is today's output, and it agrees with FMT-PIPE-017's existing RH5303 example (`new` behind the last line of a multi-line comment owned by the `=`, laid out from `new`). FMT-PIPE-036's second bullet now states this side. I left FMT-PIPE-017's "offset is zero" sentence alone: it concerns a first token whose own leading trivia holds the comment, and this run does not reach it.
- **`else while` named in the first-condition bullet**, as the skeptic recommended. This is spec text only.
- **Path 2 as a spec example and path 3 in the change doc only.** Path 3 is the chain recursion of the RH5403 fix, an RH5403 shape rather than a new formatter boundary. Alternative: a spec example for it too.
- **Continuation-line reference** in FMT-PIPE-036 changed from FMT-PIPE-024 to FMT-INDENT-034, because the sentence now cites FMT-PIPE-024 for the line-start column.
- **Rule page `documentation/rules/RH5403.md` unchanged:** the normal case is unchanged.

## Follow-up candidates

- **Amend the existing 2A/RH5204 candidate in `00-lead.md`.** Besides `while (b) if`, `L: if`, and `a++; if`, two more shapes are kept by this run under their keyword, and RH5204 reports their braces:
  - `else while (y) { … }`: braces in column 13; `j_else_while.cs(10,14)`, `(12,14)`.
  - `else /* a` ⏎ `b */ if (y) { … }`: braces in column 21; `m_mlcomment.cs(11,22)`, `(13,22)`.

  Both from `scripts/apply-fix.sh --diagnostics-only RH5204 /tmp/sa04/out`. The follow-up that decides RH5204 for "braces under a keyword that does not start its line" covers them too. Source: 04-spec-author.
