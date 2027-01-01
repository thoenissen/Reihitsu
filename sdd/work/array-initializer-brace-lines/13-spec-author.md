Role: spec author
Commit: 73ae50f
Verdict: spec written

11A is stated in RH5310-008, and is case 11 with decision 11 of the change doc. The change doc stays `Accepted`; its count of decided cases is now eleven. `documentation/rules/RH5310.md` is unchanged, because code that does not compile is a corner case.

Two further cases are undecided (*Output questions*). Neither blocks the tests of RH5310-008. `12-implementer.md` and the prompt carried no intended fix I had to ignore.

## Changed requirements

- RH5310-008 — An element without text is judged by the comma that stands for it — added, with its line in `requirement-ids.txt`.

RH5310-001 to RH5310-007 are unchanged.

## Examples for the tests

- RH5310-008, first block: `a` to `d` not reported. Today's analyzer reports the `{` of `a`, `b`, and `d` and the first row's `}` of `c`.
- RH5310-008, second block: the `{` of `a` and the first row's `}` of `b` reported, as today.

## Examples checked

All are parsed only: `apply-fix.sh` answers `parse-error`, so no fix is offered. `compile-fixture.sh` prints CS1525 at each stray comma and CS1513 behind `d`, nothing else. "Today" is the Debug analyzer built from the working tree of `e3d5b19`, run by a scratch program outside the repository; "scratch" is a clone outside the repository whose analyzer follows 11A. LF and CRLF agree.

- RH5310-008, both blocks, and both blocks of case 11 in the change doc: the spans the scratch analyzer reports equal the markup. Today, the second block equals it and the first does not, as listed above.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test is tagged RH5310-008 yet.

## Output questions

The rule does not exist on `main`, so *Before* is always "not reported"; "today" is the analyzer on this branch. No fix is offered under any option, because the code does not compile. I recommend asking both in one message.

**1 · RH5310 · Braces of multi-line array initializers should be on their own lines — two commas on a line of their own**

Input:

```csharp
int[,] a = {
               {
                   1
               }
               ,,
               { 2 }
           };
```

After, A (recommended): no brace is reported.

After, B (today):

```csharp
int[,] a = {
               {
                   1
               {|RH5310:}|}
               ,,
               { 2 }
           };
```

Neighbours, the same under both options. With `},,` the brace is reported, and with the second comma on a line of its own it is not (both 11A). In code that compiles, `}` above a line `, { 2 }` is reported, because the next row does not start its line (RH5310-002).

Why A: the brace stands on its own line, and moving it could not remove the report.

Why it is open: two parts of 11A disagree here. "Judged by the first written token behind it" gives B, because the second comma does not start its line. The reason, and "the stray comma stands on the brace's own line", give A. RH5310-008 therefore names only the two positions 11A decides, a comma that starts its line and one on the brace's line. The same case without `{ 2 }` behind the commas is also reported today. Requirements: RH5310-002, RH5310-008.

**2 · RH5310 · Braces of multi-line array initializers should be on their own lines — a stray character in front of a brace or an element**

Input; the compiler skips each `)`:

```csharp
var a = new[]
        {
            1
        )};
var b = new[]
        {
            ) 1
        };
int[,] c = {
               {
                   1
               },
               ) { 2 }
           };
```

After, A (recommended, today): no brace is reported.

After, B:

```csharp
var a = new[]
        {
            1
        ){|RH5310:}|};
var b = new[]
        {|RH5310:{|}
            ) 1
        };
int[,] c = {
               {
                   1
               {|RH5310:}|},
               ) { 2 }
           };
```

Neighbours, the same under both options: `1 )};` on one line behind a multi-line array's `{` reports the `}`, because the element stands on its line; a `)` behind the last element, or behind the `{` with `1` on the next line, reports nothing.

Why A: once the stray character is deleted, every brace is where it belongs.

Why it is open: RH5310-001 and RH5310-002 ask whether a brace or an element starts its line, and do not say whether a character the compiler skips counts. `)`, `]`, and `\` were run and behave alike, in front of a brace and of an element; a `.` is skipped only in front of an element. RH5303 and RH5305 both report `)` in front of the closing bracket and in front of an element, and report nothing once it is deleted, which speaks for B. Requirements: RH5310-001, RH5310-002.

### Checked and decided

Each was run with today's analyzer, and its output is the one the requirements give:

- `new[] { 1, 2 ]` or `{ 1, 2 )` in front of `return;` on the next line: `{` reported, by the reason of 10A (the line ends before the array is closed). `new[] { 1, 2 ];`: not reported.
- A missing comma between two rows: the `}` of a multi-line row is reported when the next row stands on its line (RH5310-002).
- An element that lacks a part: `/ 2`, `&& x`, `1 +`, `(1`, `M(1`, an unclosed string. It has written code, whose first token decides (RH5310-001); none is reported on lines of its own.
- `new[ { 1,⏎2 }` and `new int[ { 1,⏎2 }` without `]`: both braces reported, as with it.
- `new[],` or `new[] =` in front of an array on several lines: the compiler reads the array as a row of an initializer without braces, and its written braces are judged (RH5310-007). Behind `=`, the `{` is therefore reported.
- `new[] { 1, 2 /* c` with an unclosed comment: `{` reported, because the file ends on a later line (RH5310-007).
- `x = { … }`, `return { … }`, `M({ … })`, and `int[] a { … }`: the compiler reads no array initializer, so nothing is reported.

## Internal choices

- 11A is a requirement of its own; alternative: a sentence in each of RH5310-001 and RH5310-002, which would state one decision and its reason twice.

## Follow-up candidates

_None._
