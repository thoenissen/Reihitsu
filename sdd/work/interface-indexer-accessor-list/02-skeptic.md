Role: skeptic
Commit: 20bee11
Verdict: output question

The issue's own case and the clarified FMT-BREAK-024 hold, and the run can go ahead. The verdict is `output question` because of one `shape` question about a sibling, an indexer whose accessor carries an attribute (see *Output questions*). It has to be answered before tests pin that sibling. I ignored the issue's proposals (option A, a change doc) and the issue comment's proposal (pin with a test, close). I worked from the code and from real formatter runs.

How every result below was obtained:

- Each fixture was compiled with `scripts/compile-fixture.sh <dir>` and every one compiles.
- Each fixture was formatted with `scripts/format.sh <dir>`. The result was copied, and then `scripts/format.sh <dir>` was run again and the two passes were diffed.
- The issue input, the spec examples, `a07`, and `a12`/`b11` were also run as CRLF copies. The results matched the LF runs: the same pass-1 output and the same instability for `a07`.
- `scripts/trace.sh <file> --passes 1` was used for `a07` and `c04`.
- All fixtures were in the scratchpad, outside the repository.

## Premise

**Real and reachable.** The input reaches the formatter through the CLI and whole-document formatting.

**No analyzer or code fix involved.** RH5408 does not cover indexers (RH5408 *Non-goals*). No code fix formats an indexer's accessor list. The RH5523 fix, which joins a parameter's attribute list onto its parameter, replaces only the gap and leaves the accessor list alone (SHARED-ATTR-010).

**The issue's "Before (`main`)" is wrong.** The issue says today's output expands the list. On 20bee11 the issue's input gives option A in one pass and stays stable on the second pass, under LF and CRLF:

```csharp
interface I
{
    int this
        [int a] { get; }
}
```

```csharp
interface I
{
    int this[int a] { get; }
}
```

**The two spec examples of 1570f16 match today's output.** Both examples (three interface indexers, one abstract indexer) give the example output in one pass and are stable, under LF and CRLF.

**Why the code gives this output.**

- Line-break rewriter 11, `DeclarationBraceLineBreakRewriter.NormalizeDeclaration`, decides it. For an indexer it first joins `this⏎[` (`LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine`) and then calls `AccessorListLayout.Apply`.
- The `]` join and the joins inside the parameters run earlier:
  - rewriter 8, `LineBreakListRewriter.VisitBracketedParameterList`;
  - rewriter 7, `ListElementInteriorJoinRewriter`;
  - rewriter 6, `ContinuationJoinRewriter`, for modifiers.
- `CanCollapseAutoAccessorListToSingleLine` measures the signature, from the first modifier or the type up to the token in front of `{`, on the node that those joins already produced.
- `SyntaxNodeUtilities.IsAutoPropertyAccessorList` is purely syntactic, so interface, abstract, partial, and extern accessors without bodies all count as auto accessors.

So the clarified FMT-BREAK-024 states today's output, with two limits:

- the attributed-accessor sentence, which the clarification leaves open (output question below);
- the joins that run after rewriter 11, listed under *Breaking inputs*.

## Mechanism and candidates

The behavior specified for the issue's own input has no defect. The class defect found next to it is below.

**Mechanism.** Within `LineBreakPhase`, the indexer's accessor-list layout (`DeclarationBraceLineBreakRewriter`, rewriter 11 of `LineBreakPhase.CreateRewriters`) decides whether the signature is on one line before later rewriters of the same phase join gaps inside the bracketed parameter list. Wherever such a later join is the only wrap in the signature, pass 1 expands the list and pass 2 collapses it (FC-010; FMT-PIPE-004 and the unchanged normative sentence of FMT-BREAK-024).

The dispatch decides which joins come too late:

- `ListElementInteriorJoinRewriter.IsOwnedGap` leaves these gaps to other rewriters:
  - attribute-list gaps, which belong to the attribute target formatting (`AttributeTargetFormattingRewriter`, rewriter 13);
  - attached-part gaps (`AttachedPartLineStartRewriter`, rewriter 5, which runs earlier);
  - operator wraps;
  - gaps whose `ListElementInteriorUtilities.FindOwningConstruct` finds an owner.
- `scripts/trace.sh` on `a07` and `c04` shows that the join and the expansion both happen inside `LineBreakPhase` in pass 1.

The defining types:

- `IndexerDeclarationSyntax`, through its `BracketedParameterListSyntax` and the `ParameterSyntax` children;
- `AttributeListSyntax` on a parameter;
- `EqualsValueClauseSyntax` of a parameter's default value.

`PropertyDeclarationSyntax` is not a member, because a property has no parameter list. Every property wrap I tried was either joined before `PropertyLayoutLineBreakRewriter` (rewriter 9) or kept.

## Breaking inputs

Failure classes that reach the stated behavior:

- FC-002, the qualifier "the lines this phase gives it";
- FC-003, both sides of that qualifier;
- FC-010, a phase that is not a no-op on its own output;
- FC-019, FC-020, and FC-021, trivia in the joined gap;
- FC-027, the multi-line forms;
- FC-016, sibling shapes.

The *Trivia in a gap* matrix applies to the `this`–`[` and `]` gaps. *Both sides of a removed token* does not apply: no token is removed. The class matrix has these axes:

- **Gap that holds the wrap:**
  - `this`–`[`;
  - in front of `]`;
  - behind `[`;
  - inside a parameter (type and name, `in`, the default `=`, a qualified parameter type, the default value's member access, the default value's parenthesis, `default(`, or unary operator);
  - a parameter's attribute list and its type, or `[` and the attribute list;
  - modifiers;
  - between the type and `this`, inside the type (type arguments, a tuple, a qualified name, `global::`, an array rank, `?`, `ref`), and the explicit-interface `.`.
- **Owner:** interface, abstract class, partial, extern, and an explicit re-abstraction in an interface.
- **Accessor list as written:** on the declaration's last line, or expanded.
- **Accessor attribute:** none, or one.
- **Trivia in the gap:** none, a blank line, `/* */`, `//`, or `#if`/`#else`.
- **Line endings:** LF or CRLF.

### Failing members: not stable, pass 1 differs from pass 2

`a07` is an interface indexer with a parameter's attribute list wrapped from its type. It is reported by RH5523, so it is rare by definition.

```csharp
using System;

class AAttribute : Attribute
{
}

interface I
{
    int this[[A]
             int a] { get; }
}
```

Pass 1 (also under CRLF):

```csharp
    int this[[A] int a]
    {
        get;
    }
```

Pass 2:

```csharp
    int this[[A] int a] { get; }
```

The other failing members behave the same way, and their pass 2 is the one-line form:

- `b03` (abstract):
  ```csharp
  public abstract int this[[A]⏎int a] { get; set; }
  ```
  Pass 1 gives `{⏎get;⏎set;⏎}` and pass 2 gives `{ get; set; }`.
- `c06`:
  ```csharp
  int this[⏎[A]⏎int a] { get; }
  ```
- `c07`:
  ```csharp
  int this⏎[[A]⏎int a] { get; }
  ```
- `c04`, a member access in the default value. No Reihitsu rule I know of reports it, but it is a rare shape.
  ```csharp
  interface I
  {
      int this[int a = int
               .MaxValue] { get; }
  }
  ```
  Pass 1 gives `int this[int a = int.MaxValue]⏎{⏎get;⏎}` and pass 2 gives `int this[int a = int.MaxValue] { get; }`.
- `d01`:
  ```csharp
  const int C = 1;

  int this[int a = I⏎.C] { get; }
  ```
  It behaves the same as `c04`.

The output these members must have is already decided. The unchanged normative sentence of FMT-BREAK-024 asks for the one-line list once the declaration is on one line, and FMT-PIPE-004 asks for it in one pass. No output question is open for them.

The members need production code, so the tests lane cannot pin them with a passing test. The lead decides between an adjacent fix, which widens the lane, and a follow-up (*Follow-up candidates* 1).

### Stable, but the output depends on the output question

- `b02`:
  ```csharp
  int this[[A]⏎int a] { [B] get; }
  ```
  Pass 1, stable:
  ```csharp
  int this[[A] int a]
  {
      [B]
      get;
  }
  ```
  The same indexer written without the wrap (`c01`, `int this[[A] int a] { [B] get; }`) stays unchanged on one line.
- `b01`:
  ```csharp
  int this⏎[int a] { [A] get; }
  ```
  Gives `int this[int a] { [A] get; }` and is stable.
- `f01`:
  ```csharp
  public⏎abstract int P { [A] get; set; }
  ```
  and
  ```csharp
  public⏎int Q { get; [A] set; }
  ```
  Each joins and keeps its list on the line.

### Holding members: one-line output in one pass, stable

Each output equals the same declaration written without the wrap:

- `a01`, the issue input;
- the three indexers of the spec's interface example, `a12`, and `b11`, which are wrapped declarations with an expanded list;
- `a13`: `int this[⏎int a] { get; }`
- `b08`, a blank line in the `this`–`[` gap;
- `a06`: `public⏎abstract int this[int a] { get; set; }`
- `a08`: `int a⏎= 5`
- `a09`: `int⏎a`
- `a10`: `in⏎int a`
- `d08`: `System⏎.String a`, a qualified parameter type
- `d02`: `(⏎1)`
- `d03`: `default(⏎int)`
- `d04`: `-⏎1`
- `b12`: `[A(⏎1)] int a`
- `a04`: `List<⏎int> this[int a]`
- `b09`, partial and extern indexers wrapped in front of `[`;
- `b10`: `abstract int J.this⏎[int a] { get; }`
- properties: `p01` (wrapped modifiers), `p02` (wrapped type arguments), `p04` (an attribute in front of the type), and `p05` (`required` with `init`, and `extern`).

### Not joined: the declaration stays over several lines

In these members the list is expanded and the output is stable. They belong to the open class in the spec author's follow-up candidate 1.

- `a02`: `int⏎this[int a] { get; }`
- `a03`: `abstract int J.⏎this[int a] { get; }`
- `p03`: `abstract int J.⏎P { get; }`
- `a05`, a tuple type `(int,⏎int) this[...]`;
- `a11`: `ref⏎int this[...]`
- `d05`: `System⏎.Int32 P` and `System⏎.Int32 this[...]`
- `d06`: `global::⏎System.Int32 P`
- `d07`: `int[⏎] P`, `int⏎? Q`, and `int[⏎] this[...]`
- `d08`: `int[⏎] a`, a wrapped array rank in a parameter type;
- `b04`, a parameter attribute wrapped in a list of two parameters, which becomes a multi-line parameter list;
- `c02`, a binary operator in the default value;
- `c03`, a conditional in the default value;
- `b05`: `int this /* c */⏎[int a] { get; }`
- `b06`: `int this // c⏎[int a] { get; }`
- `b07`: an `#if DEBUG`/`#else` between `this` and `[`. The active `#else` branch is expanded, and the disabled branch is kept byte for byte.

### Candidate inputs for the test implementer

Coverage was checked as `coverage-first.md` asks. `AssertRuleResult` runs both passes under LF and CRLF, so no separate CRLF test is needed.

1. `a01`, the issue input: none found. The spec's interface example, first indexer.
2. A wrap in front of `[` with an expanded list: none found. The spec's interface example, second indexer.
3. A wrap in front of `]` with the list on that line: none found. `IndexerParameterListLayoutTests.IndexerParameterListHugsItsDeclaration` covers only the expression-bodied form. This is the spec's interface example, third indexer.
4. Abstract, wrapped in front of `[`: none found. `AutoAccessorListLayoutTests.MultiLineAbstractAutoIndexerWithAccessorModifierCollapses` covers the abstract indexer without the wrap. This is the spec's abstract example.
5. `a13`, a wrap behind `[` with an accessor list: none found. `IndexerParameterListWrappedOnlyBehindOpeningBracketIsJoined` uses `=> a`.
6. `b08`, a blank line in the `this`–`[` gap: none found.
7. `b10`, an explicit re-abstraction wrapped in front of `[`: none found. `ExplicitInterfaceIndexerOpeningBracketJoinsThis` covers the expression-bodied implementation.
8. `b01` and `f01`, an attributed accessor behind a joined wrap. Today's output is pinned only once the output question is answered.
9. `b05`, `b06`, and `b07`, trivia in the gap. Do not pin them: their output is the open question of the spec author's follow-up candidate 1. `AutoAccessorListLayoutTests.AutoIndexerWithSignatureCommentIsLaidOut` already pins a comment behind `]`, and that test is untagged.
10. The failing members (`a07`, `b03`, `c04`, `c06`, `c07`, `d01`) cannot have a passing test in this lane (see above).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (`AccessorListLayout`, `DeclarationBraceLineBreakRewriter`) | Must stay for the issue's case. Must change only if the lead pulls in the FC-010 class above |
| Other formatter phases | Not involved |
| Node-level entry points of `ReihitsuFormatter` | Not involved; no prediction (question 10: none) |
| RH5408 analyzer and code fix | Not involved (indexers are a non-goal; FMT-BREAK-024 output not reported) |
| RH5523 code fix | Not involved (SHARED-ATTR-010: replaces only the gap behind the attribute list; it does not format the accessor list) |
| `Reihitsu.Core` | Not involved |
| Rule pages | Not involved |
| Spec `line-breaks.md` FMT-BREAK-024 | Changed by 1570f16; may need one sentence depending on the output question |
| Formatter tests | Must change: new regression tests for candidates 1–7 |

## Refuse option

**For the issue.** The run already refuses the issue's proposals. It adds no change doc, makes no code change, and closes the issue with `Closes #1653`, because the issue's purpose is met. The only cost is a spec paragraph and tests. The narrower option is to add the tests without the clarifying paragraph. It is cheaper, but it leaves "auto accessor" for interface and abstract members unstated. I do not recommend it.

**For the FC-010 class.**

- *Leave as it is and file a follow-up.* No production change in this run. The class is rare:
  - a parameter attribute list on a line of its own is already reported by RH5523;
  - a wrapped member access inside an indexer parameter's default value is a shape people seldom write;
  - and the second pass converges.
- *Fix it in this run.* This needs production code in `LineBreakPhase` and widens the lane to a bug fix.

  Rewriter order constrains such a fix. `formatter-architecture.md` says the accessor attribute shape of `AttributeTargetFormattingRewriter` "follows this phase's accessor-list layout". So that rewriter has to run after the layout for accessor attributes, while the layout needs its parameter-attribute join first. This is a cost fact, not a proposal.

  I found no helper in `src/Reihitsu.Core` that already judges a signature's lines after a later rewriter's joins.

- *Declare a shape unsupported.* The candidate shape would be a line break between a parameter's attribute list and the parameter, inside an indexer's bracketed parameter list, from the attribute list's `]` through the parameter's first token, with nothing excepted. It would delete no special case: nothing in the code guards this shape today. A shape that deletes nothing is not declared (`sdd/policy.md`), so I do not recommend it. The lead still escalates it as escalation 10 if it disagrees.

## Output questions

**`shape` — Does "judged on the lines this phase gives it" also cover FMT-BREAK-024's sentence on an accessor list with an attributed accessor?**

The clarifying paragraph puts "The declaration is judged on the lines this phase gives it" next to a statement about the collapse ("the list joins the line the joined declaration ends on"). The attributed-accessor sentence says such a list "MUST stay on its line when the declaration is on one line and MUST otherwise be laid out over several lines". It does not say whether "on one line" means as written or as joined. Requirement: FMT-BREAK-024.

The inputs are interface indexers, given in the fixtures above (the attribute classes are left out):

```csharp
interface I
{
    int this
        [int a] { [A] get; }   // b01

    int this[[A]
             int a] { [B] get; }   // b02
}
```

Output today. `b01` is joined and stays on one line, as `f01` does for properties with wrapped modifiers. `b02` is joined but laid out, and it differs from the same indexer written without the wrap (`c01`), which stays on one line.

```csharp
interface I
{
    int this[int a] { [A] get; }

    int this[[A] int a]
    {
        [B]
        get;
    }
}
```

Reading A covers the attributed sentence. Both lists stay on the joined line: `b01` is today's output, and `b02` changes and joins the FC-010 class above.

```csharp
interface I
{
    int this[int a] { [A] get; }

    int this[[A] int a] { [B] get; }
}
```

Reading B judges the attributed sentence on the lines as written. Both declarations were written on two lines, so both lists are laid out. `b01` and `f01` change, and `b02` is today's output.

```csharp
interface I
{
    int this[int a]
    {
        [A]
        get;
    }

    int this[[A] int a]
    {
        [B]
        get;
    }
}
```

Recommendation: A.

- It is today's output for every join made before the layout, including `b01` and `f01`.
- It applies one principle to the whole requirement: the same declaration written without the wrap gives the same list.
- Only `b02` changes, and `b02` already violates RH5523.

Under A, the clarifying paragraph should say that it covers both sentences. A test can then pin `b01` and `f01`.

## Internal choices

- The spec author's clarification of FMT-BREAK-024, with no new ID, and the absence of a change doc are both sound. No visible output changes for the inputs that hold.
- The phrase "such as one in front of an indexer's opening bracket or in front of its closing bracket" is accurate as an example list. The general claim "a line break inside the declaration that the phase joins" is broken today only by the FC-010 members, and those members break the unchanged normative sentence and FMT-PIPE-004 too.
  - Recommendation: keep the general wording and file or fix the class as a bug against it.
  - The alternative, narrowing the wording to the joins that run before the layout, would describe rewriter order in a spec.

## Issue goals

- **"A change doc is needed (behavior change)."** Drop it: no behavior changes. This changes no visible output. Lead decision 2 already records it.
- **"State the actual before/after of both inputs in the change doc."** Drop it: there is no change doc, and the issue's "Before" is a wrong statement about today's code (see *Premise*). This changes no visible output.
- **Option B.** Moot: today's output is A, and the clarified FMT-BREAK-024 decides it.
- **"Each input gets a regression test with the idempotency check."** Keep it. `AssertRuleResult` checks both passes under LF and CRLF.

## Architecture findings

_None._ The FC-010 class is not one of the three structural causes in `findings.md`:

- no second owner decides whether the signature is on one line;
- no component predicts another's result;
- the rule is stated once.

It is an ordering defect inside one phase: the layout reads lines that a later rewriter of the same phase still changes. The lead records how it handles the class.

## Follow-up candidates

1. **Formatter bug (FC-010, FMT-PIPE-004 and FMT-BREAK-024): an indexer's accessor list is expanded in pass 1 and collapsed in pass 2.** This happens when the only wrap in the signature is one that a later `LineBreakPhase` rewriter joins:
   - a parameter's attribute list wrapped from its parameter: `a07`, `b03`, `c06`, `c07`;
   - a wrapped member access in a parameter's default value: `c04`, `d01`.

   The fixtures and the outputs of both passes are under *Breaking inputs*. Under reading A of the output question, `b02` belongs to this class as well. This becomes a follow-up unless the lead pulls it into this run.
2. **Extend the spec author's follow-up candidate 1** (an auto accessor list behind a declaration that stays over several lines) with the members found here. All of them are stable and expanded today:
   - `int⏎this[...]`;
   - the explicit-interface `.` wrapped (`J.⏎this`, `J.⏎P`);
   - inside the type: a tuple, `ref⏎int`, a qualified name, `global::`, an array rank, `?`;
   - an array rank in a parameter type;
   - a binary operator or a conditional in a default value;
   - a comment or directive between `this` and `[` (`b05`, `b06`, `b07`).

   The last three are the issue's own gap, wrapped but not joined because of FMT-BREAK-001. The issue asks only about the joined case, so I left them in the follow-up. The lead may instead treat them as within the issue and ask that follow-up's question in this run's batch.
