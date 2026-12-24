using System;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the line that says that an unknown type can change a total: where it is shown, and where an unknown type
/// changes nothing
/// </summary>
[TestClass]
public class ComplexityUnknownTypeTests
{
    #region Methods

    /// <summary>
    /// Verifies the specification example, each method on its own: the line is shown where a declaration of the unknown name can
    /// change the total
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("int Find(Order order) { return order.Find(1); }", 0, DisplayName = "Find")]
    [DataRow("void Visit(Order order) { Visit(order.Next); }", 0, DisplayName = "Visit")]
    [DataRow("bool Extended(List<int> values, bool strict) { return values.IsSorted() & strict; }", 0, DisplayName = "Extended")]
    [DataRow("bool Inherited(bool strict) { return IsPaid & strict; }", 0, DisplayName = "Inherited")]
    [DataRow("bool Higher(Order order, bool a, bool b, bool c, bool d) { return (a & b) & order.IsPaid & (c & d); }", 2, DisplayName = "Higher")]
    public void SpecExampleUnknownNameThatCanChangeATotalShowsTheLine(string member, int total)
    {
        AssertLine(member, total, true);
    }

    /// <summary>
    /// Verifies the specification example, each method on its own: the line is not shown where the unknown name cannot change the
    /// total, nor where an operator or a call does not bind for another reason
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("int Count(Order order) { return order.Lines; }", 0, DisplayName = "Count")]
    [DataRow("bool Flag(Order order) { return (order.Flags & 4) != 0; }", 0, DisplayName = "Flag")]
    [DataRow("int Find(int id) { return Find(id - 1) + _order.Find(id); }", 1, DisplayName = "Find")]
    [DataRow("int Text(int value) { return Text(\"a\"); }", 0, DisplayName = "Text")]
    [DataRow("bool Same(Order order, bool a, bool b) { return (a & b) & order.IsPaid; }", 1, DisplayName = "Same")]
    [DataRow("int Load(int id) { return _order.Load(id, true); }", 0, DisplayName = "Load")]
    public void SpecExampleUnknownNameThatChangesNoTotalShowsNoLine(string member, int total)
    {
        AssertLine(member, total, false);
    }

    /// <summary>
    /// Verifies the further shapes in which an unknown name can change a total: the other operators, <c>bool?</c>, unknown types
    /// on both sides, an operator between others, a parameter the call may leave out, a local function, and an initializer
    /// </summary>
    /// <param name="member">The member</param>
    /// <param name="total">The total of the last scored member</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order, bool a) { return a | order.IsPaid; }", 0, DisplayName = "|")]
    [DataRow("bool M(Order order, bool a) { return order.IsPaid ^ a; }", 0, DisplayName = "^")]
    [DataRow("bool? M(Order order, bool? a) { return a & order.IsPaid; }", 0, DisplayName = "bool?")]
    [DataRow("bool M(Order order) { return order.IsPaid & order.IsOpen; }", 0, DisplayName = "both sides")]
    [DataRow("bool M(Order order, bool a, bool b) { return a & b | order.IsPaid; }", 1, DisplayName = "another operator")]
    [DataRow("bool M(Order order, bool a, bool b) { return a && (order.IsPaid & b); }", 1, DisplayName = "inside a sequence")]
    [DataRow("int M(int id, bool deep = false) { return _order.M(id); }", 0, DisplayName = "optional parameter")]
    [DataRow("int M(params int[] ids) { return _order.M(1, 2, 3); }", 0, DisplayName = "params")]
    [DataRow("void M() { void Visit(Order order) { Visit(order.Next); } }", 0, DisplayName = "local function")]
    [DataRow("private bool _paid = Order.IsPaid & Order.IsOpen;", 0, DisplayName = "initializer")]
    public void UnknownNameThatCanChangeATotalShowsTheLine(string member, int total)
    {
        AssertLine(member, total, true);
    }

    /// <summary>
    /// Verifies the further shapes in which an unknown name cannot change a total: an operand that is never a <c>bool</c>, a
    /// compound assignment, a call by another name or with too many arguments, a recursion that counts already, and
    /// <c>dynamic</c>, which is no unknown name
    /// </summary>
    /// <param name="member">The member</param>
    /// <param name="total">The total of the member</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order, int mask) { return (mask & order.Flags) != 0; }", 0, DisplayName = "int variable")]
    [DataRow("bool M(Order order, bool a) { a &= order.IsPaid; return a; }", 0, DisplayName = "compound assignment")]
    [DataRow("bool M(Order order, bool a) { return a && order.IsPaid; }", 1, DisplayName = "&&")]
    [DataRow("int M(Order order) { return order.Find(1); }", 0, DisplayName = "another name")]
    [DataRow("void M(Order order) { M(order.Next, 1); }", 0, DisplayName = "too many arguments")]
    [DataRow("void M(Order order) { M(order); }", 1, DisplayName = "argument of the parameter's type")]
    [DataRow("int M(int id) { return _order.M(id) + M(id - 1); }", 1, DisplayName = "counted by a later call")]
    [DataRow("bool M(dynamic item, bool a) { return item & a; }", 0, DisplayName = "dynamic")]
    [DataRow("int M(Order order) { return order == null ? 1 : 0; }", 1, DisplayName = "condition")]
    public void UnknownNameThatChangesNoTotalShowsNoLine(string member, int total)
    {
        AssertLine(member, total, false);
    }

    /// <summary>
    /// Verifies that an unknown name in code that has no total does not cause the line
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-024")]
    public void UnknownNameInCodeThatIsNotJudgedShowsNoLine()
    {
        const string source = "class C{[System.CodeDom.Compiler.GeneratedCode(\"t\", \"1\")] bool First(Order order, bool a) { return order.IsPaid & a; } int Second() { return 1; }}";

        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreSequenceEqual(new[] { "Second: total 0" }, page.GetNoteTexts());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies the specification examples: a total that differs in the project without an unknown name does not cause the line,
    /// neither for the other part of a partial type nor for code that <c>#if NET</c> excludes on the page
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="total">The first note</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow(ComplexitySamples.PartialType, "Get: total 1", DisplayName = "partial type")]
    [DataRow("class C\n{\n    int M(int value)\n    {\n#if NET\n        return value > 0 ? 1 : 0;\n#else\n        return 0;\n#endif\n    }\n}", "M: total 0", DisplayName = "#if NET")]
    public void SpecExampleTotalThatDiffersWithoutAnUnknownNameShowsNoLine(string source, string total)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreEqual(total, page.GetNoteTexts()[0]);
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Shows a member in a class with an unknown base class and a field of an unknown type, and asserts its total and the line
    /// </summary>
    /// <param name="member">The member</param>
    /// <param name="total">The total of the last scored member</param>
    /// <param name="isShown">Whether the line is shown</param>
    private static void AssertLine(string member, int total, bool isShown)
    {
        using (var page = ComplexityPage.Show($"class C : Entity {{ private Order _order; {member} }}"))
        {
            Assert.AreEqual(total, page.GetTotals()[^1].Total, string.Join(Environment.NewLine, page.GetNoteTexts()));
            Assert.AreEqual(isShown ? ComplexityPage.UnknownTypesLine : string.Empty, page.Line);
        }
    }

    #endregion // Methods
}