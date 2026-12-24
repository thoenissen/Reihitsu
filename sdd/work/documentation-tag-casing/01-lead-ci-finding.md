Role: lead
Commit: db64797e8b21d1517cdb6d3c00ad079e8b0acf37
Verdict: CI finding

SonarCloud quality gate of thoenissen/Reihitsu#2480: `new_reliability_rating` 3, threshold 1. Coverage (97.6 %) and every other condition pass. `main` is green.

The one open issue: rule `csharpsquid:S2583`, type BUG, severity MAJOR, in `src/Reihitsu.Analyzer/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs`, line 215, columns 15 to 40; its secondary location is lines 217 to 233. Message: "Change this condition so that it does not always evaluate to 'False'. Some code paths are unreachable."
