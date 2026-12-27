using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer"/>
/// </summary>
[TestClass]
public class RH8203InheritdocMustBeUsedWithInheritingClassAnalyzerTests : AnalyzerTestsBase<RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer>
{
    #region Constants

    /// <summary>
    /// Included documentation file for the partial member tests: member <c>I</c> holds an inheritdoc element, member
    /// <c>S</c> a summary
    /// </summary>
    private const string PartialMemberIncludedDocumentation = """
                                                              <doc>
                                                                  <members>
                                                                      <member name="I">
                                                                          <inheritdoc/>
                                                                      </member>
                                                                      <member name="S">
                                                                          <summary>Runs</summary>
                                                                      </member>
                                                                  </members>
                                                              </doc>
                                                              """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies a diagnostic is reported for inheritdoc on a standalone class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyDiagnosticForStandaloneInheritdoc()
    {
        const string source = """
                              namespace TestNamespace;

                              /// {|#0:<inheritdoc/>|}
                              internal class TestClass
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that implicit interface implementations may use inheritdoc
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyNoDiagnosticForImplicitInterfaceImplementation()
    {
        const string source = """
                              namespace TestNamespace;

                              internal interface ITest
                              {
                                  /// <summary>
                                  /// Does work.
                                  /// </summary>
                                  void Execute();
                              }

                              internal class TestClass : ITest
                              {
                                  /// <inheritdoc/>
                                  public void Execute()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a diagnostic is reported for inheritdoc on an operator that inherits nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyDiagnosticForOperatorInheritdocNotInheriting()
    {
        const string source = """
                              namespace TestNamespace;

                              internal readonly struct Money
                              {
                                  /// {|#0:<inheritdoc/>|}
                                  public static Money operator +(Money left, Money right) => left;
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for inheritdoc on a conversion operator that inherits nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyDiagnosticForConversionOperatorInheritdocNotInheriting()
    {
        const string source = """
                              namespace TestNamespace;

                              internal readonly struct Money
                              {
                                  public int Amount => 0;

                                  /// {|#0:<inheritdoc/>|}
                                  public static implicit operator int(Money value) => value.Amount;
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an operator implicitly implementing a static abstract interface operator may use inheritdoc
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyNoDiagnosticForImplicitInterfaceOperatorImplementation()
    {
        const string source = """
                              namespace TestNamespace;

                              internal interface IAddable<T> where T : IAddable<T>
                              {
                                  /// <summary>Adds two values.</summary>
                                  static abstract T operator +(T left, T right);
                              }

                              internal readonly struct Money : IAddable<Money>
                              {
                                  /// <inheritdoc/>
                                  public static Money operator +(Money left, Money right) => left;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that inheritdoc nested in remarks is ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyNoDiagnosticForInheritdocNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <remarks><inheritdoc/></remarks>
                              internal class TestClass
                              {
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              /// {|#0:<inheritdoc/>|}
                              internal class TestClass
                              {
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: inheritdoc without cref is reported on a constructor without a matching base constructor, a member that neither overrides nor implements, a field, a type without a base list, an enum, a delegate, and an operator, while an explicit static abstract operator implementation is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifySpecificationExampleReportsInheritdocOnDeclarationsThatInheritNothing()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  public B(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  public virtual void Run()
                                  {
                                  }
                              }

                              /// <inheritdoc/>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(int value)
                                      : base(value)
                                  {
                                  }

                                  /// {|#0:<inheritdoc/>|}
                                  public D(string text)
                                      : base(0)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public override void Run()
                                  {
                                  }

                                  /// {|#1:<inheritdoc/>|}
                                  public void Stop()
                                  {
                                  }

                                  /// <inheritdoc cref="Run"/>
                                  public void Restart()
                                  {
                                  }

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  /// <remarks>
                                  /// <inheritdoc/>
                                  /// </remarks>
                                  public void Pause()
                                  {
                                  }

                                  /// {|#2:<inheritdoc/>|}
                                  public int Count;
                              }

                              /// {|#3:<inheritdoc/>|}
                              public class Standalone
                              {
                              }

                              /// <inheritdoc/>
                              public class Resource : IDisposable
                              {
                                  /// <inheritdoc/>
                                  public void Dispose()
                                  {
                                  }
                              }

                              /// {|#4:<inheritdoc/>|}
                              public enum E
                              {
                              }

                              /// {|#5:<inheritdoc/>|}
                              public delegate void Handler();

                              /// <summary>
                              /// Addition
                              /// </summary>
                              /// <typeparam name="T">Operand</typeparam>
                              public interface IAdd<T>
                                  where T : IAdd<T>
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>
                                  /// <param name="left">Left</param>
                                  /// <param name="right">Right</param>
                                  /// <returns>Sum</returns>
                                  static abstract T operator +(T left, T right);
                              }

                              /// <summary>
                              /// Value
                              /// </summary>
                              public class V : IAdd<V>
                              {
                                  /// <inheritdoc/>
                                  static V IAdd<V>.operator +(V left, V right) => left;

                                  /// {|#6:<inheritdoc/>|}
                                  public static V operator -(V left, V right) => left;
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies the specification example: an inheritdoc element in a later documentation comment is reported on the name of the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifySpecificationExampleReportsLaterCommentOnName()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public void {|#0:Run|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: an inheritdoc element brought in by an include element is reported on the this keyword of an indexer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifySpecificationExampleReportsIncludedInheritdocOnIndexerKeyword()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public int {|#0:this|}[int index] => 0;
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="I">
                                                 <inheritdoc/>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", documentation)),
                     Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies an inheritdoc element in a later documentation comment is reported on the first variable of a field, the variable of a field-like event, the operator token, and the operator keyword of a conversion operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyDiagnosticIsOnNameOfDeclarationsDocumentedByLaterComment()
    {
        const string source = """
                              using System;

                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <summary>Count</summary>

                                  /// <inheritdoc/>
                                  public int {|#0:a|}, b;

                                  /// <summary>Raised</summary>

                                  /// <inheritdoc/>
                                  public event EventHandler {|#1:E1|};

                                  /// <summary>Adds</summary>

                                  /// <inheritdoc/>
                                  public static C operator {|#2:+|}(C left, C right) => left;

                                  /// <summary>Converts</summary>

                                  /// <inheritdoc/>
                                  public static implicit {|#3:operator|} int(C value) => 0;
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies inheritdoc on a destructor and on a static constructor is reported, while it is not on the parameterless constructor of a class without a base list or of a struct
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyDiagnosticForDestructorAndStaticConstructor()
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <inheritdoc/>
                                  public C()
                                  {
                                  }

                                  /// {|#0:<inheritdoc/>|}
                                  static C()
                                  {
                                  }

                                  /// {|#1:<inheritdoc/>|}
                                  ~C()
                                  {
                                  }
                              }

                              /// <summary>Value</summary>
                              public struct S
                              {
                                  /// <inheritdoc/>
                                  public S()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies inheritdoc is not reported on struct, interface, record, and record struct declarations with a base list, on an explicit conversion operator implementation, or on a property and an event that implement interface members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyNoDiagnosticForTypesWithBaseListAndInheritingMembers()
    {
        const string source = """
                              using System;

                              /// <summary>Convertible</summary>
                              /// <typeparam name="T">Type</typeparam>
                              public interface IConvert<T>
                                  where T : IConvert<T>
                              {
                                  /// <summary>Converts</summary>
                                  /// <param name="value">Value</param>
                                  /// <returns>Number</returns>
                                  static abstract explicit operator int(T value);
                              }

                              /// <summary>Notifier</summary>
                              public interface INotifier
                              {
                                  /// <summary>Count</summary>
                                  int Count { get; }

                                  /// <summary>Raised</summary>
                                  event EventHandler Changed;
                              }

                              /// <inheritdoc/>
                              public struct S : IDisposable
                              {
                                  /// <inheritdoc/>
                                  public void Dispose()
                                  {
                                  }
                              }

                              /// <inheritdoc/>
                              public interface IDerived : INotifier
                              {
                              }

                              /// <inheritdoc/>
                              public record R : INotifier
                              {
                                  /// <inheritdoc/>
                                  public int Count => 0;

                                  /// <inheritdoc/>
                                  public event EventHandler Changed;
                              }

                              /// <inheritdoc/>
                              public record struct Q : IConvert<Q>
                              {
                                  /// <inheritdoc/>
                                  static explicit IConvert<Q>.operator int(Q value) => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies an inheritdoc element with a cref attribute in included content is not reported, while one without cref is reported on the method name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyIncludedInheritdocWithCrefIsNotReported()
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="R"]/*'/>
                                  public void Run()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public void {|#0:Stop|}()
                                  {
                                  }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="R">
                                                 <inheritdoc cref="C"/>
                                             </member>
                                             <member name="I">
                                                 <inheritdoc/>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", documentation)),
                     Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a field-like event that declares several events and carries inheritdoc is
    /// reported when one of its events implements nothing, whatever the position of that event
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifySpecificationExampleFieldLikeEventWithEventInheritingNothingIsReported()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Notifier
                              /// </summary>
                              public interface INotifier
                              {
                                  /// <summary>
                                  /// First
                                  /// </summary>
                                  event EventHandler First;

                                  /// <summary>
                                  /// Second
                                  /// </summary>
                                  event EventHandler Second;
                              }

                              /// <summary>
                              /// Notifier
                              /// </summary>
                              public class Notifier : INotifier
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public event EventHandler First, Fourth;

                                  /// {|RH8203:<inheritdoc/>|}
                                  public event EventHandler Fifth, Second;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a field-like event whose events all implement interface events is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyFieldLikeEventWhoseEventsAllImplementIsNotReported()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Notifier
                              /// </summary>
                              public interface INotifier
                              {
                                  /// <summary>
                                  /// First
                                  /// </summary>
                                  event EventHandler First;

                                  /// <summary>
                                  /// Second
                                  /// </summary>
                                  event EventHandler Second;
                              }

                              /// <summary>
                              /// Notifier
                              /// </summary>
                              public class Notifier : INotifier
                              {
                                  /// <inheritdoc/>
                                  public event EventHandler First, Second;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of a partial method: neither part of a member that implements an interface
    /// member is reported, both parts of a member that inherits nothing are, and of a member that inherits nothing with
    /// inheritdoc only on its implementing part, only that part is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifySpecificationExamplePartialMethodIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  void M();
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <inheritdoc/>
                                  public partial void M();

                                  /// <inheritdoc/>
                                  public partial void M()
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial void N();

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial void N()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void O();

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial void O()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the parts of a partial property are judged part by part, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyPartialPropertyIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  int P { get; }
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <inheritdoc/>
                                  public partial int P { get; }

                                  /// <inheritdoc/>
                                  public partial int P => 0;

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial int Q { get; }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial int Q => 0;

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial int R { get; }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial int R => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the parts of a partial indexer are judged part by part, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyPartialIndexerIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="index">Index</param>
                                  int this[int index] { get; }
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <inheritdoc/>
                                  public partial int this[int index] { get; }

                                  /// <inheritdoc/>
                                  public partial int this[int index] => index;

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial int this[string key] { get; }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial int this[string key] => 0;

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  /// <param name="key">Key</param>
                                  public partial int this[long key] { get; }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial int this[long key] => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the parts of a partial event, whose defining part is a field-like event, are judged part by part, as
    /// for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyPartialEventIsJudgedPartByPart()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Raised
                                  /// </summary>
                                  event EventHandler E;
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <inheritdoc/>
                                  public partial event EventHandler E;

                                  /// <inheritdoc/>
                                  public partial event EventHandler E
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial event EventHandler F;

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial event EventHandler F
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial event EventHandler G;

                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial event EventHandler G
                                  {
                                      add { }
                                      remove { }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a partial method that inherits nothing, with inheritdoc only on its defining part, is reported on that
    /// part alone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyPartialMethodWithInheritdocOnlyOnDefiningPartIsReportedThere()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial void O();

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void O()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that neither part of a partial method declared override is reported when both carry inheritdoc
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyOverridingPartialMethodWithInheritdocOnBothPartsIsNotReported()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public abstract class B
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  public abstract void M();
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : B
                              {
                                  /// <inheritdoc/>
                                  public override partial void M();

                                  /// <inheritdoc/>
                                  public override partial void M()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the parts of a partial method implementing an interface member, declared in two documents, are not
    /// reported when both carry inheritdoc
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyPartialMethodImplementingInterfaceMemberAcrossDocumentsIsNotReported()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  void M();
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <inheritdoc/>
                                  public partial void M();
                              }
                              """;
        const string otherSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public partial class C
                                   {
                                       /// <inheritdoc/>
                                       public partial void M()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, test => test.TestState.Sources.Add(("/0/Test1.cs", otherSource)));
    }

    /// <summary>
    /// Verifies that an inheritdoc element in a later documentation comment of a part of a partial method is considered
    /// for that part alone and reported on its name: neither part of a member that implements an interface member is
    /// reported, both parts of a member that inherits nothing are, and of a member with the later comment on one part only,
    /// only that part is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyInheritdocInLaterCommentOfPartialMethodPartIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  void M();
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void M();

                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void M()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void {|RH8203:N|}();

                                  /// <summary>
                                  /// Stops
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void {|RH8203:N|}()
                                  {
                                  }

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  public partial void O();

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void {|RH8203:O|}()
                                  {
                                  }

                                  /// <summary>
                                  /// Resumes
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void {|RH8203:P|}();

                                  /// <summary>
                                  /// Resumes
                                  /// </summary>
                                  public partial void P()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an inheritdoc element in a later documentation comment of a part of a partial property is considered
    /// for that part alone and reported on its name, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyInheritdocInLaterCommentOfPartialPropertyPartIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  int M { get; }
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int M { get; }

                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int M => 0;

                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:N|} { get; }

                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:N|} => 0;

                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  public partial int O { get; }

                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:O|} => 0;

                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:P|} { get; }

                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  public partial int P => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an inheritdoc element in a later documentation comment of a part of a partial indexer is considered
    /// for that part alone and reported on its this keyword, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyInheritdocInLaterCommentOfPartialIndexerPartIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="index">Index</param>
                                  int this[int index] { get; }
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <summary>
                                  /// Item
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int this[int index] { get; }

                                  /// <summary>
                                  /// Item
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int this[int index] => index;

                                  /// <summary>
                                  /// Item
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:this|}[string key] { get; }

                                  /// <summary>
                                  /// Item
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:this|}[string key] => 0;

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  public partial int this[long key] { get; }

                                  /// <summary>
                                  /// Item
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:this|}[long key] => 0;

                                  /// <summary>
                                  /// Item
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial int {|RH8203:this|}[short key] { get; }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  public partial int this[short key] => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an inheritdoc element in a later documentation comment of a part of a partial event, whose defining
    /// part is a field-like event, is considered for that part alone and reported on its name, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyInheritdocInLaterCommentOfPartialEventPartIsJudgedPartByPart()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Raised
                                  /// </summary>
                                  event EventHandler M;
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <summary>
                                  /// Raised
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial event EventHandler M;

                                  /// <summary>
                                  /// Raised
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial event EventHandler M
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <summary>
                                  /// Raised
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial event EventHandler {|RH8203:N|};

                                  /// <summary>
                                  /// Raised
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial event EventHandler {|RH8203:N|}
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <summary>
                                  /// Raised
                                  /// </summary>
                                  public partial event EventHandler O;

                                  /// <summary>
                                  /// Raised
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial event EventHandler {|RH8203:O|}
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <summary>
                                  /// Raised
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial event EventHandler {|RH8203:P|};

                                  /// <summary>
                                  /// Raised
                                  /// </summary>
                                  public partial event EventHandler P
                                  {
                                      add { }
                                      remove { }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an inheritdoc element that an include element brings into a part of a partial method is considered
    /// for that part alone and reported on its name: neither part of a member that implements an interface member is
    /// reported, both parts of a member that inherits nothing are, and of a member with the include element on one part
    /// only, only that part is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyIncludedInheritdocOfPartialMethodPartIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  void M();
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void M();

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void M()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void {|RH8203:N|}();

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void {|RH8203:N|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial void O();

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void {|RH8203:O|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void {|RH8203:P|}();

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial void P()
                                  {
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", PartialMemberIncludedDocumentation)));
    }

    /// <summary>
    /// Verifies that an inheritdoc element that an include element brings into a part of a partial property is considered
    /// for that part alone and reported on its name, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyIncludedInheritdocOfPartialPropertyPartIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  int M { get; }
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int M { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int M => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:N|} { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:N|} => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial int O { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:O|} => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:P|} { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial int P => 0;
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", PartialMemberIncludedDocumentation)));
    }

    /// <summary>
    /// Verifies that an inheritdoc element that an include element brings into a part of a partial indexer is considered
    /// for that part alone and reported on its this keyword, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyIncludedInheritdocOfPartialIndexerPartIsJudgedPartByPart()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="index">Index</param>
                                  int this[int index] { get; }
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int this[int index] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int this[int index] => index;

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:this|}[string key] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:this|}[string key] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial int this[long key] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:this|}[long key] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial int {|RH8203:this|}[short key] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial int this[short key] => 0;
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", PartialMemberIncludedDocumentation)));
    }

    /// <summary>
    /// Verifies that an inheritdoc element that an include element brings into a part of a partial event, whose defining
    /// part is a field-like event, is considered for that part alone and reported on its name, as for a partial method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyIncludedInheritdocOfPartialEventPartIsJudgedPartByPart()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Raised
                                  /// </summary>
                                  event EventHandler M;
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial event EventHandler M;

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial event EventHandler M
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial event EventHandler {|RH8203:N|};

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial event EventHandler {|RH8203:N|}
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial event EventHandler O;

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial event EventHandler {|RH8203:O|}
                                  {
                                      add { }
                                      remove { }
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial event EventHandler {|RH8203:P|};

                                  /// <include file='docs.xml' path='doc/members/member[@name="S"]/*'/>
                                  public partial event EventHandler P
                                  {
                                      add { }
                                      remove { }
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", PartialMemberIncludedDocumentation)));
    }

    /// <summary>
    /// Verifies that an inheritdoc element with a cref attribute in a later documentation comment of a part of a partial
    /// method is not reported, on either part, while an inheritdoc element without a cref attribute in a later comment of
    /// the other part still is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyInheritdocWithCrefInLaterCommentOfPartialMethodPartIsNotReported()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <inheritdoc cref="C"/>
                                  public partial void M();

                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <inheritdoc cref="C"/>
                                  public partial void M()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>

                                  /// <inheritdoc cref="C"/>
                                  public partial void N();

                                  /// <summary>
                                  /// Stops
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void {|RH8203:N|}()
                                  {
                                  }

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>

                                  /// <inheritdoc/>
                                  public partial void {|RH8203:P|}();

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>

                                  /// <inheritdoc cref="C"/>
                                  public partial void P()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an inheritdoc element with a cref attribute that an include element brings into a part of a partial
    /// method is not reported, on either part, while an included inheritdoc element without a cref attribute on the other
    /// part still is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyIncludedInheritdocWithCrefOfPartialMethodPartIsNotReported()
    {
        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="I">
                                                 <inheritdoc/>
                                             </member>
                                             <member name="R">
                                                 <inheritdoc cref="C"/>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="R"]/*'/>
                                  public partial void M();

                                  /// <include file='docs.xml' path='doc/members/member[@name="R"]/*'/>
                                  public partial void M()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="R"]/*'/>
                                  public partial void N();

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void {|RH8203:N|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
                                  public partial void {|RH8203:P|}();

                                  /// <include file='docs.xml' path='doc/members/member[@name="R"]/*'/>
                                  public partial void P()
                                  {
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", documentation)));
    }

    /// <summary>
    /// Characterizes the input of a partial method implementing an interface member without documentation on either part:
    /// nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyUndocumentedPartialMethodImplementingInterfaceMemberIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  /// <summary>Does it.</summary>
                                  void M();
                              }

                              partial class C : I
                              {
                                  public partial void M();
                              }

                              partial class C
                              {
                                  public partial void M() { }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a diagnostic is reported for <c>&lt;inheritdoc/&gt;</c> on a union without a base list, and none on a
    /// union whose base list names an interface
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyDiagnosticForInheritdocOnUnionWithoutBaseList()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface IShape
                              {
                              }

                              /// {|#0:<inheritdoc/>|}
                              public union Shape(int, string);

                              /// <inheritdoc/>
                              public union Named(int, string) : IShape;
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for <c>&lt;inheritdoc/&gt;</c> on a private union without a base list, nested
    /// in a class, and with a body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyDiagnosticForInheritdocOnNestedUnionWithBodyWithoutBaseList()
    {
        const string source = """
                              /// <summary>
                              /// Outer
                              /// </summary>
                              public class Outer
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  private union Inner(int, string)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostic is reported for <c>&lt;inheritdoc cref="..."/&gt;</c> on a union, with or without a base
    /// list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyNoDiagnosticForInheritdocWithCrefOnUnion()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface IShape
                              {
                              }

                              /// <inheritdoc cref="IShape"/>
                              public union Shape(int, string);

                              /// <inheritdoc cref="IShape"/>
                              public union Named(int, string) : IShape;
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostic is reported and no exception is thrown under the default documentation mode for
    /// <c>&lt;inheritdoc/&gt;</c> on a union without a base list whose documentation comment holds a
    /// <c>&lt;param&gt;</c> or a <c>&lt;paramref&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsParameterElement()
    {
        const string source = """
                              /// <inheritdoc/>
                              /// <param name="Circle">Circle</param>
                              public union Shape(int, string);

                              /// <summary>
                              /// Holder <paramref name="x"/>
                              /// </summary>
                              /// <inheritdoc/>
                              public union Holder(int, string);
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies no diagnostic is reported under the parse documentation mode for <c>&lt;inheritdoc/&gt;</c> on a union
    /// without a base list whose documentation comment holds a <c>&lt;param&gt;</c> or a <c>&lt;paramref&gt;</c>
    /// element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsParameterElementInParseMode()
    {
        const string source = """
                              /// <inheritdoc/>
                              /// <param name="Circle">Circle</param>
                              public union Shape(int, string);

                              /// <summary>
                              /// Holder <paramref name="x"/>
                              /// </summary>
                              /// <inheritdoc/>
                              public union Holder(int, string);
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
    }

    /// <summary>
    /// Verifies no diagnostic is reported for <c>&lt;inheritdoc/&gt;</c> on a private union without a base list when a
    /// later documentation comment holds the <c>&lt;param&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnUnionWhoseLaterDocumentationCommentHoldsParamElement()
    {
        const string source = """
                              /// <summary>
                              /// Outer
                              /// </summary>
                              public class Outer
                              {
                                  /// <inheritdoc/>

                                  /// <param name="x">X</param>
                                  private union Inner(int, string)
                                  {
                                  }
                              }
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies <c>&lt;inheritdoc/&gt;</c> is still reported on a union without a base list whose documentation holds
    /// other elements but no <c>&lt;param&gt;</c> or <c>&lt;paramref&gt;</c> element, and on a member in the body of a
    /// union whose documentation holds a <c>&lt;param&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyDiagnosticForInheritdocOnUnionWithoutParameterElementAndInBodyOfRefusedUnion()
    {
        const string source = """
                              /// {|RH8203:<inheritdoc/>|}
                              /// <remarks>See <typeparamref name="T"/></remarks>
                              public union Shape<T>(T, string);

                              /// <summary>
                              /// Holder
                              /// </summary>
                              /// <param name="x">X</param>
                              public union Holder(int, string)
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public union Inner(int, string);
                              }
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies no diagnostic is reported and no exception is thrown under the default documentation mode for
    /// <c>&lt;inheritdoc/&gt;</c> on a partial union without a base list whose second part's documentation comment
    /// holds a <c>&lt;param&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnPartialUnionWhoseOtherPartHoldsParamElement()
    {
        const string source = """
                              /// <inheritdoc/>
                              public partial union Shape(int, string);

                              /// <param name="Circle">Circle</param>
                              public partial union Shape;
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostic is reported for <c>&lt;inheritdoc/&gt;</c> on a partial union without a base list
    /// declared in two files when the part in the other file holds a <c>&lt;paramref&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnPartialUnionWhosePartInAnotherFileHoldsParamrefElement()
    {
        const string source = """
                              /// <inheritdoc/>
                              public partial union Shape(int, string);
                              """;

        const string otherPart = """
                                 /// <remarks>See <paramref name="x"/></remarks>
                                 public partial union Shape;
                                 """;

        await Verify(source,
                     test => test.TestState.Sources.Add(("/0/Test1.cs", otherPart)));
    }

    /// <summary>
    /// Verifies no diagnostic is reported for the SHARED-DOC-019 example whose parameter elements are written with
    /// tag names in another letter case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCase()
    {
        const string source = """
                              /// <Param name="Circle">Circle</Param>
                              public union Shape(int, string);

                              /// <inheritdoc/>
                              /// <summary>
                              /// Holder <PARAMREF name="x"/>
                              /// </summary>
                              public union Holder(int, string);

                              /// <summary>
                              /// Result
                              /// </summary>
                              /// <typeparam name="T">T</typeparam>
                              /// <pAram name="x">X</pAram>
                              public union Result<T>(T, string);
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies no diagnostic is reported for the SHARED-DOC-019 example whose parameter elements are written with
    /// tag names in another letter case under the parse documentation mode
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCaseInParseMode()
    {
        const string source = """
                              /// <Param name="Circle">Circle</Param>
                              public union Shape(int, string);

                              /// <inheritdoc/>
                              /// <summary>
                              /// Holder <PARAMREF name="x"/>
                              /// </summary>
                              public union Holder(int, string);

                              /// <summary>
                              /// Result
                              /// </summary>
                              /// <typeparam name="T">T</typeparam>
                              /// <pAram name="x">X</pAram>
                              public union Result<T>(T, string);
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
    }

    /// <summary>
    /// Verifies no diagnostic is reported for <c>&lt;inheritdoc/&gt;</c> on a union without a base list whose documentation
    /// comment holds a <c>&lt;Param&gt;</c> element in another letter case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsParamElementInAnotherLetterCase()
    {
        const string source = """
                              /// <inheritdoc/>
                              /// <Param name="Circle">Circle</Param>
                              public union Shape(int, string);
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies no diagnostic is reported for <c>&lt;inheritdoc/&gt;</c> on a partial union whose part in another file
    /// holds a <c>&lt;Param&gt;</c> element in another letter case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnPartialUnionWhosePartInAnotherFileHoldsParamElementInAnotherLetterCase()
    {
        const string source = """
                              /// <inheritdoc/>
                              public partial union Shape(int, string);
                              """;

        const string otherPart = """
                                 /// <Param name="Circle">Circle</Param>
                                 public partial union Shape;
                                 """;

        await Verify(source,
                     test => test.TestState.Sources.Add(("/0/Test1.cs", otherPart)));
    }

    /// <summary>
    /// Verifies <c>&lt;inheritdoc/&gt;</c> on a union without a base list is reported when its documentation comment holds
    /// an element whose tag name only starts with <c>Param</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsElementNamedParameter()
    {
        const string source = """
                              /// {|RH8203:<inheritdoc/>|}
                              /// <Parameter name="Circle">Circle</Parameter>
                              public union Shape(int, string);
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies <c>&lt;inheritdoc/&gt;</c> is not reported and no exception is thrown under the default documentation
    /// mode on a union declaration without the <c>partial</c> modifier when the documentation comment of its partial
    /// declaration in another file holds a <c>&lt;param&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElement()
    {
        const string source = """
                              /// <inheritdoc/>
                              public union Shape;
                              """;

        const string otherDeclaration = """
                                        /// <param name="Circle">Circle</param>
                                        public partial union Shape(int, string);
                                        """;

        await Verify(source,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherDeclaration));
                         UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics(test);
                     });
    }

    /// <summary>
    /// Verifies <c>&lt;inheritdoc/&gt;</c> is not reported and no exception is thrown under the documentation mode
    /// Parse on a union declaration without the <c>partial</c> modifier when the documentation comment of its partial
    /// declaration in another file holds a <c>&lt;param&gt;</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyNoDiagnosticForInheritdocOnUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElementInParseMode()
    {
        const string source = """
                              /// <inheritdoc/>
                              public union Shape;
                              """;

        const string otherDeclaration = """
                                        /// <param name="Circle">Circle</param>
                                        public partial union Shape(int, string);
                                        """;

        await Verify(source,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherDeclaration));
                         test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject);
                     },
                     DiagnosticResult.CompilerError("CS0260").WithSpan(2, 14, 2, 19).WithArguments("Shape"));
    }

    /// <summary>
    /// Verifies an inheritdoc element is not reported on an enum member and an extension block, unlike on the enum
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-001")]
    public async Task VerifyNoDiagnosticForInheritdocOnEnumMemberAndExtensionBlock()
    {
        const string source = """
                              /// {|#0:<inheritdoc/>|}
                              public enum Color
                              {
                                  /// <inheritdoc/>
                                  Red
                              }

                              public static class Extensions
                              {
                                  /// <inheritdoc/>
                                  extension(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: an element in another letter case, one with a prefix, and one in front of an
    /// ordinary comment are not reported, and one behind an ordinary comment and one in a malformed comment are
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    [Requirement("SHARED-DOC-023")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleOnlyTheInheritdocThatCountsIsReported(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <INHERITDOC/>
                                  public void Run()
                                  {
                                  }

                                  /// <x:inheritdoc xmlns:x="urn:x"/>
                                  public void Stop()
                                  {
                                  }

                                  /// <inheritdoc/>
                                  // Ordinary comment
                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  public void Pause()
                                  {
                                  }

                                  /// <remarks>
                                  /// Dropped
                                  /// </remarks>
                                  // Ordinary comment
                                  /// {|RH8203:<inheritdoc/>|}
                                  public void Resume()
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public void Close()
                                  {
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    #endregion // Tests
}