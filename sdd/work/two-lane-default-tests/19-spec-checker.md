Role: spec checker
Commit: 9803a49e8fc17fc344d10038985211f5d76dd8a0
Verdict: findings

Scope: repair round 3 only, `git diff 8e3faa9 HEAD -- . ':(exclude)sdd/work'` (`scripts/test.sh`). The prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `scripts/test.sh:390`, comment of `print_file` | "Exit status: 0, or 1 when a write failed." holds only when `SIGPIPE` is ignored. By default the failed write to a closed pipe kills the background shell, and `wait` returns 141 (measured with the function on Bash 5.2: default 141, ignored 1). The script's behavior is right: `print_output` treats any non-zero status alike. Comment only, minor. | implementer |

## Checked
1. ok: no intended behavior changes, no change doc needed.
2. finding 1. `scripts/README.md` agrees with the script, including *A closed output* (ends the next time it prints, 141), *Output*, *Stopping the run*, and *Failing projects*. The other comments of `test.sh` agree.
3. ok: no IDs.
4. ok: no spec header touched.
5. ok: no rule page.
6. ok: no open question in 17.
7. not run: the repair touches no `sdd/specs/`.
8. ok: no test added or changed.
9. ok: `sdd/work/` holds this run only.
