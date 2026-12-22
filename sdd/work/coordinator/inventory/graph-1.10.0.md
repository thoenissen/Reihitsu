# 1.10.0 — runs and order (plan 2026-12-22)

Green: can start at the v1.9.0 tag (wave 1). Grey: blocked (needs a stable .NET SDK with Roslyn 5.13). An arrow means: starts after that run merges.

```mermaid
flowchart LR
    R1["R1 #962 #1533 #2111<br/>doc-comment relocation"]
    R2["R2 #1078<br/>spacing rules skip comment gaps"]
    R3["R3 #2040 #1556<br/>space behind a comment"]
    R4["R4 #1097 #1098<br/>region comment exemption table"]
    R5["R5 #960 #1579<br/>directive line ends"]
    R6["R6 #2107<br/>comment behind expression body"]
    R7["R7 #1433<br/>RH5104 report set"]
    R8["R8 #1280<br/>RH3201 paragraphs"]
    R9["R9 #1080<br/>RH5022 brace comment"]
    R10["R10 #2291<br/>code-fix tab gate"]
    R11["R11 #1160<br/>new rule: comment touches code"]
    R12["R12 #1148<br/>FMT-BLANK-011 scope"]
    R13["R13 #961<br/>doc element normalization"]
    R14["R14 #1082<br/>file ends in a directive"]
    R15["R15 #1563<br/>FMT-BREAK-008 comment"]
    R16["R16 #1661<br/>SHARED-COMMENT-001 /***"]
    R17["R17 #2290<br/>code-fix comment gate"]
    R18["R18 #1077<br/>non-doc /** */ spacing"]
    R19["R19 #2363<br/>FMT-BLANK-026 pragma"]
    R20["R20 #959<br/>line ends inside trivia"]
    R21["R21 #1572<br/>SHARED-COMMENT-012"]
    R22["R22 #2340<br/>drop Compilers.Toolset"]

    R2 --> R10
    R7 --> R10
    R8 --> R10
    R2 --> R11
    R3 --> R11
    R1 --> R12
    R1 --> R13
    R5 --> R14
    R1 --> R15
    R4 --> R16
    R6 --> R16
    R10 --> R17
    R7 --> R17
    R11 --> R17
    R1 --> R18
    R2 --> R18
    R11 --> R18
    R1 --> R19
    R12 --> R19
    R13 --> R20
    R14 --> R20
    R6 --> R20
    R16 --> R21
    R19 --> R21
    R15 --> R21
    R20 --> R21

    classDef wave1 fill:#d4f4dd,stroke:#2e7d32,color:#000
    classDef blocked fill:#eeeeee,stroke:#9e9e9e,stroke-dasharray: 5 5,color:#555
    class R1,R2,R3,R4,R5,R6,R7,R8,R9 wave1
    class R22 blocked
```
