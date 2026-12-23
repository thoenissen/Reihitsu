Role: skeptic
Commit: 2e3ecc77a89754ba00f805b002b9d2e3f330dbf1
Verdict: output question

All three issues are real, and the maintainer's seven answers fit the code. The change can proceed after six output questions (*Whole run*; the four open ones, two of them corrected, and two new ones) and after the requested amendments A1 to A8. A1 and A2 have to be done before tests are written: the draft lets RH8302 and RH7207 report the formatter's own output for good.

How the outputs below were obtained: one fixture per shape (119 shapes for `/** x */`, 134 for `/// x`), each run through `scripts/format.sh` on `main` twice, once as written and once with `/* x */` or `// x` instead. *Oracle* is the second output with the delimiters written back. All ordinary-comment outputs are stable on a second run. Each oracle output was then compiled with the compiler of the repository's analyzer version and all analyzers, and its diagnostics were compared with those of its ordinary-comment twin. "RH8302 fix" and similar: `scripts/apply-fix.sh`.

## thoenissen/Reihitsu#962

### Premise

Real, with two instances gone. `DocumentationCommentUtilities.DocumentsFollowingCode` asks only whether the owning token is the first token of its parent, so statements, arguments, parameters, accessors, clauses, `=` of an initializer, query clauses, and `{` of a block all count as documented. The caller is the CLI (whole-document formatting), and every code fix that formats a node holding the shape. Both instances behind a binary operator and behind a field's type are refused today (FMT-UNSUP-011, FMT-UNSUP-004).

Severity is low: RH5104 reports every such comment, RH8401 reports every such `///` comment, and its fix turns it into `//`. No file in this repository's `src/` holds the shape (`rg`); `thoenissen/Scruffy` was not checked. The shape is therefore a rare input by `sdd/policy.md`.

### Mechanism and candidates

A documentation comment written behind code is filed by the parser under the token behind it, and each component that reads that token's leading trivia decides for itself whether the comment belongs to the line in front or to the token. Membership: every component whose decision reads whether a comment stands in a token's leading trivia. Dispatch: `SyntaxToken.LeadingTrivia` holding `SingleLineDocumentationCommentTrivia` or `MultiLineDocumentationCommentTrivia`, for every token kind.

### Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-004, FC-007, FC-010, FC-012, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-026, FC-027, FC-028, FC-030, FC-031, FC-032, FC-035. Matrices that apply: *Trivia in a gap*, *Documentation-comment ownership*, *Both sides of a removed token* (comma, `;`, accessor braces, and moved using directives), *Parents of the handled node*, *Picking the last element* (the last using directive).

**Defect class 1 — a layout rule reports the formatter's new output (FC-013, FC-012).** Checked: all RH rules over all oracle outputs and over the change doc's *After* blocks. Failing members, all of them:

| Rule | Input (formatter's new output) | Today | Draft |
|---|---|---|---|
| RH8302, `/** */` | `a++; /** x */`, blank line, `return b;` | reported; the fix removes the blank line that FMT-BLANK-001 inserts and RH5008 asks for | still reported: RH8302-002 exempts `///` only |
| RH8302, `/** */` | the change doc's own *After* of entry 10 (line 15), and the `break; /** g */`, blank line, `case 5:` of the FMT-BREAK-033 example | reported | still reported |
| RH8302, `///` | the same | reported | exempt (question 2) |
| RH7207, both forms | `using System; /// x`, blank line, `using Microsoft.Win32;` — the first two lines of the draft's RH8302-002 example have this shape | reported; the twin with `// x` is not | not mentioned; SHARED-USING-008 and SHARED-USING-011 count only the line breaks in front of the first comment in the directive's leading trivia, so their text demands the report |
| RH8303, RH8301, RH8304, RH8305, RH8307 | behind any code | reported | exempt |

No other rule differs between an output and its ordinary-comment twin, apart from RH8401 and RH5104, which are about the comment itself.

**Defect class 2 — a rewrite turns a comment that documents nothing into documentation.** The cause: the rewrite removes or moves what stands between the comment and a declaration, so the comment's token becomes the first token of a declaration. Members, from the transforms and phases that delete or move tokens (oracle outputs that lose their CS1587):

| Rewrite | Input | `main` | Draft |
|---|---|---|---|
| using directives sorted | question 1 | comment leads the next directive | decided (FMT-USING-006) |
| get-only member converted | question 4 | not converted | decided (FMT-DOC-014) |
| `;` behind a declaration's `}` removed | `} /** x */ ;` in front of `class E`, or in front of `int A;` in a type | the comment moves to `E` and documents it | not mentioned. FMT-STRUCT-031 is unchanged and decides it (its example says that `/** c */` then documents `C`), but FMT-DOC-003 as drafted says that such a comment MUST NOT move (A4) |
| `class C { } /** x */ ;` in front of `class E` | the same, with the empty type converted | as above | as above |
| empty type with the comment between its braces | `class C { /** x */ }` | braces kept, stable | holds |
| trailing comma removed; accessor braces with a `set`; inserted braces; expression body to block; attribute lists split or merged | — | — | hold: no declaration follows, or the comment still stands behind other tokens |

**Candidate inputs for the tests.** Every shape for both forms, LF and CRLF, two passes; "none found" where no existing test was found by requirement tag or text.

- Class 1 rows, as analyzer tests on the output, and one formatter output of each fed to RH8302 and RH7207: none found.
- Class 2, both `;` rows: `DeclarationClosingBraceSemicolonRemovalTests` pins the comment in front of the `;`; check whether it holds one on the brace's line.
- Using directives: three directives with a comment each; the comment of the directive sorted last with and without `/// <summary>` on the class below; with `// note` in front of that summary (detached, so it travels); with a `#pragma` in front of the class; in front of `[assembly: …]`; inside `namespace N { }`; `/* c */ /** a */ /* d */` behind one directive; `/// a`, then `// lead` on its own line; one group with an authored blank line (`using System; /// x`, blank line, `using System.Linq;`, where the `//` twin loses the blank line and is reported by RH7207). `UsingDirectiveOrderingTests` and `UsingDirectiveOrderingRewriterTests` pin some of today's outputs and change.
- RH7201 to RH7207 fixes, which run the using phase alone, on the same inputs. Today, RH7201 on `using Microsoft.Win32; /// m`, `using System.Text; /// a`, `using System; /// s` gives `/// a`, `using System; /// m`, `using System.Text;`, blank line, `using Microsoft.Win32; /// s`: every comment ends up at another directive. None found.
- Removed or moved tokens: comma at a line start in an argument list, a parameter list, an array, an object initializer, and an enum (A3); trailing comma of an enum and an initializer with the comment in front of and behind it (`TrailingCommaDocumentationCommentTests`).
- A detached comment: `int A; /** c */ /* x */ /** d */ int B;` — `/** c */ /* x */` stay behind `A`, `/** d */` starts a line. The other side: `int A; /** c */ // x` in front of `int B;`, where `c` documents `B` and moves. A directive instead of `/* x */`. None found.
- Declarations: field, method, enum member, type, delegate, extension block (the compiler accepts documentation there). Not declarations: local function, top-level statement, namespace, accessor.
- `/** */` that spans lines, behind a statement, a brace, and inside an argument list; its later lines keep their columns.
- Wrap by width with the comment in the wrapped gap: `M(<long>, /** x */ <long>)` gives the line break behind the comment.
- `else /** x */ if`, `else /// x` in front of `if`, `L: /** x */ a++;`, `L: /// x` in front of a statement, `if`/`else` bodies nested in each other, `{/** x */a++;`.
- End of the file: `} /// x` with a final line break. `main` keeps that line break, the `//` twin loses it, and RH5603 reports the kept one. FMT-CLEAN-005 and FMT-DOC-014 together remove it. None found.
- Node-level entry points: a statement, an argument list, and a block whose first token carries the comment behind the code in front of the target (FMT-PIPE-018, `ReihitsuFormatterNodeBlankLineTests`), and a target whose last token has the comment behind it, outside the target; layout-only mode with `M(1, /// x` in front of a kept part (FMT-PIPE-037).
- Fixtures compared with an ordinary twin must use a twin of the same length (`/*= x */`); with `/* x */`, a brace aligned behind the comment is one column off.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Documentation-comment phase, structural, using, line-break, switch-brace, blank-line, spacing phases | must change |
| Cleanup phase | must change only for the end-of-file case |
| Precheck, region phase | must stay |
| RH8301 to RH8305, RH8307 | must change; RH8302 for both forms |
| RH7207 (report), RH7201 to RH7206 (fix results) | must change; missing from the draft |
| Fixes that format through the formatter | results change (entry 12); their guards must stay, also RH5114, RH7501, RH5412 to RH5418, which refuse documentation comments |
| RH5104, RH8401, RH8309, RH5033 to RH5049 | must stay |
| `Reihitsu.Core` | must change (*Architecture findings*) |
| Rule pages | must stay, once RH8302 and RH7207 agree with the formatter |
| `sdd/formatter-architecture.md` | must change: its row of the documentation-comment phase names today's guards |

### Refuse option

- **Leave everything as it is.** No production line. It contradicts answers 1 to 3 and 7, so it is no longer open.
- **Move less, lay out nothing** (only the condition for moving changes). A few lines, but `a++; /** x */ b++;` then stays on one line, and `[Obsolete] /** x */ void M()` as well. It contradicts answer 2.
- **The requested change.** It touches seven phases, two shared policies, and seven analyzers. In return, special cases that exist only because these comments lead a token lose their reason: the condition for `/** */` in the documentation-comment phase, the placement of a token behind a leading documentation comment in the line-break phase, and the comment check of the using phase.
- **Declare the shape unsupported.** Span: a `///` or `/** */` comment behind another token or comment on its line, from that token through the token behind the comment, when SHARED-COMMENT-001 says it documents nothing. It would delete the special cases above and every new case of the draft. It would refuse each file with a remark such as `a++; /// note` or `Foo(1, /** x */ 2)`. Rare, but the maintainer decided the output of exactly this class in answers 1 to 3 and declined the declaration for one position in answer 7, so no new question is needed.

### Output questions

See *Whole run*.

### Internal choices

- FMT-DOC-003 names the using exception, and FMT-USING-006 states it. Recommended owner: FMT-USING-006 alone, because the RH7201 to RH7207 fixes run the using phase without the documentation-comment phase (FMT-PIPE-030); FMT-DOC-003 only points there.

### Issue goals

- "Expected: the input unchanged" for the second example (`1 + /// stray`): drop. The file is refused as unsupported, which also leaves it unchanged.
- "Relocated only in front of a node that can be documented": keep, but the condition is SHARED-COMMENT-001, which also covers a detached comment in front of a member. Decided by answer 1.

### Architecture findings

1. **Two owners of "documents a declaration".** `DocumentationCommentUtilities.DocumentsFollowingCode` in `Reihitsu.Core` serves the formatter, `IsLeftAsWritten` (RH8301, RH8304, RH8305, RH8307), and `GetDocumentationCommentsBehindCode` (RH8302, RH8303). `CommentPositionUtilities.GetDocumentingCommentsStart` in `Reihitsu.Analyzer` implements SHARED-COMMENT-001 for the position rules. They disagree on `a++; /// x` in front of `b++;`. The formatter cannot reference the analyzer project, so a second implementation of SHARED-COMMENT-001 in the formatter would be the third copy (FC-015).
2. **"Which line does a comment behind code belong to" is decided per component.** Brace insertion, get-only conversion, the two trivia builders of the using phase, the line-break phase's placement behind a documentation comment, the switch-brace phase, the blank-line phase, the spacing phase, and RH7207 each read the leading trivia. FMT-DOC-014 states one rule for all of them, but the structural transforms run before the documentation-comment phase, and the using phase also runs alone. The class-1 and class-2 rows are places where they disagree.

### Follow-up candidates

- The RH5405 fix on `if (a > 0) a++; /// x` in front of `b++;` writes an empty line between `a++; /// x` and the new `}`; with `// x` it does not. Damages no code; no corpus hit in `src/`. Deferred register.

## thoenissen/Reihitsu#1533

### Premise

Real for the brace and for an earlier comment. `IsMovableDelimitedDocumentation` lets only the first comment of a leading trivia move and none behind a block's opening brace. The switch-label part was overtaken by FMT-BREAK-033 to FMT-BREAK-035 and is now reversed by answer 3.

### Mechanism and candidates

_N/A_ (behavior change).

### Breaking inputs

- *Documentation-comment ownership*, both forms: in front of the first attribute list (documents, moves); between two attribute lists, between the attribute lists and the first modifier (documents nothing, stays); in front of a declaration without either. A comment between two modifiers is refused (FMT-UNSUP-017). `DelimitedDocumentationRelocationTests` and `DelimitedDocumentationRelocationPhaseTests` pin today's outputs.
- `{ /** a */` in a class, struct, interface, record, union, enum, and extension block, with the member on the next line, on the same line, with a blank line between, and with a `#region` below; a brace whose type has no member (stays). `CommentBehindOpeningBraceTests` and `InlineDocumentationCommentIndentationTests` pin today's outputs.
- `{ /* a */ /** b */ int A; }`: `/* a */` stays behind the brace, `/** b */` starts the next line without a blank line. None found.
- `/** a */ /** b */ /** c */` in front of one member: three lines. None found.
- Enum members: `A, /** x */ B` (`EnumMemberLineStartTests`), and comma-first `A⏎, /** x */ B`, see A3.
- The *After* outputs of the change doc's entries 8 and 9 are clean for every layout rule.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Documentation-comment phase, blank-line phase (`/* a */` above `/** b */`) | must change |
| RH8303 | must stay: it does not cover a `/** */` comment behind code; the formatter does more (P11) |
| RH5022 | must stay |
| Everything else | as for #962 |

### Refuse option

Keep `/** */` where it is behind a brace and behind an earlier comment: no production line, today's difference between the forms remains. Contradicts answers 4 and 6, so it is closed. Declaring it unsupported would refuse documented members in ordinary one-line types; not recommended.

### Output questions

_None of its own._

### Internal choices

_None._

### Issue goals

- Option C for code behind the comment (`class D { /** d */ int A; }`): dropped by answer 5; the pull request states the difference.
- "One rule behind a switch-label colon", option C: replaced by answer 3, which gives the opposite placement.

### Architecture findings

As for #962.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2111

### Premise

Real: `where x > 0 /** c */ select x` is split with a blank line on `main`, also without the parentheses and also in front of `orderby` and `where`. It is an instance of #962's mechanism, not a query defect, and no requirement decided it, so the label `bug` is not right; the lane is.

### Mechanism and candidates

That of #962: the clause's keyword is the first token of its clause.

### Breaking inputs

Between each pair of clause kinds, once on one line and once with the next clause on its own line (oracle: the comment ends the previous clause's line); behind the comma of an `orderby`; `///` in front of a clause. RH3007 reports query syntax itself. `OrderByClauseLayoutTests` pins today's wrapped `orderby`; for the other clauses, none found.

### Surfaces

As for #962; no query-specific component is involved.

### Refuse option

Declaring the gap unsupported was asked and declined (answer 7).

### Output questions

_None._

### Internal choices

_None._

### Issue goals

"A requirement states the handling, with a covering test": keep; FMT-DOC-014 carries it.

### Architecture findings

As for #962.

### Follow-up candidates

_None._

## Whole run

### Output questions

For the lead's batch. Numbers 1 to 4 are those of `02-spec-author.md`; 3 is unchanged, and I agree with its recommendation. Numbers 5 and 6 are new.

**1 · Formatter, and the fixes of RH7201 to RH7207 · a comment behind a using directive that sorting makes the last one, in front of a type** — input, Before, A, and B as in `02-spec-author.md`. Two additions:

- A third output, which the draft does not offer. It is unchanged by a second run of `main`, and the comment documents nothing:

  After, C (recommended):

  ```csharp
  using System.Linq;

  /// a
  using System.Text;

  class C
  {
      int _a;
  }
  ```

- Why C and not A: the change exists because moving such a comment turns a remark on one line into a remark on the next. A does that here — a remark on `System.Text` ends up at `System.Linq` — while C keeps it at its own directive. A's advantage is that it is today's output. B is not stable and changes the documentation of `C`; I confirm the correction.

**2 · RH8302 · the blank line behind a comment that documents nothing, behind code** — the question names only `///`; `/** */` needs the same answer, because RH8302 reports it as well:

```csharp
class C
{
    int M(int a)
    {
        a++; /** x */

        return a;
    }
}
```

Before (`main`): the formatter puts the comment on its own line and removes the blank line. RH8302 reports the blank line, and its fix removes it.

After, A (recommended): the formatter leaves the code unchanged, and RH8302 does not report either form.

After, B: the formatter leaves the code unchanged, and RH8302 still reports the blank line. Its fix removes it, and RH5008 then asks for it again.

**4 · Formatter · an accessor or a property with such a comment in front of its closing brace** — the draft keeps more than the question shows. Its reason (the comment would document the next member) does not hold for an accessor next to another one, so that case has to be shown too:

```csharp
class C
{
    int P { get { return 1; /** x */ } set { } }
}
```

Before (`main`), and After, A (recommended):

```csharp
class C
{
    int P
    {
        get
        {
            return 1; /** x */
        }
        set
        {
        }
    }
}
```

After, B (as with `/* x */`):

```csharp
class C
{
    int P
    {
        get => 1; /** x */
        set
        {
        }
    }
}
```

Why A: it is today's output, and FMT-STRUCT-012 already keeps a block with a comment in front of its closing brace, so nothing has to change. The two inputs can be answered differently: A for the property of question 4 is needed so that the comment does not document the next member. RH3209 reports the kept property and offers no fix, as today.

**5 · Formatter · further `///` lines below a `///` comment that stays behind code** (`FMT-DOC-003`). `02-spec-author.md` lists this as an internal choice, but the output differs, and SHARED-COMMENT-003 says the opposite of the draft: a `///` line that documents nothing is "an ordinary comment that ends with its line, like a `//` line".

Input:

```csharp
class C
{
    void M(int a)
    {
    a++; /// one
    /// two
    a--;
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(int a)
    {
        a++;

        /// one
        /// two
        a--;
    }
}
```

After, A (the draft, recommended): the lines are one comment, and the later lines keep the column they were written in.

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
    /// two
        a--;
    }
}
```

After, B: each line is a comment of its own, as with `//`.

```csharp
class C
{
    void M(int a)
    {
        a++; /// one

        /// two
        a--;
    }
}
```

Why A: it is what `main` does today in front of a closing brace, and it splits no comment that the parser reads as one, such as an XML element over two lines. The price is a line in the wrong column, which RH5204 does not report; RH8401 reports both lines, and its fix leads to B.

**6 · Formatter · several spaces in front of a `/** */` comment that stays** (`FMT-SPACE-013`, `FMT-SPACE-014`, `FMT-DOC-014`). The maintainer was told that the comment is laid out like `/* */`; the draft excepts the whitespace in front of it.

Input:

```csharp
class C
{
    void N(int a, int b)
    {
        N(1,    /** x */ 2);
        N(1    /** y */, 2);
    }
}
```

Before (`main`):

```csharp
class C
{
    void N(int a, int b)
    {
        N(1,

          /** x */ 2);
        N(1    /** y */, 2);
    }
}
```

After, A (the draft): unchanged from the input.

After, B (recommended): one space, as with `/* x */`.

```csharp
class C
{
    void N(int a, int b)
    {
        N(1, /** x */ 2);
        N(1 /** y */, 2);
    }
}
```

Why B: it is answer 1 without an exception. It also changes the second call, which FMT-SPACE-014 keeps today. Where the author wrote no space, `N(1,/** x */ 2)` stays without one in both, as with `/* */`.

### Requested amendments

None of these asks the maintainer anything beyond the questions above.

- **A1 — RH8302-002, FMT-BLANK-010's counterpart.** Exempt every documentation comment that FMT-DOC-003 keeps, `///` and `/** */` (class 1; question 2). Entry 11 of the change doc shows `///` only and needs a `/** */` line.
- **A2 — SHARED-USING-008, SHARED-USING-011, RH7207-001, and the change doc.** State that a documentation comment behind the previous directive trails that directive, so the blank line behind it is the blank line between the groups. Without it, RH7207 reports the formatter's output `using System; /// x`, blank line, `using Microsoft.Win32;` for good. Add to the change doc that RH7207's diagnostics and the results of the RH7201 to RH7207 fixes change; entry 12 leaves these fixes out.
- **A3 — FMT-BREAK-038.** The new text says that a documentation comment behind a comma "documents nothing there", but the requirement covers enum members, where it documents the member. `enum E { A⏎, /** x */ B }` gives `A,`, a blank line, `/** x */ B` on `main`, as FMT-DOC-001 and the last example of FMT-BREAK-065 demand. Except enum members.
- **A4 — FMT-DOC-001 and FMT-DOC-003: which tree is judged.** State that "documents a declaration" is read after the structural transforms, so `} /** x */ ;` in front of `class E` follows FMT-STRUCT-031 and moves to `E`. As drafted, FMT-DOC-003 forbids that move.
- **A5 — one cause instead of two lists.** FMT-USING-006 and FMT-DOC-014 each name one place where a rewrite would turn the comment into documentation. State the cause once — a rewrite of the formatter that would make such a comment document a declaration — with its members: sorting (question 1), the get-only conversion (question 4), and, as the one exception, the removed semicolon (FMT-STRUCT-031). FMT-DOC-014's "decides no conversion of a member" is wider than that cause; after question 4, say which reason keeps an accessor block.
- **A6 — SHARED-COMMENT-003 against FMT-DOC-003**, after question 5: with A, one sentence saying why the formatter reads a run of `///` lines as one comment while the rules report each line.
- **A7 — FMT-DOC-014 at the end of a file:** name FMT-CLEAN-005, so the line break behind `} /// x` goes as behind `} // x`.
- **A8 — wording.** FMT-SPACE-045 now reads "behind a `(`, of a `[`, of the `<`"; the two "of" have to go. FMT-PIPE's requirement on the split field (`pipeline.md`, "the documentation-comment phase starts the line of a documentation comment written behind code") holds only for a comment that documents the member behind it. `sdd/formatter-architecture.md` names guards the change replaces; update it with the implementation.

### Checked and held

- Question 12: "documents nothing" is stated by its cause (SHARED-COMMENT-001), not by a list; the positions in FMT-DOC-003 are marked as explanation.
- No node-level entry point gets a prediction. FMT-USING-006's condition reads the using phase's own result, not a later phase's.
- No layout rule other than those in class 1 reports an *After* output of the change doc, or an example of FMT-DOC-001, FMT-DOC-002, FMT-USING-006, or FMT-SWITCH-007 that shows an output.
- No intended fix or hoped-for verdict was in the prompt.
