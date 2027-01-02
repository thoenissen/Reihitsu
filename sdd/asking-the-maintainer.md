# Asking the maintainer

A question the maintainer has to decide is posted as an ordinary chat message, and the maintainer answers in the chat. Question dialogs and option pickers truncate long text, render no code, and leave no room for context; they are used only for a short question whose options fit in a few words and need no explanation, such as confirming a step. Anything with code, several trade-offs, or background goes into the chat.

Write the question so it can be answered without opening a file or scrolling back:

1. **Context** — what you are working on (issue, run, stage), what you found, and why it needs a decision now. Quote the relevant code, input, or output inline in a fenced block, kept to the lines that matter, with its `path:line`. State what has already been ruled out.
2. **Question** — one sentence, answerable by naming an option.
3. **Options** — labeled `A`, `B`, `C`, each with what it means, a concrete example (code, or input and resulting output), and its consequence: what it costs, what it breaks, what it leaves for later.
4. **Recommendation** — always. Name the option and give the reason in one or two sentences. When no option is clearly better, still pick one and say what would change the pick.

Several questions in one message are numbered `1`, `2`, … with options `1A`, `1B`, …, so that an answer such as `1A, 2C` is unambiguous. Ask everything that is open at that point in one message rather than one question per turn.

Then stop and wait. The recommendation is not an answer: do not continue on it, and do not treat silence or an unrelated reply as consent. The one exception is a squad run whose maintainer has accepted the [standing offer](../squad/maintainer.md#the-standing-offer), for the questions that offer covers. An answer that does not clearly select an option is asked back, briefly.

```markdown
**Context.** Issue #123, RH3202 code fix. The fix rewrites expression-bodied methods to block bodies, but this input carries a comment inside the arrow expression (`src/Reihitsu.Analyzer.CodeFixes/...:42`):

    int Get() => /* cached */ _value;

Moving the comment into the block changes its position relative to `return`.

**Question.** Should the fix withhold itself for this input?

- **A** — Withhold the fix; the diagnostic stays without one. Satisfies SHARED-FIX-003, and the gap is the comment limitation `general-notes.md` already states.
- **B** — Move the comment before `return`. Output: `{ /* cached */ return _value; }`. Relocates a user comment, which SHARED-FIX-003 forbids.

**Recommendation: A** — B violates SHARED-FIX-003, and A needs no new documentation.
```

## Output questions

A question whose answer decides what an end user sees — on a visible surface that [`squad/maintainer.md`](../squad/maintainer.md#what-reaches-the-maintainer) lists — is an **output question**, and it is asked as outputs, not as reasoning. It shows nothing but what the maintainer needs to pick an output:

1. **Heading** — the surface and the case in a few words. For an analyzer rule, the rule's ID and its title, so the maintainer need not look the ID up: `RH3202 · Expression-style methods should not be used`.
2. **Input** — the code the case starts from, in a `csharp` block.
3. **Before** — today's output on `main`, in a `csharp` block, or one line when there is none ("no fix offered", "not reported").
4. **After** — one `csharp` block per option, labeled `A`, `B`, …, with `(recommended)` on one of them. A diagnostic is shown as the code with the reported span marked, or as one line naming span and message.
5. **Why** — one sentence for the recommendation.

On a surface whose input or output is not code — a CLI option, exit code, or message, or a Playground control or display state — items 2 to 4 take the shape that [*Surfaces that are not code*](#surfaces-that-are-not-code) gives; everything else in this section applies unchanged.

No requirement IDs, mechanisms, or internal alternatives; those belong to the run, not to the question. The one exception is an option that declares a shape unsupported: its *After* is the input unchanged, followed as plain text by the line the CLI reports for it, a line naming the code fixes that are then no longer offered on that code, and a line saying whether it is declared in this work or in a change of its own; and one line behind *Why* names, in plain words without symbols or requirement IDs, the special cases the shape would delete — such as "the field split's carry-over of comments at a comma" — because they are what the refused files buy. Several output questions in one message are numbered like any other questions, and the rules above for waiting on the answer apply unchanged.

Three further checks keep an answer from being read two ways:

- **Complete lists.** An option that names a list of rules or cases says whether the list is complete, so nobody extends a list the maintainer meant as complete, or treats an open list as closed.
- **Both sides of a boundary.** An option that draws a boundary shows, in the same batch, the neighbouring shape on each side of it with its output, so the option's text and the boundary the maintainer means cannot differ.
- **A new rule is confirmed.** An answer that states a rule of its own instead of picking an option is confirmed at once, before anything is built on it: ask back with concrete inputs and the output the rule gives each, on both sides of it.

````markdown
**1 · RH3202 · Expression-style methods should not be used — comment in front of the expression**

Input:
```csharp
int Get() => /* cached */ _value;
```

Before (`main`): no fix offered.

After, A (recommended):
```csharp
int Get()
{
    return /* cached */ _value;
}
```

After, B: no fix offered; the diagnostic stays.

Why A: the comment stays directly in front of the expression it describes.
````

### A batch asks the whole question at once

The output questions of one message form a **batch**, also when there is only one. A batch asks about a class of cases, not about the one case that raised the question:

1. **The principle first.** It opens with the class and the principle behind it, as one question whose answer decides every row below: "RH3202, a comment next to the `=>` — does the fix refuse all of these?" Its options are principles too, labeled and recommended like any others.
2. **One table.** It has a row for every construct and token kind of the class, for both sides of each boundary an option draws, and for every failure mode — an input for which an option would be unsafe, would not compile, or would not apply. Its columns are the row's number, the construct with its input as inline code, *Before*, and the output under each option. The rows come from the code that decides the cases — its switch, its visitor registrations, the syntax type hierarchy — never from the issue text, and the message says whether they are complete.
3. **The code blocks.** A table cell holds no multi-line code. For a row whose input or output spans lines, the cell says it in a few words, and the code stands below the table under the row's number: each *Input*, *Before*, and *After* that spans lines, in the form items 2 to 4 above give. Rows with the same shape of output share one such example.
4. **What the principle does not decide.** A further question, such as the text of a diagnostic, follows with its own number in the form above.

A batch about several classes repeats items 1 to 3 per class, each class under its own number. A question that has only one case, such as a text, needs no table. The maintainer answers the principle and names the rows that depart from it: `1A, row 1: B`.

````markdown
**1 · RH3202 · Expression-style methods should not be used — a comment next to the `=>`**

Principle: does the fix refuse every method with a comment next to its `=>`?

| Row | Input | Before (`main`) | After, A (recommended): refuse all | After, B: refuse only a comment in front of the `=>` |
|---|---|---|---|---|
| 1 | `int Get() => /* c */ _value;` | no fix offered | no fix offered | fixed, comment behind `return` |
| 2 | `int Get() /* c */ => _value;` | no fix offered | no fix offered | no fix offered |
| 3 | `// c` behind the `=>`, expression on the next line | no fix offered | no fix offered | fixed, comment behind `return` |
| 4 | `// c` in front of the `=>`, which starts the next line | no fix offered | no fix offered | no fix offered |
| 5 | `// c` on its own line above the method, so not next to the `=>` | fixed, comment kept | as before | as before |

The rows are complete: a comment stands on one of the two sides of the `=>` and is a `/* */` or a `//` comment, with `/** */` and `///` treated like them; row 5 is the other side of the boundary.

Row 1, after B:
```csharp
int Get()
{
    return /* c */ _value;
}
```

Row 3, input:
```csharp
int Get() => // c
    _value;
```

Row 3, after B:
```csharp
int Get()
{
    return // c
        _value;
}
```

Row 4, input:
```csharp
int Get() // c
    => _value;
```

Row 5, input:
```csharp
// c
int Get() => _value;
```

Row 5, before and after, A and B:
```csharp
// c
int Get()
{
    return _value;
}
```

Why A: one rule without conditions, and the diagnostic still names the method.
````

In a squad run, [*The standing offer*](../squad/maintainer.md#the-standing-offer) says when a batch ends with that offer.

### What reaches the maintainer in a squad run

In a squad run, only output questions and the escalations `squad/maintainer.md` lists reach the maintainer; the lead decides every other question and records it under *Decisions taken* in `sdd/work/<slug>/00-lead.md`, which the run's note summarizes; the pull request carries only what a reviewer needs (`squad/maintainer.md`, *Decisions taken*).

### Surfaces that are not code

An output question about a surface that is not code keeps the heading, the labels `A`, `B`, …, `(recommended)` on one option, *Why*, and the three checks above; only *Input*, *Before*, and *After* change shape, and within them only the parts that are not code. Code the case starts from or ends in — a file's content, code pasted into the Playground, a file the CLI writes — stays in a `csharp` block, as items 2 to 4 give it:

- **Input** — what the case starts from: a command line in a `shell` block, or the page state and the user's action in one sentence; when the outcome depends on the code the command or action works on, that code follows in a `csharp` block.
- **Before** and **After** — the state or output today and under each option. Code the user gets back, such as a formatted file, is a `csharp` block; marks or highlighting on code are shown as that code with the marked span named, as item 4 shows a diagnostic. Other text the user sees verbatim — a CLI message, a Playground message — is quoted exactly, in a `text` block when it spans lines; an exit code is one line, `exit code 2`; a control's state is said in words, such as "the Format button is disabled" or "a busy indicator is shown below the button".
- **Several inputs or controls** — when the case spans more than one, one table replaces the separate blocks: one row per input or control, one column for *Before* and one per option, so the options compare row by row. The rows show both sides of a boundary the options draw, and the question says whether they are complete.

````markdown
**1 · CLI · `--check` on a file it cannot decode**

Input:
```shell
reihitsu-format --check src/
```
`src/A.cs` holds bytes that are invalid UTF-8; every other file is formatted.

Before (`main`): `Skipped (could not decode): src/A.cs` on standard error; exit code 0.

After, A (recommended): the same line on standard error; exit code 2.

After, B: unchanged from today; exit code 0.

Why A: a CI check that passes over a file it never read hides that file from the check.
````

````markdown
**2 · Playground · the Format button while formatting runs**

| Page state | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| No format running | Format button enabled | Format button enabled | Format button enabled |
| A format running | Format button enabled; a press during the run formats again once the run ends | Format button disabled | Format button enabled; a busy indicator is shown below it |

The rows are complete: the button has no other state.

Why A: a disabled button says that a format is running and prevents a second one in one step.
````
