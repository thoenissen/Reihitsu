using System;
using System.Collections.Generic;
using System.IO;

using ArchUnitNET.Loader;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;
using Reihitsu.ArchitectureTests.Properties;
using Reihitsu.Formatter.Test.Helpers;

using Assembly = System.Reflection.Assembly;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Guards that <c>Reihitsu.Core</c> holds no member that only tests or other unused members use. The callers that count are the
/// shipped assemblies; <c>Reihitsu.Tooling</c> and <c>Reihitsu.Playground</c> do not, because a helper only a development tool needs
/// is no product code. Which member kinds are left out, and why, is stated at <see cref="UnusedMemberScan"/>
/// </summary>
[TestClass]
public class UnusedCoreMembersTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a shipped assembly reaches every public and internal member of <c>Reihitsu.Core</c>
    /// </summary>
    [TestMethod]
    public void EveryCoreMemberHasAProductionCaller()
    {
        var unusedMembers = UnusedMemberScan.FindUnusedMembers(Assemblies.Implementation, Assembly.Load("Reihitsu.Core"));

        Assert.IsEmpty(unusedMembers,
                       $"No shipped code reaches these members of Reihitsu.Core. Remove them, and move what their tests check to a member that is used:{Environment.NewLine}{string.Join(Environment.NewLine, unusedMembers)}");
    }

    /// <summary>
    /// Verifies that the scan sees the members of <c>Reihitsu.Core</c> and that they count as used only because of the callers:
    /// without the other shipped assemblies, a member they use is reported
    /// </summary>
    [TestMethod]
    public void CoreMembersAreReportedWithoutTheirCallers()
    {
        var core = Assembly.Load("Reihitsu.Core");
        var unusedMembers = UnusedMemberScan.FindUnusedMembers(new ArchLoader().LoadAssemblies(core).Build(), core);

        Assert.Contains("System.Boolean Reihitsu.Core.SyntaxNodeUtilities::IsSingleLine(Microsoft.CodeAnalysis.SyntaxNode)", unusedMembers);
    }

    /// <summary>
    /// Verifies that a method or a constructor without a live caller is reported, and that a live member next to it is not.
    /// The row of an override pins a limit stated at <see cref="UnusedMemberScan"/>
    /// </summary>
    /// <param name="members">The members of the library class</param>
    /// <param name="use">The expression the calling assembly evaluates</param>
    /// <param name="expected">The full names of the reported members</param>
    [TestMethod]
    [DataRow("public static int Live() => 1; public static int Dead() => 2;",
             "Library.Live()",
             new[] { "System.Int32 Library::Dead()" },
             DisplayName = "Method")]
    [DataRow("public static int Live() => 1; internal static int Dead() => 2;",
             "Library.Live()",
             new[] { "System.Int32 Library::Dead()" },
             DisplayName = "Internal method")]
    [DataRow("public static int Read(int value) => value; public static int Read(string value) => 2;",
             "Library.Read(1)",
             new[] { "System.Int32 Library::Read(System.String)" },
             DisplayName = "Overload of a used method")]
    [DataRow("public static int Live() => 1; public static int First() => Second(); public static int Second() => Third(); public static int Third() => 3;",
             "Library.Live()",
             new[] { "System.Int32 Library::First()", "System.Int32 Library::Second()", "System.Int32 Library::Third()" },
             DisplayName = "Chain of unused methods")]
    [DataRow("public static int Live() => 1; public static int Even(int value) => Odd(value - 1); public static int Odd(int value) => Even(value - 1);",
             "Library.Live()",
             new[] { "System.Int32 Library::Even(System.Int32)", "System.Int32 Library::Odd(System.Int32)" },
             DisplayName = "Methods that only call each other")]
    [DataRow("public static int Live() => 1; public static int Outer() => Inner(); private static int Inner() => Dead(); public static int Dead() => 2;",
             "Library.Live()",
             new[] { "System.Int32 Library::Dead()", "System.Int32 Library::Outer()" },
             DisplayName = "Chain through a private method, which is not reported itself")]
    [DataRow("public static int Read<TItem>(TItem item) => 1; public static int Read<TItem>(TItem[] items) => 2;",
             "Library.Read(1)",
             new[] { "System.Int32 Library::Read(TItem[])<TItem>" },
             DisplayName = "Generic overload of a used generic method")]
    [DataRow("public static int Live() => 1; public static System.Collections.Generic.IEnumerable<int> Dead() { yield return Callee(); } public static int Callee() => 2;",
             "Library.Live()",
             new[] { "System.Collections.Generic.IEnumerable`1<System.Int32> Library::Dead()", "System.Int32 Library::Callee()" },
             DisplayName = "Iterator and the method only it calls")]
    [DataRow("public Library() { } public Library(int value) { }",
             "new Library()",
             new[] { "System.Void Library::.ctor(System.Int32)" },
             DisplayName = "Constructor")]
    [DataRow("public override string ToString() => string.Empty;",
             "new Library().ToString()",
             new[] { "System.String Library::ToString()" },
             DisplayName = "Override, which a call never names")]
    public void MethodOrConstructorWithoutLiveCallerIsReported(string members, string use, string[] expected)
    {
        Assert.AreSequenceEqual(expected, FindUnusedMembers(members, use));
    }

    /// <summary>
    /// Verifies that a property accessor without a live caller is reported, also when only the constructor sets the property,
    /// together with a method that only an unused property calls, and that a live member next to it is not
    /// </summary>
    /// <param name="members">The members of the library class</param>
    /// <param name="use">The expression the calling assembly evaluates</param>
    /// <param name="expected">The full names of the reported members</param>
    [TestMethod]
    [DataRow("public static int Live() => 1; public static int Dead { get; } = 2;",
             "Library.Live()",
             new[] { "System.Int32 Library::get_Dead()" },
             DisplayName = "Property")]
    [DataRow("public static int Value { get; set; }",
             "Library.Value",
             new[] { "System.Void Library::set_Value(System.Int32)" },
             DisplayName = "Setter of a property that is only read")]
    [DataRow("public static int Live() => 1; public static int Dead => Callee(); public static int Callee() => 2;",
             "Library.Live()",
             new[] { "System.Int32 Library::Callee()", "System.Int32 Library::get_Dead()" },
             DisplayName = "Method that only an unused property calls")]
    [DataRow("public Library(int value) { Dead = value; } public int Dead { get; }",
             "new Library(1)",
             new[] { "System.Int32 Library::get_Dead()" },
             DisplayName = "Property that only its constructor sets")]
    public void PropertyWithoutLiveCallerIsReported(string members, string use, string[] expected)
    {
        Assert.AreSequenceEqual(expected, FindUnusedMembers(members, use));
    }

    /// <summary>
    /// Verifies that a field that no live member reads is reported, and that a live member next to it is not. The rows of a
    /// field that only its own type's initialization reads pin a limit stated at <see cref="UnusedMemberScan"/>
    /// </summary>
    /// <param name="members">The members of the library class</param>
    /// <param name="use">The expression the calling assembly evaluates</param>
    /// <param name="expected">The full names of the reported members</param>
    [TestMethod]
    [DataRow("public static int Live() => 1; public static readonly int Dead = Live();",
             "Library.Live()",
             new[] { "System.Int32 Library::Dead" },
             DisplayName = "Static field that only its initializer sets")]
    [DataRow("public static int Live() => 1; public static int Dead = 2;",
             "Library.Live()",
             new[] { "System.Int32 Library::Dead" },
             DisplayName = "Writable static field, which is no constant")]
    [DataRow("public Library(int value) { Dead = value; } public readonly int Dead;",
             "new Library(1)",
             new[] { "System.Int32 Library::Dead" },
             DisplayName = "Field that only its constructor sets")]
    [DataRow("public static readonly int First = 1; public static readonly int Second = First + 1;",
             "Library.Second",
             new[] { "System.Int32 Library::First" },
             DisplayName = "Static field that only an initializer of its own type reads")]
    [DataRow("public Library() { Second = First + 1; } public readonly int First = 1; public readonly int Second;",
             "new Library().Second",
             new[] { "System.Int32 Library::First" },
             DisplayName = "Field that only a constructor of its own type reads")]
    public void FieldWithoutLiveReaderIsReported(string members, string use, string[] expected)
    {
        Assert.AreSequenceEqual(expected, FindUnusedMembers(members, use));
    }

    /// <summary>
    /// Verifies that a method that the calling assembly reaches, directly or through live members, is not reported, nor an
    /// unused private method next to it
    /// </summary>
    /// <param name="members">The members of the library class</param>
    /// <param name="use">The expression the calling assembly evaluates</param>
    [TestMethod]
    [DataRow("public static int First() => Second(); public static int Second() => 1;", "Library.First()", DisplayName = "Chain")]
    [DataRow("public static bool Test(int value) => true;", "new[] { 1 }.Any(Library.Test)", DisplayName = "Method group")]
    [DataRow("public static bool Test(int value) => true;", "new[] { 1 }.Any(value => Library.Test(value))", DisplayName = "Call in a lambda")]
    [DataRow("public static bool Test<TItem>(IEnumerable<TItem> items) => true;", "Library.Test(new[] { 1 })", DisplayName = "Generic method")]
    [DataRow("public static bool Test<TItem>(TItem item) => true;", "new[] { 1 }.Any(Library.Test)", DisplayName = "Method group of a generic method")]
    [DataRow("public static int Test<TItem, TOther>(TItem item, List<TOther> others) => 1;", "Library.Test(1, new List<string>())", DisplayName = "Generic method with two type parameters")]
    [DataRow("public static int Value => Callee(); public static int Callee() => 1;", "Library.Value", DisplayName = "Method that only a used property calls")]
    [DataRow("public static IEnumerable<int> Values() { yield return Callee(); } public static int Callee() => 1;", "Library.Values()", DisplayName = "Iterator")]
    [DataRow("public static int Live() => 1; private static int Unused() => 2;", "Library.Live()", DisplayName = "Private method")]
    public void UsedMethodIsNotReported(string members, string use)
    {
        Assert.IsEmpty(FindUnusedMembers(members, use));
    }

    /// <summary>
    /// Verifies that a property or field that the calling assembly uses is not reported, nor what a field's initializer calls,
    /// nor a constant or an enum member, whose use leaves no trace in the compiled code, nor a field that is only written
    /// </summary>
    /// <param name="members">The members of the library class</param>
    /// <param name="use">The expression the calling assembly evaluates</param>
    [TestMethod]
    [DataRow("public static readonly int Value = Callee(); public static int Callee() => 1;", "Library.Value", DisplayName = "Static field and the method its initializer calls")]
    [DataRow("public int Value { get; set; }", "new Library { Value = 1 }.Value", DisplayName = "Object initializer")]
    [DataRow("public static int Value;", "Library.Value = 1", DisplayName = "Static field that is only written")]
    [DataRow("public int Value;", "new Library { Value = 1 }", DisplayName = "Field that only an object initializer writes")]
    [DataRow("public const int Number = 1; public const string Text = \"\";", "Library.Number + Library.Text", DisplayName = "Constants")]
    [DataRow("public enum Kind { First, Second }", "Library.Kind.First", DisplayName = "Enum members")]
    public void UsedPropertyFieldOrConstantIsNotReported(string members, string use)
    {
        Assert.IsEmpty(FindUnusedMembers(members, use));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Compiles a library and an assembly that uses it, and scans the library. The use lies in another assembly, as it does for
    /// <c>Reihitsu.Core</c>, because the compiled code names a generic method differently there
    /// </summary>
    /// <param name="members">The members of the library class</param>
    /// <param name="use">The expression the calling assembly evaluates</param>
    /// <returns>The full names of the reported members</returns>
    private List<string> FindUnusedMembers(string members, string use)
    {
        // An instance member needs an instance; without one, the static class declares no constructor that could be reported
        var modifier = use.Contains("new Library", StringComparison.Ordinal)
                           ? string.Empty
                           : "static ";

        using (var fixture = new FixtureDirectory())
        {
            var libraryPath = Compile(fixture, "Library", $"using System.Collections.Generic; public {modifier}class Library {{ {members} }}");

            Compile(fixture,
                    "Caller",
                    $"using System.Collections.Generic; using System.Linq; public static class Caller {{ public static object Use() => {use}; }}",
                    MetadataReference.CreateFromFile(libraryPath));

            var architecture = new ArchLoader().WithoutArchitectureCache()
                                               .LoadFilteredDirectory(fixture.Path, "*.dll")
                                               .Build();

            return UnusedMemberScan.FindUnusedMembers(architecture, Assembly.Load(File.ReadAllBytes(libraryPath)));
        }
    }

    /// <summary>
    /// Compiles source into an assembly file of the fixture
    /// </summary>
    /// <param name="fixture">Fixture directory</param>
    /// <param name="assemblyName">Name of the assembly</param>
    /// <param name="source">Source</param>
    /// <param name="references">References besides the host reference set</param>
    /// <returns>The path of the assembly file</returns>
    private string Compile(FixtureDirectory fixture, string assemblyName, string source, params MetadataReference[] references)
    {
        var compilation = CSharpCompilation.Create(assemblyName,
                                                   [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken)],
                                                   [.. HostMetadataReferences.Create(), .. references],
                                                   new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                                                                                optimizationLevel: OptimizationLevel.Release));
        var assemblyPath = Path.Combine(fixture.Path, assemblyName + ".dll");
        var result = compilation.Emit(assemblyPath, cancellationToken: TestContext.CancellationToken);

        Assert.IsTrue(result.Success, string.Join(Environment.NewLine, result.Diagnostics));

        return assemblyPath;
    }

    #endregion // Methods
}