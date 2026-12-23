using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Design;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2004AccessModifierMustBeDeclaredAnalyzer"/> and <see cref="RH2004AccessModifierMustBeDeclaredCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH2004AccessModifierMustBeDeclaredAnalyzerTests : BatchCodeFixTestsBase<RH2004AccessModifierMustBeDeclaredAnalyzer, RH2004AccessModifierMustBeDeclaredCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Source of a method without a modifier behind an attribute list on its own line
    /// </summary>
    private const string AttributedMethodSource = """
                                                  using System;

                                                  public class C
                                                  {
                                                      [Obsolete]
                                                      void {|#0:M|}()
                                                      {
                                                      }
                                                  }
                                                  """;

    /// <summary>
    /// Expected result of the fix applied to <see cref="AttributedMethodSource"/>
    /// </summary>
    private const string AttributedMethodFixedSource = """
                                                       using System;

                                                       public class C
                                                       {
                                                           [Obsolete]
                                                           private void M()
                                                           {
                                                           }
                                                       }
                                                       """;

    /// <summary>
    /// Source of a type behind an attribute list on its own line, and of a member with a comment line and a directive
    /// line between its attribute list and the declaration
    /// </summary>
    private const string AttributedTypeAndMemberSource = """
                                                         using System;

                                                         namespace N
                                                         {
                                                             [Serializable]
                                                             class {|#0:D|}
                                                             {
                                                                 [Obsolete]
                                                                 // note
                                                         #pragma warning disable CS0612
                                                                 static void {|#1:Run|}()
                                                                 {
                                                                 }
                                                             }
                                                         }
                                                         """;

    /// <summary>
    /// Expected result of the fix applied to <see cref="AttributedTypeAndMemberSource"/>
    /// </summary>
    private const string AttributedTypeAndMemberFixedSource = """
                                                              using System;

                                                              namespace N
                                                              {
                                                                  [Serializable]
                                                                  internal class D
                                                                  {
                                                                      [Obsolete]
                                                                      // note
                                                              #pragma warning disable CS0612
                                                                      private static void Run()
                                                                      {
                                                                      }
                                                                  }
                                                              }
                                                              """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifying that declarations without explicit accessibility trigger diagnostics and are fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-003")]
    [Requirement("RH2004-004")]
    [Requirement("RH2004-005")]
    [Requirement("RH2004-006")]
    public async Task VerifyDiagnosticsAndCodeFix()
    {
        const string testData = """
                                using System;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                class {|#0:MissingAccessClass|} : IDisposable
                                {
                                    string {|#1:field|};

                                    void {|#2:DoWork|}()
                                    {
                                    }

                                    class {|#3:NestedClass|}
                                    {
                                    }

                                    void IDisposable.Dispose()
                                    {
                                    }
                                }

                                internal interface IContract
                                {
                                    void InterfaceMethod();
                                }
                                """;

        const string resultData = """
                                  using System;

                                  namespace Reihitsu.Analyzer.Test.Design.Resources;

                                  internal class MissingAccessClass : IDisposable
                                  {
                                      private string field;

                                      private void DoWork()
                                      {
                                      }

                                      private class NestedClass
                                      {
                                      }

                                      void IDisposable.Dispose()
                                      {
                                      }
                                  }

                                  internal interface IContract
                                  {
                                      void InterfaceMethod();
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that direct interface members are exempt while a nested type and its members are analyzed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-004")]
    [Requirement("RH2004-006")]
    public async Task VerifyOnlyDirectInterfaceMembersAreExempt()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal interface IContract
                                {
                                    void InterfaceMethod();

                                    class {|#0:NestedType|}
                                    {
                                        void {|#1:NestedMethod|}()
                                        {
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources;

                                  internal interface IContract
                                  {
                                      void InterfaceMethod();

                                      public class NestedType
                                      {
                                          private void NestedMethod()
                                          {
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData.ReplaceLineEndings(System.Environment.NewLine),
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a non-partial record struct without explicit accessibility is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-006")]
    public async Task VerifyNonPartialRecordStructIsReportedAndFixed()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                record struct {|#0:Sample|};
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources;

                                  internal record struct Sample;
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a documented member keeps its XML documentation attached after the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyDocumentedMemberWithoutModifiersKeepsDocumentationAttached()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal class Sample
                                {
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    void {|#0:DoWork|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources;

                                  internal class Sample
                                  {
                                      /// <summary>
                                      /// Doc.
                                      /// </summary>
                                      private void DoWork()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that a documented member with a non-accessibility modifier keeps its XML documentation attached after the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyDocumentedMemberWithExistingModifierKeepsDocumentationAttached()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal class Sample
                                {
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    static void {|#0:DoWork|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources;

                                  internal class Sample
                                  {
                                      /// <summary>
                                      /// Doc.
                                      /// </summary>
                                      private static void DoWork()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that partial types with accessibility declared on another part are owned by RH7104
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-002")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialTypeWithAccessibilityOnAnotherPartDoesNotTriggerDiagnostic()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                public partial class Sample
                                {
                                }

                                partial class Sample
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that nested partial types are owned by RH7104
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-002")]
    public async Task VerifyNestedPartialTypeDoesNotTriggerDiagnostic()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal partial class Outer
                                {
                                    protected internal partial class Inner
                                    {
                                    }
                                }

                                internal partial class Outer
                                {
                                    partial class Inner
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that all partial type kinds are owned by RH7104
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-002")]
    public async Task VerifyPartialTypesDoNotTriggerDiagnostics()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                partial class SampleClass
                                {
                                }

                                partial struct SampleStruct
                                {
                                }

                                partial interface ISample
                                {
                                }

                                partial record SampleRecord
                                {
                                }

                                partial record struct SampleRecordStruct
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that partial methods without explicit accessibility are allowed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-002")]
    public async Task VerifyPartialMethodsWithoutModifierDoNotTriggerDiagnostics()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal partial class Sample
                                {
                                    partial void OnChanged();
                                }

                                internal partial class Sample
                                {
                                    partial void OnChanged()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying static constructors without access modifiers do not trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-003")]
    public async Task VerifyStaticConstructorsWithoutModifierDoNotTriggerDiagnostics()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal class Sample
                                {
                                    static Sample()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying a file-scoped class does not trigger diagnostics, since <see langword="file"/> is the only
    /// accessibility a file-local type can declare and an additional modifier would not compile (CS9052)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    public async Task VerifyFileScopedClassDoesNotTriggerDiagnostics()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                file class Sample
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying a file-scoped struct does not trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    public async Task VerifyFileScopedStructDoesNotTriggerDiagnostics()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                file struct Sample
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying a file-scoped interface does not trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    public async Task VerifyFileScopedInterfaceDoesNotTriggerDiagnostics()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                file interface ISample
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that type, delegate, and member declarations without an accessibility modifier are reported, and that
    /// declarations with <see langword="file"/> or another accessibility modifier are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-005")]
    public async Task VerifyDeclarationsWithoutAccessibilityModifierAreReported()
    {
        const string testData = """
                                using System;

                                delegate void {|#0:Handler|}();

                                enum {|#1:Mode|}
                                {
                                    On,
                                }

                                class {|#2:C|}
                                {
                                    int {|#3:_count|};

                                    event Action {|#4:Changed|};

                                    {|#5:C|}()
                                    {
                                    }

                                    int {|#6:Count|} { get; set; }

                                    int {|#7:this|}[int index] => index;

                                    static void {|#8:Run|}()
                                    {
                                    }

                                    struct {|#9:Nested|}
                                    {
                                    }
                                }

                                interface {|#10:I|}
                                {
                                }

                                record {|#11:R|};

                                record struct {|#12:P|};

                                file class Local
                                {
                                }

                                public class D
                                {
                                    private int _value;

                                    protected internal void M()
                                    {
                                    }

                                    internal event Action Raised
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

        await Verify(testData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 13));
    }

    /// <summary>
    /// Verifying that an operator and a conversion operator without an accessibility modifier are reported, on the
    /// operator token and on the <see langword="operator"/> keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-005")]
    [Requirement("SHARED-DIAG-007")]
    public async Task VerifyOperatorsWithoutAccessibilityModifierAreReportedOnTheirToken()
    {
        const string testData = """
                                public struct S
                                {
                                    static S operator {|#0:+|}(S a, S b) => a;

                                    static explicit {|#1:operator|} int(S value) => 0;

                                    public static S operator -(S a, S b) => a;
                                }
                                """;

        await Verify(testData,
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that every part of a partial type and both parts of a partial method are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-002")]
    public async Task VerifyPartialTypeAndPartialMethodPartsAreNotReported()
    {
        const string testData = """
                                partial class C
                                {
                                    partial void OnChanged();
                                }

                                partial class C
                                {
                                    partial void OnChanged()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a static constructor and explicit interface implementations of a method, property, indexer, and
    /// event are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-003")]
    [Requirement("SHARED-DIAG-011")]
    public async Task VerifyStaticConstructorAndExplicitInterfaceImplementationsAreNotReported()
    {
        const string testData = """
                                using System;

                                public interface IContract
                                {
                                    int Value { get; }

                                    int this[int index] { get; }

                                    event Action Changed;
                                }

                                public class C : IDisposable, IContract
                                {
                                    static C()
                                    {
                                    }

                                    void IDisposable.Dispose()
                                    {
                                    }

                                    int IContract.Value => 0;

                                    int IContract.this[int index] => index;

                                    event Action IContract.Changed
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that members declared directly in an interface are not reported, while a type and a delegate nested
    /// in it and the members of that type are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-004")]
    public async Task VerifyInterfaceMembersAreNotReportedAndNestedTypesAre()
    {
        const string testData = """
                                using System;

                                public interface I
                                {
                                    void M();

                                    int P { get; }

                                    static int Create() => 0;

                                    event Action Changed;

                                    int this[int index] { get; }

                                    class {|#0:Nested|}
                                    {
                                        void {|#1:Run|}()
                                        {
                                        }
                                    }

                                    delegate void {|#2:Callback|}();

                                    enum {|#3:Kind|}
                                    {
                                        A,
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that a field or event field with several declarators is reported once on its first declarator and an
    /// indexer on its <see langword="this"/> keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-005")]
    [Requirement("SHARED-DIAG-006")]
    [Requirement("SHARED-DIAG-007")]
    public async Task VerifyDiagnosticIsOnFirstDeclaratorAndIndexerKeyword()
    {
        const string testData = """
                                public struct S
                                {
                                    int {|#0:a|}, b;

                                    event System.Action {|#1:First|}, Second;

                                    int {|#2:this|}[int index] => index;
                                }
                                """;

        await Verify(testData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that the fix adds <see langword="internal"/> in a namespace, <see langword="public"/> for a type in an
    /// interface, and <see langword="private"/> in a class and in an extension block as the first modifier, keeping the
    /// other modifiers and the documentation comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    [Requirement("RH2004-001")]
    public async Task VerifyFixAddsDefaultAccessibilityOfEachContext()
    {
        const string testData = """
                                namespace N
                                {
                                    class {|#0:C|}
                                    {
                                        /// <summary>Runs.</summary>
                                        static void {|#1:Run|}()
                                        {
                                        }

                                        readonly int {|#2:_value|};

                                        class {|#3:Nested|}
                                        {
                                        }
                                    }

                                    interface {|#4:I|}
                                    {
                                        class {|#5:Nested|}
                                        {
                                        }
                                    }

                                    static class {|#6:Extensions|}
                                    {
                                        extension(int number)
                                        {
                                            int {|#7:Twice|}() => number * 2;
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace N
                                  {
                                      internal class C
                                      {
                                          /// <summary>Runs.</summary>
                                          private static void Run()
                                          {
                                          }

                                          private readonly int _value;

                                          private class Nested
                                          {
                                          }
                                      }

                                      internal interface I
                                      {
                                          public class Nested
                                          {
                                          }
                                      }

                                      internal static class Extensions
                                      {
                                          extension(int number)
                                          {
                                              private int Twice() => number * 2;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifying that the fix adds <see langword="private"/> to members of a struct, a record, and a record struct, and
    /// <see langword="internal"/> to a type and a delegate at file level
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixAddsPrivateInStructAndRecordsAndInternalAtFileLevel()
    {
        const string testData = """
                                delegate void {|#0:Handler|}();

                                struct {|#1:S|}
                                {
                                    int {|#2:_a|};
                                }

                                record {|#3:R|}
                                {
                                    int {|#4:_b|};
                                }

                                record struct {|#5:P|}
                                {
                                    delegate void {|#6:Callback|}();
                                }
                                """;

        const string resultData = """
                                  internal delegate void Handler();

                                  internal struct S
                                  {
                                      private int _a;
                                  }

                                  internal record R
                                  {
                                      private int _b;
                                  }

                                  internal record struct P
                                  {
                                      private delegate void Callback();
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="internal"/> to every kind of type declared directly in a file-scoped
    /// namespace, and <see langword="private"/> to a member of such a type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixAddsInternalToTypesInFileScopedNamespace()
    {
        const string testData = """
                                namespace N;

                                class {|#0:C|}
                                {
                                    int {|#1:_value|};
                                }

                                struct {|#2:S|}
                                {
                                }

                                interface {|#3:I|}
                                {
                                }

                                enum {|#4:E|}
                                {
                                }

                                record {|#5:R|};

                                record struct {|#6:P|};

                                delegate void {|#7:Handler|}();
                                """;

        const string resultData = """
                                  namespace N;

                                  internal class C
                                  {
                                      private int _value;
                                  }

                                  internal struct S
                                  {
                                  }

                                  internal interface I
                                  {
                                  }

                                  internal enum E
                                  {
                                  }

                                  internal record R;

                                  internal record struct P;

                                  internal delegate void Handler();
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies the specification example of an operator and two conversion operators in a struct: the fix adds <see
    /// langword="public"/> to each of them
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAddsPublicToOperatorAndConversionOperators(string endOfLine)
    {
        const string testData = """
                                public struct S
                                {
                                    static S operator {|RH2004:-|}(S a) => a;

                                    static implicit {|RH2004:operator|} int(S value) => 0;

                                    static explicit {|RH2004:operator|} S(int value) => default;
                                }
                                """;

        const string resultData = """
                                  public struct S
                                  {
                                      public static S operator -(S a) => a;

                                      public static implicit operator int(S value) => 0;

                                      public static explicit operator S(int value) => default;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a <see langword="checked"/> operator, an instance compound assignment
    /// operator, and an instance increment operator next to an operator that already states <see langword="public"/>:
    /// the fix adds <see langword="public"/> to the three reported ones
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAddsPublicToCheckedAndInstanceOperators(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    public static C operator -(C a) => a;

                                    static C operator checked {|RH2004:-|}(C a) => a;

                                    void operator {|RH2004:+=|}(C other)
                                    {
                                    }

                                    void operator {|RH2004:++|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  public class C
                                  {
                                      public static C operator -(C a) => a;

                                      public static C operator checked -(C a) => a;

                                      public void operator +=(C other)
                                      {
                                      }

                                      public void operator ++()
                                      {
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of an operator in an extension block with a documentation comment and an
    /// attribute list: the fix adds <see langword="public"/> behind both
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAddsPublicToExtensionBlockOperatorBehindDocumentationAndAttributes(string endOfLine)
    {
        const string testData = """
                                using System;

                                public struct S
                                {
                                }

                                public static class Extensions
                                {
                                    extension(S)
                                    {
                                        /// <summary>Adds.</summary>
                                        [Obsolete]
                                        static S operator {|RH2004:+|}(S a, S b) => a;
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public struct S
                                  {
                                  }

                                  public static class Extensions
                                  {
                                      extension(S)
                                      {
                                          /// <summary>Adds.</summary>
                                          [Obsolete]
                                          public static S operator +(S a, S b) => a;
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of an extension-block operator whose receiver type is less accessible than
    /// the operator becomes: the fix is offered and adds <see langword="public"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToExtensionOperatorWhoseReceiverIsLessAccessible()
    {
        const string testData = """
                                internal struct S
                                {
                                }

                                public static class Extensions
                                {
                                    extension(S)
                                    {
                                        static S operator {|RH2004:-|}(S a) => a;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal struct S
                                  {
                                  }

                                  public static class Extensions
                                  {
                                      extension(S)
                                      {
                                          public static S operator -(S a) => a;
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies the boundary of the specification example of a less accessible receiver: in an <see
    /// langword="internal"/> static class the receiver is not less accessible, and the fix adds <see
    /// langword="public"/> as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToExtensionOperatorWhoseReceiverIsAsAccessibleAsItsClass()
    {
        const string testData = """
                                internal struct S
                                {
                                }

                                internal static class Extensions
                                {
                                    extension(S)
                                    {
                                        static S operator {|RH2004:-|}(S a) => a;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal struct S
                                  {
                                  }

                                  internal static class Extensions
                                  {
                                      extension(S)
                                      {
                                          public static S operator -(S a) => a;
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix is offered and adds <see langword="public"/> to operators whose signatures name a less
    /// accessible type as a parameter type, as the return type of a conversion operator, and as a type argument, both
    /// for a <see langword="private"/> nested type and for an <see langword="internal"/> type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorsWhoseSignaturesNameLessAccessibleTypes()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Other
                                {
                                }

                                public class C
                                {
                                    private class P
                                    {
                                    }

                                    static C operator {|RH2004:+|}(C a, P b) => a;

                                    static C operator {|RH2004:-|}(C a, Other b) => a;

                                    static explicit {|RH2004:operator|} Other(C value) => new Other();

                                    static C operator {|RH2004:*|}(C a, List<P> b) => a;
                                }
                                """;

        const string resultData = """
                                  using System.Collections.Generic;

                                  internal class Other
                                  {
                                  }

                                  public class C
                                  {
                                      private class P
                                      {
                                      }

                                      public static C operator +(C a, P b) => a;

                                      public static C operator -(C a, Other b) => a;

                                      public static explicit operator Other(C value) => new Other();

                                      public static C operator *(C a, List<P> b) => a;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies the specification example of an operator declared directly in a block-scoped namespace: the fix adds
    /// <see langword="public"/>, not the <see langword="internal"/> of a type declared there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorInNamespace()
    {
        const string testData = """
                                namespace N
                                {
                                    static int operator {|RH2004:-|}(int a) => a;
                                }
                                """;

        const string resultData = """
                                  namespace N
                                  {
                                      public static int operator -(int a) => a;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator declared directly in a file-scoped namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorInFileScopedNamespace()
    {
        const string testData = """
                                namespace N;

                                static int operator {|RH2004:-|}(int a) => a;
                                """;

        const string resultData = """
                                  namespace N;

                                  public static int operator -(int a) => a;
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator declared at file level
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorAtFileLevel()
    {
        const string testData = """
                                static int operator {|RH2004:-|}(int a) => a;
                                """;

        const string resultData = """
                                  public static int operator -(int a) => a;
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator and a conversion operator in a record and in
    /// a record struct
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorsInRecordAndRecordStruct()
    {
        const string testData = """
                                public record R
                                {
                                    static R operator {|RH2004:-|}(R a) => a;

                                    static implicit {|RH2004:operator|} int(R value) => 0;
                                }

                                public record struct P
                                {
                                    static P operator {|RH2004:-|}(P a) => a;

                                    static explicit {|RH2004:operator|} int(P value) => 0;
                                }
                                """;

        const string resultData = """
                                  public record R
                                  {
                                      public static R operator -(R a) => a;

                                      public static implicit operator int(R value) => 0;
                                  }

                                  public record struct P
                                  {
                                      public static P operator -(P a) => a;

                                      public static explicit operator int(P value) => 0;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator and a conversion operator in a union
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorsInUnion()
    {
        const string testData = """
                                public union U(int, string)
                                {
                                    static U operator {|RH2004:-|}(U a) => a;

                                    static explicit {|RH2004:operator|} long(U value) => 0;
                                }
                                """;

        const string resultData = """
                                  public union U(int, string)
                                  {
                                      public static U operator -(U a) => a;

                                      public static explicit operator long(U value) => 0;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator of a class nested in an interface, where a
    /// nested type itself would get <see langword="public"/> by default and a member of the class <see
    /// langword="private"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorOfClassNestedInInterface()
    {
        const string testData = """
                                public interface I
                                {
                                    public class Nested
                                    {
                                        static Nested operator {|RH2004:-|}(Nested a) => a;

                                        void {|RH2004:Run|}()
                                        {
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  public interface I
                                  {
                                      public class Nested
                                      {
                                          public static Nested operator -(Nested a) => a;

                                          private void Run()
                                          {
                                          }
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator declared in a static class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToOperatorInStaticClass()
    {
        const string testData = """
                                public struct S
                                {
                                }

                                public static class C
                                {
                                    static S operator {|RH2004:-|}(S a) => a;
                                }
                                """;

        const string resultData = """
                                  public struct S
                                  {
                                  }

                                  public static class C
                                  {
                                      public static S operator -(S a) => a;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an instance compound assignment operator in an extension
    /// block with a <see langword="ref"/> receiver
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicToInstanceOperatorInExtensionBlockWithRefReceiver()
    {
        const string testData = """
                                public struct S
                                {
                                    public int Value;
                                }

                                public static class Extensions
                                {
                                    extension(ref S s)
                                    {
                                        void operator {|RH2004:+=|}(S other)
                                        {
                                            s.Value += other.Value;
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  public struct S
                                  {
                                      public int Value;
                                  }

                                  public static class Extensions
                                  {
                                      extension(ref S s)
                                      {
                                          public void operator +=(S other)
                                          {
                                              s.Value += other.Value;
                                          }
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix puts <see langword="public"/> in front of <see langword="readonly"/> on an instance
    /// increment operator of a struct
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    public async Task VerifyFixAddsPublicInFrontOfReadonlyOnInstanceIncrementOperator()
    {
        const string testData = """
                                public struct S
                                {
                                    readonly void operator {|RH2004:++|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  public struct S
                                  {
                                      public readonly void operator ++()
                                      {
                                      }
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix adds <see langword="public"/> to an operator and a conversion operator without any
    /// modifier, in front of the return type and of the <see langword="implicit"/> keyword
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAddsPublicToOperatorsWithoutAnyModifier(string endOfLine)
    {
        const string testData = """
                                public struct S
                                {
                                    S operator {|RH2004:-|}(S a) => a;

                                    implicit {|RH2004:operator|} int(S value) => 0;
                                }
                                """;

        const string resultData = """
                                  public struct S
                                  {
                                      public S operator -(S a) => a;

                                      public implicit operator int(S value) => 0;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix decides by the declaration's syntax kind: an operator and a conversion operator get <see
    /// langword="public"/>, while the methods next to them, one of them named like the metadata name of an operator,
    /// get <see langword="private"/>, also when every diagnostic of the document is fixed at once
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    [Requirement("RH2004-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAddsPublicToOperatorsAndPrivateToMethodsBesideThem(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    static C operator {|RH2004:+|}(C a, C b) => a;

                                    static C {|RH2004:op_Subtraction|}(C a, C b) => a;

                                    static implicit {|RH2004:operator|} int(C value) => 0;

                                    int {|RH2004:ToInt|}() => 0;
                                }
                                """;

        const string resultData = """
                                  public class C
                                  {
                                      public static C operator +(C a, C b) => a;

                                      private static C op_Subtraction(C a, C b) => a;

                                      public static implicit operator int(C value) => 0;

                                      private int ToInt() => 0;
                                  }
                                  """;

        await VerifyOperatorFix(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixAddsDefaultAccessibilityOfEachContext"/> with the source normalized to CRLF line
    /// endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixAddsDefaultAccessibilityOfEachContextCarriageReturnLineFeed()
    {
        const string testData = """
                                namespace N
                                {
                                    class {|#0:C|}
                                    {
                                        /// <summary>Runs.</summary>
                                        static void {|#1:Run|}()
                                        {
                                        }
                                    }

                                    interface {|#2:I|}
                                    {
                                        class {|#3:Nested|}
                                        {
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace N
                                  {
                                      internal class C
                                      {
                                          /// <summary>Runs.</summary>
                                          private static void Run()
                                          {
                                          }
                                      }

                                      internal interface I
                                      {
                                          public class Nested
                                          {
                                          }
                                      }
                                  }
                                  """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(resultData),
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the specification example of explicit interface implementations of an operator and a conversion
    /// operator: neither is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-003")]
    public async Task VerifyExplicitInterfaceOperatorAndConversionImplementationsAreNotReported()
    {
        const string testData = """
                                public interface IAdd<T>
                                    where T : IAdd<T>
                                {
                                    static abstract T operator +(T a, T b);

                                    static abstract explicit operator int(T value);
                                }

                                public struct N : IAdd<N>
                                {
                                    static N IAdd<N>.operator +(N a, N b) => a;

                                    static explicit IAdd<N>.operator int(N value) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that explicit interface implementations of a unary operator and a checked operator, with block bodies,
    /// are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-003")]
    public async Task VerifyExplicitInterfaceUnaryAndCheckedOperatorImplementationsAreNotReported()
    {
        const string testData = """
                                public interface INegate<T>
                                    where T : INegate<T>
                                {
                                    static abstract T operator -(T value);

                                    static abstract T operator +(T a, T b);

                                    static abstract T operator checked +(T a, T b);
                                }

                                public struct N : INegate<N>
                                {
                                    static N INegate<N>.operator -(N value)
                                    {
                                        return value;
                                    }

                                    static N INegate<N>.operator +(N a, N b)
                                    {
                                        return a;
                                    }

                                    static N INegate<N>.operator checked +(N a, N b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an explicit interface implementation of an implicit conversion operator with a block body is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-003")]
    public async Task VerifyExplicitInterfaceImplicitConversionImplementationIsNotReported()
    {
        const string testData = """
                                public interface IConvert<T>
                                    where T : IConvert<T>
                                {
                                    static abstract implicit operator long(T value);
                                }

                                public struct N : IConvert<N>
                                {
                                    static implicit IConvert<N>.operator long(N value)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of a partial property whose implementing part stands first: it is reported
    /// once, on its defining part, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyIsReportedOnceOnItsDefiningPartWithoutFix()
    {
        const string testData = """
                                public partial class P
                                {
                                    partial int Prop { get => 1; set { } }

                                    partial int {|RH2004:Prop|} { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of a partial indexer: it is reported once, on its defining part, and no code
    /// fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialIndexerIsReportedOnceOnItsDefiningPartWithoutFix()
    {
        const string testData = """
                                public partial class P
                                {
                                    partial int {|RH2004:this|}[int index] { get; }

                                    partial int this[int index] { get => index; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of a partial event: it is reported once, on its defining part, and no code
    /// fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialEventIsReportedOnceOnItsDefiningPartWithoutFix()
    {
        const string testData = """
                                using System;

                                public partial class P
                                {
                                    partial event Action {|RH2004:Changed|};

                                    partial event Action Changed { add { } remove { } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of a partial constructor: it is reported once, on its defining part, and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialConstructorIsReportedOnceOnItsDefiningPartWithoutFix()
    {
        const string testData = """
                                public partial class P
                                {
                                    partial {|RH2004:P|}(int x);

                                    partial P(int x)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a partial property whose two parts lie in two documents is reported once, on its defining part,
    /// when the document of the defining part comes first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyInTwoDocumentsIsReportedOnTheDefiningPartInTheFirstDocument()
    {
        const string definingPart = """
                                    public partial class P
                                    {
                                        partial int {|RH2004:Prop|} { get; set; }
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial int Prop { get => 1; set { } }
                                        }
                                        """;

        await Verify(definingPart, test => test.TestState.Sources.Add(("/0/Test1.cs", implementingPart)));
    }

    /// <summary>
    /// Verifies that a partial property whose two parts lie in two documents is reported once, on its defining part,
    /// when the document of the implementing part comes first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyInTwoDocumentsIsReportedOnTheDefiningPartInTheSecondDocument()
    {
        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial int Prop { get => 1; set { } }
                                        }
                                        """;

        const string definingPart = """
                                    public partial class P
                                    {
                                        partial int {|RH2004:Prop|} { get; set; }
                                    }
                                    """;

        await Verify(implementingPart, test => test.TestState.Sources.Add(("/0/Test1.cs", definingPart)));
    }

    /// <summary>
    /// Verifies that a partial property whose defining part lies in generated code is reported once, on its
    /// implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyWithGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial int {|RH2004:Prop|} { get => 1; set { } }
                                        }
                                        """;

        const string definingPart = """
                                    public partial class P
                                    {
                                        partial int Prop { get; set; }
                                    }
                                    """;

        await Verify(implementingPart, test => test.TestState.Sources.Add(("/0/P.g.cs", definingPart)));
    }

    /// <summary>
    /// Verifies that a partial property whose implementing part lies in generated code is reported once, on its
    /// defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyWithGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string definingPart = """
                                    public partial class P
                                    {
                                        partial int {|RH2004:Prop|} { get; set; }
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial int Prop { get => 1; set { } }
                                        }
                                        """;

        await Verify(definingPart, test => test.TestState.Sources.Add(("/0/P.g.cs", implementingPart)));
    }

    /// <summary>
    /// Verifies that a partial property both of whose parts lie in generated code is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyWithBothPartsGeneratedIsNotReported()
    {
        const string definingPart = """
                                    public partial class P
                                    {
                                        partial int Prop { get; set; }
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial int Prop { get => 1; set { } }
                                        }
                                        """;

        await Verify(string.Empty,
                     test =>
                     {
                         test.TestState.Sources.Clear();
                         test.TestState.Sources.Add(("/0/Defining.g.cs", definingPart));
                         test.TestState.Sources.Add(("/0/Implementing.g.cs", implementingPart));
                     });
    }

    /// <summary>
    /// Verifies the specification example of an attribute list on its own line in front of a method without a
    /// modifier: the added modifier stands on the method's line and in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixPutsModifierOnTheMembersLineBehindAnAttributeListOnItsOwnLine()
    {
        await Verify(AttributedMethodSource,
                     AttributedMethodFixedSource,
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixPutsModifierOnTheMembersLineBehindAnAttributeListOnItsOwnLine"/> with the source
    /// normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixPutsModifierOnTheMembersLineBehindAnAttributeListOnItsOwnLineCarriageReturnLineFeed()
    {
        await Verify(NormalizeToCarriageReturnLineFeed(AttributedMethodSource),
                     NormalizeToCarriageReturnLineFeed(AttributedMethodFixedSource),
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a type behind an attribute list on its own line, and of a member whose
    /// first token is another modifier, with a comment line and a directive line between its attribute list and the
    /// declaration: the lines stay in front of the declarations, and the added modifiers stand on the declarations'
    /// lines and in their columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixKeepsCommentAndDirectiveLinesInFrontOfTheDeclaration()
    {
        await Verify(AttributedTypeAndMemberSource,
                     AttributedTypeAndMemberFixedSource,
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixKeepsCommentAndDirectiveLinesInFrontOfTheDeclaration"/> with the source normalized
    /// to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixKeepsCommentAndDirectiveLinesInFrontOfTheDeclarationCarriageReturnLineFeed()
    {
        await Verify(NormalizeToCarriageReturnLineFeed(AttributedTypeAndMemberSource),
                     NormalizeToCarriageReturnLineFeed(AttributedTypeAndMemberFixedSource),
                     Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a comment line alone between the attribute list and a method without a modifier stays in front of
    /// the method, and the added modifier stands on the method's line and in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixKeepsCommentLineInFrontOfTheMember()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    [Obsolete]
                                    // note
                                    void {|#0:M|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      [Obsolete]
                                      // note
                                      private void M()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a directive line alone between the attribute list and a method without a modifier stays in front
    /// of the method, and the added modifier stands on the method's line and in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixKeepsDirectiveLineInFrontOfTheMember()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    [Obsolete]
                                #pragma warning disable CS0612
                                    void {|#0:M|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      [Obsolete]
                                  #pragma warning disable CS0612
                                      private void M()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the added modifier of a member whose first token is another modifier, behind an attribute list on
    /// its own line, stands on the member's line and in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixPutsModifierInFrontOfStaticBehindAnAttributeListOnItsOwnLine()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    [Obsolete]
                                    static void {|#0:N|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      [Obsolete]
                                      private static void N()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the added modifier of a field and a property behind attribute lists on their own lines stands on
    /// the declarations' lines and in their columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixPutsModifierOnTheLinesOfAttributedFieldAndProperty()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    [NonSerialized]
                                    int {|#0:_value|};

                                    [Obsolete]
                                    int {|#1:Value|} { get; set; }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      [NonSerialized]
                                      private int _value;

                                      [Obsolete]
                                      private int Value { get; set; }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that an attribute list on the member's own line keeps the added modifier behind it on that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-006")]
    public async Task VerifyFixPutsModifierBehindAnAttributeListOnTheMembersLine()
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    [Obsolete] void {|#0:M|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      [Obsolete] private void M()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a partial constructor whose implementing part lies in generated code is reported once, on its
    /// defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialConstructorWithGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string userPart = """
                                public partial class P
                                {
                                    partial {|RH2004:P|}(int x);
                                }
                                """;

        const string generatedPart = """
                                     public partial class P
                                     {
                                         partial P(int x)
                                         {
                                         }
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/P.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial constructor whose defining part lies in generated code is reported once, on its
    /// implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialConstructorWithGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string userPart = """
                                public partial class P
                                {
                                    partial {|RH2004:P|}(int x)
                                    {
                                    }
                                }
                                """;

        const string generatedPart = """
                                     public partial class P
                                     {
                                         partial P(int x);
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/P.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial indexer whose implementing part lies in generated code is reported once, on its defining
    /// part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialIndexerWithGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string userPart = """
                                public partial class P
                                {
                                    partial int {|RH2004:this|}[int index] { get; }
                                }
                                """;

        const string generatedPart = """
                                     public partial class P
                                     {
                                         partial int this[int index] { get => index; }
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/P.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial indexer whose defining part lies in generated code is reported once, on its implementing
    /// part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialIndexerWithGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string userPart = """
                                public partial class P
                                {
                                    partial int {|RH2004:this|}[int index] { get => index; }
                                }
                                """;

        const string generatedPart = """
                                     public partial class P
                                     {
                                         partial int this[int index] { get; }
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/P.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial event whose implementing part lies in generated code is reported once, on its defining
    /// part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialEventWithGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string userPart = """
                                using System;

                                public partial class P
                                {
                                    partial event Action {|RH2004:Changed|};
                                }
                                """;

        const string generatedPart = """
                                     using System;

                                     public partial class P
                                     {
                                         partial event Action Changed { add { } remove { } }
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/P.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial event whose defining part lies in generated code is reported once, on its implementing
    /// part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialEventWithGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string userPart = """
                                using System;

                                public partial class P
                                {
                                    partial event Action {|RH2004:Changed|} { add { } remove { } }
                                }
                                """;

        const string generatedPart = """
                                     using System;

                                     public partial class P
                                     {
                                         partial event Action Changed;
                                     }
                                     """;

        await Verify(userPart, test => test.TestState.Sources.Add(("/0/P.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial constructor whose two parts lie in two documents is reported once, on its defining
    /// part, when the document of the defining part comes first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialConstructorInTwoDocumentsIsReportedOnTheDefiningPartInTheFirstDocument()
    {
        const string definingPart = """
                                    public partial class P
                                    {
                                        partial {|RH2004:P|}(int x);
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial P(int x)
                                            {
                                            }
                                        }
                                        """;

        await Verify(definingPart, test => test.TestState.Sources.Add(("/0/Test1.cs", implementingPart)));
    }

    /// <summary>
    /// Verifies that a partial constructor whose two parts lie in two documents is reported once, on its defining
    /// part, when the document of the implementing part comes first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialConstructorInTwoDocumentsIsReportedOnTheDefiningPartInTheSecondDocument()
    {
        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial P(int x)
                                            {
                                            }
                                        }
                                        """;

        const string definingPart = """
                                    public partial class P
                                    {
                                        partial {|RH2004:P|}(int x);
                                    }
                                    """;

        await Verify(implementingPart, test => test.TestState.Sources.Add(("/0/Test1.cs", definingPart)));
    }

    /// <summary>
    /// Verifies that a partial constructor both of whose parts lie in generated code is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialConstructorWithBothPartsGeneratedIsNotReported()
    {
        const string definingPart = """
                                    public partial class P
                                    {
                                        partial P(int x);
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class P
                                        {
                                            partial P(int x)
                                            {
                                            }
                                        }
                                        """;

        await Verify(string.Empty,
                     test =>
                     {
                         test.TestState.Sources.Clear();
                         test.TestState.Sources.Add(("/0/Defining.g.cs", definingPart));
                         test.TestState.Sources.Add(("/0/Implementing.g.cs", implementingPart));
                     });
    }

    /// <summary>
    /// Verifies the specification example of a partial constructor judged from its containing type: neither part
    /// states an accessibility, so the defining part carries the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    [Requirement("SHARED-DIAG-013")]
    public async Task VerifySpecificationExamplePartialConstructorIsReportedOnTheDefiningPart()
    {
        const string testData = """
                                public partial class C
                                {
                                    partial {|RH2004:C|}(int value);

                                    partial C(int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the union example of RH2004-001 and RH2004-006: a union without an accessibility modifier, a member of
    /// a union, and a union nested in a union are reported, and the fix adds internal at the top level and private in
    /// the union
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task UnionWithoutAccessibilityIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                union {|RH2004:Choice|}(int, string)
                                {
                                    int {|RH2004:Get|}() => 1;

                                    union {|RH2004:Inner|}(long, string);
                                }
                                """;

        const string fixedCode = """
                                 internal union Choice(int, string)
                                 {
                                     private int Get() => 1;

                                     private union Inner(long, string);
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a union nested in a class gets private and a union nested in an interface gets public from the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-004")]
    [Requirement("RH2004-006")]
    public async Task NestedUnionGetsTheDefaultAccessibilityOfItsContainer()
    {
        const string testCode = """
                                public class C
                                {
                                    union {|RH2004:InClass|}(int, string);
                                }

                                public struct S
                                {
                                    union {|RH2004:InStruct|}(int, string);
                                }

                                public record R
                                {
                                    union {|RH2004:InRecord|}(int, string);
                                }

                                public interface I
                                {
                                    union {|RH2004:InInterface|}(int, string);
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     private union InClass(int, string);
                                 }

                                 public struct S
                                 {
                                     private union InStruct(int, string);
                                 }

                                 public record R
                                 {
                                     private union InRecord(int, string);
                                 }

                                 public interface I
                                 {
                                     public union InInterface(int, string);
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a union with modifiers but no accessibility is reported, and that the fix puts the accessibility
    /// behind the attribute lists and keeps a leading comment in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-006")]
    public async Task UnionWithOtherModifiersAttributesAndCommentGetsAccessibilityInFrontOfFirstToken()
    {
        const string testCode = """
                                using System;

                                readonly union {|RH2004:R|}(int, string);

                                [Serializable]
                                union {|RH2004:A|}(int, string);

                                // note
                                union {|RH2004:B|}(int, string);
                                """;

        const string fixedCode = """
                                 using System;

                                 internal readonly union R(int, string);

                                 [Serializable]
                                 internal union A(int, string);

                                 // note
                                 internal union B(int, string);
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a union that states its accessibility, a file-local union, and a partial union are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2004-001")]
    [Requirement("RH2004-002")]
    public async Task UnionWithAccessibilityFileModifierOrPartialIsNotReported()
    {
        const string testCode = """
                                public union P(int, string);

                                file union F(int, string);

                                partial union Q(int, string);

                                public class C
                                {
                                    private union N(int, string);

                                    protected internal union M(int, string);
                                }
                                """;

        await Verify(testCode, testCode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix, one pass and Fix All, with every
    /// line break of both texts written as <paramref name="endOfLine"/>. Compiler diagnostics are not checked, because
    /// a reported operator never compiles
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOperatorFix(string source, string fixedSource, string endOfLine = "\n")
    {
        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal class Sample
                                {
                                    string {|#0:field|};

                                    void {|#1:DoWork|}()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources;

                                  internal class Sample
                                  {
                                      private string field;

                                      private void DoWork()
                                      {
                                      }
                                  }
                                  """;

        return new FixAllScenario(testData, resultData, Diagnostics(RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}