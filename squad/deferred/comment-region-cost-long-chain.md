# A comment in front of every link of a long call chain costs the region rules more than linear time

| | |
|---|---|
| Kind | rare shape |
| Component | `CommentRegionAnalyzerBase` and the rules built on it, such as RH5038 |

## Input

A generated argument that holds one chain of `.B()` links, each on its own line with a `//` comment on the line above it.

## Output today

The diagnostics are right; only the time grows, because each comment walks up its own ancestors. RH5038, Debug, measured with a temporary cost test, smallest wall-clock times under LF:

| Links | Time |
|---|---|
| 1000 | 37 ms |
| 8000 | 183 ms |

The cost test's growth for eight times the links is 40; its bound for linear growth is 20. Before this run it was 75, with 617 ms and 5777 ms. The same chain with `?.B()` links stays within the bound at 100 and 800 links. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | issues #1097, #1098 | #2453 |
