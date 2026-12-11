Role: spec author
Commit: 1bd972ff4b1af944e623b952c21044224f53931e
Verdict: change doc written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside. Shape B of the issue (stacked `using` statements) is not specified, as the prompt asked; the change doc lists it under *Alternatives considered*.

## Change doc: required

The lead framed this run as a clarification. By `sdd/README.md`, *When a change doc is required*, it is not one. A clarification writes down behavior that already exists. FMT-BREAK-064 adds behavior that does not exist today: the formatter keeps every one of these gaps as written. For the extern alias cells (g01, g03), no requirement decided anything before.

The maintainer's answer to the shape question (`00-lead.md`, *Maintainer answers* 1) is a visible output change. Under *Open questions*, "A different intended behavior needs a change doc, whose `Decisions` section records the answer". So I wrote `sdd/changes/2026-12/header-element-line-starts.md` with `Status: Draft`. Every visible output change it lists is covered by answer 1, so the lead can set it to `Accepted`. The lead decides this point (`squad/maintainer.md`, *Decisions taken*); if you rule it a clarification, delete the doc and nothing else changes.

## Changed requirements

- FMT-BREAK-064 — Every extern alias, using directive, and file attribute list starts its own line — added (`sdd/specs/formatter/line-breaks.md`, right after FMT-BREAK-007; ledger updated).
  - **Scope.** Header elements of a compilation unit, a namespace, and a file-scoped namespace.
  - **Cause.** The token in front of the element is the `;` of an extern alias directive, a using directive, or a file-scoped namespace head, or the `]` of a file attribute list.
  - **Comment side.** A comment behind that token stays on its line, by reference to FMT-BREAK-001.
  - **Already-starts-a-line side.** An element that already starts its line is unchanged.
  - **What it leaves to other requirements.** The gap between two using directives is FMT-USING-003's, and the element behind `{` is FMT-BREAK-002's.
  - **Code fixes.** They are unchanged, via FMT-PIPE-030 and FMT-USING-007.
  - **Uses.** `line-breaks.md` *Uses* gains FMT-PIPE-030, FMT-USING-003, and FMT-USING-007.
- FMT-USING-003 — One directive per line — clarified.
  - Its normative sentence now covers "every using directive that follows another using directive of its block". The sentence used to read "every using directive", which taken literally contradicts the code-fix output FMT-USING-007 keeps.
  - A new paragraph states that the gaps at the block's edges belong to FMT-BREAK-064, and that the FMT-PIPE-030 output keeps them as written.
  - A new example shows the RH7203 code-fix output on `using System.Text;` followed by `using System;[assembly: CLSCompliant(true)]`.
  - The *Why* now says that RH5114 checks only a using behind a using.
  - `using-directives.md` *Uses* gains FMT-BREAK-064.
  - The behavior is unchanged.

I found no stale examples elsewhere. I searched with `rg` over `sdd/specs` and `documentation` for a directive followed by an attribute list, an extern alias, or a using on the same line. The only hits are using-behind-using examples, which FMT-USING-003 still decides. No rule page changes: RH5114, RH5501, and RH5503 report the same things as before.

## Examples for the tests

- FMT-BREAK-064: six examples.
  - The file header: extern alias, extern alias, using, and attribute list.
  - The same output left unchanged.
  - A `/* c */` comment behind the directive.
  - A file-scoped namespace head followed by a using.
  - A block namespace with an extern alias followed by a using.
  - A reorder that makes `using System.Text;` the last directive in front of the attribute list.

  The skeptic's failing cells (`01-skeptic.md`) are further seeds, and each is decided by this requirement: g01–g03, g06, n1 (a multi-line list), n3 (`module:`), n4 (top-level statements), g16, g17, n2, g20–g22, g26, n5, and CRLF (t06). The t03 `/** */` cell already starts its line and must stay unchanged.
- FMT-USING-003: the new code-fix example (RH7203 output keeps `using System.Text;[assembly: CLSCompliant(true)]`). The existing tests of the requirement still apply.

`scripts/test.sh --project architecture` gives 281 passed and 1 failed. The failure is `RequirementCoverageTests`: "FMT-BREAK-064: no test covers it". That is expected until the test implementer tags the new tests with `[Requirement("FMT-BREAK-064")]`.

## Examples checked

Fixtures are in `/tmp/sa2180/in` (inputs), `/tmp/sa2180/out` (outputs), and `/tmp/sa2180/fx` (code fix).

- FMT-BREAK-064, every example (`e1`–`e6`):
  - **Inputs.** `scripts/format.sh` on a copy of the inputs, today: each output is the input unchanged apart from the split the change makes. For `e6`, only the reorder is applied (`using System.Text;[assembly: CLSCompliant(true)]`). This confirms that the cause is the gap alone.
  - **Outputs.** `scripts/format.sh` on a copy of the outputs: `Formatted 0 of 7 file(s)`. Every shown output is stable under today's formatter, so no blank line and no other change appears around the split.
  - **Compilation.** `scripts/compile-fixture.sh`: e2 (using followed by `assembly:` and `module:`), e3, e5, and e6 compile, as inputs and as outputs.
  - **Parsed only.** e1 and e4 (extern alias) give `CS0430: The extern alias 'X' was not specified in a /reference option`, and likewise for `'Y'` in e1. The test implementer's compile check needs an aliased reference, or a test that accepts parse-only input.
- FMT-BREAK-064, the "already starts its line" side, including a list behind a list: e7 is `[assembly: …][module: …]` on one line behind a using. Today it becomes two lines, which matches the requirement's claim that the `]`-case already holds. e1's output also formats unchanged.
- FMT-USING-003, the code-fix example: `scripts/apply-fix.sh RH7203 /tmp/sa2180/fx` gives `fixed`, 1 iteration, LF and CRLF. The diff is exactly the example's output (`using System;` followed by `using System.Text;[assembly: CLSCompliant(true)]`). Input and output compile.

## Output questions

_None._ Answer 1 decides every cell. Its neighbours (comment behind a directive, file-scoped namespace head, block-namespace extern alias, an element already starting its line, no blank lines, RH72xx output unchanged) are each written into FMT-BREAK-064 or FMT-USING-003 as the maintainer saw them.

## Internal choices

- The requirement's home is `line-breaks.md`, a new FMT-BREAK-064, and FMT-USING-003 is narrowed to the gap between two using directives. This follows decision 2 (line-break phase, code fixes unchanged). The alternative was to widen FMT-USING-003, which would put the decision into the using phase and change the RH72xx fix output.
- The boundary is stated by the token in front: `;` of an extern alias, a using, or a file-scoped namespace head, or `]` of a file attribute list. I did not state it as a list of pairs. The `]` → attribute-list case already holds today (e7); I included it so that one requirement states the whole header principle. The alternative was to leave it undecided.
- No blank-line statement in the requirement: the phase keeps blank lines (FMT-BREAK-030), and the blank lines around the using block are FMT-BLANK's (non-goal). The examples show that none is added today.

## Follow-up candidates

_None_ beyond the three already in `00-lead.md`.

## Status update

The lead accepted the change doc (lane widened to behavior change, `00-lead.md` decision 4); `sdd/changes/2026-12/header-element-line-starts.md` now carries `Status: Accepted`. Every visible output change it lists is covered by maintainer answer 1.
