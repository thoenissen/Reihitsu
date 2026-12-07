using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for the members of an extension block in <see cref="RH7110MembersMustBeOrderedByAccessibilityAnalyzer"/>:
/// the members of a block are compared with each other, and not with the members of the containing type or of another
/// block
/// </summary>
[TestClass]
public class RH7110MembersMustBeOrderedByAccessibilityExtensionBlockTests : AnalyzerTestsBase<RH7110MembersMustBeOrderedByAccessibilityAnalyzer>
{
    #region Members of one block

    /// <summary>
    /// Verifies the first specification example: after a method without a modifier, the internal and the public method
    /// of the same block are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task MethodsAfterAMethodWithoutModifierInAnExtensionBlockAreReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      int Twice() => value * 2;

                                      internal int {|RH7110:Thrice|}() => value * 3;

                                      public int {|RH7110:Half|}() => value / 2;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the extension-block example of SHARED-ORDACC-002: a method without a modifier is private, so the private
    /// method after it is not reported and the public method is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    [Requirement("RH7110-006")]
    public async Task MethodWithoutModifierInAnExtensionBlockIsPrivate()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      int Twice() => value * 2;

                                      private int Thrice() => value * 3;

                                      public int {|RH7110:Half|}() => value / 2;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the members of a block in accessibility order are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task MethodsInAccessibilityOrderInAnExtensionBlockAreNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Half() => value / 2;

                                      internal int Thrice() => value * 3;

                                      int Twice() => value * 2;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a public indexer after a private indexer of the same block is reported on its <c>this</c> keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task PublicIndexerAfterPrivateIndexerInAnExtensionBlockIsReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      private int this[int i] => value + i;

                                      public int {|RH7110:this|}[string s] => value + s.Length;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a public property after a private property of the same block is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task PublicPropertyAfterPrivatePropertyInAnExtensionBlockIsReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      private int Doubled => value * 2;

                                      public int {|RH7110:Tripled|} => value * 3;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a member of a block is compared only with members of its own kind: a public property after a
    /// private method is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task PublicPropertyAfterPrivateMethodInAnExtensionBlockIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;

                                      public int Tripled => value * 3;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a static and an instance member of a block are compared alike: a public static method after a
    /// private instance method is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task PublicStaticMethodAfterPrivateInstanceMethodInAnExtensionBlockIsReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;

                                      public static int {|RH7110:Zero|}() => 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Members of one block

    #region Block boundaries

    /// <summary>
    /// Verifies the second specification example: members in two blocks, and a member of the containing type, are not
    /// compared with each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task MembersOfTwoExtensionBlocksAndOfTheContainingTypeAreNotCompared()
    {
        const string source = """
                              public static class E
                              {
                                  private static int Seed() => 1;

                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;
                                  }

                                  extension(int value)
                                  {
                                      public int Thrice() => value * 3;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a public static method of a block is not compared with a private static method of the containing
    /// type in front of the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task PublicMethodOfAnExtensionBlockAfterAPrivateMethodOfTheContainingTypeIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  private static int Seed() => 1;

                                  extension(int value)
                                  {
                                      public static int Zero() => 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a public method of the containing type after a block with a private method is not compared with the
    /// block's method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task PublicMethodOfTheContainingTypeAfterAnExtensionBlockWithAPrivateMethodIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;
                                  }

                                  public static int One() => 1;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the blocks in two parts of a partial class are not compared with each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-006")]
    public async Task ExtensionBlocksInTwoPartsOfAPartialClassAreNotCompared()
    {
        const string source = """
                              public static partial class E
                              {
                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;
                                  }
                              }

                              public static partial class E
                              {
                                  extension(int value)
                                  {
                                      public int Thrice() => value * 3;
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Block boundaries

    #region Regions

    /// <summary>
    /// Verifies the specification example of SHARED-ORDER-004: each top-level region of a block is checked on its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7110-003")]
    [Requirement("RH7110-006")]
    public async Task MembersInTwoTopLevelRegionsOfAnExtensionBlockAreNotCompared()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      #region Instance

                                      private int Twice() => value * 2;

                                      #endregion

                                      #region Shared

                                      public static int Zero() => 0;

                                      public int Thrice() => value * 3;

                                      #endregion
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of the SHARED-ORDER-004 example: without the two regions, both public methods after the
    /// private method of the block are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7110-006")]
    public async Task MembersOfAnExtensionBlockWithoutRegionsAreCompared()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;

                                      public static int {|RH7110:Zero|}() => 0;

                                      public int {|RH7110:Thrice|}() => value * 3;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a region of the containing type around the whole block does not split the block's members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7110-006")]
    public async Task RegionOfTheContainingTypeAroundTheExtensionBlockDoesNotSplitItsMembers()
    {
        const string source = """
                              public static class E
                              {
                                  #region Extensions

                                  extension(int value)
                                  {
                                      private int Twice() => value * 2;

                                      public int {|RH7110:Thrice|}() => value * 3;
                                  }

                                  #endregion
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a member in a region nested in a top-level region of the block is compared with the rest of that
    /// top-level region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7110-006")]
    public async Task MemberInANestedRegionOfAnExtensionBlockIsComparedWithItsTopLevelRegion()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      #region Members

                                      private int Twice() => value * 2;

                                      #region Public

                                      public int {|RH7110:Thrice|}() => value * 3;

                                      #endregion

                                      #endregion
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a region inside a block does not split the members of the containing type: the public nested type
    /// after the block is still compared with the private nested type in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    public async Task RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType()
    {
        const string source = """
                              public static class E
                              {
                                  private class Cache
                                  {
                                  }

                                  extension(int value)
                                  {
                                      #region Members

                                      public int Twice() => value * 2;

                                      #endregion
                                  }

                                  public class {|RH7110:Options|}
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Regions
}