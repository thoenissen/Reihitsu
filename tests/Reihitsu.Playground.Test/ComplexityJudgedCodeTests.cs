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

    /// <summary>
    /// The first PLAY-021 example without the method that is not marked, so that every member is marked
    /// </summary>
    private const string AllMarkedSource = """
                                           using System.CodeDom.Compiler;

                                           class C
                                           {
                                               [GeneratedCode("tool", "1.0")]
                                               int First(int value)
                                               {
                                                   return value > 0 ? 1 : 0;
                                               }
                                           }
                                           """;

    /// <summary>
    /// The property of <see cref="ComplexitySamples.MarkedAccessors"/> whose <c>get</c> accessor alone is marked, with the empty
    /// line in front of it
    /// </summary>
    private const string HalfMember = """


                                          public int Half
                                          {
                                              [GeneratedCode("tool", "1.0")]
                                              get => _value > 0 ? 1 : 0;
                                              set => _value = value;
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
    [DataRow(ComplexitySamples.MarkedAccessors, "set: total 0 |         set => _value = value;", DisplayName = "marked property, indexer, and event")]
    [DataRow(ComplexitySamples.AttributeNames, ComplexitySamples.AttributeNamesNotes, DisplayName = "names of the attribute")]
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
    /// Verifies the specification example: without the property whose <c>set</c> accessor is not marked, the page shows no note and
    /// the line that no member is scored
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-021")]
    public void SpecExampleMarkedAccessorsAloneShowTheLine()
    {
        var source = ComplexitySamples.MarkedAccessors.Replace(HalfMember, string.Empty, StringComparison.Ordinal);

        Assert.DoesNotContain("Half", source);

        AssertOnlyTheLineIsShown(source);
    }

    /// <summary>
    /// Verifies that a mark on a property covers each of its accessors
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get { return _a ? 1 : 0; } }", "", DisplayName = "property, get block")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get => _a ? 1 : 0; }", "", DisplayName = "property, get arrow")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] bool P { set { _a = value || _a; } }", "", DisplayName = "property, set block")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] bool P { set => _a = value || _a; }", "", DisplayName = "property, set arrow")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] bool P { get => _a; init => _a = value || _a; }", "", DisplayName = "property, get and init")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] static int P { get { return S ? 1 : 0; } } static bool S;", "", DisplayName = "static property")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get => field > 0 ? 1 : 0; set => field = value; } = true ? 1 : 0;", "", DisplayName = "property with an initializer")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int I.P { get { return _a ? 1 : 0; } }", "interface I { int P { get; } }", DisplayName = "explicit property")]
    [DataRow("[System.CodeDom.Compiler.GeneratedCode(\"t\", \"1\")] int P { get { return _a ? 1 : 0; } }", "", DisplayName = "attribute by its full name")]
    public void AccessorOfAMarkedPropertyHasNoNotes(string member, string rest)
    {
        AssertOnlyTheLineIsShown(CreateSource(member, rest));
    }

    /// <summary>
    /// Verifies that a mark on an indexer or an event covers each of its accessors
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int this[int i] { get { return _a ? 1 : 0; } }", "", DisplayName = "indexer, get block")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int this[int i] { get => _a ? 1 : 0; set => _a = value > 0 || _a; }", "", DisplayName = "indexer, get and set arrow")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] event System.Action E { add { _a = _a ? true : false; } remove { _a = _a ? true : false; } }", "", DisplayName = "event, blocks")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] event System.Action E { add => _a = _a || true; remove => _a = _a || true; }", "", DisplayName = "event, arrows")]
    public void AccessorOfAMarkedIndexerOrEventHasNoNotes(string member, string rest)
    {
        AssertOnlyTheLineIsShown(CreateSource(member, rest));
    }

    /// <summary>
    /// Verifies that a mark on a property, an indexer, or an event covers the local functions in its accessors, also those of
    /// a <c>partial</c> property
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get { return L(); int L() { return _a ? 1 : 0; } } }", "", DisplayName = "local function in a property")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int this[int i] { get { return L(); int L() { return _a ? 1 : 0; } } }", "", DisplayName = "local function in an indexer")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] event System.Action E { add { L(); void L() { _a = _a ? true : false; } } remove { } }", "", DisplayName = "local function in an event")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get { return L(); [GeneratedCode(\"t\", \"1\")] int L() { return _a ? 1 : 0; } } }", "", DisplayName = "marked local function in a marked property")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get { return L(); int L() { return K(); int K() { return _a ? 1 : 0; } } } }", "", DisplayName = "nested local functions in a property")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] partial int P { get; }", "partial class C { partial int P { get { return L(); int L() { return _a ? 1 : 0; } } } }", DisplayName = "local function in a partial property")]
    public void LocalFunctionInAnAccessorOfAMarkedMemberHasNoNotes(string member, string rest)
    {
        AssertOnlyTheLineIsShown(CreateSource(member, rest));
    }

    /// <summary>
    /// Verifies that a mark on either part of a <c>partial</c> property, indexer, or event covers each of its accessors
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] partial int P { get; }", "partial class C { partial int P { get { return _a ? 1 : 0; } } }", DisplayName = "partial property, marked on the part without a body")]
    [DataRow("partial int P { get; }", "partial class C { [GeneratedCode(\"t\", \"1\")] partial int P { get { return _a ? 1 : 0; } } }", DisplayName = "partial property, marked on the part with the body")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] partial int this[int i] { get; }", "partial class C { partial int this[int i] { get { return _a ? 1 : 0; } } }", DisplayName = "partial indexer, marked on the part without a body")]
    [DataRow("partial int this[int i] { get; }", "partial class C { [GeneratedCode(\"t\", \"1\")] partial int this[int i] { get { return _a ? 1 : 0; } } }", DisplayName = "partial indexer, marked on the part with the body")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] partial event System.Action E;", "partial class C { partial event System.Action E { add { _a = _a ? true : false; } remove { } } }", DisplayName = "partial event, marked on the part without a body")]
    [DataRow("partial event System.Action E;", "partial class C { [GeneratedCode(\"t\", \"1\")] partial event System.Action E { add { _a = _a ? true : false; } remove { } } }", DisplayName = "partial event, marked on the part with the body")]
    public void AccessorOfAPartialMemberMarkedOnEitherPartHasNoNotes(string member, string rest)
    {
        AssertOnlyTheLineIsShown(CreateSource(member, rest));
    }

    /// <summary>
    /// Verifies that a mark on a type covers the accessors in it
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("", "[GeneratedCode(\"t\", \"1\")] class D { bool _a; int P { get { return _a ? 1 : 0; } } }", DisplayName = "accessor in a marked type")]
    [DataRow("", "[GeneratedCode(\"t\", \"1\")] class D { class E { bool _a; int P { get { return _a ? 1 : 0; } } } }", DisplayName = "accessor in a type inside a marked type")]
    public void AccessorInAMarkedTypeHasNoNotes(string member, string rest)
    {
        AssertOnlyTheLineIsShown(CreateSource(member, rest));
    }

    /// <summary>
    /// Verifies the other side of <see cref="AccessorOfAMarkedPropertyHasNoNotes"/> and of the marks on other members and on
    /// types: an accessor that no mark covers, and a marked one that RH2009 judges all the same, have their notes
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    /// <param name="expected">The notes</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [DataRow("int P { get { return _a ? 1 : 0; } }", "", "get: total 1, +1 ?:", DisplayName = "property without a mark")]
    [DataRow("[GeneratedCode(\"t\", \"1\")] int P { get { return _a ? 1 : 0; } } int Q { get { return _a ? 1 : 0; } }", "", "get: total 1, +1 ?:", DisplayName = "unmarked property behind a marked one")]
    [DataRow("int P { [GeneratedCode(\"t\", \"1\")] get { return _a ? 1 : 0; } set { } }", "", "set: total 0", DisplayName = "mark on the get accessor")]
    [DataRow("event System.Action E { [GeneratedCode(\"t\", \"1\")] add { } remove { _a = _a ? true : false; } }", "", "remove: total 1, +1 ?:", DisplayName = "mark on the add accessor")]
    [DataRow("int P { get { return L(); [GeneratedCode(\"t\", \"1\")] int L() { return _a ? 1 : 0; } } }", "", "get: total 0, L: total 1, +1 ?:", DisplayName = "marked local function in an unmarked property")]
    [DataRow("[Own.GeneratedCode] int P { get { return _a ? 1 : 0; } }", "namespace Own { class GeneratedCodeAttribute : System.Attribute { } }", "get: total 1, +1 ?:", DisplayName = "attribute of another type")]
    [DataRow("", "[GeneratedCode(\"t\", \"1\")] partial class D { bool _a; int P { get { return _a ? 1 : 0; } } } partial class D { }", "get: total 1, +1 ?:", DisplayName = "property in a marked type of several parts")]
    [DataRow("[GeneratedCodes(\"t\", \"1\")] int P { get { return _a ? 1 : 0; } }", "", "get: total 1, +1 ?:", DisplayName = "suffix written out as another name")]
    public void AccessorThatNoMarkCoversHasNotes(string member, string rest, string expected)
    {
        Assert.AreEqual(expected, string.Join(", ", ComplexityPage.ShowNoteTexts(CreateSource(member, rest))));
    }

    /// <summary>
    /// Verifies that a member keeps its notes when the code suppresses the diagnostic of RH2009 on it
    /// </summary>
    /// <param name="prefix">What stands in front of the method</param>
    [TestMethod]
    [DataRow("#pragma warning disable RH2009\n", DisplayName = "directive")]
    [DataRow("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Design\", \"RH2009\")]\n", DisplayName = "attribute")]
    public void SuppressedMemberKeepsItsNotes(string prefix)
    {
        Assert.AreSequenceEqual(new[] { "M: total 3", "+1 ?:, +2 ?: (nesting 1)" },
                                ComplexityPage.ShowNoteTexts($"class C\n{{\n{prefix}int M(int a)\n{{\nint /* c */ b = a;\n\nreturn a > 0 ? (a > 1 ? 2 : b) : 0;\n}}\n}}"));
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
    /// Verifies that input with a syntax error and input marked as generated show their message box alone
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
    [DataRow(AllMarkedSource, DisplayName = "every member marked")]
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

    /// <summary>
    /// Creates a code whose class holds a member and that the formatter leaves unchanged, so its accessors stay as the test writes
    /// them
    /// </summary>
    /// <param name="member">The member of the class</param>
    /// <param name="rest">The code behind the class</param>
    /// <returns>The code</returns>
    private static string CreateSource(string member, string rest)
    {
        return $"using System.CodeDom.Compiler; partial class C {(rest.Contains("interface I", StringComparison.Ordinal) ? ": I " : string.Empty)}{{ int /* c */ _c; bool _a; {member} }} {rest}";
    }

    /// <summary>
    /// Shows a source and asserts that the page shows no note, and the line that no member is scored
    /// </summary>
    /// <param name="source">The code</param>
    private static void AssertOnlyTheLineIsShown(string source)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreEqual(source, page.Output);
            Assert.AreEqual(string.Empty, page.GetNotes());
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);
        }
    }

    #endregion // Methods
}