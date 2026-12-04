Role: spec author
Commit: 67b9df6
Verdict: #1446: shape question; #1959: shape question

No intended fix, suspected cause, or hoped-for verdict was carried by the prompt. The issue comments under the maintainer's account on thoenissen/Reihitsu#1959, and the "decided" comments on thoenissen/Reihitsu#1221, #1276, and #1373 that #1446 cites, all carry the agent footer, so they were read as proposals (`sdd/policy.md`, *Issue intake*), not as maintainer answers. No spec, change doc, or rule page has been written yet. The full draft follows the answers below.

## thoenissen/Reihitsu#1446

### State on `main` (67b9df6)

- **Formatter part: already met.** Commit 293d967 (#2067) made FMT-BREAK-002 and FMT-BREAK-007 cover extension blocks (see the extension-block examples under FMT-BREAK-002 in `sdd/specs/formatter/line-breaks.md`). `scripts/format.sh` on `static class X { extension(int value) { public int A => value;⏎    } }` puts both braces and the member on their own lines. The issue also asks for "blank lines between members as the formatter places them for types". For types, the formatter puts no blank line between two one-line expression-bodied properties, and the FMT-BREAK-002 example for extension blocks shows the same. So nothing about blank lines is left to change, and the issue's sample output (a blank line between `A` and `B`) is not what the formatter writes for a type either. I recommend the lead drop that goal: the issue is `agent-filed`, and dropping the goal changes nothing visible.
- **Analyzer part: open.** `scripts/apply-fix.sh RH5404` reports none of the fixtures below under either LF or CRLF (`no-diagnostic` 24/24). `scripts/compile-fixture.sh` shows that all of them compile.

### Output questions

**1 · RH5404 · Element must not be on a single line — a type body whose braces are on different lines but share a line with code**

Shape question: which of these neighbouring shapes the widened rule reports decides how the requirement is worded and which examples it gets.

Inputs (each on its own):
```csharp
class J { int _y; int _z;
}

class K
{
    int _y; }

class L
{ int _y;
}

class M
{
    int _a; int _b;
}

class N {
    int _a;
}
```

Before (`main`): none is reported. `reihitsu-format` writes every one of them as
```csharp
class J
{
    int _y;
    int _z;
}
```
(with that type's own name and members.)

After, A (recommended): reported when a member shares its line with the opening or the closing brace.
```csharp
class {|RH5404:J|} { int _y; int _z;
}

class {|RH5404:K|}
{
    int _y; }

class {|RH5404:L|}
{ int _y;
}

class M
{
    int _a; int _b;
}

class N {
    int _a;
}
```
The fix writes the formatter's output above. The same applies to every kind the rule covers: `enum E { A, B,⏎}` and `enum F⏎{⏎    A, B }` are reported, and an enum's members may still share a line with each other. `extension(int value) { public int A => value;⏎    }` is reported on `extension`.

After, B: reported only when a member shares its line with the opening brace (the issue's wording). `J` and `L` are reported. `K`, `M`, and `N` are not, and neither is `enum F⏎{⏎    A, B }`.

After, C: every shape the rule page's description names is reported: a brace that does not stand on its own line, and members that share a line. `J`, `K`, `L`, `M`, and `N` are all reported.

Why A: the reported element is the type body, and a brace that shares its line with a member hides where the body starts or ends, whichever brace it is. Members that share a line between braces on their own lines (`M`), and a brace on the header's line with nothing behind it (`N`), are different constructs that the formatter also lays out. They are new-rule candidates (`sdd/README.md`, P11), not part of RH5404.

The list of shapes in each option is complete for this question. The boundary is token-based: a comment behind the opening brace (`class P { // c⏎    int _a;⏎}`) is not a member and is not reported under A or B.

### Internal choices

- The diagnostic location stays as RH5404-002 states (the type's identifier, or `extension` for an extension block) under every option. Nothing visible depends on this choice.

## thoenissen/Reihitsu#1959

### State on `main` (67b9df6)

`scripts/apply-fix.sh RH5404` does not report `class C { int _x; };`, `struct S { int _x; };`, `class D { };`, or `static class Y⏎{⏎    extension(int value) { public int A => value; };⏎}`. `scripts/format.sh` writes `class C⏎{⏎    int _x;⏎}`, `struct S⏎{⏎    int _x;⏎}`, `class D;`, and the extension block over four lines without the `;`. `scripts/apply-fix.sh RH5412` reports `class D { };` and fixes it to `class D;`. RH5404-004 and its first example currently state that these kinds are not reported when a `;` follows the closing brace. The spec does not settle the output, so it is asked, as `00-lead.md` requires.

### Output questions

**2 · RH5404 · Element must not be on a single line — a type with a semicolon behind its closing brace**

Input:
```csharp
class C { int _x; };

class D { };

class E;
```

Before (`main`): RH5404 reports nothing. RH5412 reports `D` and fixes it to `class D;`. `reihitsu-format` writes
```csharp
class C
{
    int _x;
}

class D;

class E;
```

After, A (recommended): reported like the same type without the semicolon. Every kind is covered: class, struct, interface, record, record struct, union, and extension block (the enum is already reported). Empty bodies are covered too.
```csharp
class {|RH5404:C|} { int _x; };

class {|RH5404:D|} { };

class E;
```
The fix writes the formatter's output above (no `;` behind `}`). As RH5404-004 already states for an enum, no fix is offered when a comment, directive, or disabled text stands between `}` and `;`, e.g. `class C { int _x; } /* c */;`.

After, B: reported only when the body has members. `C` is reported and fixed as in A. `D` is reported only by RH5412, as today.

After, C: not reported (today).

Why A: the semicolon behind the braces declares nothing. The declaration is the one-line type body the rule names, and the formatter already lays it out the same way with or without the semicolon.

### Internal choices

_None._

## Whole run

### Changed requirements

None yet. Planned once answered: RH5404-001 changed (#1446 and #1959), the first example of RH5404-004 changed (#1959; its "not reported" sentence and example become stale), the RH5404 non-goal naming #1446 removed, a change doc for both issues, and possibly the rule page (#1446 changes what is reported in the normal case). FMT-BREAK-002/-007 need no change.

### Examples for the tests

Not yet. They will come from the full draft.

### Examples checked

Fixtures in `/tmp/sa/in` (`a_open`, `b_close`, `c_bracemember`, `d_twomembers`, `e_kr`, `f_enum`, `g_ext`, `h_semi`, `i_semiempty`, `j_extsemi`, `k_struct_semi`, `l_enum_close`):
- `scripts/apply-fix.sh RH5404 /tmp/sa/in`: 24 `no-diagnostic` (LF and CRLF).
- `scripts/format.sh` on a copy (`/tmp/sa/fmt`): the outputs quoted above.
- `scripts/apply-fix.sh RH5412` on `class D { };`: fixed to `class D;`.
- `scripts/compile-fixture.sh /tmp/sa/in`: 12 of 12 compile.

### Follow-up candidates

Depending on the answer to question 1, the shapes it leaves unreported are new-rule candidates (P11), not questions for this run. These are `class M⏎{⏎    int _a; int _b;⏎}` (members sharing a line) and `class N {⏎    int _a;⏎}` (a type's opening brace on the header line, which RH5402 excludes). They become follow-ups only if the maintainer wants a rule for them. I am not proposing them as filed issues now.
