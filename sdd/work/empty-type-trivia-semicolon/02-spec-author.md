Role: spec author
Commit: 1d16c4db0b072c6c91dca79a6938b5a3fb833d00
Verdict: spec written

Full draft on the maintainer's answers 1A and 2A (`00-lead.md`, *Maintainer answers*). My prompt carried those answers and no intended fix or suspected cause. Change doc: `sdd/changes/2026-12/empty-type-trivia-semicolon.md`, `Status: Draft`, answers recorded under `Decisions`. Two output questions remain (below); neither blocks the tests of the other examples.

## Changed requirements

- SHARED-EMPTY-005 — A semicolon behind the braces becomes the one semicolon — changed: the withholding clause for a comment, directive, or disabled text between `}` and `;` is gone and points to SHARED-EMPTY-006/007; its "no code fix" example moved, with outputs, into SHARED-EMPTY-006.
- SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration — added.
- SHARED-EMPTY-007 — No fix for a semicolon inside a conditional group — added (withholding for a rare class; not a maintainer answer, see *Internal choices*).
- SHARED-FIX-003 — A fix that could break the code is withheld — changed: one exception in the *Documentation* bullet for a documentation comment of the gap (see output question 1).
- FMT-STRUCT-018 — Why's last sentence restated (the fixes now convert such a declaration; SHARED-EMPTY-006). Formatter unchanged.
- FMT-STRUCT-031 — *Inside the formatted node* restated: the node-level result for a declaration with trivia in front of its own semicolon stays undecided; RH5110/RH5404 withheld, empty-type fixes' result is SHARED-EMPTY-006's. Formatter unchanged.
- RH5404-004, RH5110-005 — Why restated (no longer claims the empty-type fixes are withheld for the gap). Fixes unchanged.
- RH5412, RH5413, RH5414, RH5415, RH5416, RH5418 — intro sentence names SHARED-EMPTY-006 and SHARED-EMPTY-007; `Uses` gains both.
- `Uses` rows: `shared/empty-type-declarations.md` (+FMT-BLANK-011, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-009), `shared/code-fixes.md` (+SHARED-EMPTY-006), `formatter/structural-transforms.md`, RH5404, RH5110 (SHARED-EMPTY-005 → SHARED-EMPTY-006). Ledger: SHARED-EMPTY-006, SHARED-EMPTY-007 inserted.
- No rule page changes: the pages already say to replace the brace body with a semicolon; this is a corner case of the fix (`squad/roles/spec-author.md`, Job 4).

## Examples for the tests

- SHARED-EMPTY-006 — seven examples, all RH5412 (RH5413–RH5416, RH5418 behave alike for their kinds and C# versions): the three comment kinds (`} // note⏎;`, `}⏎// c⏎;`, `} /* note */;`), `// tail` behind the semicolon, directives and disabled text without `X`, blank lines in the gap, the column inside a namespace, a declaration behind the semicolon on its line (SHARED-FIX-007 separation), and a documentation comment (`/** d */`). Each block is before/after. CRLF: SHARED-FIX-008 applies as for every fix.
- SHARED-EMPTY-007 — one negative block (`#if !X⏎;⏎#endif` and `#if X⏎#else⏎;⏎#endif`, without `X`): reported, no fix. The other side of its condition is SHARED-EMPTY-006's directive example (`#if X⏎#endif` closed in front of the semicolon: fix offered).
- SHARED-EMPTY-005 — its remaining example is unchanged.
- SHARED-FIX-003 — the new exception is shown by SHARED-EMPTY-006's documentation-comment example.

Existing tests that assert today's withholding for the gap and become stale (tagged `SHARED-EMPTY-005`): in `tests/Reihitsu.Analyzer.Test/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs` (lines 942–1229), and in the RH5413, RH5414, RH5415, RH5416, RH5418 analyzer test classes (`rg -n 'SHARED-EMPTY-005' tests`); also `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsFormatterTests.cs:149`. Which of them assert no fix for the gap is for the test implementer to read; I did not classify them.

`scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, for SHARED-EMPTY-006 and SHARED-EMPTY-007 only (no test yet). Structure, ledger, `Uses`, and code-owner tests pass.

## Examples checked

Fixtures in `/tmp/sa2066b/in` (inputs), `/tmp/sa2066b/out` (the spec's outputs), outside the repository.

- All inputs and outputs: `scripts/compile-fixture.sh --lang-version 12` — 8/8 and 7/7 compile.
- `scripts/apply-fix.sh --diagnostics-only RH5412 /tmp/sa2066b/in --lang-version 12`: every declaration marked `{|RH5412:…|}` in the examples is reported at its name, LF and CRLF (26 diagnostics over 9 fixtures × 2).
- `scripts/apply-fix.sh RH5412 /tmp/sa2066b/in --lang-version 12` on `main`'s code: `no-fix-offered` for every fixture, LF and CRLF (18 arms) — the "Before" of every visible change; SHARED-EMPTY-007's input stays so.
- Outputs: `--diagnostics-only RH5412` on `/tmp/sa2066b/out` → no diagnostic (14 arms). RH5020 reports `// c` / `// tail` in the outputs of the first, second, and namespace examples, as stated in the change doc's question-2 decision.
- The SHARED-EMPTY-006 outputs are not produced by any code yet; each is derived from FMT-STRUCT-031's text removal with the gap left as written, and matches the answered outputs of question 2. The declaration-behind-the-semicolon output (`class C; /* note */⏎class E;`) equals whole-document formatting's output for that input (`scripts/format.sh` on a copy).
- Whole-document formatting of the inputs (`scripts/format.sh` on `/tmp/sa2066b/fmt`) for reference: it adds the blank line above own-line comments (`class B;⏎⏎// c`, `class I; // note⏎⏎// tail`, namespace `class B;⏎⏎    // c`) and moves `/** d */` to its own line in front of `class O;` — the 2B outputs the maintainer did not choose.

## Output questions

### 1 · RH5412 · Empty classes should use semicolon declarations — a documentation comment between `}` and `;` (confirmation)

The answer to question 2 included this output; it conflicts with SHARED-FIX-003, which withholds every fix whose result changes which declarations a documentation comment documents. In the input, `/** d */` precedes the semicolon token and documents nothing; in the answered output it precedes `class O` and documents `O` (the parser never puts a documentation comment into trailing trivia; SHARED-DOC-004). Whole-document formatting makes it document `O` too (`class M;⏎⏎/** d */⏎class O;`, decision 11 of `type-semicolon-removal.md`). The draft follows the answer and adds the exception to SHARED-FIX-003; a different answer drops the exception and adds a withholding clause. The same holds for a `///` comment on its own line in the gap. Requirement IDs: SHARED-EMPTY-006, SHARED-FIX-003. Rare input class.

Input:
```csharp
class M
{
} /** d */;
class O;
```

Before (`main`): no fix offered.

After, A (recommended, as answered):
```csharp
class M; /** d */
class O;
```

After, B: no fix offered; the diagnostic stays.

Why A: the comment documented nothing before, so no documentation is taken from a declaration, and the result is the documentation formatting the document already gives.

### 2 · RH5412 · Empty classes should use semicolon declarations — a declaration behind the semicolon, after a comment of the gap that ends its line

FMT-STRUCT-031's text removal puts the code behind the semicolon on the next line behind a `//` comment, a directive, or a delimited comment that ends its line; SHARED-FIX-007's shared-line rule does not apply (the two declarations do not share a line after the fix), so no requirement says in which column that declaration starts. SHARED-EMPTY-006 leaves it unspecified with a coverage sentence until this is answered. Requirement IDs: SHARED-EMPTY-006, SHARED-FIX-007.

Input:
```csharp
namespace N
{
    class B
    {
    } // note
    ; class E;
}
```

Before (`main`): no fix offered.

After, A (recommended):
```csharp
namespace N
{
    class B; // note
    class E;
}
```

After, B: no fix offered; the diagnostic stays.

Why A: `class E` starts with the whitespace at the start of the converted declaration's line, as SHARED-FIX-007 starts separated code, and the result is what formatting the document gives (`scripts/format.sh` on `/tmp/sa2066b/q/q2in.cs`); A compiles (`/tmp/sa2066b/q/q2a.cs`).

## Internal choices

- SHARED-EMPTY-007 withholds the fix whenever the semicolon stands inside a conditional group the gap opens (an `#if`, `#elif`, or `#else` in the semicolon's leading trivia without its `#endif` in front of the semicolon) — withholding for a rare class (`sdd/policy.md`, *Code-fix coverage*), so nothing visible is in question. Reason: another branch may hold a semicolon of its own; checked: `class R;⏎;` reports CS8803/CS8805/CS8937 (top level) and `CS1022` (in a namespace), `scripts/compile-fixture.sh /tmp/sa2066b/c`. Alternative: withhold only when another branch of the group holds disabled text — rejected as a further check for a rare input; where the directives stand decides (SHARED-FIX-009). Today's output for these inputs (no fix) does not change.
- The gap's behavior is a new requirement (SHARED-EMPTY-006), not a clause of SHARED-EMPTY-005 — it is a decision with its own reason. Alternative: extend SHARED-EMPTY-005.
- FMT-STRUCT-031's node-level paragraph keeps the node-level result for the gap undecided and points to SHARED-EMPTY-006 for the visible result, so the spec does not prescribe which component keeps the gap's trivia. Fact for the run (01-spec-author.md, fact 4): with only the guard dropped, the node-level formatter deletes everything in the gap; SHARED-FIX-003 and SHARED-EMPTY-006 forbid that result. Alternative: specify the node-level result in FMT-STRUCT-031.
- The SHARED-FIX-003 exception is worded for this one case, after the RH2004 precedent in its *Compile errors* bullet.
- No change to the earlier change doc `type-semicolon-removal.md` (change docs are history).
- The doc comment of `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon` says the empty-type fixes keep their braces for the gap; it becomes stale with the implementation. Code is not mine — the implementer's.

## Follow-up candidates

- RH5404-004 and RH5110-005 withhold their fixes for the same gap; whether they follow (as the empty-type fixes now do) is open (already recorded in `00-lead.md`; inputs and outputs in `01-spec-author.md`, question 1 B).
- **Formatter: an empty type converted while another branch of a conditional group behind it holds a semicolon breaks that build** (FMT-STRUCT-031 with FMT-STRUCT-017; outside #2066). Input (parsed without `X`, `/tmp/sa2066b/fu/orig.txt`):
  ```csharp
  class B
  {
  }
  #if X
  ;
  #else
  ;
  #endif
  ```
  Real output of `scripts/format.sh`:
  ```csharp
  class B;
  #if X
  ;
  #else
  #endif
  ```
  Looks wrong: in a build that defines `X`, the output reads `class B;⏎;`, which does not compile (CS8803, CS8805, CS8937 at top level; checked by flipping the condition, `scripts/compile-fixture.sh /tmp/sa2066b/fux`), while the input compiles there (`}` then `;`). FMT-STRUCT-031's Why claims the removal changes nothing the code compiles to in any configuration. For a type with members (`class A { int _x; }` with the same group) the output compiles in both builds, since the braces stay. Requirement IDs: FMT-STRUCT-031, FMT-STRUCT-017, FMT-PIPE-003. Readings: A — leave an empty type braced (or the semicolon in place) when its semicolon stands inside a conditional group, output = input; B — today's output. Recommendation: A, a cheap check of where the directives stand, as SHARED-EMPTY-007 does for the fix. Rare input.
