Role: spec author
Commit: 0276630f00708c21fa429f83b7bccfd10ae400b1
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The work follows `00-lead.md` (*Maintainer answers*, *State*: the confirmed rule of one space on each side of a comment in the label gap), `02-spec-author.md`, and `03-skeptic.md`.

## thoenissen/Reihitsu#1559

### Changed requirements

- FMT-SPACE-042 — One space behind a label's colon in front of the statement on its line — changed:
  - The comment bullet now carries the confirmed rule, stated by its cause. When comments stand in the gap on one line, carried by the colon (FMT-SPACE-013) or by the statement's first token (`/** */`, FMT-SPACE-014), every run of whitespace in the gap becomes exactly one space, and a space is inserted where none was written. This covers the run in front of the first comment, the run between two comments, and the run behind the last comment.
  - The other side of the condition is a gap that holds a line break, which is kept as written (FMT-SPACE-001). That covers a `//` comment (`H:// c⏎M(x);`, `H: // c⏎M(x);`) and a comment another phase moves onto its own line. A line break inside a multi-line `/* */` comment does not count as a line break of the gap.
  - The statement bullet gained the skeptic's switch-braces fact. `case N: ;` stays on the label's line only while the section has no block. Once one section of the switch is multi-line, every section is braced (FMT-SWITCH-001), and no one-line gap is left behind the colon.
  - The Why gained the maintainer's choice for the comment.
  - The example was rewritten. It adds `case 3:/* c */;`, `default:  /* c */  /* d */;` (two comments), `F: /* c */ M(x);` (already right, kept), and `E:// c⏎M(x);` (kept). `G:/* c */M(x);` now gives `G: /* c */ M(x);`. `D:C:;` replaces `F:E:;`.
- FMT-SPACE-013 — clarified: names the label gap as the exception to "whitespace in front of the comment is only collapsed".
- FMT-SPACE-014 — clarified: names the label gap as the exception to "whitespace in front of that comment is not changed".
- `formatter/horizontal-spacing.md` header `Uses`: FMT-SWITCH-001 added.
- RH6003-005 — clarified (Why only): with a comment in the gap, the formatter writes one space on each side of it, so there is also one space between the comment and the `;`. The clause "also when a comment stands between the colon and the semicolon" still holds and is unchanged. Its example `default: /* c */ ;` is the new formatter output.
- Change doc `sdd/changes/2026-12/label-colon-spacing.md`:
  - `Status: Accepted`.
  - FMT-SPACE-013 and FMT-SPACE-014 added to the affected requirements.
  - A `What` bullet for the comment rule.
  - The formatter example (input, before, after) replaced by the new FMT-SPACE-042 example.
  - A `Decisions` section, *One space on each side of a comment in the gap*, with the maintainer's confirmed inputs.
  - Two rejected alternatives: space only behind the comment, and space only in front of it.
- Rule pages: none. `documentation/rules/RH6003.md` states the normal case, and the label case is an exception.

### Examples for the tests

- FMT-SPACE-042: the rewritten example. Each inline pair of the comment bullet is also a seed: `case 1:/* c */; break;`, `case 2:/** d */; break;`, `G:/* c */M(x);`, `F:  /* c */  M(x);`, `D: /* c */ M(x);` kept, `H:// c⏎M(x);` and `H: // c⏎M(x);` kept. So is the switch-braces boundary of the statement bullet: a switch with a multi-line section braces `case 2:; break;`, so a test fixture for `case N: ;` keeps every section single-line.
- RH6003-005: unchanged examples.
- The other seeds and stale tests listed in `02-spec-author.md` and `03-skeptic.md` still hold. Row 15 of the skeptic's table (comment in the gap) is now decided by the comment bullet above.

### Examples checked

- FMT-SPACE-042: input `/tmp/fx4/in/A.cs` and expected output `/tmp/fx4/out/A.cs` both compile (`scripts/compile-fixture.sh`).
  - `scripts/format.sh` on a copy of the input gives `/tmp/fx4/today/A.cs`, which the change doc shows as "Before".
  - `scripts/format.sh` on a copy of the expected output differs from it only in six label/`;` gaps, which FMT-SPACE-042 changes: `case 1: ;`, `n > 9: ;`, `case 3: /* c */ ;`, `default: /* c */ /* d */ ;`, `L: ;`, `D: C: ;`. It also drops the final newline, which is cleanup's and the same for any file. So every other line, `G: /* c */ M(x);`, `F: /* c */ M(x);`, and `E:// c⏎M(x);` included, is already stable today.
  - RH6001 through RH6024 (`apply-fix.sh --diagnostics-only`, LF and CRLF) report nothing on the expected output except RH6003. RH6003 reports exactly those six `;` gaps, which RH6003-005 removes.
- Change doc: the same three files, plus the unchanged RH6003 and RH5417 examples, which `02-spec-author.md` already checked.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names FMT-SPACE-042 and RH6003-005 as uncovered, which is expected until the test implementer tags their tests. The `Uses` row passes.

### Output questions

_None open._ One case follows from the wording of the confirmed rule, and the lead may record it next to the answer: **two comments in the gap**. The maintainer's rule is "exactly one space on each side of a comment". Applied to each comment, it gives one space between two comments: `default:  /* c */  /* d */;` gives `default: /* c */ /* d */ ;`, and `G:/* a *//* b */M(x);` gives `G: /* a */ /* b */ M(x);`. The spec states the rule as "every run of whitespace in the gap is one space". Reading FMT-SPACE-013 alone would only collapse the run between the comments. That contradicts the confirmed rule, which names no exception, so it was not written.

### Internal choices

- The confirmed rule is written as one condition of FMT-SPACE-042: every whitespace run in a one-line label gap becomes one space. FMT-SPACE-013 and FMT-SPACE-014 each get a one-sentence pointer to it. The alternative was a new requirement for comments in the label gap, which would split one gap's decision over two IDs.
- The skeptic's switch-braces fact went into FMT-SPACE-042's statement bullet as a boundary. The alternative was leaving it to the test implementer's notes, but it decides where the rule can be reached at all.
- I did not name the phase that moves a `/** */` behind a goto label onto its own line (`J:/** e */;`). FMT-DOC-001 states that it does not decide statement positions, and I did not trace the owner. The bullet states the cause instead: a gap that holds a line break is kept (FMT-SPACE-001). The skeptic's register candidate stays as filed.

### Follow-up candidates

_None new._ The `00-lead.md` register entries stand.

## thoenissen/Reihitsu#1550

### Changed requirements

- FMT-SPACE-024 — clarified (wording only), on the skeptic's internal choice. The declaration list of the `ref` type bullet now reads "such as …", and names interface members and explicit interface implementations as included, so it does not read as complete. No output changes.
- Change doc `sdd/changes/2026-12/ref-type-tuple-spacing.md`: `Status: Accepted`. No other change.

### Examples for the tests

Unchanged from `01-spec-author.md`. Add the skeptic's extra stale tests (`03-skeptic.md`, rows 3–5: `ModifierTupleTypeSpacingTests.cs` 221 and 226, `DeclarationKeywordJoinTests.cs` 332 and 374) and the uncovered rows 6–9 and 12.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- Files changed: `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/analyzer/RH6003.md`, `sdd/changes/2026-12/label-colon-spacing.md`, `sdd/changes/2026-12/ref-type-tuple-spacing.md`, and this handover.
- Fixtures are under `/tmp/fx4/`, outside the repository.
