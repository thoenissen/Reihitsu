using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Design;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer"/> and <see cref="RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider"/>: what is reported, the field the fix writes, and the properties whose type or accessors withhold the fix
/// </summary>
[TestClass]
public class RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer, RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix, which renames the property through the solution, is not offered when another document that holds a
    /// <c>partial</c> part of the type and a reference to the property holds a comment that another build compiles as code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task NoFixIsOfferedWhenAPartialPartInAnotherDocumentHoldsAHidingCarrier()
    {
        const string source = """
                              internal partial class C
                              {
                                  private int {|RH2001:Value|} { get; set; }
                              }
                              """;
        const string otherSource = """
                                   internal partial class C
                                   {
                                       public int M()
                                       {
                                   #if !X
                                           /*
                                   #else
                                           var s = @"
                                           */
                                           int c = 1; //";
                                   #endif
                                           return Value;
                                       }
                                   }
                                   """;

        await Verify(source,
                     source,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSource));
                     });
    }

    /// <summary>
    /// Verifies that a private auto-property is reported and converted to a backing field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-001")]
    [Requirement("RH2001-003")]
    [Requirement("RH2001-004")]
    public async Task VerifyPrivateAutoPropertyDiagnostic()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        private bool {|#0:PrivateAutoProperty|} { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH2001
                                      {
                                          private bool _privateAutoProperty;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that modifiers and initializers are preserved for supported property shapes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyPrivateStaticAutoPropertyCodeFixPreservesModifiersAndInitializer()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        private static string {|#0:CacheKey|} { get; set; } = "cached";
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH2001
                                      {
                                          private static string _cacheKey = "cached";
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that get-only auto-properties are converted to readonly fields
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyPrivateGetOnlyAutoPropertyCodeFixCreatesReadonlyField()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        private int {|#0:Count|} { get; } = 1;
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH2001
                                      {
                                          private readonly int _count = 1;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that attributed private auto-properties are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task AttributedPrivateAutoPropertyIsNotReported()
    {
        const string testData = """
                                using System;

                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        [Obsolete]
                                        private int Value { get; set; }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the property is still converted to a field when renamed references precede the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    /// <remarks>
    /// Renamed references before the declaration shift its start offset. The fix must re-locate the declaration
    /// reliably (not via span arithmetic) so the field conversion is not silently dropped in favour of a rename only
    /// </remarks>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyPrivateAutoPropertyCodeFixConvertsFieldWhenReferencesPrecedeDeclaration()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        public int Sum()
                                        {
                                            return Value + Value + Value + Value + Value + Value + Value + Value + Value + Value + Value + Value + Value + Value + Value + Value;
                                        }

                                        private int {|#0:Value|} { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH2001
                                      {
                                          public int Sum()
                                          {
                                              return _value + _value + _value + _value + _value + _value + _value + _value + _value + _value + _value + _value + _value + _value + _value + _value;
                                          }

                                          private int _value;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that init-only auto-properties do not receive an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-005")]
    public async Task NoCodeFixForInitOnlyPrivateAutoProperty()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        private int Value { get; init; }
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .Single()
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that explicit interface implementation auto-properties are not reported, since converting them to
    /// a field would break the interface implementation (CS0535)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task ExplicitInterfaceImplementationAutoPropertyIsNotReported()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal interface IFoo
                                    {
                                        int X { get; set; }
                                    }

                                    internal class RH2001 : IFoo
                                    {
                                        int IFoo.X { get; set; }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix refuses explicit interface implementation auto-properties even when a diagnostic
    /// is reported for one, independent of the analyzer-side exemption
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NoCodeFixForExplicitInterfaceImplementationAutoProperty()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal interface IFoo
                                    {
                                        int X { get; set; }
                                    }

                                    internal class RH2001 : IFoo
                                    {
                                        int IFoo.X { get; set; }
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .Single(property => property.ExplicitInterfaceSpecifier != null)
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the code fix is not offered when the computed field name is already used by another member of
    /// the containing type, to avoid producing a duplicate declaration (CS0102)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-006")]
    public async Task NoCodeFixForPrivateAutoPropertyWithFieldNameCollision()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        private readonly int _value;

                                        private int Value { get; }
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .Single()
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the generated field name is culture-invariant, so a property name starting with 'I' does not
    /// turn into a Turkish dotless i when the fix runs under the Turkish culture
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFieldNameConversionIsCultureInvariant()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        private int Id { get; set; }
                                    }
                                }
                                """;

        var originalCulture = Thread.CurrentThread.CurrentCulture;
        var originalUiCulture = Thread.CurrentThread.CurrentUICulture;

        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");

        try
        {
            var fixedSource = await ApplyCodeFixAsync(testData);

            Assert.Contains("_id", fixedSource);
            Assert.DoesNotContain("_ıd", fixedSource);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = originalCulture;
            Thread.CurrentThread.CurrentUICulture = originalUiCulture;
        }
    }

    /// <summary>
    /// Verifying that explicitly and implicitly private auto-properties with get, set, and init accessors, with or
    /// without an initializer, static or instance, in a class, a struct, and an interface are reported on their name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-001")]
    [Requirement("RH2001-003")]
    public async Task VerifyPrivateAutoPropertiesOfEveryShapeAreReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|#0:Count|} { get; set; }

                                    int {|#1:Implicit|} { get; set; }

                                    private string {|#2:Name|} { get; }

                                    private int {|#3:Id|} { get; init; }

                                    private static int {|#4:Shared|} { get; set; } = 1;
                                }

                                struct S
                                {
                                    private int {|#5:Value|} { get; set; }
                                }

                                record R
                                {
                                    private int {|#6:Number|} { get; set; }
                                }

                                interface I
                                {
                                    private static int {|#7:Counter|} { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifying that properties that are not private, have no backing field, carry an attribute, or implement an
    /// interface explicitly are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyOtherPropertiesAreNotReported()
    {
        const string testData = """
                                using System;

                                interface I
                                {
                                    int X { get; set; }
                                }

                                class C : I
                                {
                                    public int Visible { get; set; }

                                    protected int Derived { get; set; }

                                    internal int Assembly { get; set; }

                                    private protected int Narrow { get; set; }

                                    private int Computed => 1;

                                    private int Body
                                    {
                                        get
                                        {
                                            return 1;
                                        }
                                    }

                                    [Obsolete]
                                    private int Attributed { get; set; }

                                    int I.X { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that the fix keeps type, modifiers, initializer, and documentation comment, makes a get-only property a
    /// readonly field, keeps a name that already is the field name, and renames every reference, including the one in <see
    /// langword="nameof"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    [Requirement("RH2001-001")]
    public async Task VerifyFixReplacesPropertiesWithFieldsAndRenamesReferences()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// The count.
                                  /// </summary>
                                  private int {|RH2001:Count|} { get; set; }

                                  private static string {|RH2001:CacheKey|} { get; } = "key";

                                  private string {|RH2001:Name|} { get; }

                                  private int {|RH2001:_done|} { get; set; }

                                  public C(string name)
                                  {
                                      Name = name;
                                  }

                                  public string Describe() => Name + Count + CacheKey + _done + nameof(Name);
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// The count.
                                       /// </summary>
                                       private int _count;

                                       private static readonly string _cacheKey = "key";

                                       private readonly string _name;

                                       private int _done;

                                       public C(string name)
                                       {
                                           _name = name;
                                       }

                                       public string Describe() => _name + _count + _cacheKey + _done + nameof(_name);
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifying that the fix replaces a property of a struct and renames its references in another type of the
    /// solution's active code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFixReplacesStructPropertyAndRenamesReferencesInNestedType()
    {
        const string testData = """
                                struct S
                                {
                                    private int {|#0:Value|} { get; set; }

                                    public int Get() => Value;

                                    class Reader
                                    {
                                        public int Read(S s) => s.Value;
                                    }
                                }
                                """;

        const string resultData = """
                                  struct S
                                  {
                                      private int _value;

                                      public int Get() => _value;

                                      class Reader
                                      {
                                          public int Read(S s) => s._value;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the field name is derived from the words of the property name, so separators and shouted words
    /// become <c>_camelCase</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    [Requirement("SHARED-CASING-006")]
    public async Task VerifyFixDerivesFieldNameFromWordsOfPropertyName()
    {
        const string testData = """
                                class C
                                {
                                    private int {|#0:URL|} { get; set; }

                                    private int {|#1:first_name|} { get; set; }

                                    private int {|#2:MAX_COUNT|} { get; set; }

                                    public int Sum() => URL + first_name + MAX_COUNT;
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _url;

                                      private int _firstName;

                                      private int _maxCount;

                                      public int Sum() => _url + _firstName + _maxCount;
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that no fix is offered for a property with an <see langword="init"/> accessor or an accessor that
    /// carries a modifier, while both are still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-005")]
    [Requirement("RH2001-001")]
    public async Task VerifyNoFixIsOfferedForInitAndModifiedAccessors()
    {
        const string testData = """
                                struct S
                                {
                                    private int {|RH2001:Id|} { get; init; }

                                    private int {|RH2001:Value|} { readonly get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying that no fix is offered when another member of the containing type, a field or a method, already has
    /// the field name, while the property is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-006")]
    public async Task VerifyNoFixIsOfferedWhenFieldOrMethodHasTheFieldName()
    {
        const string testData = """
                                class C
                                {
                                    private readonly int _value;

                                    private int {|RH2001:Value|} { get; }

                                    private int _count() => 0;

                                    private int {|RH2001:Count|} { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a property whose setter uses the <see langword="field"/> keyword with logic of its own is not
    /// reported, although its getter adds no logic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyPropertyUsingFieldKeywordWithLogicIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int Value { get => field; set => field = value * 2; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that properties that use the <see langword="field"/> keyword without logic of their own, in an accessor
    /// body and in an expression body, are reported and that no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("RH2001-014")]
    public async Task VerifyPropertiesUsingFieldKeywordWithoutLogicAreReportedWithoutFix()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Other|} { get => field; }

                                    private int {|RH2001:Plain|} => field;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that properties with a <c>field:</c>-targeted attribute or an accessor attribute are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyPropertiesWithFieldTargetedOrAccessorAttributeAreNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics.CodeAnalysis;

                                public class C
                                {
                                    [field: NonSerialized]
                                    private int Cache { get; set; }

                                    private int Value { [ExcludeFromCodeCoverage] get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the field name derived from a property name that starts with a run of uppercase letters followed by
    /// lowercase ones writes the run in lowercase, except its last letter, which starts the next word: <c>HTTPClient</c>
    /// becomes <c>_httpClient</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    [Requirement("SHARED-CASING-006")]
    public async Task VerifyFixWritesALeadingAcronymOfTheFieldNameInLowercase()
    {
        const string testData = """
                                class C
                                {
                                    private int {|#0:HTTPClient|} { get; set; }

                                    public int Get() => HTTPClient;
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _httpClient;

                                      public int Get() => _httpClient;
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixReplacesPropertiesWithFieldsAndRenamesReferences"/> with the source normalized to
    /// CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFixReplacesPropertiesWithFieldsAndRenamesReferencesCarriageReturnLineFeed()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// The count.
                                  /// </summary>
                                  private int {|RH2001:Count|} { get; set; }

                                  private string {|RH2001:Name|} { get; }

                                  public C(string name)
                                  {
                                      Name = name;
                                  }

                                  public string Describe() => Name + Count;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// The count.
                                       /// </summary>
                                       private int _count;

                                       private readonly string _name;

                                       public C(string name)
                                       {
                                           _name = name;
                                       }

                                       public string Describe() => _name + _count;
                                   }
                                   """;

        await Verify(NormalizeToCarriageReturnLineFeed(source), NormalizeToCarriageReturnLineFeed(fixedSource));
    }

    /// <summary>
    /// Verifies the specification example of a <see langword="readonly"/> property of a struct: the field carries <see
    /// langword="readonly"/> once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFixKeepsOneReadonlyModifierOfAReadonlyStructProperty()
    {
        const string testData = """
                                struct S
                                {
                                    private readonly int {|#0:Value|} { get; }

                                    public S(int value)
                                    {
                                        Value = value;
                                    }
                                }
                                """;

        const string resultData = """
                                  struct S
                                  {
                                      private readonly int _value;

                                      public S(int value)
                                      {
                                          _value = value;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a nullable value type whose underlying type is declared <see
    /// langword="readonly"/> in the referenced framework: the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFixReplacesNullableIntProperty()
    {
        const string testData = """
                                class C
                                {
                                    private int? {|#0:Cache|} { get; set; }

                                    int Read() => Cache.HasValue ? Cache.Value : 0;
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int? _cache;

                                      int Read() => _cache.HasValue ? _cache.Value : 0;
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that properties of an enum, of a struct declared <see langword="readonly"/>, and of nullable forms of
    /// both are replaced by fields
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFixReplacesPropertiesOfEnumAndReadonlyStructTypes()
    {
        const string testData = """
                                enum Color
                                {
                                    Red,
                                }

                                readonly struct Size
                                {
                                    public readonly int Width;
                                }

                                class C
                                {
                                    private Color {|#0:Tint|} { get; set; }

                                    private Size {|#1:Extent|} { get; set; }

                                    private Color? {|#2:LastTint|} { get; set; }

                                    private Size? {|#3:LastExtent|} { get; set; }

                                    int Read() => (int)Tint + Extent.Width + (LastTint.HasValue ? 1 : 0) + (LastExtent.HasValue ? 1 : 0);
                                }
                                """;

        const string resultData = """
                                  enum Color
                                  {
                                      Red,
                                  }

                                  readonly struct Size
                                  {
                                      public readonly int Width;
                                  }

                                  class C
                                  {
                                      private Color _tint;

                                      private Size _extent;

                                      private Color? _lastTint;

                                      private Size? _lastExtent;

                                      int Read() => (int)_tint + _extent.Width + (_lastTint.HasValue ? 1 : 0) + (_lastExtent.HasValue ? 1 : 0);
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that a property typed by a type parameter constrained to a class type is replaced by a field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyFixReplacesPropertyOfTypeParameterConstrainedToAClassType()
    {
        const string testData = """
                                class Base
                                {
                                }

                                class C<TBase>
                                    where TBase : Base
                                {
                                    private TBase {|#0:Item|} { get; set; }

                                    TBase Read() => Item;
                                }
                                """;

        const string resultData = """
                                  class Base
                                  {
                                  }

                                  class C<TBase>
                                      where TBase : Base
                                  {
                                      private TBase _item;

                                      TBase Read() => _item;
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of code that <c>#if</c> excludes and that names the property: the diagnostic
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoFixIsOfferedWhenExcludedCodeNamesTheProperty()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set; }

                                    int Read()
                                    {
                                #if NEVER
                                        return Value;
                                #else
                                        return 0;
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of code that <c>#if</c> excludes and that declares the new name: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoFixIsOfferedWhenExcludedCodeDeclaresTheNewName()
    {
        const string testData = """
                                class C
                                {
                                #if NEVER
                                    private int _value;
                                #endif

                                    private int {|RH2001:Value|} { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that code in an excluded <c>#elif</c> branch that names the property withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoFixIsOfferedWhenAnExcludedElifBranchNamesTheProperty()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set; }

                                    int Read()
                                    {
                                #if NEVER
                                        return 1;
                                #elif ALSO_NEVER
                                        return Value;
                                #endif
                                        return 0;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that code in an excluded <c>#else</c> branch that names the property withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoFixIsOfferedWhenAnExcludedElseBranchNamesTheProperty()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set; }

                                    int Read()
                                    {
                                #if !NEVER
                                        return 0;
                                #else
                                        return Value;
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that code in an <c>#if false</c> block that names the property withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoFixIsOfferedWhenAnIfFalseBlockNamesTheProperty()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set; }

                                    int Read()
                                    {
                                #if false
                                        return Value;
                                #endif
                                        return 0;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a reference to the property in an active <c>#if</c> branch keeps the fix, which renames it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    public async Task VerifyFixRenamesReferenceInActiveConditionalBranch()
    {
        const string testData = """
                                class C
                                {
                                    private int {|#0:Value|} { get; set; }

                                    int Read()
                                    {
                                #if !NEVER
                                        return Value;
                                #endif
                                    }
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _value;

                                      int Read()
                                      {
                                  #if !NEVER
                                          return _value;
                                  #endif
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment line in front of the property's first token keeps the fix, and the comment stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-007")]
    [Requirement("RH2001-004")]
    public async Task VerifyFixKeepsACommentLineInFrontOfTheFirstToken()
    {
        const string source = """
                              class C
                              {
                                  // counter
                                  private int {|RH2001:Count|} { get; set; }

                                  int Read() => Count;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // counter
                                       private int _count;

                                       int Read() => _count;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of a call that changes the value of a settable property of a struct not
    /// declared <see langword="readonly"/>: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    public async Task VerifyNoFixIsOfferedForAMutableStructPropertyChangedByACall()
    {
        const string testData = """
                                struct Counter
                                {
                                    private int _count;

                                    public void Increment()
                                    {
                                        _count++;
                                    }
                                }

                                class C
                                {
                                    private Counter {|RH2001:Current|} { get; set; }

                                    void M()
                                    {
                                        Current.Increment();
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of properties of a struct not declared <see langword="readonly"/> and of its
    /// nullable form that no use changes: both are reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    public async Task VerifyNoFixIsOfferedForMutableStructPropertiesThatNoUseChanges()
    {
        const string testData = """
                                struct Point
                                {
                                    public int X;
                                }

                                class C
                                {
                                    private Point {|RH2001:Origin|} { get; set; }

                                    private Point? {|RH2001:Last|} { get; set; }

                                    int Read() => Origin.X;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of a project that targets .NET Standard 2.0, whose <see langword="int"/> is
    /// not declared <see langword="readonly"/>: properties of <see langword="int"/> and <c>int?</c> are reported and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    public async Task VerifyNoFixIsOfferedForIntPropertiesWhenTargetingNetStandard20()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Count|} { get; set; }

                                    private int? {|RH2001:Cache|} { get; set; }

                                    void M() => Count++;
                                }
                                """;

        await Verify(testData, testData, test => test.ReferenceAssemblies = ReferenceAssemblies.NetStandard.NetStandard20);
    }

    /// <summary>
    /// Verifies the specification example of a get-only property of a struct not declared <see langword="readonly"/>
    /// whose value a constructor changes through a call: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    public async Task VerifyNoFixIsOfferedForAGetOnlyMutableStructPropertyChangedInAConstructor()
    {
        const string testData = """
                                struct Counter
                                {
                                    private int _count;

                                    public void Increment()
                                    {
                                        _count++;
                                    }
                                }

                                class C
                                {
                                    private Counter {|RH2001:Current|} { get; }

                                    C()
                                    {
                                        Current.Increment();
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a get-only property of a struct not declared <see langword="readonly"/> that no use changes is
    /// reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    public async Task VerifyNoFixIsOfferedForAGetOnlyMutableStructPropertyThatNoUseChanges()
    {
        const string testData = """
                                struct Point
                                {
                                    public int X;
                                }

                                class C
                                {
                                    private Point {|RH2001:Origin|} { get; }

                                    int Read() => Origin.X;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of properties typed by type parameters: only the one constrained to a
    /// reference type gets the fix, also under Fix All, and the other stays reported without a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    [Requirement("RH2001-004")]
    public async Task VerifyFixIsOfferedOnlyForTheTypeParameterConstrainedToAReferenceType()
    {
        const string testData = """
                                class C<T, TRef>
                                    where TRef : class
                                {
                                    private T {|RH2001:Item|} { get; set; }

                                    private TRef {|RH2001:Reference|} { get; set; }

                                    TRef Read() => Item == null ? Reference : null;
                                }
                                """;

        const string resultData = """
                                  class C<T, TRef>
                                      where TRef : class
                                  {
                                      private T {|RH2001:Item|} { get; set; }

                                      private TRef _reference;

                                      TRef Read() => Item == null ? _reference : null;
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that a property typed by a type parameter constrained to a value type is reported and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-008")]
    public async Task VerifyNoFixIsOfferedForATypeParameterConstrainedToAValueType()
    {
        const string testData = """
                                class C<T>
                                    where T : struct
                                {
                                    private T {|RH2001:Item|} { get; set; }

                                    T Read() => Item;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that Fix All replaces the properties that get the fix and leaves the property of a struct not declared
    /// <see langword="readonly"/> and the property with a comment inside it reported without a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-007")]
    [Requirement("RH2001-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllSkipsThePropertiesWhoseFixIsWithheld()
    {
        const string testData = """
                                struct Point
                                {
                                    public int X;
                                }

                                class C
                                {
                                    private int {|RH2001:First|} { get; set; }

                                    private Point {|RH2001:Origin|} { get; set; }

                                    private int {|RH2001:Commented|} /* name */ { get; set; }

                                    private string {|RH2001:Second|} { get; set; }

                                    int Read() => First + Origin.X + Commented + Second.Length;
                                }
                                """;

        const string resultData = """
                                  struct Point
                                  {
                                      public int X;
                                  }

                                  class C
                                  {
                                      private int _first;

                                      private Point {|RH2001:Origin|} { get; set; }

                                      private int {|RH2001:Commented|} /* name */ { get; set; }

                                      private string _second;

                                      int Read() => _first + Origin.X + Commented + _second.Length;
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              namespace Reihitsu.Analyzer.Test.Design.Resources
                              {
                                  internal class RH2001
                                  {
                                      public int Sum()
                                      {
                                          return Alpha + Beta;
                                      }

                                      private int Alpha { get; set; }

                                      private int Beta { get; set; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that the fix, which replaces the property by a field, keeps the one-line documentation comment above it
    /// and inserts no blank line between the field in front of it and that comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsTheOneLineDocumentationCommentAndInsertsNoBlankLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _a;
                                    /// <summary>The value.</summary>
                                    private int {|RH2001:Value|} { get; set; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _a;
                                     /// <summary>The value.</summary>
                                     private int _value;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a property the fix replaces by a field, and which shares its line with a field in front of it,
    /// starts on the next line in the column of that line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAFieldThatSharesItsLineWithAFieldInFrontALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _a; private int {|RH2001:Value|} { get; set; }

                                    public int M()
                                    {
                                        Value = 1;
                                        return _a + Value;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _a;
                                     private int _value;

                                     public int M()
                                     {
                                         _value = 1;
                                         return _a + _value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a property the fix replaces by a field, and which shares its line with a field behind it, keeps
    /// its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAFieldThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set; } private int _b;

                                    public int M()
                                    {
                                        Value = 1;
                                        return Value + _b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _value;
                                     private int _b;

                                     public int M()
                                     {
                                         _value = 1;
                                         return _value + _b;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a property which shares its line with a comment and a field behind it gets no fix: a comment that RH5104
    /// reports stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyNoFixIsOfferedForAPropertyWithACommentAndAFieldBehindIt(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int {|RH2001:Value|} { get; set; } /* c */ private int _b;

                                  public int M()
                                  {
                                      Value = 1;
                                      return Value + _b;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix for a get-only auto-property with the preview <c>safe</c> modifier writes <c>readonly</c> in
    /// front of <c>safe</c>, the order RH7105 asks for, and that the field compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-004")]
    public async Task VerifyPrivateGetOnlySafeAutoPropertyCodeFixWritesReadonlyInFrontOfSafe()
    {
        const string testData = """
                                internal class RH2001
                                {
                                    private safe int {|#0:Count|} { get; } = 1;
                                }
                                """;

        const string resultData = """
                                  internal class RH2001
                                  {
                                      private readonly safe int _count = 1;
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     test => test.SolutionTransforms.Add((solution,
                                                          projectId) => solution.GetProject(projectId)?.ParseOptions is Microsoft.CodeAnalysis.CSharp.CSharpParseOptions parseOptions
                                                                            ? solution.WithProjectParseOptions(projectId,
                                                                                                               parseOptions.WithLanguageVersion(Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview))
                                                                            : solution),
                     Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the closing brace of the type behind the field that replaces the property on its line gets a line of its
    /// own, in the column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfTheTypeBehindTheCreatedFieldALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private int {|RH2001:P|} { get; set; } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private int _p;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a Fix All, at every scope, which changes the whole solution, corrects the diagnostic of the document
    /// without a tab and leaves the one of the document that holds a tab, with its diagnostic still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixAllLeavesADocumentWithATabUnchanged()
    {
        const string source = """
                              internal class C
                              {
                                  private bool {|RH2001:Value|} { get; set; }
                              }
                              """;
        const string fixedSource = """
                                   internal class C
                                   {
                                       private bool _value;
                                   }
                                   """;
        const string otherSource = """
                                   internal class D
                                   {
                                   →private bool {|RH2001:Value|} { get; set; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));

                         // The diagnostic in the document that holds the tab stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that Fix All turns the property whose lines hold no comment into a field, and leaves the ones with a comment on
    /// the line of the declaration or of a use
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixAllLeavesThePropertyWithACommentOnALineTheFixChanges(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int {|RH2001:First|} { get; set; } // first
                                  private int {|RH2001:Second|} { get; set; }
                                  private int {|RH2001:Third|} { get; set; }

                                  int M()
                                  {
                                      Second = 2; // use
                                      Third = 3;

                                      return First + Second + Third;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int {|RH2001:First|} { get; set; } // first
                                       private int {|RH2001:Second|} { get; set; }
                                       private int _third;

                                       int M()
                                       {
                                           Second = 2; // use
                                           _third = 3;

                                           return First + Second + _third;
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that no fix is offered where the new name alone would refer to the parameter there, so the renamer qualifies the
    /// reference and lays out the directive lines above it, which can be text of a string in another build
    /// </summary>
    /// <param name="lines">Lines inside the string of the uncompiled branch</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("··#pragma warning disable X", "\n", DisplayName = "Pragma, LF")]
    [DataRow("··#pragma warning disable X", "\r\n", DisplayName = "Pragma, CRLF")]
    [DataRow("→#region→A···\n#endregion", "\n", DisplayName = "Region with tabs, LF")]
    [DataRow("→#region→A···\n#endregion", "\r\n", DisplayName = "Region with tabs, CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedWhenAQualifiedReferenceStandsBelowADirectiveLineNextToAnOpeningOfAString(string lines, string endOfLine)
    {
        var source = $$"""
                       class C
                       {
                           private int {|RH2001:Value|} { get; set; }

                           void Use(int _value)
                           {
                       #if NEVER
                           var s = @"
                       {{lines}}
                       ";
                       #endif
                               Value = 1;
                           }
                       }
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies the other side: without a parameter of the new name, the renamer only replaces the name, so the fix is offered and
    /// leaves the directive line above the reference as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixKeepsADirectiveLineAboveARenamedReferenceNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int {|RH2001:Value|} { get; set; }

                                  void Use()
                                  {
                              #if NEVER
                                  var s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                      Value = 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _value;

                                       void Use()
                                       {
                                   #if NEVER
                                       var s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                           _value = 1;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered where it writes the property on fewer lines, so the directive line below it stands on
    /// another line of the document but is unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixKeepsADirectiveLineBelowAPropertyItWritesOnFewerLinesNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int {|RH2001:Value|}
                                  {
                                      get;
                                      set;
                                  }

                                  void Use()
                                  {
                              #if NEVER
                                  var s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                      Value = 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _value;

                                       void Use()
                                       {
                                   #if NEVER
                                       var s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                           _value = 1;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where the directive line the rename changes stands in another document that holds a part of
    /// the type
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedWhenTheQualifiedReferenceStandsBelowADirectiveLineOfAnotherDocumentNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              internal partial class C
                              {
                                  private int {|RH2001:Value|} { get; set; }
                              }
                              """;
        const string otherSource = """
                                   internal partial class C
                                   {
                                       void Use(int _value)
                                       {
                                   #if NEVER
                                       var s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                           Value = 1;
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(ExpandWhitespaceMarkers(otherSource), endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(ExpandWhitespaceMarkers(otherSource), endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies that a Fix All at every scope corrects the property whose rename changes no directive line and leaves the other one
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixAllCorrectsTheOtherPropertyAndKeepsTheOneWhoseRenameChangesADirectiveLineNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int {|RH2001:Count|} { get; set; }

                                  private int {|RH2001:Value|} { get; set; }

                                  void Use(int _value)
                                  {
                              #if NEVER
                                  var s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                      Value = 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _count;

                                       private int {|RH2001:Value|} { get; set; }

                                       void Use(int _value)
                                       {
                                   #if NEVER
                                       var s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                           Value = 1;
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine),
                     test =>
                     {
                         // The diagnostic that keeps no fix is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("private int {|RH2001:P|} { get; set; } /** c\n        d */ int _a;")]
    [DataRow("private int[] {|RH2001:P|} { get; set; } =\n    {\n        1,\n    }; /* c\n        d */ int _a;")]
    [DataRow("int _a; /** c\n        d */ private int {|RH2001:P|} { get; set; }")]
    [DataRow("int _a; /* c\n        d */ private int {|RH2001:P|} { get; set; }")]
    [Requirement("RH2001-007")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH2001
                                    {
                                        public int Sum()
                                        {
                                            return Alpha + Beta;
                                        }

                                        private int {|#0:Alpha|} { get; set; }

                                        private int {|#1:Beta|} { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH2001
                                      {
                                          public int Sum()
                                          {
                                              return _alpha + _beta;
                                          }

                                          private int _alpha;

                                          private int _beta;
                                      }
                                  }
                                  """;

        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}