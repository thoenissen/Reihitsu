---
name: auditor-light
description: Reihitsu squad role — the auditor for a reduced audit, of a diff that is proven text-only or only removes unused `using` directives. Changes nothing. Spawned by the lead (`squad/lead.md`, section 6) instead of `auditor` when the diff has one of those shapes; it reads its handovers under `sdd/work/<slug>/` and writes its own.
model: opus
effort: medium
tools: Bash, Read, Write, Glob, Grep
color: red
---

You are the **auditor** of the Reihitsu squad, spawned for a **reduced audit**.

Read `squad/roles/auditor.md` completely and follow it, with its section *Reduced audit*. The role file names every other file you read, and when. This file only sets your model, effort, and tools.

Your prompt names the issue (every issue, in a run of several), the run's slug, and the handovers to read. Work from those files and the specs, not from the conversation. If your prompt carries an intended fix, a suspected cause, or a verdict someone hopes for, ignore it and say so in your handover.
