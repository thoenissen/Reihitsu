using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer"/>. The sources compile against the
/// real MSTest assembly of this test project and against declarations of the NUnit, xUnit, and TUnit attributes, whose
/// namespaces, base classes, and <c>AttributeUsage</c> are those of the frameworks
/// </summary>
[TestClass]
public class RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzerTests : AnalyzerTestsBase<RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer>
{
    #region Constants

    /// <summary>
    /// Example of RH2010-001: <c>M</c> has 11 data rows, <c>N</c> has 10
    /// </summary>
    private const string ElevenAndTenRows = """
                                            using Microsoft.VisualStudio.TestTools.UnitTesting;

                                            [TestClass]
                                            public class C
                                            {
                                                [TestMethod]
                                                [DataRow(1)]
                                                [DataRow(2)]
                                                [DataRow(3)]
                                                [DataRow(4)]
                                                [DataRow(5)]
                                                [DataRow(6)]
                                                [DataRow(7)]
                                                [DataRow(8)]
                                                [DataRow(9)]
                                                [DataRow(10)]
                                                [DataRow(11)]
                                                public void {|#0:M|}(int value)
                                                {
                                                }

                                                [TestMethod]
                                                [DataRow(1)]
                                                [DataRow(2)]
                                                [DataRow(3)]
                                                [DataRow(4)]
                                                [DataRow(5)]
                                                [DataRow(6)]
                                                [DataRow(7)]
                                                [DataRow(8)]
                                                [DataRow(9)]
                                                [DataRow(10)]
                                                public void {|#1:N|}(int value)
                                                {
                                                }
                                            }
                                            """;

    /// <summary>
    /// Second example of RH2010-005: <c>M</c> has two data rows, and a third one in a build that defines <c>SLOW</c>
    /// </summary>
    private const string ConditionalRow = """
                                          using Microsoft.VisualStudio.TestTools.UnitTesting;

                                          [TestClass]
                                          public class C
                                          {
                                              [TestMethod]
                                              [DataRow(1)]
                                              [DataRow(2)]
                                          #if SLOW
                                              [DataRow(3)]
                                          #endif
                                              public void {|#0:M|}(int value)
                                              {
                                              }
                                          }
                                          """;

    /// <summary>
    /// Defining part of a partial method with one data row
    /// </summary>
    private const string DefiningPart = """
                                        using Microsoft.VisualStudio.TestTools.UnitTesting;

                                        public partial class C
                                        {
                                            [DataRow(1)]
                                            public partial void {|#0:M|}(int value);
                                        }
                                        """;

    /// <summary>
    /// Implementing part of the partial method of <see cref="DefiningPart"/> with two data rows
    /// </summary>
    private const string ImplementingPart = """
                                            using Microsoft.VisualStudio.TestTools.UnitTesting;

                                            public partial class C
                                            {
                                                [DataRow(2)]
                                                [DataRow(3)]
                                                public partial void {|#0:M|}(int value)
                                                {
                                                }
                                            }
                                            """;

    /// <summary>
    /// The attributes of NUnit, xUnit, and TUnit the sources use, in the frameworks' namespaces
    /// </summary>
    private const string OtherTestFrameworks = """
                                               namespace NUnit.Framework
                                               {
                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
                                                   public class TestCaseAttribute(params object[] arguments) : System.Attribute
                                                   {
                                                       public object[] Arguments => arguments;
                                                   }

                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
                                                   public class TestCaseAttribute<T>(T argument) : TestCaseAttribute(argument);

                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
                                                   public class TestCaseSourceAttribute(string sourceName) : System.Attribute
                                                   {
                                                       public string SourceName => sourceName;
                                                   }
                                               }

                                               namespace Xunit
                                               {
                                                   [System.AttributeUsage(System.AttributeTargets.Method)]
                                                   public class TheoryAttribute : System.Attribute;

                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
                                                   public abstract class DataAttribute : System.Attribute;

                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
                                                   public sealed class InlineDataAttribute(params object[] data) : DataAttribute
                                                   {
                                                       public object[] Data => data;
                                                   }

                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
                                                   public sealed class MemberDataAttribute(string memberName) : DataAttribute
                                                   {
                                                       public string MemberName => memberName;
                                                   }
                                               }

                                               namespace TUnit.Core
                                               {
                                                   [System.AttributeUsage(System.AttributeTargets.Method)]
                                                   public class TestAttribute : System.Attribute;

                                                   [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
                                                   public sealed class ArgumentsAttribute(params object[] values) : System.Attribute
                                                   {
                                                       public object[] Values => values;
                                                   }
                                               }
                                               """;

    #endregion // Constants

    #region Tests — limit (RH2010-001)

    /// <summary>
    /// Verifies the example of RH2010-001: without a configuration file, a method with 11 data rows is reported against
    /// the default limit of 10, and one with 10 is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-001")]
    public async Task DefaultLimitIsTen()
    {
        await VerifyRows(ElevenAndTenRows.Replace("{|#1:N|}", "N"), null, DataRows(0, 11, 10, "DynamicData"));
    }

    /// <summary>
    /// Verifies that a configured limit of 11 accepts both a method with 11 data rows and one with 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-001")]
    public async Task ConfiguredLimitEqualToTheRowsIsAccepted()
    {
        await VerifyRows(ElevenAndTenRows.Replace("{|#0:M|}", "M").Replace("{|#1:N|}", "N"), Limit(11));
    }

    /// <summary>
    /// Verifies that a configured limit of 9 reports the method with 11 data rows and the one with 10, each with its
    /// own number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-001")]
    public async Task ConfiguredLimitBelowTheRowsReportsBothMethods()
    {
        await VerifyRows(ElevenAndTenRows,
                         Limit(9),
                         DataRows(0, 11, 9, "DynamicData"),
                         DataRows(1, 10, 9, "DynamicData"));
    }

    /// <summary>
    /// Verifies that the default limit of 10 applies when the setting has no valid value, or when only another limit is
    /// set
    /// </summary>
    /// <param name="configuration">Text of <c>reihitsu.json</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-001")]
    [DataRow("""{ "design": { "maximumTestMethodDataRows": 0 } }""")]
    [DataRow("""{ "design": { "maximumTestMethodDataRows": "9" } }""")]
    [DataRow("""{ "design": { "maximumTestMethodLines": 1 } }""")]
    public async Task SettingWithoutValidValueKeepsTheDefault(string configuration)
    {
        await VerifyRows(ElevenAndTenRows.Replace("{|#1:N|}", "N"), configuration, DataRows(0, 11, 10, "DynamicData"));
    }

    /// <summary>
    /// Verifies that the same limit applies in a test project and in a project that is not one, with the default and
    /// with a configured limit
    /// </summary>
    /// <param name="globalConfiguration">Global analyzer option that states the kind of the project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-001")]
    [DataRow("build_property.IsTestProject = true")]
    [DataRow("build_property.IsTestingPlatformApplication = true")]
    [DataRow("build_property.IsTestProject = false")]
    public async Task KindOfProjectDoesNotChangeTheLimit(string globalConfiguration)
    {
        await VerifyInProject(ElevenAndTenRows.Replace("{|#1:N|}", "N"), null, globalConfiguration, DataRows(0, 11, 10, "DynamicData"));
        await VerifyInProject(ElevenAndTenRows,
                              Limit(9),
                              globalConfiguration,
                              DataRows(0, 11, 9, "DynamicData"),
                              DataRows(1, 10, 9, "DynamicData"));
    }

    #endregion // Tests — limit (RH2010-001)

    #region Tests — data rows (RH2010-002)

    /// <summary>
    /// Verifies the MSTest example of RH2010-002: rows in one list, an ignored row, an alias, and a derived class
    /// count; rows of an overridden method, a row behind <c>return:</c>, and a class of the same name in another
    /// namespace do not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    [Requirement("RH2010-006")]
    public async Task RowsAreRecognizedByTheResolvedClass()
    {
        const string source = """
                              using System;
                              using Microsoft.VisualStudio.TestTools.UnitTesting;
                              using Row = Microsoft.VisualStudio.TestTools.UnitTesting.DataRowAttribute;

                              [AttributeUsage(AttributeTargets.Method | AttributeTargets.ReturnValue, AllowMultiple = true)]
                              public class SpecialRowAttribute : DataRowAttribute
                              {
                                  public SpecialRowAttribute(int value)
                                      : base(value)
                                  {
                                  }
                              }

                              [TestClass]
                              public class B
                              {
                                  [TestMethod]
                                  [DataRow(1), DataRow(2, IgnoreMessage = "Not supported yet")]
                                  public virtual void {|#0:Inherited|}(int value)
                                  {
                                  }

                                  [TestMethod]
                                  [Row(1)]
                                  [SpecialRow(2)]
                                  public void {|#1:Resolved|}(int value)
                                  {
                                  }
                              }

                              [TestClass]
                              public class C : B
                              {
                                  public override void Inherited(int value)
                                  {
                                  }

                                  [TestMethod]
                                  [DataRow(1)]
                                  [return: SpecialRow(2)]
                                  public void Returned(int value)
                                  {
                                  }

                                  [TestMethod]
                                  [Other.DataRow(1)]
                                  [Other.DataRow(2)]
                                  public void Unrelated()
                                  {
                                  }
                              }

                              namespace Other
                              {
                                  [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
                                  public class DataRowAttribute : Attribute
                                  {
                                      public DataRowAttribute(int value)
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"), DataRows(1, 2, 1, "DynamicData"));
    }

    /// <summary>
    /// Verifies the NUnit example of RH2010-002 and its message in RH2010-006: a plain and a generic <c>[TestCase]</c>
    /// count, and the message names <c>[TestCaseSource]</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    [Requirement("RH2010-006")]
    public async Task NUnitRowsAreCounted()
    {
        const string source = """
                              using NUnit.Framework;

                              public class C
                              {
                                  [TestCase(1)]
                                  [TestCase<int>(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "TestCaseSource"));
    }

    /// <summary>
    /// Verifies the xUnit example of RH2010-002 and its message in RH2010-006: each <c>[InlineData]</c> counts, and the
    /// message names <c>[MemberData]</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    [Requirement("RH2010-006")]
    public async Task XunitRowsAreCounted()
    {
        const string source = """
                              using Xunit;

                              public class C
                              {
                                  [Theory]
                                  [InlineData(1)]
                                  [InlineData(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "MemberData"));
    }

    /// <summary>
    /// Verifies the override example of RH2010-002: a row of the overridden method does not count for the overriding
    /// one, although xUnit declares its attribute as inherited
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    public async Task RowsOfAnOverriddenMethodAreNotCounted()
    {
        const string source = """
                              using Xunit;

                              public class B
                              {
                                  [Theory]
                                  [InlineData(1)]
                                  public virtual void M(int value)
                                  {
                                  }
                              }

                              public class C : B
                              {
                                  [InlineData(2)]
                                  public override void M(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1));
    }

    /// <summary>
    /// Verifies that a qualified name, the suffix <c>Attribute</c>, an explicit <c>method:</c> target, and a display
    /// name change nothing: each attribute is one row
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    public async Task SpellingOfTheAttributeDoesNotMatter()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public class C
                              {
                                  [Microsoft.VisualStudio.TestTools.UnitTesting.DataRow(1)]
                                  [global::Microsoft.VisualStudio.TestTools.UnitTesting.DataRowAttribute(2)]
                                  [DataRowAttribute(3)]
                                  [method: DataRow(4)]
                                  [DataRow(5, DisplayName = "Five")]
                                  public void {|#0:M|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 5, 1, "DynamicData"));
    }

    /// <summary>
    /// Verifies that a class derived from a framework's class over another class counts, and that the framework named
    /// is the one it derives from
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    [Requirement("RH2010-006")]
    public async Task IndirectlyDerivedRowsAreCounted()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;
                              using NUnit.Framework;

                              public class BaseRowAttribute(int value) : DataRowAttribute(value);

                              public sealed class LeafRowAttribute(int value) : BaseRowAttribute(value);

                              public class BaseCaseAttribute(int value) : TestCaseAttribute(value);

                              public sealed class LeafCaseAttribute(int value) : BaseCaseAttribute(value);

                              public class C
                              {
                                  [LeafRow(1)]
                                  [LeafRow(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }

                                  [LeafCase(1)]
                                  [LeafCase(2)]
                                  public void {|#1:N|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"), DataRows(1, 2, 1, "TestCaseSource"));
    }

    /// <summary>
    /// Verifies that <c>[Arguments]</c> of TUnit is no data row
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    public async Task RowsOfAnotherFrameworkAreNotCounted()
    {
        const string source = """
                              public class C
                              {
                                  [TUnit.Core.Test]
                                  [TUnit.Core.Arguments(1)]
                                  [TUnit.Core.Arguments(2)]
                                  public void Other(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1));
    }

    /// <summary>
    /// Verifies that an attribute the compiler resolves to no class is no data row, whatever its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-002")]
    public async Task UnresolvedAttributesAreNotCounted()
    {
        const string source = """
                              public class C
                              {
                                  [DataRow(1)]
                                  [DataRow(2)]
                                  public void M(int value)
                                  {
                                  }

                                  [NUnit.Framework.TestCase(1)]
                                  [TestCase(2)]
                                  [InlineData(3)]
                                  public void N(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source,
                     test =>
                     {
                         Configure(test, Limit(1));
                         test.CompilerDiagnostics = CompilerDiagnostics.None;
                     });
    }

    #endregion // Tests — data rows (RH2010-002)

    #region Tests — data sources (RH2010-003)

    /// <summary>
    /// Verifies the example of RH2010-003: a data source is no data row, and the rows beside one are counted without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-003")]
    public async Task CasesOfADynamicDataSourceAreNotCounted()
    {
        const string source = """
                              using System.Collections.Generic;
                              using Microsoft.VisualStudio.TestTools.UnitTesting;

                              [TestClass]
                              public class C
                              {
                                  public static IEnumerable<object[]> Cases()
                                  {
                                      yield return [1];
                                      yield return [2];
                                      yield return [3];
                                  }

                                  [TestMethod]
                                  [DynamicData(nameof(Cases))]
                                  public void M(int value)
                                  {
                                  }

                                  [TestMethod]
                                  [DataRow(4)]
                                  [DataRow(5)]
                                  [DynamicData(nameof(Cases))]
                                  public void {|#0:N|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"));
    }

    /// <summary>
    /// Verifies, for each framework, that a method with one data row and two data sources has one data row and is not
    /// reported against a limit of 1
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-003")]
    public async Task DataSourceBesideOneRowIsNotCounted()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;

                              public class C
                              {
                                  public static object[][] Cases => [[1], [2]];

                                  [DataRow(1)]
                                  [DynamicData(nameof(Cases))]
                                  [DynamicData(nameof(Cases))]
                                  public void M(int value)
                                  {
                                  }

                                  [NUnit.Framework.TestCase(1)]
                                  [NUnit.Framework.TestCaseSource(nameof(Cases))]
                                  [NUnit.Framework.TestCaseSource(nameof(Cases))]
                                  public void N(int value)
                                  {
                                  }

                                  [Xunit.InlineData(1)]
                                  [Xunit.MemberData(nameof(Cases))]
                                  [Xunit.MemberData(nameof(Cases))]
                                  public void O(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1));
    }

    #endregion // Tests — data sources (RH2010-003)

    #region Tests — judged declarations (RH2010-004)

    /// <summary>
    /// Verifies the example of RH2010-004: a method without a test attribute is judged; a local function, a lambda
    /// expression, a finalizer, a field-like event, an accessor, and an operator are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    public async Task OnlyTheMethodDeclarationIsJudged()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              [TestClass]
                              public class C
                              {
                                  [DataRow(1)]
                                  [DataRow(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                      [DataRow(1)]
                                      [DataRow(2)]
                                      static void Local(int input)
                                      {
                                      }

                                      var lambda = [DataRow(1)] [DataRow(2)] (int input) => input;

                                      Local(lambda(value));
                                  }

                                  [DataRow(1)]
                                  [DataRow(2)]
                                  ~C()
                                  {
                                  }

                                  [method: DataRow(1)]
                                  [method: DataRow(2)]
                                  public event System.Action E;

                                  public int P
                                  {
                                      [DataRow(1)]
                                      [DataRow(2)]
                                      get => 0;
                                  }

                                  [DataRow(1)]
                                  [DataRow(2)]
                                  public static C operator +(C left, C right) => left;
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"));
    }

    /// <summary>
    /// Verifies that <c>set</c>, <c>init</c>, <c>add</c>, and <c>remove</c> accessors, the accessor of an indexer, and
    /// a conversion operator are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    public async Task OtherAccessorsAndConversionOperatorsAreNotJudged()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public class C
                              {
                                  public int P
                                  {
                                      get => 0;
                                      [DataRow(1), DataRow(2)]
                                      set { }
                                  }

                                  public int Q
                                  {
                                      get => 0;
                                      [DataRow(1), DataRow(2)]
                                      init { }
                                  }

                                  public int this[int index]
                                  {
                                      [DataRow(1), DataRow(2)]
                                      get => index;
                                  }

                                  public event System.Action E
                                  {
                                      [DataRow(1), DataRow(2)]
                                      add { }
                                      [DataRow(1), DataRow(2)]
                                      remove { }
                                  }

                                  [DataRow(1), DataRow(2)]
                                  public static implicit operator int(C value) => 0;
                              }
                              """;

        await VerifyRows(source, Limit(1));
    }

    /// <summary>
    /// Verifies that a constructor, a property, and every other declaration on which only a derived class with a wider
    /// <c>AttributeUsage</c> compiles are not judged, while a method beside them is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    public async Task DeclarationsOnlyADerivedRowFitsAreNotJudged()
    {
        const string source = """
                              using System;
                              using Microsoft.VisualStudio.TestTools.UnitTesting;

                              [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                              public class AnyRowAttribute : DataRowAttribute
                              {
                                  public AnyRowAttribute(int value)
                                      : base(value)
                                  {
                                  }
                              }

                              [AnyRow(1), AnyRow(2)]
                              public class C
                              {
                                  [AnyRow(1), AnyRow(2)]
                                  public int F;

                                  [AnyRow(1), AnyRow(2)]
                                  public C([AnyRow(1), AnyRow(2)] int value)
                                  {
                                  }

                                  [AnyRow(1), AnyRow(2)]
                                  public int P { get; set; }

                                  [AnyRow(1), AnyRow(2)]
                                  public int this[int index] => index;

                                  [AnyRow(1), AnyRow(2)]
                                  public event Action E;

                                  [AnyRow(1), AnyRow(2)]
                                  public delegate void D();

                                  [AnyRow(1), AnyRow(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }

                                  public void N<[AnyRow(1), AnyRow(2)] T>([AnyRow(1), AnyRow(2)] int value)
                                  {
                                  }
                              }

                              [method: AnyRow(1), AnyRow(2)]
                              public class Primary(int value)
                              {
                                  public int Value => value;
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"));
    }

    /// <summary>
    /// Verifies that a local function in top-level statements is not judged, although no method declaration surrounds
    /// it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    public async Task LocalFunctionInTopLevelStatementsIsNotJudged()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              Local(1);

                              [DataRow(1)]
                              [DataRow(2)]
                              static void Local(int input)
                              {
                              }
                              """;

        await Verify(source,
                     test =>
                     {
                         Configure(test, Limit(1));
                         test.TestState.OutputKind = OutputKind.ConsoleApplication;
                     });
    }

    /// <summary>
    /// Verifies that a method declaration is judged in a struct, a record, an interface, a nested type, and a generic
    /// type, with and without a body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    public async Task MethodOfEveryKindOfTypeIsJudged()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public struct S
                              {
                                  [DataRow(1), DataRow(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }
                              }

                              public record R
                              {
                                  [DataRow(1), DataRow(2)]
                                  public void {|#1:M|}(int value) => value.ToString();
                              }

                              public interface IContract
                              {
                                  [DataRow(1), DataRow(2)]
                                  void {|#2:M|}(int value);
                              }

                              public abstract class Outer<T>
                              {
                                  [DataRow(1), DataRow(2)]
                                  public abstract void {|#3:M|}(int value);

                                  private class Nested
                                  {
                                      [DataRow(1), DataRow(2)]
                                      public void {|#4:M|}<TValue>(int value)
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), Enumerable.Range(0, 5).Select(key => DataRows(key, 2, 1, "DynamicData")).ToArray());
    }

    /// <summary>
    /// Verifies that an explicit interface implementation, an <c>extern</c> method, an extension method, and a method
    /// with a verbatim name are judged, each reported on its identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    [Requirement("RH2010-005")]
    public async Task MethodOfEveryFormIsJudged()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public interface IContract
                              {
                                  void M(int value);
                              }

                              public class C : IContract
                              {
                                  [DataRow(1), DataRow(2)]
                                  void IContract.{|#0:M|}(int value)
                                  {
                                  }

                                  [DataRow(1), DataRow(2)]
                                  public static extern void {|#1:Native|}(int value);

                                  [DataRow(1), DataRow(2)]
                                  public void {|#2:@event|}(int value)
                                  {
                                  }
                              }

                              public static class Extensions
                              {
                                  [DataRow(1), DataRow(2)]
                                  public static void {|#3:Extend|}(this int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), Enumerable.Range(0, 4).Select(key => DataRows(key, 2, 1, "DynamicData")).ToArray());
    }

    /// <summary>
    /// Verifies that a method in an <c>extension</c> block, for which the compiler declares a second, static method, is
    /// one method with one diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-004")]
    [Requirement("RH2010-005")]
    public async Task MethodInAnExtensionBlockIsReportedOnce()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public static class Extensions
                              {
                                  extension(string text)
                                  {
                                      [DataRow(1)]
                                      [DataRow(2)]
                                      public void {|#0:M|}(int value)
                                      {
                                      }

                                      [DataRow(1)]
                                      [DataRow(2)]
                                      public static void {|#1:N|}(int value)
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"), DataRows(1, 2, 1, "DynamicData"));
    }

    #endregion // Tests — judged declarations (RH2010-004)

    #region Tests — one diagnostic per method (RH2010-005)

    /// <summary>
    /// Verifies the first example of RH2010-005: the rows of both parts count together; the defining part is reported
    /// when no part exceeds the limit alone, and the implementing part when it does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task RowsOfBothPartsOfAPartialMethodAreAddedUp()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              [TestClass]
                              public partial class C
                              {
                                  [TestMethod]
                                  [DataRow(1)]
                                  [DataRow(2)]
                                  public partial void {|#0:M|}(int value);

                                  [DataRow(3)]
                                  public partial void M(int value)
                                  {
                                  }

                                  [TestMethod]
                                  public partial void N(int value);

                                  [DataRow(1)]
                                  [DataRow(2)]
                                  [DataRow(3)]
                                  public partial void {|#1:N|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(2), DataRows(0, 3, 2, "DynamicData"), DataRows(1, 3, 2, "DynamicData"));
    }

    /// <summary>
    /// Verifies that a partial method whose parts together have exactly as many rows as the limit is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task PartialMethodAtTheLimitIsNotReported()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public partial class C
                              {
                                  [DataRow(1)]
                                  public partial void M(int value);

                                  [DataRow(2)]
                                  public partial void M(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(2));
    }

    /// <summary>
    /// Verifies that the defining part is reported also when the implementing part stands first, whether no part, both
    /// parts, or only the defining part exceeds the limit alone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task OrderOfThePartsDoesNotChangeTheReportedPart()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public partial class C
                              {
                                  [DataRow(1)]
                                  public partial void Neither(int value)
                                  {
                                  }

                                  [DataRow(2), DataRow(3)]
                                  public partial void {|#0:Neither|}(int value);

                                  [DataRow(1), DataRow(2), DataRow(3)]
                                  public partial void Both(int value)
                                  {
                                  }

                                  [DataRow(4), DataRow(5), DataRow(6)]
                                  public partial void {|#1:Both|}(int value);

                                  public partial void Defining(int value)
                                  {
                                  }

                                  [DataRow(1), DataRow(2), DataRow(3)]
                                  public partial void {|#2:Defining|}(int value);
                              }
                              """;

        await VerifyRows(source,
                         Limit(2),
                         DataRows(0, 3, 2, "DynamicData"),
                         DataRows(1, 6, 2, "DynamicData"),
                         DataRows(2, 3, 2, "DynamicData"));
    }

    /// <summary>
    /// Verifies that the part that exceeds the limit alone is found by its data rows, not by a data source or an
    /// attribute of the return value on the other part, and that the number is that of both parts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task PartIsChosenByItsDataRowsOnly()
    {
        const string source = """
                              using System;
                              using Microsoft.VisualStudio.TestTools.UnitTesting;

                              [AttributeUsage(AttributeTargets.Method | AttributeTargets.ReturnValue, AllowMultiple = true)]
                              public class SpecialRowAttribute(int value) : DataRowAttribute(value);

                              public partial class C
                              {
                                  public static object[][] Cases => [[1], [2]];

                                  [DataRow(1)]
                                  [DynamicData(nameof(Cases))]
                                  [return: SpecialRow(2)]
                                  public partial void M(int value);

                                  [DataRow(3)]
                                  [DataRow(4)]
                                  [SpecialRow(5)]
                                  public partial void {|#0:M|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(2), DataRows(0, 4, 2, "DynamicData"));
    }

    /// <summary>
    /// Verifies that a partial method that has only a defining part is judged by the rows of that part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task PartialMethodWithoutImplementingPartIsJudged()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public partial class C
                              {
                                  [DataRow(1)]
                                  [DataRow(2)]
                                  partial void {|#0:M|}(int value);
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "DynamicData"));
    }

    /// <summary>
    /// Verifies that the rows of parts in two files are added up, and that the defining part is reported whichever file
    /// holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task PartsInTwoFilesAreAddedUp()
    {
        await VerifyParts(DefiningPart, ImplementingPart.Replace("{|#0:M|}", "M"), "/0/Other.cs", DataRows(0, 3, 2, "DynamicData"));
        await VerifyParts(ImplementingPart.Replace("{|#0:M|}", "M"), DefiningPart, "/0/Other.cs", DataRows(0, 3, 2, "DynamicData"));
    }

    /// <summary>
    /// Verifies that the rows of a part in a generated file count, and that the diagnostic stands on the other part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task PartInGeneratedCodeIsCountedAndNotReported()
    {
        await VerifyParts(ImplementingPart, DefiningPart.Replace("{|#0:M|}", "M"), "/0/Part.g.cs", DataRows(0, 3, 2, "DynamicData"));
        await VerifyParts(DefiningPart, ImplementingPart.Replace("{|#0:M|}", "M"), "/0/Part.g.cs", DataRows(0, 3, 2, "DynamicData"));
    }

    /// <summary>
    /// Verifies that the diagnostic stands on the part outside generated code also when that part has no data row and
    /// only the generated part exceeds the limit
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task GeneratedPartThatExceedsTheLimitAloneIsNotReported()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;


                              public partial class C
                              {
                                  public partial void {|#0:M|}(int value)
                                  {
                                  }
                              }
                              """;

        const string generated = """
                                 using Microsoft.VisualStudio.TestTools.UnitTesting;

                                 public partial class C
                                 {
                                     [DataRow(1), DataRow(2), DataRow(3)]
                                     public partial void M(int value);
                                 }
                                 """;

        await VerifyParts(source, generated, "/0/Part.g.cs", DataRows(0, 3, 2, "DynamicData"));
    }

    /// <summary>
    /// Verifies the second example of RH2010-005: a row that a conditional directive excludes does not count, and
    /// counts in a build that defines the symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-005")]
    public async Task RowsInExcludedCodeAreNotCounted()
    {
        await VerifyRows(ConditionalRow.Replace("{|#0:M|}", "M"), Limit(2));
        await VerifyRows($"#define SLOW\n{ConditionalRow}", Limit(2), DataRows(0, 3, 2, "DynamicData"));
    }

    #endregion // Tests — one diagnostic per method (RH2010-005)

    #region Tests — named data source (RH2010-006)

    /// <summary>
    /// Verifies the second example of RH2010-006: of rows of two frameworks, the first decides which data source is
    /// named, in both orders
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-006")]
    public async Task FirstRowDecidesBetweenTwoFrameworks()
    {
        const string source = """
                              public class C
                              {
                                  [NUnit.Framework.TestCase(1)]
                                  [Xunit.InlineData(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }

                                  [Xunit.InlineData(1)]
                                  [NUnit.Framework.TestCase(2)]
                                  public void {|#1:N|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "TestCaseSource"), DataRows(1, 2, 1, "MemberData"));
    }

    /// <summary>
    /// Verifies that the first of three rows decides, not the middle one, the last one, or the framework with the most
    /// rows, and that the number is that of all rows
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-006")]
    public async Task FirstOfThreeRowsDecides()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;
                              using NUnit.Framework;
                              using Xunit;

                              public class C
                              {
                                  [DataRow(1)]
                                  [TestCase(2)]
                                  [InlineData(3)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }

                                  [TestCase(1), InlineData(2), DataRow(3)]
                                  public void {|#1:N|}(int value)
                                  {
                                  }

                                  [InlineData(1)]
                                  [DataRow(2)]
                                  [DataRow(2)]
                                  public void {|#2:O|}(int value)
                                  {
                                  }

                                  [TestCase(1)]
                                  [InlineData(1)]
                                  [TestCase(1)]
                                  public void {|#3:P|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source,
                         Limit(1),
                         DataRows(0, 3, 1, "DynamicData"),
                         DataRows(1, 3, 1, "TestCaseSource"),
                         DataRows(2, 3, 1, "MemberData"),
                         DataRows(3, 3, 1, "TestCaseSource"));
    }

    /// <summary>
    /// Verifies that an attribute in front of the first data row that is no data row, such as a test attribute or a
    /// data source of another framework, does not decide
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-006")]
    public async Task AttributesInFrontOfTheFirstRowDoNotDecide()
    {
        const string source = """
                              using Microsoft.VisualStudio.TestTools.UnitTesting;

                              public class C
                              {
                                  public static object[][] Cases => [[1], [2]];

                                  [TestMethod]
                                  [DynamicData(nameof(Cases))]
                                  [NUnit.Framework.TestCase(1)]
                                  [Xunit.InlineData(2)]
                                  public void {|#0:M|}(int value)
                                  {
                                  }

                                  [NUnit.Framework.TestCaseSource(nameof(Cases))]
                                  [Xunit.Theory]
                                  [Xunit.InlineData(1)]
                                  [DataRow(2)]
                                  public void {|#1:N|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "TestCaseSource"), DataRows(1, 2, 1, "MemberData"));
    }

    /// <summary>
    /// Verifies the third example of RH2010-006: the implementing part stands first in the file, and the row of the
    /// defining part decides, or the first row of the implementing part when the defining part has none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-006")]
    public async Task RowOfTheDefiningPartDecidesWhenTheImplementingPartStandsFirst()
    {
        const string source = """
                              public partial class C
                              {
                                  [Xunit.InlineData(1)]
                                  public partial void M(int value)
                                  {
                                  }

                                  [NUnit.Framework.TestCase(2)]
                                  public partial void {|#0:M|}(int value);

                                  [Xunit.InlineData(1)]
                                  [NUnit.Framework.TestCase(2)]
                                  public partial void {|#1:N|}(int value)
                                  {
                                  }

                                  public partial void N(int value);
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "TestCaseSource"), DataRows(1, 2, 1, "MemberData"));
    }

    /// <summary>
    /// Verifies that the text is the same when the defining part stands first in the file, and that the first row of the
    /// implementing part decides there too when the defining part has none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-006")]
    public async Task RowOfTheDefiningPartDecidesWhenTheDefiningPartStandsFirst()
    {
        const string source = """
                              public partial class C
                              {
                                  [NUnit.Framework.TestCase(2)]
                                  public partial void {|#0:M|}(int value);

                                  [Xunit.InlineData(1)]
                                  public partial void M(int value)
                                  {
                                  }

                                  public partial void N(int value);

                                  [Xunit.InlineData(1)]
                                  [NUnit.Framework.TestCase(2)]
                                  public partial void {|#1:N|}(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRows(source, Limit(1), DataRows(0, 2, 1, "TestCaseSource"), DataRows(1, 2, 1, "MemberData"));
    }

    /// <summary>
    /// Verifies that the first of three rows, the one of the defining part, decides for parts in two files, whichever
    /// file comes first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2010-006")]
    public async Task RowOfTheDefiningPartDecidesForPartsInTwoFiles()
    {
        const string definingPart = """
                                    public partial class C
                                    {
                                        [NUnit.Framework.TestCase(1)]
                                        public partial void {|#0:M|}(int value);
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class C
                                        {
                                            [Xunit.InlineData(2)]
                                            [Microsoft.VisualStudio.TestTools.UnitTesting.DataRow(3)]
                                            public partial void M(int value)
                                            {
                                            }
                                        }
                                        """;

        await VerifyParts(definingPart, implementingPart, "/0/Other.cs", DataRows(0, 3, 2, "TestCaseSource"));
        await VerifyParts(implementingPart, definingPart, "/0/Other.cs", DataRows(0, 3, 2, "TestCaseSource"));
    }

    #endregion // Tests — named data source (RH2010-006)

    #region Methods

    /// <summary>
    /// Creates the text of a configuration file that sets the data row limit
    /// </summary>
    /// <param name="limit">Limit</param>
    /// <returns>Text of <c>reihitsu.json</c></returns>
    private static string Limit(int limit)
    {
        return $$"""{ "design": { "maximumTestMethodDataRows": {{limit}} } }""";
    }

    /// <summary>
    /// Creates the expected diagnostic of a method, with the message that states the data rows, the limit, and the data source
    /// </summary>
    /// <param name="markupKey">Markup key of the method's identifier</param>
    /// <param name="rows">Number of data rows</param>
    /// <param name="limit">Limit that applies</param>
    /// <param name="dataSource">Name of the attribute the message recommends</param>
    /// <returns>Expected diagnostic</returns>
    private static DiagnosticResult DataRows(int markupKey, int rows, int limit, string dataSource)
    {
        return Diagnostic(RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer.DiagnosticId).WithLocation(markupKey,
                                                                                                             DiagnosticLocationOptions.InterpretAsMarkupKey)
                                                                                               .WithMessage(string.Format(MessageFormat,
                                                                                                                          rows,
                                                                                                                          limit,
                                                                                                                          dataSource));
    }

    /// <summary>
    /// Lets a test compile against the test frameworks and gives it a configuration file
    /// </summary>
    /// <param name="test">Test</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c>, or <see langword="null"/> for none</param>
    private static void Configure(CSharpAnalyzerVerifierTest<RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer> test, string configuration)
    {
        test.TestState.AdditionalReferences.Add(MetadataReference.CreateFromFile(typeof(DataRowAttribute).Assembly.Location));
        test.TestState.Sources.Add(("/0/OtherTestFrameworks.cs", OtherTestFrameworks));

        if (configuration != null)
        {
            test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
        }
    }

    /// <summary>
    /// Verifies the diagnostics of a source
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c>, or <see langword="null"/> for none</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRows(string source, string configuration, params DiagnosticResult[] expected)
    {
        await Verify(source, test => Configure(test, configuration), expected);
    }

    /// <summary>
    /// Verifies the diagnostics of a source in a project with a global analyzer option
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c>, or <see langword="null"/> for none</param>
    /// <param name="globalConfiguration">Global analyzer option of the project</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInProject(string source, string configuration, string globalConfiguration, params DiagnosticResult[] expected)
    {
        await Verify(source,
                     test =>
                     {
                         Configure(test, configuration);
                         test.TestState.AnalyzerConfigFiles.Add(("/.globalconfig", $"is_global = true\n{globalConfiguration}\n"));
                     },
                     expected);
    }

    /// <summary>
    /// Verifies the diagnostics of a partial method whose parts lie in two files, against a limit of 2
    /// </summary>
    /// <param name="source">Source of the first file, with markup</param>
    /// <param name="otherSource">Source of the second file, with markup</param>
    /// <param name="otherPath">Path of the second file</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyParts(string source, string otherSource, string otherPath, params DiagnosticResult[] expected)
    {
        await Verify(source,
                     test =>
                     {
                         Configure(test, Limit(2));
                         test.TestState.Sources.Add((otherPath, otherSource));
                     },
                     expected);
    }

    #endregion // Methods
}