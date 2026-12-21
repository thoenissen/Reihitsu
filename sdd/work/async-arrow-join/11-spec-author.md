Role: spec author
Commit: 111331f
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the decisions recorded in `00-lead.md` (11-13), which I worked from.

## Changed requirements

- RH5110-003 — The fix puts each constraint clause on its own line — changed. The tab paragraph now states the refusal by its cause: where the code in front of the first clause or behind the last clause has a later line that moves, the fix is withheld when a tab stands in front of such a later line (as before) or anywhere on the line of that code's first token in front of that token, whatever starts that line (the code itself, a `where` keyword, the `=>`), a tab between the `=>` and the expression included. Code on one line, or with no later line that moves, withholds nothing (`=>⏎→1+2;` is offered). Why updated. New examples on both sides of the boundary (withheld `M`, `N`, `O`; offered `P`, `Q` with result). Uses row gains FMT-TAB-001.
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified. The closing "No caller passes a part … with a tab …" sentence restated the withholding rule (and was no longer true for RH5110, nor, per the auditor's follow-up, for other fixes with a part that starts mid-line). It now only scopes the requirement: it does not decide the columns where a tab stands in front of a later line that moves or in front of the first token on its line, and points to SHARED-FIX-013 and RH5110-003, which each state which tabs withhold their fix. One statement of each rule, no restatement here.
- FMT-PIPE-014 — One treatment per syntax family — clarified: the list of tokens in front of a joined arrow names "the `]` of an indexer's parameter list" (finding #2).
- SHARED-FIX-013 — unchanged. Decision 11 is RH5110's; widening the shared rule for other fixes is the registered follow-up.

Change doc `sdd/changes/2026-12/async-arrow-join.md`: new `Visible output changes` subsection *When the RH5110 code fix is offered: a tab around an expression body* — r2 offered now (withheld on `main`), input and result (decision 12); r11, and the two mid-line cases below, offered on `main` and withheld now, with `main`'s results; r10 withheld on both. New `Decisions` entry. `Affected requirements` adds FMT-PIPE-014 and FMT-PIPE-035. No rule page change (a withheld fix in a corner case).

## Examples for the tests

RH5110-003: the new withheld block (`M` = r10, `N` = r11, `O` = tab between `=>` and expression) and the offered block (`P` = r1, `Q` = r2, with its result).

## Examples checked

- RH5110-003 withheld block: `apply-fix.sh --diagnostics-only RH5110` — 3 diagnostics at the three marked `where` tokens, LF and CRLF; `compile-fixture.sh` compiles. On head the fix is still offered for all three (guard not built yet); on `main` only `M` is withheld.
- RH5110-003 offered block: `apply-fix.sh RH5110` on head — fixed, result equals the example's output, LF and CRLF; input and output compile.
- Change doc availability block: `apply-fix.sh RH5110` on a temporary worktree of `origin/main` — `N`, `O`, `R` results equal the doc's *Before* (tab kept in `O`); `M` withheld. r2 on `main`: no fix offered (earlier run, same fixture).
- `scripts/test.sh --project architecture`: 331 passed.

## Output questions

_None._ Withholding a fix for this rare class is decision 11.

## Internal choices

- The refusal is stated by its cause — the later lines' offset to the first token, which any tab in front of that token on its line decides — and so also covers a tab between two tokens in front of the expression on that line: `=>→Foo(1,⏎2);` (`O`) and `int R<T>()→where T : class => Foo(1,⏎2);` (`R`), both offered on `main`, both miscounted on head. Decision 11's wording names the whitespace that starts the line; the alternative was to withhold only for that and leave `O` and `R` offered with a tab-dependent column. The cause also covers a tab inside a comment or literal in front of the token on that line ("anywhere on the line"), which keeps the check a plain text scan of the line in front of the token.
- FMT-PIPE-035's tab sentence turned into a scope statement with pointers, rather than a third copy of the rule.

## Follow-up candidates

_None new._ The shared-helper candidate (tab in front of a part that starts mid-line in other layout-only fixes) is already in `00-lead.md`.
