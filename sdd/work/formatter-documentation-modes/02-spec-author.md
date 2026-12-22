Role: spec author
Commit: c27b989 (the statements were derived from it; this file is committed with the spec edits)
Verdict: spec written

## Changed requirements
All clarified; none added or retired. No change doc: no output changes for `Parse` or `Diagnose` (00-lead.md, Decision 3). The rule in each: the formatter's trees always hold documentation comments, so a clause about `None` goes, and a qualifier "in the modes `Parse` and `Diagnose`" goes with it, because it excluded only `None`.

Named by the issue or the handover:

- FMT-BREAK-012, FMT-BREAK-038, FMT-BREAK-075 — `None` clauses and inline examples removed, qualifiers dropped (also in the `Why:` of FMT-BREAK-038).
- FMT-BREAK-073 — the case "when they are not parsed" removed.
- FMT-BREAK-065 — qualifier dropped in the text and in one example's sentence.
- FMT-STRUCT-019 — `None` clause removed, qualifiers dropped.
- FMT-STRUCT-030 — condition is "has a documentation comment (SHARED-DOC-004), `///` or `/** */`, in its leading trivia"; the `None` sentence, its `Why:`, and the `None` example removed.
- FMT-PIPE-031 — condition is "has no documentation comment (FMT-STRUCT-030)"; the `None` result of the example removed.
- FMT-UNSUP-004, -008, -009, -011 to -018, -020, -021, -022, -024, -025 — "in every documentation mode" removed from the refusal clause (16 places); the comment kinds stay listed. FMT-UNSUP-009's `Why:` lost its qualifier.

Missing from the handover's list, found by searching for "parsed" and "parses" instead of the mode names:

- FMT-PIPE-037 — "whether or not the compiler parses documentation comments" in the normative text, the `Why:` (twice), and one example's sentence.
- FMT-UNSUP-004, `Why:` — "refused whether documentation comments are parsed or not" became the two comments that show it, `/* c */` on the value and `/** c */` on the `;`.

SHARED-DOC-004 was checked for FMT-STRUCT-030 and FMT-PIPE-031: its definition of a declaration's documentation comments does not need the mode, so both rest on it unchanged, and the shared spec is not edited.

## Places kept
- `sdd/specs/formatter/`: none names a mode or an unparsed documentation comment any more (`rg -i 'documentation.?mode|`None`|`Parse`|`Diagnose`|(comments?|documentation) (are|is) (not )?parsed|parses? documentation'` finds nothing). Kept: the general text on parse options (FMT-PIPE requirements on the language version and on parsing a phase's output again), which concerns the version and the symbols; and FMT-DOC-003's `Why:`, which is about a comment that documents nothing, in the modes the callers pass.
- `sdd/specs/shared/` and `sdd/specs/analyzer/`: every clause about `None`, as the issue and the task state.
- The CLI and Playground specs name no documentation mode.

## Examples for the tests
None new. The removed examples need no test; tests that parse with `None` and tag these requirements stay as characterization tests.

## Examples checked
Fixtures outside the repository, run with `scripts/format.sh` twice (the second run changed nothing) and `scripts/compile-fixture.sh` on the formatted files (all compile):

- FMT-STRUCT-030 — the kept example: neither documented field is split.
- FMT-STRUCT-019 — `Large /** largest */,` loses the comma and keeps the comment.
- FMT-BREAK-012, FMT-BREAK-065, FMT-BREAK-038 (enum) — a `/** c */` behind a leading comma goes onto its own line in front of the element, a `/* c */` stays behind the comma.
- FMT-BREAK-073 — `while (a) /** c */ a = false;` puts the comment on its own line in front of the statement, `/* c */` stays behind the header.
- FMT-UNSUP-004 — `int a = 1 /** c */;` and `int a = 1 /* c */;` are both refused.
- FMT-BREAK-075, FMT-PIPE-031, FMT-PIPE-037, and the other FMT-UNSUP requirements — not run; only text about the mode was removed.

`scripts/test.sh --project architecture`: Passed! - Failed: 0, Passed: 331, Skipped: 0, Total: 331.

## Output questions
_None._

## Internal choices
- The qualifiers that name only `Parse` and `Diagnose` are removed too. Alternative: keep them; they are true, but they imply a third mode the formatter has to answer for.
- "in every documentation mode" is removed from FMT-UNSUP. Alternative: keep it as harmless; it is a MUST that covers `None`.
- Some analyzer specs decide what a code fix does in `None`, such as RH7101-006, whose fix splits through the formatter. No known host runs a fix with `None`. They stay, as the issue says. FMT-STRUCT-030 does not contradict RH7101-006, which calls the comment an ordinary comment in that mode.

## Follow-up candidates
_None._
