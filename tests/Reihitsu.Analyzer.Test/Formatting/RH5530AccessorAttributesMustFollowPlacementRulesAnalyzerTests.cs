using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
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
    /// Verifies that the code fix is offered for a list whose line comment keeps its <c>]</c> on the next line, moves the token
    /// behind the list onto the next line, and leaves the comment between the same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                    {
                                        {|RH5530:[A // c
                                        ]|} get;
                                        set;
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                     {
                                         [A // c
                                         ]
                                         get;
                                         set;
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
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
    /// Verifies that an accessor attribute of an indexer on one line whose accessors have bodies is reported and fixed, also
    /// when the indexer carries an attribute list on a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyDiagnosticAndCodeFixForSingleLineIndexerAccessorAttributeWithPropertyAttribute()
    {
        const string testData = """
                                internal class Example
                                {
                                    [Example]
                                    internal int this[int index] { {|RH5530:[First]|} get { return index; } set { } }
                                }

                                sealed class FirstAttribute : System.Attribute
                                {
                                }

                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [Example]
                                     internal int this[int index] {
                                         [First]
                                         get { return index; } set { } }
                                 }

                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }

                                 sealed class ExampleAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that an accessor attribute of an event on one line whose accessors have bodies is reported and fixed, also
    /// when the event carries an attribute list on a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyDiagnosticAndCodeFixForSingleLineEventAccessorAttributeWithPropertyAttribute()
    {
        const string testData = """
                                internal class Example
                                {
                                    [Example]
                                    internal event System.EventHandler Changed { {|RH5530:[First]|} add { } remove { } }
                                }

                                sealed class FirstAttribute : System.Attribute
                                {
                                }

                                sealed class ExampleAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [Example]
                                     internal event System.EventHandler Changed {
                                         [First]
                                         add { } remove { } }
                                 }

                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }

                                 sealed class ExampleAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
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
    /// Verifies that an accessor attribute list with a comment between its brackets, on an auto-property on one line, is
    /// reported, because the comment stands inside the accessor list, and that the comment withholds the fix: a comment that
    /// RH5104 reports stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyDiagnosticForCommentInsideAccessorAttributeListOfSingleLinePropertyWithoutAFix()
    {
        const string source = """
                              internal class Example
                              {
                                  internal int Value { {|RH5530:[A /* c */]|} get; set; }
                              }

                              sealed class A : System.Attribute
                              {
                              }

                              sealed class B : System.Attribute
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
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

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<AccessorListSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                         scope => scope.CloseBraceToken);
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
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every accessor that shares its
    /// line with the declaration is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Placement, "RH5530"));
    }

    /// <summary>
    /// Verifies the examples of RH5530-001 and RH5530-004: on a property, an indexer, and an event on one line with an accessor
    /// body or a comment in the accessor list, every accessor list is reported, and Fix All starts each list and the token behind
    /// it on lines of their own, except for the lists whose fix the comment on their line withholds; the lists of an auto-property on one line are
    /// not reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-003")]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-006")]
    [Requirement("SHARED-ATTR-028")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyFixAllPlacesListsOfDeclarationsOnOneLineThatAreNoInlineAutoProperties(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int Q { {|RH5530:[A]|} get => 1; }

                                    int R { {|RH5530:[A, B]|} get => 1; }

                                    int S { {|RH5530:[A]|} {|RH5530:[B]|} get => 1; }

                                    int T { get => 1; {|RH5530:[param: A]|} set { } }

                                    int U { {|RH5530:[A]|} {|RH5530:[B]|} get; /* c */ set; }

                                    int this[int i] { {|RH5530:[A]|} get => i; }

                                    event System.Action E { {|RH5530:[A]|} add { } remove { } }

                                    int P { [A] get; set; }

                                    int V { get; [param: A] set; }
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
                                     int Q {
                                         [A]
                                         get => 1; }

                                     int R {
                                         [A, B]
                                         get => 1; }

                                     int S {
                                         [A]
                                         [B]
                                         get => 1; }

                                     int T { get => 1;
                                         [param: A]
                                         set { } }

                                     int U { {|RH5530:[A]|} {|RH5530:[B]|} get; /* c */ set; }

                                     int this[int i] {
                                         [A]
                                         get => i; }

                                     event System.Action E {
                                         [A]
                                         add { } remove { } }

                                     int P { [A] get; set; }

                                     int V { get; [param: A] set; }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the lists of both accessors of a property, an indexer, and an event on one line are reported, and that
    /// Fix All starts each of them and the token behind it on lines of their own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllPlacesListsOfBothAccessorsOfADeclarationOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int Q { {|RH5530:[A]|} get => 1; {|RH5530:[B]|} set { } }

                                    int this[int i] { {|RH5530:[A]|} get => i; {|RH5530:[B]|} set { } }

                                    event System.Action E { {|RH5530:[A]|} add { } {|RH5530:[B]|} remove { } }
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
                                     int Q {
                                         [A]
                                         get => 1;
                                         [B]
                                         set { } }

                                     int this[int i] {
                                         [A]
                                         get => i;
                                         [B]
                                         set { } }

                                     event System.Action E {
                                         [A]
                                         add { }
                                         [B]
                                         remove { } }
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
    /// Verifies that a comment anywhere inside the accessor list and a body of either accessor end the exemption of a
    /// property on one line, that a comment behind the accessor list does not, and that a comment behind a list does not
    /// keep that list from being reported for the opening brace in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-006")]
    [Requirement("SHARED-ATTR-031")]
    public async Task VerifyDiagnosticForEveryConditionThatEndsTheExemptionOfAPropertyOnOneLine()
    {
        const string testData = """
                                class C
                                {
                                    int P { {|RH5530:[A]|} get; set; /* c */ }

                                    public int Q { {|RH5530:[A]|} get; private /* c */ set; }

                                    int R { {|RH5530:[A]|} get; set { } }

                                    int S { {|RH5530:[A]|} get { return 1; } set { } }

                                    int T { [return: A] {|RH5530:[B]|} get => 1; }

                                    int U { {|RH5530:[A]|} /* c */ {|RH5530:[B]|} get; set; }

                                    int V { {|RH5530:[A]|} /* c */ get => 1; }

                                    int W { [A] get; set; } // c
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
    /// Verifies that the accessor list of an event on one line whose accessors have no bodies is not reported; the input does
    /// not compile, but the rule sees it while the code is typed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyAccessorListsOfAnEventOnOneLineWithoutAccessorBodiesAreJudgedAsThoseOfAnAutoProperty()
    {
        const string testData = """
                                class C
                                {
                                    event System.Action E { [A] add; remove; }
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
    /// Verifies that a <c>param:</c> list of a setter in an accessor list over several lines is reported and placed on a line
    /// of its own, and that one of an auto-property on one line is not reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-006")]
    [Requirement("SHARED-ATTR-028")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixPlacesAParamListOfASetterInAMultiLineAccessorList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    string _v = "";

                                    string P
                                    {
                                        get => _v;
                                        {|RH5530:[param: A]|} set => _v = value;
                                    }

                                    int Q { get; [param: A] set; }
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
                                     string _v = "";

                                     string P
                                     {
                                         get => _v;
                                         [param: A]
                                         set => _v = value;
                                     }

                                     int Q { get; [param: A] set; }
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
    /// Verifies the specification example: a list that shares its line only with the code in front of it is reported, behind an
    /// accessor and an opening brace, and the lists of an auto-property on one line are not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindCodeOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                    {
                                        get => 1; {|RH5530:[A]|}
                                        set
                                        {
                                        }
                                    }

                                    int Q { {|RH5530:[A]|}
                                        get => 1;
                                    }

                                    int R { [A] get; [A] set; }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix starts the list on its own line at the indentation of the declaration, and the declaration on
    /// the next one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-004")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesAListBehindCodeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                    {
                                        get => 1; {|RH5530:[A]|} set
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                     {
                                         get => 1;
                                         [A]
                                         set
                                         {
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix stays offered for an accessor, which is no member, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedForAnAccessorBehindACommentOnSeveralLines(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Diagnostics;

                              class C
                              {
                                  int P
                                  {
                                      get => 1; /* e
                                          f */ [Obsolete]
                                      {|RH5530:[DebuggerHidden]|} set { }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;
                                   using System.Diagnostics;

                                   class C
                                   {
                                       int P
                                       {
                                           get => 1; /* e
                                               f */ [Obsolete]
                                           [DebuggerHidden]
                                           set { }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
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