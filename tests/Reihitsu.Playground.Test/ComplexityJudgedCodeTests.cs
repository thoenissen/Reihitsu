using System;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the code that has notes, and for the line that says why there are none
/// </summary>
[TestClass]
public class ComplexityJudgedCodeTests
{
    #region Constants

    /// <summary>
    /// The input of the PLAY-009 example
    /// </summary>
    private const string HiddenCodeSource = "class C\n{\n    void M()\n    {\n#if !A\n        /*\n#else\n        var s = @\"\n        */\n        int  x = 1; //\";\n#endif\n    }\n}";

    /// <summary>
    /// Marked code of one part: a property, a field, a type, and a method marked through an alias
    /// </summary>
    private const string MarkedMembersSource = """
                                               using System.CodeDom.Compiler;

                                               using Tool = System.CodeDom.Compiler.GeneratedCodeAttribute;

                                               class C
                                               {
                                                   [GeneratedCode("tool", "1.0")]
                                                   private int _field = 1;

                                                   [GeneratedCode("tool", "1.0")]
                                                   int Property => _field > 0 ? 1 : 0;

                                                   [Tool("tool", "1.0")]
                                                   int Method(int value)
                                                   {
                                                       return value > 0 ? 1 : 0;
                                                   }
                                               }

                                               [GeneratedCode("tool", "1.0")]
                                               class D
                                               {
                                                   int Member(int value)
                                                   {
                                                       return value > 0 ? 1 : 0;
                                                   }
                                               }
                                               """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification examples: marked code that RH2009 does not judge has no notes, and marked code that it judges
    /// has them; under LF and CRLF line endings
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="expected">The lines that carry notes</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow(ComplexitySamples.Marked, ComplexitySamples.MarkedNotes, DisplayName = "marked method")]
    [DataRow(ComplexitySamples.MarkedButJudged, ComplexitySamples.MarkedButJudgedNotes, DisplayName = "marked type of several parts and local function")]
    public void SpecExampleMarkedCodeHasNotesWhereItIsJudged(string source, string expected)
    {
        Assert.AreEqual(expected, ComplexityPage.ShowNotes(source));
        Assert.AreEqual(expected, ComplexityPage.ShowNotes(source.Replace("\n", "\r\n", StringComparison.Ordinal)));
    }

    /// <summary>
    /// Verifies that a marked property, field, method, and type have no notes, and that the page then says that no member is
    /// scored
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-021")]
    public void CodeWhoseMembersAreAllMarkedShowsTheLine()
    {
        using (var page = ComplexityPage.Show(MarkedMembersSource))
        {
            Assert.IsEmpty(page.GetRows());
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);
        }
    }

    /// <summary>
    /// Verifies the specification example: input that the formatter leaves unchanged as unsupported shows its message and the
    /// notes of the unchanged code
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-021")]
    public void SpecExampleUnsupportedInputShowsTheNotesOfTheUnchangedCode()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Unsupported))
        {
            Assert.AreSequenceEqual(new[] { "The input contains syntax the formatter does not support and was left unchanged: line 5, column 13 — a comment between a variable declaration's own tokens." },
                                    PlaygroundMarkup.GetMessageLines(page.Page));
            Assert.AreEqual(ComplexitySamples.Unsupported, page.Output);
            Assert.AreEqual("M: total 1 |     int M(int value)\n+1 ?:      |         return value > 0 ? a : 0;", page.GetNotes());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies that input with code hidden in another build configuration shows its message and the notes of the unchanged code
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-021")]
    public void InputWithHiddenCodeShowsTheNotesOfTheUnchangedCode()
    {
        using (var page = ComplexityPage.Show(HiddenCodeSource))
        {
            Assert.AreSequenceEqual(new[] { "The input contains code hidden in another build configuration and was left unchanged." },
                                    PlaygroundMarkup.GetMessageLines(page.Page));
            Assert.AreEqual("M: total 0 |     void M()", page.GetNotes());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies that input with a syntax error and input marked as generated show their message box alone, with the type
    /// information loaded
    /// </summary>
    /// <param name="source">The input</param>
    /// <param name="message">The first line of the message box</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("public class Sample{ int x }", "The input contains syntax errors and was left unchanged.", DisplayName = "syntax error")]
    [DataRow("class C{int M(int a){return a > 0 ? 1 : 0;} int x }", "The input contains syntax errors and was left unchanged.", DisplayName = "syntax error behind a member")]
    [DataRow("// <auto-generated/>\npublic class Sample{public int Add(int a,int b){return a+b;}}", "The input is marked as generated and was left unchanged.", DisplayName = "generated")]
    public void InputWithoutAReliableScoreShowsTheMessageBoxAlone(string source, string message)
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Marked))
        {
            Assert.IsNotEmpty(page.GetRows());

            page.Format(source);

            Assert.AreEqual(message, PlaygroundMarkup.GetMessageLines(page.Page)[0]);
            Assert.IsEmpty(page.GetRows());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies that input whose generated-code marker does not count shows the notes of its formatted code
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-021")]
    [Requirement("PLAY-015")]
    public void InputWhoseGeneratedMarkerDoesNotCountShowsItsNotes()
    {
        using (var page = ComplexityPage.Show("// <Auto-Generated/>\nclass C{int M(int a){return a > 0 ? 1 : 0;}}"))
        {
            Assert.AreEqual("// <Auto-Generated/>\nclass C\n{\n    int M(int a)\n    {\n        return a > 0 ? 1 : 0;\n    }\n}", page.Output);
            Assert.AreEqual("M: total 1 |     int M(int a)\n+1 ?:      |         return a > 0 ? 1 : 0;", page.GetNotes());
        }
    }

    /// <summary>
    /// Verifies the specification example, and its boundary, code without any declaration: without a judged member, the page shows
    /// the line and no notes
    /// </summary>
    /// <param name="source">The code</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow(ComplexitySamples.NoMember, DisplayName = "no judged member")]
    [DataRow("", DisplayName = "empty")]
    [DataRow("enum E\n{\n    A = true ? 1 : 0\n}", DisplayName = "enum value")]
    public void SpecExampleCodeWithoutAJudgedMemberShowsTheLine(string source)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.IsEmpty(page.GetRows());
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);

            page.Format(ComplexitySamples.Marked);

            Assert.IsNotEmpty(page.GetRows());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    #endregion // Methods
}