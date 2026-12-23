Role: spec author
Commit: 4c4c5f8
Verdict: text written

Repairs finding 1 of `22-spec-checker.md`, for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230. My prompt named no intended fix, cause, or hoped-for verdict beyond that finding.

## Changed requirements

_None._ Only `src/Reihitsu.Cli/README.MD` changes: the `for` header sentence and the tuple sentence now say "cannot stand on one line", and one new sentence behind them names the causes of FMT-BREAK-099 and FMT-BREAK-100 for both: code which always spans several lines, a line break next to a comment or a directive, and a line break inside a comment or a string.

## Examples for the tests

_None._

## Examples checked

Run with the built Release CLI at `--max-line-length 80` on a throwaway file; a second run changed nothing. The file was formatted, not compiled.

- FMT-BREAK-099 and FMT-BREAK-100: a line break next to a comment, next to `#if`, inside a comment, and inside a verbatim string, and a lambda with a block, each give one part or one element per line.
- An authored wrap without such a cause is joined, and a comment without a line break next to it (`(first, second /* x */)`, `i < count /* x */;`) leaves the tuple or the header on one line, so the sentence names the line break, not the comment alone.
- A comment behind a `;` of a `for` header is unsupported syntax: the file is reported and left unchanged, as the README's exit code `2` describes.

## Output questions

_None._

## Internal choices

- The causes stand once, behind both sentences, since the two requirements share them. Alternative: the list in each sentence.
- Disabled text is not named, since it always stands next to a directive.

## Follow-up candidates

_None._
