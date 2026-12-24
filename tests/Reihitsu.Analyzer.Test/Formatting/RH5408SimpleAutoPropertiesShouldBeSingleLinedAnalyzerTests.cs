using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer"/>
/// </summary>
[TestClass]
public class RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzerTests : BatchCodeFixTestsBase<RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer, RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that a multi-line get-only auto-property is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultiLineGetOnlyAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line get/set auto-property is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultiLineGetSetAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that multiple multi-line auto-properties are detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    public async Task VerifyMultipleMultiLineAutoPropertiesAreDetected()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int A { get; set; }

                                    {|#0:public int B
                                    {
                                        get;
                                        set;
                                    }|}

                                    {|#1:public string C
                                    {
                                        get;
                                    }|}
                                }
                                """;

        await Verify(testData, Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that single-line auto-properties are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    public async Task VerifySingleLineAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; }
                                    public int ReadOnly { get; }
                                    public int InitOnly { get; init; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a multi-line auto-property with property attributes is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    [Requirement("RH5408-005")]
    public async Task VerifyPropertyAttributedAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                sealed class TestAttribute : System.Attribute
                                {
                                }

                                internal class RH5408
                                {
                                    [Test]
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 sealed class TestAttribute : System.Attribute
                                 {
                                 }

                                 internal class RH5408
                                 {
                                     [Test]
                                     public int Value { get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line auto-property with accessor attributes is not flagged, because an accessor
    /// carrying its own attribute list is no longer considered simple — its layout belongs to RH5530/RH5531
    /// instead, and RH5408 must not force it onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    public async Task VerifyAccessorAttributedAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                sealed class TestAttribute : System.Attribute
                                {
                                }

                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        [Test]
                                        get;
                                        [Test]
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a multi-line auto-property combining a property-level attribute with accessor-level
    /// attributes is not flagged. This is the issue's exact reported shape: the shipped code fix could not
    /// converge on it because the analyzer kept reporting the same location after every fix application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    public async Task VerifyPropertyAndAccessorAttributedAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                sealed class TestAttribute : System.Attribute
                                {
                                }

                                internal class RH5408
                                {
                                    [Test]
                                    public int Value
                                    {
                                        [Test]
                                        get;
                                        [Test]
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a multi-line auto-property is not flagged when only one of its two accessors carries an
    /// attribute list, so the exemption applies per accessor list rather than requiring every accessor to carry
    /// one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    public async Task VerifySingleAttributedAccessorAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                sealed class TestAttribute : System.Attribute
                                {
                                }

                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        [Test]
                                        get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that no code fix action is registered for an auto-property carrying an accessor-level
    /// attribute, so a diagnostic from an earlier analyzer version or a stale IDE session is never offered a
    /// fix that would force the accessor-attributed shape onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyAccessorAttributedAutoPropertyIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   sealed class TestAttribute : System.Attribute
                                   {
                                   }

                                   internal class RH5408
                                   {
                                       public int Value
                                       {
                                           [Test]
                                           get;
                                           [Test]
                                           set;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that an auto-property whose type wraps inside its type argument list is reported, and that the fix joins the type and the
    /// accessor list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyAutoPropertyWithAWrappedTypeArgumentListIsDetectedAndFixed()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                internal class RH5408
                                {
                                    {|RH5408:public Dictionary<string,
                                                      string> Value
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 internal class RH5408
                                 {
                                     public Dictionary<string, string> Value { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifying that expression-bodied properties are not flagged (covered by RH5401)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyExpressionBodiedPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value => 42;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that properties with accessor bodies are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    public async Task VerifyPropertyWithAccessorBodyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    private int _value;

                                    public int Value
                                    {
                                        get
                                        {
                                            return _value;
                                        }
                                        set
                                        {
                                            _value = value;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a multi-line get/init auto-property is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultiLineGetInitAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        init;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; init; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an auto-property is reported although the value of its initializer spans several lines, and that the fix keeps the
    /// line break inside the value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-005")]
    public async Task VerifyAutoPropertyWithMultiLineInitializerIsDetectedAndFixed()
    {
        const string testCode = """
                                internal class RH5408
                                {
                                    {|RH5408:public string Value
                                    {
                                        get;
                                        set;
                                    } =
                                        string.Concat("a",
                                                      "b");|}
                                }
                                """;
        const string fixedCode = """
                                 internal class RH5408
                                 {
                                     public string Value { get; set; } = string.Concat("a",
                                                                                       "b");
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifying that an auto-property carrying a comment inside its accessor list is not flagged, because the
    /// formatter bails out on accessor-list comments and never collapses the property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentedAccessorListAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        // Comment
                                        get;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property carrying a comment between its accessors is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentBetweenAccessorsAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        // Comment
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property carrying a comment in the gap between the signature and the accessor list
    /// is not flagged, because the formatter refuses to join the accessor brace across that comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentInSignatureGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value // note
                                    {
                                        get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property carrying a preprocessor directive in the gap between the signature and the
    /// accessor list is not flagged, because the formatter refuses to join the accessor brace across that directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyDirectiveInSignatureGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                #if FEATURE
                                #endif
                                    {
                                        get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that no code fix action is registered for an auto-property carrying a comment in the gap between
    /// the signature and the accessor list, so the code fix does not offer a no-op action
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCommentInSignatureGapAutoPropertyIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class RH5408
                                   {
                                       public int Value // note
                                       {
                                           get;
                                           set;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that an accessor list carrying a documentation comment is not flagged, because collapsing it
    /// would delete the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyNoDiagnosticForDocumentedAccessorList()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        /// <summary>
                                        /// Getter
                                        /// </summary>
                                        get;
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no code fix is offered for an accessor list carrying a documentation comment, so the fix
    /// cannot delete it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDocumentedAccessorListIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class RH5408
                                   {
                                       public int Value
                                       {
                                           /// <summary>
                                           /// Getter
                                           /// </summary>
                                           get;
                                           set;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a multi-line get/set auto-property followed by a trailing comment is detected and fixed,
    /// because the comment sits outside the accessor list and is never crossed by the collapse
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifyAutoPropertyWithTrailingCommentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    }|} // explanation
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } // explanation
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line get-only auto-property followed by a trailing comment is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifyGetOnlyAutoPropertyWithTrailingCommentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                    }|} // explanation
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; } // explanation
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line auto-property followed by a trailing block comment is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifyAutoPropertyWithTrailingBlockCommentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    }|} /* explanation */
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } /* explanation */
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that two multi-line auto-properties with trailing comments in one document are both detected and
    /// fixed together, so a Fix All pass converges
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultipleAutoPropertiesWithTrailingCommentsAreDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int First
                                    {
                                        get;
                                        set;
                                    }|} // first

                                    {|#1:public int Second
                                    {
                                        get;
                                    }|} /* second */
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int First { get; set; } // first

                                     public int Second { get; } /* second */
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that an auto-property carrying a comment between its accessor list and its initializer is not
    /// flagged, because the formatter refuses to join the initializer across that comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentInInitializerGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; } // note
                                    = 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property carrying a multi-line block comment between its accessor list and its
    /// initializer is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyBlockCommentInInitializerGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; } /* note
                                       more */ = 2;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property carrying a directive between its accessor list and its initializer is not
    /// flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyDirectiveInInitializerGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; }
                                #if FEATURE
                                #endif
                                    = 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property whose initializer sits on its own line without intervening trivia is still
    /// flagged, because the formatter joins the initializer in that case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyOwnLineInitializerAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value { get; set; }
                                    = 1;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that no code fix action is registered for an auto-property carrying a comment between its accessor
    /// list and its initializer, so the code fix does not offer a no-op action
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCommentInInitializerGapAutoPropertyIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class RH5408
                                   {
                                       public int Value { get; set; } // note
                                       = 1;
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that an auto-property whose initializer gap sits on one line is still detected and fixed, because
    /// the formatter never has to join that gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifySameLineInitializerGapAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    } /* note */ = 1;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } /* note */ = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line auto-property with an accessor modifier and a trailing comment is detected and
    /// fixed, and that the fix collapses the modifier together with its keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    public async Task VerifyAccessorModifierAutoPropertyWithTrailingCommentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        private set;
                                    }|} // explanation
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; private set; } // explanation
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an auto-property whose terminating semicolon sits on its own line is detected and fixed,
    /// because the formatter joins that gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyOwnLineDeclarationSemicolonAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value { get; set; } = 1
                                        ;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a get/init auto-property whose terminating semicolon sits on its own line is detected and
    /// fixed, so the accessor kind does not change the outcome
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyOwnLineDeclarationSemicolonInitAutoPropertyIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value { get; init; } = 1
                                        ;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; init; } = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an auto-property combining a multi-line accessor list with an own-line terminating semicolon
    /// is detected and fixed in a single pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultiLineAccessorListWithOwnLineDeclarationSemicolonIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    } = 1
                                        ;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an auto-property whose initializer and terminating semicolon both sit on their own lines is
    /// detected and fixed in a single pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyOwnLineInitializerAndDeclarationSemicolonIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value { get; set; }
                                        = 1
                                        ;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; set; } = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that several auto-properties with own-line terminating semicolons in one document are all detected
    /// and fixed together
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultipleOwnLineDeclarationSemicolonAutoPropertiesAreDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int First { get; set; } = 1
                                        ;|}

                                    {|#1:public int Second { get; set; } = 2
                                        ;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int First { get; set; } = 1;

                                     public int Second { get; set; } = 2;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a comment in the gap between the initializer value and the terminating semicolon exempts the
    /// auto-property, because the formatter refuses to join across that comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentInDeclarationSemicolonGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; } = 1
                                        // note
                                        ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a preprocessor directive in the gap between the initializer value and the terminating
    /// semicolon exempts the auto-property, because the formatter refuses to join across that directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyDirectiveInDeclarationSemicolonGapAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; } = 1
                                #if FEATURE
                                #endif
                                        ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a region directive around the terminating semicolon exempts the auto-property, because the
    /// formatter refuses to join across that directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyRegionAroundDeclarationSemicolonAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; } = 1
                                #region Terminator
                                        ;
                                #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a comment trailing the initializer value on its own line keeps exempting the auto-property
    /// through the initializer guard, so the semicolon-gap guard does not claim a shape it does not own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyTrailingCommentBeforeDeclarationSemicolonAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value { get; set; } = 1 // note
                                        ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that no code fix is offered for an auto-property whose terminating semicolon is separated by a
    /// comment, because the formatter cannot collapse that shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCommentInDeclarationSemicolonGapAutoPropertyIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class RH5408
                                   {
                                       public int Value { get; set; } = 1
                                           // note
                                           ;
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment between the initializer value and a semicolon on the same line does not exempt the property, and
    /// that no fix is offered, because the formatter refuses a comment in front of the <c>;</c> of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyCommentBetweenInitializerValueAndSemicolonIsReportedWithoutAFix()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|RH5408:public int Value
                                    {
                                        get;
                                        set;
                                    } = 1 /* note */;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying that a documented property carrying a trailing initializer comment is reported, and that no fix is offered,
    /// because the formatter refuses a comment in front of the <c>;</c> of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-005")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyDocumentedPropertyWithTrailingInitializerCommentIsReportedWithoutAFix()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    /// <summary>The value.</summary>
                                    {|RH5408:public int Value
                                    {
                                        get;
                                        set;
                                    } = 1 /* note */;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying the spec example: the one-line documentation comment of a property without a trailing initializer comment
    /// stays on one line when the property is collapsed, where formatting the document would spread it over three lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyDocumentedPropertyWithoutTrailingInitializerCommentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    /// <summary>The value.</summary>
                                    {|#0:public int Value
                                    {
                                        get;
                                        set;
                                    } = 1;|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     /// <summary>The value.</summary>
                                     public int Value { get; set; } = 1;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an init accessor with a trailing initializer comment is reported, and that no fix is offered, because the
    /// formatter refuses a comment in front of the <c>;</c> of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyInitPropertyWithTrailingInitializerCommentIsReportedWithoutAFix()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|RH5408:public int Value
                                    {
                                        get;
                                        init;
                                    } = 1 /* note */;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying that a property with an accessor modifier and a trailing initializer comment is reported, and that no fix is
    /// offered, because the formatter refuses a comment in front of the <c>;</c> of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyAccessorModifierWithTrailingInitializerCommentIsReportedWithoutAFix()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|RH5408:public int Value
                                    {
                                        get;
                                        private set;
                                    } = 1 /* note */;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying that a single-line generic initializer value with a comment in front of the semicolon is reported, and that
    /// no fix is offered, because the formatter refuses a comment in front of the <c>;</c> of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    [Requirement("RH5408-005")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyGenericInitializerWithACommentInFrontOfTheSemicolonIsReportedWithoutAFix()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class RH5408
                                {
                                    {|RH5408:public Dictionary<int, string> Value
                                    {
                                        get;
                                        set;
                                    } = new Dictionary<int, string>() /* note */;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying that a comment before the initializer equals token still exempts the property. The gap guard between
    /// the accessor list and the initializer is the only owner of that region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentBeforeInitializerEqualsIsNotReported()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        set;
                                    }
                                        /* note */ = 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a directive before the initializer equals token still exempts the property. The gap guard
    /// between the accessor list and the initializer is the only owner of that region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyDirectiveBeforeInitializerEqualsIsNotReported()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        set;
                                    }
                                #if FEATURE
                                #endif
                                        = 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a line comment between the initializer value and the semicolon still exempts the property. Such
    /// a comment runs to the end of the line, so the gap spans lines and its own guard owns it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyLineCommentBetweenInitializerValueAndSemicolonIsNotReported()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        set;
                                    } = 1 // note
                                        ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a block comment between the initializer value and a semicolon on a later line still exempts the
    /// property. This is the negative side of the same boundary and the same trivia kind as the reported shape, so it
    /// pins the line-span condition rather than the comment kind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyBlockCommentBeforeSemicolonOnItsOwnLineIsNotReported()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        set;
                                    } = 1 /* note */
                                        ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a comment between the equals token and the initializer value still exempts the property. The
    /// collapse would be safe there, but the interior guard is the only owner of that gap, so the shape is left to
    /// manual correction
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentBetweenEqualsAndInitializerValueIsNotReported()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        set;
                                    } = /* note */ 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment in front of the semicolon behind a value on several lines leaves the property reported without a code fix,
    /// as behind a value on one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-005")]
    public async Task VerifyMultiLineInitializerValueWithTrailingCommentIsReportedWithoutAFix()
    {
        const string source = """
                              internal class RH5408
                              {
                                  {|RH5408:public int Value
                                  {
                                      get;
                                      set;
                                  } = 1
                                      + 2 /* note */;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a simple auto-property whose declaration spans several lines is reported, whether its accessor
    /// list, its initializer, or its semicolon is wrapped, while one on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("RH5408-004")]
    public async Task VerifySimpleAutoPropertyOnSeveralLinesIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5408:int A
                                    {
                                        get;
                                        set;
                                    }|}

                                    {|RH5408:public int B { get;
                                        private set; } = 5;|}

                                    {|RH5408:int D { get; init; }
                                        = 5;|}

                                    {|RH5408:int E { get; set; } = 5
                                        ;|}

                                    int F { get; set; } = 5;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a property with an attributed accessor, or whose only line break is inside its initializer's value, is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    public async Task VerifyPropertyThatIsNotSimpleOrWrapsOnlyInsideItsValueIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int A
                                    {
                                        [Obsolete] get;
                                    }

                                    int B { get; set; } = N(1,
                                                            2);

                                    static int N(int a, int b) => a;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a comment inside the accessor list, between the name and the accessor list, in a wrapped gap in front of the equals
    /// sign, or in front of the value keeps the property from being reported, and that one inside the value adds no line break that counts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentThatBlocksTheJoinKeepsPropertyFromBeingReported()
    {
        const string testCode = """
                                class C
                                {
                                    int A
                                    {
                                        get; // note
                                    }

                                    int B // note
                                    {
                                        get;
                                    }

                                    int D { get; set; } // note
                                        = 5;

                                    int E
                                    {
                                        get;
                                        set;
                                    } = // note
                                        1;

                                    int F { get; set; } = N(/* note */ 1,
                                                            2);

                                    static int N(int a, int b) => a;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a comment behind the declaration and a comment or a directive inside the value of the initializer do not keep the
    /// property from being reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyCommentBehindDeclarationOrInsideTheValueDoesNotKeepPropertyFromBeingReported()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5408:int A
                                    {
                                        get;
                                    }|} // note

                                    {|RH5408:int B
                                    {
                                        get;
                                        set;
                                    } = N(/* note */ 1, 2);|}

                                    {|RH5408:int D
                                    {
                                        get;
                                        set;
                                    } = N(1,
                                #if DEBUG
                                          2);
                                #else
                                          3);|}
                                #endif

                                    static int N(int a, int b) => a;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the diagnostic starts at the first modifier and leaves the attribute lists of the property out
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-004")]
    public async Task VerifyDiagnosticExcludesPropertyAttributeLists()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    {|RH5408:public int A
                                    {
                                        get;
                                    }|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix puts the signature, the accessor list, the initializer, and the semicolon on one line,
    /// while a property-level attribute list stays on its own line above the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-005")]
    public async Task VerifyFixPutsDeclarationOnOneLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    {|RH5408:public int A
                                    {
                                        get;
                                    }|}

                                    {|RH5408:public int B { get;
                                        private set; } = 5;|}

                                    {|RH5408:int E { get; set; } = 5
                                        ;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                     public int A { get; }

                                     public int B { get; private set; } = 5;

                                     int E { get; set; } = 5;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix puts the signature, the accessor list, the initializer, and the semicolon on one line,
    /// while a property-level attribute list stays on its own line above the declaration, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-005")]
    public async Task VerifyFixPutsDeclarationOnOneLineWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    {|RH5408:public int A
                                    {
                                        get;
                                    }|}

                                    {|RH5408:public int B { get;
                                        private set; } = 5;|}

                                    {|RH5408:int E { get; set; } = 5
                                        ;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                     public int A { get; }

                                     public int B { get; private set; } = 5;

                                     int E { get; set; } = 5;
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>protected</c> and <c>internal</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsProtectedInternalAccessorModifiersOnTwoLinesApart()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        protected
                                        internal set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; protected internal set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>protected</c> and <c>internal</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsProtectedInternalAccessorModifiersOnTwoLinesApartWithCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        protected
                                        internal set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; protected internal set; }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>internal</c> and <c>protected</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsInternalProtectedAccessorModifiersOnTwoLinesApart()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        internal
                                        protected set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; internal protected set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>internal</c> and <c>protected</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsInternalProtectedAccessorModifiersOnTwoLinesApartWithCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        internal
                                        protected set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; internal protected set; }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>private</c> and <c>protected</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsPrivateProtectedAccessorModifiersOnTwoLinesApart()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        private
                                        protected set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; private protected set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>private</c> and <c>protected</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsPrivateProtectedAccessorModifiersOnTwoLinesApartWithCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        private
                                        protected set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; private protected set; }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>protected</c> and <c>private</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsProtectedPrivateAccessorModifiersOnTwoLinesApart()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        protected
                                        private set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; protected private set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps the accessor modifiers <c>protected</c> and <c>private</c> on two lines apart when it collapses the
    /// accessor list, so the fixed code compiles, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsProtectedPrivateAccessorModifiersOnTwoLinesApartWithCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int Value
                                    {
                                        get;
                                        protected
                                        private set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int Value { get; protected private set; }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix keeps split accessor modifiers apart in every property it collapses when several are reported in one
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public async Task VerifyFixKeepsSplitAccessorModifiersApartInSeveralProperties()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    {|#0:public int A
                                    {
                                        get;
                                        protected
                                        internal set;
                                    }|}

                                    {|#1:public int B
                                    {
                                        private
                                        protected get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 internal class RH5408
                                 {
                                     public int A { get; protected internal set; }

                                     public int B { private protected get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 2));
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
                              internal class RH5408
                              {
                                  public int A
                                  {
                                      get;
                                      set;
                                  }
                                  public int B
                                  {
                                      get;
                                      set;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a property the fix puts on one line, which shares its line with a member in front of it, starts on
    /// the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAPropertyThatSharesItsLineWithAMemberInFrontALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _b; {|RH5408:public int A
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _b;
                                     public int A { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a property on several lines whose accessors have expression bodies is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    public async Task VerifyPropertyWithExpressionBodiedAccessorsIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    private int _value;

                                    public int Value
                                    {
                                        get => _value;
                                        set => _value = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property on several lines whose first accessor has no body and whose second accessor has an expression
    /// body is not reported, because not all of its accessors are without a body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    public async Task VerifyPropertyWhoseSecondAccessorHasAnExpressionBodyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        set => field = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property on several lines whose first accessor has a block body and whose second accessor has no body
    /// is not reported, because not all of its accessors are without a body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    public async Task VerifyPropertyWhoseFirstAccessorHasABlockBodyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get
                                        {
                                            return field;
                                        }
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a multi-line auto-property is not flagged when only its second accessor carries an attribute
    /// list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    public async Task VerifySecondAttributedAccessorAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                sealed class TestAttribute : System.Attribute
                                {
                                }

                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                        [Test]
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that no code fix action is registered for an auto-property whose second accessor alone carries an
    /// attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifySecondAttributedAccessorAutoPropertyIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   sealed class TestAttribute : System.Attribute
                                   {
                                   }

                                   internal class RH5408
                                   {
                                       public int Value
                                       {
                                           get;
                                           [Test]
                                           set;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that an auto-property whose accessor list holds a conditional directive with disabled text is not
    /// flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyConditionalDirectiveInsideAccessorListAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                        get;
                                #if NEVER_DEFINED
                                        set;
                                #endif
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an auto-property whose accessor list holds a pragma directive is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-003")]
    public async Task VerifyPragmaDirectiveInsideAccessorListAutoPropertyIsNotFlagged()
    {
        const string testData = """
                                internal class RH5408
                                {
                                    public int Value
                                    {
                                #pragma warning disable CS0618
                                        get;
                                #pragma warning restore CS0618
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that no code fix action is registered for an auto-property whose accessor list holds a directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDirectiveInsideAccessorListAutoPropertyIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class RH5408
                                   {
                                       public int Value
                                       {
                                   #pragma warning disable CS0618
                                           get;
                                   #pragma warning restore CS0618
                                           set;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<PropertyDeclarationSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that Fix All of two reported properties, the second starting on the last line of the first and a third member
    /// starting on the last line of the second, gives the result of the single fixes one after another, in one iteration, with
    /// every member on a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoPropertiesChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5408:int P
                                    {
                                        get;
                                    }|} {|RH5408:int Q
                                    {
                                        get;
                                    }|} int R { get; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; }
                                     int Q { get; }
                                     int R { get; }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the single fixes of two reported properties, the second starting on the last line of the first and a
    /// third member starting on the last line of the second, give the result of Fix All in either order: the second
    /// property's chain starts on the line of the first, which begins with a member, under LF and CRLF
    /// </summary>
    /// <param name="order">The names of the properties in the order their fixes are applied</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("PQ", "\n")]
    [DataRow("PQ", "\r\n")]
    [DataRow("QP", "\n")]
    [DataRow("QP", "\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task EveryOrderOfTheSingleFixesOfTwoPropertiesChainedAcrossLinesGivesTheResultOfFixAll(string order, string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        get;
                                    } int Q
                                    {
                                        get;
                                    } int R { get; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; }
                                     int Q { get; }
                                     int R { get; }
                                 }
                                 """;

        var actual = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(testData, endOfLine),
                                                        RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId,
                                                        order.Select(name => (Func<SyntaxNode, Location>)(root => root.DescendantNodes()
                                                                                                                      .OfType<PropertyDeclarationSyntax>()
                                                                                                                      .Single(property => property.Identifier.ValueText
                                                                                                                                          == name.ToString())
                                                                                                                      .GetLocation()))
                                                             .ToArray());

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), actual, $"The fixes applied in the order {order} must give the result of Fix All.");

        await Verify(actual);
    }

    /// <summary>
    /// Verifies that the fix of an auto-property keeps its <c>param:</c> list on a line of its own, with the property on the line
    /// behind it
    /// </summary>
    /// <param name="endOfLine">The line ending of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyParamListOfAnAutoPropertyStaysOnItsOwnLineAfterTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    [param: A]
                                    {|RH5408:int P
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class A : Attribute;
                                 class B : Attribute;

                                 class C
                                 {
                                     [param: A]
                                     int P { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the property as the formatter does, places an attribute list with a comment between
    /// its brackets on a line of its own, like every other list, with the comment between the same two tokens
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5408-005")]
    public async Task VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [A /* c */] {|RH5408:int P
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute;

                                 class C
                                 {
                                     [A /* c */]
                                     int P { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class RH5408
                                {
                                    {|#0:public int A
                                    {
                                        get;
                                        set;
                                    }|}
                                    {|#1:public int B
                                    {
                                        get;
                                        set;
                                    }|}
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5408
                                 {
                                     public int A { get; set; }
                                     public int B { get; set; }
                                 }
                                 """;

        // The two properties are adjacent with no blank line between them, so the first fix's collapsed
        // replacement span directly abuts the second occurrence's leading trivia
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}