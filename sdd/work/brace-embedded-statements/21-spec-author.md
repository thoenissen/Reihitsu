Role: spec author
Commit: 49c97d3
Verdict: spec written

Rule of batch 6. The search for an input that every condition lets through found two classes; both are under *Output questions*. The specs state batch 6 as answered, without a condition for either.

The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- FMT-STRUCT-003 — *A body whose braces a directive could break is not braced* (new title) — changed: the four conditions of batch 6, no reading of what a group contains. The requirement shrank from 26 code blocks to 14; examples that only served a withdrawn condition are gone.
- FMT-PIPE-024 — changed: the fact on disabled text of a later group becomes *Followed by an `#if`* (condition 3), whatever the `#if` holds. New fact *Statement in front with a conditional directive* (condition 4), for a root whose first token is the `while`. A directive directly in front of that `while` is in the root's own leading trivia, so no fact is needed for it.
- FMT-STRUCT-001 — clarified: one sentence of `Why:` no longer names disabled text.
- FMT-STRUCT-026 — clarified: behind the nested `if` statements, `#if DEBUG` keeps the outer body unbraced in every build.
- FMT-BREAK-073 — clarified: which refused bodies it moves, and the lead sentence of one example. FMT-BREAK-074 names no condition and needed no edit.

Change doc (stays `Accepted`): *What*, *Why*, items 2, 4, 9, and 10, *Decisions*, *Alternatives considered*, and *Affected requirements* are at the end state. Item 10 is now the `while (…) ;`.

The RH5406 examples in SHARED-BRACE-003 and SHARED-FIX-008 show a braced body with a group inside it. They stay: they show the fix, which batch 1, 4A leaves unchanged, not the formatter.

## Examples for the tests

FMT-STRUCT-003 (all seven pairs) and FMT-PIPE-024 (both facts, through a fix that formats a statement in place, such as RH5403). Existing tests of the withdrawn conditions assert braces that are now absent, for `if` and `else` too: a group in an argument list, a group inside inner braces, and an `#if` with only compiled code behind an `if` or a `try`.

## Examples checked

The rule is not built on the branch. I built a scratch copy of the branch with it, and a scratch copy of `main` (523b28b), outside the repository.

- FMT-STRUCT-003: the scratch copy turns every input into the output shown and leaves every output unchanged. `scripts/compile-fixture.sh`: all compile, with and without `X` and `DEBUG`, and the example with `Y` also with only `Y`.
- Change doc, items 4, 9, and 10: *before* is the output of `main`, *after* that of the scratch copy, stable in a second run; inputs and outputs compile with and without `X`.
- All 579 C# examples with a conditional directive in `sdd/specs/` and `documentation/rules/`, without their symbols and with all of them: the scratch copy and the branch differ only in old FMT-STRUCT-003 examples and in the inputs of the two RH5406 examples above. 82 fragments with syntax errors, 162 inputs with unsupported syntax, and 15 with code hidden in another build are skipped by both; the counts cover both runs.
- The two facts of FMT-PIPE-024 were not run through a code fix.
- `scripts/test.sh --project architecture`: 368 passed.

Search for a missed input: random statement sequences with one to three groups, kept when they parse with and without `X`, formatted in both builds, and compared by statement structure. Every real failure is a member of question 1 or 2; the others came from how the comparison handled switch sections and declarations. With option A of both questions built in, 52,467 further valid inputs gave no failure and no change in a second pass. The generator covers no lambda, interpolation, or top-level statement.

## Output questions

**1 · Formatter — a conditional directive inside the header of a statement whose body has no braces**

Another build can have a different header there, and the header's `)` can then close a call. This is safety-relevant: the braces break the build with `X`. For loops, `using`, `lock`, and `fixed` this run introduces it; for `if` it exists on `main`. FMT-STRUCT-003, FMT-PIPE-003. Batch 6 names no such condition, and batch 2 showed braces behind a group that ends in the header.

Input (compiles with and without `X`):

```csharp
while (Next()
#if X
    ) Log(a
#endif
    );

if (a
#if X
    && b
#endif
    ) Next();

while (a
#if X
    && b
#endif
    ) Next();
```

Before (`main`):

```csharp
while (Next()
#if X
    ) Log(a
#endif
    )
    ;

if (a
#if X
    && b
#endif
    )
{
    Next();
}

while (a
#if X
    && b
#endif
    )
    Next();
```

After, A (recommended): a conditional directive in the header keeps every body unbraced, `if` included.

```csharp
while (Next()
#if X
    ) Log(a
#endif
    )
    ;

if (a
#if X
    && b
#endif
    ) Next();

while (a
#if X
    && b
#endif
    )
    Next();
```

After, B: every body is braced, as the specs now say. With `X`, the first statement no longer compiles (CS1002).

```csharp
while (Next()
#if X
    ) Log(a
#endif
    )
{
    ;
}

if (a
#if X
    && b
#endif
    )
{
    Next();
}

while (a
#if X
    && b
#endif
    )
{
    Next();
}
```

After, C: only an empty body stays unbraced: the first statement as in A, the other two as in B. A rarer shape still breaks with `X`: `#if X` ⏎ `r =` ⏎ `#else` ⏎ `lock` ⏎ `#endif` ⏎ `(T) F();`, where `(T)` is a cast in one build.

Why A: it is the only option that closes the class, with one cheap check. Its price is the second and third statement, whose braces would do no harm; the second is braced today.

With A, the second half of the header example in FMT-STRUCT-003 and in item 4 of the change doc loses its braces.

**2 · Formatter — two `while (…) ;` in a row behind a nested `do` of another build**

Condition 4 looks at one statement in front of the `while`, which is here the other `while (…) ;`. The braces break the build with `X`; `main` holds. FMT-STRUCT-003, FMT-PIPE-003.

Input (compiles with and without `X`):

```csharp
#if X
        do
            do
#endif
                Step();
        while (Next());
        while (Next());
```

Before (`main`), and After, A (recommended): condition 4 looks past every `while (…) ;` in front to the statement in front of them.

```csharp
#if X
        do
            do
#endif
        Step();

        while (Next())
            ;

        while (Next())
            ;
```

After, B: the specs as they are now. With `X`, the code no longer compiles (CS1002).

```csharp
#if X
        do
            do
#endif
        Step();

        while (Next())
            ;

        while (Next())
        {
            ;
        }
```

Why A: it keeps the other build whole and adds one step to a check that exists. The other side: a `while (…) ;` behind any other statement without a directive still gets braces.

## Internal choices

- Condition 4, "inside the statement in front of it", includes a directive in front of that statement's first token. Batch 6 gives the reason that the `while` could belong to a `do`, and that `do` stands there (member e of finding 3), so the reason leaves one output. Alternative: only directives between the statement's tokens, which would leave member e broken.
- Condition 3 does not count an `#if` nested in a later branch of a group that starts in front of the body: no build holds both, the reason batch 4, 1A gives. Alternative: count every `#if` there.
- The names of the two facts in FMT-PIPE-024 are descriptive; the implementer names the members.

## Follow-up candidates

_None._
