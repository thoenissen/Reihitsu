Role: spec author
Commit: 64e1431 (the code), with the join of decision 32 read from the auditor's patched formatter
Verdict: spec written

Decisions 32 and 33. The three issues share the statements, so there is one section.

## Changed requirements

- `FMT-USING-010` — changed: two `///` comments that lead one directive become one only where the first starts its line. Behind a comment on its line (`/* l */ /// m`) they stay two, without a blank line, in the same bullet as the opening brace
- `FMT-PIPE-021` — changed: one statement covers the brace and the comment: the reorder put the two there and the first does not start its line, so FMT-USING-010 neither joins nor separates them. "Its own line in the source" is now "its own line", because a comment FMT-USING-006 moves has no line of its own in the source
- `FMT-DOC-003`, `FMT-USING-006`, `FMT-USING-007` — checked, unchanged

Change doc: entry 19 and *Only sorting joins or separates two `///` comments* now name both conditions, the first comment starts its line and no blank line stays between the two (finding 1 of `42-spec-checker.md`). `sdd/formatter-architecture.md` is adapted in two phrases. Finding 2 is settled by decision 32: no comment joins a run behind a comment any more, so FMT-DOC-003 needs no exception.

## Examples for the tests

FMT-USING-010, FMT-USING-006, FMT-DOC-003, FMT-PIPE-021 (two comments in the tree). The specs gain no code block. Outputs are the formatter's whole-document output.

1. Finding 10. Input:

   ```csharp
   namespace N
   {
     using System;
     /* l */ /// m
     using Zeta; /// t
     using Beta;

     class C
     {
       int x;
     }
   }
   ```

   Output; on 64e1431, `/// t` stands in column 2:

   ```csharp
   namespace N
   {
       using System;

       using Beta;

       /* l */ /// m
       /// t
       using Zeta;

       class C
       {
           int x;
       }
   }
   ```

2. The lead below the header. Input:

   ```csharp
   /** a */ /// b
   using Microsoft.Win32;
     /// w
         /// v
   using System;

   class C
   {
       int x;
   }
   ```

   Output; on 64e1431, `/// v` stays in column 6:

   ```csharp
   /** a */ /// b
   /// w
   /// v
   using System;

   using Microsoft.Win32;

   class C
   {
       int x;
   }
   ```

   With a lead of one line, `  /// v`, the output has it in column 0 on 64e1431 already. Only the second line of the lead shows the defect here, so a test needs two lines.

## Examples checked

Nothing was built. Both examples ran twice through the existing `Reihitsu.Cli` build, once with its own formatter and once with the auditor's patched one (`/tmp/aud43.56i0/patched`): the outputs above are the patched ones, and both are stable. LF only. They were not compiled: `Beta` and `Zeta` are undeclared namespaces, so example 1 is parsed only. The output of the RH7207 fix was not run; `43-auditor.md` reports its columns as right. The architecture tests were not run; no file gains a requirement ID it did not use before.

## Output questions

_None._

## Internal choices

- No new code block in FMT-USING-010, as the prompt asks for texts of the same length; `/* l */ /// m` stands inline as the other side of the condition. Alternative: example 1 as a before/after pair

## Follow-up candidates

_None._ For the implementer: the summary of `JoinDocumentationComments` names a `///` comment behind a `/** */` comment as one it restores and joins; it has to follow the new condition.
