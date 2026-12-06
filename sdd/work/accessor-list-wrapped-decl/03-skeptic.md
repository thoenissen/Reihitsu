Role: skeptic
Commit: 94016bf
Verdict: proceed

The prompt carried no intended fix or verdict. I worked from the issue, `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, and the spec diff and change doc `a13a845..b6c60b9`.

## Premise

The case is real, and whole-document formatting and the CLI reach it. Caller and path: `reihitsu-format` (`scripts/format.sh`) → `LineBreakPhase` → `PropertyLayoutLineBreakRewriter.VisitPropertyDeclaration` (properties) or `DeclarationBraceLineBreakRewriter.NormalizeDeclaration` (indexers) → `AccessorListLayout.Apply`. That method collapses an unattributed auto-accessor list only when `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` holds. That predicate requires the signature, from the first modifier or the type through the token in front of `{`, to be on one line, and requires no comment, directive, or disabled text in the gap in front of `{` (`WouldJoinAcrossUnjoinableTrivia`). Every other list goes to `BracePlacer`, which lays it out over several lines. Code fixes reach the case too: RH5111's fix (02-spec-author, change doc).

Fixture `/tmp/sk1830/a/` (deleted afterwards). Everything compiles (`scripts/compile-fixture.sh`: 3 of 3), and `scripts/format.sh` ran on a copy on `main` code (HEAD 94016bf has no code change). Input members, abridged, followed by today's output:

```csharp
class C
{
    public int /* c */
        R { get; private set; }

    public int
#if X
        S { get; init; }
#else
        S { get; init; }
#endif

    public System.Collections.Generic.List<int // c
        > T { get; set; }

    public (int, // c
        int) U { get; set; }

    public int // c
        X { get; set; } = 1 +
                          2;
}

interface I : J
{
    int this[short a = 1 +
                       2] { get; }

    int this /* c */
        [byte a] { get; }
}
```

Today's output: every one of these lists is laid out over several lines, for example `R⏎    {⏎        get;⏎        private set;⏎    }`, `> T⏎    {…}`, `int) U⏎    {…}`, `X⏎    {⏎…⏎    } = 1⏎        + 2;`, `+ 2]⏎    {⏎        get;⏎    }`, `[byte a]⏎    {⏎        get;⏎    }`. Each has the shape the issue reports.

The issue is partly stale. Of the wraps it lists as still expanding, today's phase joins several, and then the one-line list follows: `int⏎this[char a] { get; }` gives `int this[char a] { get; }`, `abstract int J.⏎P { get; }` gives `abstract int J.P { get; }`, `int this[⏎float a] { get; }` gives `int this[float a] { get; }`, and `public⏎int B { get; }` gives `public int B { get; }`. What remains: a comment or directive kept inside the declaration (between type and name, inside a type argument or tuple, between `this` and `[`), a wrap another requirement keeps (one parameter per line, a binary operator in a default value), and a literal or `/* */` comment spanning lines. This does not change the run, because the spec states the principle, not the list.

## Mechanism and candidates

_N/A._ This is a behavior change. The candidate set below comes from the dispatch code: the two call sites of `AccessorListLayout.Apply` (property, indexer), the `BasePropertyDeclarationSyntax` hierarchy, and every way a declaration can span lines in front of `{`.

## Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-004/FC-019/FC-020/FC-021 (trivia in the gap), FC-010 (second pass, CRLF), FC-013, FC-015, FC-016/FC-027 (parents and forms), FC-022 (multi-line literals), FC-024 (explicit interface, partial), FC-028 (`FormatNode` vs document through a code fix), FC-031 (stale comments), FC-032 (results gathered before the change).

Matrices of *Matrices for every change* that apply:

- **Trivia in a gap**, for two gaps:
  - **(i) the declaration's own wraps**, which the change no longer looks at. Each cell keeps the wrap and the list joins the last line:
    - none (a kept wrap: `int this[int a,⏎int b]`);
    - `/* */` on the line (`public int /* c */⏎R`);
    - `/* */` spanning lines (`public int /* a⏎b */ P { get; set; }`);
    - `/** */` between type and name;
    - `#if X`/`#else`/`#endif` around the name (member `S`), and `#if false` with disabled text;
    - `#pragma` between type and name;
    - an end-of-line `//` (`public int // c⏎P`, `List<int // c⏎> T`, `(int, // c⏎int) U`).
  - **(ii) the gap in front of `{`.** The spec leaves it not decided, and today's output stays:
    - `/* */` on the line (`int Q /* q */ { get; set; }`, and `public int // c⏎Z1 /* gap */ { get; set; }`);
    - `//` at the end of the line (`int R // r⏎{ get; set; }`, pinned by `AutoAccessorListLayoutTests.AutoIndexerWithSignatureCommentIsLaidOut`);
    - `#if`/`#pragma` on a line of its own.
- **Parents of the handled node** (the accessor list):
  - **Parent:** a property in a class, struct, record, or interface; an abstract property; an explicit-interface property (`abstract int J.P`); a `partial` property's defining part; an indexer in an interface or class, abstract, and explicit-interface (`abstract int J.this[…]`).
  - **Event: not involved.** `AccessorListLayout` is not dispatched for events, and that is pinned by `AutoAccessorListLayoutTests.AutoEventAccessorListRemainsUnchanged`.
  - **Form of the list:** written on the last line; written over several lines; partly (`V { get;⏎set; }`); `{` on the next line with the list on one line (`W⏎{ get; set; }`). The forms that are not on one line join.
  - **Accessor shapes:** `get;`, `get; set;`, `get; init;`, `get; private set;`.
- **Both sides of a removed token:** does not apply. The change removes no token.

Candidate inputs. "Pinned" names the existing test, and "update" means the existing test contradicts the new requirement and must change instead of a new test being written (`coverage-first.md`):

| # | Input (in a class or interface) | Expected after the change | Existing test |
|---|---|---|---|
| 1 | `int this[int row,⏎int column] { get; set; }` | list on the `int column]` line | **update** `AutoAccessorListLayoutTests.AutoIndexerWithMultiLineParameterListIsLaidOut` (asserts the expansion, no requirement tag) |
| 2 | `public System.Collections.Generic.Dictionary<string, // key⏎int> Value { get; set; } // explanation` | `int> Value { get; set; } // explanation` | **update** `AutoPropertyTrailingCommentTests.RefusedJoinSignatureWithTrailingCommentRemainsUnchanged` (asserts the expansion) |
| 3 | `public Dictionary<string, // key⏎string> Prop⏎{⏎get;⏎set;⏎}` (line-break phase only) | collapsed list | **update** `LineBreakRewriterTests.DoesNotCollapseAutoPropertyWithRefusedJoinSignature`. Its `DoesNotContain("{ get; set; }")` runs before the spacing phase, so it would pass vacuously on the unspaced `{get;set;}` the phase writes: FC-017 |
| 4 | the four members of the new FMT-BREAK-024 example (`P`, `Q` with `= 5`, both indexers) | as in the spec | none found (new spec example) |
| 5 | `public int /* c */⏎R { get; private set; }` (`/* */` plus an accessor modifier) | `R { get; private set; }` | none found |
| 6 | `public int⏎#if X⏎S { get; init; }⏎#else⏎S { get; init; }⏎#endif` | the active `S { get; init; }` stays on one line; the disabled copy stays as written | none found |
| 7 | `List<int // c⏎> T { get; set; }` and `(int, // c⏎int) U { get; set; }` | list on the `>`/`int)` line; the columns of `>`/`int)` are unchanged from today (`>` at 43, `int)` at 12) | none found |
| 8 | `public int // c⏎V { get;⏎set; }` and `public int // c⏎W⏎{ get; set; }` | `V { get; set; }`, `W { get; set; }` | none found |
| 9 | `public int // c⏎X { get; set; } = 1 +⏎2;` | `X { get; set; } = 1⏎+ 2;`, with `+` under `1` (FMT-INDENT-018, column 26) | none found |
| 10 | `int this[short a = 1 +⏎2] { get; }` | `int this[short a = 1⏎+ 2] { get; }` | none found |
| 11 | `int this /* c */⏎[byte a] { get; }` | `[byte a] { get; }` on the continuation line | none found |
| 12 | `int this[string a = @"x⏎y"] { get; }`; `int this[int a, string b = """⏎x⏎"""] { get; }` (FC-022) | list behind `"]` on the literal's last line | none found |
| 13 | `public int /* a⏎b */ P { get; set; }` (comment spanning lines) | `b */ P { get; set; }` | none found |
| 14 | `public int // c⏎Q { get; set; } // t⏎= 5;` (comment behind `}` with the initializer below) | `Q { get; set; } // t` kept, `= 5;` on its line | none found |
| 15 | `abstract int J.this[string a,⏎string b] { get; }` (explicit interface) and a `partial` property's defining part behind `// c` | list on the last line | none found |
| 16 | `public int // c⏎Y⏎{⏎[System.Obsolete] get;⏎set;⏎}` (attributed, the other side) | unchanged: laid out, `[System.Obsolete]` on its own line | partly: `AutoAccessorListLayoutTests.AttributedAutoAccessorsWithSignatureCommentAreLaidOut` (comment in front of `{`, not inside the declaration); none found for a comment inside the declaration |
| 17 | `public int // c⏎Z { get; /* in */ set; }` (interior comment, the other side, FMT-BREAK-025) | unchanged: laid out | `AutoAccessorListLayoutTests.AutoIndexerWithInteriorCommentIsLaidOut` (single-line declaration); none found behind a wrapped one |
| 18 | `int Q /* q */ { get; set; }`; `int R // r⏎{ get; set; }` (gap in front of `{`, not decided) | today's output, laid out | `AutoIndexerWithSignatureCommentIsLaidOut` pins the `//` form; none found for `/* */` |
| 19 | RH5111 on `public int // c⏎Q { get; set; } =⏎5;` (FC-028, code fix through `FormatNode`), LF and CRLF | `Q { get; set; } = 5;` | none found |
| 20 | Members 1, 4–15 formatted twice, under LF and CRLF (FC-010) | second pass unchanged | none found |

Measured side of FC-013 / SHARED-DIAG-010: I wrote the expected *After* of members 4, 5, 6, 7, 9, and 11 as `/tmp/sk1830/after/after.cs`, which compiles, and ran `scripts/apply-fix.sh` on it for RH5408, RH5111, RH5113, RH5104, RH5401, RH5419, RH5530, RH5531, RH5307, RH5109, RH5105, RH5106, RH5107, RH5102, RH5101, RH5417, RH5402, RH5404, RH7107, RH2001, RH5515, and RH5516. Every one reports `no-diagnostic`, except RH5104. RH5104 reports each end-of-line or inline comment inside the declarations (`public int // c` → `// c⏎public int`). That comment is in the input and in today's output alike. It is not caused by the list, so it is not a new conflict. RH5047 has no provider, so this sweep did not run it. It reports only comments inside or directly in front of the list, which the affected shape does not hold.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `LineBreakPhase` accessor-list layout (property and indexer call sites) | must change |
| `Reihitsu.Core` `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` | must stay as RH5408 reads it. It is shared by RH5408 (`IsEligibleSimpleAutoProperty`) and the formatter. RH5408-002 is unchanged, so its decision for RH5408 must not move (FC-015: the gap check in front of `{` is one shared statement, `WouldJoinAcrossUnjoinableTrivia`, and must not get a private copy) |
| Comments that describe the lock-step with RH5408 (`AccessorListLayout` remarks and summary, `CanJoinSignatureOntoAccessorList` doc, `IsEligibleSimpleAutoProperty` doc) | must stay true: FC-031 risk where they say an unattributed list collapses only when the signature joins |
| RH5408 analyzer, code fix, spec, and rule page | must stay. Pinned by `RH5408…Tests.VerifyWrappedSignatureAutoPropertyIsNotFlagged` |
| RH5111 code fix | changes only as a consequence (RH5111-004, "as the formatter formats it in place"). No code change |
| Other code fixes | not involved (02-spec-author's sweep; my sweep above) |
| Fix All | not involved |
| Rule pages | not involved |
| Horizontal spacing (FMT-SPACE-022), indentation | not involved. Both already handle a one-line list and a binary continuation (FMT-INDENT-018) |
| `PrecheckPhase` / unsupported shapes | not involved. No input above is refused (all formatted on `main`) |
| Tests | the three listed as "update", plus new ones per the table |

## Refuse option

- **Leave the construct as written** behind a declaration that stays over several lines. This is close to the rejected option C. The maintainer already chose B for the whole class, and the class is not rare: an indexer with one parameter per line (FMT-BREAK-012) is common code that violates no rule. The comment members are rare by definition (*Code-fix coverage*): RH5104 reports `public int // c⏎P`, `List<int // c`, `(int, // c`, `int this /* c */`, as measured above. Requested change against refusal: the new requirement removes a condition (the signature's lines) instead of adding one, and it needs no new type or mechanism. Leaving as written would add an "as written" branch the phase does not have today. Refusal costs more and gives the maintainer's rejected output.
- **Declare a shape unsupported:** not an option worth escalating. The only candidate shape is a comment, directive, or disabled text inside a property or indexer declaration, from its first modifier through the token in front of `{`. The requested change deletes the special case such a shape would remove, so declaring it would delete nothing. Under the policy, a shape that deletes nothing is not declared. It would also refuse common code (a comment behind a parameter of a wrapped indexer).
- **Withhold a fix:** not applicable. No fix is asked for.
- **Simpler option:** _None._ `WouldJoinAcrossUnjoinableTrivia` in `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` already makes the decision that remains, whether the gap in front of `{` can be crossed.

## Output questions

_None._

The RH5111 result in the change doc follows from unchanged RH5111-004 ("MUST format the reported construct as the formatter formats it in place") together with answer B, so I read it as decided, not in question. Showing it to the maintainer in batch 2 for information costs nothing. The lead decides.

## Internal choices

1. **The "not decided" sentence of FMT-BREAK-024 is narrower than intended (recommend widening it).** It exempts "a list whose opening brace a comment, a directive, or disabled text in the gap in front of it keeps off the line of the token in front of the brace". In `int Q /* q */ { get; set; }` (the case of thoenissen/Reihitsu#1442 item 15) and `public int // c⏎Z1 /* gap */ { get; set; }`, the comment keeps nothing off the line: the brace is already there. Read literally, the new first sentence then demands one line for both. Today both are laid out over four lines (measured: `int Q /* q */⏎    {⏎        get;⏎        set;⏎    }`). 01- and 02-spec-author and the change doc intend today's output there. A test implementer who follows the text would assert a visible change that no answer covers. Recommended wording: "Nor does this requirement decide a list with a comment, a directive, or disabled text in the gap between the token in front of its opening brace and the brace." The alternative, leaving it, risks a test that changes output the maintainer was not asked about.
2. **The second qualifier bullet reads as a closed list (recommend "for any reason").** "A line break inside the declaration that the phase keeps — one behind a comment or a directive (FMT-BREAK-001), or a wrap that another requirement lays out…" does not name a line break inside a literal (member 12) or inside a `/* */` comment (member 13). The first sentence covers both, and 01-spec-author called the list open. Recommend "A declaration that stays over several lines, for whatever reason — such as …". No output differs between the two readings intended.
3. **The three contradicting tests are updated rather than duplicated** (`coverage-first.md`), each with `[Requirement("FMT-BREAK-024")]`. Member 3's assertion should state the collapsed result, not only the absence of a spaced list.

## Issue goals

- **"A" for the property** (the list stays on the name's line): kept. It matches answer B.
- **The note "the break behind the type is kept; its column is #953's question"** is stale: FMT-BREAK-056 joins a bare type-name wrap. Drop it. This changes no visible output.
- **The list of wraps that "still expand"** (`int⏎this[`, an explicit interface `.`, `this[⏎`, a modifier wrap) is stale. The phase joins those today, and the list follows (Premise). Drop them as cases. This changes no visible output.
- **The indexer recommendation "B"**: kept. Answer B makes it a principle.
- The issue has no "Done when" items.

## Architecture findings

_None._ The formatter and RH5408 will decide differently for a wrapped signature after the change. That is the P11 relation (the formatter does more), not two owners of one decision: RH5408-002's `Why:` ("a wrapped signature … cannot be on one line with the rest of the declaration") stays true for what RH5408 asks.

## Follow-up candidates

- 02-spec-author's two candidates stand: the wrapped indexer signature joined onto one line (the maintainer's wish), and RH5408 on a multi-line list behind a wrapped signature (P11 rule gap). For the second, every member of the class with a comment inside the signature is also reported by RH5104, so the follow-up should weigh whether a second diagnostic on that shape helps.
- _None_ besides those. A non-convergence I saw from `scripts/apply-fix.sh RH5104` on a fixture with 11 comments was the 10-iteration cap of the runner, not a defect: each member alone converges in 1 to 2 iterations.
