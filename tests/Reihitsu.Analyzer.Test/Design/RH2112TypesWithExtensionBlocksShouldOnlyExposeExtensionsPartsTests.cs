using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Tests for how <see cref="RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer"/> judges partial classes and partial members
/// </summary>
[TestClass]
public class RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsPartsTests : AnalyzerTestsBase<RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that an extension block in one part makes the member of another part reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-002")]
    [Requirement("SHARED-DIAG-004")]
    public async Task MemberInAnotherPartThanTheExtensionBlockIsReported()
    {
        const string testCode = """
                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }
                                }

                                public static partial class E
                                {
                                    public static void {|RH2112:Reset|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the members of a part are reported when the extension block lies in another file, whichever file comes
    /// first
    /// </summary>
    /// <param name="blockFirst">Whether the file with the extension block comes first</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-002")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-009")]
    [DataRow(true, DisplayName = "Block first")]
    [DataRow(false, DisplayName = "Member first")]
    public async Task MemberInAnotherFileThanTheExtensionBlockIsReported(bool blockFirst)
    {
        const string blockPart = """
                                 public static partial class E
                                 {
                                     extension(string value)
                                     {
                                         public bool IsEmptyText => value.Length == 0;
                                     }
                                 }
                                 """;

        const string memberPart = """
                                  public static partial class E
                                  {
                                      public static void {|RH2112:Reset|}()
                                      {
                                      }

                                      public static class {|RH2112:Limits|}
                                      {
                                      }
                                  }
                                  """;

        await Verify(blockFirst ? blockPart : memberPart,
                     test => test.TestState.Sources.Add(("/0/Test1.cs", blockFirst ? memberPart : blockPart)));
    }

    /// <summary>
    /// Verifies that an extension block counts in a part that does not repeat the static modifier of the class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-002")]
    [Requirement("SHARED-DIAG-004")]
    public async Task ExtensionBlockInAPartWithoutStaticCounts()
    {
        const string testCode = """
                                public partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }
                                }

                                static partial class E
                                {
                                    internal static void {|RH2112:Reset|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an extension block in a generated part makes the members of a hand-written part reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-002")]
    public async Task ExtensionBlockInAGeneratedPartCounts()
    {
        const string generatedPart = """
                                     public static partial class E
                                     {
                                         extension(string value)
                                         {
                                             public bool IsEmptyText => value.Length == 0;
                                         }
                                     }
                                     """;

        const string memberPart = """
                                  public static partial class E
                                  {
                                      public static void {|RH2112:Reset|}()
                                      {
                                      }

                                      public static class {|RH2112:Limits|}
                                      {
                                      }
                                  }
                                  """;

        await Verify(memberPart, test => test.TestState.Sources.Add(("/0/E.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a member in a generated part is not reported when the extension block lies in a hand-written part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-002")]
    [Requirement("SHARED-DIAG-001")]
    public async Task MemberInAGeneratedPartIsNotReported()
    {
        const string blockPart = """
                                 public static partial class E
                                 {
                                     extension(string value)
                                     {
                                         public bool IsEmptyText => value.Length == 0;
                                     }
                                 }
                                 """;

        const string generatedPart = """
                                     public static partial class E
                                     {
                                         public static void Reset()
                                         {
                                         }

                                         public static class Limits
                                         {
                                         }
                                     }
                                     """;

        await Verify(blockPart, test => test.TestState.Sources.Add(("/0/E.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial method is reported once, on its defining part, and a nested partial static class on each of
    /// its parts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-006")]
    [Requirement("SHARED-DIAG-012")]
    [Requirement("SHARED-NESTED-002")]
    public async Task PartialMembersAndPartsOfANestedClassAreReportedAsSpecified()
    {
        const string testCode = """
                                using System;

                                public static partial class E
                                {
                                    internal static int {|RH2112:First|}, Second;

                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static event Action {|RH2112:Opened|}, Closed;

                                    public static partial int {|RH2112:Measure|}(string value);

                                    public static partial int Measure(string value)
                                    {
                                        return value.Length;
                                    }

                                    public static partial class {|RH2112:Limits|}
                                    {
                                    }

                                    static partial class {|RH2112:Limits|}
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a partial property and a partial event are reported once, on the defining part, also when the
    /// implementing part stands first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-006")]
    [Requirement("SHARED-DIAG-012")]
    public async Task PartialPropertyAndEventAreReportedOnTheDefiningPart()
    {
        const string testCode = """
                                using System;

                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    internal static partial int Total { get => 1; set { } }

                                    internal static partial int {|RH2112:Total|} { get; set; }

                                    public static partial event Action Changed { add { } remove { } }

                                    public static partial event Action {|RH2112:Changed|};
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a partial method whose implementing part is generated is reported on its defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-006")]
    [Requirement("SHARED-DIAG-012")]
    public async Task PartialMethodWithAGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string userPart = """
                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static partial int {|RH2112:Measure|}(string value);
                                }
                                """;

        const string generatedPart = """
                                     public static partial class E
                                     {
                                         public static partial int Measure(string value)
                                         {
                                             return value.Length;
                                         }
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/E.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial method whose defining part is generated is reported on its implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-006")]
    [Requirement("SHARED-DIAG-012")]
    public async Task PartialMethodWithAGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string userPart = """
                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static partial int {|RH2112:Measure|}(string value)
                                    {
                                        return value.Length;
                                    }
                                }
                                """;

        const string generatedPart = """
                                     public static partial class E
                                     {
                                         public static partial int Measure(string value);
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/E.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that neither part of a partial classic extension method is reported, and neither is a partial method
    /// without an accessibility modifier and without an implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-003")]
    [Requirement("RH2112-004")]
    public async Task PartialClassicExtensionMethodAndPrivatePartialMethodAreNotReported()
    {
        const string testCode = """
                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public static partial string Trimmed(this string value);

                                    public static partial string Trimmed(this string value)
                                    {
                                        return value.Trim();
                                    }

                                    static partial void Hook();
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that each part of a nested partial class is reported when one part alone is static and another part alone
    /// states the accessibility
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-005")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-NESTED-002")]
    public async Task StaticAndAccessibilityOfANestedPartialClassComeFromAllItsParts()
    {
        const string testCode = """
                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public partial class {|RH2112:Limits|}
                                    {
                                    }

                                    static partial class {|RH2112:Limits|}
                                    {
                                    }

                                    partial class {|RH2112:Limits|}
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that no part of a nested partial class is reported when none of them is static, or when the static class is
    /// private
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2112-003")]
    [Requirement("RH2112-005")]
    public async Task NestedPartialClassesThatDoNotQualifyAreNotReported()
    {
        const string testCode = """
                                public static partial class E
                                {
                                    extension(string value)
                                    {
                                        public bool IsEmptyText => value.Length == 0;
                                    }

                                    public partial class Options
                                    {
                                    }

                                    partial class Options
                                    {
                                    }

                                    private partial class Cache
                                    {
                                    }

                                    static partial class Cache
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    #endregion // Tests
}