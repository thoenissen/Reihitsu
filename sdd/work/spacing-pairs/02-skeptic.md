Role: skeptic
Commit: e4ca565
Verdict: #1440: proceed; #2179: proceed, with one spec amendment (FMT-SPACE-038); #2153: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The production code at e4ca565 is the code on `main`, because the run has changed only specs so far. Every fixture below ran from `/tmp/skf/` with `scripts/format.sh` (run on a copy, then diffed), `scripts/compile-fixture.sh`, or `scripts/apply-fix.sh --diagnostics-only`. The fixtures were deleted afterwards. Spec under challenge: commit 9179a7f (`sdd/specs/formatter/horizontal-spacing.md`, `sdd/changes/2026-12/token-pair-spacing.md`).

## thoenissen/Reihitsu#1440

### Premise

The issue is real, and whole-document formatting (the CLI) reaches every pair. On e4ca565 each pair keeps the author's gap: `M (a)`, `new List<int> ()`, `nameof (a)`, `arr [0]`, `typeof (C)`, `global :: System`, `global:: System`, `global ::System`, `void I . M()`, and `delegate* < int, void >`. A one-line initializer is spaced on one side only (`new int[] {1, 2}` → `{1, 2 }`). Code fixes that format through `ReihitsuFormatter` reach the same pairs; the change doc's RH3202 case shows it.

The decided outputs have a source outside the agent-footer issue comments. The coordinator's `sdd/work/coordinator/state.md` (branch `coordinator`, 0d7027b) records the 2026-12-11 answer "6A spacing rows a–g", and `inventory/survey-1.9.0.md` holds question 6 with its rows as the maintainer saw them. The explicit-interface dot and the function-pointer angle brackets come from round 5 (thoenissen/Reihitsu#1107, Q1) and round 9 (thoenissen/Reihitsu#1369, SP-Q2). thoenissen/Reihitsu#958 records them as maintainer decisions, and they were moved to #1440 on 2026-10-24.

The coordinator's run plan R3 (`inventory/runs-1.9.0.md`) leaves the dot and the angle brackets out of this run's scope ("initializer braces, `arr[0]`, `typeof(`, `::`"), but they are decided goals of #1440's body and still open on `main`. I agree with the spec author that they belong in the run. Keeping them also removes a standing FC-013 disagreement: RH6016 reports both dots of `void I . M()` (checked, `in.cs(14,12)` under LF and CRLF), while the formatter keeps them today.

Severity: authored spaces in front of `(` and `[` are uncommon in hand-written code. They do not occur in trivia-free input, so the trivia-free measurement does not count them. The issue is a normalization of authored gaps, decided by the maintainer, and it is cheap.

### Mechanism and candidates

_N/A._ This is a behavior change. Dispatch: `SpacingPolicy._rules` (`src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs`) asks its rules in order, and the first non-null value decides the gap.

### Breaking inputs

**The order claim was checked.** The new rules stand last, and the spec says that every earlier rule that decides one of their pairs gives the same output. On e4ca565 no earlier rule decides any of the following gaps, because all of them came out unchanged:

- `arr! [0]`, `f! (1)`, `base [0]`, `this [0]`, `"abc" [0]`, `$"abc" [0]`, `new[] { 1 } [0]`, `_fs [0] (1)`, `g[0] ()`, `F() (1)`, `M<int> ()`, `j [0] [0]`, `s?.Length.ToString () [0]`, `new C () [0]`;
- `$"{M<int> ()}"`, inside an interpolation hole;
- `global:: System`, `global ::System`, `using X = global :: System.IO;`;
- the explicit-interface dot for every member kind: `I<C> . M()`, `I<C> . this[int i]`, `event EventHandler I<C> . E`, `static C I<C> . operator +`, `static implicit I<C> . operator int`.

`new (int, int) G;` already gets its space from FMT-SPACE-012, as the spec states. The order is safe for these pairs.

**Failure classes:** FC-002, FC-003, FC-006, FC-010, FC-013, FC-016, FC-017, FC-019, FC-021, FC-022, FC-027, FC-028, FC-032.

- **FC-006.** No removed gap can fuse tokens: `(`, `[`, `::`, `.` and `<` never fuse with their neighbours. In `delegate*<int, delegate*<int> >`, the gap before `>` becomes `>>`, which already happens for generic type argument lists.
- **FC-013.** RH6001, RH6006, RH6007, RH6009, RH6011, RH6016, RH6018, RH6021 and RH6024 report nothing in a hand-written output fixture that holds every new output (`M(a)`, `arr[0]`, `typeof(C)`, `global::System`, `{ 1, 2 }`, `void I.M()`, `s[1..2]`, `when !b`, `when (b)`, `"x" switch`, `public (int, int)[] A;`). RH5201, RH5203, RH5204 and RH5206 report nothing in the hand-written After of the change doc's aligned-lines case, extended by a chain aligned under a moved dot (`var z = F(i, b).ToString()⏎ .Trim();`). Formatting that After on e4ca565 leaves it unchanged, so it is a fixed point of the other phases.

**Matrices that apply** (`failure-classes.md`):

- *Trivia in a gap*. Each new pair gets a cell with a `/* */` comment the left token carries (FMT-SPACE-013: `M /* c */ (a)` → `M /* c */(a)`) and a cell with a `/** */` comment the right token carries (FMT-SPACE-014). A directive or an end-of-line comment puts a line break in the gap, so the phase does not own it (FMT-SPACE-001); in a joined gap it is refused by FMT-UNSUP-014 or FMT-UNSUP-017.
- *Parents of the handled node*. The parents are listed below.
- *Both sides of a removed token* does not apply, because only whitespace is removed.

**Candidate inputs** (none found means no existing test pins the value):

- **FMT-SPACE-034, left token.** An identifier, the `>` of a generic name, `)`, `]`, `}` (`new[] { 1 } [0]` → `new[] { 1 }[0]`), a string or interpolated-string literal (`"abc" [0]`), the null-forgiving `!` (`x! [0]`, `f! (1)`), and `this` or `base` of an element access. None found.
- **FMT-SPACE-034, boundaries that must stay as written.**
  - `var (a, b) = t;`, `foreach (var (c, d) in ts)`, `t is var (e, h)`: an identifier followed by `(` that is no argument list. Unchanged on e4ca565, which I checked.
  - `(f) (1)`: a cast, not an invocation; it compiles to CS0118, "'f' is a variable but is used like a type".
  - `int [] x` and `new int [3]`: rank specifiers, F1.
  - `[Obsolete ("x")]`: F1.
  - `delegate (int x) { … }`: an anonymous method's parameter list, kept as written on e4ca565 in both its spaced and tight forms; see F1.
  - None found for any of these.
- **FMT-SPACE-034, joined against written on one line.** `M⏎(a)` against `M (a)`, and `arr⏎[0]` against `arr [0]` (FC-003). FMT-BREAK-039 and FMT-BREAK-040 tests pin the joined side; none found for the side written on one line.
- **FMT-SPACE-036.** `global :: X`, `global:: X`, `global ::X`, an extern alias, and the forms inside a using alias, a `typeof`, and an attribute name. None found.
- **FMT-SPACE-006, explicit-interface dot.** Method, property, indexer, event, operator, and conversion operator, with a generic interface (`I<C> . M()`, the dot behind `>`) and a qualified interface name (`N.I . M()`). None found.
- **FMT-SPACE-005, function pointer.** `delegate* <`, `delegate* managed <`, `delegate* unmanaged[Cdecl] <`, and a nested `delegate*<int, delegate*<int> >`. None found.
- **FMT-SPACE-037, parents and nesting (FC-027).**
  - Array creation, implicitly typed array, `stackalloc int[]`, `stackalloc[]` (`stackalloc [] {1, 2 }` on e4ca565), an array variable written as braces alone, and a nested element initializer (`new int[,] {{1}, {2}}` → `{ { 1 }, { 2 } }`).
  - Property patterns with a type, without a type, nested (`o is P {Q: {X: 1}}` → `{ Q: { X: 1 } }`), with a designation, and in a switch-expression arm.
  - An initializer inside an interpolation hole: `$"{new[] {1, 2}[0]}"`. Holes are formatted on e4ca565: `{arr[0]+1}` → `{arr[0] + 1}`.
  - A `{` followed by `{`, `-`, `!`, `(` or `/* c */` (`{/* c */1}` → `{/* c */1 }` today).
  - The pinned stale value is under *Pinned values that change*. Otherwise none found.
- **FMT-SPACE-037, one-line boundary.** Object, collection, anonymous-object, `with`, and multi-line array initializers are all broken onto lines on e4ca565 (checked: `new P {X = 1}`, `r with {X = 2}`, `new {X = 1}`, `new List<int> () { 1 }`, `new int[] {1,⏎2}`, `new int[] {⏎1, 2}`). Their `{` never reaches the rule with a token on its line. One test on a multi-line array initializer shows the rule adds nothing there. None found.
- **Columns aligned to a moved token (FC-003, both directions).** A space removed (`arr [i +⏎ 1]`, `F (i,⏎ b)`, a chain behind `F (i).A()⏎.B()`) and a space inserted (`when(b &&⏎ b)`). A multi-line raw string whose opening quotes sit on a line aligned to a moved token (`M (arr,⏎ a) + """⏎x⏎"""`) is a further cell. The raw-string content follows its opening quotes (FC-022). None found.
- **Stability (FC-010, FC-017).** Two formatting passes under LF and CRLF for every new requirement's example.
- **Code-fix path (FC-028, FC-032).** RH3202 from the change doc, through `FormatNodeInDocumentAsync`. Code-fix tests whose expected text holds an affected pair change. The test implementer finds them by search; this sweep found none beyond the formatter tests below.

**Pinned values that change.** These existing tests assert the old output and are updated rather than duplicated (`coverage-first.md`):

- `QueryKeywordSpacingTests` (lines 169 and 193, `new[] {from x in xs select x }`);
- `AccessorListSpacingTests` (line 195, `new[] {1, 2 }`);
- `HorizontalSpacingRequirementTests` (line 1495, `new[] {1, 2 }`).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` (`SpacingPolicy`, `Rules/`) | Must change: FMT-SPACE-034, FMT-SPACE-035 and FMT-SPACE-036, and the FMT-SPACE-005 and FMT-SPACE-006 extensions |
| `LineBreakPhase` | Must stay: joins already write no space here (FMT-BREAK-039, FMT-BREAK-040, FMT-BREAK-052) |
| `IndentationPhase` | Must stay: aligned lines follow the moved token |
| Analyzers RH6001–RH6024 | Must stay: clean on every new output; RH6016 now agrees with the formatter |
| Code fixes calling `ReihitsuFormatter` | No code change; their results change visibly as the change doc's *Code fixes* section states |
| Fix All | Not involved |
| `Reihitsu.Core` | Not involved |
| Rule docs | Not involved |
| CLI, Playground | Not involved (they show the formatter's output) |

### Refuse option

The refuse option is to keep the pairs collapse-only, the old non-goal. It costs nothing but leaves `arr [0]` and `{1, 2 }` after a formatter run, and the maintainer rejected it (change doc, *Alternatives considered*). The requested change is three small rules and two extensions of existing no-space checks, each a node-kind test on two tokens: no new mechanism and no new type beyond the rule classes. No special case is involved, so declaring a shape unsupported is no option. No simpler option exists: no helper in `src/Reihitsu.Core` decides any of these pairs (checked with `rg`).

### Output questions

Q1 and Q2 of `01-spec-author.md` are within this issue. I recommend A for both.

- **Q1 is complete as worded.** The owners of an argument list in the syntax type hierarchy are invocation, object creation, implicit object creation, constructor initializer, primary-constructor base type, and the collection expression's `with` element. A record's base type is the same primary-constructor base type node, so `record R2(int X) : R (X);` is covered too.
- **Q2 is complete as worded.** The anonymous method's `delegate (int x)` is a parameter list, not a keyword's parenthesis, and belongs to F1.

### Internal choices

- **Where FMT-SPACE-034, FMT-SPACE-035 and FMT-SPACE-036 sit in the order.** They could sit last, as the spec has them, or in the no-space group next to FMT-SPACE-004 to FMT-SPACE-007. Either place gives the same output for every pair checked above. I recommend leaving the spec as written and the code placement to the implementer.

### Issue goals

- **"Check RH6021's exemption of conditional and named-argument colons for consistency"** (Additional Context). Drop it from this run. The issue itself says that what the analyzers report is "a separate, later question", and the colons are already decided (FMT-SPACE-018, FMT-SPACE-019). No visible output changes.
- **The items the 2026-11-16 inventory calls done.** These are `?:`, name colons, constraint colons, `x is >5`, and `let w=v`. The spec author rechecked them, and they need no work. This is no change of visible output.
- **Keep the dot and the function pointer** (see *Premise*).

### Architecture findings

_None._ The line-break join writes the minimal separator, and the spacing phase decides gaps that stay on one line. That is the ownership split in the design (`sdd/formatter-architecture.md`), and the run fills gaps no rule decided.

### Follow-up candidates

See *Whole run*.

## thoenissen/Reihitsu#2179

### Premise

The issue is real, and whole-document formatting reaches every row. On e4ca565:

- `o is string{Length:1}` → `o is string {Length: 1 }`;
- `static(int A,int B)M()` → `static(int A, int B) M()`;
- `N(i)switch` stays as written;
- `new byte[]{1,2}` → `new byte[] {1, 2 }`;
- `s[ .. 1]` → `s[.. 1]`, and `text[from .. to]` stays as written.

The decided outputs are rows a, b, d and f of question 6 of the 1.9.0 round, answered 6A (coordinator `state.md`, 2026-12-11). The issue's counts come from the 2026-12-08 trivia-free measurement, and the severity is as stated.

### Mechanism and candidates

_N/A_ (behavior change).

### Breaking inputs

**FMT-SPACE-038 is too narrow (FC-002, FC-016).** The requirement keys on "the `(` of a tuple type … which is the declaration's type". That excludes a declaration whose type is an array, nullable, or pointer type built on a tuple type. Its right token is the same `(` behind the same modifier. On e4ca565, formatting this:

```csharp
class C
{
    public(int, int)[] A;
    public(int, int)? N;
}

static class Ext
{
    static void E(this(int, int)[] t) { }
}
```

gives `public(int, int)[] A;` and `public(int, int)? N;` unchanged, and `static void E(this (int, int)[] t)`: FMT-SPACE-024 already spaces a parameter modifier in front of an array of tuples. A local `static(int, int)[] K() => default!;` also stays tight.

As written, FMT-SPACE-038 would produce `public (int, int) G;` next to `public(int, int)[] A;`, and `this (int, int)[] t` next to `static(int, int)[] K()`. This case follows the answered pattern (see *Output questions*), so the spec needs amending, not a question. I recommend this condition: "the declaration's type starts with the `(` of a tuple type".

**Further FMT-SPACE-038 cells:**

- every declaration kind it names: field, property, indexer, method, operator, local function;
- the modifiers `static`, `public`, `readonly` (struct member), `unsafe`, `extern`, `partial`, `required`, `abstract`, `virtual`, and `override`;
- `new` (FMT-SPACE-012, already `new (int, int)` on e4ca565);
- `public@T` (FMT-SPACE-031);
- the boundary `public ref(int, int) M()`, which keeps its gap (thoenissen/Reihitsu#1550, R4 of the coordinator plan);
- the joined form `static⏎(int, int) F()` (FMT-BREAK-041).

Existing helper: `JoinedGapUtilities.IsModifier` (`src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs:70`) already makes the "modifier of a declaration" decision for the FMT-BREAK-041 join. Using it keeps the joined and the one-line gap decided by one predicate. It also matches local-declaration modifiers, but `const (int, int)` does not compile, so that adds no case.

**FMT-SPACE-039 cells.** `)` behind an invocation, a parenthesized expression, a tuple, and a cast's operand; `]` behind an element access and a collection expression (`[1][0]switch`). Further tokens fall under Q3.

**FMT-SPACE-040 cells.**

- Every operand shape: `a .. b`, `.. b`, `a ..`, a bare `..` (`Range r2 = .. ;` → `..;` already today), `^1 .. ^0`, and `a .. -b` → `a..-b`.
- Every parent:
  - an element access;
  - a range outside an element access (`Range r1 = a .. b;`);
  - a range as an element of a collection expression (`Range[] r4 = [a .. b];` → `[a..b]`), the boundary next to a spread in the same brackets.
- Boundaries that keep their gap: spread `[.. items, ..arr]` (both stay as written; see follow-up F4) and slice pattern `[1, .. var rest]` and `[.., var last]`.
- A comment: `arr[a /* c */ .. b]`.
- A line break: `a ..⏎ b` keeps its break, since the gap is not on one line.
- FC-006: `1 .. 2` → `1..2` lexes as three tokens.

**FMT-SPACE-037**: as under #1440.

**Pinned values that change:**

- `PrefixKeywordSpacingTests.MemberModifiersInFrontOfATupleTypeKeepTheirGap`;
- `PrefixKeywordSpacingTests.LocalFunctionModifierInFrontOfATupleTypeKeepsItsGap`;
- `PrefixKeywordSpacingTests.MemberReadonlyInFrontOfATupleTypeKeepsItsGap`;
- `HorizontalSpacingRequirementTests.ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` (the FMT-SPACE-024 example with `static(int, int) K()`).

### Surfaces

Same as #1440. The phase must change for FMT-SPACE-037 to FMT-SPACE-040, and `LineBreakPhase` must stay: the FMT-BREAK-041 join keeps writing the minimal separator, and the spacing rule writes the space.

### Refuse option

The refuse option is to keep the five pairs as written. The maintainer rejected it (6A), and the property-pattern row alone covers 252 occurrences in 119 files of the measured corpus. The requested change is four small rules. FMT-SPACE-038 can reuse `JoinedGapUtilities.IsModifier`. No shape to declare.

### Output questions

**No new question. One case follows the answered pattern, and the lead records it.** It concerns a modifier in front of an array, nullable, or pointer type built on a tuple type.

| Input | Before (`main`) | FMT-SPACE-038 as drafted | Answered pattern |
|---|---|---|---|
| `public(int, int)[] A;` | unchanged | unchanged | `public (int, int)[] A;` |
| `public(int, int)? N;` | unchanged | unchanged | `public (int, int)? N;` |
| `static(int, int)[] K()` (local function) | unchanged | unchanged | `static (int, int)[] K()` |

The answer covers these cases. The #1440 comment of 2026-11-01, item 1, offers B as "one space behind every modifier of a member or local function", with the reason "the modifier is a keyword in front of a type". Question 6's *Why A* names "a parameter's `ref (int, int)`" as the neighbour, and FMT-SPACE-024 already writes `this (int, int)[] t`. The reason gives exactly one output. If the lead reads the reason as leaving these open, they become an output question with exactly these rows.

**Q3 of `01-spec-author.md`: concur with A, but the rows are not complete as claimed.**

- **Missing rows.** It also has to name an interpolated string (`$"x"switch`, whose last token is no literal token), a raw string and a character literal (`"""x"""switch`, `'c'switch`), the postfix `--` (`i--switch`), and the `}` of a switch expression (`i switch { _ => 1 }switch`). Each of these stays tight on e4ca565, which I checked.
- **Fixture.** All of the cases compile together:

  ```csharp
  class C
  {
      void M(int i, string s, int? n)
      {
          var a = $"x"switch { _ => 1 };
          var b = i--switch { _ => 1 };
          var c = """x"""switch { _ => 1 };
          var d = 'c'switch { _ => 1 };
          var e = n!switch { _ => 1 };
          var f = (i switch { _ => 1 })switch { _ => 1 };
          var g = i switch { _ => 1 }switch { _ => 1 };
      }
  }
  ```

- **Fix before asking.** The lead should add these rows, or word the literal row as "a literal of any kind, an interpolated string included" and the `++` row as "`++` or `--`", before asking. Otherwise the completeness claim of `sdd/asking-the-maintainer.md` (*Complete lists*) is false.

### Internal choices

- **FMT-SPACE-038's right-token condition.** Either "the declaration's type is a tuple type" (as drafted) or "the declaration's type starts with the `(` of a tuple type". The two differ in visible output only in the rows above, which follow the answered pattern. I recommend the second.
- **How FMT-SPACE-038 identifies a modifier.** Through `JoinedGapUtilities.IsModifier`, or through a new check. I recommend the existing helper: one statement of "modifier" for the join (FMT-BREAK-041) and for the spacing.

### Issue goals

- **"Each pair has a spacing requirement … with tests".** Met by FMT-SPACE-037 to FMT-SPACE-040. Nothing to drop.
- **"Can run with #1440"**. Done.

### Architecture findings

_None._

### Follow-up candidates

See *Whole run*.

## thoenissen/Reihitsu#2153

### Premise

The issue is real, and whole-document formatting reaches it. On e4ca565 `when!b`, `when-i > 0`, and `when(b)` stay as written in a case guard, in a switch-expression arm, and in a catch filter. `when/* c */(w > 0)` and `when /* c */ (w > 0)` stay too. The decided output is row e of question 6, answered 6A.

Severity: the issue calls it rare and low priority, but that understates the catch filter. RH3002 reports a parenthesized condition of a `case` guard or of a switch-arm guard, and its fix writes `when c` (`sdd/specs/analyzer/RH3002.md`, lines 112 and 188). A catch filter's parentheses, however, are part of its syntax: RH3002 reports only a second pair inside them (`when ({|RH3002:(c)|})`, line 131). So `catch (E) when(b)` is the ordinary way to write a filter without a space, not a rare shape.

### Mechanism and candidates

_N/A_ (behavior change).

### Breaking inputs

**Cells, as FMT-SPACE-041 states them** (FC-003):

- a right token after each of the three owners: `!`, `-`, `(`, a literal, and a word (unchanged);
- `@x` (FMT-SPACE-031);
- `/* c */` with no space (`when/* c */(b)` → `when/* c */ (b)`, FMT-SPACE-013) and a `/** */` comment the right token carries (FMT-SPACE-014);
- a line break behind `when`: the line-break phase joins only the gap in front of `when`, so `when⏎(b)` keeps its break and this rule does not reach it;
- `catch when(b)`, without a declaration.

**Boundaries:**

- An identifier named `when` that is invoked (`when (1)` → `when(1)` by FMT-SPACE-034). The rule must key on the `when` keyword of a `WhenClauseSyntax` or a `CatchFilterClauseSyntax`, as `WhenSpacingRule` does for the space in front.
- The column shift of a wrapped guard aligned under its first token (the change doc's *Lines aligned to a token that moves*).

**Pinned values that change:**

- `WhenSpacingTests.SpaceBehindWhenStaysAsWritten` (lines 208 to 230), which asserts `when(i > 0)` and `when(e != null)` unchanged;
- `HorizontalSpacingRequirementTests.WhenGetsOneSpaceInFrontOfIt` (FMT-SPACE-020's example).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` | Must change: the new FMT-SPACE-041 rule |
| `WhenSpacingRule` (FMT-SPACE-020) | Must stay: it decides the space in front of `when` |
| RH3002 and its fix | Must stay: its fix output `when b` is unaffected |
| Analyzers RH6001–RH6024 | Must stay: clean on `when !b` and `when (b)` |
| Everything else | As under #1440 |

### Refuse option

The refuse option is to keep the non-goal, so `when(b)` stays. The maintainer rejected it (6A). The requested change is one rule of a few lines. No shape to declare, and no simpler option.

### Output questions

_None._

### Internal choices

- **A rule of its own, or FMT-SPACE-020 widened to both sides.** The spec author's choice of a rule of its own gives the same output either way. I concur.

### Issue goals

- **Option A.** It is the decided output, and nothing needs to change.

### Architecture findings

_None._

### Follow-up candidates

See *Whole run*.

## Whole run

**The decision source.** `sdd/policy.md` (*Issue intake*) calls a comment with the agent footer agent text. The "Maintainer decision (1.9.0 question round)" comments are backed by the coordinator's record of the maintainer's answer:

- `sdd/work/coordinator/state.md` on branch `coordinator`, *Decisions*, 2026-12-11: "6A spacing rows a–g";
- question 6 itself in `inventory/survey-1.9.0.md`, with Input, Before, and Proposed per row and the boundaries of rows f and g.

I recommend that the lead cite these two files under *Maintainer answers* in `00-lead.md`, rather than ask again. Every extension the spec makes beyond the literal rows follows the answered pattern ("each proposal spaces the pair like its nearest decided neighbour"):

- FMT-SPACE-034 to properties, `this [a]`, `j[0] [1]`, and `nameof`;
- FMT-SPACE-037 to `stackalloc`, element initializers, and a property pattern without a type;
- FMT-SPACE-038 to properties, operators, and `readonly`.

**Interaction with another run.** R4 of the coordinator plan (thoenissen/Reihitsu#1559, thoenissen/Reihitsu#1550, rows c and g) edits FMT-SPACE-024's `ref(int, int)` bullet after this run. The spec draft keeps that bullet as "keep their gap", which is correct for this run.

**Not this run's.** An analyzer reporting the new pairs is a separate, later question (#1440's body).

**Follow-up candidates.** F1 and F2 of `01-spec-author.md` stand. Additions:

**F1, widened.** The anonymous method's parameter list belongs with F1: on e4ca565 `delegate (int x) { … }` and `delegate(int x) { … }` are both kept as written.

**F3 · Formatter · the space in front of a positional pattern's parenthesis**

Input:
```csharp
class C
{
    bool M(object o)
    {
        return o is System.ValueTuple<int, int> (1, 2);
    }
}
```

Before (`main`): unchanged; `ValueTuple<int, int>(1, 2)` written tight is kept too.

After, A (recommended): `o is System.ValueTuple<int, int>(1, 2)`.

After, B: unchanged.

Why A: a positional pattern's parenthesis belongs to the type in front of it as an object creation's argument list does, which FMT-SPACE-034 now writes tight.

**F4 · Formatter · the gap behind the `..` of a spread element or a slice pattern**

Input:
```csharp
using System.Collections.Generic;

class C
{
    void M(List<int> items, int[] arr)
    {
        int[] a = [.. items, ..arr];
        var b = arr is [1, ..var rest];
    }
}
```

Before (`main`): unchanged.

After, A (recommended): `[.. items, .. arr]` and `[1, .. var rest]`.

After, B: unchanged; each gap keeps what the author wrote.

Why A: the 1.9.0 answer keeps the space in `[.. items]`, and trivia-free input writes `[..items]`, so without a rule the output depends on how the author wrote it.

**F5 · Analyzers · rules that report the pairs the formatter now decides.** These are new-rule or behavior-change candidates under P11:

- RH6006 and RH6007 check only the whitespace behind `(` and `[`, so `M (a)` and `arr [0]` are not reported (checked: no diagnostic);
- RH6001's keyword list leaves out `when`;
- nothing reports `typeof (`, `global ::`, a spaced range `..`, or `{1` inside an initializer.

#1440's body defers this explicitly. One follow-up issue can carry it, as an output question per rule when it is filed.
