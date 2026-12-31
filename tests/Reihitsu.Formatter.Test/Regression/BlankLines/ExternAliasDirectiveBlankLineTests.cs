using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank line behind the last extern alias directive of a file, a namespace, or a file-scoped namespace
/// </summary>
[TestClass]
public class ExternAliasDirectiveBlankLineTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the examples with a using directive, a file attribute list, and a type behind the directive, and every other kind
    /// of element
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("extern alias X;\nusing System;\n\nclass C;", "extern alias X;\n\nusing System;\n\nclass C;")]
    [DataRow("extern alias X;\nclass C;", "extern alias X;\n\nclass C;")]
    [DataRow("extern alias X;\nnamespace N;\n\nclass C;", "extern alias X;\n\nnamespace N;\n\nclass C;")]
    [DataRow("extern alias X;\nnamespace N\n{\n    class C;\n}", "extern alias X;\n\nnamespace N\n{\n    class C;\n}")]
    [DataRow("extern alias X;\nSystem.Console.WriteLine();", "extern alias X;\n\nSystem.Console.WriteLine();")]
    [DataRow("extern alias X;\nglobal using System;\n\nclass C;", "extern alias X;\n\nglobal using System;\n\nclass C;")]
    [DataRow("extern alias X;\n[assembly: System.CLSCompliant(true)]\nclass C;", "extern alias X;\n\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [Requirement("FMT-BLANK-028")]
    public void SpecExampleEveryElementBehindTheDirectiveIsSeparatedFromIt(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is inserted between two or three directives, also when they are identical
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("extern alias X;\nextern alias Y;\nclass C;", "extern alias X;\nextern alias Y;\n\nclass C;")]
    [DataRow("extern alias X;\nextern alias Y;\nextern alias Z;\nclass C;", "extern alias X;\nextern alias Y;\nextern alias Z;\n\nclass C;")]
    [DataRow("extern alias X;\nextern alias X;\nextern alias X;\nclass C;", "extern alias X;\nextern alias X;\nextern alias X;\n\nclass C;")]
    [Requirement("FMT-BLANK-028")]
    public void BlankLineStandsBehindTheLastDirective(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a namespace with a body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-028")]
    public void SpecExampleDirectiveOfANamespaceIsSeparated()
    {
        const string input = """
                             namespace N
                             {
                                 extern alias X;
                                 using System;

                                 class C;
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    extern alias X;

                                    using System;

                                    class C;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a file-scoped namespace, whose head and using directive get a blank line behind them as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-028")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void SpecExampleDirectiveOfAFileScopedNamespaceIsSeparated()
    {
        const string input = """
                             namespace N;
                             extern alias X;
                             using System;
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                extern alias X;

                                using System;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the directive of a namespace is separated from a member directly behind it, in a nested namespace too
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("namespace N;\n\nextern alias X;\nclass C;", "namespace N;\n\nextern alias X;\n\nclass C;")]
    [DataRow("namespace N\n{\n    extern alias X;\n    class C;\n}", "namespace N\n{\n    extern alias X;\n\n    class C;\n}")]
    [DataRow("namespace N\n{\n    namespace M\n    {\n        extern alias X;\n        class C;\n    }\n}", "namespace N\n{\n    namespace M\n    {\n        extern alias X;\n\n        class C;\n    }\n}")]
    [Requirement("FMT-BLANK-028")]
    public void DirectiveInFrontOfAMemberOfANamespaceIsSeparated(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a blank line the author wrote between two directives, with a comment behind the second one and one
    /// on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-028")]
    public void SpecExampleAuthorsBlankLineBetweenTwoDirectivesIsKept()
    {
        const string input = """
                             extern alias X;

                             extern alias Y; // note
                             // about the import
                             using System;

                             class C;
                             """;
        const string expected = """
                                extern alias X;

                                extern alias Y; // note

                                // about the import
                                using System;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a using block that is reordered: the blank line stands in front of the directive that takes the
    /// block's first position
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-028")]
    public void SpecExampleBlankLineStandsInFrontOfTheReorderedUsingBlock()
    {
        const string input = """
                             extern alias X;
                             using Microsoft.Win32;
                             using System;

                             class C;
                             """;
        const string expected = """
                                extern alias X;

                                using System;

                                using Microsoft.Win32;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the extern alias directive stays on its line, and the comments of the using directives move
    /// with them, when the using block behind it is reordered
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-028")]
    public void ReorderedUsingBlockWithCommentsIsSeparatedInOnePass()
    {
        const string input = """
                             extern alias X; // x
                             using System.Text; // t
                             // about system
                             using System; // s
                             class C;
                             """;
        const string expected = """
                                extern alias X; // x

                                // about system
                                using System; // s
                                using System.Text; // t

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that existing blank lines behind the directive are not doubled, and that a run of them becomes one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-028")]
    [Requirement("FMT-BLANK-014")]
    public void ExistingBlankLinesBehindTheDirectiveCollapseToOne()
    {
        const string input = """
                             extern alias X;


                             using System;

                             class C;
                             """;
        const string expected = """
                                extern alias X;

                                using System;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that nothing is inserted between the last directive and the closing brace of a namespace or the end of the file
    /// </summary>
    /// <param name="input">Input, which is formatted already</param>
    [TestMethod]
    [DataRow("namespace N\n{\n    extern alias X;\n}")]
    [DataRow("extern alias X;\nextern alias Y;")]
    [Requirement("FMT-BLANK-028")]
    public void DirectiveAtTheEndOfItsScopeGetsNoBlankLine(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the place of the blank line next to every kind of comment, also one that documents the type and starts behind the
    /// directive
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("extern alias X; /* a\n   b */ // c\nclass C;", "extern alias X; /* a\n   b */ // c\n\nclass C;")]
    [DataRow("extern alias X;\n/* c */ class C;", "extern alias X;\n\n/* c */ class C;")]
    [DataRow("extern alias X; /* c */\n/// <summary>\n/// C\n/// </summary>\nclass C;", "extern alias X; /* c */\n\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("extern alias X; /// n\n// c\n/// <summary>\n/// C\n/// </summary>\nclass C;", "extern alias X; /// n\n\n// c\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("extern alias X; /// <summary>\n/// C\n/// </summary>\nclass C;", "extern alias X;\n\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("extern alias X;\n// c\n\nclass C;", "extern alias X;\n\n// c\n\nclass C;")]
    [Requirement("FMT-BLANK-028")]
    public void BlankLineGoesToThePlaceOfTheComments(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switching directive gets the blank line in front of it, a restoring one behind it, and a region directive
    /// its own
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("extern alias X;\n#pragma warning disable CS0169\nclass C;", "extern alias X;\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("extern alias X;\n#pragma warning restore CS0105\nclass C;", "extern alias X;\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("extern alias X;\n#pragma warning disable CS0169\n// c\nclass C;", "extern alias X;\n\n#pragma warning disable CS0169\n\n// c\nclass C;")]
    [DataRow("extern alias X;\n#pragma warning restore CS0105\n#pragma warning disable CS0169\nclass C;", "extern alias X;\n#pragma warning restore CS0105\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("extern alias X;\n\n#pragma warning restore CS0105\nclass C;", "extern alias X;\n\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("extern alias X;\n#pragma warning disable CS0169\n\nclass C;", "extern alias X;\n\n#pragma warning disable CS0169\n\nclass C;")]
    [DataRow("extern alias X;\n#region R\n\nclass C;\n\n#endregion // R", "extern alias X;\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("extern alias X;\n#pragma warning restore CS0105\n#region R\n\nclass C;\n\n#endregion // R", "extern alias X;\n#pragma warning restore CS0105\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("extern alias X;\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R", "extern alias X;\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [Requirement("FMT-BLANK-028")]
    [Requirement("FMT-BLANK-026")]
    public void DirectivesBehindTheExternAliasArePlacedByTheirKind(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the place of the blank line next to a conditional group behind the directive, and with the directive or the type
    /// inside an active branch
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("extern alias X;\n#if NEVER\nextern alias Y;\n#endif\n#pragma warning disable CS0169\nclass C;", "extern alias X;\n#if NEVER\nextern alias Y;\n#endif\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("extern alias X;\n#pragma warning disable CS0169\n// c\n#if NEVER\nextern alias Y;\n#endif\nclass C;", "extern alias X;\n#pragma warning disable CS0169\n// c\n#if NEVER\nextern alias Y;\n#endif\n\nclass C;")]
    [DataRow("extern alias X;\n// c\n#if NEVER\nextern alias Y;\n#endif\nclass C;", "extern alias X;\n\n// c\n#if NEVER\nextern alias Y;\n#endif\n\nclass C;")]
    [DataRow("extern alias X;\n\n#if NEVER\nextern alias Y;\n#endif\nclass C;", "extern alias X;\n\n#if NEVER\nextern alias Y;\n#endif\n\nclass C;")]
    [DataRow("extern alias X;\n#if !NEVER\nclass C;\n#endif", "extern alias X;\n\n#if !NEVER\nclass C;\n#endif")]
    [DataRow("#if NEVER\nextern alias Y;\n#else\nextern alias X;\n#endif\nclass C;", "#if NEVER\nextern alias Y;\n#else\nextern alias X;\n#endif\n\nclass C;")]
    [DataRow("extern alias X;\n#if NEVER\nextern alias Y;\n#endif\n#if NEVER\nextern alias Y;\n#endif\nclass C;", "extern alias X;\n#if NEVER\nextern alias Y;\n#endif\n#if NEVER\nextern alias Y;\n#endif\n\nclass C;")]
    [Requirement("FMT-BLANK-028")]
    [Requirement("FMT-BLANK-026")]
    public void GroupBehindTheExternAliasStaysWithIt(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the examples of an inactive group behind the directive, which stays with it whether it holds an extern alias or a
    /// using directive, and of an active one, whose using directive ends the gap
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("extern alias X;\n#if NEVER\nextern alias Y;\n#endif\nclass C;", "extern alias X;\n#if NEVER\nextern alias Y;\n#endif\n\nclass C;")]
    [DataRow("extern alias X;\n#if NEVER\nusing System.Text;\n#endif\nusing System;\n\nclass C;", "extern alias X;\n#if NEVER\nusing System.Text;\n#endif\n\nusing System;\n\nclass C;")]
    [DataRow("extern alias X;\n#if !NEVER\nusing System.Text;\n#endif\nusing System;\n\nclass C;", "extern alias X;\n\n#if !NEVER\nusing System.Text;\n#endif\nusing System;\n\nclass C;")]
    [Requirement("FMT-BLANK-028")]
    [Requirement("FMT-BLANK-026")]
    public void SpecExampleGroupStaysWithTheDirectiveWhateverItHolds(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a header without any blank line gets one behind each of its parts in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-028")]
    public void HeaderWithoutBlankLinesGetsOneBehindEveryPart()
    {
        const string input = """
                             extern alias X;
                             using System;
                             [assembly: CLSCompliant(true)]
                             namespace N;
                             class C;
                             """;
        const string expected = """
                                extern alias X;

                                using System;

                                [assembly: CLSCompliant(true)]

                                namespace N;

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}