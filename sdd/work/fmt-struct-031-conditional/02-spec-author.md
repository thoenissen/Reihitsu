Role: spec author
Commit: 430cf3b
Verdict: change doc written

The prompt carried no intended fix or hoped-for verdict beyond the lead's recorded decisions 1 to 4, and this draft follows those. The change doc is `sdd/changes/2026-12/type-semicolon-other-builds.md` (Status: Draft). Its decision "The column of a kept semicolon is the closing brace's (question 1)" records answer 1A. With the change doc committed, the lane check should require the behavior-change lane. The run of `scripts/lane-check.sh` before committing saw no untracked doc and confirmed bug-fix.

## Changed requirements

- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — changed. New condition bullet *Another build*: the semicolon stays when the gap between the brace and the semicolon (the brace's trailing trivia and the semicolon's leading trivia) holds any of these:
  1. disabled text;
  2. an `#elif`, `#else`, or `#endif` whose `#if` stands in front of the gap;
  3. the `#if` of a group that has an `#elif` or `#else` and whose `#endif` stands behind the semicolon.

  It is removed for a group that opens and closes in the gap without disabled text, for a group of one branch that the gap opens, and for a directive of no group. This is SHARED-EMPTY-007's gap minus the group of one branch. "Whatever lies between", "disabled text" in *What goes with it* and *What stays*, and the Why's "in any configuration" claim were narrowed to match. There is a new keep example, and the *An empty type* bullet points to FMT-STRUCT-018.
- FMT-STRUCT-018 — An empty body with trivia keeps its braces — changed. The braces also stay where FMT-STRUCT-031 keeps the semicolon, and where disabled text lies between the closing brace and the next token that stays. The next token that stays skips a semicolon FMT-STRUCT-031 removes. Two new examples.
- FMT-STRUCT-017 — Empty types use a semicolon declaration — clarified: a sentence pointing to the two FMT-STRUCT-018 cases.
- FMT-INDENT-040 — A semicolon kept behind a declaration's closing brace starts its line in the brace's column — added (answer 1A). A comment in front of the semicolon on its line starts the line in that column. Next free ID: FMT-INDENT-039 is retired and not reused. Inserted in `requirement-ids.txt`.
- FMT-STRUCT-032 and FMT-INDENT-039 — retired, unchanged status. Each retirement note gained one sentence pointing to the new condition and to FMT-INDENT-040.
- SHARED-EMPTY-004 — unchanged sentence. New example: RH5412 on `class E⏎{⏎}⏎#if X⏎;⏎#endif` is reported and no fix is offered. Its Why gained one sentence. Through FMT-STRUCT-018, the fix is withheld there; today it is offered and breaks the build that defines `X`.
- RH5110-005 — unchanged condition. The last clause now says the fix removes a nested type's semicolon "or keeps it where another build configuration can read it differently". There is a new example of a nested kept semicolon.
- `Uses` rows: FMT-INDENT-040 was added to `structural-transforms.md` and `RH5110.md`. No code owner changed, so `sdd/specs/README.md` is unchanged.

## Examples for the tests

- **FMT-STRUCT-031**: the new keep example (`A` disabled text, `B` disabled `;` with `#else`, `C` `#if !X ; #else ;`, `E` `#endif` whose `#if` is in front). The other side is the classes `C` and `E` of the existing "comment or a directive" example.
- **FMT-STRUCT-018**: the unchanged-output example (`A`, `B`, `E`, `H`, `C`), and the "next token that stays" example (`A` converted, `B` braced).
- **FMT-INDENT-040**: both examples. The second one moves a semicolon and a `/* c */ ;` line from columns 4 and 8 to column 0.
- **SHARED-EMPTY-004**: the RH5412 example, as a test of the empty-type fix.
- **RH5110-005**: the nested kept-semicolon example, as a fix test.
- **Issue inputs**: the issue's first input and h01 to h05 are all covered by the examples above. The issue's inputs use empty types; the FMT-STRUCT-031 example uses the same shapes with members. RH5404 with a nested kept semicolon is shown only in the change doc.

`scripts/test.sh --project architecture` fails only on `FMT-INDENT-040: no test covers it`, which is expected until the test implementer tags a test.

## Examples checked

Fixtures were in `/tmp/sa2`, `/tmp/sa3`, and `/tmp/sa4`, outside the repository. "Both builds" means `scripts/compile-fixture.sh` on the file and on a copy with `#if X` and `#if !X` swapped (and `#if DEBUG` turned into `#if !DEBUG`).

To check the kept-semicolon layouts before they are built, I used a throwaway worktree `/tmp/sim` (since removed). Its only changes were that the removal transform keeps every semicolon and an empty type with a semicolon token or with disabled text behind its brace keeps its braces. On every example, its output equals the expected "After" except the kept semicolon's line, which it indents four columns deeper (FMT-INDENT-034, reading B). So every line except the FMT-INDENT-040 column matches today's phases, and that column is answer 1A's.

- **FMT-STRUCT-031 keep example**: compiles in both builds. `format.sh` on main removes all four semicolons; the build defining `X` then fails for `A` and `E`. In `/tmp/sim` the output equals the input except `;` at column 4. A second format pass changes nothing.
- **FMT-STRUCT-018 unchanged-output example**: compiles in both builds. Main converts all five types, and the `X` build then fails. In `/tmp/sim` the output equals the input except the semicolon columns.
- **FMT-STRUCT-018 "next token" example**: input and output compile in both builds. Main gives `A` as shown and converts `B` to `class B;`. The braced `B` output combines main's removal layout, confirmed on the members variant `/tmp/sa2/m3d`, with the input's braces, which `/tmp/sim` keeps.
- **FMT-INDENT-040 examples**: compile in both builds. Main removes the semicolons. In `/tmp/sim`, every line matches except the semicolon and comment column (sim gives 4, 8, and 12 instead of 0, 0, and 8).
- **SHARED-EMPTY-004 example**: `scripts/apply-fix.sh RH5412` on main gives `fixed`, with the result `class E;⏎#if X⏎;⏎#endif`, which breaks the `X` build. In `/tmp/sim` it gives `no-fix-offered`. The same holds for `class E {} #if DEBUG class F {…} #endif`.
- **RH5110-005 example**: compiles. `apply-fix.sh RH5110` on main gives the "Before" of the change doc, with the nested `;` removed. In `/tmp/sim` the result equals the "After" except `;` at column 8. The "After" compiles in both builds.
- **Change doc**: every "Before" block matches `scripts/format.sh` on main exactly (`/tmp/sa4`). Every input compiles in both builds. The "After" blocks are the inputs, or the outputs checked above. For RH5404, `apply-fix.sh RH5404` on main removes the nested `;` and `/tmp/sim` keeps it, at column 8 instead of 4.

## Output questions

_None._ Question 1 is answered (A), and the change doc records it. Every other output change in the change doc falls into one of two groups:
- restoring a build that FMT-PIPE-003 requires, under the issue's inputs;
- a rare class left as written under decisions 1 and 2 (types with members `#if X ; #else ; #endif` and `#if !X ; #else ; #endif`, and an empty type followed by `#if DEBUG class F … #endif`).

Their section is titled so that the lead can check this.

## Internal choices

- **Condition (3), a group the gap opens with an `#elif` or `#else`.** I wrote it as decision 1 states. Re-deriving it, I found it is not needed for safety. For a type with members, removing the semicolon in front of another branch breaks no build: `}⏎#if !X⏎;⏎#else⏎;⏎#endif` gives `}⏎#if !X⏎#else⏎;⏎#endif`, which compiles in both builds, and that is today's output. For an empty type, the new FMT-STRUCT-018 disabled-text clause already keeps the braces. Keeping (3) changes that safe output to "unchanged" and gives every group-with-else shape the output equal to the input. Dropping it would keep today's output for types with members, but would give an empty type the mixed result `class E⏎{⏎}⏎#if !X⏎#else⏎;⏎#endif` (semicolon removed, braces kept). I recommend keeping (3), as decided, for that reason.
- **Where the empty-type rule lives.** It is stated in FMT-STRUCT-018, as "keeps its braces", and only pointed to from FMT-STRUCT-017, so that SHARED-EMPTY-004 ("withheld where FMT-STRUCT-018 keeps the braces") carries it to the code fixes without a new SHARED-EMPTY requirement. The alternative is a new SHARED-EMPTY requirement for the fixes; it was rejected because it would restate FMT-STRUCT-018.
- **Disabled text behind the brace, not only a semicolon in it.** Any disabled text keeps the braces, because telling a disabled `;` from other disabled code means reading disabled text (policy). The alternative is checking whether the disabled text starts with `;`; it was rejected as a text rule over trivia.
- **The FMT-INDENT-040 column is "the column at which the line of the closing brace begins".** I used this wording instead of "the brace's column" so it stays defined if a comment starts the brace's line. In every reachable case the two are the same.
- **I left FMT-INDENT-034 unedited.** It places only lines "no other requirement places", so FMT-INDENT-040 takes precedence without a change. Its list item "a `;` behind a conditional group" concerns a statement's `;`.
- **No rule page changes.** No diagnostic changes. The empty-type fixes are withheld for a rare class, which `general-notes.md` covers.

## Follow-up candidates

**RH5404 · the fix removes a nested type's semicolon, though RH5404-003 says a member keeps its code.** This is outside the run. Today on main it removes the semicolon even without a directive. The run's change only adds the kept case.

Input:
```csharp
class H { class I
    {
        int _x;
    }
    ;
}
```

Real output (`apply-fix.sh RH5404`, one iteration):
```csharp
class H
{
    class I
    {
        int _x;
    }
}
```

Why it looks wrong: RH5404-003 says "a member's body stays as written, a nested type declaration included, with a semicolon behind its closing brace", and RH5404-004's example keeps `class I { int _x; } /* c */;`. The result drops the semicolon, as FMT-STRUCT-031 does. Requirements: RH5404-003, FMT-STRUCT-031. There are two readings:
- A: the spec is right and the fix keeps `    ;`, so the output equals the input apart from `H`'s braces.
- B: the code is right and RH5404-003 is reworded to say the nested semicolon goes, as whole-document formatting removes it.

Recommendation: B, since the result then matches whole-document formatting. This may be only spec wording, in which case it is an internal choice rather than an output question. Caller: the RH5404 code fix.
