using System;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the line that says that a total can differ: it is shown when the code uses an unknown name and an operator
/// or a call by the member's own name is not resolved, unless an exception names it
/// </summary>
[TestClass]
public class ComplexityUnknownTypeTests
{
    #region Constants

    /// <summary>
    /// A generic method that returns its argument, for the methods that call it
    /// </summary>
    private const string GenericMethod = "static T Id<T>(T value) { return value; } ";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example, each method on its own: the line is shown for an operator or a call by the
    /// member's own name that is not resolved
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
    [DataRow("bool Compared(Order order) { return (order.Lines == 0) & (order.Open > 1); }", 0, DisplayName = "Compared")]
    public void SpecExampleUnresolvedOperatorOrCallShowsTheLine(string member, int total)
    {
        AssertLine(member, total, true);
    }

    /// <summary>
    /// Verifies the specification example, each method on its own: the line is not shown without such an operator or call, where the
    /// compiler resolves it or leaves it to run time, and where the recursion counts already
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("int Count(Order order) { return order.Lines; }", 0, DisplayName = "Count")]
    [DataRow("bool And(Order order, bool a, bool b) { return order.IsPaid && (a & b); }", 2, DisplayName = "And")]
    [DataRow("object Late(Order order, dynamic item, bool strict) { return item & strict; }", 0, DisplayName = "Late")]
    [DataRow("int Find(int id) { return Find(id - 1) + _order.Find(id); }", 1, DisplayName = "Find")]
    public void SpecExampleNothingUnresolvedShowsNoLine(string member, int total)
    {
        AssertLine(member, total, false);
    }

    /// <summary>
    /// Verifies the specification example of what the rule costs, each method on its own: the line is shown although no declaration of
    /// the unknown name changes the total
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool Same(Order order, bool a, bool b) { return (a & b) & order.IsPaid; }", 1, DisplayName = "Same")]
    [DataRow("int Text(int value) { return Text(\"a\"); }", 0, DisplayName = "Text")]
    [DataRow("int Load(int id) { return _order.Load(id, true); }", 0, DisplayName = "Load")]
    public void SpecExampleUnneededLineIsShown(string member, int total)
    {
        AssertLineInPlainClass($"private Order _order; {member}", total, true);
    }

    /// <summary>
    /// Verifies the specification example: a base type that is unknown without its directive leaves a call unresolved in another type,
    /// and with the directive the call counts
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-024")]
    public void SpecExampleUnknownNameFarFromTheCallShowsTheLine()
    {
        const string source = "class Node { public NodeCollection Children { get; } bool Mark(bool strict) { foreach (var child in Children) { child.Mark(strict); } return strict; } } class NodeCollection : Collection<Node>;";

        AssertLineOfSource(source, 1, true);
        AssertLineOfSource($"using System.Collections.ObjectModel; {source}", 2, false);
    }

    /// <summary>
    /// Verifies the specification example and further code that holds an operator or a call that is not resolved: without an unknown
    /// name there is no line, and with one anywhere in the code there is
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("int Text(int value) { return Text(\"a\"); }", DisplayName = "Text")]
    [DataRow("object Empty(bool strict) { var value = null; return value & strict; }", DisplayName = "Empty")]
    [DataRow("object M(DateTime date, bool strict) { return date & strict; }", DisplayName = "struct and bool")]
    [DataRow("bool Get(int value) { return true; } bool M(bool strict) { return Get(\"x\") & strict; }", DisplayName = "call with a wrong argument that returns bool")]
    [DataRow("object M(bool strict) { var value = default; return value & strict; }", DisplayName = "default")]
    public void UnresolvedCodeShowsTheLineOnlyWithAnUnknownName(string member)
    {
        AssertLineInPlainClass(member, 0, false);
        AssertLineInPlainClass($"private Order _order; {member}", 0, true);
        AssertLineOfSource($"class Other : Entity {{ }} class C {{ {member} }}", 0, true);
        AssertLineOfSource($"class Other {{ int Get() {{ return \"a\".Size; }} }} class C {{ {member} }}", 0, true);
        AssertLineOfSource($"[Table] class Other {{ }} class C {{ {member} }}", 0, true);
        AssertLineOfSource($"using Shop.Orders; class C {{ {member} }}", 0, true);
    }

    /// <summary>
    /// Verifies that an unknown name shows the line wherever the code writes it, for an unresolved operator and for an unresolved
    /// call by the member's own name. It is the only unknown name of the code and stands outside of the method
    /// </summary>
    /// <param name="code">The code in front of the class of the method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("class A { object F(string text) { return text?.Unknown(); } }", DisplayName = "method after ?.")]
    [DataRow("class A { object F(string text) { return text?.Unknown<int>(); } }", DisplayName = "generic method after ?.")]
    [DataRow("class A { object F(string text) { return text?.Unknown; } }", DisplayName = "property after ?.")]
    [DataRow("class A { object F(string text) { return text?.Trim()?.Unknown(); } }", DisplayName = "after a second ?.")]
    [DataRow("class A { object F(string text) { return text?.Trim().Unknown(); } }", DisplayName = "after ?. and .")]
    [DataRow("class A { object F(string text) { return text?[0].Unknown(); } }", DisplayName = "after ?[ ]")]
    [DataRow("class A { object F(string text) { return text?.Unknown ?? text; } }", DisplayName = "after ?. in front of ??")]
    [DataRow("class A { async Task F(string text) { await text?.Unknown(); } }", DisplayName = "after ?. behind await")]
    [DataRow("class A { Func<string, object> F() { return text => text?.Unknown(); } }", DisplayName = "after ?. in a lambda")]
    [DataRow("partial class A { object F(A other) { return other?.Unknown; } }", DisplayName = "after ?. on a partial type")]
    [DataRow("class A { void F(A other) { other?.Unknown = 1; } }", DisplayName = "assignment after ?.")]
    [DataRow("class A { object F(string text) { return text.Unknown(); } }", DisplayName = "method after .")]
    [DataRow("class A { object F() { return string.Unknown; } }", DisplayName = "after a keyword type")]
    [DataRow("class A { object F() { return Math.Unknown(1); } }", DisplayName = "after a known type")]
    [DataRow("class A { object F() { return System.Math.Unknown; } }", DisplayName = "after a known type with its namespace")]
    [DataRow("class A { object F() { return System.Unknown.Value; } }", DisplayName = "type behind a known namespace")]
    [DataRow("class A { object F() { return global::System.Unknown.Value; } }", DisplayName = "type behind global:: and a namespace")]
    [DataRow("class A { object F() { return global::Unknown.Value; } }", DisplayName = "type behind global::")]
    [DataRow("class A { object F() { return System.Unknown.Inner.Value; } }", DisplayName = "namespace behind a known namespace")]
    [DataRow("class A { object F() { return System.Unknown.Get(1); } }", DisplayName = "call on a type behind a known namespace")]
    [DataRow("class A { object F() { return System.Unknown<int>.Get(); } }", DisplayName = "generic type behind a known namespace")]
    [DataRow("namespace Shop.Orders { class A { object F() { return Shop.Unknown.Value; } } }", DisplayName = "type behind a namespace of the code")]
    [DataRow("class A { class Inner { } object F() { return A.Unknown.Value; } }", DisplayName = "type behind a type of the code")]
    [DataRow("class A { object F() { return nameof(System.Unknown); } }", DisplayName = "nameof behind a known namespace")]
    [DataRow("class A { object F() { return nameof(Unknown); } }", DisplayName = "nameof")]
    [DataRow("class A { object F() { return typeof(System.Unknown); } }", DisplayName = "typeof")]
    [DataRow("class A { bool F(object value) { switch (value) { case System.Unknown.Value: return true; default: return false; } } }", DisplayName = "case behind a known namespace")]
    [DataRow("class A { bool F(object value) { return value is System.Unknown.Value; } }", DisplayName = "is behind a known namespace")]
    [DataRow("class A { bool F(object value) { return value is Unknown; } }", DisplayName = "type test")]
    [DataRow("class A { bool F(string value) { return value is { Unknown: 1 }; } }", DisplayName = "property pattern")]
    [DataRow("class A { [Obsolete(System.Unknown.Value)] void F() { } }", DisplayName = "argument of an attribute behind a known namespace")]
    [DataRow("class A { [System.Unknown] void F() { } }", DisplayName = "attribute behind a known namespace")]
    [DataRow("class A { [Obsolete(Unknown = 1)] void F() { } }", DisplayName = "named argument of an attribute")]
    [DataRow("class A { void F(int value = System.Unknown.Value) { } }", DisplayName = "default value")]
    [DataRow("enum A { First = System.Unknown.Value }", DisplayName = "value of an enum")]
    [DataRow("class A { object F() { return Unknown; } }", DisplayName = "simple name")]
    [DataRow("class A { object F() { return Unknown(1); } }", DisplayName = "called simple name")]
    [DataRow("class A { object F() { return new Unknown(); } }", DisplayName = "new")]
    [DataRow("class A { object F() { return new System.Unknown(); } }", DisplayName = "new behind a known namespace")]
    [DataRow("class A { int B { get; set; } object F() { return new A { Unknown = 1 }; } }", DisplayName = "object initializer")]
    [DataRow("record A(int B) { A F() { return this with { Unknown = 1 }; } }", DisplayName = "with")]
    [DataRow("class A { void F() { F(unknown: 1); } }", DisplayName = "named argument")]
    [DataRow("class A { void F() { goto Unknown; } }", DisplayName = "goto")]
    [DataRow("class A { object F() { return (System.Unknown)null; } }", DisplayName = "cast")]
    [DataRow("class A { void F(System.Unknown value) { } }", DisplayName = "parameter type behind a known namespace")]
    [DataRow("class A { List<Unknown> _values; }", DisplayName = "type argument")]
    [DataRow("class A { System.Unknown<int> _values; }", DisplayName = "generic type")]
    [DataRow("class A { Unknown[] _values; }", DisplayName = "array")]
    [DataRow("class A : System.Unknown { }", DisplayName = "base type behind a known namespace")]
    [DataRow("class A<T> where T : Unknown { }", DisplayName = "constraint")]
    [DataRow("using System.Unknown;", DisplayName = "using behind a known namespace")]
    [DataRow("using static System.Unknown;", DisplayName = "using static")]
    [DataRow("using Alias = System.Unknown;", DisplayName = "alias")]
    [DataRow("class A { public override void Unknown() { } }", DisplayName = "override without a member of the base type")]
    [DataRow("class A { public override string ToString(int value) { return null; } }", DisplayName = "override of a member with other parameters")]
    [DataRow("interface I { } class A : I { void I.Unknown() { } }", DisplayName = "explicit implementation without a member of the interface")]
    [DataRow("interface I { void F(); } class A : I { public void F() { } void I.F(int value) { } }", DisplayName = "explicit implementation of a member with other parameters")]
    [DataRow("class A { void F(string text) { } void F(Version version) { } void G() { F(null); } }", DisplayName = "ambiguous call")]
    [DataRow("record A(int X, int Y) { bool F(A other) { return other is A(Unknown: 1, Y: 2); } }", DisplayName = "name in a positional pattern")]
    [DataRow("class A { void F(string text) { lock (text.Unknown) { } } }", DisplayName = "lock")]
    [DataRow("class A { void F(string text) { using (text.Unknown) { } } }", DisplayName = "using statement")]
    [DataRow("class A { async Task F(string text) { await using (text.Unknown) { } } }", DisplayName = "await using statement")]
    [DataRow("class A { void F(string text) { lock ((text.Unknown)) { } } }", DisplayName = "lock on a name in parentheses")]
    [DataRow("class A { void F(string text) { lock (text.Unknown!) { } } }", DisplayName = "lock on a name with !")]
    [DataRow("extern alias Unknown;", DisplayName = "extern alias")]
    [DataRow("static class A { extension(string text) { public int Size => 1; } } static class B { extension(string text) { public int Size => 2; } } class D { object F(string text) { return text.Size; } }", DisplayName = "ambiguous extension property")]
    public void OnlyUnknownNameAnywhereShowsTheLine(string code)
    {
        AssertLineBehind(code, true);
    }

    /// <summary>
    /// Verifies the other side: names that the compiler finds cause no line at the same places, also where the code uses them
    /// wrongly, and neither does a name that needs no declaration
    /// </summary>
    /// <param name="code">The code in front of the class of the method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("class A { object F(string text) { return text?.Trim()?.Length; } }", DisplayName = "known members after ?.")]
    [DataRow("class A { object F(string text) { return text?.Trim(\"a\", 1, 2); } }", DisplayName = "known method with wrong arguments after ?.")]
    [DataRow("class A { object F(B other) { return other?._hidden; } } class B { private int _hidden; }", DisplayName = "private member after ?.")]
    [DataRow("class A { object F() { return System.Math.Max(\"a\"); } }", DisplayName = "known type behind its namespace with wrong arguments")]
    [DataRow("class A { object F() { return System.Collections; } }", DisplayName = "namespace as a value")]
    [DataRow("class A { int F(string text) { return F(nameof(text)); } }", DisplayName = "nameof in a wrong argument")]
    [DataRow("class A { object F(dynamic item) { return item?.Unknown() + item.Unknown; } }", DisplayName = "member of a dynamic value")]
    [DataRow("class B { public void F() { } } class A : B { public override void F() { } }", DisplayName = "override of a member that is not virtual")]
    [DataRow("interface I { void F(); } class A : I { void I.F() { } }", DisplayName = "explicit implementation of a member")]
    [DataRow("class A { void F(string text) { } void F(object value) { } void G() { F(null); } }", DisplayName = "call that the compiler can choose")]
    [DataRow("record A(int X, int Y) { bool F(A other) { return other is A(X: 1, Y: 2); } }", DisplayName = "names in a positional pattern")]
    [DataRow("class A { void F(string text) { lock (text.Length) { } } }", DisplayName = "known member in lock")]
    [DataRow("class A { void F(string text) { using (text.Length) { } } }", DisplayName = "known member in using")]
    [DataRow("class A { async Task F(string text) { await using (text.Length) { } } }", DisplayName = "known member in await using")]
    public void KnownNameAtSuchAPlaceShowsNoLine(string code)
    {
        AssertLineBehind(code, false);
    }

    /// <summary>
    /// Verifies that a member of a value whose type the code itself does not give is no unknown name, because the project has the
    /// same mistake
    /// </summary>
    /// <param name="code">The code in front of the class of the method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("class A { void F() { var value = null; value.Unknown(); } }", DisplayName = "variable without a type")]
    [DataRow("class A { void F() { var value = null; value?.Unknown(); } }", DisplayName = "variable without a type and ?.")]
    [DataRow("class A { void F() { var func = value => value.Unknown; } }", DisplayName = "parameter without a type")]
    public void MemberOfAValueWithoutATypeIsNoUnknownName(string code)
    {
        AssertLineBehind(code, false);
    }

    /// <summary>
    /// Verifies the specification example: a call on a value without a type is no unknown name, and one on a value of a known type is
    /// </summary>
    /// <param name="receiver">The receiver of the call</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("value", false, DisplayName = "value without a type")]
    [DataRow("\"a\"", true, DisplayName = "known type")]
    public void SpecExampleMemberOfAValueWithoutAType(string receiver, bool isShown)
    {
        AssertLineInPlainClass($"object Read(bool strict) {{ var value = null; {receiver}.Refresh(); return value & strict; }}", 0, isShown);
    }

    /// <summary>
    /// Verifies that an operator shows the line when the only unknown name of the code stands in its operand
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("bool? M(List<int> values, bool? strict) { return values?.IsSorted() & strict; }", DisplayName = "method after ?.")]
    [DataRow("bool? M(List<int> values, bool? strict) { return values?.IsSorted<int>() & strict; }", DisplayName = "generic method after ?.")]
    [DataRow("bool? M(string text, bool? strict) { return strict & text?.Trim()?.IsBlank; }", DisplayName = "property after a second ?.")]
    [DataRow("bool? M(C other, bool? strict) { return other?.IsPaid | strict; }", DisplayName = "property after ?. on the class")]
    [DataRow("bool M(bool strict) { return System.Windows.Forms.Control.IsKeyLocked(1) & strict; }", DisplayName = "call behind a known namespace")]
    [DataRow("bool M(bool strict) { return global::System.Settings.Enabled ^ strict; }", DisplayName = "member behind global:: and a namespace")]
    [DataRow("bool M(List<int> values, bool strict) { return values.IsSorted() & strict; }", DisplayName = "method after .")]
    [DataRow("bool M(bool strict) { return Math.IsPaid & strict; }", DisplayName = "member of a known type")]
    [DataRow("bool M(bool strict) { return IsPaid & strict; }", DisplayName = "simple name")]
    [DataRow("bool M(object value, bool strict) { return (Settings)value & strict; }", DisplayName = "cast")]
    public void OnlyUnknownNameInAnOperandShowsTheLine(string member)
    {
        AssertLineInPlainClass(member, 0, true);
    }

    /// <summary>
    /// Verifies that a call by the member's own name shows the line when the only unknown name of the code stands in it or in its
    /// receiver
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("int M(int id, List<int> values) { return M(values?.Head(), values); }", DisplayName = "argument after ?.")]
    [DataRow("int M(int id) { return M(System.Settings.Next); }", DisplayName = "argument behind a known namespace")]
    [DataRow("int M(int id) { return M(global::System.Settings.Next); }", DisplayName = "argument behind global:: and a namespace")]
    [DataRow("void M(bool strict, string text) { text?.Next().M(strict, text); }", DisplayName = "receiver after ?.")]
    [DataRow("void M(bool strict, string text) { var next = text?.Next(); next.M(strict, text); }", DisplayName = "variable from a value after ?.")]
    [DataRow("void M(string text) { text?.M(text); }", DisplayName = "own name after ?.")]
    [DataRow("void M(string text) { text.M(text); }", DisplayName = "own name after .")]
    [DataRow("void M(int id) { System.Settings.M(id); }", DisplayName = "own name on a type behind a known namespace")]
    [DataRow("void M(int id) { Settings.M(id); }", DisplayName = "own name on an unknown type")]
    [DataRow("int M(int id) { return M(Next); }", DisplayName = "simple name")]
    public void OnlyUnknownNameInACallShowsTheLine(string member)
    {
        AssertLineInPlainClass(member, 0, true);
    }

    /// <summary>
    /// Verifies the specification example: a call in an explicit interface implementation does not cause the line, because no call
    /// reaches such a member itself, and the other side: an implicit implementation, and an operator in an explicit one
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("interface IOrders { int Find(int id); } class C : IOrders { private Order _order; int IOrders.Find(int id) { return _order.Find(id); } }", false, DisplayName = "explicit")]
    [DataRow("interface IOrders { int Find(int id); } class C : IOrders { private Order _order; public int Find(int id) { return _order.Find(id); } }", true, DisplayName = "implicit")]
    [DataRow("interface I { bool M(bool strict); } class C : I { private Order _order; bool I.M(bool strict) { return _order.IsPaid & strict; } }", true, DisplayName = "operator in an explicit one")]
    public void CallInAnExplicitImplementationShowsNoLine(string source, bool isShown)
    {
        AssertLineOfSource(source, 0, isShown);
    }

    /// <summary>
    /// Verifies the specification example and its further forms: two values are of the same undeclared type only where the compiler
    /// reports its name as the code writes it. A name behind <c>global::</c>, an alias, and a name in a namespace that the code
    /// declares cause the line, and a name with an undeclared namespace does not
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("class C { bool IsA(Kind kind) { return (kind & global::Kind.A) == global::Kind.A; } }", true, DisplayName = "IsA")]
    [DataRow("class C { bool M(global::Kind kind) { return (kind & global::Kind.A) == global::Kind.A; } }", true, DisplayName = "global::")]
    [DataRow("using K = Shop.Kind; class C { bool M(K kind) { return (kind & K.A) == K.A; } }", true, DisplayName = "alias")]
    [DataRow("namespace App.Sub { class Other { } } namespace App { class C { bool M(Sub.Kind kind) { return (kind & Sub.Kind.A) == Sub.Kind.A; } } }", true, DisplayName = "namespace of the code")]
    [DataRow("class C { bool M(Shop.Kind kind) { return (kind & Shop.Kind.A) == Shop.Kind.A; } }", false, DisplayName = "undeclared namespace")]
    public void UndeclaredTypeReportedWithAnotherNameShowsTheLine(string source, bool isShown)
    {
        AssertLineOfSource(source, 0, isShown);
    }

    /// <summary>
    /// Verifies the specification example, each method on its own: an operator with an operand that cannot be a <c>bool</c> does not
    /// cause the line
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool Flag(Order order) { return (order.Flags & 4) != 0; }", DisplayName = "Flag")]
    [DataRow("object Number(Order order, int mask) { return mask & order.Flags; }", DisplayName = "Number")]
    [DataRow("object Chain(Order order) { return order.Flags & 4 | order.More; }", DisplayName = "Chain")]
    [DataRow("object Day(Order order, DayOfWeek day) { return day | order.Day; }", DisplayName = "Day")]
    public void SpecExampleOperandThatCannotBeABoolShowsNoLine(string member)
    {
        AssertLineInPlainClass(member, 0, false);
    }

    /// <summary>
    /// Verifies the specification example of the other side, each method on its own: a struct, a class, a type parameter, and an unknown
    /// type can stand for a <c>bool</c>
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("object Date(Order order, DateTime date) { return date & order.Date; }", DisplayName = "Date")]
    [DataRow("object Based(C other, bool strict) { return other & strict; }", DisplayName = "Based")]
    [DataRow("object Generic<T>(T own, Order order) { return own & order.IsPaid; }", DisplayName = "Generic")]
    [DataRow("object Unknown(Order order) { return order.Flags & order.Mask; }", DisplayName = "Unknown")]
    public void SpecExampleOperandThatMayBeABoolShowsTheLine(string member)
    {
        AssertLine(member, 0, true);
    }

    /// <summary>
    /// Verifies the further operands that cannot be a <c>bool</c>, next to an unknown one: every kind of built-in type, an enum the code
    /// declares, the nullable forms, and <c>~</c> and an operator on such an operand
    /// </summary>
    /// <param name="operand">The operand</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("number")]
    [DataRow("small")]
    [DataRow("real")]
    [DataRow("size")]
    [DataRow("letter")]
    [DataRow("text")]
    [DataRow("item")]
    [DataRow("late")]
    [DataRow("maybe")]
    [DataRow("mode")]
    [DataRow("maybeDay")]
    [DataRow("~number")]
    [DataRow("~(order.Flags & 4)")]
    [DataRow("(4 | order.Flags)")]
    [DataRow("(order.Flags ^ order.Mask & 4)")]
    public void OperandOfABuiltInTypeOrAKnownEnumShowsNoLine(string operand)
    {
        AssertLineInPlainClass(BuildMember(operand, "order.More"), 0, false);
        AssertLineInPlainClass(BuildMember("order.More", operand), 0, false);

        static string BuildMember(string left, string right)
        {
            return $"enum Mode {{ A }} object M(Order order, long number, byte small, decimal real, nint size, char letter, string text, object item, dynamic late, int? maybe, Mode mode, DayOfWeek? maybeDay) {{ return {left} & {right}; }}";
        }
    }

    /// <summary>
    /// Verifies the boundary of these operands: the nullable form of a struct or a type parameter, an array, an interface, and
    /// <c>bool?</c> show the line next to an unknown operand
    /// </summary>
    /// <param name="operand">The operand</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("date")]
    [DataRow("own")]
    [DataRow("array")]
    [DataRow("item")]
    [DataRow("maybe")]
    [DataRow("~date")]
    public void OperandOfAnotherKnownTypeShowsTheLine(string operand)
    {
        AssertLineInPlainClass($"object M<T>(Order order, DateTime? date, T? own, int[] array, IDisposable item, bool? maybe) where T : struct {{ return {operand} & order.More; }}",
                               0,
                               true);
    }

    /// <summary>
    /// Verifies both sides of the recursion that counts already: only a resolved call of the member itself excepts its other calls,
    /// in any order, and it excepts no operator
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("int M(int id) { return _order.M(id) + M(id - 1); }", 1, false, DisplayName = "resolved call behind")]
    [DataRow("int M(int id) { return M(id - 1) + _order.M(id) + _order.M(id, 1); }", 1, false, DisplayName = "two other calls")]
    [DataRow("int Next(int id) { return _order.Next(id) + _order.Next(id + 1); }", 0, true, DisplayName = "Next")]
    [DataRow("int M(string id) { return 0; } int M(int id) { return M(\"a\") + _order.M(id); }", 0, true, DisplayName = "resolved call of an overload")]
    [DataRow("int M(int id) { int Local() { return M(id); } return _order.M(id); }", 0, true, DisplayName = "resolved call in a local function")]
    [DataRow("bool M(bool strict) { return M(strict) && (strict & _order.IsPaid); }", 2, true, DisplayName = "operator next to the recursion")]
    public void RecursionThatCountsAlreadyShowsNoLine(string members, int total, bool isShown)
    {
        AssertLineInPlainClass($"private Order _order; {members}", total, isShown);
    }

    /// <summary>
    /// Verifies the specification example of a call on <c>base</c> and its further forms: the line is not shown, also when an argument has an
    /// unknown type or the call is generic
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("protected override void OnLoad(EventArgs e) { base.OnLoad(e); }", DisplayName = "OnLoad")]
    [DataRow("protected override void OnLoad(Order order) { base.OnLoad(order.Next); }", DisplayName = "argument of an unknown type")]
    [DataRow("void M<T>(T value) { base.M<T>(value); }", DisplayName = "generic call")]
    [DataRow("int M(int id) { return base.M(id) + base.M(id + 1); }", DisplayName = "two calls")]
    public void CallOnBaseShowsNoLine(string member)
    {
        AssertLineOfSource($"class C : Window {{ {member} }}", 0, false);
    }

    /// <summary>
    /// Verifies the specification example of the other side, each method on its own, and its further forms: a call on a value that comes from
    /// <c>base</c>, a call next to one on <c>base</c>, and an operator on a member of <c>base</c> cause the line
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("void Load(int id) { _order.Load(id); }", DisplayName = "Load")]
    [DataRow("void Open(int id) { base.Child.Open(id); }", DisplayName = "Open")]
    [DataRow("void Show(Order order) { base.Show(order); Show(order.Next); }", DisplayName = "Show")]
    [DataRow("void M(int id) { base[0].M(id); }", DisplayName = "element of base")]
    [DataRow("void M(int id) { base.M(id).M(id); }", DisplayName = "result of a call on base")]
    [DataRow("bool M(bool strict) { return base.IsPaid & strict; }", DisplayName = "operator on a member of base")]
    [DataRow("bool M(bool strict) { return base.M(strict) & strict; }", DisplayName = "operator on a call on base")]
    public void CallThatIsNotOnBaseShowsTheLine(string member)
    {
        AssertLineOfSource($"class C : Window {{ private Order _order; {member} }}", 0, true);
    }

    /// <summary>
    /// Verifies the specification example: a call that is resolved to another overload because a declaration is missing gives its operator
    /// an operand that cannot be a <c>bool</c>
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-024")]
    public void SpecExampleResolvedCallIsTakenAsReported()
    {
        AssertLineInPlainClass("T Id<T>(T value) { return value; } int Pick(object value) { return 1; } bool Pick(bool value) { return value; } object Chosen(Order order, bool strict) { return Pick(Id(order.IsPaid)) & strict; }",
                               0,
                               false);
    }

    /// <summary>
    /// Verifies the further shapes of an unresolved operator or call: the other operators, <c>bool?</c>, unknown types on both
    /// sides, an operator between others, the receivers and arguments of a call, a local function, and an initializer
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
    [DataRow("void M(Order order) { M(order.Next, 1); }", 0, DisplayName = "too many arguments")]
    [DataRow("void M(Order order) { this.M(order.Next); }", 0, DisplayName = "this")]
    [DataRow("void M(int id) { _order?.M(id); }", 0, DisplayName = "?.")]
    [DataRow("void M<T>(Order order) { M<int>(order.Next); }", 0, DisplayName = "written type argument")]
    [DataRow("void M() { void Visit(Order order) { Visit(order.Next); } }", 0, DisplayName = "local function")]
    [DataRow("private bool _paid = Order.IsPaid & true;", 0, DisplayName = "initializer")]
    public void UnresolvedOperatorOrCallShowsTheLine(string member, int total)
    {
        AssertLine(member, total, true);
    }

    /// <summary>
    /// Verifies the further shapes that hold no unresolved operator or call: a compound assignment, a call by another name, a
    /// recursion the compiler resolves, and <c>dynamic</c>, and two members of one undeclared type
    /// </summary>
    /// <param name="member">The member</param>
    /// <param name="total">The total of the member</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order, bool a) { a &= order.IsPaid; return a; }", 0, DisplayName = "compound assignment")]
    [DataRow("bool M(Order order, bool a) { return a && order.IsPaid; }", 1, DisplayName = "&&")]
    [DataRow("int M(Order order) { return order.Find(1); }", 0, DisplayName = "another name")]
    [DataRow("void M(Order order) { M(order); }", 1, DisplayName = "argument of the parameter's type")]
    [DataRow("bool M(dynamic item, bool a) { return item & a; }", 0, DisplayName = "dynamic")]
    [DataRow("int M(Order order) { return order == null ? 1 : 0; }", 1, DisplayName = "condition")]
    [DataRow("private bool _paid = Order.IsPaid & Order.IsOpen;", 0, DisplayName = "two members of one type")]
    public void CodeWithoutAnUnresolvedOperatorOrCallShowsNoLine(string member, int total)
    {
        AssertLine(member, total, false);
    }

    /// <summary>
    /// Verifies the specification examples, each method on its own: an operator on two values of the same undeclared type, or one
    /// whose result is compared with a number, does not cause the line
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool Number(Kind kind) { return (kind & Kind.A) != 0; }", DisplayName = "Number")]
    [DataRow("bool Same(Kind kind) { return (kind & Kind.A) == Kind.A; }", DisplayName = "Same")]
    [DataRow("Kind Members() { return Kind.A | Kind.B | Kind.C; }", DisplayName = "Members")]
    [DataRow("Kind Variables(Kind first, Kind second) { return first ^ second; }", DisplayName = "Variables")]
    [DataRow("Kind Without(Kind kind) { return kind & ~(Kind.A | Kind.B); }", DisplayName = "Without")]
    [DataRow("bool Unknown(Order order) { return ((order.Flags | order.More) & order.Mask) != 0; }", DisplayName = "Unknown")]
    [DataRow("bool Pattern(Kind kind) { return (kind & Kind.A) is 0; }", DisplayName = "Pattern")]
    [DataRow("public Kind Kind { get; set; } bool IsA() { return (Kind & Kind.A) == Kind.A; }", DisplayName = "IsA")]
    [DataRow("bool Settled() { return Settings.Enabled & Settings.Visible; }", DisplayName = "Settled")]
    public void SpecExampleEnumFlagsShowNoLine(string members)
    {
        AssertLineInPlainClass(members, 0, false);
    }

    /// <summary>
    /// Verifies the specification examples of the other side, each method on its own: every other operator with an unknown name
    /// causes the line
    /// </summary>
    /// <param name="member">The method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool Setting(bool strict) { return strict & Settings.Enabled; }", DisplayName = "Setting")]
    [DataRow("bool Members(Order order) { return order.IsPaid & order.IsOpen; }", DisplayName = "Members")]
    [DataRow("bool Mixed(Order order) { return (order.Kind & Kind.A) == Kind.A; }", DisplayName = "Mixed")]
    [DataRow("bool Checked(Kind kind, bool strict) { return (kind & Kind.A) != 0 & strict; }", DisplayName = "Checked")]
    [DataRow("bool Nested(bool strict) { return strict & (Settings.Enabled | Settings.Visible); }", DisplayName = "Nested")]
    [DataRow("bool Argument(Order order, bool strict) { return (order.Get(strict & order.IsPaid) & order.Mask) != 0; }", DisplayName = "Argument")]
    public void SpecExampleOperatorThatIsNoFlagTestShowsTheLine(string member)
    {
        AssertLineInPlainClass(member, 0, true);
    }

    /// <summary>
    /// Verifies the further forms of a value of an undeclared type: <c>~</c> on a member, <c>T?</c>, a cast, a call of a method
    /// that returns it, a local variable, a type nested in another one, and a property with the name of its type
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("Kind M(Kind kind) { return kind & ~Kind.A; }", DisplayName = "~ on a member")]
    [DataRow("Kind M(Kind kind) { return ~kind & Kind.A; }", DisplayName = "~ on a variable")]
    [DataRow("Kind? M(Kind? first, Kind? second) { return first & second; }", DisplayName = "both T?")]
    [DataRow("Kind? M(Kind? first, Kind second) { return first | second; }", DisplayName = "T? and T")]
    [DataRow("Kind M(int value) { return (Kind)value & Kind.A; }", DisplayName = "cast")]
    [DataRow("Kind Get() { return Kind.A; } Kind M() { return Get() & Kind.A; }", DisplayName = "declared method")]
    [DataRow("private Kind _kind; bool M() { Kind kind = _kind; return (kind & this._kind) == kind; }", DisplayName = "local variable and field")]
    [DataRow("bool M() { return Settings.Current.A & Settings.Current.B; }", DisplayName = "longer name")]
    [DataRow("public Order Order { get; set; } bool M() { return Order.IsPaid & Order.IsOpen; }", DisplayName = "property with the name of its type")]
    public void ValuesOfOneUndeclaredTypeShowNoLine(string members)
    {
        AssertLineInPlainClass(members, 0, false);
    }

    /// <summary>
    /// Verifies the boundary of the first case: operands of two undeclared types, of a type whose name the code writes in two
    /// ways, or of one operand whose type nothing names cause the line, also next to values of one type
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Kind kind, Mode mode) { return kind & mode; }", DisplayName = "variables of two types")]
    [DataRow("bool M() { return Kind.A & Mode.A; }", DisplayName = "members of two types")]
    [DataRow("bool M(Model.Kind kind) { return (kind & Kind.A) == Kind.A; }", DisplayName = "one type written in two ways")]
    [DataRow("bool M(Order order) { var kind = order.Kind; return (kind & Kind.A) == Kind.A; }", DisplayName = "one variable without a written type")]
    [DataRow("bool M(Order order) { return Kind.A | Kind.B | order.Kind; }", DisplayName = "unknown type behind two values")]
    [DataRow("bool M(bool strict) { return strict & Settings.Enabled & Settings.Visible; }", DisplayName = "bool in front of two values")]
    [DataRow("bool M(Order order) { return ~order.Kind & Kind.A; }", DisplayName = "~ on an unknown type")]
    [DataRow("public Order Kind { get; set; } bool M(Kind kind) { return (kind & Kind.A) == Kind.A; }", DisplayName = "property with the name of another type")]
    public void ValuesThatAreNotOfOneUndeclaredTypeShowTheLine(string members)
    {
        AssertLineInPlainClass(members, 0, true);
    }

    /// <summary>
    /// Verifies that <c>var</c> is no name of an undeclared type: two variables whose type the compiler cannot infer from an
    /// unknown value cause the line, whatever declares them
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order) { var (a, b) = order.State; return a & b; }", 0, DisplayName = "var (a, b)")]
    [DataRow("bool M(Order order) { order.TryGet(\"a\", out var a); order.TryGet(\"b\", out var b); return a & b; }", 0, DisplayName = "out var")]
    [DataRow("bool M(Order order) { foreach (var a in order.Rows) { foreach (var b in order.Rows) { return a & b; } } return false; }", 3, DisplayName = "two foreach")]
    [DataRow("object M(Order order) { var (a, b) = order.State; return ~a & ~b; }", 0, DisplayName = "~ on both variables")]
    [DataRow("bool M(Order order) { var a = order.IsPaid; var b = order.IsOpen; return a & b; }", 0, DisplayName = "var")]
    [DataRow("object M(Order order) { return order.Rows.Where(row => row & row); }", 0, DisplayName = "lambda parameter")]
    public void VariablesWhoseTypeCannotBeInferredShowTheLine(string member, int total)
    {
        AssertLineInPlainClass(member, total, true);
    }

    /// <summary>
    /// Verifies the other side of a variable declared with <c>var</c>: no line where the compiler infers an undeclared type the
    /// code names, where the declaration writes that type, or where the result is compared with a number
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("Kind M(Kind first, Kind second) { var a = first; var b = second; return a & b; }", 0, DisplayName = "var")]
    [DataRow("Kind M((Kind, Kind) state) { var (a, b) = state; return a & b; }", 0, DisplayName = "var (a, b)")]
    [DataRow("Kind M(List<Kind> kinds) { foreach (var kind in kinds) { return kind & Kind.A; } return Kind.B; }", 1, DisplayName = "foreach")]
    [DataRow("Kind M(Dictionary<int, Kind> kinds) { kinds.TryGetValue(1, out var a); kinds.TryGetValue(2, out var b); return a & b; }", 0, DisplayName = "out var")]
    [DataRow("Kind M(Order order) { order.TryGet(\"a\", out Kind a); order.TryGet(\"b\", out Kind b); return a & b; }", 0, DisplayName = "out with a written type")]
    [DataRow("bool M(Order order) { var (a, b) = order.State; return (a & b) != 0; }", 0, DisplayName = "compared with a number")]
    public void VariablesOfANamedTypeOrComparedWithANumberShowNoLine(string member, int total)
    {
        AssertLineInPlainClass(member, total, false);
    }

    /// <summary>
    /// Verifies that a call of a generic method whose type argument the compiler cannot infer from an unknown value has an
    /// unknown type: as an operand it causes the line, on one side and on both
    /// </summary>
    /// <param name="member">The method that calls the generic one</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order, bool strict) { return Id(order.IsPaid) & strict; }", 0, DisplayName = "& on the left")]
    [DataRow("bool M(Order order) { return Id(order.IsPaid) & Id(order.IsOpen); }", 0, DisplayName = "both operands")]
    public void GenericCallWithoutAnInferredTypeAsAnOperandShowsTheLine(string member, int total)
    {
        AssertLineInPlainClass(GenericMethod + member, total, true);
    }

    /// <summary>
    /// Verifies the ways a value gets a type that is built from a type argument the compiler cannot infer: <c>T?</c>
    /// and a member of a generic type of .NET
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("static T? Get<T>(T value) where T : struct { return value; } bool? M(Order order, bool strict) { return Get(order.IsPaid) & strict; }", 0, DisplayName = "T?")]
    [DataRow("bool M(Order order, bool strict) { return Task.FromResult(order.IsPaid).Result & strict; }", 0, DisplayName = "Task.FromResult")]
    public void ValueOfATypeBuiltFromATypeArgumentThatIsNotInferredShowsTheLine(string members, int total)
    {
        AssertLineInPlainClass(members, total, true);
    }

    /// <summary>
    /// Verifies the generic calls whose type argument the code writes, and one that returns no type parameter: the type the
    /// compiler reports for the call decides whether an exception holds
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow(GenericMethod + "bool M(Order order, bool strict) { return Id<bool>(order.IsPaid) & strict; }", 0, true, DisplayName = "written bool")]
    [DataRow(GenericMethod + "object M(Order order) { return Id<int>(order.Flags) & order.Mask; }", 0, false, DisplayName = "written int")]
    [DataRow("static int Count<T>(T value) { return 1; } object M(Order order) { return Count(order.Rows) & order.Mask; }", 0, false, DisplayName = "returns int")]
    [DataRow(GenericMethod + "Kind M(Order order) { return Id<Kind>(order.First) & Id<Kind>(order.Second); }", 0, false, DisplayName = "written undeclared type")]
    public void GenericCallWithAKnownTypeArgumentFollowsThatType(string members, int total, bool isShown)
    {
        AssertLineInPlainClass(members, total, isShown);
    }

    /// <summary>
    /// Verifies the two cases of enum flags for the types the compiler uses when it cannot infer one: such an operand is no
    /// value of an undeclared type, and no number to compare with, but a comparison with a number needs no type of the operands
    /// </summary>
    /// <param name="expression">The returned expression</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("Id(order.Kind) & Kind.A", true, DisplayName = "generic call and a named type")]
    [DataRow("Id(kind) & Id(Kind.A)", true, DisplayName = "two generic calls with values of one type")]
    [DataRow("a & Kind.A", true, DisplayName = "out var and a named type")]
    [DataRow("(order.Flags & order.Mask) == Id(order.Mask)", true, DisplayName = "compared with a generic call")]
    [DataRow("(order.Flags & order.Mask) == a", true, DisplayName = "compared with an out var")]
    [DataRow("(Id(order.Flags) & Id(order.Mask)) != 0", false, DisplayName = "generic calls compared with a number")]
    [DataRow("Id(order.Flags) & 4", false, DisplayName = "generic call and a number")]
    public void OperandWithoutAnInferredTypeFollowsTheTwoCasesOfFlags(string expression, bool isShown)
    {
        AssertLineInPlainClass($"{GenericMethod}object M(Order order, Kind kind) {{ order.TryGet(\"a\", out var a); return {expression}; }}",
                               0,
                               isShown);
    }

    /// <summary>
    /// Verifies a call by the member's own name that does not bind because the compiler cannot infer the type of an argument or
    /// of the receiver
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow(GenericMethod + "void M(int id, Order order) { M(Id(order.Id), order); }", DisplayName = "generic call as the argument")]
    [DataRow("void M(Order order) { order.TryGet(\"a\", out var a); a.M(order); }", DisplayName = "out var as the receiver")]
    public void RecursionWithoutAnInferredTypeShowsTheLine(string members)
    {
        AssertLineInPlainClass(members, 0, true);
    }

    /// <summary>
    /// Verifies a generic method that calls itself: whether the argument is unknown or has the type parameter, and however the result
    /// reaches the operator, the operator is not resolved and causes the line, although the recursion counts already
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M(order.IsPaid, order, a) & a; return own; }", 1, DisplayName = "unknown value")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M(own, order, a) & a; return own; }", 1, DisplayName = "value of the type parameter")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M<T>(order.Own, order, a) & a; return own; }", 1, DisplayName = "written type argument")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M(default, order, a) & a; return own; }", 1, DisplayName = "argument without a type")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M(M(order.IsPaid, order, a), order, a) & a; return own; }", 1, DisplayName = "call inside a call")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = (a ? own : M(order.IsPaid, order, a)) & a; return own; }", 2, DisplayName = "?:")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); bool b = M(order.IsPaid, order, a) is var c && c & a; return own; }", 2, DisplayName = "is var")]
    [DataRow("T[] M<T>(T own, Order order, bool a) { M(own, order, a); var q = from b in M(order.IsPaid, order, a) select b & a; return null; }", 1, DisplayName = "query variable")]
    [DataRow("T[] M<T>(T own, Order order, bool a) { M(own, order, a); var q = M(order.IsPaid, order, a).Select(b => b & a); return null; }", 1, DisplayName = "lambda parameter")]
    [DataRow("(T, T) M<T>(T own, Order order, bool a) { M(own, order, a); var (b, d) = M(order.IsPaid, order, a); object c = b & a; return default; }", 1, DisplayName = "deconstruction")]
    public void ResultOfARecursiveGenericCallAsAnOperandShowsTheLine(string members, int total)
    {
        AssertLineInPlainClass(members, total, true);
    }

    /// <summary>
    /// Verifies the same for the two forms of an extension member that calls itself on a value
    /// </summary>
    /// <param name="source">The code</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("static class E { static T M<T>(this string key, T own, Order order, bool a) { key.M(own, order, a); object b = key.M(order.IsPaid, order, a) & a; return own; } }", DisplayName = "extension method")]
    [DataRow("static class E { extension<T>(T own) { T M(Order order, bool a) { own.M(order, a); object b = order.IsPaid.M(order, a) & a; return own; } } }", DisplayName = "extension block")]
    public void RecursiveGenericExtensionMemberAsAnOperandShowsTheLine(string source)
    {
        AssertLineOfSource(source, 1, true);
    }

    /// <summary>
    /// Verifies the operands that no unknown name in the expression itself gives away: the unknown type is the base type of a declared one,
    /// or the written type of an indexer, a delegate, or an operator
    /// </summary>
    /// <param name="expression">The left operand of the <c>&amp;</c></param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("flags")]
    [DataRow("flags[0]")]
    [DataRow("new Flags()[0]")]
    [DataRow("!flags")]
    [DataRow("(flags < flags)")]
    [DataRow("await flags")]
    [DataRow("Id(flags[0])")]
    [DataRow("this[0]")]
    [DataRow("box[0]")]
    [DataRow("list[0]")]
    [DataRow("get()")]
    [DataRow("(box + box)")]
    [DataRow("!box")]
    [DataRow("await box.Run()")]
    public void OperandOfAKnownTypeWithAnUnknownPartShowsTheLine(string expression)
    {
        AssertLineOfSource($"class Flags : Entity {{ }} class List : List<Order> {{ }} delegate Order Get(); class Box {{ public Order this[int index] => null; public static Order operator +(Box left, Box right) => null; public static Order operator !(Box box) => null; public Task<Order> Run() => null; }} class C : Entity {{ {GenericMethod}async Task<object> M(Flags flags, Box box, List list, Get get, bool strict) {{ return {expression} & strict; }} }}",
                           0,
                           true);
    }

    /// <summary>
    /// Verifies a variable without a written type whose value comes from a type with an unknown base type or constraint, as an operand, an
    /// argument, and a receiver
    /// </summary>
    /// <param name="members">The members of the class, whose base type is unknown; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("object M(bool s) { foreach (var a in this) { return a & s; } return null; }", 1, DisplayName = "foreach, operand")]
    [DataRow("object M(C c) { foreach (var a in c) { M(a); } return null; }", 1, DisplayName = "foreach, argument")]
    [DataRow("object M(bool s) { foreach (var a in this) { a.M(s); } return null; }", 1, DisplayName = "foreach, receiver")]
    [DataRow("object M(bool s) { var a = base[0]; return a & s; }", 0, DisplayName = "element, operand")]
    [DataRow("object M(int id, C c) { var a = c[0]; return M(a, c); }", 0, DisplayName = "element, argument")]
    [DataRow("object M(C c, bool s) { var a = new { V = c[0] }; return a.V & s; }", 0, DisplayName = "member of an anonymous type")]
    [DataRow("object M<T>(T t, bool s) where T : Entity { var a = t[0]; return a & s; }", 0, DisplayName = "element of a type parameter")]
    [DataRow("object M<T>(T t, bool s) where T : Entity { return t & s; }", 0, DisplayName = "type parameter")]
    [DataRow("object M(int id, C c) { return M(c[0], c); }", 0, DisplayName = "element without a variable, argument")]
    [DataRow("object M<T>(T t) where T : Entity { return t.M(t); }", 0, DisplayName = "type parameter, receiver")]
    public void VariableFromAKnownTypeWithAnUnknownBaseTypeShowsTheLine(string members, int total)
    {
        AssertLineOfSource($"class C : Entity {{ {members} }}", total, true);
    }

    /// <summary>
    /// Verifies the other side: such a value compared with a number or combined with one, and a call with a mistake whose return type is
    /// a number, cause no line
    /// </summary>
    /// <param name="members">The members of the class, whose base type is unknown; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(C c) { return (c[0] & this[1]) != 0; }", 0, DisplayName = "compared with a number")]
    [DataRow("object M(C c) { var a = c[0]; return a & 4; }", 0, DisplayName = "number as the other operand")]
    [DataRow("int Get(int value) { return value; } object M(bool strict) { return Get(\"x\") & strict; }", 0, DisplayName = "call with a wrong argument that returns a number")]
    public void ExceptedOperatorOnSuchAValueShowsNoLine(string members, int total)
    {
        AssertLineOfSource($"class C : Entity {{ {members} }}", total, false);
    }

    /// <summary>
    /// Verifies the call of a method whose return type is written: it is a value of that type, so an undeclared one follows the
    /// same cases as a variable declared with it
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("Order Load() { return null; } object M(bool strict) { return Load() & strict; }", 0, true, DisplayName = "undeclared type and a bool")]
    [DataRow("Order Load() { return null; } object M() { return Load() & Kind.A; }", 0, true, DisplayName = "two undeclared types")]
    [DataRow("Order Load() { return null; } object M() { return Load() & Load(); }", 0, false, DisplayName = "two calls with one undeclared type")]
    [DataRow("Order Load() { return null; } object M(Order order) { return Load() & order; }", 0, false, DisplayName = "undeclared type and a variable of it")]
    public void CallOfAMethodFollowsItsReturnType(string members, int total, bool isShown)
    {
        AssertLineInPlainClass(members, total, isShown);
    }

    /// <summary>
    /// Verifies every way to compare with a number: a <c>&amp;</c> of two unknown types does not cause the line
    /// </summary>
    /// <param name="comparison">The comparison; <c>#</c> stands for the operator in its parentheses</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("# == 0")]
    [DataRow("# != 0")]
    [DataRow("# < 1")]
    [DataRow("# <= 1")]
    [DataRow("# > 0")]
    [DataRow("# >= 1")]
    [DataRow("# is 0")]
    [DataRow("# is not 0")]
    [DataRow("0 != #", DisplayName = "number in front")]
    [DataRow("(#) != 0", DisplayName = "two pairs of parentheses")]
    [DataRow("# != 0x4u", DisplayName = "unsigned number")]
    [DataRow("# == mask", DisplayName = "variable")]
    public void ComparisonWithANumberShowsNoLine(string comparison)
    {
        AssertLineInPlainClass($"bool M(Order order, int mask) {{ return {comparison.Replace("#", "(order.Flags & order.Mask)", StringComparison.Ordinal)}; }}",
                               0,
                               false);
    }

    /// <summary>
    /// Verifies the boundary of the second case: a comparison with anything but a number does not make an operator a test of
    /// flags
    /// </summary>
    /// <param name="comparison">The comparison; <c>#</c> stands for the operator in its parentheses</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("# == true", DisplayName = "== true")]
    [DataRow("# is true", DisplayName = "is true")]
    [DataRow("# != strict", DisplayName = "bool variable")]
    [DataRow("# == order.Mask", DisplayName = "unknown type")]
    public void ComparisonWithAnythingElseShowsTheLine(string comparison)
    {
        AssertLineInPlainClass($"bool M(Order order, bool strict) {{ return {comparison.Replace("#", "(order.Flags & order.Mask)", StringComparison.Ordinal)}; }}",
                               0,
                               true);
    }

    /// <summary>
    /// Verifies that a comparison with a number does not excuse an operator whose own result is not compared: one inside a call,
    /// an index, or a lambda within an operand causes the line, also behind <c>~</c> and parentheses
    /// </summary>
    /// <param name="expression">The returned expression</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("(order.Mask & order.Get(a & order.IsPaid)) != 0", DisplayName = "call in the right operand")]
    [DataRow("(~(order.Get(a & order.IsPaid)) & order.Mask) != 0", DisplayName = "call behind ~ and parentheses")]
    [DataRow("((order.Get(a & order.IsPaid) | order.More) & order.Mask) != 0", DisplayName = "call in a nested operator")]
    [DataRow("(order.Masks[a & order.IsPaid] & order.Mask) != 0", DisplayName = "index")]
    [DataRow("(order.Get(() => a & order.IsPaid) & order.Mask) != 0", DisplayName = "lambda")]
    [DataRow("(order.Get(() => { return a & order.IsPaid; }) & order.Mask) != 0", DisplayName = "lambda with a block")]
    [DataRow("order.Get(a & order.IsPaid) != 0", DisplayName = "call that is compared itself")]
    public void OperatorInsideAnOperandOfAComparedOperatorShowsTheLine(string expression)
    {
        AssertLineInPlainClass($"bool M(Order order, bool a) {{ return {expression}; }}", 0, true);
    }

    /// <summary>
    /// Verifies the other side: an operator that is itself an operand, through parentheses and <c>~</c>, belongs to the
    /// comparison, and a call or a lambda within an operand causes no line when no operator in it does
    /// </summary>
    /// <param name="expression">The returned expression</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("(~((order.Flags | order.More)) & order.Mask) != 0", DisplayName = "operand behind ~ and parentheses")]
    [DataRow("(order.Mask & (order.Flags ^ (order.More | order.Other))) != 0", DisplayName = "operand of an operand")]
    [DataRow("(order.Get(a) & order.Mask) != 0", DisplayName = "call without an operator")]
    [DataRow("(order.Get(Kind.A | Kind.B) & order.Mask) != 0", DisplayName = "call with two values of one type")]
    [DataRow("(order.Get((order.Flags & order.More) != 0) & order.Mask) != 0", DisplayName = "call with its own comparison")]
    [DataRow("(order.Get(() => (order.Flags & order.More) != 0) & order.Mask) != 0", DisplayName = "lambda with its own comparison")]
    public void OperandOfAComparedOperatorShowsNoLine(string expression)
    {
        AssertLineInPlainClass($"bool M(Order order, bool a) {{ return {expression}; }}", 0, false);
    }

    /// <summary>
    /// Verifies that a test of flags leaves the count of the code around it alone, and that it does not hide another unknown name
    /// that can change the total
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("int M(Kind kind) { return (kind & Kind.A) != 0 ? 1 : 0; }", 1, false, DisplayName = "condition")]
    [DataRow("bool M(Kind kind, bool strict) { return (kind & Kind.A) != 0 && strict; }", 1, false, DisplayName = "&&")]
    [DataRow("bool M(Kind kind, Order order) { return (kind & Kind.A) != 0 && M(kind, order.Next); }", 1, true, DisplayName = "recursion")]
    [DataRow("bool M(Kind kind, Order order, bool a) { return (kind & Kind.A) != 0 && (a & order.IsPaid); }", 1, true, DisplayName = "another operator")]
    [DataRow("bool M(Order order, bool a) { if ((order.Flags & order.Mask) != 0) { return a | order.IsPaid; } return a; }", 1, true, DisplayName = "another statement")]
    public void FlagTestLeavesTheCodeAroundItAlone(string member, int total, bool isShown)
    {
        AssertLineInPlainClass(member, total, isShown);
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
        AssertLineOfSource($"class C : Entity {{ private Order _order; {member} }}", total, isShown);
    }

    /// <summary>
    /// Shows members in a class without a base class, so every name but those of the members is the name of a type, and asserts
    /// the total and the line
    /// </summary>
    /// <param name="members">The members</param>
    /// <param name="total">The total of the last scored member</param>
    /// <param name="isShown">Whether the line is shown</param>
    private static void AssertLineInPlainClass(string members, int total, bool isShown)
    {
        AssertLineOfSource($"class C {{ {members} }}", total, isShown);
    }

    /// <summary>
    /// Shows a code in front of a class with an unresolved operator, and in front of one with an unresolved call by the member's own
    /// name, and asserts the total 0 and the line for each. Neither class uses an unknown name
    /// </summary>
    /// <param name="code">The code in front of the class</param>
    /// <param name="isShown">Whether the line is shown</param>
    private static void AssertLineBehind(string code, bool isShown)
    {
        AssertLineOfSource($"{code} class C {{ object M(DateTime date, bool strict) {{ return date & strict; }} }}", 0, isShown);
        AssertLineOfSource($"{code} class C {{ int Text(int value) {{ return Text(\"a\"); }} }}", 0, isShown);
    }

    /// <summary>
    /// Shows a source and asserts the total of its last scored member and the line
    /// </summary>
    /// <param name="source">The source</param>
    /// <param name="total">The total</param>
    /// <param name="isShown">Whether the line is shown</param>
    private static void AssertLineOfSource(string source, int total, bool isShown)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreEqual(total, page.GetTotals()[^1].Total, string.Join(Environment.NewLine, page.GetNoteTexts()));
            Assert.AreEqual(isShown ? ComplexityPage.UnknownTypesLine : string.Empty, page.Line);
        }
    }

    #endregion // Methods
}