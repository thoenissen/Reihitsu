Role: skeptic
Commit: 8b507a7bf (production code as on `dedcf31`)
Verdict: output question

The rule and the formatter change can proceed. One stated output of the change doc contradicts an unchanged requirement and what the code does (question 1), and four statements of the draft need a correction that changes no output (*Internal choices*). No input of this role carried an intended fix or a hoped-for verdict.

## Premise

Real, and reachable by the repository's own callers.

- **Analyzer and its fix.** Any source file. No existing rule reports the missing space (SHARED-SPACING-001; I relied on `01-spec-author.md` for the 151-file sweep and did not repeat it).
- **Formatter, CLI.** `scripts/format.sh` leaves glued comments glued. 43 fixture files, each written once with every comment glued and once with one space on each side: 36 of 43 are formatted, 7 are refused in both forms. In the 36, the glued form keeps the missing space wherever no pair rule writes one.
- **The change does not disturb the layout.** For all 36, the output of the glued and of the spaced form is identical once spaces are ignored: same lines, blank lines, and wraps. No earlier phase reads whether a comment is glued, so inserting the space in the spacing phase gives a second pass nothing new to decide (FC-010, FC-012). The fixtures cover comments behind `;`, `{`, `}`, `)`, `=>`, labels, list elements, chain links, `else`, `try`/`catch`/`finally`, member heads, enum members, usings, and namespaces.
- **Severity: low.** The shape is rare: a text search of `src/` and of `thoenissen/Scruffy` (cloned at its current head) finds no comment that touches code; the search skipped lines that hold a string literal. RH5104 already reports nearly every such comment. The maintainer asked for the rule, so rarity does not decide whether it is made; it decides how much machinery it may bring (*Refuse option*).

## Mechanism and candidates

_N/A as a bug._ The dispatch that decides the outputs is the ordered rule list of `SpacingPolicy` (34 `ISpacingRule` types), applied by `HorizontalSpacingRewriter`.

**The boundary of SHARED-TOUCH-003 is complete for what I probed.** One file with about 170 constructs, one probed gap each, was formatted twice: once with the probed gap empty, once with one space. A gap whose two outputs differ is one the formatter leaves to the author. These are all of them:

| Gap that keeps the author's spacing | Draft |
|---|---|
| `delegate *`, `int *`, `int* *`; `class ?`; `P (1, 2)` as a pattern; `~ K` | SHARED-TOUCH-003 |
| `L1 :`, `case 1 :`, `case (2) :`, `case int z when (z > 1) :`, `default :` | SHARED-TOUCH-003 |
| `{ a}`, `{a }`, `{a :N2}`, `{a,5 }`, `{a,5 :N2}`, `{(a) }` | SHARED-TOUCH-003 |
| `(int) b`, `(int) -b`, `(int) (b)` | SHARED-TOUCH-003, not an exception |
| `- -a` | SHARED-TOUCH-002, recorded as decision 3 |

Every other probed gap has one output. The tight ones all have a row in SHARED-TOUCH-002; the spaced ones are no exceptions. One tight-looking token is spaced and is not named in the draft: the `[` of `stackalloc []` (*Internal choices*, 3).

Not probed: a range next to a dot (`1.. .5`, `1.. ..2`), which FMT-SPACE-040 itself calls input that does not compile.

## Breaking inputs

Failure classes that can reach the change: FC-001, FC-002, FC-003, FC-007, FC-008, FC-010, FC-012, FC-013, FC-015, FC-016, FC-019, FC-021, FC-022, FC-026, FC-027, FC-028, FC-030, FC-046.

A rule/fix cell has no existing test, because RH6025 does not exist: "none found" throughout. The `Existing test` column is about the formatter. Classes are under `tests/Reihitsu.Formatter.Test/`.

| # | Input | Expected | Surface | Existing test |
|---|---|---|---|---|
| 1 | Every row of the two tables SHARED-TOUCH-002/003, on the exempt and on the other side | as the tables say | all | `OpeningBracketCommentSpacingTests` pins behind `(`, `[`, `<`, `->` and the closing brackets; rest none found |
| 2 | `stackalloc/* c */[] { 1 }`; `new/* c */[] { 1 }`; `stackalloc int/* c */[3]` | `stackalloc /* c */ [] { 1 }`; `new /* c */[] { 1 }`; `stackalloc int /* c */[3]` | rule, fix (formatter refuses the first: `a comment or directive between stackalloc and what follows it`) | none found |
| 3 | `v is [1,/* c */../* d */]`; `v is [/* c */..]`; `[/* c */.. v/* d */]` | `[1, /* c */ .. /* d */]`; `[/* c */ ..]`; `[/* c */ .. v /* d */]` | all | none found |
| 4 | `for (;;/* c */)` | `for (;; /* c */)`: a `;` is exempt only in front | rule, fix (formatter refuses: `a comment or directive behind a ; of a for header`) | none found |
| 5 | `L:⏎/* c */;` and `K: /* a⏎b */;` | `/* c */ ;` and `b */ ;`. Today the first stays `/* c */;` in both passes | all | `LabelColonSpacingTests` pins the gap on one line only |
| 6 | `new Dictionary<int, int> {/* c */[1] = 2 }` | rule: `{ /* c */ [1]`; formatter: `{ /* c */`, `[1]` on its own line | all | none found |
| 7 | `typeof(int[,   // c⏎])` and `typeof(int[,// c⏎])` | the first stays, the second becomes `[, // c` | formatter | none found |
| 8 | Two and three comments in a gap: `b;/* one *//* two */`, `b;/* one */// two`, `a/* 1 *//* 2 *//* 3 */+ b` | only the outer sides change; the middle comment is not reported | all | `RightCarriedDocumentationCommentSpacingTests.WhitespaceBetweenTheCommentsOfBothTokensIsKept` (whitespace only) |
| 9 | Empty comment `a = b;/**/` | reported, one space; not taken for a `/** */` comment | all | none found |
| 10 | A `/** */` comment carried by the right token: `a/** c */+b`, `M(/** c */a, b)`, `a = v[/** c */a]`, `M(a, b);/** c */a = b;` | `a /** c */ + b`; in the others the formatter puts the comment on its own line today and then has to write `/** c */ a` | all | the class above pins `+` behind the comment, not the space in front of it |
| 11 | Ownership (SHARED-COMMENT-001): `/** c */int _b;`, `///` behind an enum comma, `[A]/** c */int _b;`, `public/** c */int _b;`, `/** a */⏎// n⏎/** b */int _b;`, a `/** */` in front of a local function, an accessor, a statement, and behind the last member | only a comment that documents a declaration is unreported and unchanged | all | none found |
| 12 | Row 11 with documentation comments not parsed (`DocumentationMode.None`) | same diagnostics | rule | none found |
| 13 | A run of `///` lines that starts behind code, `M(a);/// one⏎/// two` | the first line only (SHARED-COMMENT-003) | rule, fix | none found |
| 14 | Holes of `$""`, `$@""` over two lines, `$""" """`, and `$$""" """`; comment-looking text outside the hole (`$"{a}/* c */"`, `"x;// c"`) | holes as SHARED-TOUCH-003; text untouched | all | `InterpolationAlignmentSpacingReproTests` for the comma |
| 15 | First thing and last thing in the file: `/* c */class C`, `}/* c */` and `}// c` with and without a final line break | the side with code only | all | none found |
| 16 | `a/* c */+/* d */b`, the same line twice in a file, and `a/* c */+ b;` with identical tokens (FC-026) | each comment once; Fix All equals the single fixes | fix | none found |
| 17 | A line that the inserted space makes exactly as long as the maximum, and one longer | stays; is wrapped, second pass unchanged | formatter | `OpeningBracketCommentSpacingTests.CallThatTheSpaceMakes…` pins it for the space behind a comment |
| 18 | `#region R// r`, `#endif// c`, a comment above and below `#if false` text | unchanged, not reported | all | none found |
| 19 | A file the formatter refuses, and one with a syntax error elsewhere | the fix still works (RH6025-004) | fix | none found |
| 20 | A long list with a glued comment at each element, and a glued comment at the first token of a deep left-nested chain (FC-046) | time linear in the axis | rule, fix | none found |

LF and CRLF for every fix cell.

**Existing tests whose expected value changes** (found by search, not complete): `Regression/Spacing/HorizontalSpacingRequirementTests.cs:30` (`M(a);// tight`), `Regression/Spacing/OpeningBracketCommentSpacingTests.cs:222`, `Regression/Spacing/InterpolationAlignmentSpacingReproTests.cs:380`, its `CommentBeforeAlignmentCommaStaysUnchanged`, `Unit/HorizontalSpacing/SameLineGapRulePhaseTests.cs:181`, `Unit/StructuralTransforms/StructuralTransformSeparatorTests.cs:496` if it runs the whole pipeline, and the `K {q/** one` cases of `HoleAnchorInStatementColumnAlignmentTests` and `LambdaHoleAnchorInStatementColumnAlignmentTests`, where the space may also move the aligned lines by one column (not run). **Must stay:** `Unit/ReihitsuFormatterUsingDirectivesTests.cs:75` (`using System/* x */.IO;`), because organizing usings runs no spacing phase.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: RH6025 new. RH6001 to RH6024 must stay |
| Code fix, Fix All | Must change: new, text insertion only |
| Formatter, `HorizontalSpacing` | Must change |
| Every other formatter phase | Must stay; the 36 fixture pairs show that none reads the missing space |
| Node-level entry points of `ReihitsuFormatter` | Question 1: must stay under option A, must change under option B |
| `Reihitsu.Core` | Must change: the shared decision has to be there, because `Reihitsu.Analyzer` and `Reihitsu.Formatter` share only that project (*Architecture findings*) |
| Precheck | Must stay |
| Rule page, package README | Written |
| `Reihitsu.sln` (rule-page list, line 274 for RH6024), `.editorconfig` (line 447), `RuleSeverityTests` (line 136), analyzer and code-fix resources | Must change; none is in the diff or named in `02-spec-author.md` |
| CLI options, Playground, `RegionFormattingPhase`, `OrganizeUsingDirectivesInDocumentAsync` | Not involved |

## Refuse option

- **Formatter leaves every glued comment as written, the rule reports it.** Saves the whole formatter part. Not possible as it stands: RH6025 is a layout rule, so SHARED-DIAG-010 forbids it to report what the formatter keeps, and CLI users would keep the diagnostics (FC-013, FC-014).
- **Refuse the rare half: handle only a comment behind code that ends its line (`x;// c`).** This is the only glued form people plausibly write. It would drop both exception tables and SHARED-TOUCH-004, since almost only `(`, `[`, `<`, and `{` stand in front of such a comment without a space. It contradicts the issue's own examples and answers 1 to 6, so I name it and do not recommend it.
- **Cost of the change as drafted.** One shared decision with about 15 token cases, one analyzer, one fix, and one insertion step in the formatter. All of it implements the issue's own fix, so escalation 9 does not apply. Each case is a check of a token's kind and its parent, which is a cheap check in the sense of *Special cases do not grow the source*.
- **Declaring a shape unsupported** is no option here: a glued comment makes no existing special case unnecessary, and a shape that deletes nothing is not declared.

## Output questions

### 1 · Every code fix that formats code — a glued comment directly behind the code the fix changes

Shown for RH3202 · Expression-style methods should not be used, whose fix turns the method into a block body.

Input:

```csharp
class C
{
    /* b */int N(int a) => Offset(a/* c */);// d

    static int Offset(int value)
    {
        return value;
    }
}
```

Before (`main`), the fix for `N` writes:

```csharp
class C
{
    /* b */int N(int a)
    {
        return Offset(a/* c */);
    }// d

    static int Offset(int value)
    {
        return value;
    }
}
```

After, A (recommended) — the fix adds the space inside the code it changes only; `// d` stays glued, and the new rule keeps reporting it with its own fix, as it did before:

```csharp
class C
{
    /* b */int N(int a)
    {
        return Offset(a /* c */);
    }// d

    static int Offset(int value)
    {
        return value;
    }
}
```

After, B — the fix also adds the space in front of a comment behind the changed code:

```csharp
class C
{
    /* b */int N(int a)
    {
        return Offset(a /* c */);
    } // d

    static int Offset(int value)
    {
        return value;
    }
}
```

`/* b */`, in front of the changed code, stays glued in both options. Formatting the whole file writes all three spaces in both options. The same choice applies to every fix that formats the code it changes, such as those of RH5111, RH5403, and RH7101.

Why A: a fix leaves a comment behind the code it changes exactly as the author wrote it, and that comment has its own diagnostic and its own fix.

**For the lead.** The change doc states B's output (*Code fixes that format code*, `` `} // d` ``), and `02-spec-author.md` says it is derived, not run. FMT-PIPE-010, unchanged by the diff, demands A: both entry points MUST keep the target's trailing trivia, and whitespace in front of a comment stays. Against it stands the main statement of SHARED-FIX-007, that formatting the result changes nothing in the changed code; that is why I put it as a question. Evidence that the entry points write the document's trivia back:

- `WriteBackTrailingTrivia` in `ReihitsuFormatter.cs`, and the same step in the context entry point.
- `scripts/apply-fix.sh RH3202` on `/* b */int N(int a) => Offset(a  /* c */);  /* d */` (two spaces each) gives `return Offset(a /* c */);` and `}  /* d */`, under LF and CRLF: inside is formatted, behind is not.
- `apply-fix.sh RH5111`, `RH7101`, and `RH5403` leave `= 1;// f`, `_y;// e`, and `}// w` glued.

On A, the change doc's RH3202 row needs `}// d`, and its sentence "every other fix that formats code with such a comment changes the same way" needs the boundary. On B, FMT-PIPE-010 and FMT-PIPE-029 change too.

The other open question, the texts of RH6025 (`02-spec-author.md`, question 1), is well put; I support its option A.

## Internal choices

1. **FMT-SPACE-008, the new paragraph.** "When a comment stands behind such a comma on the comma's line … exactly one space between the comma and the comment" also covers `typeof(int[,   // c⏎])`, where FMT-SPACE-001 keeps the three spaces, as `scripts/format.sh` does today for this comma and for `M(a,   // c⏎b)`. Answer 6C treats the comma like that of an argument list, so the spaces stay. Limit the paragraph to a gap on one line. Otherwise two requirements contradict each other.
2. **RH6025-004, its `Why:`.** "An inserted space cannot change what the code means" is false. Run with SDK 11.0.101: for `P(a/* c */+ b)` with a `[CallerArgumentExpression]` parameter, the captured string changes from `a/* c */+ b` to `a /* c */ + b`. Every spacing fix and the formatter have the same effect, so I recommend no withholding, only a sentence that does not claim more, such as "an inserted space cannot change how the code is parsed".
3. **SHARED-TOUCH-002, "A bracket that belongs to nothing in front of it".** This states the boundary as a list and by a reason that `stackalloc []` does not fit: its `[` belongs to the `stackalloc`, yet takes a space (FMT-SPACE-024, FMT-SPACE-043). The cause the code decides by is that no requirement removes the space in front of that bracket. Restate it so. The list also leaves out the `[` of an element initializer (`{ [1] = 2 }`), the `(` of `var (a, b)`, and that of a positional pattern without a type; the cause covers all of them with the output the draft intends.
4. **SHARED-TOUCH-002, the empty statement behind a label.** The bullet cites FMT-SPACE-042, which decides only a gap on one line. For `L:⏎/* c */;`, no requirement asks for the space next to code. The maintainer's answer 2 excepts this `;` without a condition, so the output is `/* c */ ;`. Say that the line does not matter.
5. **A comment that starts with `/***` in front of a declaration**, `/*** n ***/int _b;`. The compiler reads it as an ordinary comment, so SHARED-COMMENT-001 has it reported and spaced. `CommentPositionUtilities.IsOrdinaryComment` takes it for documentation by its text, so a rule built on that helper would miss it while the formatter, which reads the trivia kind, would space it. The disagreement is a known deferred cleanup (`squad/deferred/documentation-comment-text-rule-copies.md`, `three-star-comment-taken-for-documentation.md`). I recommend that both new surfaces read the parsed kind where the tree is parsed, and that this run adds a sighting.

## Issue goals

- **"The fix corrects each in one application; the formatter gives the same output"** — keep, with the change doc's existing limits: the formatter refuses `M(a, b)/* c */;` and most operator gaps, and its output can differ from the fix's in whitespace that was already there.
- **"The two exceptions, which the fix and the formatter leave as written"** — adjust: the exempt side is never reported, but the formatter still removes an existing space in front of a `,` (`M(a /* c */ , b)` becomes `M(a /* c */, b)`). Unchanged from today, so no visible output changes.
- **"The open pull request #2445"** — stale, merged; already noted in `00-lead.md`.

I would drop no goal.

## Architecture findings

**Which token takes no space on which side would be decided in two places (FC-015).** The formatter decides it in private predicates of its spacing rules: `NoSpaceSpacingRule` (closing brackets, type-list `<` and `>`, `?`, member access, unary operators), `ArgumentListSpacingRule`, `KeywordParenthesisSpacingRule`, `OpeningBracketSpacingRule` with `JoinedGapUtilities`, `NameColonSpacingRule`, `AttributeTargetColonSpacingRule`, `AliasQualifierSpacingRule`, and `RangeOperatorSpacingRule`. All of these are internal to `Reihitsu.Formatter`, which `Reihitsu.Analyzer` does not reference. SHARED-TOUCH-002 defines its exceptions as exactly these facts, so a shared decision in `Reihitsu.Core` written next to them is a second copy. When a spacing rule later gains or loses a token, the copy keeps the old answer, and the formatter then writes or removes a space that RH6025 judges differently.

- The spec has one statement (the table points at the FMT-SPACE requirements), so the duplicate is in the code only.
- Options for the lead: the token predicates move to `Reihitsu.Core` and the formatter's rules read them there; or the copy is accepted and a test pins the agreement for every row of the two tables. The first is the structure the spec describes. It touches the listed rules without changing an output.

**Whether a `/** */` or `///` comment documents a declaration has the same problem.** SHARED-COMMENT-001 is decided by `CommentPositionUtilities` in `Reihitsu.Analyzer`, which the formatter cannot reach, and FMT-SPACE-046 now needs that decision in the formatter. The formatter's own check, in `DocumentationCommentUtilities` in `Reihitsu.Core`, answers another question: it moves `/** c */a = b;` onto its own line as documentation of the statement, while SHARED-COMMENT-001 calls that comment ordinary. Using it for FMT-SPACE-046 would leave `/** c */a = b;` glued and RH6025 reporting formatted code.

## Follow-up candidates

_None._
