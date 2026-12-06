Role: skeptic
Commit: 98aa1f33
Verdict: #1291: proceed narrower; #2099: output question

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside. I ran every fixture below with `scripts/format.sh` on this branch, whose production code equals `origin/main`. Each fixture was compiled first with `scripts/compile-fixture.sh`, ran inside `class C`, and was deleted afterwards. "Idempotent" means a second `format.sh` pass left the text unchanged.

## thoenissen/Reihitsu#1291

### Premise

The issue is real in the narrowed form its own comments give. Every case in it is reachable through the CLI and whole-document formatting.

- **SHARED-EQUAL:** `sdd/specs/shared/struct-equality.md` already states the definition, so this part is done.
- **FMT-BREAK-018 and FMT-BREAK-021:** both carried inaccurate "RH53xx reports the same shapes" sentences before the draft.

The draft fixes both sentences, but its new FMT-BREAK-018 sentence is too broad:

- **What the draft says:** RH5308 "does not report a conditional expression written on one line, also when it contains a nested conditional, which the formatter spreads nonetheless".
- **What happens:** the formatter does not spread a one-line conditional that holds a conditional anywhere other than directly as a branch. These four stay on one line unchanged:

```csharp
var x = a ? (b ? 1 : 2) : 3;
Func<int> f = a ? () => b ? 1 : 2 : null;
var g = a ? N(b ? 1 : 2) : 3;
var h = (a ? 1 : 2) > 0 ? 1 : 3;
```

`scripts/apply-fix.sh RH5308` on the same file gives `no-diagnostic` under both LF and CRLF.

- **The fix:** the wording should say what the normative sentence says, "a nested conditional in a branch". This is an internal wording change. Changing how the parenthesized form is treated is thoenissen/Reihitsu#1442 item 17, not this run.

### Mechanism and candidates

_N/A._ This is a spec clarification, not a bug.

### Breaking inputs

No production change, so no failure class reaches code. The new FMT-BREAK-021 example writes down behavior that FMT-BREAK-021's normative sentence already required. The spec author ran it twice with `format.sh`, compiled it, and ran RH5301/5303/5304 on it. If the test implementer wants a covering test, the candidate is `L = { 1, 2 }` and `Inner = { X = 1 }` inside a multi-line `new C { … }`. I found no test that pins this. Spec-example tests (`SpecExample…`) are the usual place for it.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-018, -021 `Why:`) | must change (wording only) |
| `sdd/specs/shared/struct-equality.md` | must stay (already done) |
| RH5301/5303/5304/5308 analyzers, code fixes, rule pages | must stay |
| Formatter | not involved |
| Tests | not involved (the issue's "tests and tags unchanged" holds) |

### Refuse option

Refusing means leaving the two `Why:` sentences as they are. That costs nothing visible but keeps false statements in the spec. The requested change is text only and costs no production lines. Declaring a shape unsupported is not an option, because no code special case is involved. A simpler option exists only for FMT-BREAK-021's new example: a `Why:` change without the example. That is the spec author's internal choice.

### Output questions

_None._

### Internal choices

- **FMT-BREAK-018 `Why:`:** say "a nested conditional in a branch", not "contains a nested conditional" (see Premise). I recommend this change.
- **FMT-BREAK-021 `Why:`, RH5304 wording:** the draft says RH5304 reports a collection initializer "only when it is split from its `=`". RH5304-001 also reports one whose `=` is not on its target's line. I recommend "when its target, `=`, and opening brace are not on one line, or it is wrapped without being laid out as a block". Nothing visible changes.

### Issue goals

- **Drop "`requirement-ids.txt` is updated":** no ID is added.
- **Drop the struct-equality wording goal:** it was met before the run.
- Neither change affects visible output.

### Architecture findings

_None._

### Follow-up candidates

- **Same claim, unchecked elsewhere.** Other `Why:` sentences say "RHxxxx reports the same shape(s)":
  - `line-breaks.md` lines 567, 778, 1315, 1872, 2794, 2898, 3079, 3184;
  - `structural-transforms.md` line 31.

  I did not check them. The one in FMT-BREAK-022 is false (see #2099, Internal choices), so the class is real. Candidate: an agent-filed spec-wording check of each sentence.
- **RH5308-001 wording:** the one-line nested conditional is left unstated there (from 01-spec-author). I agree with that candidate.

## thoenissen/Reihitsu#2099

### Premise

The issue is real, but its proposed "after" is wrong and its principle is broader than the code.

- **Reachability:** every input below is reached by the CLI and whole-document formatting. RH5305's code fix reaches `[x⏎=> x]` as well. `apply-fix.sh RH5305` gives `[⏎x => x⏎]`, the same as the formatter, under LF and CRLF.
- **The issue's "after":** `col =⏎[` is not today's output. Today's output is `[` on the `=` line (`[⏎x => x⏎]`), as the spec author also found.
- **The draft's principle is false for the code in three places.** It says "Whether one of them spans several lines is judged on the line breaks the author wrote inside it … This holds for every join of this phase inside one of them … A list FMT-BREAK-012 lays out, an array initializer, and a conditional expression are the other side: they are judged on the lines those joins leave."
  1. **Line breaks the phase inserts also count.** The author wrote none here, yet the result is one element per line. Output question 1 covers this.

     ```csharp
     D[] d = [new D { X = 1 }];
     Func<int>[] f = [() => { return 1; }];
     object[] an = [new { A = 1 }];
     R[] w = [r with { A = 2 }];
     List<int>[] l = [new List<int> { 1, 2 }];
     int[] s = [i switch { 1 => 2, _ => 3 }];
     Func<int>[] am = [delegate { return 1; }];
     Action[] a2 = [() => { }];
     ```

     Each becomes `[⏎<element over several lines>⏎]` and is idempotent. The spec author's follow-up names only the lambda block. The class is every element the phase lays out over several lines.
  2. **Not every join counts.** The FMT-BREAK-056 join (a declaration's type and its designation) runs in the first `ContinuationJoinRewriter` pass (`joinsDeclarationHeads: true`), before `LineBreakInitializerRewriter`. Its line break therefore does not count. Output question 2 covers this.

     ```csharp
     int[] a1 = [Ov(out int
         z1), 2];
     bool[] a2 = [o is int
         z2, true];
     var p1 = q is [int
         z3, 2];
     var p2 = q is [var
         z4, 2];
     ```

     Output, idempotent:

     ```csharp
     int[] a1 = [Ov(out int z1), 2];
     bool[] a2 = [o is int z2, true];
     var p1 = q is [int z3, 2];
     var p2 = q is [var z4, 2];
     ```

     The spec author's handover argues that the two earlier rewriters "only act inside a block". That is wrong for FMT-BREAK-056: declaration expressions and declaration patterns stand directly in elements.
  3. **The "other side" does not hold for a member access.** A member access split inside an argument (FMT-BREAK-020) does not return the argument list to one line. `M(e.⏎B, 2);` becomes `M(e.B,⏎  2);`. That is the open output question of thoenissen/Reihitsu#2060 (1.7.0), which this run must not decide.
- **Conflicting open issue.** thoenissen/Reihitsu#2061 (open, 1.7.0, `agent-filed`) asks the opposite of the maintainer's batch-1 answer for the same class. It recommends judging a collection expression after the joins. Output question 3 covers this.

### Mechanism and candidates

_N/A_ for the issue, which is a clarification. The mechanism behind the code's answers, stated as a fact for the spec: `LineBreakInitializerRewriter` decides FMT-BREAK-021/-022 layout at its slot in `LineBreakPhase.CreateRewriters`.

- **What it sees:** what `ContinuationJoinRewriter(true)` (FMT-BREAK-056/-057 joins) and `LineBreakBlockRewriter` (block braces and statements) did before it.
- **What it does not see:** what later rewriters do. Those include `LineBreakAssignmentRewriter`, `AttachedPartLineStartRewriter`, `ContinuationJoinRewriter(false)`, `ListElementInteriorJoinRewriter`, `ChainLineBreakRewriter`, and `TernaryLineBreakRewriter`.
- **Result:** a line break counts or not depending on which rewriter owns it, not on what the author wrote.

### Breaking inputs

There is no production change. The spec's claims are checked against the axes "enclosing construct" × "owner of the join". Applicable classes:

- FC-003: both sides — a one-line `[x => x]` against a join-only wrap; a collection against a list.
- FC-027: nesting.
- FC-017: two passes, LF and CRLF.
- FC-034: the reported shape itself.

**Join matrix.** Each row was run as `<enclosing>(<element>, 2)` on this branch, idempotent. `/` means no fixture for that cell.

| Join (owner) | Collection expression | Argument list | Conditional branch | Array initializer | Pinned by |
|---|---|---|---|---|---|
| `x⏎=> x` (041) | one per line | one line | one line | one line (01) | `LambdaArrowJoinTests` rows "Element of a collection expression", "Argument", "Conditional branch" |
| `x⏎+= 1` (016) | one per line | one line | one line | one line | `AssignmentInsideArgumentListTests` (`M([x⏎+= 1, y], y)`) |
| `Ov(out⏎var z)` (015) | one per line | one line | one line | one line | none found |
| `e.⏎B` (020) | one per line | **multi-line (#2060)** | one line | one line | none found |
| `arr⏎[0]` (040) | one per line | one line | one line | one line | `AttachedPartLineStartTests` (FMT-BREAK-040) |
| `-⏎x` (050) | one per line | one line | one line | one line | none found |
| `i⏎++` (053) | one per line | one line | one line | one line | `PostfixOperatorJoinTests` (FMT-BREAK-053) |
| `(int)⏎x` (041) | one per line | one line | one line | one line | none found |
| `Id⏎(1)` (039) | one per line | one line | one line | one line | `ArgumentListLineStartTests.CollectionExpressionInListElementIsJudgedAsWrittenAroundJoinedArgumentList` |
| `o is⏎string` (041) | one per line | / | one line | one line | none found |
| `[>⏎1, 2]` (049, list pattern) | one per line | / | / | / | `RelationalPatternJoinTests` asserts only the join, not the enclosing layout |
| `[not⏎null]` (041, list pattern) | one per line (draft example) | / | / | / | none found |
| `[1 or⏎2, 3]` (017, list pattern) | one per line, element `1⏎or 2` | / | / | / | none found; the chain keeps a line break, so this is no removed-line-break case |
| `out int⏎z`, `int⏎z`, `var⏎z` (056) | **one line** | one line | one line | one line | none found |

**Nesting, LF and CRLF.** `[[x⏎=> x]]` gives both levels one per line, and `N2([x⏎=> x], 1)` gives the collection one per line with the list multi-line around it. The CRLF copy matched the LF output byte for byte after stripping `\r`.

**Inserted line breaks** (output question 1): `[new D { X = 1 }]`, `[() => { return 1; }]`, `[new { A = 1 }]`, `[r with { A = 2 }]`, `[new List<int> { 1, 2 }]`, `[i switch { … }]`, `[delegate { return 1; }]`, `[() => { }]`, `N([new D { X = 1 }], 2)`. Every one becomes one per line and is idempotent. I found no test that pins the collection's layout for them.

**A failing member of the inserted class: a nested conditional spread by `TernaryLineBreakRewriter`, which runs last.** The first pass leaves the enclosing construct partly wrapped, and the second pass changes it, which violates FMT-PIPE-004. Input:

```csharp
int[] k = [b ? 1 : c ? 2 : 3, 4];
N(b ? 1 : c ? 2 : 3, 4);
```

Pass 1:

```csharp
int[] k = [b
               ? 1
               : c
                   ? 2
                   : 3, 4];
N(b
      ? 1
      : c
          ? 2
          : 3, 4);
```

Pass 2 changes it to `int[] k = [⏎b⏎? 1 … : 3,⏎4⏎];` (one per line) and `N(b … : 3,⏎  4);`. The class members:

| Enclosing construct | Result |
|---|---|
| Collection expression | **fails** |
| Argument list | **fails** |
| Parameter list (`void M(int p = T ? 1 : F ? 2 : 3, int q = 0)`) | **fails** |
| Attribute argument list (`[Obsolete(T ? "a" : F ? "b" : "c", false)]`) | **fails** |
| Complex element initializer (`{ 1, b ? 1 : c ? 2 : 3 }`) | **fails** |
| Array initializer | holds |
| Collection initializer | holds |
| Tuple | holds |
| Bracketed argument list (`g[b ? 1 : c ? 2 : 3, 0]`) | holds |

This is pre-existing and outside the run's lane (production code), so it is under Follow-up candidates. It belongs to the inserted class, so output question 1's answer decides what the second pass should produce.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `line-breaks.md` FMT-BREAK-022, FMT-BREAK-041 | must change (draft wording, see Internal choices) |
| FMT-BREAK-039, -040, -053 | must stay, or point to FMT-BREAK-022 (Architecture findings) |
| FMT-BREAK-012, -018, -046 | must stay: owners of the "other side", not restated in FMT-BREAK-022 |
| `LambdaArrowJoinTests` | must stay; already tagged FMT-BREAK-041 |
| New test from the FMT-BREAK-022 example | test implementer's call |
| Formatter, RH5305, RH5306, rule pages | must stay (tests lane) |

### Refuse option

- **Refusing:** leave FMT-BREAK-041's closing sentence as it is. Nothing visible changes, and the ambiguity stays.
- **Narrower option (recommended):** two changes.
  - FMT-BREAK-022 states only "a line break inside it that another requirement of this phase removes still counts", with the joins it is true for: every one in the matrix except FMT-BREAK-056, until output question 2 is answered.
  - FMT-BREAK-041's sentence points to FMT-BREAK-022 instead of restating both sides.

  This needs no production lines and no new mechanism.
- **Declaring a shape unsupported:** not an option, because no code special case is involved.

### Output questions

Questions 1–3 ask whether the batch-1 answer, "judged on the lines as written", is a principle or a single case. All three are marked **shape**. The FMT-BREAK-022 draft wording depends on all three. A batch-1 answer does not settle any of them: it showed only `=>`, `not`, and `or`, and no inserted line break.

**1 · Formatter, collection expression — an element the formatter itself spreads over several lines (shape)**

Input:
```csharp
D[] d = [new D { X = 1 }];
Func<int>[] f = [() => { return 1; }];
```

Before (`main`, idempotent):
```csharp
D[] d = [
            new D
            {
                X = 1
            }
        ];
Func<int>[] f = [
                    () =>
                    {
                        return 1;
                    }
                ];
```

After, A (recommended): as Before. A line break the formatter writes inside an element counts like one the author wrote, and once the collection is wrapped it stays one element per line.

After, B: the collection keeps its brackets around the element. No code produces this today, so the columns are illustrative:
```csharp
D[] d = [new D
         {
             X = 1
         }];
Func<int>[] f = [() =>
                 {
                     return 1;
                 }];
```

Why A: it is today's output for common code. Under A, the second-pass result is the correct one for a nested conditional inside a collection, `[⏎b⏎? 1⏎: …⏎]`. The same holds for list patterns, property, positional, and parenthesized patterns, and complex element initializers. A pattern element cannot hold an initializer or a block, so in practice this concerns collection expressions and complex element initializers.

**2 · Formatter, collection expression and list pattern — a declaration's type and name split inside an element (shape)**

Input:
```csharp
int[] a = [Ov(out int
    z), 2];
var p = q is [var
    y, 2];
```

Before (`main`, idempotent):
```csharp
int[] a = [Ov(out int z), 2];
var p = q is [var y, 2];
```

After, A (recommended): the collection is judged as written, like every other join, including `Ov(out⏎var z)`:
```csharp
int[] a = [
              Ov(out int z),
              2
          ];
var p = q is [
                 var y,
                 2
             ];
```

After, B: as Before. The spec then names this join as the one exception.

Why A: the batch-1 answer was "whichever join of this phase", and `[Ov(out⏎var z), 2]` already gets A today. B would write a rewriter-order artifact into the spec. A needs production code, so it is a follow-up fix outside the tests lane. The input is rare.

**3 · Formatter, collection expression — confirm the batch-1 answer for the joins in thoenissen/Reihitsu#2061 (shape)**

thoenissen/Reihitsu#2061 is open in 1.7.0 and recommends the opposite of the batch-1 answer for these inputs.

Input:
```csharp
int[] a = [x
    += 1, y];
int[] c = [Ov(out
    var z), y];
int[] d = [e.
    B, y];
```

Before (`main`, idempotent):
```csharp
int[] a = [
              x += 1,
              y
          ];
int[] c = [
              Ov(out var z),
              y
          ];
int[] d = [
              e.B,
              y
          ];
```

After, A (recommended, batch-1 answer): as Before.

After, B (thoenissen/Reihitsu#2061's recommendation):
```csharp
int[] a = [x += 1, y];
int[] c = [Ov(out var z), y];
int[] d = [e.B, y];
```

Why A: batch 1 already answered it this way. Confirming it lets thoenissen/Reihitsu#2061 be closed with this run instead of reversing the spec in a later 1.7.0 run.

### Internal choices

1. **Limit the principle sentence to removed line breaks.** Replace "judged on the line breaks the author wrote inside it" with a statement that a line break another requirement of this phase removes still counts. It is false for inserted line breaks today (output question 1). After that answer, the inserted side can be added. Recommended.
2. **Narrow "every join of this phase".** FMT-BREAK-056 is a counterexample (output question 2). Until that is answered, name the joins or except FMT-BREAK-056. Recommended.
3. **Drop the "other side" sentence from FMT-BREAK-022.** It is false for FMT-BREAK-020's member-access join inside an argument list, the open thoenissen/Reihitsu#2060. FMT-BREAK-022 does not own lists, array initializers, or conditionals: FMT-BREAK-012, -046, -018, and -039 state their own judgment. The alternative is to list exactly the joins it holds for. Recommended: drop it.
4. **Drop FMT-BREAK-017 from the list of joins.** A wrapped pattern chain never loses its line break: `[1 or⏎2, 3]` gives the element `1⏎or 2`. It is not an instance of "a removed line break still counts".
5. **FMT-BREAK-041's new sentence:** point to FMT-BREAK-022, the place the maintainer's answer puts the principle, instead of "as FMT-BREAK-039 states" plus a restatement. Optionally make FMT-BREAK-039, -040, and -053 point there too (Architecture findings).
6. **Correct FMT-BREAK-022 `Why:` "RH5305 and RH5306 report the same shapes".** It is false in two ways:
   - The RH5306 non-goals exclude property, positional, and parenthesized patterns, and RH5306-001 skips a list pattern with an inner pattern over several lines. `apply-fix.sh RH5306` on `o is [not⏎null]`, the draft's own example, gives `no-diagnostic` under LF and CRLF.
   - Complex element initializers are RH5303-003's.

   Apply the P11 treatment #1291 applies to FMT-BREAK-021. This is the same defect class, in a requirement the run edits.
7. **The #2099 "Done when" tag goal:** `ArrowJoinsTheParameterListInEveryForm` already carries `[Requirement("FMT-BREAK-041")]` at method level. The goal is met as stated. A FMT-BREAK-022-tagged test from the new example is the meaningful version. Whether one is written, and the lane, is the lead's call.

### Issue goals

- **Drop the "after" layout `col =⏎[`:** it is not today's output, and the batch-1 answer keeps today's. No visible change.
- **"Covering test carries the tag":** already true for FMT-BREAK-041 (Internal choices 7).
- **"The sentence names what it applies to" and "the collection-expression case is stated":** keep both.

### Architecture findings

**Spec: one rule stated in several places.** The rule "a construct FMT-BREAK-022 decides counts a line break that a join removes, and an FMT-BREAK-012 list or a conditional does not" is stated:

- in FMT-BREAK-039 (bullets);
- in FMT-BREAK-040 and FMT-BREAK-053 (each names FMT-BREAK-022 for its own join; FMT-BREAK-056 says nothing about it);
- now in FMT-BREAK-022 (general);
- and in FMT-BREAK-041 (restated).

The statements have already drifted. The general one claims FMT-BREAK-056 and FMT-BREAK-020 cases that the code and the per-join statements do not support. The maintainer's answer asks for it "once". Recommendation: FMT-BREAK-022 owns it, and the others refer to it, within the spec file the run already changes.

The code cause, rewriter order deciding which line breaks count, is not one of the three structural causes in `findings.md`. Its failing member, the nested-conditional idempotency, is under Follow-up candidates.

### Follow-up candidates

- **Bug, FMT-PIPE-004:** a one-line nested conditional inside an argument list, parameter list, attribute argument list, collection expression, or complex element initializer is not idempotent. Inputs and both passes are under Breaking inputs. Members that hold: array initializer, collection initializer, tuple, bracketed argument list. The cause is that `TernaryLineBreakRewriter` runs after `LineBreakInitializerRewriter` and `LineBreakListRewriter`. Production code, not this lane. Output question 1 decides the target layout for the collection side. For lists, FMT-BREAK-013 already demands the second-pass result.
- **Output question, outside the issues:** FMT-BREAK-018 says "A conditional expression written on one line MUST stay on one line". Yet `var t = i > 0 ? new D { X = 1 } : null;` is spread, because the initializer is expanded first:

```csharp
var t = i > 0
            ? new D
              {
                  X = 1
              }
            : null;
```

  This is the same inserted-line-break conflict as output question 1, for FMT-BREAK-018. Recommendation: today's output, with the requirement stating that a line break the phase writes inside a branch counts.
- **The open questions of thoenissen/Reihitsu#2060 and thoenissen/Reihitsu#2061:** the run must not decide #2060. For #2061, output question 3, and the issue manager records the outcome on it.
- **The spec author's lambda-block follow-up:** it is subsumed by output question 1 if the lead asks it in this run.
