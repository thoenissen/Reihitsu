using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer"/>
/// </summary>
[TestClass]
public class RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzerTests : AnalyzerTestsBase<RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic is reported for a missing parameter name attribute
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyDiagnosticForMissingParameterName()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<param>First value.</param>|}
                                  internal void TestMethod(int firstValue)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that unnamed parameter tags nested in remarks are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyNoDiagnosticForUnnamedParameterNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <remarks><param>Nested parameter.</param></remarks>
                                  internal void TestMethod(int firstValue)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a diagnostic is reported for an operator parameter tag missing a name attribute
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    public async Task VerifyDiagnosticForOperatorParameterMissingName()
    {
        const string source = """
                              namespace TestNamespace;

                              internal readonly struct Money
                              {
                                  /// <summary>Adds two amounts.</summary>
                                  /// {|#0:<param>Left operand.</param>|}
                                  /// <param name="right">Right operand.</param>
                                  /// <returns>The sum.</returns>
                                  public static Money operator +(Money left, Money right) => left;
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a conversion operator parameter tag missing a name attribute
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    public async Task VerifyDiagnosticForConversionOperatorParameterMissingName()
    {
        const string source = """
                              namespace TestNamespace;

                              internal readonly struct Money
                              {
                                  public int Amount => 0;

                                  /// <summary>Converts to a plain amount.</summary>
                                  /// {|#0:<param>The amount.</param>|}
                                  /// <returns>The plain amount.</returns>
                                  public static implicit operator int(Money value) => value.Amount;
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<param>First value.</param>|}
                                  internal void TestMethod(int firstValue)
                                  {
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: a param element without a name is reported on the whole element, whether or not the declaration has parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    public async Task VerifySpecificationExampleReportsParameterElementsWithoutName()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              /// {|#0:<param>Unused</param>|}
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#1:<param>Value</param>|}
                                  public void M(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#2:<param/>|}
                                  public void N()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a top-level param element without a name attribute, with an empty or white-space name, or with only a differently cased Name attribute is reported, while a nested one is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifySpecificationExampleReportsMissingEmptyAndWhiteSpaceNames()
    {
        const string source = """
                              /// <summary>
                              /// Container
                              /// </summary>
                              /// <typeparam>Element</typeparam>
                              public class C<T>
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#0:<param>First</param>|}
                                  /// {|#1:<param name="">Second</param>|}
                                  /// {|#2:<param name=" ">Third</param>|}
                                  /// {|#3:<param Name="d">Fourth</param>|}
                                  /// <param name="e">Fifth</param>
                                  /// <remarks>
                                  /// <param>Nested</param>
                                  /// </remarks>
                                  public void M(int a, int b, int c, int d, int e)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies unnamed param elements are reported on constructor, delegate, indexer, record, and explicit interface implementation declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    public async Task VerifyDiagnosticForUnnamedParameterElementsOfOtherParameterOwners()
    {
        const string source = """
                              /// <summary>Handler</summary>
                              /// {|#0:<param>Value</param>|}
                              internal delegate void Handler(int value);

                              /// <summary>Point</summary>
                              /// {|#1:<param>X</param>|}
                              internal record Point(int X);

                              /// <summary>Contract</summary>
                              internal interface I
                              {
                                  /// <summary>Runs</summary>
                                  /// <param name="value">Value</param>
                                  void Run(int value);
                              }

                              /// <summary>Service</summary>
                              internal class C : I
                              {
                                  /// <summary>Creates</summary>
                                  /// {|#2:<param>Size</param>|}
                                  public C(int size)
                                  {
                                  }

                                  /// <summary>Item</summary>
                                  /// {|#3:<param>Index</param>|}
                                  public int this[int index] => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#4:<param>Value</param>|}
                                  void I.Run(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies the specification example: a <c>&lt;param&gt;</c> element without a name on a union is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    public async Task VerifyDiagnosticForParamElementWithoutNameOnUnion()
    {
        const string source = """
                              /// <summary>
                              /// Shape
                              /// </summary>
                              /// {|#0:<param>Unnamed</param>|}
                              public union Shape(int, string);
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a param element without a name is reported on declarations of further kinds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("RH8103-002")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsUnnamedParameterElementsOnFurtherDeclarations()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              /// {|#0:<param>Unused</param>|}
                              public interface I
                              {
                                  /// <summary>
                                  /// Size
                                  /// </summary>
                                  /// {|#1:<param>Unused</param>|}
                                  int Size { get; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element without a name is reported on types, members, enum members, and explicit interface implementations alike
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Contract
                              /// </summary>
                              /// {|#0:<param>Unnamed</param>|}
                              /// <value>Contract</value>
                              public interface IContract
                              {
                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// <param name="count">Count</param>
                                  /// <typeparam>Unnamed</typeparam>
                                  int Count { get; }
                              }

                              /// <summary>
                              /// Color
                              /// </summary>
                              /// <param name="shade">Shade</param>
                              public enum Color
                              {
                                  /// <summary>
                                  /// Red
                                  /// </summary>
                                  /// <param name="shade">Shade</param>
                                  /// {|#1:<param>Unnamed</param>|}
                                  /// <typeparam name="T">Type</typeparam>
                                  /// <typeparam>Unnamed</typeparam>
                                  /// <value>Red</value>
                                  Red
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public class Service : IContract
                              {
                                  /// <summary>
                                  /// Size
                                  /// </summary>
                                  /// <typeparam name="T">Type</typeparam>
                                  private int _size;

                                  /// <summary>
                                  /// Creates the service
                                  /// </summary>
                                  /// <typeparam>Unnamed</typeparam>
                                  public Service()
                                  {
                                      _size = 1;
                                  }

                                  /// <summary>
                                  /// Releases the service
                                  /// </summary>
                                  /// {|#2:<param>Unnamed</param>|}
                                  ~Service()
                                  {
                                  }

                                  /// <summary>
                                  /// Changed
                                  /// </summary>
                                  /// <param name="handler">Handler</param>
                                  public event EventHandler Changed;

                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// <value>Count</value>
                                  int IContract.Count => _size;

                                  /// <summary>
                                  /// Raises the event
                                  /// </summary>
                                  public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element without a name that does not belong there is reported on an extension block, and correct elements are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsElementsOnExtensionBlocks()
    {
        const string source = """
                              using System.Collections.Generic;

                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// <summary>
                                  /// Lists
                                  /// </summary>
                                  /// <typeparam name="TItem">Element</typeparam>
                                  /// <typeparam>Unnamed</typeparam>
                                  /// <param name="list">List</param>
                                  /// {|#0:<param>Unnamed</param>|}
                                  /// <value>Lists</value>
                                  extension<T>(List<T> values)
                                  {
                                  }

                                  /// <summary>
                                  /// Sets
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="values">Values</param>
                                  extension<T>(HashSet<T> values)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: documentation comments on a namespace, an accessor, a parameter, and a local function are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <param name="a">On a namespace</param>
                              /// <value>On a namespace</value>
                              namespace N
                              {
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <param name="b">On an accessor</param>
                                          /// <value>On an accessor</value>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <typeparam name="T">On a parameter</typeparam>
                                          int a)
                                      {
                                          /// <param>On a local function</param>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a param element without a name is reported on a class, but not in front of a namespace, an accessor, a parameter, or a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyUnnamedParameterElementIsNotReportedInCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <param>Unnamed</param>
                              namespace N
                              {
                                  /// {|#0:<param>Unnamed</param>|}
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <param>Unnamed</param>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <param>Unnamed</param>
                                          int a)
                                      {
                                          /// <param>Unnamed</param>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a param element without a name is reported once on every kind of type, nested and file-local types included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnEveryKindOfType()
    {
        const string source = """
                              /// <summary>Class</summary>
                              /// {|#0:<param>Unnamed</param>|}
                              public class PlainClass
                              {
                                  /// <summary>Nested class</summary>
                                  /// {|#1:<param>Unnamed</param>|}
                                  private class NestedClass
                                  {
                                  }
                              }

                              /// <summary>Class with an empty parameter list</summary>
                              /// {|#2:<param>Unnamed</param>|}
                              public class ClassWithEmptyParameterList();

                              /// <summary>File-local class</summary>
                              /// {|#3:<param>Unnamed</param>|}
                              file class FileLocalClass
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#4:<param>Unnamed</param>|}
                                  public void Run()
                                  {
                                  }
                              }

                              /// <summary>Struct</summary>
                              /// {|#5:<param>Unnamed</param>|}
                              public struct PlainStruct
                              {
                              }

                              /// <summary>Interface</summary>
                              /// {|#6:<param>Unnamed</param>|}
                              public interface IPlainInterface
                              {
                              }

                              /// <summary>Record</summary>
                              /// {|#7:<param>Unnamed</param>|}
                              public record PlainRecord;

                              /// <summary>Record struct</summary>
                              /// {|#8:<param>Unnamed</param>|}
                              public record struct PlainRecordStruct;

                              /// <summary>Delegate</summary>
                              /// {|#9:<param>Unnamed</param>|}
                              public delegate void PlainDelegate();
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifies a param element without a name is reported on an enum and on each of its members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnEveryEnumMember()
    {
        const string source = """
                              /// <summary>Enum</summary>
                              /// {|#0:<param>Unnamed</param>|}
                              public enum PlainEnum
                              {
                                  /// <summary>Red</summary>
                                  /// {|#1:<param>Unnamed</param>|}
                                  Red,

                                  /// <summary>Green</summary>
                                  /// {|#2:<param>Unnamed</param>|}
                                  Green = 5,

                                  /// <summary>Blue</summary>
                                  /// {|#3:<param>Unnamed</param>|}
                                  Blue
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies a param element without a name is reported once on every kind of field, constructor, destructor, and event declaration, also on a field declaration with several variables
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnFieldsConstructorsAndEvents()
    {
        const string source = """
                              using System;

                              public class Service
                              {
                                  /// <summary>Limit</summary>
                                  /// {|#0:<param>Unnamed</param>|}
                                  private const int Limit = 1;

                                  /// <summary>Fields</summary>
                                  /// {|#1:<param>Unnamed</param>|}
                                  public static int A, B;

                                  /// <summary>Creates the static state</summary>
                                  /// {|#2:<param>Unnamed</param>|}
                                  static Service()
                                  {
                                  }

                                  /// <summary>Creates the service</summary>
                                  /// {|#3:<param>Unnamed</param>|}
                                  public Service()
                                  {
                                  }

                                  /// <summary>Releases the service</summary>
                                  /// {|#4:<param>Unnamed</param>|}
                                  ~Service()
                                  {
                                  }

                                  /// <summary>Changed</summary>
                                  /// {|#5:<param>Unnamed</param>|}
                                  public event EventHandler Changed;

                                  /// <summary>Closed</summary>
                                  /// {|#6:<param>Unnamed</param>|}
                                  public event EventHandler Closed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  private void Raise()
                                  {
                                      Changed?.Invoke(this, EventArgs.Empty);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies a param element without a name is reported once on every kind of property, indexer, method, and operator declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnPropertiesMethodsAndOperators()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<param>Unnamed</param>|}
                                  public int Size { get; }

                                  /// <summary>Item</summary>
                                  /// {|#1:<param>Unnamed</param>|}
                                  public int this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#2:<param>Unnamed</param>|}
                                  public static Service operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#3:<param>Unnamed</param>|}
                                  public static explicit operator int(Service service) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#4:<param>Unnamed</param>|}
                                  protected internal void Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies a param element without a name is reported on every kind of explicit interface implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnEveryKindOfExplicitImplementation()
    {
        const string source = """
                              using System;

                              public interface IContract<T>
                                  where T : IContract<T>
                              {
                                  event EventHandler Changed;

                                  int Size { get; }

                                  int this[int index] { get; }

                                  static abstract T operator +(T left, T right);

                                  static abstract explicit operator int(T value);

                                  void Run();
                              }

                              public class Service : IContract<Service>
                              {
                                  /// <summary>Changed</summary>
                                  /// {|#0:<param>Unnamed</param>|}
                                  event EventHandler IContract<Service>.Changed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  /// <summary>Size</summary>
                                  /// {|#1:<param>Unnamed</param>|}
                                  int IContract<Service>.Size => 0;

                                  /// <summary>Item</summary>
                                  /// {|#2:<param>Unnamed</param>|}
                                  int IContract<Service>.this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#3:<param>Unnamed</param>|}
                                  static Service IContract<Service>.operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#4:<param>Unnamed</param>|}
                                  static explicit IContract<Service>.operator int(Service value) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#5:<param>Unnamed</param>|}
                                  void IContract<Service>.Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies a param element without a name is reported on each part of a partial type and of partial members, and on each of two extension blocks that the compiler merges
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnEachPartAndMergedExtensionBlock()
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// {|#0:<param>Unnamed</param>|}
                              public partial class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#1:<param>Unnamed</param>|}
                                  public partial int Size { get; }

                                  /// <summary>Runs</summary>
                                  /// {|#2:<param>Unnamed</param>|}
                                  public partial void Run();
                              }

                              /// <remarks>Second part</remarks>
                              /// {|#3:<param>Unnamed</param>|}
                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// {|#4:<param>Unnamed</param>|}
                                  public partial int Size => 0;

                                  /// <remarks>Second part</remarks>
                                  /// {|#5:<param>Unnamed</param>|}
                                  public partial void Run()
                                  {
                                  }
                              }

                              public static class Extensions
                              {
                                  /// <summary>Integer values</summary>
                                  /// {|#6:<param>Unnamed</param>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <remarks>Second block</remarks>
                                  /// {|#7:<param>Unnamed</param>|}
                                  extension(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies a param element without a name is reported on each part of a partial union, also on the part without the case types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedParameterElementOnEachPartOfPartialUnion()
    {
        const string source = """
                              /// <summary>Holder</summary>
                              /// {|#0:<param>Unnamed</param>|}
                              public partial union Holder(int, string);

                              /// <remarks>Second part</remarks>
                              /// {|#1:<param>Unnamed</param>|}
                              public partial union Holder;
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a param element with a missing, empty, white-space, or differently cased name is reported on a property, while a named and a nested one are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8103-001")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyEveryFormOfUnnamedParameterElementIsReportedOnProperty()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<param/>|}
                                  /// {|#1:<param name="">Empty</param>|}
                                  /// {|#2:<param name=" ">White space</param>|}
                                  /// {|#3:<param Name="a">Differently cased</param>|}
                                  /// <param name="b">Named</param>
                                  /// <remarks>
                                  /// <param>Nested</param>
                                  /// </remarks>
                                  public int Size { get; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // Tests
}