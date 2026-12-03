using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for the members of an extension block in <see cref="RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer"/>
/// and <see cref="RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider"/>: the members of a block are
/// compared with each other, and not with the members of the containing type or of another block
/// </summary>
[TestClass]
public class RH7103StaticElementsMustAppearBeforeInstanceElementsExtensionBlockTests : BatchCodeFixTestsBase<RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer, RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider>
{
    #region Members of one block

    /// <summary>
    /// Verifies the first specification example: a static method after an instance method of the same block is reported,
    /// and the fix moves it in front of the instance method, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7103-010")]
    public async Task StaticMethodAfterInstanceMethodInAnExtensionBlockIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;

                                      public static int {|RH7103:Zero|}() => 0;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       extension(int value)
                                       {
                                           public static int Zero() => 0;

                                           public int Twice() => value * 2;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the second specification example: a method without a modifier is private, a property is compared only
    /// with properties, and the fix corrects both diagnostics of the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task MethodWithoutModifierAndPropertyInAnExtensionBlockAreGroupedAndFixed()
    {
        const string source = """
                              public static class E
                              {
                                  extension(string text)
                                  {
                                      int Length() => text.Length;

                                      public bool IsEmptyText => text.Length == 0;

                                      private static int {|RH7103:Zero|}() => 0;

                                      public static string {|RH7103:Blank|} => "";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       extension(string text)
                                       {
                                           private static int Zero() => 0;

                                           int Length() => text.Length;

                                           public static string Blank => "";

                                           public bool IsEmptyText => text.Length == 0;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the other side of the default accessibility in a block: a method without a modifier is private, so a
    /// public static method after it lies in another group and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicStaticMethodAfterMethodWithoutModifierInAnExtensionBlockIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      int Twice() => value * 2;

                                      public static int Zero() => 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a static method in a block is compared only with members of its own kind: after an instance
    /// property it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    public async Task StaticMethodAfterInstancePropertyInAnExtensionBlockIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Doubled => value * 2;

                                      public static int Zero() => 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the fix moves the static method of a block in front of the first instance method of its group, with
    /// three members so the first, the middle, and the last member differ
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    public async Task StaticMethodMovesInFrontOfTheFirstOfTwoInstanceMethodsInAnExtensionBlock()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;

                                      public int Thrice() => value * 3;

                                      public static int {|RH7103:Zero|}() => 0;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       extension(int value)
                                       {
                                           public static int Zero() => 0;

                                           public int Twice() => value * 2;

                                           public int Thrice() => value * 3;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix moves the static method of a block in front of the first instance method of its group when
    /// a static method already stands in front of that instance method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    public async Task StaticMethodMovesBehindTheLeadingStaticMethodInAnExtensionBlock()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public static int One() => 1;

                                      public int Twice() => value * 2;

                                      public static int {|RH7103:Zero|}() => 0;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       extension(int value)
                                       {
                                           public static int One() => 1;

                                           public static int Zero() => 0;

                                           public int Twice() => value * 2;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the members of a generic extension block are compared with each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    public async Task StaticMethodAfterInstanceMethodInAGenericExtensionBlockIsReportedAndFixed()
    {
        const string source = """
                              using System.Collections.Generic;

                              public static class E
                              {
                                  extension<T>(List<T> list)
                                  {
                                      public bool IsEmpty() => list.Count == 0;

                                      public static List<T> {|RH7103:Create|}() => new();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public static class E
                                   {
                                       extension<T>(List<T> list)
                                       {
                                           public static List<T> Create() => new();

                                           public bool IsEmpty() => list.Count == 0;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the documentation comment of the moved static method of a block travels with it, and the one of the
    /// instance method stays with the instance method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    [Requirement("SHARED-ORDER-002")]
    public async Task DocumentationCommentsTravelWithTheMembersOfAnExtensionBlock()
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class E
                              {
                                  /// <summary>
                                  /// Extensions of an integer
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  extension(int value)
                                  {
                                      /// <summary>
                                      /// Doubles the value
                                      /// </summary>
                                      /// <returns>The doubled value</returns>
                                      public int Twice() => value * 2;

                                      /// <summary>
                                      /// Gets zero
                                      /// </summary>
                                      /// <returns>Zero</returns>
                                      public static int {|RH7103:Zero|}() => 0;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   /// <summary>
                                   /// Extensions
                                   /// </summary>
                                   public static class E
                                   {
                                       /// <summary>
                                       /// Extensions of an integer
                                       /// </summary>
                                       /// <param name="value">Value</param>
                                       extension(int value)
                                       {
                                           /// <summary>
                                           /// Gets zero
                                           /// </summary>
                                           /// <returns>Zero</returns>
                                           public static int Zero() => 0;

                                           /// <summary>
                                           /// Doubles the value
                                           /// </summary>
                                           /// <returns>The doubled value</returns>
                                           public int Twice() => value * 2;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    #endregion // Members of one block

    #region Block boundaries

    /// <summary>
    /// Verifies the third specification example: a static method in another block with the same receiver, and a static
    /// method of the containing type, are not compared with the instance method of the first block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    public async Task StaticMembersOutsideTheExtensionBlockOfTheInstanceMethodAreNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;
                                  }

                                  extension(int)
                                  {
                                      public static int Zero() => 0;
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
    [Requirement("RH7103-010")]
    public async Task ExtensionBlocksInTwoPartsOfAPartialClassAreNotCompared()
    {
        const string source = """
                              public static partial class E
                              {
                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;
                                  }
                              }

                              public static partial class E
                              {
                                  extension(int value)
                                  {
                                      public static int Zero() => 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a block's member and a member of the containing type are fixed in one Fix All application: the
    /// static nested type of the containing type moves across the block, and the static method of the block moves inside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    [Requirement("SHARED-ORDACC-005")]
    public async Task FixAllFixesTheContainingTypeAndTheExtensionBlockOnTheirOwn()
    {
        const string source = """
                              public static class E
                              {
                                  class Options
                                  {
                                  }

                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;

                                      public static int {|RH7103:Zero|}() => 0;
                                  }

                                  static class {|RH7103:Cache|}
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       static class Cache
                                       {
                                       }

                                       class Options
                                       {
                                       }

                                       extension(int value)
                                       {
                                           public static int Zero() => 0;

                                           public int Twice() => value * 2;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    #endregion // Block boundaries

    #region Regions

    /// <summary>
    /// Verifies the specification example: a region of the containing type around the whole block does not split the
    /// block's members, so the static method is reported and moved inside the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7103-010")]
    public async Task RegionOfTheContainingTypeAroundTheExtensionBlockDoesNotSplitItsMembers(string endOfLine)
    {
        const string source = """
                              public static class E
                              {
                                  #region Extensions

                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;

                                      public static int {|RH7103:Zero|}() => 0;
                                  }

                                  #endregion
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       #region Extensions

                                       extension(int value)
                                       {
                                           public static int Zero() => 0;

                                           public int Twice() => value * 2;
                                       }

                                       #endregion
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that each top-level region of a block is checked on its own: a static method in another region of the
    /// block than the instance method is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7103-004")]
    [Requirement("RH7103-010")]
    public async Task StaticMethodInAnotherRegionOfTheExtensionBlockIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      #region Instance

                                      public int Twice() => value * 2;

                                      #endregion

                                      #region Shared

                                      public static int Zero() => 0;

                                      #endregion
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of the block's region boundary: a static method in the same region of the block as the
    /// instance method is reported and moved within the region, when the region's opening directive stands in front of
    /// a static method that precedes the instance method and so lies outside the crossed span
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7103-004")]
    [Requirement("RH7103-010")]
    public async Task StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      #region Members

                                      public static int One() => 1;

                                      public int Twice() => value * 2;

                                      public static int {|RH7103:Zero|}() => 0;

                                      #endregion
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       extension(int value)
                                       {
                                           #region Members

                                           public static int One() => 1;

                                           public static int Zero() => 0;

                                           public int Twice() => value * 2;

                                           #endregion
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a static method in the same region of the block as the instance method is reported, and that no fix
    /// is offered when the region's opening directive stands in front of the instance method: the directive lies in the
    /// crossed span and its partner outside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7103-004")]
    [Requirement("RH7103-010")]
    public async Task StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedWithoutFixWhenTheRegionOpensInFrontOfTheTarget()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      #region Members

                                      public int Twice() => value * 2;

                                      public static int {|RH7103:Zero|}() => 0;

                                      #endregion
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a static method in a region nested in a top-level region of the block is compared with the instance
    /// method of that top-level region, and that no fix is offered because the nested region's directive would move
    /// without its partner
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("RH7103-010")]
    public async Task StaticMethodInANestedRegionOfTheExtensionBlockIsReportedWithoutFix()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      #region Members

                                      public int Twice() => value * 2;

                                      #region Factories

                                      public static int {|RH7103:Zero|}() => 0;

                                      #endregion

                                      #endregion
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    #endregion // Regions

    #region Directives

    /// <summary>
    /// Verifies that a member of excluded code between the instance and the static method of a block keeps the static
    /// method reported and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-008")]
    [Requirement("RH7103-010")]
    public async Task ConditionalMemberInTheCrossedSpanOfAnExtensionBlockWithholdsTheFix()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;

                              #if DEBUG
                                      public int Debug() => value;
                              #endif

                                      public static int {|RH7103:Zero|}() => 0;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a pragma directive in front of the static method of a block keeps it reported and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-005")]
    [Requirement("RH7103-010")]
    public async Task PragmaDirectiveInFrontOfTheStaticMethodOfAnExtensionBlockWithholdsTheFix()
    {
        const string source = """
                              public static class E
                              {
                                  extension(int value)
                                  {
                                      public int Twice() => value * 2;

                              #pragma warning disable CS0168
                                      public static int {|RH7103:Zero|}() => 0;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    #endregion // Directives

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public static class E
                                {
                                    extension(int value)
                                    {
                                        public int Twice() => value * 2;

                                        public static int {|#0:Zero|}() => 0;
                                    }

                                    extension(string text)
                                    {
                                        public int Size() => text.Length;

                                        public static string {|#1:Blank|}() => "";
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public static class E
                                 {
                                     extension(int value)
                                     {
                                         public static int Zero() => 0;

                                         public int Twice() => value * 2;
                                     }

                                     extension(string text)
                                     {
                                         public static string Blank() => "";

                                         public int Size() => text.Length;
                                     }
                                 }
                                 """;

        // Verifying that Fix All corrects two extension blocks with different receivers, each on its own
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}