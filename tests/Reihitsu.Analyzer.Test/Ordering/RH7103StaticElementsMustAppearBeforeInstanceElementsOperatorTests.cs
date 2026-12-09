using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for <see cref="RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer"/> and <see cref="RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider"/>
/// on operators and conversion operators, which are instance members exactly when they are declared without <c>static</c>
/// </summary>
[TestClass]
public class RH7103StaticElementsMustAppearBeforeInstanceElementsOperatorTests : BatchCodeFixTestsBase<RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer, RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying the class example of RH7103-002: a static <c>+</c> and a static <c>++</c> after an instance <c>+=</c> are
    /// both reported, because every operator is of one kind whatever its token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorsAfterAnInstanceCompoundAssignmentOperatorAreReported()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public void operator +=(int x) { V += x; }

                                  public static C operator {|RH7103:+|}(C a, int x) => a;

                                  public static C operator {|RH7103:++|}(C a) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that the fix moves both static operators of the class example of RH7103-002 in front of the instance
    /// <c>+=</c>, in their written order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-006")]
    [Requirement("RH7103-008")]
    public async Task StaticOperatorsAfterAnInstanceCompoundAssignmentOperatorAreMovedInTheirWrittenOrder()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public void operator +=(int x) { V += x; }

                                  public static C operator {|RH7103:+|}(C a, int x) => a;

                                  public static C operator {|RH7103:++|}(C a) => a;
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       public int V;

                                       public static C operator +(C a, int x) => a;

                                       public static C operator ++(C a) => a;

                                       public void operator +=(int x) { V += x; }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifying the struct example of RH7103-002: a static operator after an instance increment operator is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterAnInstanceIncrementOperatorOfAStructIsReported()
    {
        const string source = """
                              public struct S
                              {
                                  public int V;

                                  public void operator ++() { V++; }

                                  public static S operator {|RH7103:+|}(S a, S b) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the interface example of RH7103-002: a <c>static abstract</c> operator after an abstract instance
    /// operator is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticAbstractOperatorAfterAnInstanceOperatorOfAnInterfaceIsReported()
    {
        const string source = """
                              public interface I<T>
                                  where T : I<T>
                              {
                                  void operator +=(int x);

                                  static abstract T operator {|RH7103:+|}(T a, int x);
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the explicit interface implementation example of RH7103-002: a static explicit implementation of an
    /// operator after an instance explicit implementation of an operator is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    [Requirement("RH7103-003")]
    public async Task StaticExplicitOperatorImplementationAfterAnInstanceOneIsReported()
    {
        const string source = """
                              public interface I<T>
                                  where T : I<T>
                              {
                                  void operator +=(int x);

                                  static abstract T operator {|RH7103:+|}(T a, int x);
                              }

                              public class C : I<C>
                              {
                                  void I<C>.operator +=(int x)
                                  {
                                  }

                                  static C I<C>.operator {|RH7103:+|}(C a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the other side of the accessibility boundary for operators: a public static operator after an instance
    /// explicit interface implementation of an operator is in another accessibility group and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-003")]
    public async Task PublicStaticOperatorAfterAnInstanceExplicitOperatorImplementationIsNotReported()
    {
        const string source = """
                              public interface I<T>
                                  where T : I<T>
                              {
                                  void operator +=(int x);
                              }

                              public class C : I<C>
                              {
                                  void I<C>.operator +=(int x)
                                  {
                                  }

                                  public static C operator +(C a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the explicit implementation of increment and decrement operators: a static explicit <c>--</c> after an
    /// instance explicit <c>++</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    [Requirement("RH7103-003")]
    public async Task StaticExplicitDecrementImplementationAfterAnInstanceExplicitIncrementImplementationIsReported()
    {
        const string source = """
                              public interface I<T>
                                  where T : I<T>
                              {
                                  void operator ++();

                                  static abstract T operator {|RH7103:--|}(T a);
                              }

                              public class C : I<C>
                              {
                                  void I<C>.operator ++()
                                  {
                                  }

                                  static C I<C>.operator {|RH7103:--|}(C a) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the CS0558 example of RH7103-002: an operator that C# requires to be <c>static</c>, written without it,
    /// counts as an instance member, so the static operator after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterABinaryOperatorWithoutStaticIsReported()
    {
        const string source = """
                              public class C
                              {
                                  public C operator {|CS0558:-|}(C a, C b) => a;

                                  public static C operator {|RH7103:+|}(C a, C b) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that the fix moves the static operator of the CS0558 example in front of the operator without
    /// <c>static</c>, and that the fixed code keeps the compiler error and nothing else
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-006")]
    public async Task StaticOperatorIsMovedInFrontOfABinaryOperatorWithoutStatic()
    {
        const string source = """
                              public class C
                              {
                                  public C operator {|CS0558:-|}(C a, C b) => a;

                                  public static C operator {|RH7103:+|}(C a, C b) => a;
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       public static C operator +(C a, C b) => a;

                                       public C operator {|CS0558:-|}(C a, C b) => a;
                                   }
                                   """;

        await Verify(source, fixedSource, test => test.FixedState.MarkupHandling = MarkupMode.Allow);
    }

    /// <summary>
    /// Verifying a conversion operator without <c>static</c> (CS0558): it counts as an instance member, so the static
    /// conversion operator after it is reported on its <c>operator</c> keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    [Requirement("RH7103-005")]
    public async Task StaticConversionOperatorAfterAConversionOperatorWithoutStaticIsReported()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public implicit operator {|CS0558:int|}(C c) => c.V;

                                  public static explicit {|RH7103:operator|} long(C c) => c.V;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that the fix moves the static conversion operator in front of the conversion operator without
    /// <c>static</c>, and that the fixed code keeps the compiler error and nothing else
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-006")]
    public async Task StaticConversionOperatorIsMovedInFrontOfAConversionOperatorWithoutStatic()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public implicit operator {|CS0558:int|}(C c) => c.V;

                                  public static explicit {|RH7103:operator|} long(C c) => c.V;
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       public int V;

                                       public static explicit operator long(C c) => c.V;

                                       public implicit operator {|CS0558:int|}(C c) => c.V;
                                   }
                                   """;

        await Verify(source, fixedSource, test => test.FixedState.MarkupHandling = MarkupMode.Allow);
    }

    /// <summary>
    /// Verifying the negative example of RH7103-002: a static operator in front of the instance operator, and a static
    /// method and a static conversion operator after it, which are other kinds, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorInFrontOfTheInstanceOperatorAndOtherKindsAfterItAreNotReported()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public static C operator +(C a, int x) => a;

                                  public void operator +=(int x) { V += x; }

                                  public static C Create() => new C();

                                  public static implicit operator int(C c) => c.V;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the other side of the kind boundary: a static operator after an instance method is of another kind and
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterAnInstanceMethodIsNotReported()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public void Run()
                                  {
                                  }

                                  public static C operator +(C a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying a record: static <c>checked</c> and unchecked decrement operators after instance increment operators
    /// are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-001")]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorsAfterInstanceOperatorsOfARecordAreReported()
    {
        const string source = """
                              public record R
                              {
                                  public int V;

                                  public void operator checked ++() { V = checked(V + 1); }

                                  public void operator ++() { V++; }

                                  public static R operator checked {|RH7103:--|}(R a) => a;

                                  public static R operator {|RH7103:--|}(R a) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying a record struct: a static <c>&gt;&gt;&gt;</c> after an instance <c>&gt;&gt;&gt;=</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-001")]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterAnInstanceOperatorOfARecordStructIsReported()
    {
        const string source = """
                              public record struct R(int X)
                              {
                                  public void operator >>>=(int x) { }

                                  public static R operator {|RH7103:>>>|}(R a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying a union: a static decrement operator after an instance increment operator is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-001")]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterAnInstanceOperatorOfAUnionIsReported()
    {
        const string source = """
                              union U(int, string)
                              {
                                  public void operator ++() { }

                                  public static U operator {|RH7103:--|}(U a) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the same token on both sides: a static <c>++</c> after an instance <c>++</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticIncrementOperatorAfterAnInstanceIncrementOperatorIsReported()
    {
        const string source = """
                              public class C
                              {
                                  public void operator ++() { }

                                  public static C operator {|RH7103:++|}(C a) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying instance operators with further modifiers: abstract, virtual, override, and sealed override operators are
    /// instance members, so the static operator after them is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterAbstractVirtualAndOverrideInstanceOperatorsIsReported()
    {
        const string source = """
                              public abstract class B
                              {
                                  public abstract void operator +=(int x);

                                  public virtual void operator -=(int x) { }

                                  public static B operator {|RH7103:+|}(B a, int x) => a;
                              }

                              public class D : B
                              {
                                  public override void operator +=(int x) { }

                                  public sealed override void operator -=(int x) { }

                                  public static D operator {|RH7103:-|}(D a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying a readonly instance operator of a struct: the static operator after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorAfterAReadonlyInstanceOperatorOfAStructIsReported()
    {
        const string source = """
                              public struct S
                              {
                                  public readonly void operator +=(int x) { }

                                  public static S operator {|RH7103:+|}(S a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying an extern instance operator: the static extern operator after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    public async Task StaticExternOperatorAfterAnExternInstanceOperatorIsReported()
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public extern void operator +=(int x);

                                  public static extern C operator {|RH7103:+|}(C a, int x);
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying an interface instance operator with a default body: the static operator after it is reported, both being
    /// public without an accessibility modifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-002")]
    [Requirement("RH7103-003")]
    public async Task StaticOperatorAfterAnInterfaceInstanceOperatorWithADefaultBodyIsReported()
    {
        const string source = """
                              public interface I
                              {
                                  void operator +=(int x) { }

                                  static I operator {|RH7103:+|}(I a, int x) => a;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying a <c>static</c> that a conditional directive puts into the modifier list of an operator: in a build without
    /// <c>DEBUG</c> the operator is static and reported without a fix; in a build with <c>DEBUG</c> it is an instance
    /// operator (CS0558) and nothing is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7103-001")]
    [Requirement("RH7103-002")]
    public async Task StaticOperatorWhoseStaticModifierAnIfSplitsIsReportedWithoutFix(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public void operator +=(int x) { V += x; }

                                  public
                              #if !DEBUG
                                      static
                              #endif
                                      C operator {|RH7103:+|}(C a, int x) => a;
                              }
                              """;

        const string debugSource = """
                                   public class C
                                   {
                                       public int V;

                                       public void operator +=(int x) { V += x; }

                                       public
                                   #if !DEBUG
                                           static
                                   #endif
                                           C operator {|CS0558:+|}(C a, int x) => a;
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
        await VerifyWithPreprocessorSymbols(ConvertEndOfLine(debugSource, endOfLine), "DEBUG");
    }

    /// <summary>
    /// Verifying the operator example of RH7103-006: the static operator moves in front of the instance operator, under
    /// LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7103-006")]
    public async Task StaticOperatorIsMovedInFrontOfTheFirstInstanceOperator(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  public int V;

                                  public void operator +=(int x) { V += x; }

                                  public static C operator {|RH7103:+|}(C a, int x) => a;
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       public int V;

                                       public static C operator +(C a, int x) => a;

                                       public void operator +=(int x) { V += x; }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the operator example of RH7103-010: in an extension block, the static operator moves in front of the
    /// instance operator of the block, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7103-010")]
    public async Task StaticOperatorOfAnExtensionBlockIsMovedInFrontOfTheInstanceOperator(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  public int V;
                              }

                              public static class E
                              {
                                  extension(C c)
                                  {
                                      public void operator +=(int x) { c.V += x; }

                                      public static C operator {|RH7103:+|}(C a, int x) => a;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       public int V;
                                   }

                                   public static class E
                                   {
                                       extension(C c)
                                       {
                                           public static C operator +(C a, int x) => a;

                                           public void operator +=(int x) { c.V += x; }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying an extension block with an increment operator: a static decrement operator after the instance increment
    /// operator of the block is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7103-010")]
    public async Task StaticOperatorAfterAnInstanceIncrementOperatorOfAnExtensionBlockIsReported()
    {
        const string source = """
                              public class C
                              {
                                  public int V;
                              }

                              public static class E
                              {
                                  extension(C c)
                                  {
                                      public void operator ++() { c.V++; }

                                      public static C operator {|RH7103:--|}(C a) => a;
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    [TestMethod]
    [Requirement("RH7103-008")]
    public override async Task FixAllCorrectsEveryDiagnostic()
    {
        await base.FixAllCorrectsEveryDiagnostic();
    }

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class C
                                {
                                    public int V;

                                    public void operator checked +=(int x) { V = checked(V + x); }

                                    public void operator +=(int x) { V += x; }

                                    public static C operator checked {|#0:+|}(C a, int x) => a;

                                    public static C operator {|#1:+|}(C a, int x) => a;
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     public int V;

                                     public static C operator checked +(C a, int x) => a;

                                     public static C operator +(C a, int x) => a;

                                     public void operator checked +=(int x) { V = checked(V + x); }

                                     public void operator +=(int x) { V += x; }
                                 }
                                 """;

        // The checked Fix All example of RH7103-008: both static operators move in front of the first instance operator, in their written order
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.DiagnosticId, MessageFormat, 2),
                                  test => test.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}