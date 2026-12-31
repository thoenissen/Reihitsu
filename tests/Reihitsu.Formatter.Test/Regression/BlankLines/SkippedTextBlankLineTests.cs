using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for a gap that holds text the parser skips, in a file for which the compiler reports only a warning: the formatter
/// inserts none of the blank lines between two parts of a header, two members, or two switch sections there, nor a line break
/// </summary>
[TestClass]
public class SkippedTextBlankLineTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that no blank line is inserted behind the last file attribute list, with the member behind on a line of its own and on the
    /// line of the skipped text
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n) class C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#warning W\n)\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\nnamespace N;\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\nSystem.Console.WriteLine();")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-027")]
    public void GapBehindFileAttributeListsIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that no blank line is inserted behind the last extern alias directive of a file, a namespace, and a file-scoped namespace,
    /// whatever element follows it
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("extern alias X;\n#pragma foo\n)\nclass C;")]
    [DataRow("extern alias X;\n#pragma foo\n) class C;")]
    [DataRow("extern alias X;\n#pragma foo\n)\nusing System;")]
    [DataRow("extern alias X;\n#pragma foo\n) using System;")]
    [DataRow("extern alias X;\n#pragma foo\n)\n[assembly: System.CLSCompliant(true)]")]
    [DataRow("namespace N\n{\n    extern alias X;\n#pragma foo\n)\n    class C;\n}")]
    [DataRow("namespace N\n{\n    extern alias X;\n#pragma foo\n) class C;\n}")]
    [DataRow("namespace N;\n\nextern alias X;\n#pragma foo\n)\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-028")]
    public void GapBehindExternAliasDirectivesIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that no blank line is inserted behind the using block of a file, a namespace, and a file-scoped namespace, whatever element
    /// follows it
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("using System;\n#pragma foo\n)\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) class C;")]
    [DataRow("using System;\n#pragma foo\n)\n[assembly: CLSCompliant(true)]")]
    [DataRow("using System;\n#pragma foo\n)\nConsole.WriteLine();")]
    [DataRow("using System;\n#pragma foo\n)\nnamespace N;\n\nclass C;")]
    [DataRow("namespace N\n{\n    using System;\n#pragma foo\n)\n    class C;\n}")]
    [DataRow("namespace N\n{\n    using System;\n#pragma foo\n) class C;\n}")]
    [DataRow("namespace N;\n\nusing System;\n#pragma foo\n)\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    public void GapBehindUsingBlockIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that no blank line is inserted behind the head of a file-scoped namespace, whatever element follows it
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("namespace N;\n#pragma foo\n)\nclass C;")]
    [DataRow("namespace N;\n#pragma foo\n) class C;")]
    [DataRow("namespace N;\n#pragma foo\n)\nusing System;")]
    [DataRow("namespace N;\n#pragma foo\n)\nextern alias X;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void GapBehindFileScopedNamespaceHeadIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that no blank line is inserted between two members of a file or a namespace, a declaration behind a top-level statement included
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("class A;\n#pragma foo\n)\nclass B;")]
    [DataRow("class A;\n#pragma foo\n) class B;")]
    [DataRow("namespace N\n{\n}\n#pragma foo\n)\nclass B;")]
    [DataRow("namespace N\n{\n    class A;\n#pragma foo\n)\n    class B;\n}")]
    [DataRow("namespace N;\n\nclass A;\n#pragma foo\n)\nclass B;")]
    [DataRow("System.Console.WriteLine();\n#pragma foo\n)\nclass C;")]
    [DataRow("System.Console.WriteLine();\n#pragma foo\n) class C;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void GapBetweenMembersIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that no blank line is inserted in front of a switch section behind a section that ends with a closing brace
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n#pragma foo\n)\n            case 2:\n                break;\n        }\n    }\n}")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n#pragma foo\n) case 2:\n                break;\n        }\n    }\n}")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n#pragma foo\n)\n#pragma warning disable CS0169\n            case 2:\n                break;\n        }\n    }\n}")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    public void GapInFrontOfSwitchSectionIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that skipped text anywhere in the gap keeps every separation point of the gap as written: next to a restoring or a switching
    /// directive, a conditional group, and a comment on the line of the code or of the skipped text, and also next to a blank line the author
    /// wrote elsewhere in the gap
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("using System;\n#pragma warning restore CS0105\n#pragma foo\n)\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n#pragma warning restore CS0105\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("using System;\n#pragma foo\n#pragma warning disable CS0169\n)\nclass C;")]
    [DataRow("using System;\n#if NEVER\n#endif\n#pragma foo\n)\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n#if NEVER\nclass D;\n#endif\nclass C;")]
    [DataRow("using System;\n#if !NEVER\n#pragma foo\n)\n#endif\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) /* note */ class C;")]
    [DataRow("using System;\n\n#pragma foo\n)\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n\nclass C;")]
    [DataRow("using System; // note\n#pragma foo\n)\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    public void SkippedTextAnywhereInTheGapDecidesForTheWholeGap(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that skipped text decides for its own gap only: the gap below it gets its blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void GapNextToOneWithSkippedTextGetsItsBlankLine()
    {
        const string input = """
                             class A;
                             #pragma foo
                             )
                             class B;
                             class C;
                             """;
        const string expected = """
                                class A;
                                #pragma foo
                                )
                                class B;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank lines another requirement asks for next to a region directive are inserted in a gap with skipped text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-013")]
    public void RegionDirectiveBelowSkippedTextGetsItsBlankLines()
    {
        const string input = """
                             using System;
                             #pragma foo
                             )
                             #region R
                             class C;
                             #endregion // R
                             """;
        const string expected = """
                                using System;
                                #pragma foo
                                )

                                #region R

                                class C;

                                #endregion // R
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on its own line above or below the skipped text gets no blank line in any of the gaps, and that a blank line
    /// the author wrote above it is kept
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n// c\n#pragma foo\n)\nclass C;")]
    [DataRow("extern alias X;\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("extern alias X;\n// c\n#pragma foo\n)\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("using System;\n// c\n#pragma foo\n)\nclass C;")]
    [DataRow("namespace N;\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("namespace N;\n// c\n#pragma foo\n)\nclass C;")]
    [DataRow("class A;\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("class A;\n// c\n#pragma foo\n)\nclass C;")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n#pragma foo\n)\n            // c\n            case 2:\n                break;\n        }\n    }\n}")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n            // c\n#pragma foo\n)\n            case 2:\n                break;\n        }\n    }\n}")]
    [DataRow("using System;\n#pragma foo\n)\n/// <summary>\n/// c\n/// </summary>\nclass C;")]
    [DataRow("using System;\n// c\n#pragma foo\n)\n// d\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n#pragma warning disable CS0169\n// c\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n\n// c\nclass C;")]
    [DataRow("using System;\n// c\n#pragma foo\n) // note\nclass C;")]
    [DataRow("using System;\n// c\n\n#pragma foo\n)\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    public void CommentOnItsOwnLineNextToSkippedTextGetsNoBlankLine(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that a comment on its own line below the skipped text gets no blank line when another comment stands on the line of the
    /// skipped text, the skipped text spans two lines, or a blank line of the author stands elsewhere in the gap
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n) // note\n// c\nclass C;")]
    [DataRow("extern alias X;\n#pragma foo\n) // note\n// c\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\nclass C;")]
    [DataRow("namespace N;\n#pragma foo\n) // note\n// c\nclass C;")]
    [DataRow("class A;\n#pragma foo\n) // note\n// c\nclass C;")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n#pragma foo\n) // note\n            // c\n            case 2:\n                break;\n        }\n    }\n}")]
    [DataRow("using System;\n#pragma foo\n) /* note */\n// c\nclass C;")]
    [DataRow("using System;\n#pragma foo\n/* note */ )\n// c\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n/// <summary>\n/// c\n/// </summary>\nclass C;")]
    [DataRow("using System;\n\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("using System;\n#pragma foo\n\n)\n// c\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("extern alias X;\n\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("namespace N;\n\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("class A;\n\n#pragma foo\n)\n// c\nclass C;")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n\n#pragma foo\n)\n            // c\n            case 2:\n                break;\n        }\n    }\n}")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                {\n                    break;\n                }\n#pragma foo\n)\n)\n            // c\n            case 2:\n                break;\n        }\n    }\n}")]
    [Requirement("FMT-BLANK-026")]
    public void WhatStandsNextToSkippedTextGivesTheCommentBelowNoBlankLine(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that a comment on its own line above or below the skipped text gets no blank line between two file attribute lists and between
    /// two extern alias directives, where no separating blank line is asked for either
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n) // note\n// c\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\n// c\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n// c\n#pragma foo\n)\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n#pragma foo\n)\n// c\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("extern alias X;\n#pragma foo\n) // note\n// c\nextern alias Y;\n\nclass C;")]
    [DataRow("extern alias X;\n#pragma foo\n)\n// c\nextern alias Y;\n\nclass C;")]
    [DataRow("extern alias X;\n// c\n#pragma foo\n)\nextern alias Y;\n\nclass C;")]
    [DataRow("extern alias X;\n\n#pragma foo\n)\n// c\nextern alias Y;\n\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    public void CommentNextToSkippedTextInsideAHeaderBlockGetsNoBlankLine(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies the spec example of the exception: between two using directives, a comment below the skipped text gets its blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-011")]
    public void SpecExampleCommentBelowSkippedTextBetweenUsingDirectivesGetsTheBlankLine()
    {
        const string input = """
                             using System;
                             #pragma foo
                             )
                             // c
                             using System.Text;

                             class C;
                             """;
        const string expected = """
                                using System;
                                #pragma foo
                                )

                                // c
                                using System.Text;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on its own line below the skipped text gets its blank line between two using directives, whatever stands around
    /// the skipped text, whichever comment it is, and whatever directive stands below it
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) /* n */\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) /* n */\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n/* n */ )\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n/* n */ )\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n\n#pragma foo\n)\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n\n#pragma foo\n)\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n\n)\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n\n)\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#warning W\n) // note\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#warning W\n) // note\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n/* c */\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n/* c */\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n/// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n/// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n/** c */\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n/** c */\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n// d\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n// d\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#pragma warning disable X\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#pragma warning disable X\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#pragma foo\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#pragma foo\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#nullable restore\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#nullable restore\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#if NEVER\nusing System.IO;\n#endif\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#if NEVER\nusing System.IO;\n#endif\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#region R\n#endregion // R\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n\n#region R\n\n#endregion // R\n\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#region R\n\n#endregion // R\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n\n#region R\n\n#endregion // R\n\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n\n#pragma foo\n)\n/// c\n#pragma warning disable X\nusing System.Text;\n\nclass C;", "using System;\n\n#pragma foo\n)\n\n/// c\n#pragma warning disable X\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n\n#pragma foo\n)\n/// c\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;", "using System;\n\n#pragma foo\n)\n\n/// c\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n\n#pragma foo\n)\n/// c\n#region R\n#endregion // R\nusing System.Text;\n\nclass C;", "using System;\n\n#pragma foo\n)\n\n/// c\n\n#region R\n\n#endregion // R\n\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n/* n */ )\n/* c */\n#pragma warning disable X\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n/* n */ )\n\n/* c */\n#pragma warning disable X\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n/* n */ )\n/* c */\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n/* n */ )\n\n/* c */\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n/* n */ )\n/* c */\n#region R\n#endregion // R\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n/* n */ )\n\n/* c */\n\n#region R\n\n#endregion // R\n\nusing System.Text;\n\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-011")]
    public void CommentBelowSkippedTextAndAboveADirectiveBetweenUsingDirectivesGetsTheBlankLine(string source, string expected)
    {
        AssertRuleResult(source, expected);
    }

    /// <summary>
    /// Verifies that a comment between skipped text and a directive gets its blank line in front of every using directive but the first one of its
    /// block: in a file, in a namespace of both forms, in front of a directive of another kind, and in front of the second and the third directive
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("namespace N;\n\nusing System;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "namespace N;\n\nusing System;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("namespace N\n{\n    using System;\n#pragma foo\n) // note\n    // c\n#nullable enable\n    using System.Text;\n\n    class C;\n}", "namespace N\n{\n    using System;\n#pragma foo\n) // note\n\n    // c\n#nullable enable\n    using System.Text;\n\n    class C;\n}")]
    [DataRow("global using System;\n#pragma foo\n) // note\n// c\n#nullable enable\nglobal using System.Text;\n\nclass C;", "global using System;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nglobal using System.Text;\n\nclass C;")]
    [DataRow("using System;\nusing System.IO;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\nusing System.IO;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing static System.Math;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nusing static System.Math;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing S = System;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nusing S = System;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System.IO;\n#pragma foo\n) // note\n// d\n#nullable enable\nusing System.Text;\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#nullable enable\nusing System.IO;\n#pragma foo\n) // note\n\n// d\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) // note\n// c\n#if !NEVER\nusing System.Text;\n#endif\n\nclass C;", "using System;\n#pragma foo\n) // note\n\n// c\n#if !NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-011")]
    public void CommentBelowSkippedTextInFrontOfALaterUsingDirectiveGetsTheBlankLine(string source, string expected)
    {
        AssertRuleResult(source, expected);
    }

    /// <summary>
    /// Verifies the other side: a comment between skipped text and a directive gets no blank line in front of the first using directive of its
    /// block, behind an extern alias directive and behind the head of a file-scoped namespace
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("extern alias X;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System;\n\nclass C;")]
    [DataRow("namespace N;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System;\n\nclass C;")]
    [DataRow("namespace N\n{\n    extern alias X;\n#pragma foo\n) // note\n    // c\n#nullable enable\n    using System;\n\n    class C;\n}")]
    [DataRow("extern alias X;\n#pragma foo\n) // note\n// c\n#nullable enable\nusing System;\nusing System.IO;\nusing System.Text;\n\nclass C;")]
    [Requirement("FMT-BLANK-026")]
    public void CommentBelowSkippedTextInFrontOfTheFirstUsingDirectiveGetsNoBlankLine(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Characterizes the gap between two using directives in which skipped text stands alone on its line, directly above a comment with a
    /// directive below it: the formatter leaves it as written
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("using System;\n#pragma foo\n)\n// c\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n// c\n\n#nullable enable\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n// c\n#pragma warning disable X\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\n// c\n#if NEVER\n#endif\nusing System.Text;\n\nclass C;")]
    public void CommentBelowALineOfNothingButSkippedTextAndAboveADirectiveBetweenUsingDirectivesIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies the other side: without skipped text, a comment on its own line above an unknown directive gets its blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-011")]
    public void CommentAboveAnUnknownDirectiveWithoutSkippedTextGetsTheBlankLine()
    {
        const string input = """
                             class A;
                             // c
                             #pragma foo
                             class B;
                             """;
        const string expected = """
                                class A;

                                // c
                                #pragma foo
                                class B;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a region directive below a comment in a gap with skipped text gets its blank lines, and the comment gets none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-013")]
    public void RegionDirectiveBelowACommentInAGapWithSkippedTextGetsItsBlankLines()
    {
        const string input = """
                             using System;
                             #pragma foo
                             )
                             // c
                             #region R
                             class C;
                             #endregion // R
                             """;
        const string expected = """
                                using System;
                                #pragma foo
                                )
                                // c

                                #region R

                                class C;

                                #endregion // R
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example of the other side: the unknown words of a directive are not text the parser skips
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SpecExampleUnknownDirectiveWithoutSkippedTextGetsTheBlankLine()
    {
        const string input = """
                             class A;
                             #pragma foo
                             class B;
                             """;
        const string expected = """
                                class A;

                                #pragma foo
                                class B;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example of a malformed reference inside a documentation comment: the text the parser skips there belongs to the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    public void SpecExampleMalformedReferenceInsideACommentKeepsTheBlankLine()
    {
        const string input = """
                             using System;
                             /// <summary>
                             /// <see cref="A B"/>
                             /// </summary>
                             class C;
                             """;
        const string expected = """
                                using System;

                                /// <summary>
                                /// <see cref="A B"/>
                                /// </summary>
                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that text in a disabled branch is not text the parser skips
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    public void DisabledTextIsNotSkippedText()
    {
        const string input = """
                             using System;
                             #if NEVER
                             )
                             #endif
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if NEVER
                                )
                                #endif

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}