using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Test methods for <see cref="RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer"/> and <see cref="RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzerTests : BatchCodeFixTestsBase<RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer, RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that documentation elements in the canonical order do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifyCanonicalOrderProducesNoDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Adds two numbers.
                                    /// </summary>
                                    /// <typeparam name="T">Item type.</typeparam>
                                    /// <param name="a">First value.</param>
                                    /// <param name="b">Second value.</param>
                                    /// <returns>The sum.</returns>
                                    /// <exception cref="System.Exception">Thrown on failure.</exception>
                                    /// <remarks>
                                    /// Additional notes.
                                    /// </remarks>
                                    public T Add<T>(int a, int b)
                                    {
                                        return default;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a lone summary element does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifySummaryOnlyProducesNoDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Does something.
                                    /// </summary>
                                    public void Execute()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that multiple parameters in declaration order do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifyParametersInDeclarationOrderProduceNoDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Adds two numbers.
                                    /// </summary>
                                    /// <param name="a">First value.</param>
                                    /// <param name="b">Second value.</param>
                                    public void Add(int a, int b)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a non-standard custom element before the summary is tolerated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifyCustomElementBeforeSummaryProducesNoDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <custom>Note.</custom>
                                    /// <summary>
                                    /// Does something.
                                    /// </summary>
                                    public void Execute()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a returns element placed before the parameters is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyReturnsBeforeParametersIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Adds two numbers.
                                    /// </summary>
                                    /// <returns>The sum.</returns>
                                    /// {|#0:<param name="a">First value.</param>|}
                                    /// <param name="b">Second value.</param>
                                    public int Add(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Adds two numbers.
                                     /// </summary>
                                     /// <param name="a">First value.</param>
                                     /// <param name="b">Second value.</param>
                                     /// <returns>The sum.</returns>
                                     public int Add(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a returns element placed before the summary is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyReturnsBeforeSummaryIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <returns>The sum.</returns>
                                    /// {|#0:<summary>
                                    /// Adds two numbers.
                                    /// </summary>|}
                                    /// <param name="a">First value.</param>
                                    /// <param name="b">Second value.</param>
                                    public int Add(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Adds two numbers.
                                     /// </summary>
                                     /// <param name="a">First value.</param>
                                     /// <param name="b">Second value.</param>
                                     /// <returns>The sum.</returns>
                                     public int Add(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a remarks element placed before the returns element is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyRemarksBeforeReturnsIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Provides a value.
                                    /// </summary>
                                    /// <remarks>
                                    /// Additional notes.
                                    /// </remarks>
                                    /// {|#0:<returns>The value.</returns>|}
                                    public int GetValue()
                                    {
                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Provides a value.
                                     /// </summary>
                                     /// <returns>The value.</returns>
                                     /// <remarks>
                                     /// Additional notes.
                                     /// </remarks>
                                     public int GetValue()
                                     {
                                         return 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a type parameter element placed after a parameter element is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyTypeParameterAfterParameterIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Creates an item.
                                    /// </summary>
                                    /// <param name="value">Value.</param>
                                    /// {|#0:<typeparam name="T">Item type.</typeparam>|}
                                    public T Create<T>(int value)
                                    {
                                        return default;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Creates an item.
                                     /// </summary>
                                     /// <typeparam name="T">Item type.</typeparam>
                                     /// <param name="value">Value.</param>
                                     public T Create<T>(int value)
                                     {
                                         return default;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an exception element placed before the returns element is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyExceptionBeforeReturnsIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Divides two numbers.
                                    /// </summary>
                                    /// <exception cref="System.Exception">Thrown on failure.</exception>
                                    /// {|#0:<returns>The quotient.</returns>|}
                                    public int Divide(int a, int b)
                                    {
                                        return a / b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Divides two numbers.
                                     /// </summary>
                                     /// <returns>The quotient.</returns>
                                     /// <exception cref="System.Exception">Thrown on failure.</exception>
                                     public int Divide(int a, int b)
                                     {
                                         return a / b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a trailing seealso element remains last while the canonical elements are reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifySeealsoRemainsLastWhenCanonicalElementsAreReordered()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Adds two numbers.
                                    /// </summary>
                                    /// <returns>The sum.</returns>
                                    /// {|#0:<param name="a">First value.</param>|}
                                    /// <seealso cref="System.Object"/>
                                    public int Add(int a)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Adds two numbers.
                                     /// </summary>
                                     /// <param name="a">First value.</param>
                                     /// <returns>The sum.</returns>
                                     /// <seealso cref="System.Object"/>
                                     public int Add(int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a leading inheritdoc element remains first while the canonical elements are reordered around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyLeadingInheritdocRemainsFirstWhileCanonicalElementsAreReordered()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <inheritdoc/>
                                    /// <returns>The value.</returns>
                                    /// {|#0:<summary>
                                    /// Provides a value.
                                    /// </summary>|}
                                    public int GetValue()
                                    {
                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <inheritdoc/>
                                     /// <summary>
                                     /// Provides a value.
                                     /// </summary>
                                     /// <returns>The value.</returns>
                                     public int GetValue()
                                     {
                                         return 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a custom element between two elements moves with the element before it when they are reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-009")]
    public async Task VerifyCustomElementBetweenCanonicalElementsMovesWithTheElementBeforeIt()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <returns>The value.</returns>
                                    /// <custom>Note.</custom>
                                    /// {|#0:<summary>
                                    /// Provides a value.
                                    /// </summary>|}
                                    public int GetValue()
                                    {
                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Provides a value.
                                     /// </summary>
                                     /// <returns>The value.</returns>
                                     /// <custom>Note.</custom>
                                     public int GetValue()
                                     {
                                         return 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an inheritdoc element placed after the summary is reordered to the front
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyInheritdocAfterSummaryIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Does something.
                                    /// </summary>
                                    /// {|#0:<inheritdoc/>|}
                                    public void Execute()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <inheritdoc/>
                                     /// <summary>
                                     /// Does something.
                                     /// </summary>
                                     public void Execute()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an include element placed before the inheritdoc element is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyIncludeBeforeInheritdocIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <include file="doc.xml" path="//member"/>
                                    /// {|#0:<inheritdoc/>|}
                                    public void Execute()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <inheritdoc/>
                                     /// <include file="doc.xml" path="//member"/>
                                     public void Execute()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a seealso element placed before the summary is reordered to the end
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifySeealsoBeforeSummaryIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <seealso cref="System.Object"/>
                                    /// {|#0:<summary>
                                    /// Does something.
                                    /// </summary>|}
                                    public void Execute()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Does something.
                                     /// </summary>
                                     /// <seealso cref="System.Object"/>
                                     public void Execute()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that inheritdoc, include and seealso in their canonical positions do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifyDocumentationSourceAndSeealsoInCanonicalOrderProduceNoDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <inheritdoc/>
                                    /// <include file="doc.xml" path="//member"/>
                                    /// <summary>
                                    /// Provides a value.
                                    /// </summary>
                                    /// <returns>The value.</returns>
                                    /// <seealso cref="System.Object"/>
                                    public int GetValue()
                                    {
                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a permission element after an exception element does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifyPermissionAfterExceptionProducesNoDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Divides two numbers.
                                    /// </summary>
                                    /// <exception cref="System.Exception">Thrown on failure.</exception>
                                    /// <permission cref="System.Object">Requires elevated trust.</permission>
                                    public int Divide(int a, int b)
                                    {
                                        return a / b;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a permission element placed before the exception element is reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-004")]
    public async Task VerifyPermissionBeforeExceptionIsReorderedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Divides two numbers.
                                    /// </summary>
                                    /// <permission cref="System.Object">Requires elevated trust.</permission>
                                    /// {|#0:<exception cref="System.Exception">Thrown on failure.</exception>|}
                                    public int Divide(int a, int b)
                                    {
                                        return a / b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Divides two numbers.
                                     /// </summary>
                                     /// <exception cref="System.Exception">Thrown on failure.</exception>
                                     /// <permission cref="System.Object">Requires elevated trust.</permission>
                                     public int Divide(int a, int b)
                                     {
                                         return a / b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <returns>The sum.</returns>
                                  /// <summary>
                                  /// Adds two numbers.
                                  /// </summary>
                                  internal int Execute()
                                  {
                                      return 0;
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that an element standing after an element that comes later in the order is reported, whether it is
    /// closed by an end tag or empty
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    public async Task VerifyElementsOutOfThePrescribedOrderAreReported()
    {
        const string testData = """
                                class C
                                {
                                    /// <returns>Sum</returns>
                                    /// {|#0:<summary>
                                    /// Adds
                                    /// </summary>|}
                                    /// <param name="a">First</param>
                                    int Add(int a)
                                    {
                                        return a;
                                    }

                                    /// <summary>
                                    /// Value
                                    /// </summary>
                                    /// <seealso cref="C"/>
                                    /// {|#1:<inheritdoc/>|}
                                    int A;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that elements of one kind in any order among themselves, a custom element, and a nested element are
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifySameKindCustomAndNestedElementsDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Adds
                                    /// </summary>
                                    /// <param name="b">Second</param>
                                    /// <param name="a">First</param>
                                    /// <custom>Custom</custom>
                                    /// <returns>Sum</returns>
                                    /// <remarks><returns>Nested</returns></remarks>
                                    int Add(int a, int b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that only the first element out of order is reported, even when later elements are out of order too
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-003")]
    public async Task VerifyOnlyTheFirstElementOutOfOrderIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// <exception cref="System.Exception">Fails</exception>
                                    /// {|#0:<returns>Value</returns>|}
                                    /// <example>Example</example>
                                    /// <value>Value</value>
                                    int A => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: the fix sorts the elements into the prescribed order, and a custom element moves
    /// with the element before it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-009")]
    public async Task VerifySpecificationExampleSortsElementsAndMovesCustomElement()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Adds
                                    /// </summary>
                                    /// <remarks>Remarks</remarks>
                                    /// <custom>Custom</custom>
                                    /// {|#0:<param name="a">First</param>|}
                                    /// <returns>Sum</returns>
                                    int Add(int a)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>
                                     /// Adds
                                     /// </summary>
                                     /// <param name="a">First</param>
                                     /// <returns>Sum</returns>
                                     /// <remarks>Remarks</remarks>
                                     /// <custom>Custom</custom>
                                     int Add(int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when a top-level element of the reported comment has
    /// no end tag, whether it is the reported element, an element the fix would move, or an element that keeps its
    /// position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8309-004")]
    public async Task VerifySpecificationExampleWithholdsFixForElementsWithoutEndTag()
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S
                              |}    int A() => 0;

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  /// <param name="a">P
                                  int M(int a) => a;

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  /// <seealso cref="C">X
                                  int N() => 0;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the reported element is closed by an end tag of another name, so that
    /// end tag is not moved with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyNoCodeFixForReportedElementClosedByEndTagOfAnotherName()
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S</returns>|}
                                  int A()
                                  {
                                      return 0;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that end-tag names are compared exactly: no code fix is offered when the reported summary's end tag
    /// differs only in case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyNoCodeFixForReportedElementClosedByEndTagDifferingOnlyInCase()
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </Summary>|}
                                  int A()
                                  {
                                      return 0;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the other side of the boundary: an element without an end tag of its own nested inside a top-level
    /// element closed by its own end tag does not withhold the fix, and its text is kept
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8309-004")]
    public async Task VerifyCodeFixIsOfferedWhenOnlyANestedElementLacksAnEndTagOfItsOwn()
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R <see>x</y></returns>
                                  /// {|#0:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A()
                                  {
                                      return 0;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// S
                                       /// </summary>
                                       /// <returns>R <see>x</y></returns>
                                       int A()
                                       {
                                           return 0;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when text, an XML comment, a CDATA section, a
    /// processing instruction, or an entity reference for a character that is not white space stands at the top level of
    /// the reported comment, between, before, or after the elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifySpecificationExampleWithholdsFixForTextAndNodesBesideTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// Text between
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;

                                  /// <remarks>R</remarks>
                                  /// <!-- c -->
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int B;

                                  /// Intro
                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int D;

                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  /// Outro
                                  int E;

                                  /// <remarks>R</remarks>
                                  /// <![CDATA[x]]>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int F;

                                  /// <remarks>R</remarks>
                                  /// <?pi x?>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int G;

                                  /// <remarks>R</remarks>
                                  /// &amp;
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int H;

                                  /** <remarks>R</remarks>
                                   * Text between
                                   * {|RH8309:<summary>S</summary>|} */
                                  int I;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that text between the elements withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForTextBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// Text between
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that an XML comment between the elements withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForXmlCommentBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// <!-- c -->
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that text before the first element withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForTextBeforeTheFirstElement()
    {
        const string source = """
                              class C
                              {
                                  /// Intro
                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that text after the last element withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForTextAfterTheLastElement()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  /// Outro
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a CDATA section between the elements withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForCDataSectionBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// <![CDATA[x]]>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a processing instruction between the elements withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForProcessingInstructionBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// <?pi x?>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that an entity reference standing alone between the elements is text that withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForEntityReferenceBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// &amp;
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the other side of the boundary: blank documentation lines between the elements are white space and do
    /// not withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    [Requirement("RH8309-004")]
    public async Task VerifyCodeFixIsOfferedWhenOnlyWhiteSpaceStandsBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  ///
                                  /// {|#0:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// S
                                       /// </summary>
                                       ///
                                       /// <remarks>R</remarks>
                                       int A;
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a document sorts the comment that holds nothing but its elements and
    /// leaves the comments whose fix is withheld reported and unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyFixAllLeavesCommentsWithWithheldFixUnchanged()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;

                                  /// <remarks>R</remarks>
                                  /// Text between
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int B;

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S</returns>|}
                                  int D()
                                  {
                                      return 0;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// S
                                       /// </summary>
                                       /// <remarks>R</remarks>
                                       int A;

                                       /// <remarks>R</remarks>
                                       /// Text between
                                       /// {|RH8309:<summary>
                                       /// S
                                       /// </summary>|}
                                       int B;

                                       /// <returns>R</returns>
                                       /// {|RH8309:<summary>S</returns>|}
                                       int D()
                                       {
                                           return 0;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that no code fix is offered for a reported summary without an end tag in a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyNoCodeFixForReportedElementWithoutEndTagWithCarriageReturnLineFeed()
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S
                              |}    int A() => 0;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies that text between the elements withholds the fix in a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForTextBetweenTheElementsWithCarriageReturnLineFeed()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// Text between
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a decimal character reference that stands for a space is white space,
    /// so it does not withhold the fix and stays where it is written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    [Requirement("RH8309-004")]
    public async Task VerifyCodeFixIsOfferedWhenACharacterReferenceForASpaceStandsBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// &#32;
                                  /// {|#0:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// S
                                       /// </summary>
                                       /// &#32;
                                       /// <remarks>R</remarks>
                                       int A;
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a hexadecimal character reference that stands for a tab is white space,
    /// so it does not withhold the fix and stays where it is written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    [Requirement("RH8309-004")]
    public async Task VerifyCodeFixIsOfferedWhenAHexadecimalCharacterReferenceForATabStandsBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// &#x9;
                                  /// {|#0:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// S
                                       /// </summary>
                                       /// &#x9;
                                       /// <remarks>R</remarks>
                                       int A;
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a character reference for a character that is not white space withholds the fix, as the entity
    /// reference does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForCharacterReferenceForALetterBetweenTheElements()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// &#65;
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment the formatter refuses in the body of the documented method does not withhold the fix:
    /// the fix changes only the order of the elements, so the body, refused comment included, stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    public async Task VerifyFixSortsElementsOfMemberThatHoldsACommentTheFormatterRefuses()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Adds two numbers.
                                  /// </summary>
                                  /// <returns>The sum.</returns>
                                  /// {|#0:<param name="a">First value.</param>|}
                                  /// <param name="b">Second value.</param>
                                  public int Add(int a, int b)
                                  {
                                      int /* c */ sum = a + b;

                                      return sum;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Adds two numbers.
                                       /// </summary>
                                       /// <param name="a">First value.</param>
                                       /// <param name="b">Second value.</param>
                                       /// <returns>The sum.</returns>
                                       public int Add(int a, int b)
                                       {
                                           int /* c */ sum = a + b;

                                           return sum;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example for a type directly in the compilation unit: the fix sorts the elements and
    /// keeps the type's code as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    public async Task VerifySpecificationExampleKeepsTheRestOfATypeDirectlyInTheCompilationUnit()
    {
        const string testData = """
                                /// <remarks>Remarks</remarks>
                                /// {|#0:<summary>
                                /// Runs
                                /// </summary>|}
                                public class C { void I<T>() { } }
                                """;
        const string fixedData = """
                                 /// <summary>
                                 /// Runs
                                 /// </summary>
                                 /// <remarks>Remarks</remarks>
                                 public class C { void I<T>() { } }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example for a type directly in the compilation unit in a document whose line breaks
    /// are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    public async Task VerifySpecificationExampleKeepsTheRestOfATypeDirectlyInTheCompilationUnitWithCarriageReturnLineFeed()
    {
        var testData = NormalizeToCarriageReturnLineFeed("""
                                                         /// <remarks>Remarks</remarks>
                                                         /// {|#0:<summary>
                                                         /// Runs
                                                         /// </summary>|}
                                                         public class C { void I<T>() { } }
                                                         """);
        var fixedData = NormalizeToCarriageReturnLineFeed("""
                                                          /// <summary>
                                                          /// Runs
                                                          /// </summary>
                                                          /// <remarks>Remarks</remarks>
                                                          public class C { void I<T>() { } }
                                                          """);

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps an expression-bodied method and each element's own lines as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    public async Task VerifyFixKeepsExpressionBodyAndElementLinesAsWritten()
    {
        const string testData = """
                                class C
                                {
                                    /// <returns>Sum</returns>
                                    /// {|#0:<summary>Adds</summary>|}
                                    /// <param name="a">First</param>
                                    int Add(int a) => a;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Adds</summary>
                                     /// <param name="a">First</param>
                                     /// <returns>Sum</returns>
                                     int Add(int a) => a;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the empty body of a documented type in a namespace and the nested members as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    public async Task VerifyFixKeepsTypeBodyAndNestedMembersAsWritten()
    {
        const string testData = """
                                namespace N
                                {
                                    /// <remarks>R</remarks>
                                    /// {|#0:<summary>
                                    /// S
                                    /// </summary>|}
                                    public class C { }

                                    /// <remarks>R</remarks>
                                    /// {|#1:<summary>
                                    /// T
                                    /// </summary>|}
                                    public class D
                                    {
                                        int A(int a) => a;

                                        void B(){ }
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     /// <summary>
                                     /// S
                                     /// </summary>
                                     /// <remarks>R</remarks>
                                     public class C { }

                                     /// <summary>
                                     /// T
                                     /// </summary>
                                     /// <remarks>R</remarks>
                                     public class D
                                     {
                                         int A(int a) => a;

                                         void B(){ }
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example: a comment that starts behind code is reported, and no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-006")]
    public async Task VerifyNoCodeFixForCommentWrittenBehindCode()
    {
        const string source = """
                              class C
                              {
                                  int A; /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int B;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment that starts behind code is reported and gets no fix in a document whose line breaks are
    /// CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-006")]
    public async Task VerifyNoCodeFixForCommentWrittenBehindCodeWithCarriageReturnLineFeed()
    {
        const string source = """
                              class C
                              {
                                  int A; /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int B;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies that an element out of order in a later documentation comment of the declaration is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    public async Task VerifyElementOutOfOrderInLaterDocumentationCommentIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Adds
                                    /// </summary>

                                    /// <remarks>Remarks</remarks>
                                    /// {|#0:<param name="a">First</param>|}
                                    int Add(int a)
                                    {
                                        return a;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: an element out of order in a later documentation comment, separated from the
    /// first by a blank line, is reported, and no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-007")]
    public async Task VerifyNoCodeFixForLaterDocumentationCommentAfterBlankLine()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>

                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  int Add(int a)
                                  {
                                      return a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for an element out of order in a later documentation comment that an ordinary
    /// comment separates from the first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-007")]
    public async Task VerifyNoCodeFixForLaterDocumentationCommentAfterOrdinaryComment()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  int Add(int a)
                                  {
                                      return a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for an element out of order in a later documentation comment when the first
    /// documentation comment is a delimited one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-007")]
    public async Task VerifyNoCodeFixForLaterDocumentationCommentAfterDelimitedDocumentationComment()
    {
        const string source = """
                              class C
                              {
                                  /** <summary>Adds</summary> */
                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  int Add(int a)
                                  {
                                      return a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for an element out of order in a later documentation comment that a
    /// preprocessor directive separates from the first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-007")]
    public async Task VerifyNoCodeFixForLaterDocumentationCommentAfterDirective()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>
                                  #pragma warning disable CS0168
                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  int Add(int a)
                                  {
                                      return a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for an element out of order in a later documentation comment in a document
    /// whose line breaks are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-007")]
    public async Task VerifyNoCodeFixForLaterDocumentationCommentWithCarriageReturnLineFeed()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>

                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  int Add(int a)
                                  {
                                      return a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies the specification example: when the first documentation comment is reported, the fix sorts it and keeps
    /// the blank line and the later comment as they are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-007")]
    public async Task VerifySpecificationExampleSortsFirstCommentAndKeepsLaterComment()
    {
        const string testData = """
                                class C
                                {
                                    /// <remarks>Remarks</remarks>
                                    /// {|#0:<summary>
                                    /// Runs
                                    /// </summary>|}

                                    /// <param name="a">First</param>
                                    void Run(int a)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>
                                     /// Runs
                                     /// </summary>
                                     /// <remarks>Remarks</remarks>

                                     /// {|RH8309:<param name="a">First</param>|}
                                     void Run(int a)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     },
                     Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a sorted first comment in a document whose line breaks are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-007")]
    public async Task VerifySpecificationExampleSortsFirstCommentAndKeepsLaterCommentWithCarriageReturnLineFeed()
    {
        var testData = NormalizeToCarriageReturnLineFeed("""
                                                         class C
                                                         {
                                                             /// <remarks>Remarks</remarks>
                                                             /// {|#0:<summary>
                                                             /// Runs
                                                             /// </summary>|}

                                                             /// <param name="a">First</param>
                                                             void Run(int a)
                                                             {
                                                             }
                                                         }
                                                         """);
        var fixedData = NormalizeToCarriageReturnLineFeed("""
                                                          class C
                                                          {
                                                              /// <summary>
                                                              /// Runs
                                                              /// </summary>
                                                              /// <remarks>Remarks</remarks>

                                                              /// {|RH8309:<param name="a">First</param>|}
                                                              void Run(int a)
                                                              {
                                                              }
                                                          }
                                                          """);

        await Verify(testData,
                     fixedData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     },
                     Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an element out of order in the documentation comment of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    public async Task VerifyElementOutOfOrderOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                /// <summary>
                                /// Customer.
                                /// </summary>
                                /// <remarks>x</remarks>
                                /// {|#0:<param name="A">a</param>|}
                                public record R(int A);
                                """;

        await Verify(testData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an element out of order in the documentation comment of a class with a primary constructor is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    public async Task VerifyElementOutOfOrderOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                /// <summary>
                                /// Service.
                                /// </summary>
                                /// <remarks>x</remarks>
                                /// {|#0:<param name="value">Value</param>|}
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: an element out of order in a <c>/** */</c> comment is reported, whether the
    /// elements stand on one line or on several, and whether the comment starts its line or stands behind code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    public async Task VerifySpecificationExampleReportsDelimitedComments()
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks>
                                   * {|RH8309:<summary>E</summary>|} */
                                  int A;

                                  /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                                  int B;

                                  int D; /** <remarks>R</remarks>
                                   * {|RH8309:<summary>E</summary>|} */
                                  int E;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that elements in order, elements of one kind in any order among themselves, a custom element, and a nested
    /// element of a <c>/** */</c> comment are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-002")]
    public async Task VerifyDelimitedCommentsInOrderProduceNoDiagnostics()
    {
        const string source = """
                              class C
                              {
                                  /** <summary>S</summary> <remarks>R</remarks> */
                                  int A;

                                  /**
                                   * <custom>Custom</custom>
                                   * <summary>Adds</summary>
                                   * <param name="b">Second</param>
                                   * <param name="a">First</param>
                                   * <custom>Custom</custom>
                                   * <returns>Sum</returns>
                                   * <remarks><returns>Nested</returns></remarks>
                                   */
                                  int Add(int a, int b)
                                  {
                                      return a + b;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that only the first element out of order of a <c>/** */</c> comment is reported, across all of its lines,
    /// even when later elements are out of order too
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-003")]
    public async Task VerifyOnlyTheFirstElementOutOfOrderOfADelimitedCommentIsReported()
    {
        const string source = """
                              class C
                              {
                                  /** <exception cref="System.Exception">Fails</exception>
                                   * {|RH8309:<returns>
                                   * Value
                                   * </returns>|}
                                   * <example>Example</example> <value>Value</value> */
                                  int A => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element out of order in a <c>/** */</c> comment is reported once on a type, a type with a primary
    /// constructor, a positional record, a delegate, an enum, and an enum member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    public async Task VerifyElementOutOfOrderInTheDelimitedCommentOfEachKindOfDeclarationIsReportedOnce()
    {
        const string source = """
                              /** <remarks>R</remarks> {|RH8309:<param name="value">Value</param>|} */
                              public class Service(int value)
                              {
                                  public int Value => value;
                              }

                              /** <remarks>R</remarks> {|RH8309:<param name="A">First</param>|} */
                              public record Point(int A);

                              /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                              [System.Obsolete]
                              public interface IService
                              {
                                  /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                                  void Run();
                              }

                              /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                              public delegate void Handler();

                              /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                              public enum Color
                              {
                                  /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                                  Red,
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment is not reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsForDelimitedCommentWhenDocumentationModeIsNone()
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks> <summary>E</summary> */
                                  int A;
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that an element whose tag name has another letter case, a namespace prefix, or an XML namespace is not in the
    /// prescribed order, in a <c>/** */</c> comment as in a <c>///</c> comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-001")]
    [Requirement("SHARED-DOC-023")]
    public async Task VerifyTagNamesInAnotherFormAreNotInTheOrderInEitherCommentForm(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <Remarks>R</Remarks> <summary>E</summary> */
                                  int A;

                                  /** <x:remarks xmlns:x="u">R</x:remarks> <summary>E</summary> */
                                  int B;

                                  /// <Remarks>R</Remarks>
                                  /// <summary>E</summary>
                                  int D;

                                  /// <x:remarks xmlns:x="u">R</x:remarks>
                                  /// <summary>E</summary>
                                  int E;

                                  /** <remarks xmlns="u">R</remarks> <summary>E</summary> */
                                  int F;

                                  /// <remarks xmlns="u">R</remarks>
                                  /// <summary>E</summary>
                                  int G;
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix sorts the elements of <c>/** */</c> comments on one line, on several
    /// lines, over several lines each, and on lines without a leading <c>*</c>, and one Fix All sorts them all
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-004")]
    public async Task VerifySpecificationExampleSortsDelimitedComments(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks>
                                   * {|RH8309:<summary>E</summary>|} */
                                  int A;

                                  /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                                  int B;

                                  /**
                                   * <remarks>
                                   * R
                                   * </remarks>
                                   * {|RH8309:<summary>
                                   * E
                                   * </summary>|}
                                   */
                                  int D;

                                  /**
                                     <remarks>R</remarks>
                                     {|RH8309:<summary>E</summary>|}
                                  */
                                  int E;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** <summary>E</summary>
                                        * <remarks>R</remarks> */
                                       int A;

                                       /** <summary>E</summary> <remarks>R</remarks> */
                                       int B;

                                       /**
                                        * <summary>
                                        * E
                                        * </summary>
                                        * <remarks>
                                        * R
                                        * </remarks>
                                        */
                                       int D;

                                       /**
                                          <summary>E</summary>
                                          <remarks>R</remarks>
                                       */
                                       int E;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix sorts several elements of a <c>/** */</c> comment, among them elements that touch each other,
    /// and keeps elements of the same kind in the order they are written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-004")]
    public async Task VerifyFixSortsManyElementsOfADelimitedComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks>{|RH8309:<returns>Sum</returns>|}
                                   * <param name="b">Second</param> <param name="a">First</param>
                                   * <summary>Adds</summary> */
                                  int Add(int a, int b)
                                  {
                                      return a + b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** <summary>Adds</summary><param name="b">Second</param>
                                        * <param name="a">First</param> <returns>Sum</returns>
                                        * <remarks>R</remarks> */
                                       int Add(int a, int b)
                                       {
                                           return a + b;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that text, an XML comment, a CDATA section, a processing instruction, and an entity reference for a character
    /// that is not white space withhold the fix in a <c>/** */</c> comment, between, before, and after the elements
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForNodesBesideTheElementsOfADelimitedComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** Intro <remarks>R</remarks> {|RH8309:<summary>S</summary>|} */
                                  int A;

                                  /** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} Outro */
                                  int B;

                                  /** <remarks>R</remarks>
                                   * <!-- c -->
                                   * {|RH8309:<summary>S</summary>|} */
                                  int D;

                                  /** <remarks>R</remarks> <![CDATA[x]]> {|RH8309:<summary>S</summary>|} */
                                  int E;

                                  /** <remarks>R</remarks> <?pi x?> {|RH8309:<summary>S</summary>|} */
                                  int F;

                                  /** <remarks>R</remarks> &amp; {|RH8309:<summary>S</summary>|} */
                                  int G;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a line that holds only a <c>*</c>, a character reference for a space, and a
    /// closing <c>**/</c> on a line of its own do not withhold the fix of a <c>/** */</c> comment and stay where they are
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-005")]
    [Requirement("RH8309-004")]
    public async Task VerifyFixSortsADelimitedCommentWithOnlyWhiteSpaceBetweenTheElements(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /**
                                   * <remarks>R</remarks>
                                   *
                                   * &#32;
                                   * {|RH8309:<summary>S</summary>|}
                                   **/
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /**
                                        * <summary>S</summary>
                                        *
                                        * &#32;
                                        * <remarks>R</remarks>
                                        **/
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for a <c>/** */</c> comment when an element is closed by an end tag of another name
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyNoCodeFixForDelimitedCommentWithAnElementWithoutAnEndTagOfItsOwn(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <returns>R</returns> {|RH8309:<summary>S</returns>|} */
                                  int A() => 0;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that text between an element and the custom element behind it, or between two custom elements, withholds the
    /// fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-005")]
    public async Task VerifyNoCodeFixForTextBesideACustomElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// Text
                                  /// <custom>X</custom>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int A;

                                  /// <remarks>R</remarks>
                                  /// <custom>X</custom>
                                  /// Text
                                  /// <other/>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int B;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a <c>///</c> or <c>/** */</c> comment behind code, or behind an ordinary comment
    /// on its line, is reported, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-006")]
    public async Task VerifySpecificationExampleWithholdsFixForCommentsThatDoNotStartTheirOwnLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int A; /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>
                                  /// S
                                  /// </summary>|}
                                  int B;

                                  int D; /** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} */ int E;

                                  /* c */ /** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} */
                                  int F;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for a <c>///</c> comment behind an ordinary comment on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-006")]
    public async Task VerifyNoCodeFixForTripleSlashCommentBehindAnOrdinaryComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /* c */ /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: code only behind a <c>/** */</c> comment on its line does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-006")]
    [Requirement("RH8309-004")]
    public async Task VerifySpecificationExampleSortsDelimitedCommentInFrontOfCodeOnItsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} */ int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** <summary>S</summary> <remarks>R</remarks> */ int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: no fix is offered for a <c>/** */</c> comment behind a <c>///</c> comment, and for
    /// a comment behind one that documents nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-007")]
    public async Task VerifySpecificationExampleWithholdsFixForLaterDelimitedCommentAndBehindCommentThatDocumentsNothing(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Adds</summary>
                                  /** <remarks>R</remarks> {|RH8309:<param name="a">First</param>|} */
                                  int Add(int a)
                                  {
                                      return a;
                                  }

                                  /// <summary>Subtracts</summary>
                                  // An ordinary comment
                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  int Subtract(int a)
                                  {
                                      return -a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that only the first element out of order of a declaration with two documentation comments is reported, and that
    /// fixing it sorts the first comment and leaves the later one unchanged and reported, for each pairing of the comment forms
    /// that holds a <c>/** */</c> comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-007")]
    public async Task VerifyFixAllSortsTheFirstCommentAndLeavesTheLaterOneReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} */

                                  /// <returns>Sum</returns>
                                  /// <param name="a">First</param>
                                  int Add(int a) => a;

                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>S</summary>|}

                                  /** <returns>Sum</returns> <param name="a">First</param> */
                                  int Subtract(int a) => -a;

                                  /** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} */

                                  /** <returns>Sum</returns> <param name="a">First</param> */
                                  int Negate(int a) => -a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** <summary>S</summary> <remarks>R</remarks> */

                                       /// {|RH8309:<returns>Sum</returns>|}
                                       /// <param name="a">First</param>
                                       int Add(int a) => a;

                                       /// <summary>S</summary>
                                       /// <remarks>R</remarks>

                                       /** {|RH8309:<returns>Sum</returns>|} <param name="a">First</param> */
                                       int Subtract(int a) => -a;

                                       /** <summary>S</summary> <remarks>R</remarks> */

                                       /** {|RH8309:<returns>Sum</returns>|} <param name="a">First</param> */
                                       int Negate(int a) => -a;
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
    /// Verifies the specification example: a <c>///</c> or <c>/** */</c> comment on an accessor, in its body, behind an
    /// attribute list, or detached by an ordinary comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-008")]
    public async Task VerifySpecificationExampleDoesNotReportCommentsThatDocumentNothing()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int A
                                  {
                                      /** <remarks>R</remarks> <summary>E</summary> */
                                      get
                                      {
                                          /// <remarks>R</remarks>
                                          /// <summary>E</summary>
                                          return 1;
                                      }

                                      /// <remarks>R</remarks>
                                      /// <summary>E</summary>
                                      set
                                      {
                                          /** <remarks>R</remarks> <summary>E</summary> */
                                      }
                                  }

                                  [Obsolete]
                                  /** <remarks>R</remarks> <summary>E</summary> */
                                  int B;

                                  [Obsolete]
                                  /// <remarks>R</remarks>
                                  /// <summary>E</summary>
                                  int D;

                                  /** <remarks>R</remarks> <summary>E</summary> */
                                  // An ordinary comment detaches the comment above it
                                  /** <summary>Documents E</summary> */
                                  int E;

                                  /// <remarks>R</remarks>
                                  /// <summary>E</summary>
                                  // An ordinary comment detaches the comment above it
                                  /// <summary>Documents F</summary>
                                  int F;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: an ordinary comment that only follows a <c>/** */</c> comment, and a blank line in
    /// front of the next documentation comment, do not detach it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8309-008")]
    public async Task VerifySpecificationExampleReportsCommentsThatAreNotDetached()
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                                  // An ordinary comment
                                  int A;

                                  /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */

                                  /** <seealso cref="C"/> */
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a comment in front of a namespace, a parameter, a local function, an argument, or a later modifier, and
    /// one behind the last member are not reported
    /// </summary>
    /// <param name="comment">Documentation comment whose second element is out of order</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <remarks>R</remarks> <summary>E</summary>")]
    [DataRow("/** <remarks>R</remarks> <summary>E</summary> */")]
    [Requirement("RH8309-008")]
    public async Task VerifyCommentsAtPlacesThatTakeNoDocumentationAreNotReported(string comment)
    {
        var source = $$"""
                       {{comment}}
                       namespace N
                       {
                           class C
                           {
                               internal
                               {{comment}}
                               static int A;

                               int M(
                                   {{comment}}
                                   int a)
                               {
                                   {{comment}}
                                   int Local(int b) => b;

                                   return Local(
                                       {{comment}}
                                       a);
                               }

                               {{comment}}
                           }
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a comment in front of a top-level statement is not reported
    /// </summary>
    /// <param name="comment">Documentation comment whose second element is out of order</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <remarks>R</remarks> <summary>E</summary>")]
    [DataRow("/** <remarks>R</remarks> <summary>E</summary> */")]
    [Requirement("RH8309-008")]
    public async Task VerifyCommentOnATopLevelStatementIsNotReported(string comment)
    {
        var source = $$"""
                       {{comment}}
                       System.Console.WriteLine();
                       """;

        await Verify(source, test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies both sides of the boundary for a preprocessor directive: it detaches a comment when a later documentation
    /// comment follows it, and does not when only the declaration follows
    /// </summary>
    /// <param name="comment">Documentation comment whose second element is out of order</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <remarks>R</remarks> <summary>E</summary>")]
    [DataRow("/** <remarks>R</remarks> <summary>E</summary> */")]
    [Requirement("RH8309-008")]
    public async Task VerifyDirectiveDetachesACommentOnlyInFrontOfALaterDocumentationComment(string comment)
    {
        var source = $$"""
                       class C
                       {
                           {{comment}}
                           #pragma warning disable CS0169
                           /// <summary>Documents A</summary>
                           int A;

                           /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
                           #pragma warning restore CS0169
                           int B;
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: a custom element does not separate the parameters written together, one behind a
    /// parameter stays behind it, and two in a row stay together
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifySpecificationExampleMovesCustomElementsWithTheElementBeforeThem(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>
                                  /// <remarks>Remarks</remarks>
                                  /// <custom>Custom</custom>
                                  /// {|RH8309:<param name="b">Second</param>|}
                                  /// <param name="a">First</param>
                                  /// <returns>Sum</returns>
                                  int Add(int a, int b)
                                  {
                                      return a + b;
                                  }

                                  /// <returns>Difference</returns>
                                  /// <first>First</first>
                                  /// <second/>
                                  /// {|RH8309:<param name="a">First</param>|}
                                  /// <custom>Custom</custom>
                                  /// <param name="b">Second</param>
                                  int Subtract(int a, int b)
                                  {
                                      return a - b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// Adds
                                       /// </summary>
                                       /// <param name="b">Second</param>
                                       /// <param name="a">First</param>
                                       /// <returns>Sum</returns>
                                       /// <remarks>Remarks</remarks>
                                       /// <custom>Custom</custom>
                                       int Add(int a, int b)
                                       {
                                           return a + b;
                                       }

                                       /// <param name="a">First</param>
                                       /// <custom>Custom</custom>
                                       /// <param name="b">Second</param>
                                       /// <returns>Difference</returns>
                                       /// <first>First</first>
                                       /// <second/>
                                       int Subtract(int a, int b)
                                       {
                                           return a - b;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a custom element behind the reported element moves up with it, one that opens the
    /// comment stays there, a blank line between two blocks stays, and a blank line inside a block moves with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifySpecificationExampleKeepsLeadingCustomElementAndBlankLinesBetweenBlocks(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>S</summary>|}
                                  /// <custom>X</custom>
                                  int A;

                                  /// <custom>X</custom>
                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int B;

                                  /// <remarks>R</remarks>
                                  /// <custom>X</custom>
                                  ///
                                  /// {|RH8309:<summary>S</summary>|}
                                  int D;

                                  /// <remarks>R</remarks>
                                  ///
                                  /// <custom>X</custom>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int E;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <custom>X</custom>
                                       /// <remarks>R</remarks>
                                       int A;

                                       /// <custom>X</custom>
                                       /// <summary>S</summary>
                                       /// <remarks>R</remarks>
                                       int B;

                                       /// <summary>S</summary>
                                       ///
                                       /// <remarks>R</remarks>
                                       /// <custom>X</custom>
                                       int D;

                                       /// <summary>S</summary>
                                       /// <remarks>R</remarks>
                                       ///
                                       /// <custom>X</custom>
                                       int E;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a custom element of a <c>/** */</c> comment moves with the element before it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifySpecificationExampleMovesCustomElementsOfDelimitedComments(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /**
                                   * <remarks>R</remarks>
                                   * <custom>X</custom>
                                   *
                                   * {|RH8309:<summary>S</summary>|}
                                   */
                                  int A;

                                  /** <remarks>R</remarks> <custom>X</custom> {|RH8309:<summary>S</summary>|} */
                                  int B;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /**
                                        * <summary>S</summary>
                                        *
                                        * <remarks>R</remarks>
                                        * <custom>X</custom>
                                        */
                                       int A;

                                       /** <summary>S</summary> <remarks>R</remarks> <custom>X</custom> */
                                       int B;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a custom element written last moves with the last parameter and does not stay last
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifyFixMovesTheLastCustomElementWithTheElementBeforeIt(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>S</summary>
                                  /// <returns>R</returns>
                                  /// {|RH8309:<param name="a">A</param>|}
                                  /// <param name="b">B</param>
                                  /// <threadsafety static="true"/>
                                  int Subtract(int a, int b) => a - b;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <param name="a">A</param>
                                       /// <param name="b">B</param>
                                       /// <threadsafety static="true"/>
                                       /// <returns>R</returns>
                                       int Subtract(int a, int b) => a - b;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that custom elements with the same text each move with the element before them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifyFixMovesIdenticalCustomElementsWithTheirOwnElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// <custom>X</custom>
                                  /// <custom>X</custom>
                                  /// {|RH8309:<param name="a">A</param>|}
                                  /// <custom>X</custom>
                                  /// <summary>S</summary>
                                  int Negate(int a) => -a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <param name="a">A</param>
                                       /// <custom>X</custom>
                                       /// <remarks>R</remarks>
                                       /// <custom>X</custom>
                                       /// <custom>X</custom>
                                       int Negate(int a) => -a;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a custom element that spans several lines moves with all of its lines, as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifyFixMovesACustomElementOverSeveralLinesAsWritten(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>
                                  /// R
                                  /// </returns>
                                  /// <custom>
                                  ///   X
                                  /// </custom>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int A() => 0;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <returns>
                                       /// R
                                       /// </returns>
                                       /// <custom>
                                       ///   X
                                       /// </custom>
                                       int A() => 0;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the custom elements that open the comment stay there while a further one moves with the element before
    /// it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifyFixKeepsOnlyTheLeadingCustomElementsInPlace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <first/>
                                  /// <second/>
                                  /// <remarks>R</remarks>
                                  /// <custom>X</custom>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <first/>
                                       /// <second/>
                                       /// <summary>S</summary>
                                       /// <remarks>R</remarks>
                                       /// <custom>X</custom>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line or a character reference for a space between an element and its custom element moves with
    /// the two, while the blank line behind the custom element stays between the blocks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    public async Task VerifyFixMovesOnlyTheWhiteSpaceInsideABlock(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  ///
                                  /// <custom>X</custom>
                                  ///
                                  /// {|RH8309:<summary>S</summary>|}
                                  int A;

                                  /// <remarks>R</remarks>
                                  /// &#32;
                                  /// <custom>X</custom>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int B;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       ///
                                       /// <remarks>R</remarks>
                                       ///
                                       /// <custom>X</custom>
                                       int A;

                                       /// <summary>S</summary>
                                       /// <remarks>R</remarks>
                                       /// &#32;
                                       /// <custom>X</custom>
                                       int B;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: an element out of order with one of an earlier comment is reported, and elements
    /// with another tag name are not in the order
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-001")]
    [Requirement("SHARED-DOC-023")]
    public async Task VerifySpecificationExampleElementOutOfOrderWithEarlierCommentIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8309:<summary>
                                  /// Runs
                                  /// </summary>|}
                                  void Run()
                                  {
                                  }

                                  /// <Remarks>Remarks</Remarks>
                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  int A;

                                  /// <x:remarks xmlns:x="urn:x">Remarks</x:remarks>
                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  int B;
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: of several documentation comments on one declaration, only the first element out of
    /// order is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-003")]
    public async Task VerifySpecificationExampleOneElementOfSeveralCommentsIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<summary>
                                  /// Adds
                                  /// </summary>|}

                                  /// <param name="a">First</param>
                                  int Add(int a) => a;

                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<summary>
                                  /// Gets
                                  /// </summary>|}

                                  /// <returns>Value</returns>
                                  /// <param name="a">First</param>
                                  int Get(int a) => a;
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that the order counts on over three comments, that a comment in front of an ordinary comment does not take
    /// part, and that each part of a declaration is judged on its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-001")]
    [Requirement("RH8309-003")]
    [Requirement("RH8309-008")]
    public async Task VerifyOrderAcrossThreeCommentsIgnoredCommentsAndParts(string endOfLine)
    {
        const string source = """
                              partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8309:<returns>Value</returns>|}
                                  int Run() => 0;

                                  /// <summary>
                                  /// Stops
                                  /// </summary>

                                  /// <returns>Value</returns>

                                  /// <remarks>Remarks</remarks>
                                  int Stop() => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  int _count;

                                  /** <remarks>Remarks</remarks> */
                                  /// {|RH8309:<summary>
                                  /// Size
                                  /// </summary>|}
                                  int _size;

                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8309:<summary>
                                  /// Opens
                                  /// </summary>|}
                                  partial void Open();

                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8309:<summary>
                                  /// Opens
                                  /// </summary>|}
                                  partial void Open()
                                  {
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for an element of a later comment that is out of order only with an element of an
    /// earlier one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-007")]
    public async Task VerifyNoCodeFixForElementOutOfOrderWithEarlierComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8309:<summary>Runs</summary>|}
                                  void Run() { }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an element in another letter case is not reported, and that the fix moves it with the element in front of
    /// it like a custom element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-009")]
    [Requirement("SHARED-DOC-023")]
    public async Task VerifyFixMovesElementInAnotherLetterCaseLikeACustomElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>R</remarks>
                                  /// <Param name="a">A</Param>
                                  /// {|RH8309:<summary>
                                  /// Runs
                                  /// </summary>|}
                                  void Run(int a) { }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       /// <remarks>R</remarks>
                                       /// <Param name="a">A</Param>
                                       void Run(int a) { }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Adds a number.
                                  /// </summary>
                                  /// <returns>The sum.</returns>
                                  /// {|#0:<param name="a">First value.</param>|}
                                  public int Add(int a)
                                  {
                                      return a;
                                  }

                                  /// <summary>
                                  /// Subtracts a number.
                                  /// </summary>
                                  /// <returns>The difference.</returns>
                                  /// {|#1:<param name="b">Second value.</param>|}
                                  public int Subtract(int b)
                                  {
                                      return -b;
                                  }

                                  /** <returns>The negated sum.</returns> <custom>Note.</custom>
                                   * {|#2:<param name="a">First value.</param>|}
                                   * <param name="b">Second value.</param> */
                                  public int Negate(int a, int b)
                                  {
                                      return -a - b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Adds a number.
                                       /// </summary>
                                       /// <param name="a">First value.</param>
                                       /// <returns>The sum.</returns>
                                       public int Add(int a)
                                       {
                                           return a;
                                       }

                                       /// <summary>
                                       /// Subtracts a number.
                                       /// </summary>
                                       /// <param name="b">Second value.</param>
                                       /// <returns>The difference.</returns>
                                       public int Subtract(int b)
                                       {
                                           return -b;
                                       }

                                       /** <param name="a">First value.</param>
                                        * <param name="b">Second value.</param>
                                        * <returns>The negated sum.</returns> <custom>Note.</custom> */
                                       public int Negate(int a, int b)
                                       {
                                           return -a - b;
                                       }
                                   }
                                   """;

        // The members are directly adjacent and each reorders around the one blank line separating them, which is where a
        // rewrite of one declaration could reach into the other's leading trivia. The last one brings the other comment
        // form and a custom element, which moves with the element before it
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}