Role: spec author
Commit: fc7e403f
Verdict: shape question

No spec diff and no change doc is written yet. The answers to the questions below decide which requirements change, so the full draft follows them (`squad/roles/spec-author.md`, *Before the full draft*).

## Facts established

- The issue describes the text definition as used only when documentation comments are not parsed. The code applies it in every documentation mode: `DocumentingCommentUtilities.IsDocumentationComment` tests the text of every `MultiLineCommentTrivia`, and a `/***` comment has that kind in mode `Parse` too. So the verdict on `/***` differs from the compiler's in mode `Parse` as well, and the difference is visible today.
- By reading every caller of `IsDocumentationComment` and `IsOrdinaryComment` under `src/`, the text verdict on `/***` reaches visible output in four places: RH5034, RH3201, the RH7501 fix, and the fix of the empty-type rules (`EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`: RH5412, RH5413, RH5414, RH5415, RH5416, RH5418). The other rules on `CommentPositionAnalyzerBase`, and RH5048, check positions that are not in front of the first token of a declaration, where a `/***` comment is reported under either reading.
- RH6025, the formatter's comment spacing, and RH5104 already follow the compiler. The formatter's documentation phase and using-directive sorting read parsed trivia, not the text. No formatter output depends on the answers.
- FMT-STRUCT-030, which the issue names, does not quote the text definition. The requirements that state it are SHARED-COMMENT-001, RH7501-004, SHARED-EMPTY-008, and SHARED-EMPTY-012; RH5104-009 and SHARED-TOUCH-001 state the exception from it.
- Recorded maintainer answers: for RH5104, a `/***` comment is an ordinary comment in every mode, because the compiler never reads it as documentation (`sdd/changes/2026-12/rh5104-comment-kinds.md`, *Decisions*); that entry says the clause of SHARED-COMMENT-001 serves other rules and does not change there. For the gap of an empty type, the fix is withheld for a `/** */` comment recognized by its text (`empty-type-trivia-semicolon.md`, batch 2, question 1); that entry does not mention `/***`. Neither decides the four cases below.
- The test `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` pins today's output for RH7501 in the modes `Parse` and `None`. Under option A of question 3, its expected result changes.

## Changed requirements

_None yet._ If every answer is A, the draft changes SHARED-COMMENT-001, RH7501-004, SHARED-EMPTY-008, and SHARED-EMPTY-012, and a change doc is required. RH5034-001 and RH3201-002 then change their output through SHARED-COMMENT-001.

## Examples for the tests

_None yet._

## Examples checked

Every input below ran through `scripts/apply-fix.sh`, which parses with `Parse`, under LF and CRLF with the same result, and compiles (`scripts/compile-fixture.sh`: 4 compiled, 0 with errors).

- *Before*: the `/***` inputs, with `--diagnostics-only` for RH5034, RH3201, RH7501, and RH5412, and with the fix for RH3201, RH7501, and RH5412.
- *After, A*: not built. It was derived by running the same files with each `/*** x ***/` written as `/* x */`, which today's code reads as an ordinary comment, and putting the three stars back into the result.
- Mode `None`: not run. For RH7501, the test named above pins *Before* in that mode. For the others, *Before* in `None` is read from the code: the text test is the same in both modes.

## Output questions

All four have one cause: does a comment that starts with `/***` count as documentation (today, by its text) or as an ordinary comment (as the compiler reads it)? A is recommended for all four. The four are the complete list of places where the answer changes an output. Each is answerable on its own; one answer A for all gives one definition for every rule.

Requirement IDs, not part of the questions: 1 — SHARED-COMMENT-001, RH5034-001; 2 — SHARED-COMMENT-001, RH3201-002; 3 — RH7501-004; 4 — SHARED-EMPTY-008, SHARED-EMPTY-012, SHARED-EMPTY-006.

**1 · RH5034 · Comments must not be placed between a documentation comment and its declaration — a comment that starts with three stars**

Input:
```csharp
class C
{
    /// <summary>M</summary>
    /*** note ***/
    void M()
    {
    }

    /*** Section ***/
    // note
    void N()
    {
    }

    /** <summary>P</summary> */
    // note
    void P()
    {
    }
}
```

Before (`main`): `/*** note ***/` is not reported, and the `// note` above `N` is:
```csharp
class C
{
    /// <summary>M</summary>
    /*** note ***/
    void M()
    {
    }

    /*** Section ***/
    {|RH5034:// note|}
    void N()
    {
    }

    /** <summary>P</summary> */
    {|RH5034:// note|}
    void P()
    {
    }
}
```

After, A (recommended): `/*** note ***/` is reported, and the `// note` above `N` no longer is:
```csharp
class C
{
    /// <summary>M</summary>
    {|RH5034:/*** note ***/|}
    void M()
    {
    }

    /*** Section ***/
    // note
    void N()
    {
    }

    /** <summary>P</summary> */
    {|RH5034:// note|}
    void P()
    {
    }
}
```

After, B: unchanged from today.

Why A: `N` has no documentation, so nothing stands between it and its documentation, while `/*** note ***/` does separate `M` from its documentation.

**2 · RH3201 · Comments must contain text — an empty comment next to a comment that starts with three stars**

Input:
```csharp
class C
{
    // First.
    //
    /*** Second. ***/
    int _a;

    // First.
    //
    /** <summary>Second.</summary> */
    int _c;
}
```

Before (`main`): both empty comments are reported, and the fix removes them:
```csharp
class C
{
    // First.
    {|RH3201://|}
    /*** Second. ***/
    int _a;

    // First.
    {|RH3201://|}
    /** <summary>Second.</summary> */
    int _c;
}
```

After, A (recommended): the first one is no longer reported:
```csharp
class C
{
    // First.
    //
    /*** Second. ***/
    int _a;

    // First.
    {|RH3201://|}
    /** <summary>Second.</summary> */
    int _c;
}
```

After, B: unchanged from today.

Why A: the empty comment is a paragraph break between two remarks, as it already is with `/* Second. */`.

**3 · RH7501 · Break statements should not be inside explicit switch case blocks — a comment that starts with three stars at the `break`**

Input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    /*** leave the section ***/
                    break;
                }

            case 2:
                {
                    A();
                    break; /*** done ***/
                }

            case 3:
                {
                    A();
                    break;
                } /*** after the block ***/

            case 4:
                {
                    A();
                    break; /** done */
                }
        }
    }

    void A()
    {
    }
}
```

Before (`main`): all four `break` keywords are reported; no fix offered for any of them.

After, A (recommended): the same reports; the fix is offered for the first three and not for the fourth:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                }
                /*** leave the section ***/
                break;

            case 2:
                {
                    A();
                }
                break; /*** done ***/

            case 3:
                {
                    A();
                } /*** after the block ***/
                break;

            case 4:
                {
                    A();
                    break; /** done */
                }
        }
    }

    void A()
    {
    }
}
```

After, B: unchanged from today; no fix offered.

Why A: the fix already moves `/* */` comments this way, and the compiler places a three-star comment exactly like those.

**4 · RH5412 · Empty classes should use semicolon declarations — a comment that starts with three stars next to the semicolon**

The same fix serves RH5413 (structs), RH5414 (interfaces), RH5415 (records), RH5416 (record structs), and RH5418 (unions); with RH5412, the list is complete.

Input:
```csharp
class K
{
} /*** d ***/;

class L
{
} // note
; /*** e ***/

class M
{
} /** d */;
```

Before (`main`): `K`, `L`, and `M` are reported; no fix offered for any of them.

After, A (recommended): the same reports; the fix is offered for `K` and `L` and not for `M`:
```csharp
class K; /*** d ***/

class L; // note
/*** e ***/

class M
{
} /** d */;
```

After, B: unchanged from today; no fix offered.

Why A: the fix is withheld so that a comment does not become the documentation of the next type, and a three-star comment never can.

## Internal choices

- The four cases are asked together although RH5104 already has an answer, because that answer's entry leaves the shared definition unchanged. Alternative: treat them as covered by it.
- Recommended for the draft, if the answers are A: SHARED-COMMENT-001 states the cause once — a comment is a `/** */` comment exactly when the compiler reads it as one while it parses documentation comments, in every mode — and RH7501-004, SHARED-EMPTY-008, SHARED-EMPTY-012, RH5104-009, and SHARED-TOUCH-001 refer to it instead of restating the definition or an exception. Alternative: add the `/***` exception to each copy.
- No rule page changes under either option: only corner cases of what is reported or fixed change.

## Follow-up candidates

_None._ Two entries of the deferred register cover this run's issue, `three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md`; the register is the lead's to update.
