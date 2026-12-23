Role: spec author
Commit: ccc4189
Verdict: open question

Everything the answers and decisions 1 to 6 settle is written: `sdd/changes/2026-12/rh3201-empty-line-between-comments.md`, `sdd/specs/analyzer/RH3201.md`, `documentation/rules/RH3201.md`. No diagnostic or code-fix text changes.

One case is left open by the answers (question 1 below), so the change doc stays `Status: Draft`. Every change it lists has its answer. Tests for everything but that case can be written as the spec stands.

## Changed requirements

- RH3201-001 — An empty comment is reported — changed: every empty comment is reported unless RH3201-002 exempts it; the list of conditions is gone.
- RH3201-002 — An empty line inside a block of comments is not reported — changed: the only statement of the boundary; defines the empty line (answer 2A) and which neighbouring comments count (1A of the second batch, 1A to 3A of the first).

No ID is added or retired; the ledger is unchanged.

## Examples for the tests

- Spec: all blocks of RH3201-001 (4) and RH3201-002 (5).
- Change doc: the fix result under *an empty `//` that shares its line*; every "Before"/"After" pair without a spec example — the detached `/// Old.`, *at the edge of a comment block*, *next to an empty comment that spans several lines*, *below a comment whose last line starts with `//`*. The two entries that name a second application are tested until nothing is reported.
- `03-skeptic.md`, *Breaking inputs*: the cells of the neighbour matrix and of the own-line list that have no existing test; inputs 1 to 6. Input 5 (mode `None`) and input 6 (places) have no spec example. Input 7 is cost, not an output.
- Stale tests: the three that `02-spec-author.md` names. `EmptyLineNextToADocumentationCommentIsReported` moves its tag from RH3201-002 to RH3201-001.
- Not to be tested before the answer: the input of question 1.

## Examples checked

The `csharp` blocks of RH3201-001, RH3201-002, the change doc, and question 1 were extracted with the marks removed (41 files, outside the repository). `scripts/compile-fixture.sh`: 41 compiled, 0 with errors. `scripts/apply-fix.sh RH3201`, LF and CRLF: no parse error, no invalid result, every fixture converged. `--diagnostics-only` against the marks:

- Change doc and question 1: every "Before" equals today's diagnostics. The "After" blocks compile and are not built yet.
- RH3201-001 blocks 1 (basic) and 4 (documentation comments): equal today's.
- RH3201-001 block 2 (shared line): today misses the `//` of `_a`, `_e`, and `_g` (answer 4A); the new `_i` and `_j` equal today's.
- RH3201-001 block 3 (a line next to it): today misses only the last one, below the string; the new `_k` and `_m` equal today's.
- RH3201-002 blocks 1 to 5: today reports the comments of `_c` to `_f` in block 1, all of blocks 2 and 3, three of the four in block 4, and both of `_b` in block 5; these are the listed changes.
- Fix results run on `main`: *several empty comments on one line* ("Before"), *at the edge of a comment block*, and *next to an empty comment that spans several lines*, each until nothing is reported, equal the shown results. The results under *last line starts with `//`* and the string entry are not run, because `main` does not report there.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed. The analyzer project's `SelfHosting` tests, which check the rule page: 16 passed, 0 failed.

## Output questions

`{|RH3201:…|}` marks a reported comment.

### 1 · RH3201 · Comments must contain text — an empty line below a second comment that follows a comment behind code

Input:

```csharp
class C
{
    int _a; /* First,
               continued. */ /* More,
                                continued. */
    //
    // Second.
    int _b;
}
```

Before (`main`): reported, and the fix removes its line.

```csharp
class C
{
    int _a; /* First,
               continued. */ /* More,
                                continued. */
    {|RH3201://|}
    // Second.
    int _b;
}
```

After, A (recommended): unchanged from today; reported.

After, B: not reported; the code stays as the input shows it.

The other side of the boundary, under A and B alike:

```csharp
class C
{
    int _a; /* First,
               continued. */
    {|RH3201://|}
    // Second.
    int _b;

    int _c; /* First,
               continued. */ // More.
    {|RH3201://|}
    // Second.
    int _d;

    /* First,
       continued. */ /* More,
                        continued. */
    //
    // Second.
    int _e;

    // First.
    //
    /* Second,
       continued. */ /* More,
                        continued. */ int _f;
}
```

Why A: the second comment continues the remark on the code, and the formatter separates it from the comment below with a blank line, after which the `//` would be reported anyway.

_For the lead, not part of the question:_ RH3201-002. The answers give two outputs. `/* More, … */` starts on a line without code and does not share its last line with code, so 2A of the first batch and the wording "starts behind code" of the second read as B; the reason shown with 1A of the second batch reads as A. `scripts/format.sh` was run on the input: it writes the blank line, as it does without the second comment. The cause proposed in `03-skeptic.md`, *Internal choices* 1 ("shares one of its lines with code"), would decide the case as B without an answer, so the spec keeps the answers' own words. After the answer, one phrase of RH3201-002 changes: under A, "follows code with no line break outside a comment between them" replaces "starts behind code"; under B, "shares one of its lines with code" replaces both conditions, and the change doc gains an entry. `_f` follows the text of 2A.

## Internal choices

- *Internal choices* 1 of `03-skeptic.md` is taken except for its exact wording, for the reason under question 1. 2 to 6 are taken as proposed.
- `/* */ /** */` and `/* */ ///` between comment lines: the `/* */` stays reported, as today. Answer 2A says "nothing but empty comments", and by the unchanged definition of RH3201-001 and the unchanged non-goal, a `///` or `/** */` is not an empty comment. Decision 4 accepted this before 2A was answered; the answer does not change it. Alternative: count it as empty.
- `/* */` followed by an empty comment that spans several lines on the same line: both are reported, by 2A ("each starting and ending on it").
- In `/* */` runs at an edge, a second application is needed, as for `//` runs on `main`. SHARED-FIX-001 and SHARED-FIX-002 cover the diagnostics reported on the starting code, and the comment left over is not one of them. Decision 6 settles the output.
- The change doc's entry on a last line that starts with `//` also shows a `/** */` comment that documents a declaration. `03-skeptic.md` does not list it; answer 3A decides it.

## Follow-up candidates

_None new._ The one of `00-lead.md` stands.

## Architecture findings

_None._
