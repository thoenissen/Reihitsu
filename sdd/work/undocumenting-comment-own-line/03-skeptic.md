Role: skeptic
Commit: ede2ca5
Verdict: output question

The change is right and the formatter part of the draft holds. The draft misses the code fixes that place or guard a comment without laying it out through the formatter: some tear such a comment off its line on `main`. Two output questions are added (5 and 6 below), to go out with the four of `02-spec-author.md`. The prompt carried no intended fix or hoped-for verdict.

"Twin" below is the same input with `//` or `/* */` in place of `///` or `/** */`.

## Premise

Real. The CLI and `dotnet format` reach it. The differences `00-lead.md` lists reproduce through `scripts/format.sh` and `scripts/apply-fix.sh`, and the forms it lists as already holding do hold.

What I ran, all on `main` behavior (`ede2ca5` changes no source):

- `scripts/apply-fix.sh` for 134 rules with a fix, on every spec example with a comment, against its twin: 45 pairs differ.
- The same on mutated fixtures that put a `///` or `/** */` behind, above, and in front of the line of a diagnostic. RH4###, RH8###, and most of RH55## are not in this second sweep.
- `scripts/format.sh` on a file with such comments in front of using directives, attribute lists, namespaces, accessors, query clauses, array elements, and chain links. Every difference from the twin is covered by the draft.

## Mechanism and candidates

A component decides by the comment's trivia kind, or by the token that holds the comment, instead of asking whether the comment documents a declaration and on which line it stands. The parser gives a `///` or `/** */` comment to the token **behind** it, also where the comment stands behind code; a `//` or `/* */` comment there belongs to the token in front.

The formatter and the analyzers are covered by the draft. The code fixes are the class it leaves out. Every member found:

| Member | Shape | On `main` | Twin | Against |
|---|---|---|---|---|
| RH5001 to RH5010, RH5012 to RH5019, RH5021, RH5029 | comment behind the previous statement | comment torn off its line, column 1, trailing whitespace left | blank line below the comment | SHARED-STMT-004, its `Why:` |
| RH5030 | comment behind the closing brace | the same | the same | question 6 |
| RH3208 | comment behind the local function | comment in column 1, no blank line | comment stays, blank line | question 6 |
| RH5405, RH5406, RH5407 | comment behind the header or behind the body | an empty line inserted; a following `else` pulled up to `} else` | neither | SHARED-BRACE-002 ("MUST NOT insert a blank line"; the comment stays on the body's last line) |
| RH5406 | comment behind the header, body spans lines | no fix | fixed | same |
| RH5101, RH5102, RH5109 | `M /** note */ (` | no fix | fixed | RH5102, RH5109: a comment on the line of the token in front of `(` MUST NOT withhold the fix; RH5101-004 likewise |
| RH5107, RH5108 | the same shape | no fix | fixed | the same sentence |
| RH7004 | `using var s = ...; /// resource` | no fix | fixed, comment behind the header | the comment behind the declaration MUST stay behind the header |
| RH5114 | several comments in the gap, or one that spans lines | no fix | fixed; for a comment that spans lines the second directive stays on its last line | RH5114-003, decision 1 |
| RH3103 | `Nullable</** a */ int /** b */>` | no fix | `/* a */ int /* b */?` | RH3103-004 |
| RH3102 | `; /// done` | fix offered, comment moved to column 1 | withheld | RH3102-004 |
| RH3102 | `{ /// c` above `;` | withheld | fixed | RH3102-004, the comment is not the statement's |
| RH7102 | last constant followed by `/// c`, then `}` | no fix | fixed, comment travels | SHARED-ORDER-002 |
| RH7108 | `/** c */ add` | no fix | fixed (see *Follow-up candidates*) | rare |
| RH5203 | comment line above the argument | comment keeps its column | moves with the argument | question 5 |
| RH5306 | comment inside the pattern | reported | not reported | open question 4 |
| RH7501 | any such comment | no fix | fixed | stated in RH7501 on purpose; leave it |

Members that hold: RH5011 on a comment behind `break;`, RH7101, RH5104, RH5205, RH5206, RH5301 to RH5305, RH5308, RH5403, RH2001 to RH2005, RH3003 to RH3006, RH3101, RH3104 to RH3107, RH3202, RH3203. There the result differs from the twin only as the draft states or by the one column of the longer delimiter. RH5011 below a `///` run is one more: `break; /** x */` with a `///` run under it gets its blank line below the whole run, consistent with a run being one comment.

Reproduction, `scripts/apply-fix.sh <rule> <dir>`:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        } /// note
        a++; /// other
        if (a > 1)
        {
            a++;
        }
    }

    int F(bool b)
    {
        int L(int x) => x; /// local
        if (b)
            return L(1); /// one
        else
            return L(2);
    }
}
```

Observed, changed lines only (`·` marks a space at the end of a line):

```text
RH5030
-        } /// note
+        }·
+
+/// note

RH5002
-        a++; /// other
+        a++;·
+
+/// other

RH3208
-        int L(int x) => x; /// local
+        int L(int x)
+        {
+            return x;
+        }·
+/// local

RH5405
         if (b)
+        {
             return L(1); /// one
-        else
+
+        } else
+        {
             return L(2);
+        }
```

With `//`, each comment stays on its line, the blank line follows it, RH5405 inserts none, and the `else` keeps its own line. RH5405 on `if (b) /// head` with `return 1;` below also writes an empty line between the header and `{`.

The withheld fixes, on `void O /** note */ (int a, int b,` with `int c)` on the next line: RH5109 `no-fix-offered`; with `/* note */` it splits the parameters. `_ = N /** note */ (1, 2,` behaves the same way with RH5102.

## Breaking inputs

Classes: FC-001, FC-003, FC-004, FC-015, FC-016, FC-019, FC-021, FC-010, FC-013, FC-033.

**Trivia in a gap** — each for `///`, `/** */`, and a `/** */` that spans lines; under LF and CRLF:

| Input | Existing test |
|---|---|
| RH5030, RH3208, one statement rule, RH5405 and RH5407: comment behind the code in front of the gap | none found; `VerifyNoFixIsOfferedWhenDelimitedDocumentationCommentHoldsEveryLineBreak` (RH5030) pins only the comment that holds every line break |
| the same with a second comment line, or a directive, below the first | none found |
| RH5405: comment behind the header; behind the body with an `else` below | none found |
| RH5101, RH5102, RH5107, RH5108, RH5109: comment in front of `(` on its line | none found; the `VerifyDocumentationCommented...IsNotOfferedACodeFix` tests pin comments inside the list and must stay |
| RH7004: comment behind the declaration | none found |
| RH3102: `; /// done`, and `{ /// c` above `;` | `VerifyDocumentationCommentedEmptyStatementIsNotOfferedACodeFix` pins the comment above, which must stay withheld |
| RH3103: comment inside the angle brackets | none found; `DocumentationCommentBehindTheTypeWithholdsTheFixInEveryDocumentationMode` pins the one behind `>` and must stay |
| RH5114: two comments in the gap; one that spans lines | `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` pins the opposite for one comment |
| formatter: misindented `///` run on its own line, two lines; both markers are aligned today and must stay so | FMT-INDENT-008 tests cover a documenting comment; none found for this one |
| formatter: `a++; // one` with `/// two` below; blank line above `/// two` today, must stay | none found |
| formatter: comment in front of a query clause, an array element, a chain link, a using directive, an accessor | `DocumentationCommentThatDocumentsNothingTests` covers some positions; compare first |
| a comment detached by an ordinary comment (`/// a`, `// b`, `/// <summary>` above a member): `/// a` documents nothing | none found for RH5020, RH8301, RH8303, RH8305 |

**Both sides of a removed token** — the RH3201 fix, once it removes these comments. The trivia of a `///` holds its own line break, so the twin's code path does not carry over:

- `a++; ///` above a statement (the line break stays); `///` alone on a line; the last line of a run; the middle line of a run behind code; at the end of the file with and without a line break; directly above and below `#region`.
- `/** */` between tokens: `N(1, /** */ 2)`; `return/** */a;` and `int/** */a` (the twin gets no fix, the tokens would merge); `a/** */ / 2`.
- Fix All over two of them on one line and on neighbouring lines.

**Documentation-comment ownership** — the RH3201 fix must not turn a remark into documentation: an empty `//` or `/** */` that stands between a detached comment and the documentation of a member, both kinds, in front of and behind an attribute list. The deferred entry `rh3201-fix-joins-detached-doc-comment.md` holds the `//` case.

**Documentation mode** — every new analyzer test in `None` as well as `Parse`; SHARED-COMMENT-001 demands one verdict.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter: documentation-comment, blank-line, cleanup, and using phases | must change, as the draft states |
| RH3201, RH5020, RH8301 to RH8305, RH8307 analyzers | must change |
| RH8308, RH5306 analyzers | per open questions 1 and 4 |
| RH8401 | must stay (answer 3); an empty `///` then carries RH3201 and RH8401 |
| RH5114 fix; RH3201 and RH5020 fixes | must change |
| Statement blank-line fixes, RH5405 to RH5407 fixes | must change: unchanged requirements already demand the output; missing in the change doc |
| RH5030, RH3208 fixes | per question 6 |
| RH5203 fix | per question 5 |
| RH5101, RH5102, RH5107 to RH5109, RH7004, RH3103, RH3102, RH7102 fixes | see *Internal choices* |
| Fix All | must stay; the RH3201 cells above need it |
| `Reihitsu.Core` | `DocumentingCommentUtilities` stays the one owner; `ContainsNonDocumentationCommentOrDirective` loses its only caller when question 4 is answered A |
| Rule pages | must stay, apart from RH5020; the ones I read still hold |
| `documentation-comments-behind-code.md` | must stay |

## Refuse option

- **Whole change:** leave the formatter as it is. It would contradict answers 1 to 5. Not recommended.
- **Tearing fixes (statement rules, RH5030, RH3208, RH5405 to RH5407):** withhold the fix when a comment that documents nothing starts behind the code in front of the gap. One check on the cause, next to one helper that all statement rules share. Against that, giving the twin's output changes the same places. The class is rare (no such comment in `src/`), so either is allowed, but SHARED-STMT-004 would then need an exception. I recommend the twin's output, and refusing if it needs more than a small change per place.
- **Withheld fixes (RH5101, RH5102, RH5107 to RH5109, RH7004, RH3103, RH7102):** already refused today. Stating that refusal costs one sentence per spec and no code. This is a supported end state.
- No shape needs to be declared unsupported.

## Output questions

On the four open questions of `02-spec-author.md`:

- **1 (RH8308):** complete. `/** */` is never reported by it. The rules that read documentation trivia directly are RH8304, RH8305, RH8307, RH8308, and RH8204; RH8204 is already settled.
- **2 (RH5020, build without documentation parsing):** B contradicts SHARED-COMMENT-001, whose verdict must not depend on the parsing and which RH5020 now uses. B needs an exception there.
- **3 (later `///` line):** the neighbour is missing. Input `a++; // one` with `/// two` on the next line: the formatter puts a blank line above `/// two`, so RH5020 reports it under A and B alike. Show it with the question, so A reads "a line of the same `///` comment", not "any `///` line below a comment behind code". Answer 12 of `documentation-comments-behind-code.md` already says that further `///` lines belong to the comment that stays.
- **4 (RH5306):** complete.

### 5 · RH5203 · Multi-line arguments should be aligned — a `///` or `/** */` comment line above the argument

Input:

```csharp
class C
{
    void M(int a, int b)
    {
        M(1,
            /// two
            2);
        M(1,
            /** two */
            2);
        M(1,
            // two
            2);
    }
}
```

Before (`main`): all three arguments are reported. The fix moves the `//` comment with its argument and leaves the other two:

```csharp
class C
{
    void M(int a, int b)
    {
        M(1,
            /// two
          2);
        M(1,
            /** two */
          2);
        M(1,
          // two
          2);
    }
}
```

After, A (recommended):

```csharp
class C
{
    void M(int a, int b)
    {
        M(1,
          /// two
          2);
        M(1,
          /** two */
          2);
        M(1,
          // two
          2);
    }
}
```

After, B: unchanged. The spec states this exception today, and `FixLeavesADelimitedDocumentationCommentLineAboveTheArgumentInItsColumn` pins it.

This is the only alignment fix with such an exception. A comment behind the comma, `M(1, /// one`, stays there under A and B.

Why A: such a comment is an ordinary comment, and the formatter already aligns all three.

### 6 · RH5030 · Blank line after closing brace, and RH3208 · Expression style local functions should not be used — a `///` or `/** */` comment behind the brace

The spec both fixes share says the blank line goes to the start of what belongs to the next statement, and that is where the parser puts this comment. Read literally it gives the output on `main`; for a `//` comment the same fixes give A.

Input:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        } /// note
        a++;
    }

    int F(int a)
    {
        int L(int x) => x; /// local
        return L(a);
    }
}
```

Before (`main`), the comments in column 1 and a space left behind each brace; `/** note */` is the same:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        } 

/// note
        a++;
    }

    int F(int a)
    {
        int L(int x)
        {
            return x;
        } 
/// local
        return L(a);
    }
}
```

After, A (recommended):

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        } /// note

        a++;
    }

    int F(int a)
    {
        int L(int x)
        {
            return x;
        } /// local

        return L(a);
    }
}
```

After, B: no fix offered for such a statement; both diagnostics stay.

The neighbour, a comment on a line of its own below the brace, stays directly above the statement under A and B, with the blank line above it.

Why A: a `//` comment there gives this output, and so does the formatter.

The lead may decide this one without asking: B only withholds a fix for a rare class, and the output on `main` is one nobody would choose.

## Internal choices

- **Scope of the code fixes.** Option 1: this run repairs the tearing fixes, whose requirements are unchanged, and leaves the withheld ones withheld, stated in their specs. Option 2: it repairs all of them. I recommend 1; the withheld class is rare and nothing is damaged. The sentence "MUST NOT withhold the fix" in RH5101, RH5102, and RH5107 to RH5109 then needs its exception, otherwise the code stays in breach of the spec.
- **RH3102:** withhold for `; /// done`, as RH3102-004 demands. `{ /// c` above `;` may stay withheld.
- **Change-doc entry 6 is a list.** It names the fixes that lay out through the formatter. Its cause is "every fix that places, moves, or guards a comment that documents nothing". The members it leaves out are the table above.
- **SHARED-AFTERBRACE-001 speaks of leading trivia.** Stated by its cause: a comment that starts behind the brace belongs to the brace's line. This follows question 6.
- **The other requirements of the diff are stated by the cause.** I found no other list.

## Issue goals

The issue is agent-filed. Its goal, one treatment for a comment that documents nothing, serves its purpose. Most of its listed instances already hold on `main` (`00-lead.md`, *Intake check*) and need a test at most. I would drop none. No goal needs the code fixes named above; they follow from the principle, not from the issue's list.

## Architecture findings

**Which line a comment belongs to has several owners in the code fixes.** `BlankLineCodeFixUtilities.InsertBlankLineBefore` (statement rules), the RH5030 and RH3208 fixes, the brace fix behind RH5405 to RH5407, `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective` (list fixes), and the RH7004, RH3102, and RH3103 fixes each read it from the token that holds the trivia. The formatter decides it in `KeptDocumentationComments`. The table above shows them disagreeing. The input class is rare, so *Refuse the class first* applies where the output is not already demanded.

## Follow-up candidates

- **RH7108, accessor behind a `/* c */` on its line.** The fix that moves `/* c */ add { ... }` above `remove` writes the whole accessor in column 1. This is an ordinary comment, so it lies outside the issue. Text is kept, only the indentation is lost. Damages user code: no. No corpus hit.
- **Deferred entries to re-check after this run**, because their shape holds a comment that documents nothing: `rh3201-fix-joins-detached-doc-comment.md`, `rh3004-doc-comment-behind-opening-brace.md`, `blank-line-before-doc-comment-behind-lambda-attribute-list.md`, `doc-comment-between-case-label-and-section-block.md`, `rh5403-doc-comment-between-header-and-brace.md`, `rh5104-doc-comment-behind-opening-brace.md`, `doc-comments-separated-by-blank-line-at-end-of-file.md`. I did not run them.
