using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer"/>
/// </summary>
[TestClass]
public class RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzerTests : AnalyzerTestsBase<RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic is reported for type parameter documentation in the wrong order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForTypeParameterDocumentationInWrongOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a pair.</summary>
                              /// <typeparam name="TFirst">First value.</typeparam>
                              /// {|#0:<typeparam name="TMissing">Missing value.</typeparam>|}
                              internal class Pair<TFirst, TSecond>
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies diagnostics are reported for every tag when correctly named type parameters are documented out of order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForTypeParameterDocumentationInPermutedOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a pair.</summary>
                              /// {|#0:<typeparam name="TSecond">Second value.</typeparam>|}
                              /// {|#1:<typeparam name="TFirst">First value.</typeparam>|}
                              internal class Pair<TFirst, TSecond>
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when type parameter documentation matches the declared order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyNoDiagnosticForTypeParameterDocumentationInDeclaredOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a pair.</summary>
                              /// <typeparam name="TFirst">First value.</typeparam>
                              /// <typeparam name="TSecond">Second value.</typeparam>
                              internal class Pair<TFirst, TSecond>
                              {
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that type parameter tags nested in remarks are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyNoDiagnosticForTypeParameterDocumentationNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a value.</summary>
                              /// <remarks><typeparam name="TMissing">Nested parameter.</typeparam></remarks>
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
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              /// <summary>Represents a pair.</summary>
                              /// <typeparam name="TFirst">First value.</typeparam>
                              /// {|#0:<typeparam name="TMissing">Missing value.</typeparam>|}
                              internal class Pair<TFirst, TSecond>
                              {
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: typeparam elements in another order than the type parameters, or after the last one, are reported on the whole element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    public async Task VerifySpecificationExampleReportsTypeParameterElementsThatDoNotFollowTheTypeParameters()
    {
        const string source = """
                              /// <summary>
                              /// Pair
                              /// </summary>
                              /// {|#0:<typeparam name="TSecond">Second</typeparam>|}
                              /// {|#1:<typeparam name="TFirst">First</typeparam>|}
                              public class Pair<TFirst, TSecond>
                              {
                              }

                              /// <summary>
                              /// Factory
                              /// </summary>
                              /// <typeparam name="T">Result</typeparam>
                              /// {|#2:<typeparam name="U">Extra</typeparam>|}
                              public delegate T Factory<T>();

                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Maps
                                  /// </summary>
                                  /// <typeparam name="TSource">Source</typeparam>
                                  /// <typeparam name="TTarget">Target</typeparam>
                                  void Map<TSource, TTarget>();
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: typeparam elements are paired with the type parameters by position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExamplePairsTypeParameterElementsByPosition()
    {
        const string source = """
                              /// <summary>
                              /// Pair
                              /// </summary>
                              /// {|#0:<typeparam name="TSecond">Second</typeparam>|}
                              /// {|#1:<typeparam name="TFirst">First</typeparam>|}
                              public class Pair<TFirst, TSecond>
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  /// <param name="c">C</param>
                                  public void M(int a, int b)
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param>Unnamed</param>
                                  /// <param name="b">B</param>
                                  /// <param name="c">Extra</param>
                                  public void N(int a, int b)
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  /// <remarks>
                                  /// <param name="z">Nested</param>
                                  /// </remarks>
                                  public void O(int a, int b)
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="class">Class</param>
                                  /// <param name="@event">Event</param>
                                  public void P(int @class, int @event)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the typeparam elements of a method are checked, an explicit interface implementation included, while an unnamed element keeps its position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyTypeParameterElementsOfMethodsAreCheckedIncludingExplicitImplementations()
    {
        const string source = """
                              /// <summary>Contract</summary>
                              internal interface I
                              {
                                  /// <summary>Maps</summary>
                                  /// <typeparam name="TSource">Source</typeparam>
                                  /// <typeparam name="TTarget">Target</typeparam>
                                  void Map<TSource, TTarget>();
                              }

                              /// <summary>Service</summary>
                              internal class C : I
                              {
                                  /// <summary>Maps</summary>
                                  /// {|#0:<typeparam name="TTarget">Target</typeparam>|}
                                  /// {|#1:<typeparam name="TSource">Source</typeparam>|}
                                  void I.Map<TSource, TTarget>()
                                  {
                                  }

                                  /// <summary>Maps</summary>
                                  /// <typeparam>Source</typeparam>
                                  /// <typeparam name="TTarget">Target</typeparam>
                                  /// {|#2:<typeparam name="TExtra">Extra</typeparam>|}
                                  public void Map<TSource, TTarget>()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for each <c>&lt;typeparam&gt;</c> element of a union that does not follow the
    /// order of its type parameters, and none for a union whose elements follow them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    public async Task VerifyDiagnosticsForUnionTypeParamElementsInWrongOrder()
    {
        const string source = """
                              /// <summary>
                              /// Result
                              /// </summary>
                              /// {|#0:<typeparam name="TError">Error</typeparam>|}
                              /// {|#1:<typeparam name="TValue">Value</typeparam>|}
                              public union Result<TValue, TError>(TValue, TError);

                              /// <summary>
                              /// Option
                              /// </summary>
                              /// <typeparam name="T">Value</typeparam>
                              public union Option<T>(T, string);
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a <c>&lt;typeparam&gt;</c> element of a union that names no type parameter
    /// at its position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    public async Task VerifyDiagnosticForUnionTypeParamElementNamingAnotherTypeParameter()
    {
        const string source = """
                              /// <summary>
                              /// Result
                              /// </summary>
                              /// <typeparam name="TValue">Value</typeparam>
                              /// {|RH8109:<typeparam name="TOther"></typeparam>|}
                              public union Result<TValue, TError>(TValue, TError);
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a type parameter element in the wrong order is still reported under the default documentation mode on a union whose
    /// documentation comment holds a <c>&lt;param&gt;</c> element, which this rule judges from the syntax
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    public async Task VerifyDiagnosticsForUnionTypeParamElementsInWrongOrderWhoseDocumentationHoldsParamElement()
    {
        const string source = """
                              /// <summary>
                              /// Result
                              /// </summary>
                              /// {|RH8109:<typeparam name="TError">Error</typeparam>|}
                              /// {|RH8109:<typeparam name="TValue">Value</typeparam>|}
                              /// <param name="x">X</param>
                              public union Result<TValue, TError>(TValue, TError);
                              """;

        await Verify(source, UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies the specification example: a typeparam element with a name is reported on declarations of further kinds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("RH8109-002")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsTypeParameterElementsOnFurtherDeclarations()
    {
        const string source = """
                              /// <summary>
                              /// Settings
                              /// </summary>
                              /// {|#0:<typeparam name="T">Type</typeparam>|}
                              public class Settings
                              {
                                  /// <summary>
                                  /// Creates the settings
                                  /// </summary>
                                  /// {|#1:<typeparam name="T">Type</typeparam>|}
                                  public Settings()
                                  {
                                  }

                                  /// <summary>
                                  /// Name
                                  /// </summary>
                                  /// {|#2:<typeparam name="T">Type</typeparam>|}
                                  public string Name { get; set; }

                                  /// <summary>
                                  /// Loads the settings
                                  /// </summary>
                                  /// {|#3:<typeparam name="T">Type</typeparam>|}
                                  public void Load()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the shared specification example: a typeparam element with a name is reported on types, members, enum members, and explicit interface implementations alike
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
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
                                  /// <param>Unnamed</param>
                                  /// {|#0:<typeparam name="T">Type</typeparam>|}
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
                                  /// {|#1:<typeparam name="T">Type</typeparam>|}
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

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the shared specification example: a typeparam element with a name that does not belong there is reported on an extension block, and correct elements are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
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
                                  /// {|#0:<typeparam name="TItem">Element</typeparam>|}
                                  /// <typeparam>Unnamed</typeparam>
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

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: documentation comments on a namespace, an accessor, a parameter, and a local function are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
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
    /// Verifies a typeparam element with a name that does not belong there is reported on a class, but not in front of a namespace, an accessor, a parameter, or a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyTypeParameterElementIsNotReportedInCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <typeparam name="TOther">Other</typeparam>
                              namespace N
                              {
                                  /// {|#0:<typeparam name="TOther">Other</typeparam>|}
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <typeparam name="TOther">Other</typeparam>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <typeparam name="TOther">Other</typeparam>
                                          int a)
                                      {
                                          /// <typeparam name="TOther">Other</typeparam>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported once on every kind of type, nested and file-local types included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnEveryKindOfType()
    {
        const string source = """
                              /// <summary>Class</summary>
                              /// {|#0:<typeparam name="TNone">None</typeparam>|}
                              public class PlainClass
                              {
                                  /// <summary>Nested class</summary>
                                  /// {|#1:<typeparam name="TNone">None</typeparam>|}
                                  private class NestedClass
                                  {
                                  }
                              }

                              /// <summary>Class with an empty parameter list</summary>
                              /// {|#2:<typeparam name="TNone">None</typeparam>|}
                              public class ClassWithEmptyParameterList();

                              /// <summary>File-local class</summary>
                              /// {|#3:<typeparam name="TNone">None</typeparam>|}
                              file class FileLocalClass
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#4:<typeparam name="TNone">None</typeparam>|}
                                  public void Run()
                                  {
                                  }
                              }

                              /// <summary>Struct</summary>
                              /// {|#5:<typeparam name="TNone">None</typeparam>|}
                              public struct PlainStruct
                              {
                              }

                              /// <summary>Interface</summary>
                              /// {|#6:<typeparam name="TNone">None</typeparam>|}
                              public interface IPlainInterface
                              {
                              }

                              /// <summary>Record</summary>
                              /// {|#7:<typeparam name="TNone">None</typeparam>|}
                              public record PlainRecord;

                              /// <summary>Record struct</summary>
                              /// {|#8:<typeparam name="TNone">None</typeparam>|}
                              public record struct PlainRecordStruct;

                              /// <summary>Delegate</summary>
                              /// {|#9:<typeparam name="TNone">None</typeparam>|}
                              public delegate void PlainDelegate();
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported on an enum and on each of its members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnEveryEnumMember()
    {
        const string source = """
                              /// <summary>Enum</summary>
                              /// {|#0:<typeparam name="TNone">None</typeparam>|}
                              public enum PlainEnum
                              {
                                  /// <summary>Red</summary>
                                  /// {|#1:<typeparam name="TNone">None</typeparam>|}
                                  Red,

                                  /// <summary>Green</summary>
                                  /// {|#2:<typeparam name="TNone">None</typeparam>|}
                                  Green = 5,

                                  /// <summary>Blue</summary>
                                  /// {|#3:<typeparam name="TNone">None</typeparam>|}
                                  Blue
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported once on every kind of field, constructor, destructor, and event declaration, also on a field declaration with several variables
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnFieldsConstructorsAndEvents()
    {
        const string source = """
                              using System;

                              public class Service
                              {
                                  /// <summary>Limit</summary>
                                  /// {|#0:<typeparam name="TNone">None</typeparam>|}
                                  private const int Limit = 1;

                                  /// <summary>Fields</summary>
                                  /// {|#1:<typeparam name="TNone">None</typeparam>|}
                                  public static int A, B;

                                  /// <summary>Creates the static state</summary>
                                  /// {|#2:<typeparam name="TNone">None</typeparam>|}
                                  static Service()
                                  {
                                  }

                                  /// <summary>Creates the service</summary>
                                  /// {|#3:<typeparam name="TNone">None</typeparam>|}
                                  public Service()
                                  {
                                  }

                                  /// <summary>Releases the service</summary>
                                  /// {|#4:<typeparam name="TNone">None</typeparam>|}
                                  ~Service()
                                  {
                                  }

                                  /// <summary>Changed</summary>
                                  /// {|#5:<typeparam name="TNone">None</typeparam>|}
                                  public event EventHandler Changed;

                                  /// <summary>Closed</summary>
                                  /// {|#6:<typeparam name="TNone">None</typeparam>|}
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

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported once on every kind of property, indexer, method, and operator declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnPropertiesMethodsAndOperators()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<typeparam name="TNone">None</typeparam>|}
                                  public int Size { get; }

                                  /// <summary>Item</summary>
                                  /// {|#1:<typeparam name="TNone">None</typeparam>|}
                                  public int this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#2:<typeparam name="TNone">None</typeparam>|}
                                  public static Service operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#3:<typeparam name="TNone">None</typeparam>|}
                                  public static explicit operator int(Service service) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#4:<typeparam name="TNone">None</typeparam>|}
                                  protected internal void Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported on every kind of explicit interface implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnEveryKindOfExplicitImplementation()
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
                                  /// {|#0:<typeparam name="TNone">None</typeparam>|}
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
                                  /// {|#1:<typeparam name="TNone">None</typeparam>|}
                                  int IContract<Service>.Size => 0;

                                  /// <summary>Item</summary>
                                  /// {|#2:<typeparam name="TNone">None</typeparam>|}
                                  int IContract<Service>.this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#3:<typeparam name="TNone">None</typeparam>|}
                                  static Service IContract<Service>.operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#4:<typeparam name="TNone">None</typeparam>|}
                                  static explicit IContract<Service>.operator int(Service value) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#5:<typeparam name="TNone">None</typeparam>|}
                                  void IContract<Service>.Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported on each part of a partial type and of partial members, and on each of two extension blocks that the compiler merges
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnEachPartAndMergedExtensionBlock()
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// {|#0:<typeparam name="TNone">None</typeparam>|}
                              public partial class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#1:<typeparam name="TNone">None</typeparam>|}
                                  public partial int Size { get; }

                                  /// <summary>Runs</summary>
                                  /// {|#2:<typeparam name="TNone">None</typeparam>|}
                                  public partial void Run();
                              }

                              /// <remarks>Second part</remarks>
                              /// {|#3:<typeparam name="TNone">None</typeparam>|}
                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// {|#4:<typeparam name="TNone">None</typeparam>|}
                                  public partial int Size => 0;

                                  /// <remarks>Second part</remarks>
                                  /// {|#5:<typeparam name="TNone">None</typeparam>|}
                                  public partial void Run()
                                  {
                                  }
                              }

                              public static class Extensions
                              {
                                  /// <summary>Integer values</summary>
                                  /// {|#6:<typeparam name="TNone">None</typeparam>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <remarks>Second block</remarks>
                                  /// {|#7:<typeparam name="TNone">None</typeparam>|}
                                  extension(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies a typeparam element with a name is reported on each part of a partial union, also on the part without the case types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForTypeParameterElementOnEachPartOfPartialUnion()
    {
        const string source = """
                              /// <summary>Holder</summary>
                              /// {|#0:<typeparam name="TNone">None</typeparam>|}
                              public partial union Holder(int, string);

                              /// <remarks>Second part</remarks>
                              /// {|#1:<typeparam name="TNone">None</typeparam>|}
                              public partial union Holder;
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a typeparam element that names the type parameter of an extension block is reported on the members of the block, which do not declare it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForBlockTypeParameterElementOnMemberOfExtensionBlock()
    {
        const string source = """
                              using System.Collections.Generic;

                              public static class Extensions
                              {
                                  /// <summary>Lists</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="values">Values</param>
                                  extension<T>(List<T> values)
                                  {
                                      /// <summary>Count</summary>
                                      /// {|#0:<typeparam name="T">Element</typeparam>|}
                                      /// <param name="values">Values</param>
                                      public int Size => 0;

                                      /// <summary>Resets the list</summary>
                                      /// {|#1:<typeparam name="T">Element</typeparam>|}
                                      /// <param name="values">Values</param>
                                      public void Reset()
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the shared specification example: every named typeparam element on a declaration without type parameters is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExampleReportsTypeParameterElementsWithoutTypeParameterList()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              /// <param name="z">Z</param>
                              /// {|#0:<typeparam name="T">T</typeparam>|}
                              public class Service
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  /// {|#1:<typeparam name="T">T</typeparam>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the typeparam elements of an extension block are paired with its type parameters by position, and one on a block without type parameters is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyTypeParameterElementsOfExtensionBlockArePairedWithItsTypeParameters()
    {
        const string source = """
                              using System.Collections.Generic;

                              public static class Extensions
                              {
                                  /// <summary>Maps</summary>
                                  /// <typeparam name="TKey">Key</typeparam>
                                  /// <typeparam name="TValue">Value</typeparam>
                                  /// {|#0:<typeparam name="TExtra">Extra</typeparam>|}
                                  extension<TKey, TValue>(Dictionary<TKey, TValue> map)
                                  {
                                  }

                                  /// <summary>Pairs</summary>
                                  /// {|#1:<typeparam name="TValue">Value</typeparam>|}
                                  /// {|#2:<typeparam name="TKey">Key</typeparam>|}
                                  extension<TKey, TValue>(KeyValuePair<TKey, TValue> pair)
                                  {
                                  }

                                  /// <summary>Numbers</summary>
                                  /// {|#3:<typeparam name="T">Type</typeparam>|}
                                  extension(int number)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies each named typeparam element on a declaration without type parameters is reported, while unnamed and nested elements are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8109-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyTypeParameterElementsWithoutTypeParametersAreReportedOneByOne()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<typeparam name="TFirst">First</typeparam>|}
                                  /// <typeparam>Unnamed</typeparam>
                                  /// <typeparam name="">Empty</typeparam>
                                  /// <typeparam name=" ">White space</typeparam>
                                  /// {|#1:<typeparam name="TSecond"/>|}
                                  /// {|#2:<typeparam name="TFirst">Again</typeparam>|}
                                  /// <remarks>
                                  /// <typeparam name="TThird">Nested</typeparam>
                                  /// </remarks>
                                  public int Size { get; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // Tests
}