using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer"/>
/// </summary>
[TestClass]
public class RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzerTests : AnalyzerTestsBase<RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that every public and internal constant, field, property, event, and ordinary method next to an extension
    /// block is reported on its name with the rule's message, and the members of the block are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    [Requirement("RH2112-006")]
    public async Task MembersNextToAnExtensionBlockAreReportedOnTheirNames()
    {
        const string testCode = """
                                using System;

                                public static class E
                                {
                                    public const int {|#0:Limit|} = 10;

                                    internal static readonly int {|#1:Start|} = 1;

                                    public static int {|#2:Count|};

                                    extension(string value)
                                    {
                                        public bool IsShort => value.Length < Limit;

                                        internal int Size() => value.Length;
                                    }

                                    public static event Action {|#3:Changed|};

                                    internal static event Action {|#4:Closed|}
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }

                                    public static int {|#5:Total|} { get; private set; }

                                    internal static void {|#6:Reset|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies that an extension block without members counts as an extension block, and that the accessibility of the
    /// class does not matter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task MemberNextToAnEmptyExtensionBlockInAnInternalClassIsReported()
    {
        const string testCode = """
                                internal static class E
                                {
                                    extension(string value)
                                    {
                                    }

                                    public static void {|RH2112:Reset|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a class that holds classic extension methods but no extension block is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task ClassWithoutAnExtensionBlockIsNotReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    public const int Limit = 10;

                                    public static bool IsShort(this string value)
                                    {
                                        return value.Length < Limit;
                                    }

                                    public static void Reset()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a member of every kind is reported when it is public or internal, and not when it is private, with or
    /// without the modifier
    /// </summary>
    /// <param name="declaration">Declaration of a member without an accessibility modifier, with a placeholder for its name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    [Requirement("RH2112-003")]
    [DataRow("const int NAME = 1;", DisplayName = "Constant")]
    [DataRow("static int NAME;", DisplayName = "Field")]
    [DataRow("static readonly int NAME = 1;", DisplayName = "Read-only field")]
    [DataRow("static int NAME { get; set; }", DisplayName = "Property")]
    [DataRow("static event Action NAME;", DisplayName = "Event without accessors")]
    [DataRow("static event Action NAME { add { } remove { } }", DisplayName = "Event with accessors")]
    [DataRow("static void NAME() { }", DisplayName = "Method")]
    public async Task AccessibilityDecidesForEveryKindOfMember(string declaration)
    {
        var testCode = $$"""
                         using System;

                         public static class E
                         {
                             extension(string value)
                             {
                                 public bool IsEmptyText => value.Length == 0;
                             }

                             public {{declaration.Replace("NAME", "{|RH2112:First|}")}}

                             internal {{declaration.Replace("NAME", "{|RH2112:Second|}")}}

                             private {{declaration.Replace("NAME", "Third")}}

                             {{declaration.Replace("NAME", "Fourth")}}
                         }
                         """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that static members of an extension block, which have no receiver, are not reported, an operator included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task StaticMembersOfAnExtensionBlockAreNotReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string)
                                    {
                                        public static string Combine(string first, string second) => first + second;

                                        internal static int Count
                                        {
                                            get => 1;
                                            set
                                            {
                                            }
                                        }

                                        public static string operator *(string left, int right) => left + right;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that instance methods, properties with both accessors, and private members of an extension block are not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task InstanceMembersOfAnExtensionBlockAreNotReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                public static class E
                                {
                                    extension(List<int> source)
                                    {
                                        public int First
                                        {
                                            get => source[0];
                                            set => source[0] = value;
                                        }

                                        internal void Reset() => source.Clear();

                                        private int Size() => source.Count;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a generic extension block and one with a by-reference receiver count as extension blocks, and their
    /// members are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task MemberNextToAGenericOrByReferenceExtensionBlockIsReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                public static class Generic
                                {
                                    extension<T>(List<T> source) where T : class
                                    {
                                        public int Size() => source.Count;
                                    }

                                    public static void {|RH2112:Reset|}()
                                    {
                                    }
                                }

                                public static class ByReference
                                {
                                    extension(ref int number)
                                    {
                                        public void Increase() => number++;
                                    }

                                    public static void {|RH2112:Reset|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that members in front of, between, and behind several extension blocks are reported once each
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    [Requirement("SHARED-DIAG-009")]
    public async Task PositionAndNumberOfTheExtensionBlocksDoNotMatter()
    {
        const string testCode = """
                                public static class E
                                {
                                    public static void {|RH2112:Front|}()
                                    {
                                    }

                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static void {|RH2112:Middle|}()
                                    {
                                    }

                                    extension(int number)
                                    {
                                        public bool IsZero => number == 0;
                                    }

                                    public static void {|RH2112:Behind|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the members of a file-local class are judged by their own accessibility
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task MembersOfAFileLocalClassAreReported()
    {
        const string testCode = """
                                file static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static void {|RH2112:Reset|}()
                                    {
                                    }

                                    internal static void {|RH2112:Clear|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a method without a body is an ordinary method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    public async Task ExternalMethodIsReported()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    [DllImport("x")]
                                    internal static extern int {|RH2112:Native|}(int number);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an extension block that the analyzed build excludes does not make the members of its class reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task ExtensionBlockThatTheBuildExcludesDoesNotCount()
    {
        const string testCode = """
                                public static class E
                                {
                                #if FEATURE
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }
                                #endif

                                    public static void Reset()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an extension block inside a conditional group counts when the analyzed build includes it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task ExtensionBlockThatTheBuildIncludesCounts()
    {
        const string testCode = """
                                public static class E
                                {
                                #if FEATURE
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }
                                #endif

                                    public static void {|RH2112:Reset|}()
                                    {
                                    }
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testCode, "FEATURE");
    }

    /// <summary>
    /// Verifies that private members, nested static classes that other code cannot use, and a static constructor are not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-003")]
    public async Task MembersOtherCodeCannotUseAndAStaticConstructorAreNotReported()
    {
        const string testCode = """
                                using System;

                                public static class E
                                {
                                    private const int Limit = 10;

                                    static readonly int _start;

                                    static E()
                                    {
                                        _start = 1;
                                    }

                                    extension(string value)
                                    {
                                        public bool IsShort => Measure(value) < Limit;
                                    }

                                    private static event Action Changed;

                                    private static int Total { get; set; }

                                    static int Measure(string value)
                                    {
                                        return value.Length + _start;
                                    }

                                    private static class Cache
                                    {
                                    }

                                    protected static class Limits
                                    {
                                    }

                                    private protected static class Helper
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the static constructor the compiler adds for a field initializer is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-003")]
    public async Task ImplicitStaticConstructorIsNotReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    private static readonly int _start = int.Parse("1");

                                    extension(string value)
                                    {
                                        public bool IsShort => value.Length < _start;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that public and internal classic extension methods are not reported, and a method without a receiver is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-004")]
    public async Task ClassicExtensionMethodsAreNotReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static string Trimmed(this string value)
                                    {
                                        return value.Trim();
                                    }

                                    internal static string Padded(this string value)
                                    {
                                        return value.PadLeft(10);
                                    }

                                    public static string {|RH2112:Joined|}(string first, string second)
                                    {
                                        return first + second;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a classic extension method is recognized when its receiver is generic or combines the this modifier
    /// with another one in either order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-004")]
    public async Task ClassicExtensionMethodsWithEveryKindOfReceiverAreNotReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static void Increase(this ref int number) => number++;

                                    public static void Decrease(ref this int number) => number--;

                                    public static int Twice(this in int number) => number * 2;

                                    public static T Same<T>(this T value) => value;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a public, internal, or protected internal nested static class is reported, and no other nested type
    /// and no member of the nested class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-005")]
    public async Task OfTheNestedTypesOnlyAStaticClassOtherCodeCanUseIsReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static class {|RH2112:Limits|}
                                    {
                                        public const int Short = 10;
                                    }

                                    internal static class {|RH2112:Helper|}
                                    {
                                    }

                                    protected internal static class {|RH2112:Shared|}
                                    {
                                    }

                                    static class Cache
                                    {
                                    }

                                    protected static class Inner
                                    {
                                    }

                                    private protected static class Core
                                    {
                                    }

                                    public class Options
                                    {
                                    }

                                    public enum Mode
                                    {
                                        None
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a nested type of every kind other than a static class is not reported, public or internal
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-005")]
    public async Task NoOtherKindOfNestedTypeIsReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public class C
                                    {
                                    }

                                    internal sealed class Sealed
                                    {
                                    }

                                    public struct S
                                    {
                                    }

                                    public interface I
                                    {
                                    }

                                    public record R;

                                    public record struct RS;

                                    internal enum Mode
                                    {
                                        None
                                    }

                                    public delegate void Callback();

                                    public union Choice(int, string);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that of a nested static class, only the class itself is reported, not its members and not a static class
    /// nested in it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-005")]
    public async Task NestedStaticClassIsReportedWithoutItsOwnMembersAndNestedClasses()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static class {|RH2112:Limits|}
                                    {
                                        public static int Count { get; set; }

                                        public static void Reset()
                                        {
                                        }

                                        public static class Deeper
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a generic nested static class is reported on its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-005")]
    [Requirement("RH2112-006")]
    public async Task GenericNestedStaticClassIsReported()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static class {|RH2112:Cache|}<T>
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a constant, field, or event declaration with three names is reported once, on the first name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-006")]
    public async Task DeclarationWithThreeNamesIsReportedOnceOnTheFirst()
    {
        const string testCode = """
                                using System;

                                public static class E
                                {
                                    public const int {|RH2112:A|} = 1, B = 2, C = 3;

                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    internal static int {|RH2112:D|}, F, G;

                                    public static event Action {|RH2112:H|}, I, J;
                                }
                                """;

        await Verify(testCode);
    }

    #endregion // Tests
}