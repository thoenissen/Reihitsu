using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank line behind the last <c>assembly:</c> or <c>module:</c> attribute list of a file
/// </summary>
[TestClass]
public class FileAttributeListBlankLineTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example with an <c>assembly:</c> and a <c>module:</c> list: they stay together, and the blank lines go in
    /// front of the first and behind the last one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    public void SpecExampleListsStayTogetherBehindTheUsingBlock()
    {
        const string input = """
                             using System;
                             [assembly: CLSCompliant(true)]
                             [module: CLSCompliant(true)]
                             class C;
                             """;
        const string expected = """
                                using System;

                                [assembly: CLSCompliant(true)]
                                [module: CLSCompliant(true)]

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a blank line the author wrote between two lists: it is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    public void SpecExampleAuthorsBlankLineBetweenTwoListsIsKept()
    {
        const string input = """
                             [assembly: System.CLSCompliant(true)]

                             [module: System.CLSCompliant(true)]
                             class C;
                             """;
        const string expected = """
                                [assembly: System.CLSCompliant(true)]

                                [module: System.CLSCompliant(true)]

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example with comments: the one behind the list stays on its line, and the blank line goes above the one on
    /// its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    public void SpecExampleCommentBehindTheListStaysOnItsLine()
    {
        const string input = """
                             [assembly: System.CLSCompliant(true)] // note
                             // about C
                             class C;
                             """;
        const string expected = """
                                [assembly: System.CLSCompliant(true)] // note

                                // about C
                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the examples with a namespace and a top-level statement, and every other kind of member behind the list
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\nnamespace N;\n\nclass C;", "[assembly: System.CLSCompliant(true)]\n\nnamespace N;\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nnamespace N\n{\n    class C;\n}", "[assembly: System.CLSCompliant(true)]\n\nnamespace N\n{\n    class C;\n}")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nSystem.Console.WriteLine();", "[assembly: System.CLSCompliant(true)]\n\nSystem.Console.WriteLine();")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[System.Obsolete]\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n[System.Obsolete]\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\ndelegate void D();", "[assembly: System.CLSCompliant(true)]\n\ndelegate void D();")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nenum E\n{\n    A\n}", "[assembly: System.CLSCompliant(true)]\n\nenum E\n{\n    A\n}")]
    [Requirement("FMT-BLANK-027")]
    public void EveryMemberBehindTheListIsSeparatedFromIt(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is inserted between three lists, also when they are identical
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\nclass C;", "[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\nclass C;", "[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [Requirement("FMT-BLANK-027")]
    public void BlankLineStandsBehindTheLastOfThreeLists(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that existing blank lines behind the list are not doubled, and that a run of them becomes one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-014")]
    public void ExistingBlankLinesBehindTheListCollapseToOne()
    {
        const string input = """
                             [assembly: System.CLSCompliant(true)]


                             class C;
                             """;
        const string expected = """
                                [assembly: System.CLSCompliant(true)]

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that nothing is inserted between two lists and none behind the last one at the end of the file, also with a
    /// comment behind it
    /// </summary>
    /// <param name="input">Input, which is formatted already</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n// c")]
    [Requirement("FMT-BLANK-027")]
    public void ListsAtTheEndOfTheFileGetNoBlankLine(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the place of the blank line next to every kind of comment, also one that documents the type and starts behind the
    /// list
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)] /* a\n   b */ // c\nclass C;", "[assembly: System.CLSCompliant(true)] /* a\n   b */ // c\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n/* c */ class C;", "[assembly: System.CLSCompliant(true)]\n\n/* c */ class C;")]
    [DataRow("[assembly: System.CLSCompliant(true)] /* c */\n/// <summary>\n/// C\n/// </summary>\nclass C;", "[assembly: System.CLSCompliant(true)] /* c */\n\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)] /// n\n// c\n/// <summary>\n/// C\n/// </summary>\nclass C;", "[assembly: System.CLSCompliant(true)] /// n\n\n// c\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)] /// <summary>\n/// C\n/// </summary>\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n// c\n\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n// c\n\nclass C;")]
    [Requirement("FMT-BLANK-027")]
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
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning disable CS0169\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning restore CS0105\nclass C;", "[assembly: System.CLSCompliant(true)]\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning disable CS0169\n// c\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n#pragma warning disable CS0169\n\n// c\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning restore CS0105\n#pragma warning disable CS0169\nclass C;", "[assembly: System.CLSCompliant(true)]\n#pragma warning restore CS0105\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n#pragma warning restore CS0105\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning disable CS0169\n\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n#pragma warning disable CS0169\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#region R\n\nclass C;\n\n#endregion // R", "[assembly: System.CLSCompliant(true)]\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning restore CS0105\n#region R\n\nclass C;\n\n#endregion // R", "[assembly: System.CLSCompliant(true)]\n#pragma warning restore CS0105\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R", "[assembly: System.CLSCompliant(true)]\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-026")]
    public void DirectivesBehindTheListArePlacedByTheirKind(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the place of the blank line next to a conditional group behind the list, and with the list or the type inside an
    /// active branch
    /// </summary>
    /// <param name="input">Input</param>
    /// <param name="expected">Expected output</param>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n#pragma warning disable CS0169\nclass C;", "[assembly: System.CLSCompliant(true)]\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning disable CS0169\n// c\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\nclass C;", "[assembly: System.CLSCompliant(true)]\n#pragma warning disable CS0169\n// c\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n// c\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n// c\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#if !NEVER\nclass C;\n#endif", "[assembly: System.CLSCompliant(true)]\n\n#if !NEVER\nclass C;\n#endif")]
    [DataRow("#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#else\n[assembly: System.CLSCompliant(true)]\n#endif\nclass C;", "#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#else\n[assembly: System.CLSCompliant(true)]\n#endif\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\nclass C;", "[assembly: System.CLSCompliant(true)]\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n#if NEVER\n[assembly: System.Reflection.AssemblyTitle(\"T\")]\n#endif\n\nclass C;")]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-026")]
    public void GroupBehindTheListStaysWithIt(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a conditional group that holds a list: it stays with the list in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-026")]
    public void SpecExampleGroupWithAListStaysWithTheListInFront()
    {
        const string input = """
                             [assembly: System.CLSCompliant(true)]
                             #if NEVER
                             [assembly: System.Reflection.AssemblyTitle("T")]
                             #endif
                             class C;
                             """;
        const string expected = """
                                [assembly: System.CLSCompliant(true)]
                                #if NEVER
                                [assembly: System.Reflection.AssemblyTitle("T")]
                                #endif

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a switching directive in front of the list and a restoring one behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-026")]
    public void SpecExampleDirectivePairEnclosesTheList()
    {
        const string input = """
                             #pragma warning disable CS3021
                             [assembly: System.CLSCompliant(true)]
                             #pragma warning restore CS3021
                             class C;
                             """;
        const string expected = """
                                #pragma warning disable CS3021
                                [assembly: System.CLSCompliant(true)]
                                #pragma warning restore CS3021

                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is inserted between an attribute list of a type and the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-027")]
    public void ListOfATypeGetsNoBlankLine()
    {
        const string input = """
                             [System.Obsolete]
                             class C;
                             """;

        AssertRuleResult(input);
    }

    #endregion // Tests
}