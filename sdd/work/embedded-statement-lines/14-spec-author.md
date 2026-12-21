Role: spec author
Commit: 35f7b81
Verdict: spec written

Repair round 1, second spec repair: this round carries decision 18 into the specs and the change doc. My prompt named decision 18 as the change and carried no suspected cause and no hoped-for verdict. The maintainer's chat lines that came with the spawn were background only. I worked from `00-lead.md` (decisions 13, 17, 18), `12-spec-author.md`, `13-test-implementer.md`, the specs, and my own probes on 35f7b81.

## Changed requirements

- **RH3208-003** — changed. The refusal paragraph is restated by its cause, and the Why is rewritten. It has a new negative block (`O`: `/* a */ L:`, `P`: `/* a` ⏎ `b */ L:`, beside `M` and `N`) and a new positive pair (`A: /* x */ B: int F()`, block in column 8). The intro sentence is updated. `RH5403-003` is added to `Uses`.
- **RH5403-003** — changed. It gets a new normative paragraph that withholds the fix for the same class, with a Why addition. It has a new negative block (`/* a */ L: if`, `/* a` ⏎ `b */ L: if`, `L: /* a` ⏎ `b */ if`) and a new positive pair (`A: /* x */ B: if (a) { c++; }`, braces in column 8). The intro names the withheld fix. `SHARED-FIX-007` and `RH3208-003` are added to `Uses`.
- **FMT-PIPE-041** — clarified. The normative layout of the entry point is unchanged. The changes are:
  - The "colon's line" bullet says the RH5403 fix is withheld behind `L: /* a` ⏎ `b */ if`.
  - The "first label" bullet no longer claims that whole-document formatting always gives the label its own line. That holds only behind a token. Behind a comment it does not, so both fixes are withheld there.
  - The context-entry-point sentence states the withheld class, and states that the requirement does not decide the columns for such a context, because no caller passes one.
  - `RH5403-003` is added to `Uses`.
- **Change doc** `sdd/changes/2026-12/embedded-statement-lines.md`, still `Status: Accepted`:
  - The Affected requirements entries for RH3208-003 and RH5403-003 are updated.
  - The sentence in *What* is updated.
  - The decision is renamed *The RH3208 and RH5403 fixes are withheld behind a label with a comment in front of the anchor* and rewritten around the cause, with examples on both sides.
  - The *braces stand under the first label* decision points to that exception.
  - The rejected alternative is reworded, and one more is added: withholding only the broken cells, each fix on its own.
- `documentation/rules/RH3208.md` and `RH5403.md` are unchanged. This is a withheld fix for a rare class, which `general-notes.md` covers.

**The class, as both specs now state it.** The fix is withheld when both of these hold:
- The statement (for RH3208, the local function) is the statement of a labeled statement, directly or through further labeled statements.
- A comment ends on the anchor's line, in front of the anchor, and either the anchor is a label or the comment begins on the line of a label's colon.

The anchor is the first label on the line of the statement's first token (`GetFirstLabelOnLine`, FMT-PIPE-041). When no colon of those labels stands on that line, the anchor is the statement's first token.

The fixes stay offered on the other side of the class:
- a comment behind the anchor (`A: /* x */ B:`, `K: /* k */ if`);
- a comment that ends on a line of its own;
- a comment that begins below a label on a line of its own (`L:` ⏎ `/* a */ if`);
- a statement with no label;
- the `if` of an `else if` (FMT-PIPE-036, whose parent is the `else` clause, not a label).

## Finding: decision 18's cause was too narrow

Decision 18 names "a comment that spans lines". The probe shows that a single-line comment in front of the label breaks the RH5403 fix in the same way:
- For `/* a */ L: if (a) { c++; }`, the RH5403 fix writes the braces in column 16, under `L`.
- `scripts/format.sh` writes column 8 for the same input.
- So this breaks SHARED-FIX-007 too.

The common cause is a comment, not a token, in front of the anchor. Whole-document formatting gives a label its own line only when a token stands in front of it (`case 1:`, `c++;`). Behind a comment it keeps the label in place and lays the statement out from the depth.

Stating the class as "spans lines" would have stated it by the cells found so far. So I stated it by this cause. Withholding a fix for a rare class puts no visible output in question.

## Examples for the tests

- RH3208-003: negative block `M`, `N`, `O`, `P`; positive pairs `A: /* x */ B:` and the existing comment-on-its-own-line pair.
- RH5403-003: negative block `M`, `N`, `O`; positive pair `A: /* x */ B: if`.
- Further cells named in the normative sentences, for single tests if wanted:
  - withheld: RH3208 `L: /* a` ⏎ `b */ /* c */ int F()`;
  - offered: `K: /* k */ if`, `L:` ⏎ `/* a */ if`, `L:` ⏎ `/* a */ int F()`, `L: /* a */ int F()`.

## Examples checked

Probes are in `/tmp/sa14`, run on 35f7b81 with `scripts/apply-fix.sh` (LF and CRLF agreed). The inputs were also run through `scripts/format.sh`.

**RH5403 fix compared with whole-document formatting:**

| Input | Fix | Formatting | Spec says |
|---|---|---|---|
| `/* a` ⏎ `b */ L: if` | col 16 | col 8 | withheld |
| `/* a */ L: if` | col 16 | col 8 | withheld |
| `L: /* a` ⏎ `b */ if` | col 16 | col 8 | withheld |
| `L:` ⏎ `/* a` ⏎ `b */ if` | col 8 | col 8 | offered |
| `L:` ⏎ `/* a */ if` | col 8 | col 8 | offered |
| no label, `/* a` ⏎ `b */ if` | col 8 | col 8 | not on this path |
| `A: /* x */ B: if` | col 8 | col 8 | offered |

**RH3208 fix compared with whole-document formatting:**

| Input | Fix | Formatting | Spec says |
|---|---|---|---|
| `L: /* a` ⏎ `b */ int F()` | col 16 | col 8 | withheld |
| `/* a` ⏎ `b */ L: int F()` | col 8 | col 8 | withheld (accepted over-refusal, decision 18) |
| `/* a */ L: int F()` | col 8 | col 8 | withheld (accepted over-refusal) |
| `L:` ⏎ `/* a` ⏎ `b */ int F()` | col 8 | col 8 | offered |
| `L:` ⏎ `/* a */ int F()` | col 8 | col 8 | offered |
| `A: /* x */ B: int F()` | col 8 | col 8 | offered |

**Spec examples:**
- The new spec examples were extracted to `/tmp/sa14/ex`. `scripts/compile-fixture.sh /tmp/sa14/ex`: 8 of 8 compiled.
- RH3208-003 positive pair (`A: /* x */ B:`): `apply-fix.sh RH3208` gives the example's output. `format.sh` run twice on the output leaves it unchanged, apart from the final newline.
- RH5403-003 positive pair: the same checks, with `apply-fix.sh RH5403`. Matches.
- The negative blocks of RH3208-003 and RH5403-003 are not built yet. On the head every one is still fixed, as the tables show.
- `scripts/test.sh --project architecture`: 331 passed. The first run failed `UsesListsExactlyTheReferencedRequirements` until the three cross-references were added to `Uses`.

## Output questions

_None._ Escalation 10 (whether to declare the shape unsupported) stays with the lead (decisions 13 and 18). After the answer, the change doc may need an alternative line. I did not write one.

## Internal choices

- **One class for both fixes, stated by the cause, including the single-line comment in front of the label.** See the finding above. The alternative is decision 18's literal "spans lines", which leaves `/* a */ L: if (a) { c++; }` broken in RH5403.
- **A comment that begins below a label on its own line is outside the class.** Both fixes write column 8 there correctly, so withholding it would give away safe ground (same reasoning as decision 17). The check costs one more line comparison: the comment's start line against a label colon's line. The alternative is "any comment in front of the anchor", which is simpler and over-refuses `L:` ⏎ `/* a */ if`.
- **The RH3208 over-refusals are accepted.** For `/* a */ L: int F()` and `/* a` ⏎ `b */ L: int F()`, the RH3208 fix lays out from the comment's column and is correct today, but RH5403 is not. Decision 18 asks for one shared cause, and the spec says so. The alternative is to exclude them for RH3208 only, which would split the class by which token holds the comment.
- **FMT-PIPE-041 is left normatively unchanged.** For `/* a */ L: if`, the entry point still lays out from `L`, as written. The spec now says that whole-document formatting does not move such a label, and that both fixes are withheld. The context entry point's columns for a context led by a comment are explicitly not decided: RH3208 gives column 8 there today, which disagrees with "the same columns". No caller reaches that case any more.

## Follow-up candidates

_None._ The test files changed in the worktree belong to the parallel test implementer and are not in my commit.
