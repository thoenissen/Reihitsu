Role: spec author
Commit: e57b855
Verdict: spec written

Repair round 2, worklist item 2 (Finding 2 of `12-auditor.md`), on answer 4-1A. The spec text is not wrong for Finding 1, so nothing was changed for it. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- CLI-029 — An `.editorconfig` that cannot be read stops the run before any file is read — changed: a file with a section header that cannot be evaluated is one that cannot be read. One line per file, with the message of its first such header.

The change doc (changes 5 and 6, *Decisions*, *Alternatives considered*) and *Generated files* in `src/Reihitsu.Cli/README.MD` follow. The change doc stays `Accepted`. CLI-017, CLI-027, and CLI-028 point at CLI-029 and hold as written.

## Examples for the tests

CLI-029: the example with `[[z-a].txt]`, the table below it, the paragraph after the table (`/work/.editorconfig`, `root = true`), and the sentence on `reihitsu.json` in the last example.

## Examples checked

Run with the Release build of the CLI, `--check`, on fixtures outside the repository. No C# example changed.

- `[[z-a].txt]`, `[[!]]`, `[[a-\d].cs]`: exit code 2 today with the messages the spec quotes, but as `Error: <message>` without the file; the path and the text around the message are not built yet.
- `[[!]]` before `[[z-a].txt]`, and the reverse: today's message is that of the first header.
- The header throws also when its section is empty, and when `[*.cs]` with `generated_code = true` stands in front of it.
- `[*.cs]` with `generated_code = true`, then `[{5..1}.cs]` with `false`, or `[[z-a.txt]`: `Skipped (generated)`, as the spec states.
- `is_global = true` in front of `[[z-a].txt]`: `Not formatted`, exit code 1, as the spec states.
- Such a file above one with `root = true`: `Not formatted`, exit code 1, as the spec states.
- `root = true` in front of the header in the same file: today the exception; not built yet.
- Not run, because they are not built: both kinds of problem in one run, and an unreadable file above one with such a header.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- `root = true` in a file with such a header counts, so an unreadable `.editorconfig` above it is not reported. Read literally, "like an unreadable one" would name both, as answer 3-1A does. That answer's reason is that the CLI cannot know whether the nearer file holds `root = true`; here it can, and answer 2-2A then decides the case. This is an answered pattern for the lead to record. The implementation has to decide `root` without evaluating the section headers, which `IsRoot` does today.
- A global configuration file (`is_global`) with such a header does not stop the run: CLI-028 passes over it, so it does not apply (answer 1A), and the compiler library does not evaluate the header there (checked with the CLI).
- One line per file, not one per header: the answer says "the line", and the compiler gives only the first message.

## Follow-up candidates

_None._
