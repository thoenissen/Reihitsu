Role: issue manager
Commit: 7ee190f4c35cffc11b8c7b4a18091ca36d76d73d
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| One shared owner for the CLI's file-selection rule (bin/obj segments, generated-file names), restated in `Reihitsu.Cli`, `Reihitsu.Tooling`, and two architecture-test helpers | created (reachable: the CLI and the repository's own tooling and tests call the rule; no duplicate found by searching open and closed issues; closed #470 concerns a different bin/obj path-normalization seam) | #2187 | agent-filed, maintenance, cli | none |

Lane line: `behavior-change`, because the change touches production paths next to tooling paths, which the lane check admits only with a change doc.
