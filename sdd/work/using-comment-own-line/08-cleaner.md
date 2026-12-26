Role: cleaner
Commit: 01b5c08
Verdict: clean

## Formatted
_None._ The format command changed none of the 7 changed C# files, nor the rewriter after the warning fixes' final form.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| CA1826 | `UsingDirectiveOrderingRewriter.OrganizeScope` | `FirstOrDefault().IsKind(EndOfLineTrivia)` became `IndexOf(SyntaxKind.EndOfLineTrivia) == 0` |
| RH2008 (70 of 60 lines) | `UsingDirectiveOrderingRewriter.OrganizeUsingDirectives` | The loop that writes leading and trailing trivia moved unchanged into the new private method `RestitchTrivia`; the three source-layout collections go in as one tuple so the parameter count stays within S107 |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Using|FullyQualifiedName~HeaderElement|FullyQualifiedName~DocumentationComment"`: 2561 passed, 0 failed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720|FullyQualifiedName~UsingDirective|FullyQualifiedName~RH5114"`: 604 passed, 0 failed
- `scripts/test.sh --project architecture`: 368 passed, 0 failed

## Follow-up candidates
_None._
