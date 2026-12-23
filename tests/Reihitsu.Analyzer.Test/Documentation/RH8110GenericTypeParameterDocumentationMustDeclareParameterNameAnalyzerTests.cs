using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer"/>
/// </summary>
[TestClass]
public class RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzerTests : AnalyzerTestsBase<RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic is reported for a missing type parameter name attribute
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyDiagnosticForMissingTypeParameterName()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a generic type.</summary>
                              /// {|#0:<typeparam>Value.</typeparam>|}
                              internal class Repository<T>
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that unnamed type parameter tags nested in remarks are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyNoDiagnosticForUnnamedTypeParameterNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a generic type.</summary>
                              /// <remarks><typeparam>Nested parameter.</typeparam></remarks>
                              internal class Repository<T>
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
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              /// <summary>Represents a generic type.</summary>
                              /// {|#0:<typeparam>Value.</typeparam>|}
                              internal class Repository<T>
                              {
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: a typeparam element without a name or with an empty name is reported on the whole element, whether or not the declaration is generic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    public async Task VerifySpecificationExampleReportsTypeParameterElementsWithoutName()
    {
        const string source = """
                              /// <summary>
                              /// Container
                              /// </summary>
                              /// {|#0:<typeparam>Element</typeparam>|}
                              public class C<T>
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#1:<typeparam/>|}
                                  public void Run()
                                  {
                                  }
                              }

                              /// <summary>
                              /// Handler
                              /// </summary>
                              /// {|#2:<typeparam name="">Argument</typeparam>|}
                              public delegate void Handler<T>(T value);
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a top-level typeparam element without a name attribute is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifySpecificationExampleReportsTypeParameterElementWithoutNameAttribute()
    {
        const string source = """
                              /// <summary>
                              /// Container
                              /// </summary>
                              /// {|#0:<typeparam>Element</typeparam>|}
                              public class C<T>
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param>First</param>
                                  /// <param name="">Second</param>
                                  /// <param name=" ">Third</param>
                                  /// <param Name="d">Fourth</param>
                                  /// <param name="e">Fifth</param>
                                  /// <remarks>
                                  /// <param>Nested</param>
                                  /// </remarks>
                                  public void M(int a, int b, int c, int d, int e)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a typeparam element whose name is only white space, or which has only a differently cased Name attribute, is reported, while a named one is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyDiagnosticForWhiteSpaceAndDifferentlyCasedTypeParameterNames()
    {
        const string source = """
                              /// <summary>Map</summary>
                              /// {|#0:<typeparam name=" ">Key</typeparam>|}
                              /// {|#1:<typeparam Name="TValue">Value</typeparam>|}
                              /// <typeparam name="TOther">Other</typeparam>
                              internal class Map<TKey, TValue, TOther>
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies unnamed typeparam elements are reported on struct, interface, record, record struct, and explicit interface implementation declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementsOfOtherTypeParameterOwners()
    {
        const string source = """
                              /// <summary>Value</summary>
                              /// {|#0:<typeparam>T</typeparam>|}
                              internal struct S<T>
                              {
                              }

                              /// <summary>Pair</summary>
                              /// {|#1:<typeparam>T</typeparam>|}
                              internal record P<T>;

                              /// <summary>Pair</summary>
                              /// {|#2:<typeparam>T</typeparam>|}
                              internal record struct Q<T>;

                              /// <summary>Contract</summary>
                              /// {|#3:<typeparam>T</typeparam>|}
                              internal interface I<T>
                              {
                                  /// <summary>Converts</summary>
                                  /// <typeparam name="U">Target</typeparam>
                                  void Convert<U>();
                              }

                              /// <summary>Service</summary>
                              internal class C : I<int>
                              {
                                  /// <summary>Converts</summary>
                                  /// {|#4:<typeparam>Target</typeparam>|}
                                  void I<int>.Convert<U>()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a <c>&lt;typeparam&gt;</c> element without a name on a union, and none for
    /// a union whose element names its type parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    public async Task VerifyDiagnosticForUnionTypeParamElementWithoutName()
    {
        const string source = """
                              /// <summary>
                              /// Result
                              /// </summary>
                              /// {|#0:<typeparam>Value</typeparam>|}
                              public union Result<TValue>(TValue, string);

                              /// <summary>
                              /// Option
                              /// </summary>
                              /// <typeparam name="T">Value</typeparam>
                              public union Option<T>(T, string);
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a type parameter element without a name is still reported under the default documentation mode on a union whose
    /// documentation comment holds a <c>&lt;param&gt;</c> element, which this rule judges from the syntax
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    public async Task VerifyDiagnosticForUnionTypeParamElementWithoutNameWhoseDocumentationHoldsParamElement()
    {
        const string source = """
                              /// <summary>
                              /// Result
                              /// </summary>
                              /// {|RH8110:<typeparam>Value</typeparam>|}
                              /// <param name="x">X</param>
                              public union Result<TValue>(TValue, string);
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies the specification example: a typeparam element without a name is reported on declarations of further kinds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("RH8110-002")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsUnnamedTypeParameterElementsOnFurtherDeclarations()
    {
        const string source = """
                              /// <summary>
                              /// Mode
                              /// </summary>
                              /// {|#0:<typeparam>Unused</typeparam>|}
                              public enum Mode
                              {
                              }

                              /// <summary>
                              /// Settings
                              /// </summary>
                              public class Settings
                              {
                                  /// <summary>
                                  /// Creates the settings
                                  /// </summary>
                                  /// {|#1:<typeparam>Unused</typeparam>|}
                                  public Settings()
                                  {
                                  }

                                  /// <summary>
                                  /// Name
                                  /// </summary>
                                  /// {|#2:<typeparam>Unused</typeparam>|}
                                  public string Name { get; set; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a typeparam element without a name is reported on types, members, enum members, and explicit interface implementations alike
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Contract
                              /// </summary>
                              /// <param>Unnamed</param>
                              /// <value>Contract</value>
                              public interface IContract
                              {
                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// <param name="count">Count</param>
                                  /// {|#0:<typeparam>Unnamed</typeparam>|}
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
                                  /// <param>Unnamed</param>
                                  /// <typeparam name="T">Type</typeparam>
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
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
                                  /// {|#2:<typeparam>Unnamed</typeparam>|}
                                  public Service()
                                  {
                                      _size = 1;
                                  }

                                  /// <summary>
                                  /// Releases the service
                                  /// </summary>
                                  /// <param>Unnamed</param>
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

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a typeparam element without a name that does not belong there is reported on an extension block, and correct elements are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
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
                                  /// {|#0:<typeparam>Unnamed</typeparam>|}
                                  /// <param name="list">List</param>
                                  /// <param>Unnamed</param>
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

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: documentation comments on a namespace, an accessor, a parameter, and a local function are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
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
    /// Verifies a typeparam element without a name is reported on a class, but not in front of a namespace, an accessor, a parameter, or a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyUnnamedTypeParameterElementIsNotReportedInCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <typeparam>Unnamed</typeparam>
                              namespace N
                              {
                                  /// {|#0:<typeparam>Unnamed</typeparam>|}
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <typeparam>Unnamed</typeparam>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <typeparam>Unnamed</typeparam>
                                          int a)
                                      {
                                          /// <typeparam>Unnamed</typeparam>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported once on every kind of type, nested and file-local types included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnEveryKindOfType()
    {
        const string source = """
                              /// <summary>Class</summary>
                              /// {|#0:<typeparam>Unnamed</typeparam>|}
                              public class PlainClass
                              {
                                  /// <summary>Nested class</summary>
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
                                  private class NestedClass
                                  {
                                  }
                              }

                              /// <summary>Class with an empty parameter list</summary>
                              /// {|#2:<typeparam>Unnamed</typeparam>|}
                              public class ClassWithEmptyParameterList();

                              /// <summary>File-local class</summary>
                              /// {|#3:<typeparam>Unnamed</typeparam>|}
                              file class FileLocalClass
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#4:<typeparam>Unnamed</typeparam>|}
                                  public void Run()
                                  {
                                  }
                              }

                              /// <summary>Struct</summary>
                              /// {|#5:<typeparam>Unnamed</typeparam>|}
                              public struct PlainStruct
                              {
                              }

                              /// <summary>Interface</summary>
                              /// {|#6:<typeparam>Unnamed</typeparam>|}
                              public interface IPlainInterface
                              {
                              }

                              /// <summary>Record</summary>
                              /// {|#7:<typeparam>Unnamed</typeparam>|}
                              public record PlainRecord;

                              /// <summary>Record struct</summary>
                              /// {|#8:<typeparam>Unnamed</typeparam>|}
                              public record struct PlainRecordStruct;

                              /// <summary>Delegate</summary>
                              /// {|#9:<typeparam>Unnamed</typeparam>|}
                              public delegate void PlainDelegate();
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported on an enum and on each of its members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnEveryEnumMember()
    {
        const string source = """
                              /// <summary>Enum</summary>
                              /// {|#0:<typeparam>Unnamed</typeparam>|}
                              public enum PlainEnum
                              {
                                  /// <summary>Red</summary>
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
                                  Red,

                                  /// <summary>Green</summary>
                                  /// {|#2:<typeparam>Unnamed</typeparam>|}
                                  Green = 5,

                                  /// <summary>Blue</summary>
                                  /// {|#3:<typeparam>Unnamed</typeparam>|}
                                  Blue
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported once on every kind of field, constructor, destructor, and event declaration, also on a field declaration with several variables
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnFieldsConstructorsAndEvents()
    {
        const string source = """
                              using System;

                              public class Service
                              {
                                  /// <summary>Limit</summary>
                                  /// {|#0:<typeparam>Unnamed</typeparam>|}
                                  private const int Limit = 1;

                                  /// <summary>Fields</summary>
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
                                  public static int A, B;

                                  /// <summary>Creates the static state</summary>
                                  /// {|#2:<typeparam>Unnamed</typeparam>|}
                                  static Service()
                                  {
                                  }

                                  /// <summary>Creates the service</summary>
                                  /// {|#3:<typeparam>Unnamed</typeparam>|}
                                  public Service()
                                  {
                                  }

                                  /// <summary>Releases the service</summary>
                                  /// {|#4:<typeparam>Unnamed</typeparam>|}
                                  ~Service()
                                  {
                                  }

                                  /// <summary>Changed</summary>
                                  /// {|#5:<typeparam>Unnamed</typeparam>|}
                                  public event EventHandler Changed;

                                  /// <summary>Closed</summary>
                                  /// {|#6:<typeparam>Unnamed</typeparam>|}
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

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported once on every kind of property, indexer, method, and operator declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnPropertiesMethodsAndOperators()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<typeparam>Unnamed</typeparam>|}
                                  public int Size { get; }

                                  /// <summary>Item</summary>
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
                                  public int this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#2:<typeparam>Unnamed</typeparam>|}
                                  public static Service operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#3:<typeparam>Unnamed</typeparam>|}
                                  public static explicit operator int(Service service) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#4:<typeparam>Unnamed</typeparam>|}
                                  protected internal void Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported on every kind of explicit interface implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnEveryKindOfExplicitImplementation()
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
                                  /// {|#0:<typeparam>Unnamed</typeparam>|}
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
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
                                  int IContract<Service>.Size => 0;

                                  /// <summary>Item</summary>
                                  /// {|#2:<typeparam>Unnamed</typeparam>|}
                                  int IContract<Service>.this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#3:<typeparam>Unnamed</typeparam>|}
                                  static Service IContract<Service>.operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#4:<typeparam>Unnamed</typeparam>|}
                                  static explicit IContract<Service>.operator int(Service value) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#5:<typeparam>Unnamed</typeparam>|}
                                  void IContract<Service>.Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported on each part of a partial type and of partial members, and on each of two extension blocks that the compiler merges
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnEachPartAndMergedExtensionBlock()
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// {|#0:<typeparam>Unnamed</typeparam>|}
                              public partial class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#1:<typeparam>Unnamed</typeparam>|}
                                  public partial int Size { get; }

                                  /// <summary>Runs</summary>
                                  /// {|#2:<typeparam>Unnamed</typeparam>|}
                                  public partial void Run();
                              }

                              /// <remarks>Second part</remarks>
                              /// {|#3:<typeparam>Unnamed</typeparam>|}
                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// {|#4:<typeparam>Unnamed</typeparam>|}
                                  public partial int Size => 0;

                                  /// <remarks>Second part</remarks>
                                  /// {|#5:<typeparam>Unnamed</typeparam>|}
                                  public partial void Run()
                                  {
                                  }
                              }

                              public static class Extensions
                              {
                                  /// <summary>Integer values</summary>
                                  /// {|#6:<typeparam>Unnamed</typeparam>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <remarks>Second block</remarks>
                                  /// {|#7:<typeparam>Unnamed</typeparam>|}
                                  extension(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies a typeparam element without a name is reported on each part of a partial union, also on the part without the case types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForUnnamedTypeParameterElementOnEachPartOfPartialUnion()
    {
        const string source = """
                              /// <summary>Holder</summary>
                              /// {|#0:<typeparam>Unnamed</typeparam>|}
                              public partial union Holder(int, string);

                              /// <remarks>Second part</remarks>
                              /// {|#1:<typeparam>Unnamed</typeparam>|}
                              public partial union Holder;
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a typeparam element with a missing, empty, white-space, or differently cased name is reported on a property, while a named and a nested one are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8110-001")]
    [Requirement("SHARED-DOC-016")]
    public async Task VerifyEveryFormOfUnnamedTypeParameterElementIsReportedOnProperty()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<typeparam/>|}
                                  /// {|#1:<typeparam name="">Empty</typeparam>|}
                                  /// {|#2:<typeparam name=" ">White space</typeparam>|}
                                  /// {|#3:<typeparam Name="a">Differently cased</typeparam>|}
                                  /// <typeparam name="b">Named</typeparam>
                                  /// <remarks>
                                  /// <typeparam>Nested</typeparam>
                                  /// </remarks>
                                  public int Size { get; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // Tests
}