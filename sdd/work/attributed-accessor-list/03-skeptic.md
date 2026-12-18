Role: skeptic
Commit: 11e19ca
Verdict: #1552: proceed; #2059: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every formatter result below is `scripts/format.sh` on the 11e19ca tree, run twice; the second pass changed nothing in every fixture (`diff` empty). Every fixture quoted below compiles (`scripts/compile-fixture.sh`) unless it says otherwise. Fixtures lived under `/tmp/sk/` and are deleted.

## thoenissen/Reihitsu#1552

### Premise

Real. Whole-document formatting (the CLI) reaches it. The attributed-list branch of `AccessorListLayout.Apply` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs:68-76`) keeps the list only when `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(node)` holds. That helper (`src/Reihitsu.Core/SyntaxNodeUtilities.cs:256`) measures up to `node.Span.End`, which includes the initializer and the `;`. `LineBreakInitializerRewriter` runs before `PropertyLayoutLineBreakRewriter` (`LineBreakPhase.cs:43` vs `:51`), so the list is laid out for any value that ends up spanning lines by the time the accessor layout runs. I reproduced this for every kind of value below (fixture `i.cs`). The same helper decides the analyzers' exemption (`AttributeTargetUtilities.IsAttributeListOnSingleLinePropertyAccessor`, used by the RH5530/RH5531 analyzers and fixes and, through `IsAttributeListOnInlineAutoPropertyAccessor`, by `TargetAttributePlacementAnalyzerBase:65` and `TargetAttributeListShapeAnalyzerBase:92` and their fix bases). It also decides the formatter's accessor-attribute placement (`AttributeTargetFormattingRewriter.StandsInOneLineProperty`, `:61-71`, `:250`) and the node-level fact `RootConstruct.OneLineProperty` (`ReihitsuFormatterHelpers.CaptureRootConstruct`, `:157`). The issue said only the formatter was affected, which understates it. Under answer 1A the analyzer diagnostics change too, as the change doc already lists.

### Mechanism and candidates

_N/A_ (behavior change). The dispatch facts used for the candidates are in *Breaking inputs*.

### Breaking inputs

Failure classes that can reach the change: FC-001/FC-002 (the measured span must end exactly at the list's `}`), FC-003, FC-010/FC-017 (two passes, LF and CRLF), FC-013, FC-015 (one decision, five consumers; see *Architecture findings*), FC-019/FC-021 (trivia in the `}`→`=` gap), FC-022, FC-027, FC-028, FC-031, FC-032, FC-035.

Matrices for every change:
- *Trivia in a gap* applies to the `}`→`=` gap, which the change makes the boundary of the inspected span. Cells are below.
- *Parents of the handled node*: the owner axis is property, indexer, or event. Only a property has an initializer. Event accessors always have bodies (FMT-BREAK-025), so only the property member is reached. The value kinds are listed in row 1.
- *Both sides of a removed token* does not apply. The change removes no token. The existing merge (FMT-BREAK-032) only reaches more inputs, and a comment between two accessor attribute lists sends the list to FMT-BREAK-025, so the merge never meets one. Checked: `int G5 { [A] /* c */ [B] get; set; } = 1;` is laid out today.
- *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Converted type*, *Anchor token*, and *Ordering fix*: not applicable.
- *Cost on the analyzer path*: applies only if the implementation adds a walk.

**1. Value kinds that span lines (FC-027, FC-022).** Fixture `i.cs`: each attributed property next to the same property without `[A]`. Today every attributed one in this list is laid out (`{`, `[A]`, `get;`, `set;`, `}` on their own lines), and every unattributed one keeps `{ get; set; }` on the line. The expected value of each test is the unattributed counterpart's output with the line shifted by the attribute's width. Take it from today's code (the padding method of 02-spec-author.md), not from a patched build (FC-035).

| Member | Value | Existing test |
|---|---|---|
| object creation `new X { A = 1 }` | laid out by the phase | spec example `P`; none found |
| collection expression `[1,⏎2]` | laid out by the phase | none found |
| lambda block | laid out by the phase | change doc `T`; none found |
| switch expression `1 switch { _ => 2 }` | laid out by the phase | none found |
| anonymous object `new { A = 1 }` | laid out by the phase | none found |
| chain `new[] { 1 }.Select(x => x)⏎.First()` | written so, kept | none found |
| binary operator `1⏎+ 2` | written so, kept | `AutoAccessorListLayoutTests.AttributedAutoPropertyWithMultiLineInitializerIsLaidOut`. It pins the old output and must be updated, not duplicated |
| argument list `Compute(1,⏎2)` | written so, kept | spec `U`; none found |
| verbatim string `@"a⏎b"` | literal | change doc `S`; none found |
| raw string `"""⏎    a⏎    """` (FC-022) | literal; today the content stays at column 8, while unattributed it is aligned under the opening quotes at column 30, so under the change the content lines move | none found |

```csharp
    string R1 { [A] get; set; } = """
        a
        """;
```
Today:
```csharp
    string R1
    {
        [A]
        get;
        set;
    } = """
        a
        """;
```
Same property without `[A]`, today:
```csharp
    string R2 { get; set; } = """
                              a
                              """;
```

**2. Boundary (FC-003).**
- One-line value: pinned by `AutoAccessorListLayoutTests.SingleLineAttributedAutoPropertyWithInitializerRemainsUnchanged`.
- List written over several lines (`W`): spec example; none found.
- `{` on a line of its own (`int P⏎{ [A] get; set; } = new X { A = 1 };`): laid out after, by the new *keeps counts* bullet (02-spec-author.md checked today's output for `int P⏎{ [A] get; set; }`, without an initializer). None found.
- Wrapped head together with a multi-line value: list on line after the change, laid out today. Fixture `m.cs`:
  ```csharp
      public
          X P { [A] get; set; } = new X { A = 1 };
  ```
  Today:
  ```csharp
      public X P
      {
          [A]
          get;
          set;
      } = new X
          {
              A = 1
          };
  ```
  None found.

**3. Trivia in the `}`→`=` gap (FC-019, FC-021, FC-005).** Each cell's expected value is again the unattributed output with the list on the line.
- Line break only: `int V1 { [A] get; set; }⏎        = 1;` becomes `int V1 { [A] get; set; } = 1;` today and after (an earlier rewriter joins the `=`). None found.
- `//` at the end of the line: spec `V`.
- `/* */` on a line of its own (`G1`): laid out today.
- `/* */` on the line, with a value written over lines (`K1`): laid out today.
- `/** */` on the line (`G2`): laid out today, and the doc-comment phase moves the comment onto a line of its own. Unattributed, it does the same (see *Follow-up candidates*).
- `#if DEBUG ⏎= 1;⏎#else⏎= 2;⏎#endif` (`W1`, disabled text included): laid out today.
- `#pragma warning disable` / `restore` around `= 1;` (`G3`): laid out today.

None of these cells is pinned. Fixtures `t.cs` and `i.cs`:
```csharp
    int G1 { [A] get; set; }
        /* g */
        = 1;

    int G2 { [A] get; set; } /** g */ = 1 +
                                        2;

    int G3 { [A] get; set; }
#pragma warning disable CS0169
        = 1;
#pragma warning restore CS0169

    int W1 { [A] get; set; }
#if DEBUG
        = 1;
#else
        = 2;
#endif

    int K1 { [A] get; set; } /* k */ = 1 +
                                       2;
```
Unattributed, today: `int G1 { get; set; }`, then a **blank line**, then `/* g */` and `= 1;`. `int G2 { get; set; }`, blank line, `/** g */ = 1` and `+ 2;`. `int W2 { get; set; }` followed by the directive lines unchanged. `int K2 { get; set; } /* k */ = 1` and `+ 2;`.

**4. Shape of the accessor's lists (FMT-BREAK-032).**
- `[A] [B]` with a multi-line value is merged into `[A, B]`: spec `T` in FMT-BREAK-032.
- `[A, B]` stays: change doc `R`.
- An attribute on the second accessor (`int P { get; [A] set; } = new X { A = 1 };`), and one on `init`: none found.

**5. Analyzers (SHARED-ATTR-006/-014).** RH5530 on `T`, RH5527 on `U` and `V` (not reported), RH5527 on `W` (reported as written), RH5528 on `Q`, RH5531 on `U`/`V`: all spec examples. The existing `RH5531…AnalyzerTests:398` (`int R { [A] {|#2:[B]|} get; set; } = 1;`) and `RH5528…AnalyzerTests:474` stay green. No analyzer test was found that pins a report under a multi-line initializer, so no existing analyzer test changes.

**6. Code fixes (FC-007, FC-032).**
- The RH5531 fix (merge) on `X T { [A] [B] get; set; } = new X { A = 1 };` is newly offered. Its result must converge and equal the formatter's merged output. None found.
- The RH5530 fix is no longer offered there, because there is no diagnostic.
- RH5111 (`FormatNodeInDocumentAsync` on the property, `RH5111…CodeFixProvider.cs:63`): change doc example.

**7. Node-level (FC-028).** RH5111 is the reaching caller (row 6). The accessor and accessor-list targets of `ReihitsuFormatterDetachedRootTests:209/225` read the same helper through `CaptureRootConstruct`. I found no code fix that passes an accessor or an accessor list as its target (`rg` over `src/Reihitsu.Analyzer.CodeFixes`), so no new test is required for that cell (`sdd/policy.md`, *Supported inputs*).

**8. Stale text (FC-031).** These summaries describe the old span: `IsSingleLineExcludingAttributeLists`, `IsAttributeListOnSingleLinePropertyAccessor` ("single-line property"), the remarks of `AccessorListLayout.Apply` (which also say "the same condition under which `AttributeTargetFormattingRewriter` keeps…"), and `StandsInOneLineProperty`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `LineBreakPhase`: accessor-list layout (`AccessorListLayout` through `PropertyLayoutLineBreakRewriter`) | Must change |
| Formatter, `LineBreakPhase`: `AttributeTargetFormattingRewriter` (accessor attribute placement, FMT-BREAK-032 shape) | Must change with the layout. It reads the same decision |
| `Reihitsu.Formatter` node-level fact (`CaptureRootConstruct`, `RootConstruct.OneLineProperty`) | Must stay consistent with the layout. It reads `StandsInOneLineProperty` |
| `Reihitsu.Core` (`SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists`, `AttributeTargetUtilities`) | The decision is stated there today for every consumer. Whatever changes, the analyzers and the formatter must keep one statement of it (FC-015) |
| Analyzers RH5527, RH5528, RH5530, RH5531 and every placement or shape rule on accessor lists | Diagnostics change (spec diff). No rule-specific code is expected beyond the shared decision |
| Code fixes RH5527/RH5528/RH5530/RH5531 | Code stays. Offered-or-not follows the analyzers, and the RH5531 merge is newly offered (row 6) |
| RH5111 fix | Code stays. Its result changes through the formatter |
| Fix All | Not involved |
| Other formatter phases | Not involved. The indentation phase places the shifted initializer as it does without the attribute |
| Rule page `documentation/rules/RH5531.md` | **Should change.** Its *How to fix it* says "On a multi-line property, give each attribute a list of its own" and "as long as the rest of the declaration still fits on one line". After the change the rule asks for the merged shape on a property whose initializer spans lines, so the page contradicts the rule for that case. Decision 6 of `00-lead.md` (pages stay true) does not hold for this page. `RH5530.md`'s exemption is phrased as a sufficient condition and stays true |
| Tests | `AttributedAutoPropertyWithMultiLineInitializerIsLaidOut` changes its expected value. Everything else is new |

### Refuse option

Refusing means keeping today's output, the laid-out list. That is option B, which the maintainer rejected (answer 1A), so it is not available without asking again.

The requested change is cheap. It ends the measured span at the list's `}` instead of the node's end, in the decision that already has one shared statement. It adds no type and no mechanism. It also removes a dependence on rewriter order: whether an initializer is joined (FMT-BREAK-016) or laid out before the accessor layout runs no longer matters.

The class is rare: there is no accessor attribute at all in `src/` or in `thoenissen/Scruffy` (42aefdf; `rg '\{\s*\[[^\]]+\]\s*(get|set|init)\b'`, 0 files).

Declaring a shape unsupported is not an option. The change adds no special case, so there is nothing to delete. No simpler option exists.

### Output questions

_None._ Every case I found outside the spec examples follows answer 1A's reason ("whatever makes it span them"):

- the directive cells `W1` and `G3`;
- the `/* */` and `/** */` cells `G1`, `G2`, and `K1`;
- the raw-string cell.

All of them are rare shapes with no corpus hit, and none damages code. The lead can record them next to decision 2 as answered patterns.

### Internal choices

- **One statement for analyzers and formatter.** The analyzers (as written) and the formatter now measure the same span, "through the list's `}`". Keeping it in the one Core helper keeps FC-015 closed. A formatter-only copy would let RH5530/RH5531 drift from FMT-BREAK-024. Recommend one statement.
- **RH5531.md.** Recommend that the spec author amend *How to fix it* so the merged shape also holds where only what follows the accessor list spans lines. The new text follows 1A, and the shape is rare.

### Issue goals

- Goal A is met by answer 1A.
- *Affected Surface* names only the formatter. The analyzer and code-fix effects are real and already handled by answer 1A and decisions 3-5. Nothing to drop.
- The issue's claim that A "is what FMT-BREAK-024 states" is not quite right: the old text did not decide whether the initializer counts, and the code counted it. This changes nothing visible.

### Architecture findings

See `## Whole run`.

### Follow-up candidates

**Blank line between an accessor list and a comment line in front of the initializer's `=`.** This happens without any attribute and is outside the run's issues.
- Damage: none. A blank line is added, and the comment stays in its gap.
- Corpus: no hit in `src/` and none in Scruffy 42aefdf (`rg -U '(get|set|init);\s*\}…\n…='`, 0 files).
- So the filter sends it to the deferred register.

Input:
```csharp
class C
{
    int G1 { get; set; }
        /* g */
        = 1;
}
```
Before (`main`):
```csharp
class C
{
    int G1 { get; set; }

        /* g */
        = 1;
}
```
After, A (recommended): the same without the blank line.

After, B: unchanged.

Why A: the comment and the `=` belong to the same declaration, and a blank line inside a declaration separates nothing.

A `/** */` comment in that gap (`G2`, `G3` unattributed) is also moved onto its own line behind a blank line. Relocating an off-position `/** */` is the documentation-comment phase's own decision, so I record it only as part of the same candidate.

## thoenissen/Reihitsu#2059

### Premise

Real. Whole-document formatting reaches it. The issue's example reproduces (the spec author's `long` indexer). The class is wider than the issue and the change doc say, though.

The change doc's *What* says that besides the parameter-attribute wrap, "every other joined wrap the run checked already kept the list on the line". That is true of the wraps it checked. But in `LineBreakPhase.CreateRewriters` (`LineBreakPhase.cs:40-61`), two rewriters that join wraps inside an indexer's head run **after** the accessor layout (`PropertyLayoutLineBreakRewriter` `:51`, `DeclarationBraceLineBreakRewriter` `:53`):
- `AttributeTargetFormattingRewriter` (`:55`, FMT-BREAK-027, parameter attribute lists);
- `ChainLineBreakRewriter` (`:57`, FMT-BREAK-019/-061, member access).

Every wrap either one joins leaves the list laid out today. I found failing members that the change doc does not name. Fixtures `m.cs` and `n.cs`:

```csharp
using System;

class AAttribute : Attribute { public AAttribute() { } public AAttribute(int a) { } }
class BAttribute : Attribute { }

abstract class C
{
    public abstract int this[int a = int.
                                 MaxValue] { [A] get; }

    public abstract int this[long a = long
                                  .MaxValue] { [A] get; }

    public abstract int this[[A]
                             ulong a,
                             [A]
                             char b] { [B] get; }

    public abstract int this[[A(int.
                                MaxValue)] short a] { [B] get; }

    public abstract int this[[A]
                             byte a] { [B] get; } // e
}
```
(`m.cs` and `n.cs` combined here; each compiled on its own.) Today:
```csharp
    public abstract int this[int a = int.MaxValue]
    {
        [A]
        get;
    }

    public abstract int this[long a = long.MaxValue]
    {
        [A]
        get;
    }

    public abstract int this[[A] ulong a, [A] char b]
    {
        [B]
        get;
    }

    public abstract int this[[A(int.MaxValue)] short a]
    {
        [B]
        get;
    }

    public abstract int this[[A] byte a]
    {
        [B]
        get;
    } // e
```
Each head is joined onto one line, so under answer 2A each list stays on it. The unattributed counterparts already join in one pass: `IndexerSignatureJoinedAfterAccessorListLayoutTests` pins `int this[int a = int⏎.MaxValue] { get; }` and the parameter-attribute members for lists without attributes.

### Mechanism and candidates

_N/A_ (behavior change). Class used for the candidates: **a line break in the declaration in front of the list that a rewriter of the line-break phase joins after the accessor-list layout.** It is decidable from the rewriter order above.

### Breaking inputs

Failure classes: FC-001, FC-003, FC-010/FC-017, FC-012 (layout and attribute placement disagree within the phase), FC-016, FC-019/FC-020/FC-021 (head gaps), FC-044 (see *Architecture findings*).

**Failing today; must keep the list on the joined line:**
- the parameter's attribute list wrapped from its parameter (spec `long`; none found);
- the same in two parameters (`ulong`/`char`; none found);
- the same with an end-of-line comment behind the list's `}` (`byte`; none found);
- a member access wrapped in a parameter's default value, with the dot trailing (`int.⏎MaxValue`) and leading (`long⏎.MaxValue`) (none found);
- a member access wrapped in a parameter attribute's argument (`[A(int.⏎MaxValue)]`; none found).

**Holding today; must stay on the line.** These are joined before the layout. Fixtures `j.cs`, `n.cs`, `p.cs`:
- modifier; type and name; `this` and `[` (spec);
- between two parameters (spec `string`; FMT-BREAK-058);
- the dot of an explicit interface name (`int IX.⏎P`); a qualified type (`System.⏎String`); `global::⏎`;
- a type argument list (`List<⏎int>`, `Dictionary<int,⏎string>`); an array rank (`int⏎[]`);
- a parameter modifier (`in⏎int a`); a parameter's type and name (`long⏎a`);
- a cast (`(long)⏎1`), a prefix `-⏎1`, and `nameof⏎(C)` in a default value.

A representative two or three of these are enough, per coverage-first.

**Kept wraps; laid out today and after (the other side, FC-003):**
- an end-of-line comment (spec `short`);
- `[A] /* c */⏎uint a`;
- a directive `[A]⏎#if DEBUG⏎#endif⏎long a`;
- `[A] /** d */⏎short a`. Today the doc-comment phase moves `/** d */` onto its own line behind a blank line; this is outside the change;
- an attribute argument list `[A(1,⏎2)]`;
- a binary default `1 +⏎2`, which becomes `1⏎+ 2`;
- a ternary default;
- a tuple type `(int,⏎int)`;
- a line break inside the list (`{ [B] get;⏎protected set; }`);
- `{` on its own line.

None of these is pinned for attributed lists.

**Analyzers:** no change. RH5530 reports as written (02-spec-author.md). The RH5530 and RH5527 fixes are not offered on a wrapped head (`scripts/apply-fix.sh RH5530` on `this[[A]⏎long a] { [B] get; }` and `public⏎int P { [A] get; set; }`, and `scripts/apply-fix.sh RH5527` on `int⏎W { [return: A] get; set; }`, all `no-fix-offered` under LF and CRLF). So no fix lays out a list that the formatter keeps on the line.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `LineBreakPhase`: accessor-list layout (`DeclarationBraceLineBreakRewriter` for indexers) | Must change |
| Formatter, `LineBreakPhase`: `AttributeTargetFormattingRewriter` accessor placement and shape | Must change with it (*Architecture findings*) |
| Node-level fact `RootConstruct.OneLineProperty` | Must stay. A node-level accessor or accessor-list target does not get its owner's head joined, so the document's lines are the phase's lines there. It predicts nothing |
| Analyzers, code fixes, Fix All, rule pages | Not involved. The rules judge code as written |
| `Reihitsu.Core` | Not involved for this issue |

### Refuse option

Refusing means keeping the list laid out behind every late-joined head. That contradicts answer 2A, so it would be an output question again.

The requested change costs whatever it takes for the layout decision to see the joins of two rewriters that run after it. Deciding this in the layout from its input, by recognizing those wraps, would be a prediction of `AttributeTargetFormattingRewriter` and `ChainLineBreakRewriter` (FC-044) and is excluded. Reading the result instead needs a change of order or of where the decision is read, and that is code of this issue's own fix. If it grows past about 100 production lines or a new type, the lead checks escalation 9.

The class is rare: an indexer with an accessor attribute, and no corpus hit (same search as above).

A narrower option, implementing only the parameter-attribute member the maintainer saw, would leave the member-access members laid out against 2A. Not available.

Declaring the shape unsupported ("an indexer with an accessor attribute and a line break between `this` and the list's `{`") would be a cheap check, but it deletes no special case that exists today. So it is not an option unless the 2A implementation ends up adding one that only this shape needs. In that case it becomes escalation 10.

### Output questions

_None._ The member-access members and the two-parameter and trailing-comment members follow answer 2A's rule: every declaration the phase joins onto one line keeps its list on that line. All are rare shapes with no corpus hit, and none damages code.

### Internal choices

- **Change doc amendment.** The change doc's *What* (second bullet) and *Formatter — a declaration the phase joins* should state the class by its cause, not "the parameter's attribute list … every other joined wrap the run checked". Add the member-access members to the visible output changes. FMT-BREAK-024's "such as" list could add the member-access join (FMT-BREAK-061). It is open as written, so that addition is optional. Recommend the amendment; nothing visible is in question.

### Issue goals

- Goal A is met by answer 2A.
- The issue's "only the second indexer … changes" is incomplete (see *Premise*).
- Its *Affected Surface* idempotency remark is stale: the unattributed shape is joined in one pass and pinned by `IndexerSignatureJoinedAfterAccessorListLayoutTests`.
- Nothing to drop. No visible output depends on it.
- The 2026-12-02 triage comment on #2059 carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer clarification. `00-lead.md` calls it "maintainer-decided". This is moot now that the maintainer answered the batch directly.

### Architecture findings

See `## Whole run`.

### Follow-up candidates

_None_ beyond the one under #1552.

## Whole run

### Architecture findings

**Two components own the decision "this accessor list stays on the declaration's line", and #2059 makes them disagree.**

- `AccessorListLayout.Apply` decides the list's layout by calling `IsSingleLineExcludingAttributeLists` on its node (`AccessorListLayout.cs:72`).
- `AttributeTargetFormattingRewriter.ShouldKeepAccessorListsSingleLine` decides the accessor attributes' placement and, through it, the FMT-BREAK-032 merge-or-split. It calls the same helper through `StandsInOneLineProperty` (`AttributeTargetFormattingRewriter.cs:250`), on the original node captured in `Visit` before its own rewrite.
- `CaptureRootConstruct` captures the same answer for node-level targets.

Today the first two agree because no rewriter between them changes the declaration's lines. Under 2A the answer for `int this[[A]⏎long a] { [B] get; }` must change, and the join that changes it is made inside `AttributeTargetFormattingRewriter` itself, after the layout. A change made only in the layout leaves `{ [B] get; }` on the line while the placement still sees a multi-line indexer and puts `[B]` on its own line. That is the "neither single-line nor laid out" list the remarks of `AccessorListLayout.Apply` rule out, and a second pass would move it (FC-012, FC-010). The same holds for the member-access joins of `ChainLineBreakRewriter`.

For #1552 the two agree only as long as both keep reading one statement of the span.

Question 10: no node-level entry point gains a prediction. The prediction risk is inside the phase: the layout must not predict the joins of `AttributeTargetFormattingRewriter` (FMT-BREAK-027) and `ChainLineBreakRewriter` (FMT-BREAK-019/-061). Those rewriters own the joins.

### Checks run

`scripts/format.sh` (two passes) on `/tmp/sk/{i,j,m,n,p,t,u}`; `scripts/compile-fixture.sh` on each (all compile except `p.cs`, which needs `/unsafe` for the function-pointer member and is quoted nowhere); `scripts/apply-fix.sh RH5530` and `RH5527` as stated; `rg` corpus searches over `src/` and Scruffy 42aefdf. No build or test run.
