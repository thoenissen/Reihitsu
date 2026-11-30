Role: spec author
Commit: 9a7addf
Verdict: shape question

No spec diff and no change doc yet. The two questions below decide the shape of the draft. Question 1 decides whether a change exists at all, and what is judged, where the diagnostic stands, and what it says. Question 2 decides whether the requirement covers the sibling places where a lambda also stands outside every judged body. Both change visible output, so per *Before the full draft* I stop here and write the full draft once the answers are in.

The prompt carried no intended fix or suspected cause. The issue's own *Proposed Solution* is an `agent-filed` proposal. I treated it as one option (B below), not as the target.

## Inputs read

- thoenissen/Reihitsu#1916: no comments, no maintainer clarification.
- `sdd/specs/analyzer/RH2009.md`: RH2009-005 currently says a lambda is never judged on its own, "also when no judged body holds them, as in a field, property, or event initializer or a constructor initializer". The non-goals say the same and add that initializers and constructor initializers "are not part of a body".
- `sdd/changes/2026-11/method-complexity-rule.md`. Under *Alternatives considered* it rejects "Lambdas judged on their own" because "a lambda has no name to report on and is read as part of the member". It leaves the initializer lambda as "a follow-up". That earlier decision covers lambdas inside members, not initializer lambdas, so it does not settle this run's question. It is the reason I recommend A in question 1.
- `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer`, `MemberBodyUtilities.MemberKinds`, and `CognitiveComplexityWalker`. The analyzer registers on methods, constructors, finalizers, operators, conversion operators, local functions, accessors, and properties and indexers with an expression body. It registers on no field, event field, or property initializer. `Func<int[], int> Score => values => { … }` is therefore judged today as an expression-bodied property, with the lambda body one level deeper.

## Output questions

### 1 · RH2009 · Methods should not exceed the complexity limit — a lambda in a field, property, or event initializer

Input (no `reihitsu.json`, so the limit is 15. The lambda body scores 16 on its own and 21 one level deeper):
```csharp
using System;

class C
{
    private static readonly Func<int[], int> Score = values =>
    {
        int total = 0;

        foreach (var value in values)
        {
            if (value > 0)
            {
                if (value % 2 == 0)
                {
                    for (int i = 0; i < value; i++)
                    {
                        if (i % 3 == 0)
                        {
                            total += i;
                        }
                        else if (i % 5 == 0)
                        {
                            total -= i;
                        }
                    }
                }
            }
        }

        return total;
    };
}
```

Before (`main`): not reported. RH2009 registers on no initializer, so this follows from the analyzer's registration (read in the code, not run; see *Examples checked*).

After, A (recommended): the initializer is judged like the expression body of a property. Its lambdas count one level deeper and the existing no-nesting exception applies. The diagnostic is reported on the field's name with the existing message. This is the output the same code gets today when written as `private static Func<int[], int> Score => values => { … };`.
```csharp
private static readonly Func<int[], int> {|RH2009:Score|} = values =>
```
"This member has a cognitive complexity of 21, which exceeds the limit of 15."

After, B (the issue's proposal): each lambda is judged on its own, scored from nesting level 0 like a method body. The diagnostic is reported on its `=>` (on `delegate` for an anonymous method) with a new message.
```csharp
private static readonly Func<int[], int> Score = values {|RH2009:=>|}
```
"This lambda has a cognitive complexity of 16, which exceeds the limit of 15."

After, C: not reported, as today.

Why A: the lambda gets the score and the place it already gets when the same field is written as an expression-bodied property. That matches the rule's earlier decision that a lambda is read as part of its member and has no name to report on.

How each option handles neighbouring inputs:
- **A property initializer** (`public Func<int[], int> Score { get; } = values => { … };`) **and an event field initializer** (`public event Action Changed = () => { … };`) behave like the field. Under A the diagnostic stands on `Score` or `Changed`; under B it stands on the `=>`.
- **A flat lambda**, whose 16 `if` statements stand one after another, is not reported under A, B, or C, whatever its complexity: nothing is nested inside anything except the lambda itself.
  ```csharp
  private static readonly Func<int, int> Pick = value =>
  {
      if (value == 1) { return 10; }
      // ... 15 more `if` statements one after another ...
      return 0;
  };
  ```
- **One initializer with two lambdas** gives different results. Each lambda nests three `if` statements, scoring 6 on its own and 9 one level deeper. Under A both count toward the field, 18 in all: reported on `Handlers`, "This member has a cognitive complexity of 18, which exceeds the limit of 15.". Under B each lambda scores 6: not reported. Under C: not reported.
  ```csharp
  private static readonly Dictionary<int, Func<int, int>> Handlers = new()
  {
      [1] = value =>
      {
          if (value > 0)
          {
              if (value > 1)
              {
                  if (value > 2)
                  {
                      return 3;
                  }
              }
          }

          return 0;
      },
      [2] = value =>
      {
          if (value < 0)
          {
              if (value < -1)
              {
                  if (value < -2)
                  {
                      return -3;
                  }
              }
          }

          return 0;
      },
  };
  ```
- **The list of places is complete** for this question: field initializers (`const` included), property initializers, and event field initializers. Under A, an initializer without a lambda is judged too, for example `static readonly int X = a ? (b ? 1 : 2) : 0;`. In practice such an initializer never reaches 15. Question 2 covers the other places where a lambda stands outside every member.

### 2 · RH2009 · Methods should not exceed the complexity limit — a lambda in a constructor initializer (only if question 1 is A or B)

Input (the same lambda as in question 1, passed to the base constructor):
```csharp
using System;

class B
{
    public B(Func<int[], int> score)
    {
    }
}

class C : B
{
    public C()
        : base(values =>
        {
            // ... the body of question 1's lambda ...
        })
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended): not reported, as today. Only the initializers of question 1 are added. A lambda in a constructor initializer (`: base(…)`, `: this(…)`), in the base-type arguments of a primary constructor (`class D(int x) : B(x => …)`), or in top-level statements stays unjudged. This list is complete.

After, B: the constructor initializer is judged too.
- If question 1 is A, it counts toward its constructor, with the lambda one level deeper: `public {|RH2009:C|}()`, "This member has a cognitive complexity of 21, which exceeds the limit of 15.". Every structure in a constructor initializer then counts, for example a `?:` in `: base(a ? 1 : 2)`.
- If question 1 is B, the lambda is reported on its `=>`, "This lambda has a cognitive complexity of 16, which exceeds the limit of 15.".

In both cases the base-type arguments of a primary constructor and top-level statements stay unjudged.

Why A: the issue asks only about initializers. The rule's first version decided that a constructor initializer is not part of the constructor's body, as RH2008 decides for line counts. A complex lambda passed to a base constructor is rare.

## Internal choices

- I raise the unit of judgment, the location, and the message as one question (question 1) instead of three. Each option is a consistent whole: A keeps the existing message and location rule (RH2009-006 by way of RH2008-005), while B needs a new location and a new message. Asking them separately would allow combinations that contradict themselves, such as "This member" on a `=>`.
- I do not raise RH2008 (method length) for initializer lambdas, as a question or as a follow-up. RH2008-003 decides it explicitly: the lambda is not judged by RH2008, and its lines count toward the type for RH2111. That is a decision, not behavior that looks wrong.

## Examples checked

- The question 1 input, its property-initializer neighbour, the flat lambda, the two-lambda dictionary, the expression-bodied-property counterpart, and the question 2 input were each written as their own fixture under `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/fx/`. I ran `scripts/compile-fixture.sh` on that directory: all 6 fixtures compile.
- `scripts/apply-fix.sh RH2009 <dir>` cannot run RH2009. It stops with "no code fix provider declares 'RH2009' as fixable", because the rule has no code fix. As a result, "Before: not reported" and the expression-bodied-property score of 21 come from reading the analyzer's registration (`MemberBodyUtilities.MemberKinds`) and RH2009-003/-005, not from running the rule. The test implementer's tests pin both. The scores are hand-computed. In question 1 at nesting 1: `foreach` 2, `if` 3, `if` 4, `for` 5, `if` 6, `else if` 1, which is 21. At nesting 0 the same structures give 16. In the dictionary: 2 + 3 + 4 per lambda at nesting 1, which is 9, and 18 for both.

## Follow-up candidates

_None._
