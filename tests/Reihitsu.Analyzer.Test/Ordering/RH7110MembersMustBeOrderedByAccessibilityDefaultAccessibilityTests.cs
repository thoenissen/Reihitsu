using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for the accessibility groups of <see cref="RH7110MembersMustBeOrderedByAccessibilityAnalyzer"/>: members
/// without an accessibility modifier, static constructors, explicit interface implementations, extension blocks, and
/// partial types
/// </summary>
[TestClass]
public class RH7110MembersMustBeOrderedByAccessibilityDefaultAccessibilityTests : AnalyzerTestsBase<RH7110MembersMustBeOrderedByAccessibilityAnalyzer>
{
    #region Default accessibility

    /// <summary>
    /// Verifies the specification example: a member without a modifier is private in a class and public in an interface
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task MembersAfterMembersWithoutModifierInAClassAndAnInterfaceAreReported()
    {
        const string source = """
                              class C
                              {
                                  int _a;
                                  public int {|RH7110:B|};
                              }

                              interface I
                              {
                                  private void Helper()
                                  {
                                  }

                                  void {|RH7110:Run|}();
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of the specification example: a public field in front of a field without a modifier in a
    /// class, and a method without a modifier in front of a private method in an interface, are in order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task MembersWithoutModifierInTheirDefaultPlaceAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  public int B;
                                  int _a;
                              }

                              interface I
                              {
                                  void Run();

                                  private void Helper()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of "directly" contains: a method of the interface is public, and a method of
    /// the class nested in the interface is private
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task DefaultAccessibilityIsDecidedByTheDirectlyContainingType()
    {
        const string source = """
                              interface I
                              {
                                  private void Helper()
                                  {
                                  }

                                  void {|RH7110:Run|}();

                                  class N
                                  {
                                      private void Helper()
                                      {
                                      }

                                      void Run()
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a public method after a method without a modifier of a class nested in an interface is reported,
    /// since the method without a modifier is private
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicMethodAfterMethodWithoutModifierOfAClassNestedInAnInterfaceIsReported()
    {
        const string source = """
                              interface I
                              {
                                  class N
                                  {
                                      void Run()
                                      {
                                      }

                                      public void {|RH7110:Start|}()
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a field without a modifier is private in every class-like declaration, so a public field after it is
    /// reported
    /// </summary>
    /// <param name="declarationKeyword">Keyword of the containing declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class")]
    [DataRow("struct")]
    [DataRow("record")]
    [DataRow("record class")]
    [DataRow("record struct")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicFieldAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration(string declarationKeyword)
    {
        var source = $$"""
                       {{declarationKeyword}} C
                       {
                           int _a;
                           public int {|RH7110:B|};
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a method without a modifier is private in a union, so a public method after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicMethodAfterMethodWithoutModifierInAUnionIsReported()
    {
        const string source = """
                              union U(int, string)
                              {
                                  int A() => 1;

                                  public int {|RH7110:B|}() => 2;
                              }
                              """;

        var unionSupport = await UnionSupport.GetReferenceAsync();

        await Verify(source, test => test.TestState.AdditionalReferences.Add(unionSupport));
    }

    /// <summary>
    /// Verifies the specification example of SHARED-ORDACC-002: a <c>partial</c> method without a modifier is private, so
    /// a public method after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicMethodAfterPartialMethodWithoutModifierIsReported()
    {
        const string source = """
                              partial class C
                              {
                                  partial void Log();

                                  public void {|RH7110:Run|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an accessibility modifier the analyzed build excludes counts as absent: without <c>DEBUG</c>, the
    /// method is private, so the public method after it is reported; with <c>DEBUG</c>, both are public
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task AccessibilityModifierInAnExcludedBranchCountsAsAbsent()
    {
        const string source = """
                              public class C
                              {
                              #if DEBUG
                                  public
                              #endif
                                  void Helper()
                                  {
                                  }

                                  public void {|RH7110:Run|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
        await VerifyWithPreprocessorSymbols(source.Replace("{|RH7110:Run|}", "Run"), "DEBUG");
    }

    #endregion // Default accessibility

    #region Static constructor ordering

    /// <summary>
    /// Verifies the specification example of SHARED-ORDACC-003: the static constructor is not compared with the public
    /// instance constructor after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-003")]
    [Requirement("RH7110-005")]
    public async Task PublicConstructorAfterStaticConstructorIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  static C()
                                  {
                                  }

                                  public C()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a static constructor after a private instance constructor is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    public async Task StaticConstructorAfterPrivateConstructorIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  private C(int value)
                                  {
                                  }

                                  static C()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of RH7110-005: instance constructors are still compared across a static constructor
    /// between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    public async Task InstanceConstructorsAreComparedAcrossAStaticConstructor()
    {
        const string source = """
                              class C
                              {
                                  private C(int value)
                                  {
                                  }

                                  static C()
                                  {
                                  }

                                  public {|RH7110:C|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Static constructor ordering

    #region Explicit interface implementations

    /// <summary>
    /// Verifies the specification example of RH7110-005: neither the static constructor nor the explicit interface
    /// implementation is compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    public async Task StaticConstructorAndExplicitImplementationAreNotCompared()
    {
        const string source = """
                              using System;

                              class C : IDisposable
                              {
                                  static C()
                                  {
                                  }

                                  public C()
                                  {
                                  }

                                  void IDisposable.Dispose()
                                  {
                                  }

                                  public void Close()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of RH7110-005 on the other side of the boundary: an implicit implementation
    /// states its accessibility and is compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    public async Task ImplicitImplementationIsCompared()
    {
        const string source = """
                              using System;

                              class C : IDisposable
                              {
                                  private void Close()
                                  {
                                  }

                                  public void {|RH7110:Dispose|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of SHARED-ORDACC-004: the explicit interface implementation is compared with
    /// neither the public method nor the private static method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-004")]
    public async Task ExplicitImplementationIsNotComparedWithMembersThatHaveAnAccessibility()
    {
        const string source = """
                              using System;

                              class C : IDisposable
                              {
                                  void IDisposable.Dispose()
                                  {
                                  }

                                  public void Close()
                                  {
                                  }

                                  private static void Log()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit interface implementation is not reported after a private member of its kind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    public async Task ExplicitImplementationAfterPrivateMethodIsNotReported()
    {
        const string source = """
                              using System;

                              class C : IDisposable
                              {
                                  private void Close()
                                  {
                                  }

                                  void IDisposable.Dispose()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit property implementation is not compared with a public property after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task PublicPropertyAfterExplicitPropertyImplementationIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  int P { get; }
                              }

                              class C : I
                              {
                                  int I.P => 0;

                                  public int Q => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit indexer implementation is not compared with a public indexer after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task PublicIndexerAfterExplicitIndexerImplementationIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  int this[int index] { get; }
                              }

                              class C : I
                              {
                                  int I.this[int index] => 0;

                                  public int this[string key] => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit event implementation is not compared with a public event after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task PublicEventAfterExplicitEventImplementationIsNotReported()
    {
        const string source = """
                              using System;

                              interface I
                              {
                                  event Action E;
                              }

                              class C : I
                              {
                                  event Action I.E
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  public event Action F
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit operator implementation is not compared with a public operator after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task PublicOperatorAfterExplicitOperatorImplementationIsNotReported()
    {
        const string source = """
                              interface I<T>
                                  where T : I<T>
                              {
                                  static abstract T operator +(T left, T right);
                              }

                              class C : I<C>
                              {
                                  static C I<C>.operator +(C left, C right) => left;

                                  public static C operator -(C left, C right) => left;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit conversion operator implementation is not compared with a public conversion operator
    /// after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-005")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task PublicConversionOperatorAfterExplicitConversionOperatorImplementationIsNotReported()
    {
        const string source = """
                              interface I<T>
                                  where T : I<T>
                              {
                                  static abstract explicit operator int(T value);
                              }

                              class C : I<C>
                              {
                                  static explicit I<C>.operator int(C value) => 0;

                                  public static explicit operator long(C value) => 0;
                              }
                              """;

        await Verify(source);
    }

    #endregion // Explicit interface implementations

    #region Extension blocks

    /// <summary>
    /// Verifies the specification example of SHARED-ORDACC-005: neither the nested types after an extension block nor the
    /// block itself is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-005")]
    [Requirement("RH7110-001")]
    public async Task NestedTypesAfterAnExtensionBlockAreNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(string s)
                                  {
                                      public bool IsEmptyText => s.Length == 0;
                                  }

                                  public class Options
                                  {
                                  }

                                  static class Cache
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an extension block after a private nested type is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-005")]
    public async Task ExtensionBlockAfterAPrivateNestedTypeIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  private class Cache
                                  {
                                  }

                                  extension(string s)
                                  {
                                      public bool IsEmptyText => s.Length == 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that nested types are still compared across an extension block between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-005")]
    public async Task NestedTypesAreComparedAcrossAnExtensionBlock()
    {
        const string source = """
                              public static class E
                              {
                                  class Cache
                                  {
                                  }

                                  extension(string s)
                                  {
                                      public bool IsEmptyText => s.Length == 0;
                                  }

                                  public class {|RH7110:Options|}
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Extension blocks

    #region Partial types

    /// <summary>
    /// Verifies the specification example of SHARED-ORDACC-006: <c>N</c> is public through its other part, and neither
    /// <c>M</c> nor <c>S</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    [Requirement("RH7110-001")]
    public async Task NestedTypesAfterAPartialTypeWithoutModifierWhoseOtherPartIsPublicAreNotReported()
    {
        const string source = """
                              public partial class Outer
                              {
                                  public partial class N
                                  {
                                  }
                              }

                              public partial class Outer
                              {
                                  partial class N
                                  {
                                  }

                                  public class M
                                  {
                                  }

                                  private static class S
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a single-part <c>partial</c> type without a modifier is not compared, so a public nested type after
    /// it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    public async Task PublicNestedTypeAfterASinglePartPartialTypeWithoutModifierIsNotReported()
    {
        const string source = """
                              public class C
                              {
                                  partial class N
                                  {
                                  }

                                  public class M
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> type without a modifier is not reported after a private nested type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    public async Task PartialTypeWithoutModifierAfterAPrivateNestedTypeIsNotReported()
    {
        const string source = """
                              public class C
                              {
                                  private class M
                                  {
                                  }

                                  partial class N
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of SHARED-ORDACC-006: a nested type without the <c>partial</c> modifier and without an
    /// accessibility modifier is private, so a public nested type after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicNestedTypeAfterANonPartialNestedTypeWithoutModifierIsReported()
    {
        const string source = """
                              public class C
                              {
                                  class N
                                  {
                                  }

                                  public class {|RH7110:M|}
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> type that states an accessibility counts with it, so a public nested type after a
    /// private partial type is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    public async Task PublicNestedTypeAfterAPartialTypeThatStatesItsAccessibilityIsReported()
    {
        const string source = """
                              public class C
                              {
                                  private partial class N
                                  {
                                  }

                                  public class {|RH7110:M|}
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Partial types
}