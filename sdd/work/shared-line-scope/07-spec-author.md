Role: spec author
Commit: edd0964
Verdict: #1773: spec written (no change in this pass); #1443: change doc written

This pass does what `00-lead.md`, *Decisions taken*, row 10 asks for, and sets the change doc to `Status: Accepted` because the lead has accepted it. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. I touched no test file.

## thoenissen/Reihitsu#1773

### Changed requirements

_None._ Row 10 concerns only the closing brace (#1443).

### Examples for the tests

_None new._

### Examples checked

_None new._

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Changed requirements

- SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration — changed.
  - *Behind the semicolon* now says that the closing brace of the containing type or namespace is separated as SHARED-FIX-007 (*The closing brace of the list*) states when it still shares the converted declaration's line after the removal, either behind a comment of the gap or behind nothing but whitespace.
  - New example: RH5412, `    } /* note */; }` inside a namespace becomes `    class A; /* note */⏎}`.
- SHARED-EMPTY-009 — No fix where the removal puts the containing declaration's closing brace at the start of a line — clarified.
  - The withholding is unchanged.
  - The requirement's list of cases that do not withhold the fix now includes a brace that the removal leaves on the converted declaration's line, because SHARED-FIX-007 separates that brace.
  - The `Why` no longer says "the fix would have to lay out the containing declaration". It now says that SHARED-FIX-007 decides only a brace that shares the line. A brace that the removal puts at the start of a line shares no line, so no rule gives it its own column. The column SHARED-EMPTY-006 would give it is the converted declaration's column, one level too deep.
- Change doc `sdd/changes/2026-12/shared-line-scope.md`:
  - `Status: Accepted`.
  - *Affected requirements* now lists SHARED-EMPTY-006 (changed) and SHARED-EMPTY-009 (clarified).
  - *Visible output changes* has two new RH5412 examples. Each before was measured on main e9b2395 and each after on edd0964, with `scripts/apply-fix.sh RH5412` under LF and CRLF:
    - `    class A { } }` → before `    class A; }`, after `    class A;⏎}`
    - `    } /* note */; }` → before `    class A; /* note */ }`, after `    class A; /* note */⏎}`
  - *Unchanged* adds the SHARED-EMPTY-009 withheld case (`} // note⏎    ; }`). It is still reported without a fix on both commits.
  - *Decisions* has a new subsection, *The empty-type fixes follow the rule for the brace* (row 10).
  - *Alternatives* has a new rejected option: a guard that keeps the brace for the empty-type fixes.
- I left `documentation/rules/RH5412.md` to `RH5418.md` alone: this is a rare corner shape.
- I checked the other examples in `shared/empty-type-declarations.md` and RH5412–RH5418 that show a brace behind the converted declaration. They are the SHARED-EMPTY-009 examples (withheld, or the comment put at the start of a line) and the SHARED-EMPTY-012 example (withheld). None is stale.

### Examples for the tests

- SHARED-EMPTY-006: the new example is the disputed test `VerifyContainingClosingBraceThatStaysBehindABlockCommentOnItsLineKeepsTheFix`. Its expected output becomes `    class A; /* note */⏎}`, and its `Requirement` tag should probably also name SHARED-EMPTY-006 and SHARED-FIX-007. That is the test implementer's call.
- The change doc's `class A { } }` example, if no existing test covers it.

### Examples checked

The fixtures are in `/tmp/sa7/`, outside the repository.
- `scripts/apply-fix.sh RH5412 /tmp/sa7/in`, on edd0964 and on a worktree of e9b2395, LF and CRLF:
  - disputed shape: main gives `class A; /* note */ }`; branch gives `class A; /* note */⏎}`
  - `}; }`: main `class A; }`; branch `class A;⏎}`
  - `class A { } }`: main `class A; }`; branch `class A;⏎}`
  - the SHARED-EMPTY-009 example `; /* x */ }`: `class A; // note⏎    /* x */ }`, the same on both
  - `} // note⏎    ; }`: no fix offered on both
- `scripts/compile-fixture.sh`: all 5 inputs and both new outputs compile.
- `scripts/format.sh` twice on a copy of the outputs: the second run formats 0 of 2 files. The only difference from the example is the missing final newline.
- `scripts/test.sh --project architecture`: 302/302 pass.

### Output questions

_None._ Row 10 is the lead's rare-shape decision.

### Internal choices

- SHARED-EMPTY-009 stays a withholding, as row 10 says. Its `Why` now argues from "the brace shares no line". I considered and rejected extending SHARED-FIX-007 to a brace that the removal puts at the start of a line, because that would change visible output outside row 10.
- I listed `}; }` and `class A { } }` in the change doc as well, not only the disputed comment shape. They are the same visible change on the plainer shape of the empty-type fixes.

### Follow-up candidates

_None._
