Role: spec author
Commit: 474778904cf6411454ed4ce95c81eaba6cd66bfe
Verdict: shape question

No spec, change doc, or test-facing text is written yet. The answers to the two questions below decide whether FMT-BREAK-008 states today's output as a clarification (no change doc) or a new placement (change doc), and whether one condition or two are stated.

## Facts

`scripts/format.sh` on fixtures outside the repository. Every fixture and every output compiles (`scripts/compile-fixture.sh`), a second run changes nothing, and the 11 fixtures behind this table give the same output from CRLF input. Method body only; `{` is the opening brace of the block that is the section's first statement.

| Where the last comment in front of `{` starts | It ends on | `{` today | Specs |
|---|---|---|---|
| the label's line | the same line (`/* c */`, `/** d */`, several, `// c`) | own line; the comments stay on the label's line | decided, see below |
| the label's line | a later line | stays behind the `*/` | open, question 2 |
| a line of its own | the same line or a later one | stays behind the comment | open, question 1 |

- **First row, decided by unchanged requirements.** FMT-BREAK-008 asks the braces to stand on their own lines, FMT-BREAK-001 inserts the line break in front of the moved token so a comment that trailed the previous token stays, and FMT-BREAK-035 keeps every comment behind the label on the label's line. Together they give one output, today's. The issue's alternative, the comment moving with the `{` "as in front of a statement, FMT-BREAK-033", no longer has a basis: FMT-BREAK-033 to FMT-BREAK-035 now keep a comment behind the previous token, `/** */` included. Both questions show this row as the neighbour on the other side.
- **Second row.** FMT-BREAK-008 sends the brace to its own line, and SHARED-COMMENT-012 asks for the line break in front of a token behind `*/`. Its exceptions are a statement, a switch section, and a label. FMT-BREAK-006 moves a section's first statement behind a comment that starts on the label's line; run on `case 1: /* a⏎b */ A();`, it does. FMT-BREAK-035 hands a block to FMT-BREAK-008, which does not mention a comment. Today's output contradicts each of these.
- **Third row.** Today's output contradicts FMT-BREAK-008's main statement. For it speak: maintainer answers 2 and 3 in `sdd/changes/2026-11/phase-order-line-breaks.md` (a statement, a section, and a label behind the `*/` of a multi-line comment that starts its own line stay there); FMT-BLANK-018, whose examples show a comment glued to a brace kept as written, a block statement's brace among them; and the first statement `/* c */ A();` of a section, which stays behind its comment. Because it contradicts the main statement of an unchanged requirement, `squad/maintainer.md` still has it asked.
- **Other braces.** The opening brace of a type, a method body, a block statement, an `if`, a `while`, and a `switch` statement all stay behind a comment that starts its own line, and all but the type's, which was not run, also behind the `*/` of a comment that starts on the previous token's line. A block's `}` behind a comment stays too. The questions decide a section's block only.
- RH5104 reports the comment in every input and in today's output of both questions. It reports none of the comments in output B of question 1, and those of output A of question 2. RH5020 and RH5204 report nothing in any of them.
- Declaring the shape unsupported is not proposed: no special case for it was found that the declaration would delete.

## Changed requirements

_None yet._ Planned: FMT-BREAK-008, with SHARED-COMMENT-012 and FMT-BREAK-035 pointing to it as needed.

## Examples for the tests

_None yet._

## Examples checked

- Question 1, input, Before and A: `scripts/format.sh` (LF, two runs) and `scripts/compile-fixture.sh`; output as shown, stable, compiles.
- Question 1, B, and question 2, A: the changed line break was written into the input by hand; `scripts/format.sh` then gives the output shown and keeps it on a second run; compiles.
- Question 2, input, Before and B: as question 1, Before.

## Output questions

Both questions use this method, shown once: `class C { void A() { } void M(int x) { switch (x) { … } } }`.

**1 · Formatter · line breaks — a comment on a line of its own in front of the `{` of a switch section's block**

Input:
```csharp
switch (x)
{
    case 1:
    /* c */ { A(); break; }
    case 2:
    /** d */ { A(); break; }
    case 3:
    /* a
    b */ { A(); break; }
}
```

Before (`main`):
```csharp
switch (x)
{
    case 1:
        /* c */ {
            A();

            break;
        }

    case 2:
        /** d */ {
            A();

            break;
        }

    case 3:
        /* a
    b */ {
            A();

            break;
        }
}
```

After, A (recommended): unchanged from *Before*; the `{` stays behind the comment.

After, B: the `{` starts the line below the comment. This applies to a switch section's block only; every other brace, such as `if (a)` + line break + `/* c */ {`, stays behind its comment as today.
```csharp
switch (x)
{
    case 1:
        /* c */
        {
            A();

            break;
        }

    case 2:
        /** d */
        {
            A();

            break;
        }

    case 3:
        /* a
    b */
        {
            A();

            break;
        }
}
```

The other side of the boundary, the same under A and B and already today's output: behind a comment on the label's line, `case 1: /* c */ { A(); break; }`, the comment stays there and the `{` moves.
```csharp
case 1: /* c */
    {
        A();

        break;
    }
```

The three comment forms are complete for a comment that has the `{` behind it on its line; several comments on that line behave like one.

Why A: every other brace, and every statement, section, and label, stays behind a comment that starts its own line.

**2 · Formatter · line breaks — a comment that starts on the label's line and ends on the line of the `{`**

Input:
```csharp
switch (x)
{
    case 1: /* a
    b */ { A(); break; }
}
```

Before (`main`):
```csharp
switch (x)
{
    case 1: /* a
    b */ {
            A();

            break;
        }
}
```

After, A (recommended): the `{` starts the line below the comment. This applies to a switch section's block only; the same comment in front of another brace, such as that of an `if`, keeps the brace behind the `*/` as today.
```csharp
switch (x)
{
    case 1: /* a
    b */
        {
            A();

            break;
        }
}
```

After, B: unchanged from *Before*.

The same holds for `/** a` + line break + `b */`. The neighbours, today and under both options: with a statement instead of the block, the statement already moves; with the comment on a line of its own, question 1 decides.
```csharp
case 1: /* a
b */
    A();
    break;
```

Why A: the section's first statement, and the next label or section, already move below such a comment, and the block would line up with its own closing brace.

## Internal choices

- The comment on the label's line (first row of the table) is treated as decided by FMT-BREAK-001, FMT-BREAK-008, and FMT-BREAK-035, not as a question, although the issue names it as one. Alternative: ask it as a third question.
- Scope: a section's block only, as the issue asks. Alternative: one rule for every brace, which would change constructs outside the issue and overlaps thoenissen/Reihitsu#1572 and #1864.
- After the answers: a clarification without a change doc for each answer that keeps today's output; a change doc for 1B or 2A. 2A could be called a bug fix, since the unchanged requirements already ask for it; a change doc is recommended because FMT-BREAK-035 and SHARED-COMMENT-012 are not explicit about a block.

## Follow-up candidates

- The `{` of a method body, a block statement, an `if`, a `while`, and a `switch` statement behind the `*/` of a comment that starts on the previous token's line, and a block's `}` behind `break; /* a` + line break + `b */`, stay on the comment's closing line, against SHARED-COMMENT-012. No code is damaged; no corpus hit (`src/` searched here for `*/ {`; the register entry says the same for `thoenissen/Scruffy`). Already held by `squad/deferred/line-start-token-behind-multi-line-comment-tail.md`: a sighting, not a new entry.
- For the lead: `squad/deferred/doc-comment-between-case-label-and-section-block.md` asks about the first row of the table, which this run is to write into FMT-BREAK-008. Its proposed output B, the comment moving with the block, is not today's.
