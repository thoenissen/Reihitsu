Role: spec author
Commit: 1251eb0 (base; behavior established on it with `scripts/format.sh` and `scripts/apply-fix.sh`)
Verdict: #955: change doc written; #1639: change doc written

Change doc (shared by both issues, one cause — a wrap in a member header that structures nothing): `sdd/changes/2026-12/header-wrap-joins.md`, `Status: Draft`. Its *Visible output changes* are the output questions for the lead to ask; each before is the output of `main` at 1251eb0.

The prompt relayed the issue comments' claims about what `main` already does; I did not take them as given and checked each on `main` (below).

## thoenissen/Reihitsu#955

Current behavior on `main`:
- Part 2 (wrap behind `where T :`) has shipped: `class D<T> where T :⏎    class` formats to `class D<T>⏎    where T : class` (FMT-BREAK-037). Nothing to do; the PR can still close the issue once part 1 lands.
- Part 1 reproduces, at a different column than the issue says: `C(string s) :⏎        this(1)` formats to `C(string s)⏎        :⏎            this(1)` — the colon alone, `this(1)` at the continuation indent (FMT-INDENT-034), not at the member's column as the issue's *Actual* block shows. The output is idempotent.

### Changed requirements
- FMT-BREAK-055 — A constructor initializer wrapped behind its colon joins the colon's line — added
- FMT-BREAK-010 — The constructor initializer starts its own line — clarified (one sentence: it also holds when a line break follows the colon; that gap is FMT-BREAK-055's)

### Examples for the tests
FMT-BREAK-055 (three examples: the join for a colon ending the parameter line, a colon on its own line, and a blank line behind the colon; the join carrying a multi-line argument list; a comment behind the colon blocking the join, and a comment in front of the colon not being in the gap). Code-fix results for RH5417 are in the change doc.

### Examples checked
- FMT-BREAK-055 example 1 (join): input and output written as fixtures under `/tmp/hwj/ex`; `scripts/format.sh` on the output twice: unchanged (fixed point today); on the input today: gives the change doc's *Before*. `scripts/compile-fixture.sh`: both compile.
- FMT-BREAK-055 example 2 (argument list): output a fixed point of `scripts/format.sh`; input and output compile.
- FMT-BREAK-055 example 3 (comments): `scripts/format.sh` on the input gives exactly the shown output today (the change does not touch it); compiles.
- Change doc RH5417 example: `scripts/apply-fix.sh RH5417` on the input gives the shown *Before* (LF and CRLF, fixed); the *After* file compiles and is a fixed point of `scripts/format.sh`.
- Change doc *Unchanged* block: `scripts/format.sh` gives the shown output today; compiles.

### Output questions
_None_ beyond the change doc's visible output changes (the constructor-initializer join and its RH5417 result), which the lead asks.

### Internal choices
- A comment, a directive, or disabled text behind the colon blocks the join (FMT-BREAK-001, as FMT-BREAK-042) and is not declared unsupported; alternative: add the gap to FMT-UNSUP-017 like the FMT-BREAK-041 gaps — rejected, it would delete no special case. Visible output for that input stays as today.
- The gap gets a requirement of its own (FMT-BREAK-055), placed in the file next to FMT-BREAK-010; alternative: widen FMT-BREAK-010, which decides only where the colon starts.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1639

Current behavior on `main`: the issue's *Before* is outdated, as its comment says. `where⏎T : class, new()` already formats to `where⏎    T : class, new()`, the type parameter one level deeper than `where` — the issue's option B. The change doc carries the fresh *Before*. The recommended answer is option A (join), as the issue proposes, and the draft is written on it.

### Changed requirements
- FMT-BREAK-037 — The constraints of a clause are on one line or one constraint per line — changed: its first step also joins the line breaks between `where` and the type parameter, with the blank lines; a type parameter that a comment, a directive, or disabled text keeps below `where` starts a continuation line and does not wrap the clause (today's behavior, now stated); the multi-line-comment definition names the type parameter too; `Why` extended; two examples added.

### Examples for the tests
FMT-BREAK-037, the two new examples at the end of the requirement: the join in a method, across a blank line with a clause wrapped between its constraints, in a type, and in a delegate; and the unchanged case of a `//` comment behind `where` and of a multi-line comment between `where` and the type parameter. Code-fix results for RH5417 and RH5110 are in the change doc.

### Examples checked
- FMT-BREAK-037 join example: output a fixed point of `scripts/format.sh` (only the final newline differs, which the cleanup phase removes); input today gives the change doc's *Before*; both compile.
- FMT-BREAK-037 comment example: `scripts/format.sh` leaves it unchanged today; compiles. Also checked, not in the spec: `where // c⏎T : class,⏎new()` today gives `T : class,` / `new()` aligned under `class` — the clause is judged by its constraints, consistent with the new sentence.
- Change doc RH5110 example: `scripts/apply-fix.sh RH5110` gives the shown *Before*; the *After* compiles and is a fixed point of `scripts/format.sh`.
- `scripts/apply-fix.sh` for RH3202, RH3203, RH3208, RH5412, RH5511, RH5513 on headers wrapped this way: each leaves the header as written today, so their results do not change if the implementation does not make them format the header (noted in the change doc).

### Output questions
_None_ beyond the change doc's visible output changes (the `where` join and its RH5417 and RH5110 results), which the lead asks. This is the issue's own A/B question, with a fresh *Before*: B is today's output.

### Internal choices
- The `where` gap joins FMT-BREAK-037's first step rather than a new requirement: FMT-BREAK-037 already owns every other join inside the clause; alternative: a new FMT-BREAK requirement.
- A type parameter kept below `where` by a comment does not wrap the clause — stated as today's behavior, which FMT-BREAK-037's wrap conditions already imply; no visible change.

### Follow-up candidates
_None._

## Whole run

- `sdd/specs/requirement-ids.txt`: FMT-BREAK-055 inserted after FMT-BREAK-054.
- No rule page changes: no analyzer reports these wraps, and no rule's report or fix description changes in the normal case.
- No other spec example shows either wrap (`rg` over `sdd/specs` for a line ending in `where` or in a constructor-initializer colon, and for `this(`/`base(` starting a line): nothing is stale.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed — `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-BREAK-055: no test covers it`. That is expected until the test implementer tags a test with it.
- Out-of-scope find, not a candidate: a comment on its own line in front of a constructor initializer's colon or a `where` clause gets a blank line above it (`C(string s)⏎⏎        // d⏎        : this(1)`). FMT-BLANK-011 specifies this ("a comment behind … any other token that opens nothing gets the blank line"), so it is decided behavior, not an open question; noted only so nobody mistakes it for a defect of this run.
