using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer"/>
/// </summary>
[TestClass]
public class RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzerTests : AnalyzerTestsBase<RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic is reported for parameter documentation in the wrong order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("RH8102-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForParameterDocumentationInWrongOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <param name="firstValue">First value.</param>
                                  /// {|#0:<param name="missingValue">Missing value.</param>|}
                                  internal void TestMethod(int firstValue, int secondValue)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies diagnostics are reported for every tag when correctly named parameters are documented out of order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("RH8102-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForParameterDocumentationInPermutedOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Saves the customer.</summary>
                                  /// {|#0:<param name="overwrite">Whether an existing customer may be replaced.</param>|}
                                  /// {|#1:<param name="customer">The customer to save.</param>|}
                                  internal void Save(int customer, bool overwrite)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when parameter documentation matches the declared order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyNoDiagnosticForParameterDocumentationInDeclaredOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Saves the customer.</summary>
                                  /// <param name="customer">The customer to save.</param>
                                  /// <param name="overwrite">Whether an existing customer may be replaced.</param>
                                  internal void Save(int customer, bool overwrite)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a diagnostic is reported for conversion operator parameter documentation in the wrong order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForConversionOperatorParameterDocumentationInWrongOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              internal readonly struct Money
                              {
                                  public int Amount => 0;
                                  public int Fraction => 0;

                                  /// <summary>Converts to a plain amount with a fraction.</summary>
                                  /// <param name="firstValue">First value.</param>
                                  /// {|#0:<param name="thirdValue">Third value.</param>|}
                                  /// <returns>The plain amount.</returns>
                                  public static implicit operator int(Money firstValue) => firstValue.Amount;
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies diagnostics are reported for primary-constructor parameter documentation in permuted order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForPrimaryConstructorParameterDocumentationInPermutedOrder()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Represents a pair of coordinates.</summary>
                              /// {|#0:<param name="Y">The y coordinate.</param>|}
                              /// {|#1:<param name="X">The x coordinate.</param>|}
                              internal readonly record struct Point(int X, int Y);
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that parameter tags nested in remarks are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyNoDiagnosticForParameterDocumentationNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <remarks><param name="missingValue">Nested parameter.</param></remarks>
                                  internal void TestMethod(int firstValue)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <param name="firstValue">First value.</param>
                                  /// {|#0:<param name="missingValue">Missing value.</param>|}
                                  internal void TestMethod(int firstValue, int secondValue)
                                  {
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: a param element naming another parameter than the one in its position, on a primary constructor, an explicit implementation, or a method, is reported on the whole element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("RH8102-002")]
    public async Task VerifySpecificationExampleReportsParameterElementsThatDoNotFollowTheParameters()
    {
        const string source = """
                              /// <summary>
                              /// Point
                              /// </summary>
                              /// <param name="X">X</param>
                              /// {|#0:<param name="Z">Z</param>|}
                              public record Point(int X, int Y);

                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  void Run(int value);
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C : I
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#1:<param name="other">Other</param>|}
                                  void I.Run(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Saves
                                  /// </summary>
                                  /// {|#2:<param name="overwrite">Overwrite</param>|}
                                  /// {|#3:<param name="customer">Customer</param>|}
                                  public void Save(int customer, bool overwrite)
                                  {
                                  }

                                  /// <summary>
                                  /// Saves
                                  /// </summary>
                                  /// <param name="customer">Customer</param>
                                  /// <param name="overwrite">Overwrite</param>
                                  public void Store(int customer, bool overwrite)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the shared specification example: param elements are paired with the parameters by position, an unnamed element keeps its position, nested elements and parameters without an element are not reported, and names are compared by the value of the identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("RH8102-002")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExamplePairsParameterElementsByPosition()
    {
        const string source = """
                              /// <summary>
                              /// Pair
                              /// </summary>
                              /// <typeparam name="TSecond">Second</typeparam>
                              /// <typeparam name="TFirst">First</typeparam>
                              public class Pair<TFirst, TSecond>
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  /// {|#0:<param name="c">C</param>|}
                                  public void M(int a, int b)
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param>Unnamed</param>
                                  /// <param name="b">B</param>
                                  /// {|#1:<param name="c">Extra</param>|}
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
                                  /// {|#2:<param name="@event">Event</param>|}
                                  public void P(int @class, int @event)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies a param element with an empty or white-space name is not reported and still takes the position of its parameter, so the following element is paired with the next parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyNoDiagnosticForEmptyOrWhiteSpaceNameKeepingItsPosition()
    {
        const string source = """
                              internal class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <param name="">A</param>
                                  /// <param name=" ">B</param>
                                  /// <param name="c">C</param>
                                  /// {|#0:<param name="c">Again</param>|}
                                  public void M(int a, int b, int c)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a parameter without a param element is not reported when the elements written so far follow the parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyNoDiagnosticForParameterWithoutElement()
    {
        const string source = """
                              internal class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <param name="a">A</param>
                                  public void M(int a, int b, int c)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the param elements of constructor, delegate, and indexer declarations are checked against their parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("RH8102-002")]
    public async Task VerifyDiagnosticForConstructorDelegateAndIndexerParameterElements()
    {
        const string source = """
                              /// <summary>Handler</summary>
                              /// {|#0:<param name="other">Other</param>|}
                              internal delegate void Handler(int value);

                              internal class C
                              {
                                  /// <summary>Creates</summary>
                                  /// {|#1:<param name="other">Other</param>|}
                                  public C(int size)
                                  {
                                  }

                                  /// <summary>Item</summary>
                                  /// {|#2:<param name="other">Other</param>|}
                                  public int this[int index] => 0;
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example: a <c>&lt;param&gt;</c> element on a union is reported, because its case types are not parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForParamElementOnUnion()
    {
        const string source = """
                              /// <summary>
                              /// Shape
                              /// </summary>
                              /// {|#0:<param name="circle">Circle</param>|}
                              public union Shape(int, string);
                              """;

        // The compiler cannot write the documentation file for a <param> element on a union (CS1569), so the
        // documentation comments are parsed without the compiler's documentation diagnostics
        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a <c>&lt;param&gt;</c> element on a union is reported under the default documentation mode too, because the rule reads the comment as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyDiagnosticForParamElementOnUnionWhenCompilerFailsToWriteDocumentation()
    {
        const string source = """
                              /// <summary>
                              /// Shape
                              /// </summary>
                              /// {|#0:<param name="circle">Circle</param>|}
                              public union Shape(int, string);
                              """;

        await Verify(source,
                     UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics,
                     Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a param element with a name is reported on declarations of further kinds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("RH8102-002")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsParameterElementsOnFurtherDeclarations()
    {
        const string source = """
                              /// <summary>
                              /// Settings
                              /// </summary>
                              /// {|#0:<param name="path">Path</param>|}
                              public class Settings
                              {
                                  /// <summary>
                                  /// Creates the settings
                                  /// </summary>
                                  /// {|#1:<param name="path">Path</param>|}
                                  public Settings()
                                  {
                                  }

                                  /// <summary>
                                  /// Name
                                  /// </summary>
                                  /// {|#2:<param name="name">Name</param>|}
                                  public string Name { get; set; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element with a name is reported on types, members, enum members, and explicit interface implementations alike
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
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
                                  /// {|#0:<param name="count">Count</param>|}
                                  /// <typeparam>Unnamed</typeparam>
                                  int Count { get; }
                              }

                              /// <summary>
                              /// Color
                              /// </summary>
                              /// {|#1:<param name="shade">Shade</param>|}
                              public enum Color
                              {
                                  /// <summary>
                                  /// Red
                                  /// </summary>
                                  /// {|#2:<param name="shade">Shade</param>|}
                                  /// <param>Unnamed</param>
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
                                  /// <param>Unnamed</param>
                                  ~Service()
                                  {
                                  }

                                  /// <summary>
                                  /// Changed
                                  /// </summary>
                                  /// {|#3:<param name="handler">Handler</param>|}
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

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element with a name that does not belong there is reported on an extension block, and correct elements are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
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
                                  /// <typeparam name="TItem">Element</typeparam>
                                  /// <typeparam>Unnamed</typeparam>
                                  /// {|#0:<param name="list">List</param>|}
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

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: documentation comments on a namespace, an accessor, a parameter, and a local function are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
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
    /// Verifies a param element with a name that does not belong there is reported on a class, but not in front of a namespace, an accessor, a parameter, or a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyParameterElementIsNotReportedInCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <param name="other">Other</param>
                              namespace N
                              {
                                  /// {|#0:<param name="other">Other</param>|}
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <param name="other">Other</param>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <param name="other">Other</param>
                                          int a)
                                      {
                                          /// <param name="other">Other</param>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a param element with a name is reported once on every kind of type, nested and file-local types included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnEveryKindOfType()
    {
        const string source = """
                              /// <summary>Class</summary>
                              /// {|#0:<param name="z">Z</param>|}
                              public class PlainClass
                              {
                                  /// <summary>Nested class</summary>
                                  /// {|#1:<param name="z">Z</param>|}
                                  private class NestedClass
                                  {
                                  }
                              }

                              /// <summary>Class with an empty parameter list</summary>
                              /// {|#2:<param name="z">Z</param>|}
                              public class ClassWithEmptyParameterList();

                              /// <summary>File-local class</summary>
                              /// {|#3:<param name="z">Z</param>|}
                              file class FileLocalClass
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#4:<param name="z">Z</param>|}
                                  public void Run()
                                  {
                                  }
                              }

                              /// <summary>Struct</summary>
                              /// {|#5:<param name="z">Z</param>|}
                              public struct PlainStruct
                              {
                              }

                              /// <summary>Interface</summary>
                              /// {|#6:<param name="z">Z</param>|}
                              public interface IPlainInterface
                              {
                              }

                              /// <summary>Record</summary>
                              /// {|#7:<param name="z">Z</param>|}
                              public record PlainRecord;

                              /// <summary>Record struct</summary>
                              /// {|#8:<param name="z">Z</param>|}
                              public record struct PlainRecordStruct;

                              /// <summary>Delegate</summary>
                              /// {|#9:<param name="z">Z</param>|}
                              public delegate void PlainDelegate();
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifies a param element with a name is reported on an enum and on each of its members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnEveryEnumMember()
    {
        const string source = """
                              /// <summary>Enum</summary>
                              /// {|#0:<param name="z">Z</param>|}
                              public enum PlainEnum
                              {
                                  /// <summary>Red</summary>
                                  /// {|#1:<param name="z">Z</param>|}
                                  Red,

                                  /// <summary>Green</summary>
                                  /// {|#2:<param name="z">Z</param>|}
                                  Green = 5,

                                  /// <summary>Blue</summary>
                                  /// {|#3:<param name="z">Z</param>|}
                                  Blue
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies a param element with a name is reported once on every kind of field, constructor, destructor, and event declaration, also on a field declaration with several variables
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnFieldsConstructorsAndEvents()
    {
        const string source = """
                              using System;

                              public class Service
                              {
                                  /// <summary>Limit</summary>
                                  /// {|#0:<param name="z">Z</param>|}
                                  private const int Limit = 1;

                                  /// <summary>Fields</summary>
                                  /// {|#1:<param name="z">Z</param>|}
                                  public static int A, B;

                                  /// <summary>Creates the static state</summary>
                                  /// {|#2:<param name="z">Z</param>|}
                                  static Service()
                                  {
                                  }

                                  /// <summary>Creates the service</summary>
                                  /// {|#3:<param name="z">Z</param>|}
                                  public Service()
                                  {
                                  }

                                  /// <summary>Releases the service</summary>
                                  /// {|#4:<param name="z">Z</param>|}
                                  ~Service()
                                  {
                                  }

                                  /// <summary>Changed</summary>
                                  /// {|#5:<param name="z">Z</param>|}
                                  public event EventHandler Changed;

                                  /// <summary>Closed</summary>
                                  /// {|#6:<param name="z">Z</param>|}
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

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies a param element with a name is reported once on every kind of property, indexer, method, and operator declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnPropertiesMethodsAndOperators()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<param name="z">Z</param>|}
                                  public int Size { get; }

                                  /// <summary>Item</summary>
                                  /// {|#1:<param name="z">Z</param>|}
                                  public int this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#2:<param name="z">Z</param>|}
                                  public static Service operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#3:<param name="z">Z</param>|}
                                  public static explicit operator int(Service service) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#4:<param name="z">Z</param>|}
                                  protected internal void Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies a param element with a name is reported on every kind of explicit interface implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnEveryKindOfExplicitImplementation()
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
                                  /// {|#0:<param name="z">Z</param>|}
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
                                  /// {|#1:<param name="z">Z</param>|}
                                  int IContract<Service>.Size => 0;

                                  /// <summary>Item</summary>
                                  /// {|#2:<param name="z">Z</param>|}
                                  int IContract<Service>.this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#3:<param name="z">Z</param>|}
                                  static Service IContract<Service>.operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#4:<param name="z">Z</param>|}
                                  static explicit IContract<Service>.operator int(Service value) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#5:<param name="z">Z</param>|}
                                  void IContract<Service>.Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies a param element with a name is reported on each part of a partial type and of partial members, and on each of two extension blocks that the compiler merges
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnEachPartAndMergedExtensionBlock()
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// {|#0:<param name="z">Z</param>|}
                              public partial class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#1:<param name="z">Z</param>|}
                                  public partial int Size { get; }

                                  /// <summary>Runs</summary>
                                  /// {|#2:<param name="z">Z</param>|}
                                  public partial void Run();
                              }

                              /// <remarks>Second part</remarks>
                              /// {|#3:<param name="z">Z</param>|}
                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// {|#4:<param name="z">Z</param>|}
                                  public partial int Size => 0;

                                  /// <remarks>Second part</remarks>
                                  /// {|#5:<param name="z">Z</param>|}
                                  public partial void Run()
                                  {
                                  }
                              }

                              public static class Extensions
                              {
                                  /// <summary>Integer values</summary>
                                  /// {|#6:<param name="z">Z</param>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <remarks>Second block</remarks>
                                  /// {|#7:<param name="z">Z</param>|}
                                  extension(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies a param element with a name is reported on each part of a partial union, also on the part without the case types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForParameterElementOnEachPartOfPartialUnion()
    {
        const string source = """
                              /// <summary>Holder</summary>
                              /// {|#0:<param name="z">Z</param>|}
                              public partial union Holder(int, string);

                              /// <remarks>Second part</remarks>
                              /// {|#1:<param name="z">Z</param>|}
                              public partial union Holder;
                              """;

        // The compiler cannot write the documentation file for a <param> element on a union (CS1569), so the
        // documentation comments are parsed without the compiler's documentation diagnostics
        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the shared specification example: every named param element on a declaration without parameters is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExampleReportsParameterElementsWithoutParameterList()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              /// {|#0:<param name="z">Z</param>|}
                              /// <typeparam name="T">T</typeparam>
                              public class Service
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#1:<param name="a">A</param>|}
                                  /// <typeparam name="T">T</typeparam>
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element is reported on the part of a partial type that does not carry the parameter list, and not on the part that does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExampleReportsParameterElementOnPartWithoutParameterList()
    {
        const string source = """
                              /// <summary>
                              /// Point
                              /// </summary>
                              /// <param name="x">X</param>
                              public partial class Point(int x)
                              {
                                  public int X { get; } = x;
                              }

                              /// <remarks>
                              /// Second part
                              /// </remarks>
                              /// {|#0:<param name="x">X</param>|}
                              public partial class Point
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element on an extension block is reported when the receiver has no name, and not when it names the receiver
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExampleReportsParameterElementOfUnnamedReceiver()
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// <summary>
                                  /// Integer values
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  extension(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Text values
                                  /// </summary>
                                  /// {|#0:<param name="value">Value</param>|}
                                  extension(string)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element named like the argument list keyword is reported in the position of the argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExampleReportsParameterElementNamingArgumentList()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public static class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  /// {|#0:<param name="__arglist">Arguments</param>|}
                                  public static void Run(int a, __arglist)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: a wrong param element is reported on each of two extension blocks that the compiler merges
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsParameterElementOnMergedExtensionBlocks()
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// <summary>
                                  /// Integer values
                                  /// </summary>
                                  /// {|#0:<param name="number">Number</param>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <remarks>
                                  /// Second block
                                  /// </remarks>
                                  /// {|#1:<param name="number">Number</param>|}
                                  extension(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element for the value of a set or init accessor is not reported behind the parameters, and is reported on a get-only property or indexer and on an event
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-021")]
    public async Task VerifySpecificationExampleCountsSetterValueAsLastParameter()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Box
                              /// </summary>
                              public class Box
                              {
                                  /// <summary>
                                  /// Size
                                  /// </summary>
                                  /// <param name="value">New size</param>
                                  public int Size { get; set; }

                                  /// <summary>
                                  /// Width
                                  /// </summary>
                                  /// <param name="value">Initial width</param>
                                  public int Width { get; init; }

                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// {|#0:<param name="value">Count</param>|}
                                  public int Count { get; }

                                  /// <summary>
                                  /// Weight
                                  /// </summary>
                                  /// {|#1:<param name="other">Weight</param>|}
                                  public int Weight { get; set; }

                                  /// <summary>
                                  /// Changed
                                  /// </summary>
                                  /// {|#2:<param name="value">Handler</param>|}
                                  public event EventHandler Changed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="index">Index</param>
                                  /// <param name="value">New item</param>
                                  public int this[int index]
                                  {
                                      get => index;
                                      set
                                      {
                                      }
                                  }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="index">Index</param>
                                  /// {|#3:<param name="value">Item</param>|}
                                  public int this[long index] => 0;
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the shared specification example: a param element for the value of a setter is reported in every position but the last one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-021")]
    public async Task VerifySpecificationExampleReportsMisplacedSetterValue()
    {
        const string source = """
                              /// <summary>
                              /// Grid
                              /// </summary>
                              public class Grid
                              {
                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// {|#0:<param name="value">New item</param>|}
                                  public int this[int index] { get => index; set { } }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// {|#1:<param name="value">New item</param>|}
                                  /// {|#2:<param name="index">Index</param>|}
                                  public int this[long index] { get => 0; set { } }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="x">Column</param>
                                  /// {|#3:<param name="value">New item</param>|}
                                  public int this[int x, int y] { get => 0; set { } }

                                  /// <summary>
                                  /// Size
                                  /// </summary>
                                  /// {|#4:<param name="other">Other</param>|}
                                  /// {|#5:<param name="value">New size</param>|}
                                  public int Size { get; set; }

                                  /// <summary>
                                  /// Width
                                  /// </summary>
                                  /// <param name="value">New width</param>
                                  /// {|#6:<param name="value">New width again</param>|}
                                  public int Width { get; set; }

                                  /// <summary>
                                  /// Height
                                  /// </summary>
                                  /// <param>Unnamed</param>
                                  /// {|#7:<param name="value">New height</param>|}
                                  public int Height { get; set; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies each named param element on a declaration without parameters is reported, while unnamed and nested elements are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyParameterElementsWithoutParametersAreReportedOneByOne()
    {
        const string source = """
                              /// <summary>Contract</summary>
                              /// {|#0:<param name="a">A</param>|}
                              /// <param>Unnamed</param>
                              /// <param name="">Empty</param>
                              /// <param name=" ">White space</param>
                              /// {|#1:<param name="b"/>|}
                              /// {|#2:<param name="a">Again</param>|}
                              /// <remarks>
                              /// <param name="c">Nested</param>
                              /// </remarks>
                              public interface IContract
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the receiver of an extension block is its only parameter, compared by the value of its identifier, so an element behind the first position is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyParameterElementsOfExtensionBlockArePairedWithItsReceiver()
    {
        const string source = """
                              public static class Extensions
                              {
                                  /// <summary>Integer values</summary>
                                  /// <param name="class">Value</param>
                                  /// {|#0:<param name="class">Again</param>|}
                                  /// {|#1:<param name="other">Other</param>|}
                                  extension(int @class)
                                  {
                                  }

                                  /// <summary>Text values</summary>
                                  /// <param>Unnamed</param>
                                  /// {|#2:<param name="value">Value</param>|}
                                  extension(string value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies a param element that names the receiver of an extension block is reported on the members of the block, which do not declare it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-015")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForReceiverElementOnMemberOfExtensionBlock()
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
                                      /// <typeparam name="T">Element</typeparam>
                                      /// {|#0:<param name="values">Values</param>|}
                                      public int Size => 0;

                                      /// <summary>Resets the list</summary>
                                      /// <typeparam name="T">Element</typeparam>
                                      /// {|#1:<param name="values">Values</param>|}
                                      public void Reset()
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the value of a set or init accessor is a parameter whatever the accessibility and the form of the accessor, and in interfaces, explicit implementations, partial properties, and extension blocks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-021")]
    public async Task VerifySetterValueIsParameterWhateverTheAccessorsAndTheKindOfDeclaration()
    {
        const string source = """
                              public interface IContract
                              {
                                  /// <summary>Size</summary>
                                  /// <param name="value">New size</param>
                                  int Size { get; set; }
                              }

                              public partial class Service : IContract
                              {
                                  /// <summary>Size</summary>
                                  /// <param name="value">New size</param>
                                  int IContract.Size { get => 0; set { } }

                                  /// <summary>Width</summary>
                                  /// <param name="value">New width</param>
                                  public int Width { get; private set; }

                                  /// <summary>Height</summary>
                                  /// <param name="value">New height</param>
                                  public int Height { set { } }

                                  /// <summary>Depth</summary>
                                  /// <param name="value">New depth</param>
                                  public partial int Depth { get; set; }

                                  /// <summary>Item</summary>
                                  /// <param name="index">Index</param>
                                  /// <param name="value">New item</param>
                                  public int this[int index] { get => 0; init { } }
                              }

                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// <param name="value">New depth</param>
                                  public partial int Depth { get => 0; set { } }
                              }

                              public static class Extensions
                              {
                                  /// <summary>Services</summary>
                                  /// <param name="service">Service</param>
                                  extension(Service service)
                                  {
                                      /// <summary>Weight</summary>
                                      /// <param name="value">New weight</param>
                                      public int Weight { get => 0; set { } }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a param element named value is reported on properties and indexers without a set or init accessor, and an element behind the value of a setter is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DOC-021")]
    public async Task VerifyDiagnosticForValueElementWithoutSetterAndForElementsBehindSetterValue()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<param name="value">Size</param>|}
                                  public int Size => 0;

                                  /// <summary>Width</summary>
                                  /// {|#1:<param name="value">Width</param>|}
                                  public int Width { get => 0; }

                                  /// <summary>Item</summary>
                                  /// <param name="index">Index</param>
                                  /// {|#2:<param name="value">Item</param>|}
                                  public int this[int index] { get => 0; }

                                  /// <summary>Item</summary>
                                  /// <param name="index">Index</param>
                                  /// <param name="value">New item</param>
                                  /// {|#3:<param name="other">Other</param>|}
                                  public int this[long index] { get => 0; set { } }

                                  /// <summary>Height</summary>
                                  /// <param name="value">New height</param>
                                  /// {|#4:<param name="first">First</param>|}
                                  /// {|#5:<param name="second">Second</param>|}
                                  public int Height { get; set; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies the param elements on the parts of a partial method are judged by the parameter list and the comment of each part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8102-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyParameterElementsOfPartialMethodAreJudgedByEachPartsParameters()
    {
        const string source = """
                              public partial class Service
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#0:<param name="other">Other</param>|}
                                  public partial void Run(int first);

                                  /// <summary>Saves</summary>
                                  /// <param name="first">First</param>
                                  public partial void Save(int first);
                              }

                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// <param name="first">First</param>
                                  public partial void Run(int first)
                                  {
                                  }

                                  /// <remarks>Second part</remarks>
                                  /// {|#1:<param name="first">First</param>|}
                                  public partial void Save(int second)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // Tests
}