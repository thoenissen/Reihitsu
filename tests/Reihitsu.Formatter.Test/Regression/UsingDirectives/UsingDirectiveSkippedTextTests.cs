using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests for a using block with a preprocessor directive that the parser keeps, together with text it skips, behind a token of the
/// block instead of in front of the next one: the block keeps its order, as with every other directive among its directives
/// </summary>
[TestClass]
public class UsingDirectiveSkippedTextTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a block out of order keeps its order next to skipped text, whatever code stands on the line of its last directive: that code moves
    /// to a line of its own behind a blank line in one pass
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; class C;", "using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\nclass C;")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; namespace N;", "using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\nnamespace N;")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; namespace N { }", "using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\nnamespace N\n{\n}")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; [assembly: System.CLSCompliant(true)]", "using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\n[assembly: System.CLSCompliant(true)]")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; System.Console.WriteLine();", "using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\nSystem.Console.WriteLine();")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; /* c */ class C;", "using S = System;\n#pragma foo\n) // note\nusing System.Text; /* c */\n\nclass C;")]
    [Requirement("SHARED-USING-009")]
    [Requirement("FMT-PIPE-004")]
    public void CodeOnTheLineOfTheLastDirectiveIsLaidOutInOnePass(string source, string expected)
    {
        AssertRuleResult(source, expected);
    }

    /// <summary>
    /// Verifies the same for every form of the line of the skipped text, with and without a blank line below it
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("using S = System;\n#pragma foo\n) // note\n\nusing System.Text; class C;", "using S = System;\n#pragma foo\n) // note\n\nusing System.Text;\n\nclass C;")]
    [DataRow("using S = System;\n#pragma foo\n)\nusing System.Text; class C;", "using S = System;\n#pragma foo\n)\nusing System.Text;\n\nclass C;")]
    [DataRow("using S = System;\n#pragma foo\n) /* n */\nusing System.Text; class C;", "using S = System;\n#pragma foo\n) /* n */\nusing System.Text;\n\nclass C;")]
    [DataRow("using S = System;\n#pragma foo\n/* n */ )\nusing System.Text; class C;", "using S = System;\n#pragma foo\n/* n */ )\nusing System.Text;\n\nclass C;")]
    [Requirement("SHARED-USING-009")]
    [Requirement("FMT-PIPE-004")]
    public void WhatStandsAroundTheSkippedTextDoesNotMatter(string source, string expected)
    {
        AssertRuleResult(source, expected);
    }

    /// <summary>
    /// Verifies the same in a namespace of both forms, with the closing brace on the line of the last directive, for three directives, and for two
    /// directives of other groups
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("namespace N;\n\nusing S = System;\n#pragma foo\n) // note\nusing System.Text; class C;", "namespace N;\n\nusing S = System;\n#pragma foo\n) // note\nusing System.Text;\n\nclass C;")]
    [DataRow("namespace N\n{\n    using S = System;\n#pragma foo\n) // note\n    using System.Text; class C;\n}", "namespace N\n{\n    using S = System;\n#pragma foo\n) // note\n    using System.Text;\n\n    class C;\n}")]
    [DataRow("namespace N\n{\n    using S = System;\n#pragma foo\n) // note\n    using System.Text; }", "namespace N\n{\n    using S = System;\n#pragma foo\n) // note\n    using System.Text;\n}")]
    [DataRow("using System.Text;\nusing S = System;\n#pragma foo\n) // note\nusing System; class C;", "using System.Text;\nusing S = System;\n#pragma foo\n) // note\nusing System;\n\nclass C;")]
    [DataRow("using Beta;\n#pragma foo\n) // note\nusing System; class C;", "using Beta;\n#pragma foo\n) // note\nusing System;\n\nclass C;")]
    [Requirement("SHARED-USING-009")]
    [Requirement("FMT-PIPE-004")]
    public void BlockOfEveryScopeKeepsItsOrder(string source, string expected)
    {
        AssertRuleResult(source, expected);
    }

    /// <summary>
    /// Verifies that a block with skipped text between two of its directives is left as written, with nothing, a comment, or code on its own line behind the
    /// block, also with the skipped text in front of a middle or the last directive, and that it gets no blank line between its groups
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\nclass C;")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text;")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text;\n\n/// c\nclass C;")]
    [DataRow("using S = System;\n#pragma foo\n) // note\nusing System.Text; // t\n\nclass C;")]
    [DataRow("using System.Text;\n#pragma foo\n)\nusing System;\n\nclass C;")]
    [DataRow("using System.Text;\n#warning W\n)\nusing System;\n\nclass C;")]
    [DataRow("using System.Text;\n#pragma foo\n)\nusing System;\nusing System.IO;\n\nclass C;")]
    [DataRow("using System.Text;\nusing System.IO;\n#pragma foo\n)\nusing System;\n\nclass C;")]
    [DataRow("global using System.Text;\n#pragma foo\n)\nglobal using System;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n)\nusing Microsoft.Win32;\n\nclass C;")]
    [DataRow("using System;\n#pragma foo\n) using Microsoft.Win32;\n\nclass C;")]
    [DataRow("using System.Text;\n#pragma foo\n) using System;\n\nclass C;")]
    [Requirement("SHARED-USING-009")]
    [Requirement("FMT-USING-004")]
    public void BlockWithSkippedTextBetweenItsDirectivesIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that no using directive leaves its <c>#if</c> group or crosses another directive that stands with skipped text
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("using Beta;\n#if !NEVER\n#pragma foo\n)\nusing Alpha;\n#endif\n\nclass C;")]
    [DataRow("using Beta;\n#if !NEVER\nusing Gamma;\n#pragma foo\n)\nusing Alpha;\n#endif\n\nclass C;")]
    [DataRow("using Beta;\n#if !NEVER\n#pragma foo\n) // note\n#endif\nusing Alpha;\n\nclass C;")]
    [DataRow("using Beta;\n#pragma warning disable CS0105\n#pragma foo\n)\nusing Alpha;\n\nclass C;")]
    [DataRow("using Beta;\n#pragma foo\n)\n#pragma warning disable CS0105\nusing Alpha;\n\nclass C;")]
    [DataRow("using Beta;\n#nullable enable\n#pragma foo\n)\nusing Alpha;\n\nclass C;")]
    [Requirement("SHARED-USING-009")]
    public void UsingDirectiveIsNotMovedAcrossADirectiveNextToSkippedText(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that a block keeps its order when the directive and the skipped text stand behind its last using directive, which would carry them along
    /// </summary>
    /// <param name="source">Source the formatter leaves unchanged</param>
    [TestMethod]
    [DataRow("using System.Text;\nusing System;\n#pragma foo\n)\n\nclass C;")]
    [DataRow("using System.Text;\nusing System;\n#pragma foo\n) // note\nclass C;")]
    [DataRow("using System.Text;\nusing System;\n#pragma foo\n) class C;")]
    [DataRow("using System.Text;\nusing System;\nusing System.IO;\n#pragma foo\n)\nclass C;")]
    [DataRow("namespace N\n{\n    using System.Text;\n    using System;\n#pragma foo\n)\n    class C;\n}")]
    [Requirement("SHARED-USING-009")]
    public void BlockWithSkippedTextBehindItsLastDirectiveIsLeftAsWritten(string source)
    {
        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that directives sharing a line are still separated in such a block, and that none of them is reordered
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [Requirement("FMT-USING-004")]
    public void DirectivesSharingALineAreOnlySeparated()
    {
        const string input = """
                             using System.Text; using System.IO;
                             #pragma foo
                             )
                             using System;

                             class C;
                             """;
        const string expected = """
                                using System.Text;
                                using System.IO;
                                #pragma foo
                                )
                                using System;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a block with the directive and the skipped text in front of its first using directive is reordered, and both stay at the top
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("#pragma foo\n)\nusing System.Text;\nusing System;\n\nclass C;", "#pragma foo\n)\nusing System;\nusing System.Text;\n\nclass C;")]
    [DataRow("extern alias X;\n#pragma foo\n)\nusing System.Text;\nusing System;\n\nclass C;", "extern alias X;\n#pragma foo\n)\nusing System;\nusing System.Text;\n\nclass C;")]
    [DataRow("namespace N;\n#pragma foo\n)\nusing System.Text;\nusing System;\n\nclass C;", "namespace N;\n#pragma foo\n)\nusing System;\nusing System.Text;\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\nnamespace N;\n\nusing System.Text;\nusing System;\n\nclass C;", "[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\nnamespace N;\n\nusing System;\nusing System.Text;\n\nclass C;")]
    [Requirement("SHARED-USING-009")]
    public void BlockBehindSkippedTextIsReordered(string source, string expected)
    {
        AssertRuleResult(source, expected);
    }

    /// <summary>
    /// Verifies the other side: the same directive behind the last using directive, without text the parser skips, does not keep the order
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public void BlockAboveTheSameDirectiveWithoutSkippedTextIsReordered()
    {
        const string input = """
                             using System.Text;
                             using System;

                             #pragma foo
                             class C;
                             """;
        const string expected = """
                                using System;
                                using System.Text;

                                #pragma foo
                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a block without a directive among its own directives is reordered in the same file
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public void SkippedTextInOneBlockDoesNotKeepTheOrderOfAnother()
    {
        const string input = """
                             using System.Text;
                             #pragma foo
                             )
                             using System;

                             namespace N
                             {
                                 using System.Text;
                                 using System;

                                 class C;
                             }
                             """;
        const string expected = """
                                using System.Text;
                                #pragma foo
                                )
                                using System;

                                namespace N
                                {
                                    using System;
                                    using System.Text;

                                    class C;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}