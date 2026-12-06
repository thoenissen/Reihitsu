Role: skeptic
Commit: f918c52
Verdict: #1889: proceed (spec draft needs two corrections first); #2123: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Fixtures were under `/tmp/skp/` and are deleted. "main" below is today's code at f918c52, whose production code matches `main`.

## thoenissen/Reihitsu#1889

### Premise

The premise is real, and a caller reaches it. The CLI and whole-document formatting reach every indexer, and RH5419's fix, RH5417, and RH5110 format whole indexers. Evidence:

- `scripts/format.sh` on the issue's input (`int this[byte a,⏎             byte b] => a;` in `internal class Example`) returns it unchanged, apart from adding the final newline.
- `scripts/apply-fix.sh RH5419` on that formatted output reports and fixes it: `2 fixed` (LF and CRLF). The diagnostic survives formatting, as the issue says.
- `LineBreakListRewriter.VisitBracketedParameterList` decides the layout. It runs `CollapseFirstElementToSameLine`, `CollapseSeparatorsToPreviousElementLine`, `CollapseCloseParenToParameterLine`, and `EnsureParametersOnSeparateLines`, the same sequence as `VisitParameterList`. Nothing in it joins a list.

The issue's severity is right: this is a formatter-and-rule disagreement that `SHARED-DIAG-010` had to record as an exception. One part of the issue's argument fails, though. It says "the SHARED-DIAG-010 exception goes away", but it does not fully go away (*Issue goals*).

### Mechanism and candidates

_N/A_ (behavior change). Dispatch: `BracketedParameterListSyntax` has exactly one parent in Roslyn, `IndexerDeclarationSyntax`. The candidate declarations are the indexer's possible containers and forms:

- containers: class, struct, record, record struct, interface, nested type, and an **extension block**;
- forms: **partial** indexers, explicit interface implementations, abstract indexers;
- body: an expression body, or an accessor list with or without accessor bodies.

`scripts/compile-fixture.sh` compiles both bold shapes with Roslyn 5.12:

```csharp
static class E
{
    extension(string s)
    {
        public int this[int a,
                        int b] => a;
    }
}

partial class P
{
    public partial int this[int a,
                            int b] { get; }

    public partial int this[int a,
                            int b] { get => a; }
}
```

On main, `format.sh` keeps both lists one parameter per line. RH5419 reports and fixes the extension-block indexer (`apply-fix.sh RH5419`: 2 fixed).

### Breaking inputs

Failure classes that reach the change:

- FC-001, FC-003, FC-004, FC-005, FC-019, FC-020, FC-021: the guard and the joined gaps.
- FC-010: idempotency, CRLF.
- FC-013: RH5419 against the formatter.
- FC-016, FC-027: siblings and parents.
- FC-024: partial members and explicit interface implementations.
- FC-028: entry points.
- FC-032: fix results flip because fixes delegate to the formatter.

Matrices: *Trivia in a gap* and *Parents of the handled node*. *Both sides of a removed token* does not apply, because no token is removed.

**Defect class A: the spanning judgment that FMT-BREAK-058 prescribes breaks FMT-PIPE-004.** FMT-BREAK-058 judges a parameter as spanning lines "as FMT-BREAK-012 judges it", which counts only the joins of FMT-BREAK-015 and FMT-BREAK-016. Other gaps inside a parameter are joined in the same pass by other owners. Main shows this on these inputs: the list is judged multi-line and split one parameter per line, while the parameter itself ends up on one line.

Fixture (`format.sh`, compiles):

```csharp
class C
{
    int this[byte a, byte b = byte
                 .MaxValue] => 1;

    int this[[A]
             ushort a, ushort b] => 1;

    int this[byte a, string b = nameof(System
                 .String)] => 1;

    int this[sbyte a, [A]
                 [B]
                 int b] => 1;

    int this[ulong a, [A] [B]
                 int b] => 1;

    int this[decimal a, int b = 1, int c = int
                 .MaxValue] => 1;
}
```

Main output (a second `format.sh` run changes 0 files):

```csharp
    int this[byte a,
             byte b = byte.MaxValue] => 1;

    int this[[A] ushort a,
             ushort b] => 1;

    int this[byte a,
             string b = nameof(System.String)] => 1;

    int this[sbyte a,
             [A, B] int b] => 1;

    int this[ulong a,
             [A, B] int b] => 1;

    int this[decimal a,
             int b = 1,
             int c = int.MaxValue] => 1;
```

Read literally, FMT-BREAK-058 keeps each of these lists one parameter per line in pass 1. In pass 2 no parameter spans lines any more, so FMT-BREAK-058 joins the list. That is a two-pass result, which FMT-PIPE-004 forbids.

The class has two axes:

- **What joins the gap inside the parameter:**
  - a member-access link in a default value (`byte⏎.MaxValue`, also inside `nameof(…)`): **fails**;
  - an attribute list in front of the parameter, alone or merged (`[A]⏎ushort a`, `[A]⏎[B]⏎int b`, `[A] [B]⏎int b`): **fails**.
- **Position of the parameter:** first, middle, or last. Covered by `[[A]⏎ushort a, …]`, `…, int c = int⏎.MaxValue`, and `…, byte b = byte⏎.MaxValue`.

These members hold, because main already judges them joined in pass 1 and keeps the list on one line:

- `System⏎.String b` (a name's `.`)
- `int⏎[] b`
- `int b = -⏎1`
- `default(System.⏎String)`
- `(int)⏎1L`
- `params⏎uint[] b`
- `in⏎int b`
- `nameof(⏎String)`
- `long b =⏎1`
- `Dictionary<int,⏎int> b`
- `uint⏎a`

These members also hold, because the parameter still spans lines after the phase, so the list stays split and is stable:

- `System⏎.Int32⏎.MaxValue` (output `System.Int32⏎.MaxValue`)
- `(int x,⏎int y) b`
- `[A,⏎B] int b`
- `1 +⏎2`
- `true ?⏎1 : 2`
- `"x" +⏎"y"`
- a multi-line raw string

The existing index-list join (FMT-BREAK-014) already decides this class in one pass. `int Q(int[,] m) => m[1, int⏎.MaxValue];` becomes `m[1, int.MaxValue]` in one pass, and a second pass changes nothing.

The members are rare: a wrapped member access in a default value, and an attribute list on its own line in front of an indexer parameter. Even so, they are a safety rail (idempotency) that the spec as drafted would demand. *Internal choices* gives the correction.

**Candidate inputs for the test implementer** (formatter: full pipeline with the second-pass check, LF and CRLF):

1. The six fixture lists above. Expected output: each joined in one pass, for example `int this[byte a, byte b = byte.MaxValue] => 1;` and `int this[[A] ushort a, ushort b] => 1;`. None found.
2. Stable split lists whose parameter still spans lines: `int b = 1 +⏎2`, `true ?⏎1 : 2`, `System⏎.Int32⏎.MaxValue`, `(int x,⏎int y) b`, `[A,⏎B] int b`. Expected: today's output, shown above. The raw string case is pinned by `IndexerParameterListLayoutTests.MultiLineParameterSplitsIndexerParameterList`; the others: none found.
3. Wraps judged joined: `uint⏎a` is pinned by `IndexerParameterListLayoutTests.WrapInsideIndexerParameterIsJoined`, and `int b =⏎1` by `WrappedIndexerParameterDefaultIsJoined`. Both currently pin a list that main keeps on one line. A list wrapped between parameters that also holds such a wrap appears in FMT-BREAK-058 example 2 (`uint⏎a`). For `long b =⏎1` in a list wrapped between parameters: none found.
4. *Trivia in a gap* (the guard). Trivia: none, `/* */`, `/** */`, `#if`/`#else`/`#endif` with disabled text, `#pragma`. Line: same line, own line, end-of-line `//`. Position: behind `[`, behind a comma, in front of a comma, in front of `]`, inside a parameter. Every cell inside the brackets must keep main's output.
   - Main output for the cells beyond the spec examples (`format.sh`):
     - `int this[ /** d */ int a,⏎int b]` becomes `int this[⏎/** d */ int a,⏎int b]`, with `/** d */` moved to its own line;
     - `#pragma warning disable` between the parameters stays as written;
     - `// own line` between the parameters gains a blank line in front of it;
     - `byte b /* c */]` stays;
     - `sbyte a, /* c */⏎sbyte b` stays.
   - Some cells never reach the phase, because the precheck refuses the document: a comment between an element and a comma on a later line (FMT-UNSUP-009), and one behind a parameter's `=` (FMT-UNSUP-020).
   - The spec examples cover `//` behind a comma, `/* */` in front of a comma, and `#if`/`#else`. Existing tests: `IndexerParameterListLayoutTests.CommentBehindIndexerParameterKeepsCommaOnItsLine` and the RH5419 `VerifyFixIsWithheldFor…InsideTheParameterList…` tests pin the fix side only. For the formatter side of the other cells: none found.
5. Trivia outside the brackets must not block the join. All compile and are unchanged on main; the outputs named below are derived from FMT-BREAK-058, since the change is not built yet:
   - `int this[int a,⏎int b] // c⏎{ get => a; }` gives `int this[int a, int b] // c`;
   - `int this[long a,⏎long b] /* c */ { get => 1; }`;
   - `int this // c⏎[short a,⏎short b] => 1;` gives `int this // c⏎    [short a, short b] => 1;`, with the `[` still on its own line;
   - `int this⏎#if DEBUG⏎[byte a,⏎byte b] => 1;⏎#else⏎[byte a, byte b] => 2;⏎#endif`: the active list is joined.
   - Only `this /* c */ [` is in the spec examples. For the rest: none found.
6. Blank lines: behind `[`, between parameters, and in front of `]`. They go with the join (FMT-BREAK-030). Blank lines between parameters are in FMT-BREAK-058 example 1. For the others: none found.
7. Parents and forms: an extension-block indexer and the two partial indexer parts (fixture above), a record struct, a nested type, an abstract indexer. Expected: joined. None found.
8. Parameter lists that are not joined: the interface and class method in FMT-BREAK-058 example 1. A constructor, delegate, operator, local function, primary constructor, or lambda list is decided by the unchanged `VisitParameterList` and pinned by the existing FMT-BREAK-011 and FMT-BREAK-012 tests.
9. Entry points (FC-028): the same wrapped indexer through whole-document formatting, `FormatNode` (the check RH5419's fix runs), and `FormatNodeInDocumentAsync` (RH5417 and RH5110). The change doc's fix results serve as seeds.
10. RH5419 against the formatter (FC-013): every expression-bodied indexer the formatter now joins must no longer be reported. The test to update is `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedFormatterTests.VerifyFormatterKeepsAReportedParameterListOnSeveralLines`. A comment-held list stays reported; see *Internal choices* for the spanning-parameter list.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (`LineBreakListRewriter.VisitBracketedParameterList`) | Must change |
| `IndentationPhase` (`ArgumentAlignmentContributor`, bracketed case) | Must stay: it still aligns lists that a comment or a spanning parameter keeps split |
| `Reihitsu.Core` | Not involved: `SyntaxNodeUtilities.InteriorContainsCommentOrDirective` already is the whole-list guard the spec describes (the node's span, so not the `[`'s leading or the `]`'s trailing trivia) |
| RH5419 analyzer | Must stay |
| RH5419 code fix | Must stay under the recommended option; see *Internal choices* and *Architecture findings* |
| RH5417 and RH5110 code fixes | Code must stay; their results change through the formatter (FC-032), as the change doc lists |
| Other code fixes | Not involved. Spot checks of the spec author's sweep: RH5113 registers no indexer; RH5404 formats type declarations, which hold no wrapped member while they are on one line; the attribute-placement base calls `FormatMemberOnLinesOfItsOwnAsync` with an identity callback; RH5105 to RH5109 register `SyntaxKind.ParameterList` only; RH5035 already covers `BracketedParameterListSyntax` |
| Fix All | Not involved |
| CLI | Not involved (it formats through the formatter) |
| Rule pages | Not involved |
| Specs | Must change (drafted), with the corrections under *Internal choices* |
| Tests | Must change: the stale formatter regression tests listed in `02-spec-author.md`, plus the RH5419 formatter test above |

### Refuse option

- **Refusing** means the formatter leaves a wrapped indexer list as written, which is option D of the run's first question. The maintainer rejected it (answer 1A), and the input class is not rare: wrapped indexer signatures are ordinary code.
- **Cost of the requested change.** The phase already joins three kinds of bracketed and angle-bracket lists with a guard of the same scope:
  - `CollapseBracketedArgumentsToSingleLine` and `CollapseAngleBracketListToSingleLine`, both through `CanSafelyCollapseInteriorList`, which uses `InteriorContainsCommentOrDirective` and judges an element after attribute formatting;
  - that judgment already decides defect class A in one pass for index lists.

  No new type and no new mechanism is needed. This is an existing helper, named as question 7 asks, not a design.
- **Declaring a shape unsupported (escalation 10)** is an option and has to be named: "a comment, a directive, or disabled text inside an indexer's bracketed parameter list that spans lines". It spans the trivia of the tokens from the `[` through the `]`, except the `[`'s leading trivia and the `]`'s trailing trivia, and it excepts a list that stands on one line.
  - It would delete only RH5419's `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList` and the narrowed RH5419 sentence of SHARED-DIAG-010.
  - The new join's guard lives in a helper that also serves index lists and angle-bracket lists, so the guard stays.
  - It would refuse whole files for code like `int this[int a, // first⏎int b]`. That is rare (RH5035 reports it), but a file-level refusal is heavier than the one-call guard it saves.
  - Recommendation: do not declare.
- **Simpler option:** none beyond the existing helper.

### Output questions

_None._ The case defect class A is about does not put a visible output in question. FMT-PIPE-004 (unchanged) and the maintainer's answer 1A together leave one output: the list joined in one pass. A split in pass 1 is joined in pass 2, so no reading that keeps it split is stable.

### Internal choices

1. **Correct FMT-BREAK-058's spanning judgment (defect class A).** A parameter keeps the list split only when it still spans lines once the phase has joined the gaps inside it. Those gaps include a member-access link and the line break behind a parameter's attribute lists, not only the joins of FMT-BREAK-015 and FMT-BREAK-016. The change-doc bullet ("judged as FMT-BREAK-012 judges a list element, after the wraps that FMT-BREAK-015 and FMT-BREAK-016 join") needs the same correction.
   - Consequence: the six fixture lists above join in one pass, and the spec example `uint⏎a` is unaffected.
   - Alternative: keep the wording. A test that pins it fails its own second-pass check.
   - Recommendation: correct it. Nothing visible is in question beyond what FMT-PIPE-004 already forces.
2. **The draft overstates what RH5419's fix shares with the formatter.** Today the fix joins every line break between `[` and `]` (`JoinParameterList`), including the line breaks inside a parameter that spans lines. It is withheld only for a comment, a directive, or disabled text (RH5419-004) or when the formatted indexer is still not on one line. `apply-fix.sh RH5419` on main, LF and CRLF, `8 fixed`:

   ```csharp
   int this[int a,
            int b = 1 +
                    2] => a;
   ```
   gives `int this[int a, int b = 1 + 2] => a;`. Under answer 2A the formatter keeps this list split. Likewise:
   - `short b = true⏎? 1⏎: 2` becomes `int this[short a, short b = true ? 1 : 2] => 1;`;
   - `[A(1,⏎2)] sbyte a,⏎sbyte b` becomes `int this[[A(1, 2)] sbyte a, sbyte b] => 1;`;
   - `byte b = byte⏎.MaxValue` becomes `int this[byte a, byte b = byte.MaxValue] => 1;`.

   Four draft statements are wrong for these lists:
   - SHARED-DIAG-010: "its fix is withheld there (RH5419-004)" for a list that "a parameter that spans lines" keeps split;
   - the SHARED-DIAG-010 `Why`: "there neither the formatter nor the fix can join the list without … splitting a parameter";
   - RH5419-003's new `Why`: "the fix joins the parameter list as the formatter joins it (FMT-BREAK-058)";
   - the change doc's *The guard covers the whole list*: "the formatter, RH5419, and its fix agree on which lists can be joined". This holds for the comment guard, not for the spanning-parameter boundary.

   Options:
   - **(a) Recommended.** Correct the four statements to what the unchanged RH5419-003 and RH5419-004 demand: the fix also joins a list whose parameter spans lines, where the formatter keeps it split. No visible output changes.
   - **(b)** Make the drafted text true: the fix stops joining by itself and is withheld for such lists. That changes RH5419-003 and RH5419-004 and withholds a fix that is offered today, for a rare class. Because it narrows a fix for a rare class, `maintainer.md` makes it the lead's decision, not an output question. It is the structural option under *Architecture findings*.
3. **Name every container in FMT-BREAK-058.** Its "wherever it is declared" list (class, struct, record, interface, explicit interface implementation) leaves out extension blocks and partial indexers, which compile and reach the phase. Recommendation: add them, or state the list as open. No visible difference: the rewriter does not look at the parent.
4. Agree with the spec author: whole-list guard, one change doc, no rule-page change, `formatter-architecture.md` unchanged.

### Issue goals

- "The SHARED-DIAG-010 exception goes away": change it to "narrows", as the draft does. Removing it entirely would mean RH5419 stops reporting comment-held and spanning-parameter lists, a diagnostic change nobody asked for. Keeping the narrowed exception changes no visible output.
- "A joined list would apply only where the indexer has an expression body" (*Alternatives Considered*): superseded by answer 1A. The maintainer decided it.
- The other goals stand. The issue's "Before" and its reachability claim are accurate (*Premise*).

### Architecture findings

**RH5419's code fix and `LineBreakPhase` both own the decision to join an indexer's bracketed parameter list.** The change introduces this. Before it, only the fix joined; after it, the phase joins as well, with a different boundary for a parameter that spans lines. Input showing the difference: `int this[int a,⏎int b = 1 +⏎2] => a;`. The phase keeps it split under answer 2A; the fix gives `int this[int a, int b = 1 + 2] => a;` (*Internal choices* 2).

The two components also state the same rule in two places: `JoinParameterList` with its own guard `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`, and FMT-BREAK-058 with `InteriorContainsCommentOrDirective`. The two guards have the same scope today.

`findings.md` treats an analyzer-and-formatter disagreement (FC-013) as an ordinary finding, and SHARED-DIAG-010 records the RH5419 exception. What makes this more is that the fix replays a decision the phase now owns.

- The narrow handling is *Internal choices* 2(a), with the structural change filed as a follow-up.
- The structural change, 2(b), deletes code: `JoinParameterList` and its guard. The fix then delegates the join to the formatter it already calls, and is withheld where the formatted indexer is not on one line.
- Neither option needs a new type. The lead decides.

### Follow-up candidates

- **If the lead takes 2(a):** make RH5419's fix delegate the parameter-list join to the formatter. Delete `JoinParameterList` and `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`, and withhold the fix for a list that a parameter spanning lines keeps split. It is a rare class; RH5419-003 and RH5419-004 change.
- **FMT-BREAK-014's spanning judgment does not match the code.** The spec judges an index-list element "once the line breaks around an assignment operator inside it that FMT-BREAK-016 joins are joined". The code joins `m[1, int⏎.MaxValue]` in one pass, because it judges the element after the phase's other joins, and that is the only stable reading. This is a spec-for-existing-behavior change. It has no visible output change.
- thoenissen/Reihitsu#1650 and thoenissen/Reihitsu#2059, already listed in `00-lead.md`: no change to that assessment.

## thoenissen/Reihitsu#2123

### Premise

Real, and a caller reaches it. On main, `format.sh` keeps the issue's input unchanged (the final newline aside): `int this[int a,⏎             int b] { get; }` and `void M(int a,⏎           int b);` both stay one parameter per line. The issue says the method's "Before" was "taken from the same rule" rather than observed. It is observed now and matches.

### Mechanism and candidates

Same as #1889. It is one decision, and the accessor-list indexers are among the candidates there.

### Breaking inputs

Same matrix as #1889. The cells specific to this issue:

- interface indexers with `{ get; }` and `{ get; set; }`, and an indexer with accessor bodies (FMT-BREAK-058 example 1);
- the accessor list joining the joined declaration's line (FMT-BREAK-024 example);
- a partial indexer's declaring part `{ get; }`, and an abstract indexer;
- RH5417's fix result on an accessor-list indexer (change doc);
- a comment behind `]` in front of an accessor list (`int this[int a,⏎int b] // c⏎{`), which must not block the join (#1889, input 5).

### Surfaces

Same as #1889.

### Refuse option

Same as #1889. Option B of #2123, every parameter list joins, was rejected by the maintainer (1A). Its cost would be every wrapped parameter list in every file.

### Output questions

_None._

### Internal choices

_None_ beyond those under #1889.

### Issue goals

- "Every other parameter list … which methods share" was an open question; answer 1A settled it. No goal is dropped.
- The issue names FMT-BREAK-024 as affected. Only its examples change, which the draft does.

### Architecture findings

_None_ beyond the one under #1889.

### Follow-up candidates

_None_ beyond those under #1889.
