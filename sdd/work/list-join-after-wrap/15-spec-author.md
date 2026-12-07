Role: spec author
Commit: d0c2156
Verdict: #2060: text written (decision 15, finding 3 and the hint; text only); #2061: nothing to do

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It pointed at the auditor's suggested change as a suggestion; I re-derived the owners from `sdd/specs/formatter/line-breaks.md`.

## thoenissen/Reihitsu#2060

Files changed:
- `sdd/specs/analyzer/RH5109.md`
- `sdd/changes/2026-12/member-access-join-list-layout.md` (stays `Accepted`)

Owners, from the specs: FMT-BREAK-015 joins the gap in front of a parameter's default `=` ("The `=` of a parameter's default value is not such an operator wrap … this rule joins it"); FMT-BREAK-016 is the one owner of the gap behind it ("This requirement is the one owner of the gap behind a parameter's default `=`"). FMT-BREAK-047 covers only an assignment expression inside an argument of an argument list, so it owns no gap in a parameter list. Every other FMT-BREAK-047 citation the run added (RH5102.md, line-breaks.md, change doc lines on `M(x⏎+= 1, …)` and the lists of joins) is about an argument and stays.

### Changed requirements
- RH5109-003 — The fix puts every parameter on its own line — clarified (citations only). `Why:` now reads "the join in front of the `=` of a default value (FMT-BREAK-015) and behind it (FMT-BREAK-016)". The sentence after the example (`Q` is `a⏎= 1`, a gap in front of `=`) cites "(FMT-BREAK-061, FMT-BREAK-015)". `Uses`: FMT-BREAK-047 replaced by FMT-BREAK-016.
- Change doc, RH5109 paragraph: `void P(int a⏎= 1, …)` cites FMT-BREAK-015. Decision "RH5109's fix result stays as on `main`": "the joins around a parameter's default `=` (FMT-BREAK-015, FMT-BREAK-016)".
- Change doc, code-fix table notation: see *Internal choices*.

### Examples for the tests
_None new._ No example changed; only citations and notation.

### Examples checked
- No example input or output changed. The auditor's fixtures (`/tmp/aud14/`) already established that `a⏎= 1` and `a =⏎1` behave as the corrected text states.
- `scripts/verify-text-only.sh --base 412c37c --head worktree`: `TEXT-ONLY PROOF: PASS — base=412c37c head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only)`.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

### Output questions
_None._

### Internal choices
- Code-fix table notation. The hint's premise was only partly right: the RH5102 row (`M(e.B,⏎  y,⏎  y);`) used the same notation as the RH5101 (`M(e.B,⏎  y);`) and RH5111 (`x = M(e.B,⏎      y);`) rows, which show the alignment as spaces. The RH5308, RH5305, and RH3202 rows show none. So the table had two notations, and changing only the RH5102 row would not make it consistent. I removed the indentation from the RH5101, RH5111, and RH5102 Before cells and added one sentence above the table: a `⏎` stands for a line break, the cells leave out indentation, and the full RH5101 result below the table shows it. Alternative: write the real alignment into every row. That would need fresh `main` runs for RH5308, RH5305, and RH3202, and their relative offsets are ambiguous in one-line notation.
- The RH5109 follow-up candidate in `00-lead.md` already carries the corrected owners (FMT-BREAK-015/016); nothing to add.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2061

Nothing to do.
