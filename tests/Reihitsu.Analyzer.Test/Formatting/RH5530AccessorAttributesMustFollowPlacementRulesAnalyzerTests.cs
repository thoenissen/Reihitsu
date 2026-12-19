using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5530AccessorAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5530AccessorAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer, RH5530AccessorAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-003")]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        {|#0:[First]|} get;
                                        set;
                                    }
                                }
                                """;
        const string fixedData = """
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 internal class Example
                                 {
                                     internal int Value
                                     {
                                         [First]
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        [First]
                                        get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that single-line accessor attributes remain valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForSingleLinePropertyAccessorAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value { [First] get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single-line accessor attribute remains valid even when the property also carries a
    /// property-level attribute on its own line. Before the span repair, the shared single-line predicate
    /// counted the property attribute's own line and misclassified the declaration as multi-line, wrongly
    /// forcing this compliant accessor attribute apart
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForSingleLinePropertyAccessorAttributeWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    [Example]
                                    internal int Value { [First] get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property-level attribute does not exempt a genuinely multi-line property from the
    /// separate-line placement rule for its own accessor attributes — the span repair only excludes the
    /// property's own attribute lists, not the accessor list that still spans multiple lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-004")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolationWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    [Example]
                                    internal int Value
                                    {
                                        {|#0:[First]|} get;
                                        set;
                                    }
                                }
                                """;
        const string fixedData = """
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class ExampleAttribute : System.Attribute
                                 {
                                 }
                                 internal class Example
                                 {
                                     [Example]
                                     internal int Value
                                     {
                                         [First]
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that method attributes are not handled by this accessor rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-002")]
    public async Task VerifyNoDiagnosticForMethodAttributes()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    [First] internal void M() { }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that commented violations are still reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-005")]
    [Requirement("SHARED-ATTR-011")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        {|#0:[First /* keep */]|} get;
                                        set;
                                    }
                                }
                                """;
        const string codeFixData = """
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   internal class Example
                                   {
                                       internal int Value
                                       {
                                           [First /* keep */] get;
                                           set;
                                       }
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a comment between the closing bracket and the accessor keyword keeps the diagnostic from being
    /// reported. The multi-line property resolves to separate-line placement, and the fix refuses that gap under
    /// either placement, so reporting here would leave a diagnostic nobody can clear
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticWhenCommentSitsBetweenAttributeListAndAccessor()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        [First] /* keep me */ get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the single-line span repair applies to indexers, not only ordinary properties — the
    /// shared predicate is not property-specific, so an indexer combining a property-level attribute with a
    /// single-line accessor attribute must be classified the same way
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForSingleLineIndexerAccessorAttributeWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    [Example]
                                    internal int this[int index] { [First] get { return index; } set { } }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the single-line span repair applies to events with block-bodied single-line accessors. An
    /// event's <c>Type</c> follows the <c>event</c> keyword, so an anchor built from the first modifier or type
    /// token — rather than the first token after the last attribute list — would misclassify this shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForSingleLineEventAccessorAttributeWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    [Example]
                                    internal event System.EventHandler Changed { [First] add { } remove { } }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the single-line span repair applies to an interface property member, which carries no
    /// modifiers at all. An anchor that assumes a first modifier token exists would misclassify this shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForSingleLineInterfaceMemberAccessorAttributeWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                internal interface IExample
                                {
                                    [Example]
                                    int Value { [First] get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list with the method specifier on an init accessor is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-002")]
    public async Task VerifyDiagnosticAndCodeFixForMethodSpecifierOnInitAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        get;
                                        {|#0:[method: First]|} init;
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value
                                     {
                                         get;
                                         [method: First]
                                         init;
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of an event's add accessor is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForAddAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal event System.Action Changed
                                    {
                                        {|#0:[First]|} add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal event System.Action Changed
                                     {
                                         [First]
                                         add
                                         {
                                         }
                                         remove
                                         {
                                         }
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an accessor attribute list with a comment between its brackets, on a single-line auto-property, is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForCommentInsideAccessorAttributeListOfSingleLineProperty()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value { [First /* c */] get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the accessor list that encloses the
    /// accessor is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingAccessorListIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    internal int P
                                    {
                                        [Obsolete] get
                                        {
                                            return 0;
                                        }

                                    internal void N()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<AccessorListSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies the example of the requirement: an accessor attribute of a property whose initializer spans two lines is not
    /// reported, because what follows the accessor list does not count
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithInitializerOverTwoLines()
    {
        const string testData = """
                                class C
                                {
                                    int T { [A] get; set; } = Compute(1,
                                                                      2);

                                    static int Compute(int a, int b) => a + b;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property whose object creation the formatter lays out over several lines is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithObjectCreationOverSeveralLines()
    {
        const string testData = """
                                class C
                                {
                                    X P { [A] get; set; } = new X
                                                            {
                                                                A = 1
                                                            };
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                class X
                                {
                                    public int A { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that neither of two accessor attribute lists of a property whose object creation spans several lines is
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForTwoAccessorAttributeListsOfPropertyWithObjectCreationOverSeveralLines()
    {
        const string testData = """
                                class C
                                {
                                    X T { [A] [B] get; set; } = new X
                                                                {
                                                                    A = 1
                                                                };
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                class X
                                {
                                    public int A { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property whose initializer's equals sign starts the next line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithEqualsSignOnTheNextLine()
    {
        const string testData = """
                                class C
                                {
                                    int V { [A] get; set; }
                                        = 1;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property whose initializer is a raw string literal over several lines is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithRawStringInitializer()
    {
        const string testData = """"
                                class C
                                {
                                    string R { [A] get; set; } = """
                                                                 a
                                                                 """;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property is not reported when a block comment on a line of its own stands in
    /// front of the initializer's equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithBlockCommentLineInFrontOfTheEqualsSign()
    {
        const string testData = """
                                class C
                                {
                                    int G { [A] get; set; }

                                        /* g */
                                        = 1;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property is not reported when a block comment stands in front of the
    /// initializer's equals sign on the accessor list's line and the value spans two lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithBlockCommentInFrontOfTheEqualsSignOnItsLine()
    {
        const string testData = """
                                class C
                                {
                                    int K { [A] get; set; } /* k */ = 1
                                                                      + 2;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property is not reported when a delimited documentation comment stands in
    /// front of the initializer's equals sign on a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithDelimitedDocumentationCommentInFrontOfTheEqualsSign()
    {
        const string testData = """
                                class C
                                {
                                    int E { [A] get; set; }

                                        /** e */ = 1
                                                   + 2;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property is not reported when a pragma directive stands in front of the
    /// initializer's equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithPragmaDirectiveInFrontOfTheEqualsSign()
    {
        const string testData = """
                                class C
                                {
                                    int H { [A] get; set; }
                                #pragma warning disable CS0169
                                        = 1;
                                #pragma warning restore CS0169
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property is not reported when a conditional directive with disabled text
    /// stands in front of the initializer's equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithConditionalDirectiveInFrontOfTheEqualsSign()
    {
        const string testData = """
                                class C
                                {
                                    int D { [A] get; set; }
                                #if DEBUG
                                        = 1;
                                #else
                                        = 2;
                                #endif
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute in an accessor list written over several lines is reported also when an
    /// initializer over two lines follows the list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    public async Task VerifyDiagnosticForAccessorAttributeOfMultiLineAccessorListWithInitializerOverTwoLines()
    {
        const string testData = """
                                class C
                                {
                                    int W
                                    {
                                        {|#0:[A]|} get; set;
                                    } = Compute(1,
                                                2);

                                    static int Compute(int a, int b) => a + b;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the rule judges the code as written: an accessor attribute of a property whose type and name are on two
    /// lines is reported, also where the formatter joins them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyDiagnosticForAccessorAttributeOfPropertyWrittenOverTwoLinesInFrontOfItsAccessorList()
    {
        const string testData = """
                                class C
                                {
                                    int
                                        W { {|#0:[A]|} get; set; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the rule judges the code as written: an accessor attribute whose argument holds a member access wrapped
    /// behind the dot is reported, also where the formatter joins the wrap and keeps the list on the property's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyDiagnosticForAccessorAttributeWithMemberAccessWrappedInItsArgument()
    {
        const string testData = """
                                class C
                                {
                                    int P { {|#0:[A(int.
                                        MaxValue)]|} get; set; }
                                }
                                sealed class A : System.Attribute
                                {
                                    public A(int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the rule judges the code as written: an accessor attribute of an indexer whose parameter's attribute list
    /// is wrapped from its parameter is reported, also where the formatter joins the indexer onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyDiagnosticForAccessorAttributeOfIndexerWithWrappedParameterAttributeList()
    {
        const string testData = """
                                abstract class C
                                {
                                    public abstract int this[[A]
                                                             long a] { {|#0:[B]|} get; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an accessor attribute of a property whose object creation the formatter lays out over several lines is
    /// not reported (CRLF)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAccessorAttributeOfPropertyWithObjectCreationOverSeveralLinesCrLf()
    {
        const string testData = """
                                class C
                                {
                                    X P { [A] get; set; } = new X
                                                            {
                                                                A = 1
                                                            };
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                class X
                                {
                                    public int A { get; set; }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the rule of the owner's own target reports no <c>param:</c> or <c>typevar:</c> list on a type, a
    /// delegate, a member, an enum member, a local function, or an accessor, wherever the list stands, however many
    /// attributes it holds, and whether another list of the owner has the same specifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;
                                class F : Attribute;

                                [typevar: A] [typevar: B] class D<T>;

                                [typevar: A, B]
                                [typevar: F]
                                interface I<T>;

                                [param: A, B]
                                [param: F]
                                delegate void E(int x);

                                enum G
                                {
                                    [param: A] [param: B] X,
                                    [param: A]
                                    Y
                                }

                                class C
                                {
                                    private int _v;

                                    [param: A] [param: B] C()
                                    {
                                    }

                                    [param: A]
                                    [param: B]
                                    private int _f;

                                    [typevar: A, B] [typevar: F] void M<T>()
                                    {
                                        [param: A]
                                        [param: B] void L()
                                        {
                                        }
                                    }

                                    [param: A] event Action Ev { [param: A] [param: B] add { } [param: A]
                                        remove { } }

                                    [param: A] int this[int i] { get => i; [param: A] [param: B] set { } }

                                    int P { get; [param: A] [param: B] set; }

                                    int Q
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B] set => _v = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        {|#0:[First]|} {|#1:[Second]|} get;
                                        set;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 internal class Example
                                 {
                                     internal int Value
                                     {
                                         [First]
                                         [Second]
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        // The two attribute lists already share one line: under WellKnownFixAllProviders.BatchFixer both fixes
        // are computed against the same original document. The second list's own leading trivia is empty there
        // (the intervening whitespace belongs to the first list's close bracket's trailing trivia instead),
        // which used to make its derived indentation zero-width
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}