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
    #region Constants

    /// <summary>
    /// A generic method that returns its argument, for the methods that call it
    /// </summary>
    private const string GenericMethod = "static T Id<T>(T value) { return value; } ";

    #endregion // Constants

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
    [DataRow("private bool _paid = Order.IsPaid & true;", 0, DisplayName = "initializer")]
    public void UnknownNameThatCanChangeATotalShowsTheLine(string member, int total)
    {
        AssertLine(member, total, true);
    }

    /// <summary>
    /// Verifies the further shapes in which an unknown name cannot change a total: an operand that is never a <c>bool</c>, a
    /// compound assignment, a call by another name or with too many arguments, a recursion that counts already,
    /// <c>dynamic</c>, which is no unknown name, and two members of one undeclared type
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
    [DataRow("private bool _paid = Order.IsPaid & Order.IsOpen;", 0, DisplayName = "two members of one type")]
    public void UnknownNameThatChangesNoTotalShowsNoLine(string member, int total)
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
    [DataRow("bool M(Order order) { (var a, var b) = order.State; return a & b; }", 0, DisplayName = "(var a, var b)")]
    [DataRow("bool M(Order order) { foreach (var (a, b) in new[] { order.State }) { return a & b; } return false; }", 1, DisplayName = "foreach with var (a, b)")]
    [DataRow("bool M(Order order) { order.TryGet(\"a\", out var a); order.TryGet(\"b\", out var b); return a & b; }", 0, DisplayName = "out var")]
    [DataRow("bool M(Order order) { return order.TryGet(\"a\", out var a) && order.TryGet(\"b\", out var b) && a | b; }", 1, DisplayName = "out var in one condition")]
    [DataRow("bool M(Order order) { foreach (var a in order.Rows) { foreach (var b in order.Rows) { return a & b; } } return false; }", 3, DisplayName = "two foreach")]
    [DataRow("bool M(Order order) { foreach (var a in order.Rows) { foreach (var b in order.Rows) { if ((a ^ b) == true) { return true; } } } return false; }", 6, DisplayName = "two foreach, compared with true")]
    [DataRow("bool M(Order order) { foreach (var a in order.Rows) { return a & a; } return false; }", 1, DisplayName = "one foreach, one variable")]
    [DataRow("object M(Order order) { var (a, b) = order.State; return ~a & ~b; }", 0, DisplayName = "~ on both variables")]
    public void VariablesWhoseTypeCannotBeInferredShowTheLine(string member, int total)
    {
        AssertLineInPlainClass(member, total, true);
    }

    /// <summary>
    /// Verifies the other ways to declare a variable without writing its type: two operands of an unknown value cause the line,
    /// and so does one next to a <c>bool</c>
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order) { var a = order.IsPaid; var b = order.IsOpen; return a & b; }", 0, DisplayName = "var")]
    [DataRow("bool M(Order order) { var a = order.IsNew ? order.IsPaid : order.IsOpen; return a & a; }", 1, DisplayName = "?:")]
    [DataRow("bool M(Order order) { var a = order.Kind switch { 1 => order.IsPaid, _ => order.IsOpen }; return a & a; }", 1, DisplayName = "switch expression")]
    [DataRow("bool M(Order order) { ref var a = ref order.IsPaid; return a & a; }", 0, DisplayName = "ref var")]
    [DataRow("bool M(Order order) { var a = () => order.IsPaid; return a() & a(); }", 0, DisplayName = "lambda")]
    [DataRow("bool M(Order order) { var a = order.Get; return a() & a(); }", 0, DisplayName = "method group")]
    [DataRow("bool M(Order order) { return order.IsPaid is var a && a & a; }", 1, DisplayName = "is var")]
    [DataRow("bool M(Order order) { return order.State is var (a, b) && a & b; }", 1, DisplayName = "is var (a, b)")]
    [DataRow("object M(Order order) { return from row in order.Rows where row & row select row; }", 0, DisplayName = "query variable")]
    [DataRow("object M(Order order) { return order.Rows.Where(row => row & row); }", 0, DisplayName = "lambda parameter")]
    [DataRow("bool M(Order order) { var a = new { order.IsPaid, order.IsOpen }; return a.IsPaid & a.IsOpen; }", 0, DisplayName = "member of an anonymous type")]
    [DataRow("bool M(Order order) { var a = (order.IsPaid, order.IsOpen); return a.Item1 & a.Item2; }", 0, DisplayName = "tuple element")]
    [DataRow("bool M(Order order, bool strict) { order.TryGet(\"a\", out var a); return a & strict; }", 0, DisplayName = "out var and a bool")]
    [DataRow("bool M(Order order, bool strict) { foreach (var a in order.Rows) { return strict & a; } return false; }", 1, DisplayName = "foreach and a bool")]
    public void OtherVariablesWithoutAWrittenTypeShowTheLine(string member, int total)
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
    /// unknown type: as an operand it causes the line, on each side, on both, inside a sequence, and through a variable
    /// </summary>
    /// <param name="member">The method that calls the generic one</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("bool M(Order order, bool strict) { return Id(order.IsPaid) & strict; }", 0, DisplayName = "& on the left")]
    [DataRow("bool M(Order order, bool strict) { return strict & Id(order.IsPaid); }", 0, DisplayName = "& on the right")]
    [DataRow("bool M(Order order, bool strict) { return Id(order.IsPaid) | strict; }", 0, DisplayName = "|")]
    [DataRow("bool M(Order order, bool strict) { return strict ^ Id(order.IsPaid); }", 0, DisplayName = "^")]
    [DataRow("bool? M(Order order, bool? strict) { return strict & Id(order.IsPaid); }", 0, DisplayName = "bool?")]
    [DataRow("bool M(Order order) { return Id(order.IsPaid) & Id(order.IsOpen); }", 0, DisplayName = "both operands")]
    [DataRow("bool M(Order order) { return Id(order.IsPaid) & Id(order.IsPaid); }", 0, DisplayName = "one call twice")]
    [DataRow("bool M(Order order) { return Id(order.IsPaid) & order.IsOpen; }", 0, DisplayName = "next to another unknown type")]
    [DataRow("bool M(Order order, bool strict) { return strict && (Id(order.IsPaid) & strict); }", 1, DisplayName = "inside a sequence")]
    [DataRow("bool M(Order order, bool strict) { var a = Id(order.IsPaid); return a & strict; }", 0, DisplayName = "variable and a bool")]
    [DataRow("bool M(Order order) { var a = Id(order.IsPaid); var b = Id(order.IsOpen); return a & b; }", 0, DisplayName = "two variables")]
    [DataRow("bool M(Order order) { order.TryGet(\"a\", out var a); return Id(a) & Id(a); }", 0, DisplayName = "value of an out var")]
    [DataRow("bool M<T>(T own, Order order, bool strict) { return Id(order.IsPaid) & strict; }", 0, DisplayName = "in a generic method")]
    public void GenericCallWithoutAnInferredTypeAsAnOperandShowsTheLine(string member, int total)
    {
        AssertLineInPlainClass(GenericMethod + member, total, true);
    }

    /// <summary>
    /// Verifies the ways a value gets a type that is built from a type argument the compiler cannot infer: <c>T?</c>, an
    /// element, a member of a generic type, the result of a delegate, and generic methods of .NET
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("static T Get<T>(string key, T fallback) { return fallback; } bool M(Order order, bool strict) { return Get(\"a\", order.IsPaid) & strict; }", 0, DisplayName = "second argument")]
    [DataRow("static T? Get<T>(T value) where T : struct { return value; } bool? M(Order order, bool strict) { return Get(order.IsPaid) & strict; }", 0, DisplayName = "T?")]
    [DataRow("static T[] Get<T>(T value) { return [value]; } bool M(Order order, bool strict) { return Get(order.IsPaid)[0] & strict; }", 0, DisplayName = "element of T[]")]
    [DataRow("class Box<T> { public T V; } static Box<T> Get<T>(T value) { return null; } bool M(Order order, bool strict) { return Get(order.IsPaid).V & strict; }", 0, DisplayName = "member of Box<T>")]
    [DataRow("static T Get<T>(Func<T> get) { return get(); } bool M(Order order, bool strict) { return Get(order.F) & strict; }", 0, DisplayName = "delegate value")]
    [DataRow("bool M(Order order, bool strict) { return Task.FromResult(order.IsPaid).Result & strict; }", 0, DisplayName = "Task.FromResult")]
    [DataRow("bool M(Order order, bool strict) { return Array.Find(order.Rows, v => v) & strict; }", 0, DisplayName = "Array.Find")]
    [DataRow("bool M(Order order, bool strict) { return Array.FindLast(order.Rows, v => v) & strict; }", 0, DisplayName = "Array.FindLast")]
    [DataRow("bool M(Order order, bool strict) { return Enumerable.Repeat(order.IsPaid, 2).First() & strict; }", 0, DisplayName = "Enumerable.Repeat")]
    [DataRow("bool M(Order order, bool strict) { foreach (var a in Enumerable.Repeat(order.IsPaid, 2)) { return a & strict; } return false; }", 1, DisplayName = "foreach over Enumerable.Repeat")]
    [DataRow("bool M(Order order, bool strict) { var pair = KeyValuePair.Create(order.IsPaid, order.IsOpen); return pair.Key & strict; }", 0, DisplayName = "KeyValuePair.Create")]
    public void ValueOfATypeBuiltFromATypeArgumentThatIsNotInferredShowsTheLine(string members, int total)
    {
        AssertLineInPlainClass(members, total, true);
    }

    /// <summary>
    /// Verifies the generic calls next to them that get another unknown type: a lambda argument, an awaited value, and generic
    /// methods of .NET
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("static T Get<T>(Func<T> get) { return get(); } bool M(Order order, bool strict) { return Get(() => order.IsPaid) & strict; }", DisplayName = "lambda")]
    [DataRow("bool M(Order order, bool strict) { return Task.Run(() => order.IsPaid).Result & strict; }", DisplayName = "Task.Run")]
    [DataRow("bool M(Order order, int[] ids, bool strict) { return ids.Select(id => order.IsPaid).First() & strict; }", DisplayName = "Select")]
    [DataRow("async Task<bool> M(Order order, bool strict) { return await Task.FromResult(order.IsPaid) & strict; }", DisplayName = "await")]
    [DataRow("bool M(Order order, bool strict) { return Tuple.Create(order.IsPaid, 1).Item1 & strict; }", DisplayName = "Tuple.Create")]
    [DataRow("bool M(Order order, bool strict) { return Volatile.Read(ref order.IsPaid) & strict; }", DisplayName = "Volatile.Read")]
    [DataRow("bool M(Order order, Dictionary<int, bool> paid, bool strict) { return paid.GetValueOrDefault(order.Key) & strict; }", DisplayName = "GetValueOrDefault")]
    public void OtherGenericCallsWithAnUnknownArgumentShowTheLine(string members)
    {
        AssertLineInPlainClass(members, 0, true);
    }

    /// <summary>
    /// Verifies the generic calls whose type argument the code writes, or another argument gives, and those that return no type
    /// parameter: the known type decides whether the unknown name can change the total
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow(GenericMethod + "bool M(Order order, bool strict) { return Id<bool>(order.IsPaid) & strict; }", 0, true, DisplayName = "written bool")]
    [DataRow("static T Get<T>(string key, T fallback) { return fallback; } bool M(Order order, bool strict) { return Get(order.Key, false) & strict; }", 0, true, DisplayName = "inferred bool")]
    [DataRow("bool M(Order order, bool s) { return new[] { s }.Append(order.IsPaid).Last() & s; }", 0, true, DisplayName = "bool of the receiver")]
    [DataRow("static bool Has<T>(T value) { return true; } bool M(Order order, bool strict) { return Has(order.IsPaid) & strict; }", 0, true, DisplayName = "returns bool")]
    [DataRow(GenericMethod + "bool M(bool strict) { return Id(strict) & strict; }", 1, false, DisplayName = "nothing unknown")]
    [DataRow(GenericMethod + "object M(Order order) { return Id<int>(order.Flags) & order.Mask; }", 0, false, DisplayName = "written int")]
    [DataRow("static T Get<T>(string key, T fallback) { return fallback; } object M(Order order) { return Get(order.Key, 4) & order.Mask; }", 0, false, DisplayName = "inferred int")]
    [DataRow("static int Count<T>(T value) { return 1; } object M(Order order) { return Count(order.Rows) & order.Mask; }", 0, false, DisplayName = "returns int")]
    [DataRow(GenericMethod + "Kind M(Order order) { return Id<Kind>(order.First) & Id<Kind>(order.Second); }", 0, false, DisplayName = "written undeclared type")]
    [DataRow(GenericMethod + "object M(Order order, bool strict) { return Id<Kind>(order.First) & strict; }", 0, true, DisplayName = "written undeclared type and a bool")]
    public void GenericCallWithAKnownTypeArgumentFollowsThatType(string members, int total, bool isShown)
    {
        AssertLineInPlainClass(members, total, isShown);
    }

    /// <summary>
    /// Verifies the other side: a value of a type parameter of the code around the operator has a known type that is never a
    /// <c>bool</c>, also when a generic call returns it
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("object M<T>(T own, Order order) { return own & order.IsPaid; }", DisplayName = "type parameter of the method")]
    [DataRow("object M<T>(T? own, Order order) where T : struct { return own & order.IsPaid; }", DisplayName = "T?")]
    [DataRow(GenericMethod + "object M<T>(T own, Order order) { return Id(own) & order.IsPaid; }", DisplayName = "inferred by a generic call")]
    [DataRow(GenericMethod + "object M<T>(Order order) { return Id<T>(order.IsOpen) & order.IsPaid; }", DisplayName = "written at a generic call")]
    [DataRow("class Box<T> { object M(T own, Order order) { return own & order.IsPaid; } }", DisplayName = "type parameter of the class")]
    [DataRow("class Box<T> { class Inner { object M(T own, Order order) { return own & order.IsPaid; } } }", DisplayName = "type parameter of an outer class")]
    [DataRow("void M<T>(T own) { object Local(Order order) { return own & order.IsPaid; } }", DisplayName = "type parameter around a local function")]
    [DataRow("void M() { object Local<T>(T own, Order order) { return own & order.IsPaid; } }", DisplayName = "type parameter of a local function")]
    public void ValueOfATypeParameterInScopeShowsNoLine(string members)
    {
        AssertLineInPlainClass(members, 0, false);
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
    [DataRow("~Id(order.Kind) & Kind.A", true, DisplayName = "~ on a generic call")]
    [DataRow("a & Kind.A", true, DisplayName = "out var and a named type")]
    [DataRow("(order.Flags & order.Mask) == Id(order.Mask)", true, DisplayName = "compared with a generic call")]
    [DataRow("(order.Flags & order.Mask) == a", true, DisplayName = "compared with an out var")]
    [DataRow("(Id(order.Flags) & Id(order.Mask)) == true", true, DisplayName = "generic calls compared with true")]
    [DataRow("(Id(order.Flags) & Id(order.Mask)) != 0", false, DisplayName = "generic calls compared with a number")]
    [DataRow("((Id(order.Flags) | order.More) & order.Mask) is 0", false, DisplayName = "generic call in an operand of a compared operator")]
    [DataRow("Id(order.Flags) & 4", false, DisplayName = "generic call and a number")]
    [DataRow("a & 4", false, DisplayName = "out var and a number")]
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
    [DataRow(GenericMethod + "void M(int id, Order order) { var next = Id(order.Id); M(next, order); }", DisplayName = "variable as the argument")]
    [DataRow("void M(List<int> ids, Order order) { M(Enumerable.Repeat(order.Id, 2).ToList(), order); }", DisplayName = "list as the argument")]
    [DataRow("void M(int[] ids, Order order) { M(Enumerable.Repeat(order.Id, 2).ToArray(), order); }", DisplayName = "array as the argument")]
    [DataRow(GenericMethod + "void M(Order order) { Id(order.Owner).M(order); }", DisplayName = "generic call as the receiver")]
    [DataRow("void M(int id, Order order) { order.TryGet(\"a\", out var a); M(a, order); }", DisplayName = "out var as the argument")]
    [DataRow("void M(Order order) { order.TryGet(\"a\", out var a); a.M(order); }", DisplayName = "out var as the receiver")]
    public void RecursionWithoutAnInferredTypeShowsTheLine(string members)
    {
        AssertLineInPlainClass(members, 0, true);
    }

    /// <summary>
    /// Verifies the other side of such a call: an argument of a known type that does not fit, also one of a type parameter in
    /// scope, and a call that reaches the member with a value of a type parameter
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow(GenericMethod + "void M(int id, Order order) { M(Id<string>(order.Name), order); }", 0, DisplayName = "written type argument that does not fit")]
    [DataRow("void M(int id) { void Local<T>(T own) { M(own); } }", 0, DisplayName = "type parameter of a local function")]
    [DataRow("void M<T>(int id, T own, Order order) { M(own, own, order.Next); }", 0, DisplayName = "type parameter that does not fit")]
    [DataRow("void M<T>(T own) { M(own); }", 1, DisplayName = "type parameter that fits")]
    public void RecursionWithAnArgumentOfAKnownTypeShowsNoLine(string members, int total)
    {
        AssertLineInPlainClass(members, total, false);
    }

    /// <summary>
    /// Verifies a generic method that calls itself with an unknown value: the call has the type of that value and not the type
    /// parameter around it, so an operator on the result can change the total although the recursion counts already
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method or local function</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M(order.IsPaid, order, a) & a; return own; }", 1, DisplayName = "operand")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); var b = M(order.IsPaid, order, a); object c = b & a; return own; }", 1, DisplayName = "variable")]
    [DataRow("T[] M<T>(T own, Order order, bool a) { M(own, order, a); foreach (var b in M(order.IsPaid, order, a)) { object c = b & a; } return null; }", 2, DisplayName = "foreach")]
    [DataRow("T M<T>(T own, Order order, bool a) { object Local() { return M(order.IsPaid, order, a) & a; } return own; }", 0, DisplayName = "inside a local function")]
    [DataRow("void M(Order order, bool a) { T Local<T>(T own) { Local(own); object b = Local(order.IsPaid) & a; return own; } }", 1, DisplayName = "generic local function")]
    [DataRow("void M(Order order, bool a) { T Local<T>(T own) { Local(own); var b = Local(order.IsPaid); object c = b & a; return own; } }", 1, DisplayName = "variable in a generic local function")]
    public void RecursiveGenericCallWithAnUnknownValueAsAnOperandShowsTheLine(string members, int total)
    {
        AssertLineInPlainClass(members, total, true);
    }

    /// <summary>
    /// Verifies the other side: a generic method that calls itself with a value of its type parameter, or names it, returns a
    /// value of that type parameter, which is never a <c>bool</c>, and a comparison with a number is a test of flags
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method or local function</param>
    /// <param name="total">The total the page shows</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("T M<T>(T own, Order order, bool a) { object b = M(own, order, a) & a; return own; }", 1, DisplayName = "operand")]
    [DataRow("T M<T>(T own, Order order, bool a) { var b = M(own, order, a); object c = b & a; return own; }", 1, DisplayName = "variable")]
    [DataRow("T[] M<T>(T own, Order order, bool a) { foreach (var b in M(own, order, a)) { object c = b & a; } return null; }", 2, DisplayName = "foreach")]
    [DataRow("T M<T>(T own, Order order, bool a) { object Local() { return M(own, order, a) & a; } return own; }", 0, DisplayName = "inside a local function")]
    [DataRow("void M(Order order, bool a) { T Local<T>(T own) { object b = Local(own) & a; return own; } }", 1, DisplayName = "generic local function")]
    [DataRow("void M(Order order, bool a) { T Local<T>(T own) { var b = Local(own); object c = b & a; return own; } }", 1, DisplayName = "variable in a generic local function")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); object b = M<T>(order.Own, order, a) & a; return own; }", 1, DisplayName = "written type argument")]
    [DataRow("T M<T>(T own, T other, Order order, bool a) { M(own, own, order, a); object b = M(own, order.Own, order, a) & a; return own; }", 1, DisplayName = "known argument next to an unknown one")]
    [DataRow("T M<T>(T own, Order order, bool a) { M(own, order, a); a = (M(order.Flags, order, a) & 4) != 0; return own; }", 1, DisplayName = "compared with a number")]
    public void RecursiveGenericCallWithAKnownTypeAsAnOperandShowsNoLine(string members, int total)
    {
        AssertLineInPlainClass(members, total, false);
    }

    /// <summary>
    /// Verifies both sides for a generic extension method that calls itself on a value or by the name of its class
    /// </summary>
    /// <param name="expression">The operand of the <c>&amp;</c></param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("key.M(order.IsPaid, order, a)", true, DisplayName = "unknown value")]
    [DataRow("E.M(key, order.IsPaid, order, a)", true, DisplayName = "unknown value, by the class")]
    [DataRow("key.M(own, order, a)", false, DisplayName = "value of the type parameter")]
    [DataRow("E.M(key, own, order, a)", false, DisplayName = "value of the type parameter, by the class")]
    [DataRow("key.M<T>(order.Own, order, a)", false, DisplayName = "written type argument")]
    public void RecursiveGenericExtensionMethodAsAnOperandFollowsItsArgument(string expression, bool isShown)
    {
        AssertLineOfSource($"static class E {{ static T M<T>(this string key, T own, Order order, bool a) {{ key.M(own, order, a); object b = {expression} & a; return own; }} }}",
                           1,
                           isShown);
    }

    /// <summary>
    /// Verifies the call of a method whose return type is written: it is a value of that type, so an undeclared one follows the
    /// same cases as a variable declared with it, and a known one causes no line
    /// </summary>
    /// <param name="members">The members of the class; the last one is the method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("Order Load() { return null; } object M(bool strict) { return Load() & strict; }", 0, true, DisplayName = "undeclared type and a bool")]
    [DataRow("Order Load() { return null; } object M(bool strict) { return strict | this.Load(); }", 0, true, DisplayName = "undeclared type on the right, on this")]
    [DataRow("Order Load() { return null; } object M(bool strict) { var a = Load(); return a & strict; }", 0, true, DisplayName = "variable")]
    [DataRow("Order Load() { return null; } object M() { return Load() & Kind.A; }", 0, true, DisplayName = "two undeclared types")]
    [DataRow("Task<Order> Load() { return null; } async Task<object> M(bool strict) { return await Load() & strict; }", 0, true, DisplayName = "awaited undeclared type")]
    [DataRow("Order Load() { return null; } object M() { return Load() & Load(); }", 0, false, DisplayName = "two calls with one undeclared type")]
    [DataRow("Order Load() { return null; } object M(Order order) { return Load() & order; }", 0, false, DisplayName = "undeclared type and a variable of it")]
    [DataRow("Order Load() { return null; } object M(bool strict) { return (Load() & strict) != 0; }", 0, false, DisplayName = "compared with a number")]
    [DataRow("object Load() { return null; } object M(bool strict) { return Load() & strict; }", 0, false, DisplayName = "known type")]
    [DataRow("bool Load() { return true; } object M(bool strict) { return Load() & strict; }", 1, false, DisplayName = "bool")]
    public void CallOfAMethodFollowsItsReturnType(string members, int total, bool isShown)
    {
        AssertLineInPlainClass(members, total, isShown);
    }

    /// <summary>
    /// Verifies a variable without a type because its initializer has none: it causes the line only with an unknown name in the
    /// initializer
    /// </summary>
    /// <param name="member">The method</param>
    /// <param name="total">The total the page shows</param>
    /// <param name="isShown">Whether the line is shown</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("object M(bool strict) { var a = null; return a & strict; }", 0, false, DisplayName = "null")]
    [DataRow("object M() { var a = null; return a & a; }", 0, false, DisplayName = "null on both sides")]
    [DataRow("object M(bool strict) { var a = default; return a & strict; }", 0, false, DisplayName = "default")]
    [DataRow("object M(Order order, bool strict) { var a = strict ? null : order.IsPaid; return a & strict; }", 1, true, DisplayName = "null or an unknown value")]
    public void VariableWithoutATypeShowsTheLineOnlyWithAnUnknownName(string member, int total, bool isShown)
    {
        AssertLineInPlainClass(member, total, isShown);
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
    /// Verifies that an operator on an unknown name and a number causes no line without a comparison, in both orders of the
    /// operands: a number is never a <c>bool</c>, so no declaration makes the operator count
    /// </summary>
    /// <param name="expression">The returned expression</param>
    [TestMethod]
    [Requirement("PLAY-024")]
    [DataRow("order.Flags & 4", DisplayName = "number behind")]
    [DataRow("4 & order.Flags", DisplayName = "number in front")]
    public void OperatorWithANumberShowsNoLineWithoutAComparison(string expression)
    {
        AssertLineInPlainClass($"object M(Order order) {{ return {expression}; }}", 0, false);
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