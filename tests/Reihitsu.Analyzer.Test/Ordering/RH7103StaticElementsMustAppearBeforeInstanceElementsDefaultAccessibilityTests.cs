using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for the accessibility groups of <see cref="RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer"/>
/// and <see cref="RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider"/>: members without an accessibility
/// modifier, static constructors, explicit interface implementations, extension blocks, and partial types
/// </summary>
[TestClass]
public class RH7103StaticElementsMustAppearBeforeInstanceElementsDefaultAccessibilityTests : BatchCodeFixTestsBase<RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer, RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider>
{
    #region Stated accessibility

    /// <summary>
    /// Verifies the specification example: <c>internal protected</c> and <c>protected internal</c> are one group, so the
    /// static field is reported and moved in front of the instance field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-001")]
    public async Task CompoundAccessibilityWrittenInEitherKeywordOrderIsOneGroup()
    {
        const string source = """
                              class C
                              {
                                  internal protected int A;
                                  protected internal static int {|RH7103:B|};
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       protected internal static int B;
                                       internal protected int A;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    #endregion // Stated accessibility

    #region Default accessibility

    /// <summary>
    /// Verifies the class part of the specification example: a field without a modifier is private, so a private static
    /// field after it is reported and moved in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    [Requirement("RH7103-003")]
    public async Task PrivateStaticFieldAfterFieldWithoutModifierInAClassIsReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  int _a;
                                  private static int {|RH7103:_b|};
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       private static int _b;
                                       int _a;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the interface part of the specification example: a method without a modifier is public in an interface,
    /// so a public static method after it is reported and moved in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    [Requirement("RH7103-003")]
    public async Task PublicStaticMethodAfterMethodWithoutModifierInAnInterfaceIsReportedAndFixed()
    {
        const string source = """
                              interface I
                              {
                                  void Run();

                                  public static void {|RH7103:Create|}()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   interface I
                                   {
                                       public static void Create()
                                       {
                                       }

                                       void Run();
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a field without a modifier is private in every class-like declaration, so a private static field
    /// after it is reported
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
    public async Task PrivateStaticFieldAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration(string declarationKeyword)
    {
        var source = $$"""
                       {{declarationKeyword}} C
                       {
                           int _a;
                           private static int {|RH7103:_b|};
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a method without a modifier is private in a union, so a private static method after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateStaticMethodAfterMethodWithoutModifierInAUnionIsReported()
    {
        const string source = """
                              union U(int, string)
                              {
                                  int Get() => 1;

                                  private static int {|RH7103:Create|}() => 2;
                              }
                              """;

        var unionSupport = await UnionSupport.GetReferenceAsync();

        await Verify(source, test => test.TestState.AdditionalReferences.Add(unionSupport));
    }

    /// <summary>
    /// Verifies the other side of the default in a class: a field without a modifier is private, so a public static field
    /// after it is not compared with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    [Requirement("RH7103-003")]
    public async Task PublicStaticFieldAfterFieldWithoutModifierInAClassIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  int _a;
                                  public static int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of the default in an interface: a method without a modifier is public, so a private static
    /// method after it is not compared with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    [Requirement("RH7103-003")]
    public async Task PrivateStaticMethodAfterMethodWithoutModifierInAnInterfaceIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  void Run();

                                  private static void Helper()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the default is decided by the type that directly contains the member: a method without a modifier
    /// of a class nested in an interface is private, so a private static method after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateStaticMethodAfterMethodWithoutModifierOfAClassNestedInAnInterfaceIsReported()
    {
        const string source = """
                              interface I
                              {
                                  class N
                                  {
                                      void Run()
                                      {
                                      }

                                      private static void {|RH7103:Create|}()
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of "directly contains": a method without a modifier of a class nested in an interface is
    /// not public, so a public static method after it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicStaticMethodAfterMethodWithoutModifierOfAClassNestedInAnInterfaceIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  class N
                                  {
                                      void Run()
                                      {
                                      }

                                      public static void Create()
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: a <c>partial</c> method without a modifier is private, so a private static
    /// method after it is reported and moved in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateStaticMethodAfterPartialMethodWithoutModifierIsReportedAndFixed()
    {
        const string source = """
                              partial class C
                              {
                                  partial void Log();

                                  private static void {|RH7103:Create|}()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   partial class C
                                   {
                                       private static void Create()
                                       {
                                       }

                                       partial void Log();
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of RH7103-003: fields without a modifier are private, so <c>_b</c> and <c>_d</c>
    /// are reported, and Fix All moves both in front of <c>_a</c> in their written order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-003")]
    [Requirement("RH7103-008")]
    public async Task FixAllMovesStaticFieldsWithAndWithoutModifierInFrontOfTheFirstPrivateInstanceField()
    {
        const string source = """
                              public class C
                              {
                                  int _a;
                                  private static int {|RH7103:_b|};
                                  private int _c;
                                  static int {|RH7103:_d|};
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       private static int _b;
                                       static int _d;
                                       int _a;
                                       private int _c;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of RH7103-006: the first instance member of the group states <c>private</c>
    /// and the moved field states no accessibility, so the field moves in front of <c>_x</c>, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7103-006")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task FixMovesAStaticFieldWithoutModifierInFrontOfTheFirstPrivateInstanceField(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  private int _x;
                                  int _a;
                                  static int {|RH7103:_b|};
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       static int _b;
                                       private int _x;
                                       int _a;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of RH7103-006 with a moved field that states <c>private</c>: the first instance member of
    /// the group has no modifier, so the field moves in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-006")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task FixMovesAPrivateStaticFieldInFrontOfTheFirstInstanceFieldWithoutModifier()
    {
        const string source = """
                              public class C
                              {
                                  int _x;
                                  private int _a;
                                  private static int {|RH7103:_b|};
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       private static int _b;
                                       int _x;
                                       private int _a;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that an accessibility modifier the analyzed build excludes counts as absent: without <c>DEBUG</c>, the
    /// instance field is private, so the private static field is reported, and the move across the conditional group is
    /// withheld; with <c>DEBUG</c>, the instance field is public, and nothing is reported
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
                                  int _a;
                                  private static int {|RH7103:_b|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyWithPreprocessorSymbols(RemoveMarkup(source), "DEBUG");
    }

    #endregion // Default accessibility

    #region Static constructor ordering

    /// <summary>
    /// Verifies the specification example of RH7103-009: a static constructor after a public and a private instance
    /// constructor is reported and moved in front of the first of them, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7103-009")]
    [Requirement("RH7103-001")]
    [Requirement("SHARED-ORDACC-003")]
    public async Task StaticConstructorAfterInstanceConstructorsOfAnyAccessibilityIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  public C()
                                  {
                                  }

                                  private C(int value)
                                  {
                                  }

                                  static {|RH7103:C|}()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       static C()
                                       {
                                       }

                                       public C()
                                       {
                                       }

                                       private C(int value)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a static constructor after a single instance constructor is reported and moved, whatever the
    /// accessibility of the instance constructor, a constructor without a modifier included
    /// </summary>
    /// <param name="accessibility">Accessibility modifiers of the instance constructor, with a trailing space, or empty</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public ")]
    [DataRow("internal ")]
    [DataRow("protected internal ")]
    [DataRow("protected ")]
    [DataRow("private protected ")]
    [DataRow("private ")]
    [DataRow("")]
    [Requirement("RH7103-009")]
    public async Task StaticConstructorAfterAnInstanceConstructorOfEachAccessibilityIsReportedAndFixed(string accessibility)
    {
        var source = $$"""
                       public class C
                       {
                           {{accessibility}}C()
                           {
                           }

                           static {|RH7103:C|}()
                           {
                           }
                       }
                       """;

        var fixedSource = $$"""
                            public class C
                            {
                                static C()
                                {
                                }

                                {{accessibility}}C()
                                {
                                }
                            }
                            """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the static constructor moves in front of the first instance constructor of its region, which here
    /// states <c>private</c>, not in front of the first public or the first constructor without a modifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-009")]
    public async Task FixMovesTheStaticConstructorInFrontOfTheFirstInstanceConstructor()
    {
        const string source = """
                              public class C
                              {
                                  private C(int value)
                                  {
                                  }

                                  C(string value)
                                  {
                                  }

                                  public C()
                                  {
                                  }

                                  static {|RH7103:C|}()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       static C()
                                       {
                                       }

                                       private C(int value)
                                       {
                                       }

                                       C(string value)
                                       {
                                       }

                                       public C()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of RH7103-009: a static constructor in front of every instance constructor is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-009")]
    public async Task StaticConstructorInFrontOfEveryInstanceConstructorIsNotReported()
    {
        const string source = """
                              public class C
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
    /// Verifies that a static constructor is compared only with the instance constructors of its own top-level region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-009")]
    public async Task StaticConstructorIsNotComparedWithAnInstanceConstructorOfAnotherRegion()
    {
        const string source = """
                              public class C
                              {
                                  #region Instance

                                  public C()
                                  {
                                  }

                                  #endregion

                                  #region Type

                                  static C()
                                  {
                                  }

                                  #endregion
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of the region boundary: a static constructor after an instance constructor of the same
    /// top-level region is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-009")]
    public async Task StaticConstructorAfterAnInstanceConstructorOfTheSameRegionIsReported()
    {
        const string source = """
                              public class C
                              {
                                  #region Constructors

                                  internal C()
                                  {
                                  }

                                  static {|RH7103:C|}()
                                  {
                                  }

                                  #endregion
                              }
                              """;

        await Verify(source);
    }

    #endregion // Static constructor ordering

    #region Explicit interface implementations

    /// <summary>
    /// Verifies the specification example: an explicit interface implementation is compared with neither a public method
    /// nor a private static method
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
    /// Verifies the specification example: a static explicit interface implementation after an instance explicit
    /// interface implementation is reported, and moved in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-004")]
    public async Task StaticExplicitImplementationAfterInstanceExplicitImplementationIsReportedAndFixed()
    {
        const string source = """
                              interface I
                              {
                                  void M();
                              }

                              interface J
                              {
                                  static abstract void S();
                              }

                              class C : I, J
                              {
                                  void I.M()
                                  {
                                  }

                                  static void J.{|RH7103:S|}()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   interface I
                                   {
                                       void M();
                                   }

                                   interface J
                                   {
                                       static abstract void S();
                                   }

                                   class C : I, J
                                   {
                                       static void J.S()
                                       {
                                       }

                                       void I.M()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of RH7103-003: the static explicit implementation is compared with the instance
    /// explicit implementation and not with the private method in front of it, so the fix moves it in front of the
    /// explicit implementation only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-003")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task FixMovesAStaticExplicitImplementationInFrontOfTheFirstExplicitImplementation()
    {
        const string source = """
                              interface I
                              {
                                  void M();
                              }

                              interface J
                              {
                                  static abstract void S();
                              }

                              class C : I, J
                              {
                                  void Run()
                                  {
                                  }

                                  void I.M()
                                  {
                                  }

                                  static void J.{|RH7103:S|}()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   interface I
                                   {
                                       void M();
                                   }

                                   interface J
                                   {
                                       static abstract void S();
                                   }

                                   class C : I, J
                                   {
                                       void Run()
                                       {
                                       }

                                       static void J.S()
                                       {
                                       }

                                       void I.M()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the change-document example: a static method without a modifier after an explicit interface
    /// implementation is private, and the explicit implementation is in a group of its own, so nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-004")]
    [Requirement("RH7103-003")]
    public async Task StaticMethodWithoutModifierAfterExplicitImplementationIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  void M();
                              }

                              class C : I
                              {
                                  void I.M()
                                  {
                                  }

                                  static void N()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a static explicit interface implementation is compared neither with a private nor with a public
    /// instance method in front of it
    /// </summary>
    /// <param name="accessibility">Accessibility modifiers of the instance method, with a trailing space, or empty</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public ")]
    [DataRow("private ")]
    [DataRow("")]
    [Requirement("SHARED-ORDACC-004")]
    public async Task StaticExplicitImplementationAfterInstanceMethodIsNotReported(string accessibility)
    {
        var source = $$"""
                       interface J
                       {
                           static abstract void S();
                       }

                       class C : J
                       {
                           {{accessibility}}void Run()
                           {
                           }

                           static void J.S()
                           {
                           }
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit property implementation is not compared with a static property without a modifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-004")]
    public async Task StaticPropertyAfterExplicitPropertyImplementationIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  int P { get; }
                              }

                              class C : I
                              {
                                  int I.P => 0;

                                  static int Q => 0;

                                  private static int R => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an explicit event implementation is not compared with a static event without a modifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-004")]
    public async Task StaticEventAfterExplicitEventImplementationIsNotReported()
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

                                  static event Action F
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

    #endregion // Explicit interface implementations

    #region Extension blocks

    /// <summary>
    /// Verifies the specification example: neither the nested types after an extension block nor the block itself is
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-005")]
    [Requirement("RH7103-003")]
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
    /// Verifies the change-document example: a static nested type without a modifier directly after an extension block is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-005")]
    public async Task StaticNestedTypeWithoutModifierAfterAnExtensionBlockIsNotReported()
    {
        const string source = """
                              public static class E
                              {
                                  extension(string s)
                                  {
                                      public bool IsEmptyText => s.Length == 0;
                                  }

                                  static class Cache
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an extension block is skipped as a fix target: a static nested type after a private instance nested
    /// type is reported, and moves in front of the instance nested type, not in front of the extension block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-005")]
    [Requirement("RH7103-006")]
    public async Task FixMovesAStaticNestedTypeInFrontOfTheInstanceNestedTypeBehindAnExtensionBlock()
    {
        const string source = """
                              public static class E
                              {
                                  extension(string s)
                                  {
                                      public bool IsEmptyText => s.Length == 0;
                                  }

                                  class Options
                                  {
                                  }

                                  static class {|RH7103:Cache|}
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public static class E
                                   {
                                       extension(string s)
                                       {
                                           public bool IsEmptyText => s.Length == 0;
                                       }

                                       static class Cache
                                       {
                                       }

                                       class Options
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    #endregion // Extension blocks

    #region Partial types

    /// <summary>
    /// Verifies the specification example: <c>N</c> is public through its other part, and neither <c>M</c> nor <c>S</c>
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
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
    /// Verifies the specification example: a single-part <c>partial</c> type without a modifier is not compared either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    public async Task StaticNestedTypeAfterASinglePartPartialTypeWithoutModifierIsNotReported()
    {
        const string source = """
                              public class C
                              {
                                  partial class N
                                  {
                                  }

                                  static class S
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a static <c>partial</c> type without a modifier is not reported after a private instance nested type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    public async Task StaticPartialTypeWithoutModifierAfterAnInstanceNestedTypeIsNotReported()
    {
        const string source = """
                              public class C
                              {
                                  class N
                                  {
                                  }

                                  static partial class S
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example on the other side: a nested type without the <c>partial</c> modifier and without
    /// an accessibility modifier is private, so a private static nested type after it is reported and moved
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateStaticNestedTypeAfterANonPartialNestedTypeWithoutModifierIsReportedAndFixed()
    {
        const string source = """
                              public class C
                              {
                                  class N
                                  {
                                  }

                                  private static class {|RH7103:S|}
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       private static class S
                                       {
                                       }

                                       class N
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> type that states an accessibility counts with it, so a static nested type of the
    /// same accessibility after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    public async Task StaticNestedTypeAfterAPartialTypeThatStatesItsAccessibilityIsReported()
    {
        const string source = """
                              public class C
                              {
                                  private partial class N
                                  {
                                  }

                                  static class {|RH7103:S|}
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> type without a modifier is skipped as a fix target: the static nested type moves in
    /// front of the first private instance nested type behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-006")]
    [Requirement("RH7103-006")]
    public async Task FixMovesAStaticNestedTypeInFrontOfTheInstanceNestedTypeBehindAPartialTypeWithoutModifier()
    {
        const string source = """
                              public class C
                              {
                                  partial class N
                                  {
                                  }

                                  class M
                                  {
                                  }

                                  static class {|RH7103:S|}
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       partial class N
                                       {
                                       }

                                       static class S
                                       {
                                       }

                                       class M
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    #endregion // Partial types

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;
                                    private static int {|#0:_b|};
                                }

                                interface I
                                {
                                    void Run();

                                    public static void {|#1:Create|}()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     private static int _b;
                                     int _a;
                                 }

                                 interface I
                                 {
                                     public static void Create()
                                     {
                                     }

                                     void Run();
                                 }
                                 """;

        // Verifying that Fix All corrects the class and the interface part of the SHARED-ORDACC-002 example in one document
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}