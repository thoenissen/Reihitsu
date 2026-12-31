using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Naming;

/// <summary>
/// Test methods for <see cref="RH4005InterfaceNameCasingAnalyzer"/> and <see cref="RH4005InterfaceNameCasingCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH4005InterfaceNameCasingAnalyzerTests : BatchCodeFixTestsBase<RH4005InterfaceNameCasingAnalyzer, RH4005InterfaceNameCasingCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnostics()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;
                                using System.Text;
                                using System.Threading.Tasks;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    /// <summary>
                                    /// Test interface
                                    /// </summary>
                                    public interface {|#0:iTestInterface|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Linq;
                                 using System.Text;
                                 using System.Threading.Tasks;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     /// <summary>
                                     /// Test interface
                                     /// </summary>
                                     public interface ITestInterface
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a correctly cased interface name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    public async Task VerifyNoDiagnosticsForCorrectInterfaceName()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface IDocumentReader
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying diagnostics for an interface whose name has a lowercase 'i' prefix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForLowercaseIPrefixInterface()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:iDocumentReader|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IDocumentReader
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for an interface whose name is PascalCase but missing the required 'I' prefix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForMissingIPrefixInterface()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:DocumentReader|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IDocumentReader
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a generic interface whose name is PascalCase but missing the required 'I' prefix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForGenericInterfaceMissingIPrefix()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:Repository|}<T>
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IRepository<T>
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a PascalCase generic interface
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    public async Task VerifyNoDiagnosticsForGenericInterface()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface IRepository<T>
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying diagnostics for a generic interface with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForGenericInterfaceWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:iRepository|}<T>
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IRepository<T>
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a lowercase word that merely starts with the letter 'i' (no real 'I' prefix)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForLowercaseWordStartingWithI()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:index|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IIndex
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for another lowercase word that merely starts with the letter 'i' (no real 'I' prefix)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForLowercaseWordStartingWithIWithMultipleLetters()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:important|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IImportant
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a PascalCase word that starts with 'I' followed by a lowercase letter (no real 'I' prefix)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForPascalCaseWordStartingWithI()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:Index|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IIndex
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for the PascalCase word 'Item' that starts with 'I' followed by a lowercase letter (no real 'I' prefix)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    [Requirement("RH4005-002")]
    public async Task VerifyDiagnosticsForPascalCaseWordItem()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:Item|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IItem
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an I followed by an uppercase letter and a PascalCase name is accepted, and that a lowercase prefix, a missing prefix, a word starting with I, a separator, and a bare I are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-001")]
    public async Task InterfaceNamesAreAcceptedOnlyAsIFollowedByPascalCase()
    {
        const string testCode = """
                                public interface IDocumentReader
                                {
                                }

                                public interface IHTTPClient
                                {
                                }

                                public interface IRepository<T>
                                {
                                }

                                public interface {|RH4005:iDocumentWriter|}
                                {
                                }

                                public interface {|RH4005:DocumentStore|}
                                {
                                }

                                public interface {|RH4005:Index|}
                                {
                                }

                                public interface {|RH4005:IOrder_Line|}
                                {
                                }

                                public interface {|RH4005:I|}
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix corrects the case of an existing prefix, adds a missing prefix in front of the whole name, keeps a rest that is already PascalCase, and converts any other rest
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    public async Task FixKeepsExistingPrefixAddsMissingPrefixAndKeepsPascalCaseRest()
    {
        const string testCode = """
                                public interface {|RH4005:iDocumentReader|}
                                {
                                }

                                public interface {|RH4005:Repository|}<T>
                                {
                                }

                                public interface {|RH4005:index|}
                                {
                                }

                                public interface {|RH4005:Item|}
                                {
                                }

                                public interface {|RH4005:IOrder_Line|}
                                {
                                }

                                public interface {|RH4005:URL|}
                                {
                                }

                                public interface {|RH4005:Document_STORE|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface IDocumentReader
                                 {
                                 }

                                 public interface IRepository<T>
                                 {
                                 }

                                 public interface IIndex
                                 {
                                 }

                                 public interface IItem
                                 {
                                 }

                                 public interface IOrderLine
                                 {
                                 }

                                 public interface IURL
                                 {
                                 }

                                 public interface IDocumentStore
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an interface declared directly in a namespace is renamed when its new name is the name of one of its methods, because an interface may have a member of its own name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixRenamesANamespaceInterfaceToTheNameOfOneOfItsMethods()
    {
        const string testCode = """
                                namespace N
                                {
                                    interface {|RH4005:iOrder|}
                                    {
                                        void IOrder();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     interface IOrder
                                     {
                                         void IOrder();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of derived names that this rule still reports: every interface is still reported, and no fix
    /// is offered for any of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    [Requirement("SHARED-CASING-008")]
    public async Task NoFixIsOfferedForAnyInterfaceWhoseDerivedNameTheRuleStillReports()
    {
        const string testCode = """
                                public interface {|RH4005:_|}
                                {
                                }

                                public interface {|RH4005:__|}
                                {
                                }

                                public interface {|RH4005:_2x|}
                                {
                                }

                                public interface {|RH4005:注文|}
                                {
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies, one name at a time, that an interface without a usable derived name is still reported but not fixed:
    /// the name has no letter or digit, or nothing is left behind an existing prefix
    /// </summary>
    /// <param name="oldName">The reported interface name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    [Requirement("SHARED-CASING-008")]
    [DataRow("_")]
    [DataRow("__")]
    [DataRow("___")]
    [DataRow("I")]
    [DataRow("i")]
    [DataRow("I_")]
    [DataRow("i_")]
    public async Task NoFixIsOfferedWhenNothingIsLeftForTheName(string oldName)
    {
        await VerifyNoFixIsOfferedForInterfaceName(oldName);
    }

    /// <summary>
    /// Verifies, one name at a time, that an interface without a usable derived name is still reported but not fixed: a
    /// digit, a letter without case, or a letter without a one-character uppercase mapping would follow the <c>I</c>
    /// </summary>
    /// <param name="oldName">The reported interface name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    [Requirement("SHARED-CASING-008")]
    [DataRow("_2x")]
    [DataRow("注文")]
    [DataRow("ßx")]
    [DataRow("i2Factory")]
    [DataRow("i18nService")]
    public async Task NoFixIsOfferedWhenThePrefixWouldStandInFrontOfNoUppercaseLetter(string oldName)
    {
        await VerifyNoFixIsOfferedForInterfaceName(oldName);
    }

    /// <summary>
    /// Verifies that Fix All leaves the interfaces without a usable derived name, and renames the other interface of the
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    [Requirement("SHARED-CASING-008")]
    public async Task FixAllSkipsTheInterfacesWithoutAUsableDerivedName()
    {
        const string testCode = """
                                public interface {|RH4005:_|}
                                {
                                }

                                public interface {|RH4005:_2x|}
                                {
                                }

                                public interface {|RH4005:iDocumentWriter|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface {|RH4005:_|}
                                 {
                                 }

                                 public interface {|RH4005:_2x|}
                                 {
                                 }

                                 public interface IDocumentWriter
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static test =>
                            {
                                // The diagnostics that keep no fix are marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies that an interface whose name has a letter after the underscore is renamed to the name with the
    /// <c>I</c> prefix, the other side of the letterless names that are not fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    [Requirement("SHARED-CASING-008")]
    public async Task FixIsOfferedWhenAnUnderscoreIsFollowedByALetter()
    {
        const string testCode = """
                                public interface {|RH4005:_reader|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface IReader
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an existing prefix followed by <c>_</c> is kept once, and the underscores directly behind it are dropped
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4005-002")]
    public async Task FixDropsTheUnderscoresBehindAnExistingPrefix()
    {
        const string testCode = """
                                public interface {|RH4005:i_document|}
                                {
                                }

                                public interface {|RH4005:I_reader|}
                                {
                                }

                                public interface {|RH4005:I_O_Stream|}
                                {
                                }

                                public interface {|RH4005:i__writer|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface IDocument
                                 {
                                 }

                                 public interface IReader
                                 {
                                 }

                                 public interface IOStream
                                 {
                                 }

                                 public interface IWriter
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that an interface is reported but not fixed
    /// </summary>
    /// <param name="oldName">The reported interface name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixIsOfferedForInterfaceName(string oldName)
    {
        var testCode = $$"""
                         public interface {|RH4005:{{oldName}}|}
                         {
                         }
                         """;

        await Verify(testCode, testCode);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface {|#0:orderService|}
                                    {
                                        void Execute();
                                    }

                                    public interface {|#1:iPaymentGateway|} : orderService
                                    {
                                        int Amount { get; }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IOrderService
                                     {
                                         void Execute();
                                     }

                                     public interface IPaymentGateway : IOrderService
                                     {
                                         int Amount { get; }
                                     }
                                 }
                                 """;

        // The second interface inherits the first, so the base list reference is renamed together with both
        // declarations. The two names take the different arms of the prefix transform: "orderService" gains
        // the "I" prefix, "iPaymentGateway" only has its existing prefix corrected
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH4005InterfaceNameCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}