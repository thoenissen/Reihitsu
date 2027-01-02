Role: skeptic
Commit: 99fdc21
Verdict: proceed

The change is right as two rules; no requirement has to go. Before the questions reach the maintainer, three of the five need a correction (2, 3, 4), and one requirement text has already drifted from its twin (RH5126-004). No new output question.

How I ran it: neither rule exists, so every fix result below comes from the RH5118 fix on the same attribute lists, with the `)` moved to a line of its own so that RH5118 reports them. It calls the same layout with the same parts and the same guard (`ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, `MayLayOutAroundArguments`) that the draft names as its boundary. Formatter results come from `scripts/format.sh`, run twice, second pass unchanged. All fixtures compile (`scripts/compile-fixture.sh`), all fix results are the same under LF and CRLF. I did not repeat the spec author's prototype run of the spec examples.

## Premise

- Real. On `main` no rule reports the two inputs of the issue, and the formatter changes both (FMT-BREAK-012). The rules run on every attribute argument list in the IDE and the build; the fixes and the CLI reach the layout.
- No corpus hit in `src/` for either shape (`thoenissen/Scruffy` not searched by me) (`rg` for an attribute whose first line ends behind `(` or behind two arguments). That is expected, because `src/` is formatted. It does not count against the change: the maintainer asked for the rules.
- No conflict with SHARED-DIAG-010 (FC-013). The formatter's output is clean for both rules in every place I tried: a method, a lambda in a `for` header, in a tuple, and in an interpolation hole, with a raw string, a verbatim string, an interpolated string, an array with a comment, an array, a binary and a conditional expression, `typeof`, `nameof`, `sizeof`, a cast, and a parenthesized value as the first of two arguments. In the `for` header and the tuple, a list that cannot stand on one line gets one argument per line, so no shared line is left.
- FC-014 does not apply: FMT-BREAK-012, FMT-BREAK-013, and FMT-BREAK-059 own the layout.
- P11: the formatter changes two analyzer-clean shapes. `[A( // c⏎1, 2)]` is question 3. The column of a wrapped argument is the follow-up of `01-spec-author.md`.
- Premises of the open questions: 1, 2, and 5 hold. For 1, the existing tests pin that RH5101 and RH5102 report without a fix beside a syntax error and that RH5118, RH5124, and RH5125 stay silent. For 3, RH5038 reports the comment in all lists and `reihitsu-format` writes `1` and `2` on a line each. For 4, `NoRoom` becomes what the question shows.

## Mechanism and candidates

_N/A._

## Breaking inputs

The node is `AttributeArgumentListSyntax`; its parent is always `AttributeSyntax`. Each cell is for both rules unless it names one. "None found" means none for the new rules; the RH5118 and RH5125 tests pin the same cell for their own rule and serve as the pattern.

**Parents and form (FC-016, FC-027)**

- Attribute on an assembly, a type, a member, a parameter, a type parameter, a return value, an accessor, a lambda, a local function: none found. One test with data rows is enough; the analyzer does not read the target.
- Lambda in a `for` header, in a tuple, and in an interpolation hole, each once with a list that can stand on one line and once with a raw string as an argument. Observed: `for` header with `"""…""", 2` gives one argument per line, the tuple with `new[] { 1+2,⏎2 }, 3` gives `[A(new[] { 1+2, 2 }, 3)]`, the interpolation hole with `1, 2,⏎3` gives one argument per line. None found.
- Multi-line last token (raw string) and multi-line first argument; both are in the draft.

**What makes an argument span lines (RH5127)** — each as the first of two arguments, with the second one on its last line. All are reported; the fix differs by whether the line break is a join:

| First argument | The fix leaves |
|---|---|
| `int⏎.MaxValue`, `typeof(Dictionary<int,⏎string>)`, `typeof((int,⏎string))`, `nameof(⏎C)`, `(object)⏎1`, `new int[]⏎{ 1, 2 }` | one line |
| `1 +⏎2`, `true⏎? 1 : 2`, `new int[] { 1,⏎2 }`, a verbatim string, an interpolated verbatim string, a raw string | one argument per line, the argument's code kept |

The draft has the member access, the named argument's `=`, the array, `"a"+⏎"b"`, and the raw string. Add a type argument list or a cast, `new int[]⏎{ 1, 2 }`, and an interpolated string, whose line break stands in a text token and not in a string literal.

**Trivia in a gap (FC-003, FC-004, FC-005, FC-019, FC-020, FC-021)** — gaps: behind `(`, between argument and comma, between comma and argument, in front of `)`, in front of `(`, behind the attribute's name, behind `)`. Trivia: none, `/* */`, `/** */`, `//`, `///`, `#pragma`, `#if` with and without disabled text; on the line and on its own line. None found for the new rules. Cells worth a row of their own:

- `[A(1, /// c⏎2, 3)]`: the `///` comment carries the line break in its own text. RH5127 reports the list, because that line break separates the arguments (SHARED-BLANK-008); no fix.
- `[A(1, 2, /* c⏎d */ 3)]` is not reported, `[A(1, 2, /* c⏎d */ 3,⏎4)]` is.
- `[A(/* c */ 1, 2)]` is reported by neither rule; `[A(/* c */ 1, 2,⏎3)]` by RH5127 without a fix.
- A `#if` around the first argument: RH5126 stays silent, also in the build that compiles the argument.

**A comment or a directive inside an argument (SHARED-FIX-003, SHARED-FIX-010, SHARED-FIX-017)** — the class has two sides, and the draft's tests show one:

| Input | Fix |
|---|---|
| `new[]⏎{⏎1, // one⏎2⏎}, 3` with the comment as `//`, `/* */` on the line, `/** */`, on its own line, or over two lines | offered |
| the same with `#if X⏎2,⏎#endif⏎#pragma …` between the elements | offered; the disabled line keeps its columns |
| `new[] { 1, // one⏎2 }, 3`, first argument already behind `(` | offered; the comment's line does not change |
| the same with the first argument below `(` | withheld; the line with the comment is joined |
| `new[] { 1,⏎2 /* two */ }, 3` | withheld; the line with the comment is split |
| `[A(⏎1 + /* c */ 2)]`, `1 + // c⏎2`, `new[] // c⏎{…}` | withheld |
| `[A(1, new[]⏎{⏎1+2, // c⏎3⏎})]` at the column of `[` | withheld; formatting the argument changes the comment's line |

**What moves (FC-006, FC-007, FC-022)**

- An argument written far right (`[A(⏎` with `new[]` 19 columns in and its braces at 8) has no room: the fix formats it. This is the second way into `NoRoom`, and it is RH5126's; the draft shows RH5127's only.
- A raw string and an interpolated raw string without room, a verbatim string (keeps its columns). Observed as the formatter writes them.
- RH5124's shape `[A⏎(1, 2,⏎3)]`; the opening parenthesis keeps its place. In the draft for RH5126 and, with a comment, for RH5127.
- Both rules on one list: applying either fix first leaves the other rule silent.

**Two attributes in one list**

`[A(⏎1), A(4,⏎5)]`: the second attribute moves onto the joined line and its wrapped `5` keeps its column, so it no longer stands under `4`. Observed for RH5118:

```csharp
    [A(1), A(4,
           5)]
```

This is what "so does all code around the list" says, and the RH5118 and RH5125 fixes do it today. Pin it with one test per rule. It is rare by definition, because the shape rules report two attributes in one list (RH5514 on a method, run), and `reihitsu-format` splits them and aligns the argument (run).

**Elements (Picking the last element)** — one, two, three arguments; the shared line at the first, the middle, and the last pair. None found.

**Cost (FC-046)** — a list with many arguments, all on one line and one per line; many lists; lambdas with attributes nested in attribute arguments (does not compile, but is analyzed). Deciding whether an argument spans lines must not walk the tokens of nested lists once per level. `WrappedListAnalysisCostTests` is the place; RH5118 and RH5125 have a code-fix cost class each, registered in `CostTestCategoryTests`.

**Already pinned by shared tests:** title, message, rule-page heading, README row (`AnalyzerPackageMetadataTests`), and the resources (`AnalyzerResourcesTests`, `CodeFixResourcesTests`). No new test for question 5's texts.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: two new analyzers. RH5101, RH5102, RH5118, RH5124, RH5125 must stay |
| Code fix, Fix All | Must change: two new providers with Fix All. One diagnostic per list and rule, so no overlap |
| Formatter | Must stay. No node-level entry point changes, and the fix predicts no phase's decision |
| `Reihitsu.Core` | Behavior must stay. `SyntaxNodeUtilities.IsPartlyWrapped` compares start lines and gives a different answer for `}, 3)` and for `/* c⏎d */`, so RH5127 cannot use it. Its summary calls it "the one reading of a partly wrapped list for the rules that report one", which stops being true (FC-031) |
| `ConstructPartsCodeFixUtilities` | Behavior must stay. Its summaries name the rules that use it and have to name the new ones (FC-031) |
| Rule pages, package README | Changed by the draft. Title, message, and page agree |
| `.editorconfig`, `Reihitsu.sln`, resources | Must change, in the implementation |
| CLI, Playground | Not involved |

## Refuse option

- **No fix, diagnostics only.** Costs the two thin providers less, and no mechanism: layout, guard, and Fix All exist. Not recommended: both mistakes are plain code without comments, and the issue and the maintainer ask for the fix.
- **Withhold for a comment inside an argument** is option B of question 2. It costs nothing either way; the guards for A and B both exist (`MayLayOutAroundArguments`, and the whole-list check of RH5101 and RH5102).
- **Declare a comment or a directive between the parentheses of an attribute unsupported.** Span: from behind `(` through in front of `)`, except inside an argument. Not an option under `sdd/policy.md`: it deletes nothing. The formatter's case for a held first element (FMT-BREAK-012, third bullet) and the fix guard also serve calls and, for the first, parameters. Declared for all three kinds of lists it would delete that bullet, but it would refuse every file with a comment line above a call's first argument, which people commonly write. That is no shape of this run.
- Simpler option: _None._

## Output questions

No new one. Corrections to the questions of `02-spec-author.md` before they are asked:

- **Question 2, missing side of the boundary.** Option A reads as if a comment inside an argument never withholds the fix. It does when the fix joins or splits the comment's own line (SHARED-FIX-017, an unchanged requirement, so this is no choice). Add these two next to `First` and `Second`, and say under A that no fix is offered for them:

```csharp
class C
{
    [A(
        {|RH5126:new[] { 1, // one
                2 }|})]
    void FirstLine()
    {
    }

    [A{|RH5127:(new[] { 1,
               2 /* two */ }, 3)|}]
    void LastLine()
    {
    }
}
```

- **Question 2, no directive shown.** The heading names a directive, the examples hold none. Say under A that the same holds for a directive between the elements, and that code a false `#if` excludes keeps its columns. Observed:

```csharp
    [A(new[]
       {
           1,
#if X
            2,
#endif
#pragma warning disable CS0168
           3
       },
       4)]
```

- **Question 3, missing side of the boundary.** Option B also reports `Two` because its first argument stands below the comment. Show `[A(/* c */ 1, 2)]`, which has no line break and is reported neither under A nor under B; `reihitsu-format` keeps it on one line.
- **Question 4, option A is stated too narrowly.** "The code of an argument stays as written; only an argument that would land left of its line … is formatted" leaves out the line breaks that formatting joins. They are removed under A as well, as RH5126-004 and RH5127-004 say. Add one list whose output is the same under A and B apart from the spaces:

```csharp
    [A(
        {|RH5126:int
            .MaxValue|}, 1+2)]
```

  becomes `[A(int.MaxValue, 1+2)]` under A and `[A(int.MaxValue, 1 + 2)]` under B.

- **Questions 1 and 5** can be asked as they stand. I agree with the recommendation A of all five.

## Internal choices

- **RH5126-004 and RH5127-004 say different things about a `for` header and a tuple.** RH5127-004: the list stands on one line "when those requirements put it on one". RH5126-004: the further arguments stand "on that line in a place where the formatter joins every authored line break". With a raw string as the first of two arguments the list does not stand on one line there (observed, one argument per line). A later sentence of RH5126-004 rescues it, but the two should carry one wording. Recommended: RH5127's.
- **"Outside the text of a comment" and `///`.** RH5127-002 speaks of delimited comments only in its explanation; the opening words would also exclude the line break that ends a `///` comment, which Roslyn keeps in the comment's text. Recommended: say that it counts, by SHARED-BLANK-008.
- **"A string literal" in RH5127-002** should include an interpolated string. RH5127-001 already decides it, because the line break stands inside the argument.
- **A comment over two lines in front of an argument, `[A(1,⏎/* c⏎d */ 2)]`, not reported.** SHARED-COMMENT-012 would demand a report from a rule that judges whether a token starts its line. RH5127 judges shared lines, and RH5102 does not report the same call (run). I recommend keeping the draft.
- **Boundaries stated as lists (question 12 of the role).** None found. The fix's refusal is stated by its cause, the gap the fix lays out, and so is the multi-line condition.

## Issue goals

None to drop. One goal is exceeded: "mirroring RH5102" gives way to the maintainer's answer 2A, and the change doc says so. The issue's `params int[]` constructor became `params object[]` in the examples; nothing depends on it.

## Architecture findings

- **The guard and the layout of the fix are stated in several specs.** "A comment or a directive in a gap the fix lays out" stands in RH5118-004, RH5124-007, and RH5125-005, and the draft adds RH5126-005 and RH5127-005; the layout stands in RH5118-003 and RH5125-004 and is added twice more. The code has one owner for both. The two new copies have drifted already (first item of *Internal choices*). Within the run, one of the two new specs can state fix and guard and the other refer to it. Merging the older three is a cleanup for the deferred register.

## Follow-up candidates

None beyond the two of `01-spec-author.md`. I agree that both are for the register: no damage, no corpus hit.
