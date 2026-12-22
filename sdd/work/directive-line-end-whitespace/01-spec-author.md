Role: spec author
Commit: 87fc41d (production code as on `main` at 1787428)
Verdict: shape question

No spec text or change doc is written yet. The answers to questions 2 and 3 decide the condition and the scope of the one new requirement (planned as FMT-CLEAN-011) and which other requirements change, so the full draft follows on the answers. Question 1 is the main change; it is asked in the same batch.

## Changed requirements

None yet. Planned on the recommended answers:

- FMT-CLEAN-011 — No whitespace at the end of a directive line — added
- FMT-CLEAN-004 — a comment behind a directive and a directive's text are excepted at the line end — changed
- FMT-CLEAN-005, FMT-CLEAN-007 — whitespace behind a directive that ends the file, also in a file of directives only — changed
- FMT-CLEAN-010 — points to FMT-CLEAN-011 for the end of a directive line — clarified
- FMT-TAB-002 — a tab at the end of a directive's text is kept by the tab replacement and removed by the cleanup — changed
- FMT-PIPE-015 — reference to FMT-CLEAN-011 — clarified
- FMT-PIPE-037 (*Text*) — a directive line above a kept part loses the whitespace at its end — changed
- SHARED-FIX-003 (*Comment, directive, disabled, and literal text*) — whitespace at the end of a directive line is layout, not content — changed
- the last non-goal of `cleanup.md` — keeps only comments outside directive lines (thoenissen/Reihitsu#959)

## Examples for the tests

_None yet._

## Examples checked

The inputs of the three questions compile (`scripts/compile-fixture.sh`: 5 compiled, 0 with errors). *Before* was taken from `scripts/format.sh` for 1 and 2, and from `scripts/apply-fix.sh RH5404` for 3; the fixes for RH5404 and RH5205 both keep the whitespace today.

## Output questions

`···` stands for three spaces and `→` for a tab at the end of a line, in every block.

**1 · Formatter · whitespace at the end of a preprocessor directive line**

Input:
```csharp
#if DEBUG···
#warning Revisit   this···
#endif→

class C
{
#pragma warning disable CS0169···
    int _x;
#pragma warning restore CS0169
}
```

Before (`main`): the whitespace is kept, and the tab becomes four spaces (`····`):
```csharp
#if DEBUG···
#warning Revisit   this···
#endif····

class C
{
#pragma warning disable CS0169···
    int _x;
#pragma warning restore CS0169
}
```

After, A (recommended): removed behind every directive, the text of `#warning` and `#error` included; the spaces inside the text stay:
```csharp
#if DEBUG
#warning Revisit   this
#endif

class C
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
}
```

After, B: removed only behind directives without message text; `#warning` and `#error` keep it:
```csharp
#if DEBUG
#warning Revisit   this···
#endif

class C
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
}
```

Both options cover all directives, also those in a branch the build does not compile. `#region` and `#endregion` lines already lose the whitespace today. The message the compiler prints for `#warning` loses the trailing spaces under A.

Why A: every directive line then ends at its last visible character, as `#region` lines and code lines do, and RH5602 already reports the whitespace on all of these lines.

**2 · Formatter · whitespace behind a comment on a directive line**

Input:
```csharp
class C
{
#if DEBUG // why···
    int _x;
#endif // DEBUG···
    int _y; // note···

    #region

    int _z;

    #endregion // old···
}
```

Before (`main`): only the `#endregion` line loses the whitespace:
```csharp
class C
{
#if DEBUG // why···
    int _x;
#endif // DEBUG···
    int _y; // note···

    #region

    int _z;

    #endregion // old
}
```

After, A (recommended): the comments on directive lines lose it too; the comment behind code keeps it:
```csharp
class C
{
#if DEBUG // why
    int _x;
#endif // DEBUG
    int _y; // note···

    #region

    int _z;

    #endregion // old
}
```

After, B: unchanged from today; whitespace behind any comment waits for the separate change that removes it from all comments (issue 959).

Why A: "every directive line ends without whitespace" then has no exception, `#endif // DEBUG` is treated like `#endregion // old`, and RH5602 reports exactly these lines today while it does not report the comment behind code.

**3 · RH5404 · Element must not be on a single line — directive lines inside the code the fix formats**

Input:
```csharp
class C { int _a;
    #region R···
#pragma warning disable CS0169···
    int _b;···
#pragma warning restore CS0169→
    int _c;
    #endregion
}
```

Before (`main`): the fix removes the whitespace behind `int _b;` and keeps it on the directive lines:
```csharp
class C
{
    int _a;
    #region R···
#pragma warning disable CS0169···
    int _b;
#pragma warning restore CS0169→
    int _c;

    #endregion
}
```

After, A (recommended): the directive lines lose it as the code lines do; the `#region` line stays as written:
```csharp
class C
{
    int _a;
    #region R···
#pragma warning disable CS0169
    int _b;
#pragma warning restore CS0169
    int _c;

    #endregion
}
```

After, B: unchanged from today; only formatting a whole file changes directive lines.

The fix gives the members and the braces of `C` lines of their own. Both options hold for every fix that formats a construct with a directive line inside it, such as RH5205 on a lambda whose body holds an `#if`. Two neighbours stay as written under both: a directive line above the construct the fix formats, and a `#region` or `#endregion` line, which a fix does not adjust by an earlier maintainer answer (`sdd/changes/2026-11/region-directive-separator.md`, answer 6).

Why A: the fix already removes the whitespace from every code line it formats, and one rule for all lines needs no exception for fixes.

## Internal choices

- **Cause, not a list.** The requirement is stated as "the whitespace between the last character of a directive line that is not whitespace and the end of that line", with or without a line break behind it. The compiler keeps that whitespace in one of these places: trivia behind the last token with text (`#if X···`, `#line 5 "a.cs"···`), the end of the message text (`#warning a···`, `#error`), trivia behind the last skipped token (`#pragma foo bar···`, `#pragma warning disable A /* c */···`), or the text of a `//` comment (question 2). Alternative: list the directives; rejected, it misses `#pragma foo` and the inactive `#error`.
- **Whitespace that is part of a token's own text** stays unspecified: an unterminated string in a pragma the compiler does not know (`#pragma foo "a···`). Rare shape.
- **`#region` and `#endregion`** stay with the region phase for whole documents (FMT-REGION-004, FMT-REGION-007) and stay as written at node level; the unchanged FMT-PIPE-028 demands that, so it is no question. The cleanup phase owns every other directive line. Alternative: the cleanup phase covers region lines as well; rejected, it contradicts FMT-PIPE-028.
- **`#!` and `#:` lines, and an active `#error`**, are not decided by the requirement: the CLI skips the file with a syntax error. `#error` in an inactive branch is formatted and is covered; the CLI run confirmed that such a file is formatted.
- **FMT-CLEAN-007** says that a file with nothing but directives is left unchanged, while the formatter removes the blank lines behind the last directive there. The draft words the sentence as the formatter behaves, since it is changed for the line-end whitespace anyway. Alternative: leave the wording and register the difference.
- **One change doc for both issues**, since they share the cause. No rule page changes: RH5602 already reports these lines and its page needs no word on it.
- The earlier comment on issue 923 that keeps message text as written is agent text. The recorded maintainer answer 7 in `sdd/changes/2026-11/region-directive-separator.md` says that trailing whitespace is always removed and names the other directives as the follow-up; the recommendations rest on it.

## Follow-up candidates

- **RH5602's spec does not say that directive lines are reported.** RH5602-001 names only code tokens and `/* */` comments, while the rule reports the whitespace on every directive line, its message text and its `//` comment included, and `VerifyIssueIsDetectedAndFixedForTrailingWhitespaceInPragmaDirective` pins one case without a requirement tag. A clarification of the spec, no visible change. No user code is damaged; no corpus hit in `src/` (Scruffy was not available here, so not checked).
