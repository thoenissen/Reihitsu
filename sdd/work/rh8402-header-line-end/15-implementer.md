Role: implementer
Commit: 17d8301
Verdict: tests pass

Repair round 2, decision 10. `05-implementer.md` and `13-implementer.md` still hold for everything else. Decision 10 names the cause and the direction of the fix; both were checked against RH0001-006 and the failing tests.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Data/ConfigurationManager.cs` | `IsSupportedCopyrightHeader` splits the header with `LineEndingUtilities.SplitLines` instead of its own `\r`/`\n` handling; summary updated | RH0001-006 |

## Policy owners

`rg -n "'\\\\r'|\"\\\\r" src/Reihitsu.Analyzer/Data` finds no copy any more. The owner of what a line terminator is, and of splitting a text into lines, is `LineEndingUtilities`.

## Production diff size

Run: 4 files changed, 30 insertions(+), 43 deletions(-). This pass: 1 file changed, 10 insertions(+), 10 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

In Debug, with `scripts/test.sh --configuration Debug`:

- Before, `--project analyzer --filter "FullyQualifiedName~RH0001Conf"`: 3 failed, 238 passed, as handed over.
- After, `--project analyzer --filter "FullyQualifiedName~RH8402|FullyQualifiedName~CopyrightHeader|FullyQualifiedName~RH0001|FullyQualifiedName~ConfigurationManager"`: 387 passed, 0 failed; it includes every RH0001 and RH8402 test.
- `--project architecture`: 368 passed.
- Self-hosting tests not run: this pass touches no rule page and no package README.

The check `14-test-implementer.md` left open, `scripts/apply-fix.sh RH8402 <dir> --config <file>` on a file `namespace N;`:

| `copyrightText` | LF | CRLF |
|---|---|---|
| `// a` U+2028 `b` | `no-diagnostic` (was `invalid-result`) | `no-diagnostic` (was `invalid-result`) |
| `// a` U+2028 `// b` (control) | `fixed`: `// a`, `// b` on two lines | the same |

## Disputed tests or scope

No disputed test. For the pull request: a `//` header with a non-comment line behind U+0085, U+2028, or U+2029 now also stops `reihitsu-format`, because every problem RH0001 reports stops its run (`sdd/specs/cli/reihitsu-format.md`). This follows from the unchanged specs; the CLI was not run on it.

## Architecture findings

_None._

## Follow-up candidates

_None._ The `ConfigurationManager` entry in `squad/deferred/line-start-and-line-terminator-copies.md` is done; the lead updates it at publishing.
