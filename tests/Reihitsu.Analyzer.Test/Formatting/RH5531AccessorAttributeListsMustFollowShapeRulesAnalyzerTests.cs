using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer"/> and <see cref="RH5531AccessorAttributeListsMustFollowShapeRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzerTests : BatchCodeFixTestsBase<RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer, RH5531AccessorAttributeListsMustFollowShapeRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that multiline accessor violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("RH5531-004")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyDiagnosticAndCodeFixForMultilineAccessorPolicyViolation()
    {
        const string testData = """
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
                                        {|#0:[First, Second]|}
                                        get;
                                        set;
                                    }
                                }
                                """;
        const string fixedData = """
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant multiline accessor code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-013")]
    public async Task VerifyNoDiagnosticForCompliantMultilineAccessorCode()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that single-line accessors prefer merged attribute lists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-004")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-015")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyDiagnosticAndCodeFixForSingleLineAccessorPolicyViolation()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value { [First]{|#0:[Second]|} get; set; }
                                }
                                """;
        const string fixedData = """
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 internal class Example
                                 {
                                     internal int Value { [First, Second] get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant single-line accessor code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyNoDiagnosticForCompliantSingleLineAccessorCode()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value { [First, Second] get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two separate single-attribute lists on a single-line accessor are merged into one list even
    /// when the property also carries a property-level attribute on its own line. Before the span repair, the
    /// shared single-line predicate misclassified the declaration as multi-line and left the two lists
    /// unmerged, which is one of the latent defects the RH5408 non-convergence report traced back to
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-005")]
    public async Task VerifyDiagnosticAndCodeFixForSingleLineAccessorPolicyViolationWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    [Example]
                                    internal int Value { [First]{|#0:[Second]|} get; set; }
                                }
                                """;
        const string fixedData = """
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 sealed class ExampleAttribute : System.Attribute
                                 {
                                 }
                                 internal class Example
                                 {
                                     [Example]
                                     internal int Value { [First, Second] get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a property-level attribute does not exempt a genuinely multi-line property carrying already
    /// correctly split accessor attribute lists — the span repair only excludes the property's own attribute
    /// lists, so this compliant multi-line shape stays silent exactly as it did before the repair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    public async Task VerifyNoDiagnosticForCompliantMultilineAccessorCodeWithPropertyAttribute()
    {
        const string testData = """
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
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
                                        [Second]
                                        get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that commented violations are still reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-006")]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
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
                                        {|#0:[First, /* keep */ Second]|}
                                        get;
                                        set;
                                    }
                                }
                                """;
        const string codeFixData = """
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
                                           [First, /* keep */ Second]
                                           get;
                                           set;
                                       }
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that multi-attribute lists of property, indexer, and event accessors in multi-line accessor lists are reported, while separate single-attribute lists are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("RH5531-004")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-016")]
    public async Task VerifyDiagnosticForMultiAttributeListsOfAccessorsInMultiLineAccessorLists()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|#0:[A, B]|}
                                        get;
                                        {|#1:[method: A, B]|}
                                        set;
                                    }

                                    int this[int i]
                                    {
                                        {|#2:[A, B]|}
                                        get => i;
                                    }

                                    event System.Action E
                                    {
                                        {|#3:[A, B]|}
                                        add
                                        {
                                        }
                                        {|#4:[type: A, B]|}
                                        remove
                                        {
                                        }
                                    }

                                    int Q
                                    {
                                        [A] [B]
                                        get;
                                        set;
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that on an inline auto-property a list following another list of the same accessor and target is reported, while a merged list and a list of another target are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-004")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-015")]
    [Requirement("SHARED-ATTR-016")]
    public async Task VerifyDiagnosticForFollowingListsOfInlineAutoPropertyAccessors()
    {
        const string testData = """
                                class C
                                {
                                    int P { [A] {|#0:[B]|} get; set; }

                                    int Q { [A] {|#1:[method: B]|} get; set; }

                                    [D]
                                    int R { [A] {|#2:[B]|} get; set; } = 1;

                                    int S { [A, B] get; set; }

                                    int T { [A] [type: B] get; set; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class D : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a multi-attribute list of a method is left to the method rule, although it resolves to the method target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-003")]
    public async Task VerifyNoDiagnosticForMultiAttributeMethodList()
    {
        const string testData = """
                                class C
                                {
                                    [A, B]
                                    void M()
                                    {
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix splits a list in a multi-line accessor list and merges the lists of an inline auto-property accessor
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixSplitsMultiLineAccessorListAndMergesInlineAccessorLists()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|#0:[A, B]|}
                                        get;
                                        set;
                                    }

                                    int Q { [A] {|#1:[B]|} get; set; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P
                                     {
                                         [A]
                                         [B]
                                         get;
                                         set;
                                     }

                                     int Q { [A, B] get; set; }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the code fix splits a list in a multi-line accessor list and merges the lists of an inline auto-property accessor, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixSplitsMultiLineAccessorListAndMergesInlineAccessorListsWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|#0:[A, B]|}
                                        get;
                                        set;
                                    }

                                    int Q { [A] {|#1:[B]|} get; set; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P
                                     {
                                         [A]
                                         [B]
                                         get;
                                         set;
                                     }

                                     int Q { [A, B] get; set; }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that two lists with a comment between them, on an auto-property on one line, are not reported, because the
    /// comment inside the accessor list ends the exemption and no merge is asked for there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticWhenCommentSitsBetweenOneLineAccessorLists()
    {
        const string testData = """
                                class C
                                {
                                    int Q { [A] /* c */ [B] get; set; }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the line break the split fix inserts into a multi-line accessor list is CRLF in a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-008")]
    public async Task VerifySplitFixWritesCarriageReturnLineFeedInACarriageReturnLineFeedDocument()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        [A, B]
                                        get;
                                        set;
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P
                                     {
                                         [A]
                                         [B]
                                         get;
                                         set;
                                     }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData)));
    }

    /// <summary>
    /// Verifies the spec example: an accessor attribute list on the line of the opening brace of an accessor list that spans two lines is still reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-006")]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForAccessorListOnTheLineOfTheAccessorListBrace()
    {
        const string testData = """
                                class C
                                {
                                    int P { {|#0:[A, B]|} get => 1;
                                        set { } }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(testData),
                                                   RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First(list => list.Attributes.Count > 1)
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a list with a conditional directive between its attributes is reported without a code fix, with and without the symbol defined, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenConditionalDirectiveIsBetweenTheAttributes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|RH5531:[A,
                                #if DEBUG
                                         B,
                                #endif
                                         C1]|}
                                        get
                                        {
                                            return 1;
                                        }
                                    }
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class C1 : System.Attribute
                                {
                                }
                                sealed class D : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that the code fix merges the lists of an inline auto-property accessor into a first list that already holds a
    /// comma, each comma of the merged list followed by one space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixMergesInlineAccessorListsIntoAFirstListThatAlreadyHoldsAComma()
    {
        const string testData = """
                                class C
                                {
                                    int Q { [A, B] {|#0:[D]|} get; set; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class D : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int Q { [A, B, D] get; set; }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 sealed class D : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the example of the requirement: on a property whose initializer spans two lines, the second list of an
    /// accessor's target is reported and a merged list is not, because what follows the accessor list does not count
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyDiagnosticForFollowingListOfAccessorOfPropertyWithInitializerOverTwoLines()
    {
        const string testData = """
                                class C
                                {
                                    int U { [A] {|#0:[B]|} get; set; } = Compute(1,
                                                                          2);

                                    int V { [A, B] get; set; } = Compute(1,
                                                                         2);

                                    static int Compute(int a, int b) => a + b;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a list of two attributes on an accessor of a property whose object creation spans several lines is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyNoDiagnosticForMergedListOfAccessorOfPropertyWithObjectCreationOverSeveralLines()
    {
        const string testData = """
                                class C
                                {
                                    X R { [A, B] get; set; } = new X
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
    /// Verifies that the code fix merges the lists of an accessor of a property whose initializer spans several lines into
    /// the first list, for several properties of one document, and leaves the initializers as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyCodeFixMergesListsOfAccessorsOfPropertiesWithInitializersOverSeveralLines()
    {
        const string testData = """
                                class C
                                {
                                    X T { [A] {|#0:[B]|} get; set; } = new X
                                                                {
                                                                    A = 1
                                                                };

                                    int U { [A] {|#1:[B]|} get; set; } = Compute(1,
                                                                          2);

                                    static int Compute(int a, int b) => a + b;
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
        const string fixedData = """
                                 class C
                                 {
                                     X T { [A, B] get; set; } = new X
                                                                 {
                                                                     A = 1
                                                                 };

                                     int U { [A, B] get; set; } = Compute(1,
                                                                           2);

                                     static int Compute(int a, int b) => a + b;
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a list of two attributes in an accessor list written over several lines is reported also when an
    /// initializer over two lines follows the list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyDiagnosticForMergedListOfMultiLineAccessorListWithInitializerOverTwoLines()
    {
        const string testData = """
                                class C
                                {
                                    int W
                                    {
                                        {|#0:[A, B]|}
                                        get;
                                        set;
                                    } = Compute(1,
                                                2);

                                    static int Compute(int a, int b) => a + b;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the rule judges the code as written: a list of two attributes on an accessor of an indexer whose
    /// parameter's attribute list is wrapped from its parameter is reported, also where the formatter joins the indexer onto
    /// one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyDiagnosticForMergedListOfAccessorOfIndexerWithWrappedParameterAttributeList()
    {
        const string testData = """
                                abstract class C
                                {
                                    public abstract int this[[A]
                                                             long a] { {|#0:[A, B]|} get; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the example of the requirement under CRLF: on a property whose initializer spans two lines, the second list of
    /// an accessor's target is reported and a merged list is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyDiagnosticForFollowingListOfAccessorOfPropertyWithInitializerOverTwoLinesCrLf()
    {
        const string testData = """
                                class C
                                {
                                    int U { [A] {|#0:[B]|} get; set; } = Compute(1,
                                                                          2);

                                    int V { [A, B] get; set; } = Compute(1,
                                                                         2);

                                    static int Compute(int a, int b) => a + b;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every accessor with several
    /// attributes is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Shape, "RH5531"));
    }

    /// <summary>
    /// Verifies the examples of RH5531-001 and RH5531-006: on a property and an event on one line with an accessor body or a
    /// comment in the accessor list, a list with several attributes is reported without a code fix, and a list that follows
    /// another one is not reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("RH5531-006")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-028")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDiagnosticWithoutCodeFixForDeclarationsOnOneLineThatAreNoInlineAutoProperties(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int R { {|RH5531:[A, B]|} get => 1; }

                                    int S { [A] [B] get => 1; }

                                    int T { [A] [B] get; /* c */ set; }

                                    int U { get => 1; {|RH5531:[param: A, B]|} set { } }

                                    int V { {|RH5531:[A, B]|} get; /* c */ set; }

                                    int W { [return: A] [return: B] get => 1; }

                                    int this[int i] { {|RH5531:[A, B]|} get => i; }

                                    event System.Action E { {|RH5531:[A, B]|} add { } remove { } }

                                    event System.Action F { [A] [B] add { } remove { } }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the examples of RH5531-002 and RH5531-005: on an auto-property on one line, the second list of a target is
    /// reported whatever the target is, and Fix All merges it into the first one, while lists of different targets and a
    /// merged list stay as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-015")]
    [Requirement("SHARED-ATTR-018")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllMergesTheListsOfEveryTargetOnInlineAutoProperties(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int T { [return: A] {|RH5531:[return: B]|} get; set; }

                                    int U { get; [param: A] {|RH5531:[param: B]|} set; }

                                    int V { [field: A] {|RH5531:[field: B]|} get; set; }

                                    int W { [return: A] [B] {|RH5531:[return: B]|} get; set; }

                                    int X { [A] [return: B] get; set; }

                                    int Y { get; [param: A, B] set; }

                                    int Z { [typevar: A] {|RH5531:[typevar: B]|} get; set; }

                                    int O { [assembly: A] {|RH5531:[assembly: B]|} get; set; }

                                    int M { [module: A] {|RH5531:[module: B]|} get; set; }

                                    int P { [property: A] {|RH5531:[property: B]|} get; set; } // c

                                    int Q { [event: A] {|RH5531:[event: B]|} get; set; }

                                    int R { [method: A] {|RH5531:[method: B]|} get; set; }
                                }

                                interface I
                                {
                                    int P { [A] {|RH5531:[B]|} get; [param: A] {|RH5531:[param: B]|} set; }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int T { [return: A, B] get; set; }

                                     int U { get; [param: A, B] set; }

                                     int V { [field: A, B] get; set; }

                                     int W { [return: A, B] [B] get; set; }

                                     int X { [A] [return: B] get; set; }

                                     int Y { get; [param: A, B] set; }

                                     int Z { [typevar: A, B] get; set; }

                                     int O { [assembly: A, B] get; set; }

                                     int M { [module: A, B] get; set; }

                                     int P { [property: A, B] get; set; } // c

                                     int Q { [event: A, B] get; set; }

                                     int R { [method: A, B] get; set; }
                                 }

                                 interface I
                                 {
                                     int P { [A, B] get; [param: A, B] set; }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that on an auto-property on one line, lists whose specifier is no attribute target, lists with the ignored
    /// <c>type:</c> specifier, and a <c>param:</c> list next to a list without a specifier are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("SHARED-ATTR-015")]
    public async Task VerifyNoDiagnosticForListsOfInlineAutoPropertiesThatNameNoCommonTarget()
    {
        const string testData = """
                                class C
                                {
                                    int P { [foo: A] [foo: B] get; set; }

                                    int Q { [type: A] [type: B] get; set; }

                                    int R { get; [A] [param: B] set; }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two lists of one target are not reported when the property is written over two lines in front of its
    /// accessor list or the accessor list spans several lines, whatever the target is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForTwoListsOfOneTargetOutsideInlineAutoProperties()
    {
        const string testData = """
                                class C
                                {
                                    int
                                        P { [return: A] [return: B] get; [param: A] [param: B] set; }

                                    int Q
                                    {
                                        [return: A] [return: B]
                                        get;
                                        [param: A]
                                        [param: B]
                                        set;
                                    }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a list with several attributes of an event on one line whose accessors have no bodies is not reported
    /// and a list that follows another one is; the input does not compile, but the rule sees it while the code is typed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("RH5531-002")]
    [Requirement("SHARED-ATTR-006")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyAccessorListsOfAnEventOnOneLineWithoutAccessorBodiesAreJudgedAsThoseOfAnAutoProperty()
    {
        const string testData = """
                                class C
                                {
                                    event System.Action E { [A, B] add; remove; }

                                    event System.Action F { [A] {|RH5531:[B]|} add; remove; }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list of a setter in an accessor list over several lines is split with its specifier on
    /// each list, and that one of an auto-property on one line is not reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-028")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixSplitsAParamListOfASetterInAMultiLineAccessorList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _v;

                                    int P
                                    {
                                        get => _v;
                                        {|RH5531:[param: A, B]|}
                                        set => _v = value;
                                    }

                                    int Q { get; [param: A, B] set; }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _v;

                                     int P
                                     {
                                         get => _v;
                                         [param: A]
                                         [param: B]
                                         set => _v = value;
                                     }

                                     int Q { get; [param: A, B] set; }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application merges the lists of every target on one accessor of an auto-property on one
    /// line, also where the lists of the targets alternate, and gives the result of the single fixes applied one after
    /// another, under LF and CRLF
    /// </summary>
    /// <param name="lists">Attribute lists, with markup for every expected diagnostic</param>
    /// <param name="fixedLists">Attribute lists after one Fix All application</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-018")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("[return: A] [B] {|RH5531:[return: D]|} {|RH5531:[F]|}", "[return: A, D] [B, F]")]
    [DataRow("[return: A][B]{|RH5531:[return: D]|}{|RH5531:[F]|}", "[return: A, D] [B, F]")]
    [DataRow("[return: A] {|RH5531:[return: B]|} [A] {|RH5531:[B]|}", "[return: A, B] [A, B]")]
    public async Task VerifyFixAllMergesTheListsOfSeveralTargetsInOneIteration(string lists, string fixedLists)
    {
        const string source = """
                              class C
                              {
                                  int P { LISTS get; set; }
                              }

                              sealed class A : System.Attribute
                              {
                              }

                              sealed class B : System.Attribute
                              {
                              }

                              sealed class D : System.Attribute
                              {
                              }

                              sealed class F : System.Attribute
                              {
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(source.Replace("LISTS", lists), source.Replace("LISTS", fixedLists), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that one Fix All application merges the alternating lists of two targets on one accessor of an auto-property
    /// on one line when a target has more than two lists, under LF and CRLF
    /// </summary>
    /// <param name="lists">Attribute lists, with markup for every expected diagnostic</param>
    /// <param name="fixedLists">Attribute lists after one Fix All application</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-018")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("[param: A] [return: B] {|RH5531:[param: B]|} {|RH5531:[return: D]|} {|RH5531:[param: D]|}", "[param: A, B, D] [return: B, D]")]
    [DataRow("[return: A, B] {|RH5531:[return: D]|} {|RH5531:[return: F]|}", "[return: A, B, D, F]")]
    [DataRow("[param: A] {|RH5531:[param: B]|} {|RH5531:[param: D]|}", "[param: A, B, D]")]
    public async Task VerifyFixAllMergesAlternatingGroupsOfThreeOrMoreListsInOneIteration(string lists, string fixedLists)
    {
        const string source = """
                              class C
                              {
                                  int P { LISTS get; set; }
                              }

                              sealed class A : System.Attribute
                              {
                              }

                              sealed class B : System.Attribute
                              {
                              }

                              sealed class D : System.Attribute
                              {
                              }

                              sealed class F : System.Attribute
                              {
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source.Replace("LISTS", lists), endOfLine),
                         ConvertEndOfLine(source.Replace("LISTS", fixedLists), endOfLine),
                         test => test.NumberOfFixAllIterations = 1);
        }
    }

    /// <summary>
    /// Verifies that one Fix All application merges the alternating lists of three targets on one accessor, and lists of one
    /// target written with and without the <c>method:</c> specifier around a <c>type:</c> list, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-002")]
    [Requirement("RH5531-005")]
    [Requirement("SHARED-ATTR-015")]
    [Requirement("SHARED-ATTR-018")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllMergesThreeAlternatingTargetsOfOneAccessorInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; [param: A] [return: B] [D] {|RH5531:[param: B]|} {|RH5531:[return: D]|} {|RH5531:[method: F]|} set; }

                                    int Q { [A] [type: B] {|RH5531:[method: D]|} get; set; }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }

                                sealed class D : System.Attribute
                                {
                                }

                                sealed class F : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; [param: A, B] [return: B, D] [D, F] set; }

                                     int Q { [A, D] [type: B] get; set; }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }

                                 sealed class D : System.Attribute
                                 {
                                 }

                                 sealed class F : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an accessor's second list, whose line begins inside the first one, is not offered until
    /// the first list is split, and that Fix All gives the result of the single fixes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-030")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifySplitFixWaitsForTheSplitOfTheFirstListOfTheSameAccessor(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _v;

                                    int P
                                    {
                                        {|RH5531:[A,
                                            B]|} {|RH5531:[param: A, B]|} get => _v;
                                    }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string firstFixedData = """
                                      class C
                                      {
                                          private int _v;

                                          int P
                                          {
                                              [A]
                                              [B] {|RH5531:[param: A, B]|} get => _v;
                                          }
                                      }

                                      sealed class A : System.Attribute
                                      {
                                      }

                                      sealed class B : System.Attribute
                                      {
                                      }
                                      """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _v;

                                     int P
                                     {
                                         [A]
                                         [B] [param: A]
                                         [param: B] get => _v;
                                     }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyEachFixAllApplicationWithEndOfLine([testData, firstFixedData, fixedData], endOfLine);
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
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                sealed class FourthAttribute : System.Attribute
                                {
                                }
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        {|#0:[First, Second]|} {|#1:[Third, Fourth]|}
                                        get;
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
                                 sealed class ThirdAttribute : System.Attribute
                                 {
                                 }
                                 sealed class FourthAttribute : System.Attribute
                                 {
                                 }
                                 internal class Example
                                 {
                                     internal int Value
                                     {
                                         [First]
                                         [Second] [Third]
                                         [Fourth]
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        // Two multi-attribute lists sit back to back on one line of the same get accessor: each split changes only its
        // own list, so the second list's first attribute stays on the line on which the first list's last attribute now
        // stands.
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  Configure: config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}