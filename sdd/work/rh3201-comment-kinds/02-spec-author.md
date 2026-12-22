Role: spec author
Commit: 580a671
Verdict: change doc written

Change doc: `sdd/changes/2026-12/rh3201-empty-line-between-comments.md` (Draft). Spec: `sdd/specs/analyzer/RH3201.md`. Rule page: `documentation/rules/RH3201.md`, one sentence. No diagnostic or code-fix text changes.

Two cases are left open by the answers 1A to 4A. Neither RH3201-001 nor RH3201-002 decides them, and the change doc does not list them. They must be answered before their tests are written; everything else can be tested as the spec stands.

## Changed requirements

- RH3201-001 — An empty comment is reported — changed: names the conditions under which an empty comment is reported.
- RH3201-002 — An empty line inside a block of comments is not reported — changed, new title: covers every ordinary comment, on one line or several.

`Uses` gains SHARED-COMMENT-001. No ID is added or retired; the ledger is unchanged.

## Examples for the tests

RH3201-001 (4 blocks) and RH3201-002 (4 blocks); from the change doc, the fix result under *an empty `//` that shares its line*.

Existing tests whose expected values the change makes stale, all without a requirement tag: `EmptyCommentsNextToBlockCommentLinesAreReportedAndRemoved` (1A), `EmptyLineAboveTripleSlashCommentInMethodBodyIsReportedAndRemoved` (3A), `TrailingEmptyCommentBetweenCommentLinesIsNotReported` (4A).

## Examples checked

The `csharp` blocks of RH3201-001, RH3201-002, and the change doc were extracted with the marks removed (21 files, outside the repository). `scripts/compile-fixture.sh`: 21 compiled, 0 with errors. `scripts/apply-fix.sh RH3201`, LF and CRLF: no parse error, no invalid result, every fixture converged. `--diagnostics-only` against the marks:

- RH3201-001 block 1 (basic) and block 4 (documentation comments): today's diagnostics equal the marks.
- RH3201-001 block 2 (shared line): compiles; today misses the three `//` of `_a`, `_e`, and `_g`, which is the change of 4A.
- RH3201-001 block 3 (blank line or code next to it): compiles; today misses the last one, below the string.
- RH3201-002 blocks 1 to 4: compile; today reports the comments of `_c` to `_f`, all of blocks 2 and 3, and both of `_b` in block 4. These are the changes of 1A, 2A, and 3A; the rest is unreported, as the spec states.
- Change doc: every "Before" equals today's output; the "After" blocks compile and are not built yet.
- The fix behind a directive was run without comment lines around it (`#pragma`, `#if`, `#else`, `#endif`): it removes the comment and the space in front of it, as the change doc shows.
- The 9 `csharp` blocks of the questions below compile; `--diagnostics-only` gives exactly the marks of every "Before" block, and the fix gives the shown "Before" result of question 2.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed (one `Why:` sentence of RH3201-001 reworded afterwards, no ID touched).

## Output questions

`{|RH3201:…|}` marks a reported comment.

### 1 · RH3201 · Comments must contain text — an empty line next to a comment that shares its other end with code

Input:

```csharp
class C
{
    int _a; /* First,
               continued. */
    //
    // Second.
    int _b;

    // First.
    //
    /* Second. */ /* More,
                     continued. */ int _c;
}
```

Before (`main`): both are reported, and the fix removes their lines.

```csharp
class C
{
    int _a; /* First,
               continued. */
    {|RH3201://|}
    // Second.
    int _b;

    // First.
    {|RH3201://|}
    /* Second. */ /* More,
                     continued. */ int _c;
}
```

After, A (recommended): unchanged from today; both are reported.

After, B: neither is reported; the code stays as the input shows it. Only code on the line directly next to the empty comment counts, or behind a comment that starts that line.

The other side of the boundary, under A and B alike: with the code on the neighbouring line, or behind the one comment below, the empty line is reported; with no code on any line of the comment, it is not.

```csharp
class C
{
    int _a; // First.
    {|RH3201://|}
    // Second.
    int _b;

    // First.
    {|RH3201://|}
    /* Second,
       continued. */ int _c;

    /* First,
       continued. */
    //
    // Second.
    int _d;
}
```

Why A: a comment that starts behind code is a remark on that code, as `int _a; // First.` is, whether or not it runs on to the next line.

_For the lead, not part of the question:_ RH3201-001, RH3201-002. The wording of answer 2A excludes only a comment that shares its *last* line with code, which reads as B for `_a`; its reason compares with a comment on a single line, which reads as A.

### 2 · RH3201 · Comments must contain text — two empty comments on one line between comment lines

Input:

```csharp
class C
{
    // First.
    /* */ /* */
    // Second.
    int _a;

    // First.
    /* */ //
    // Second.
    int _b;
}
```

Before (`main`): the `//` is not reported, the other three are.

```csharp
class C
{
    // First.
    {|RH3201:/* */|} {|RH3201:/* */|}
    // Second.
    int _a;

    // First.
    {|RH3201:/* */|} //
    // Second.
    int _b;
}
```

The fix removes the first line and leaves `//` on the second:

```csharp
class C
{
    // First.
    // Second.
    int _a;

    // First.
    //
    // Second.
    int _b;
}
```

After, A (recommended): none is reported; the code stays as the input shows it. A line that holds nothing but empty comments, each of them starting and ending on it, is an empty line.

After, B: all four are reported.

```csharp
class C
{
    // First.
    {|RH3201:/* */|} {|RH3201:/* */|}
    // Second.
    int _a;

    // First.
    {|RH3201:/* */|} {|RH3201://|}
    // Second.
    int _b;
}
```

Fix All removes both lines. Fixing one comment at a time leaves the other one alone on its line, where it is a paragraph break and no longer reported:

```csharp
class C
{
    // First.
    /* */
    // Second.
    int _a;

    // First.
    //
    // Second.
    int _b;
}
```

The other side of the boundary, under A and B alike:

```csharp
class C
{
    // First.
    /* a */ {|RH3201://|}
    // Second.
    int _a;

    // First.
    {|RH3201:/* */|} // Second.
    // Third.
    int _b;

    // First.
    /* */
    // Second.
    int _c;
}
```

Why A: the line separates the two paragraphs, and the result does not depend on how the fixes are applied.

_For the lead, not part of the question:_ RH3201-001, RH3201-002, SHARED-FIX-002. The wording of answer 4A ("behind another comment") reads as B; the reasons of 1A and 4A read as A. Under B, Fix All and the single fixes applied one after another differ, which SHARED-FIX-002 does not allow, so B also needs an exception there or a further change. B's Fix All result is read from `DocumentOrderFixAllProvider`, not run; the rest of "Before" was run.

### 3 · Rule page of RH3201 — last sentence of the description

Before (`main`):

```text
An empty `//` line between two other `//` lines is a paragraph break and is not reported.
```

After, A (recommended):

```text
An empty comment line between two other comment lines is a paragraph break and is not reported.
```

After, B: the sentence stays as it is.

Why A: the old sentence reads as if an empty `/* */` line in a comment block were reported.

## Internal choices

- A line that holds several comments and no code (`/* a */ // First.`) counts as a comment line: pattern of 1A, whose boundary excludes a line that holds "code or no comment". Alternative: ask it.
- An empty `//` behind a preprocessor directive between two `//` lines is reported: pattern of 4A, whose reason is that it separates no paragraphs. Alternative: ask it.
- A line of a string literal that starts with `//` is code. Today an empty `//` below it goes unreported, against RH3201-001 on `main` ("does not start with a comment"), so this brings the code back to an unchanged requirement; the change doc lists it. Alternative: leave it out; the changed RH3201-001 decides the case either way.
- An empty `/* */` that spans several lines is itself always reported, and counts as a neighbour like any comment that spans several lines (2A and decision 2 of `00-lead.md`). The fix then leaves an empty `//` next to it, where today both go. Alternative: ask it.
- The rule page changes, because an empty `/* */` line in a comment block is a normal case. The exact text is question 3.
- The spec states RH3201-001 by conditions instead of "every empty comment except RH3201-002", since that wording would decide questions 1 and 2. After the answers, both requirements need one phrase each and the change doc a decision, and an entry if the output changes.

## Follow-up candidates

- The RH3201 fix joins a detached `///` comment to a member's documentation: as in `01-spec-author.md`, unchanged by this draft; the diagnostic stays required by RH3201-001. The fix alters what a comment documents; no corpus hit in `src/`, `thoenissen/Scruffy` not searched.

## Architecture findings

_None._
