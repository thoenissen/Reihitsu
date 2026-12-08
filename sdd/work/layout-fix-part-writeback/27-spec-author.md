Role: spec author
Commit: 3b15a832
Verdict: spec written

Repair round 3: `00-lead.md` decisions 30, 31, and 32. My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the decisions and the findings (spec checker 25 #1, auditor 26 #6 and #7).

"Before" was measured with `scripts/apply-fix.sh` in a temporary worktree of `origin/main` 179e7fbb (`/tmp/sa27/main`, removed afterwards). "After" is derived from the amended FMT-PIPE-035. Where the head build 3b15a832 already gives the derived output, I also measured it on the main tree; the table below says which.

## Changed requirements
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — changed:
  - *Joins inside a part* (decision 31). A rule of the line-break phase can do three things to a removed line break, and the outcome is read from that rule's result, not from token kinds:
    - a **move** writes a line break into the gap on the other side of one token. The line break is kept.
    - a **join** writes none into another gap that only tokens on one line separate from it.
    - **anything else** writes one into such a gap across two or more tokens, such as the chain layout's move of a line break behind `?.` or `!.` (FMT-BREAK-019). The part is laid out as *A part that cannot keep its lines* states.
  - *The later lines of a part* (decision 32). A raw string literal decides for every line inside it, at any depth of holes, including a line in a hole of a non-raw interpolated string nested in one of its holes. Inside a raw string, only three kinds of line keep their column: a line in the text of a nested non-raw literal (a verbatim string), a line inside a comment that spans lines, and a comment line in column 0. The old "innermost literal" sentence is replaced, and one example sentence is added.
  - *A part that cannot keep its lines* (decisions 30, 31). An empty content line of a raw string does not count. A whitespace-only content line counts and is measured where its whitespace ends after the shift. A part with a line break that is neither moved across one token nor joined is laid out in the other mode as well.
  - `Why:` has three new sentences: the rare multi-token move, the one owner of a raw string's lines, and why a whitespace-only raw line is not a blank line.
  - Five new examples.
  - `FMT-BREAK-019` was added to the `Uses` row.
- SHARED-FIX-013 — unchanged. It does not repeat any of the three rules:
  - its intro defers to FMT-PIPE-035;
  - its *Withholding* clause already counts every line inside a raw string's holes as a line that moves (the guard uses SHARED-FIX-007's classification), so decision 32 changes nothing there;
  - a column-0 comment line has no whitespace in front of it, so it cannot hold a tab.
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` (stays Accepted):
  - the *What* bullets on joins, on raw strings in a part, and on parts that cannot keep their lines are amended;
  - new *Visible output changes* entries **15** (move across more than one token: the part is laid out as before) and **16** (lines inside a raw string's holes, and the whitespace-only content line);
  - three bullets under *Cases decided by an answered pattern*;
  - two bullets under *Alternatives considered*.

## Examples for the tests
All are FMT-PIPE-035 examples, through the rules named:
- RH5403, decision 31:
  - `?.` — the statement is laid out as on `main`, `return  r;` keeps its double space, and the blank line before it is inserted;
  - `!.` — the same, under `#nullable enable` with `string?[]`;
  - `.` — the holding member: `.FirstOrDefault().⏎                ToString();` is kept.
- RH5102, decision 30:
  - a whitespace-only line of 11 spaces: kept, shift −3, the line becomes 8 spaces;
  - 10 spaces: laid out as on `main`;
  - an empty line: kept.
- RH5101, decision 32: the auditor's r3 (`y}z")}}b` moves from column 2 to 12).
- RH5403, decision 32: a column-0 `// c` line inside a raw hole keeps column 0, and the rest of the statement moves +4. See the output question below.

## Examples checked
Fixtures are under `/tmp/sa27`. Every run gave the same result under LF and CRLF.

| Example | `origin/main` 179e7fbb | head 3b15a832 | After (spec) |
|---|---|---|---|
| 31 `?.` (RH5403) | fixed; statement formatted, `⏎?.ToString();`, blank line, `return r;` | fixed; `.FirstOrDefault()?.ToString();` collapsed (auditor's #6) | derived: `main`'s statement + `return  r;` |
| 31 `!.` | same as `?.`, with `!.` | collapsed `!.ToString();` | derived, as `?.` |
| 31 `.` | fixed; `⏎.ToString();` | kept `.⏎ToString();` | = head |
| 30 11 spaces (RH5102) | formatted, column 10 | kept, column 9, 8-space line | = head |
| 30 10 spaces | formatted, column 10, 8-space line | = `main` | = `main` = head |
| 30 empty line | formatted, column 10 | kept, column 9 | = head |
| 32 r3 (RH5101) | `y` in column 12 | `y` in column 12 | column 12 (= both) |
| 32 column-0 comment in a raw hole (RH5403) | formatted, `// c` in column 27 | `// c` moved to column 4; the part is not refused although column 4 is left of `if` (column 8) — the two-owner class of #7 | derived: `// c` in column 0, rest +4 |

- The fallback inserts a blank line in front of the next part. I checked this on head with an existing cannot-keep part (`/tmp/sa27/fxchk`): `var r = F(1,⏎2);` with `2);` too far left gives the formatted statement, a blank line, and `return  r;` kept.
- `scripts/compile-fixture.sh` on every input (`fx30`, `fx31`, `fx32`, `fx32b`) and on every after output (`/tmp/sa27/after`): all compile.
- `scripts/apply-fix.sh` on every after output (RH5403, RH5102, RH5101): `no-diagnostic` for each.
- A directive line cannot occur inside an interpolation hole: CS1003 in `/tmp/sa27/cdir`. So the raw-string exception list names no directive and no disabled text.
- `scripts/test.sh --project architecture`: "Passed! - Failed: 0, Passed: 282". The first run failed on the missing `FMT-BREAK-019` in `Uses`, which is now added.

## Output questions
**A comment line in column 0 inside a hole of a raw string literal in a part.** The run continues on (b).

- **Requirement IDs:** FMT-PIPE-035 (*later lines*, *cannot keep*); decision 32.
- **Input** (RH5403):

```csharp
        if (b) { b = !b; } else {
        var s = $$"""
            a{{F(
// c
            y)}}b
            """;
        return  s;
        }
```

- **Real output on head:** `// c` moves to column 4, through the raw string's move, while `KeptPartLayout` marks it to keep its column. The left-of-target check does not count it, so the part is kept with a line at column 4, left of `if`.
- **Why it looks wrong:** two owners decide one line, which is the class of #7.
- **Decision 32's text** says "except the text of a nested verbatim/non-raw literal line **and comment lines**". Its source, the auditor's suggestion and `RawStringLineShifts`, excepts only the inside of a nested `/* */` comment.
- **(a)** The raw string decides, and the line moves +4 to column 4. That is left of column 8, so the part cannot keep its lines and is laid out as on `main`:

```csharp
            var s = $$"""
                      a{{F(
                           // c
                           y)}}b
                      """;

            return  s;
```

- **(b)** A comment line in column 0 keeps its column, as SHARED-FIX-007 keeps it everywhere else in a part:

```csharp
            var s = $$"""
                a{{F(
// c
                y)}}b
                """;
            return  s;
```

- **Recommendation: (b).** It is the literal reading of decision 32 ("comment lines"). It keeps the author's code. It matches the column-0 rule for every other line of a part. The raw string's value is the same either way, because a hole holds code. The spec is written on (b), and the code change then lies in `RawStringLineShifts` for kept parts rather than in `KeptPartLayout`. The class is rare; the lead may judge decision 32 already settles it.

## Internal choices
- The join/move/refuse wording bounds a join by "only tokens on one line separate the gaps, before the rule and after it", the cause the auditor suggested. The alternative was to leave "beside it" undefined.
- SHARED-FIX-013 is left unchanged, for the reasons under *Changed requirements*. The alternative was to restate the fallback in its intro.
- Change 15 is titled "the part laid out as before" rather than "unchanged", because the other parts of the construct still keep their code (`return  r;`).

## Follow-up candidates
_None._
