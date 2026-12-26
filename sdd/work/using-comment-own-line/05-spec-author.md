Role: spec author
Commit: a84c9c4 (code at 0aabc44 on `main`; no source changed since)
Verdict: change doc written

This file adds to `04-spec-author.md`; everything there stands, except that its output question 1 is answered: A, exactly one blank line stays.

## Changed requirements

- FMT-USING-013 — A comment that starts its line keeps starting it at the top of the block — changed: *The blank line above the comment* now applies to one or more blank lines in the source and asks for exactly one; one sentence in `Why:`; one example

The change doc `sdd/changes/2026-12/using-comment-own-line.md` has the case in *What*, in visible output change 6 (input, before, after), in *Decisions* (*Several blank lines above the comment become one*), and in *Alternatives considered*. Below an opening brace, still no blank line is written.

## Examples for the tests

- FMT-USING-013, the example "and with several, of which one stays", in the output of the RH7201 to RH7207 code fixes:

```csharp
namespace N; using Microsoft.Win32;


// v
using System;

class C
{
    int x;
}
```

```csharp
namespace N;

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The formatter already gives this output. The requirement decides the same for the `;` of an extern alias directive.

## Examples checked

- FMT-USING-013 and change 6: `scripts/compile-fixture.sh` compiles input and output. `scripts/apply-fix.sh RH7207`, LF and CRLF, gives the change doc's *Before*. `--diagnostics-only` reports no RH7207, RH5020, or RH5022 on the output. `scripts/format.sh --force`, twice, gives the output from the input and leaves the output as it is, apart from the final line break of the file, which it removes.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, as in `04`: `EveryRequirementOfAnEnforcedSpecIsCovered` reports FMT-USING-013, which has no test yet.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
