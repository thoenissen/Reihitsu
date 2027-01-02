using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer, RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a nested collection initializer with the opening brace on the next line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyOpeningBraceOnNextLineAfterAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values =
                                                        {
                                                            1,
                                                            2
                                                        }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 
                                 internal class Example
                                 {
                                     public List<int> Values { get; set; }
 
                                     private static void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      1,
                                                                      2
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a nested collection initializer with misaligned braces is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyMisalignedBracesAreDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                            1,
                                                            2
                                                                  }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 
                                 internal class Example
                                 {
                                     public List<int> Values { get; set; }
 
                                     private static void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      1,
                                                                      2
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a correctly formatted multiline nested collection initializer does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    public async Task VerifyNoDiagnosticForCorrectlyFormattedMultilineNestedCollectionInitializer()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        Values = {
                                                                     1,
                                                                     2
                                                                 }
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an object initializer without nested collection initializer does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForObjectInitializerWithoutNestedCollectionInitializer()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public string Name { get; set; }
                                    public int Count { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        Name = "test",
                                                        Count = 5
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a correctly formatted single-line nested collection initializer does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForSingleLineNestedCollectionInitializer()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        Values = { 1, 2, 3, 4, 5 }
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nested collection initializer within a property initializer does not report for the single-line form
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForPropertyInitializerWithSingleLineNestedCollectionInitializer()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    public Example Create() => new Example
                                                               {
                                                                   Values = { 1, 2 }
                                                               };
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nested collection initializer with target-typed new does not report for correct formatting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    public async Task VerifyNoDiagnosticForCorrectlyFormattedTargetTypedNestedCollectionInitializer()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        Example value = new()
                                                        {
                                                            Values = {
                                                                         1,
                                                                         2
                                                                     }
                                                        };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a multiline nested collection initializer with multiple elements on one line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyDiagnosticForMultipleElementsOnSameLineInMultilineInitializer()
    {
        const string testData = """
                                using System.Collections.Generic;
                                
                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                            1, 2,
                                                            3
                                                                  }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 
                                 internal class Example
                                 {
                                     public List<int> Values { get; set; }
 
                                     private static void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      1,
                                                                      2,
                                                                      3
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a misaligned expression inside a multi-line complex element reports and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyComplexElementInteriorMisalignmentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                                     {
                                                                         existingKey,
                                                                     existingValue
                                                                     }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Data;

                                 internal class Example
                                 {
                                     public Dictionary<Data, Data> Values { get; } = [];

                                     private static void Method(Data existingKey, Data existingValue)
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      {
                                                                          existingKey,
                                                                          existingValue
                                                                      }
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an internally aligned complex element with a shifted anchor reports and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyShiftedComplexElementAnchorIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                                         {
                                                                             existingKey,
                                                                             existingValue
                                                                         }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Data;

                                 internal class Example
                                 {
                                     public Dictionary<Data, Data> Values { get; } = [];

                                     private static void Method(Data existingKey, Data existingValue)
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      {
                                                                          existingKey,
                                                                          existingValue
                                                                      }
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a correctly aligned complex element inside a nested collection does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    public async Task VerifyNoDiagnosticForCorrectlyFormattedComplexElement()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        Values = {
                                                                     {
                                                                         existingKey,
                                                                         existingValue
                                                                     }
                                                                 }
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that same-line comments can prefix every token validated inside a complex element when the expressions and the
    /// closing brace are measured from the opening brace behind its leading comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    public async Task VerifyNoDiagnosticForCommentPrefixedComplexElementTokens()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        Values = {
                                                                     /* Keep element. */ {
                                                                                             /* Keep key. */ existingKey,

                                                                                             /* Keep value. */ existingValue
                                                                                         /* Keep close. */ }
                                                                 }
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment-prefixed complex element whose expressions and closing brace are measured from the comment instead
    /// of the brace behind it reports on the whole assignment and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyCommentPrefixedComplexElementMeasuredFromTheCommentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                                     /* Keep element. */ {
                                                                         /* Keep key. */ existingKey,

                                                                         /* Keep value. */ existingValue
                                                                     /* Keep close. */ }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Data;

                                 internal class Example
                                 {
                                     public Dictionary<Data, Data> Values { get; } = [];

                                     private static void Method(Data existingKey, Data existingValue)
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      /* Keep element. */ {
                                                                                              /* Keep key. */ existingKey,

                                                                                              /* Keep value. */ existingValue
                                                                                          /* Keep close. */ }
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: a complex element whose expressions and closing brace follow its opening brace behind the
    /// comment that leads the brace's line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    public async Task VerifyNoDiagnosticForComplexElementAlignedToItsBraceBehindLeadingComment()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    Dictionary<int, int> E { get; } = new Dictionary<int, int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    D = {
                                                            /* e */ {
                                                                        1,
                                                                        2
                                                                    }
                                                        }
                                                };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the spec example: a complex element whose expressions and closing brace start one level deeper than the comment
    /// that leads the brace's line, and under it, reports on the whole assignment and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyComplexElementAlignedToTheLeadingCommentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    Dictionary<int, int> E { get; } = new Dictionary<int, int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|#0:D = {
                                                            /* e */ {
                                                                1,
                                                                2
                                                            }
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     Dictionary<int, int> E { get; } = new Dictionary<int, int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     D = {
                                                             /* e */ {
                                                                         1,
                                                                         2
                                                                     }
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a complex element whose brace stands behind the last line of a multi-line comment is measured from the
    /// brace and is not reported when its expressions and closing brace follow it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    public async Task VerifyNoDiagnosticForComplexElementAlignedToItsBraceBehindTheLastLineOfAMultiLineComment()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    Dictionary<int, int> E { get; } = new Dictionary<int, int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    D = {
                                                            /* a
                                                               b */ {
                                                                        1,
                                                                        2
                                                                    }
                                                        }
                                                };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an assignment whose complex element's opening brace stands behind the closing line of a comment that spans several lines is reported, and
    /// the formatter refuses the code the fix would format,
    /// so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    public async Task VerifyComplexElementBehindTheLastLineOfAMultiLineCommentIsReportedWithoutFix()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    List<int> E { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:D = {
                                                            /* a
                                                               b */ {
                                                                1,
                                                                2
                                                            }
                                                        }|}
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"));
    }

    /// <summary>
    /// Verifies that a split assignment next to a complex element behind the closing line of a comment that spans several lines is
    /// reported and fixed: the assignment the fix formats does not hold the comment, and the complex element stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifySplitAssignmentNextToComplexElementBehindTheLastLineOfAMultiLineCommentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    List<int> E { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    D = {
                                                            /* a
                                                               b */ {
                                                                        1,
                                                                        2
                                                                    }
                                                        },
                                                    {|RH5304:E =
                                                    {
                                                        1
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     List<int> E { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     D = {
                                                             /* a
                                                                b */ {
                                                                         1,
                                                                         2
                                                                     }
                                                         },
                                                     E = {
                                                             1
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies the one-line side of the guard's scope: a split assignment next to a complex element behind a one-line comment
    /// that leads its line is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifySplitAssignmentNextToComplexElementBehindLeadingCommentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    List<int> E { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    D = {
                                                            /* e */ {
                                                                        1,
                                                                        2
                                                                    }
                                                        },
                                                    {|#0:E =
                                                    {
                                                        1
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     List<int> E { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     D = {
                                                             /* e */ {
                                                                         1,
                                                                         2
                                                                     }
                                                         },
                                                     E = {
                                                             1
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the other side of the qualifier: with the multi-line comment ending on a line above the complex element's
    /// opening brace, the fix is offered and lays out the element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyComplexElementBelowAMultiLineCommentThatEndsAboveItsBraceIsFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    List<int> E { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|#0:D = {
                                                            /* a
                                                               b */
                                                            {
                                                                1,
                                                              2
                                                            }
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     List<int> E { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     D = {
                                                             /* a
                                                                b */
                                                             {
                                                                 1,
                                                                 2
                                                             }
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies Fix All across the assignments of two object creations that stand behind the last line of a multi-line comment:
    /// both are laid out from where their creation stands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-004")]
    [Requirement("FMT-PIPE-017")]
    public async Task VerifyFixAllLaysOutAssignmentsOfTwoCreationsBehindTheLastLineOfAMultiLineComment()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = /* a
                                                   b */ new C
                                                        {
                                                            {|#0:L =
                                                            {
                                                                1
                                                            }|}
                                                        };
                                        var b = /* c
                                                   d */ new C
                                                        {
                                                            {|#1:L =
                                                            {
                                                                2
                                                            }|}
                                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = /* a
                                                    b */ new C
                                                         {
                                                             L = {
                                                                     1
                                                                 }
                                                         };
                                         var b = /* c
                                                    d */ new C
                                                         {
                                                             L = {
                                                                     2
                                                                 }
                                                         };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the spec example: an assignment of an object creation behind the last line of a multi-line comment is laid out
    /// from where that creation stands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-004")]
    [Requirement("FMT-PIPE-017")]
    public async Task VerifyAssignmentInCreationBehindTheLastLineOfAMultiLineCommentIsFixedFromWhereTheCreationStands()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = /* a
                                                   b */ new C
                                                        {
                                                            {|#0:L =
                                                            {
                                                                1
                                                            }|}
                                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = /* a
                                                    b */ new C
                                                         {
                                                             L = {
                                                                     1
                                                                 }
                                                         };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a split assignment whose object creation element stands behind the closing line of a comment that spans several lines is reported, and
    /// the formatter refuses the code the fix would format,
    /// so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-001")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifySplitAssignmentWithObjectCreationElementBehindTheLastLineOfAMultiLineCommentIsReportedWithoutFix()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class P
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    List<P> D { get; } = new List<P>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:D =
                                                    {
                                                        /* a
                                                           b */ new P
                                                                {
                                                                    X = 1
                                                                }
                                                    }|}
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"));
    }

    /// <summary>
    /// Verifies that two assignments whose complex elements are measured from their leading comments both report and are
    /// fixed together
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyTwoAssignmentsWithComplexElementsMeasuredFromTheirLeadingCommentsAreDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    Dictionary<int, int> E { get; } = new Dictionary<int, int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|#0:D = {
                                                            /* e */ {
                                                                1,
                                                                2
                                                            }
                                                        }|},
                                                    {|#1:E = {
                                                            /* f */ {
                                                                3,
                                                                4
                                                            }
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     Dictionary<int, int> E { get; } = new Dictionary<int, int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     D = {
                                                             /* e */ {
                                                                         1,
                                                                         2
                                                                     }
                                                         },
                                                     E = {
                                                             /* f */ {
                                                                         3,
                                                                         4
                                                                     }
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a shifted standalone comment before a complex-element closing brace reports and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyStandaloneCommentBeforeComplexCloseBraceIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                                     {
                                                                         existingKey,
                                                                         existingValue
                                                                     /* Keep close. */
                                                                     }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Data;

                                 internal class Example
                                 {
                                     public Dictionary<Data, Data> Values { get; } = [];

                                     private static void Method(Data existingKey, Data existingValue)
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      {
                                                                          existingKey,
                                                                          existingValue

                                                                          /* Keep close. */
                                                                      }
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an assignment whose complex element's first expression stands behind the closing line of a comment that spans several lines is reported, and
    /// the formatter refuses the code the fix would format,
    /// so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-INIT-001")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    public async Task VerifyMultilineCommentBeforeAssignmentOwnedComplexExpressionIsReportedWithoutFix()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|RH5304:Values = {
                                                                     {
                                                                     /*
                                                                         Keep key.
                                                                         */ existingKey,
                                                                         existingValue
                                                                     }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"));
    }

    /// <summary>
    /// Verifies that a shifted documentation-comment continuation before a complex closing brace reports and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyDocumentationContinuationBeforeComplexCloseBraceIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<Data, Data> Values { get; } = [];

                                    private static void Method(Data existingKey, Data existingValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                                     {
                                         existingKey,
                                         existingValue
                                         /// Keep close.
                                         /// Keep continuation.
                                     }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Data;

                                 internal class Example
                                 {
                                     public Dictionary<Data, Data> Values { get; } = [];

                                     private static void Method(Data existingKey, Data existingValue)
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      {
                                                                          existingKey,
                                                                          existingValue

                                                                          /// Keep close.
                                                                          /// Keep continuation.
                                                                      }
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a formatter-stable same-line comment can prefix the nested collection closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForCommentPrefixedNestedCollectionClosingBrace()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        Values = {
                                                                     1,
                                                                     2
                                                                 /* Keep close. */ }
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that misaligned ordinary elements in a multi-line nested collection report and are fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyMisalignedOrdinaryElementsAreDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                                            1,
                                                            2
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     public List<int> Values { get; set; }

                                     private static void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         Values = {
                                                                      1,
                                                                      2
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that formatter-stable same-line comments can prefix ordinary nested collection elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForCommentPrefixedOrdinaryElements()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        Values = {
                                                                     /* Keep one. */ 1,

                                                                     /* Keep two. */ 2
                                                                 }
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that Fix All converges in one iteration for ordinary-element alignment diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    public async Task VerifyFixAllConvergesForOrdinaryElementAssignments()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> First { get; } = [];
                                    public List<int> Second { get; } = [];

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:First = {
                                                            1,
                                                                2
                                                                }|},
                                                        {|#1:Second = {
                                                            3,
                                                                4
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     public List<int> First { get; } = [];
                                     public List<int> Second { get; } = [];

                                     private static void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         First = {
                                                                     1,
                                                                     2
                                                                 },
                                                         Second = {
                                                                      3,
                                                                      4
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that an assignment whose equals sign is below its target, and one whose opening brace is below its
    /// equals sign, are each reported on the whole assignment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-003")]
    public async Task VerifySplitAssignmentIsReportedOnTheAssignment()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L
                                                        = { 1 }|}
                                                };
                                        var b = new C
                                                {
                                                    {|RH5304:L =
                                                    {
                                                        1
                                                    }|}
                                                };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a wrapped nested collection initializer is reported on the assignment when its closing brace, an
    /// element line, an element column, or a complex element is out of place, and is not reported when it is laid out
    /// as a block under its opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("SHARED-INIT-002")]
    public async Task VerifyWrappedCollectionInitializerThatIsNotABlockIsReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> A { get; } = new List<int>();
                                    List<int> B { get; } = new List<int>();
                                    List<int> E { get; } = new List<int>();
                                    List<int> L { get; } = new List<int>();
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:A = {
                                                            1
                                                      }|},
                                                    {|RH5304:B = {
                                                            1, 2
                                                        }|},
                                                    {|RH5304:E = {
                                                          1
                                                        }|},
                                                    {|RH5304:D = {
                                                            {
                                                                1,
                                                              2
                                                            }
                                                        }|},
                                                    L = {
                                                            1,
                                                            2
                                                        }
                                                };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix puts the opening brace on the line of the equals sign, every element on its own line one
    /// level deeper than the opening brace, and the closing brace in the column of the opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-004")]
    public async Task VerifyFixPutsOpeningBraceOnEqualsLineAndLaysOutBlock()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L =
                                                    {
                                                        1,
                                                        2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     L = {
                                                             1,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix puts the opening brace on the line of the equals sign, every element on its own line one
    /// level deeper than the opening brace, and the closing brace in the column of the opening brace, with CRLF line
    /// endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-004")]
    public async Task VerifyFixPutsOpeningBraceOnEqualsLineAndLaysOutBlockWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L =
                                                    {
                                                        1,
                                                        2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     L = {
                                                             1,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that an assignment whose element stands behind a block comment which starts its line in column zero
    /// is reported, although the element stands in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyElementInItsColumnBehindMisplacedBlockCommentIsDetected()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                /* c */                              1,
                                                                     2
                                                                 }|}
                                                    };
                                    }
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an assignment whose element stands behind a block comment which starts its line in column zero
    /// is reported, although the element stands in its column, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyElementInItsColumnBehindMisplacedBlockCommentIsDetectedWithCrLf()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> Values { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:Values = {
                                /* c */                              1,
                                                                     2
                                                                 }|}
                                                    };
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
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
                              using System.Collections.Generic;

                              internal class Data;

                              internal class Example
                              {
                                  public Dictionary<string, Data> First { get; } = [];
                                  public Dictionary<string, Data> Second { get; } = [];

                                  private static void Method(Data firstValue, Data secondValue)
                                  {
                                      var value = new Example
                                                  {
                                                      First = {
                                                                  {
                                                                      "first",
                                                                  firstValue
                                                                  }
                                                              },
                                                      Second = {
                                                                   {
                                                                       "second",
                                                                   secondValue
                                                                   }
                                                               }
                                                  };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that the fix of a nested collection initializer whose comma starts a line moves the comma behind the element in
    /// front of it, as whole-document formatting does, and places the element behind it at the elements' column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5304-004")]
    [Requirement("FMT-BREAK-038")]
    public async Task VerifyFixMovesACommaThatStartsALineBehindTheElement(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              internal class C
                              {
                                  internal void M()
                                  {
                                      var n = new D
                                              {
                                                  Items = { 1
                                                  , 2 }
                                              };
                                  }
                              }

                              internal class D
                              {
                                  public int X { get; set; }

                                  public int Y { get; set; }

                                  public List<int> Items { get; } = new List<int>();
                              }
                              """;
        const string expected = """
                                using System.Collections.Generic;

                                internal class C
                                {
                                    internal void M()
                                    {
                                        var n = new D
                                                {
                                                    Items = {
                                                                1,
                                                                2
                                                            }
                                                };
                                    }
                                }

                                internal class D
                                {
                                    public int X { get; set; }

                                    public int Y { get; set; }

                                    public List<int> Items { get; } = new List<int>();
                                }
                                """;

        var input = ConvertEndOfLine(source, endOfLine);
        var fixedSource = await ApplyCodeFixAsync(input);

        Assert.AreEqual(ConvertEndOfLine(expected, endOfLine), fixedSource);
        Assert.AreEqual(Format(input), fixedSource, "The code fix must lay out the code as the formatter lays it out.");
    }

    /// <summary>
    /// Verifies that a nested collection initializer whose element stands behind two comments, the first of which starts its line outside the element column, is reported on the assignment, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyElementBehindTwoMisplacedLeadingCommentsIsReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|RH5304:L = {
                                                    /* a */ /* b */ 1,
                                                            2
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     L = {
                                                             /* a */ /* b */ 1,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a element of a nested collection initializer behind a line of its own that holds two comments, the first of which starts the line in the expected column, is not reported: the further comment is not checked
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNestedElementBelowLineOfTwoCommentsInExpectedColumnIsNotReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    L = {
                                                            /* a */ /* b */
                                                            1,
                                                            2
                                                        }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a element of a nested collection initializer behind a further comment that starts on an earlier line behind a comment in the expected column and ends on the element of a nested collection initializer's line is not reported: neither the further comment nor the element of a nested collection initializer is checked
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNestedElementBehindFurtherCommentEndingOnItsLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    L = {
                                                            1,
                                                            /* a */ /* b
                                                    */ 2
                                                        }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a element of a nested collection initializer below a line of its own that holds two comments, the first of which starts the line outside the expected column, is reported, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNestedElementBelowLineOfTwoCommentsOutsideExpectedColumnIsReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|RH5304:L = {
                                                    /* a */ /* b */
                                                            1,
                                                            2
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     L = {
                                                             /* a */ /* b */
                                                             1,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a element of a nested collection initializer behind a further comment that starts on an earlier line behind a comment outside the expected column and ends on the element of a nested collection initializer's line is reported, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5304-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNestedElementBehindFurtherCommentWhoseLineStartsOutsideExpectedColumnIsReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    {|RH5304:L = {
                                                            1,
                                                    /* a */ /* b
                                                    */ 2
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     L = {
                                                             1,
                                                             /* a */ /* b
                                                     */ 2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix lays out only the reported assignment, from the column its first token keeps, while
    /// another assignment of the object initializer stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixLeavesTheOtherAssignmentsOfTheInitializerAsWritten(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int X { get; set; }

                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    X=1,
                                                    {|RH5304:L =
                                                    {
                                                        1,
                                                        2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int X { get; set; }

                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     X=1,
                                                     L = {
                                                             1,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment whose object creation is assigned by an assignment statement lays out
    /// the assignment, with a complex element behind a comment that leads its line, and leaves the unformatted code of the
    /// statement around it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-INIT-002")]
    public async Task VerifyFixLeavesTheAssignmentStatementAroundTheObjectCreationAsWritten(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    int X { get; set; }

                                    void M(C a)
                                    {
                                        a=new C
                                          {
                                              X=1,
                                              {|RH5304:D =
                                              {
                                                  /* e */ {
                                                      1,
                                                      2
                                                  }
                                              }|}
                                          };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     int X { get; set; }

                                     void M(C a)
                                     {
                                         a=new C
                                           {
                                               X=1,
                                               D = {
                                                       /* e */ {
                                                                   1,
                                                                   2
                                                               }
                                                   }
                                           };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment whose object creation is the expression body of a property lays out
    /// the assignment, with a complex element behind a comment that leads its line, and leaves the unformatted code of the
    /// expression body around it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-INIT-002")]
    public async Task VerifyFixLeavesTheExpressionBodyAroundTheObjectCreationAsWritten(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                    int X { get; set; }

                                    C P=>new C
                                         {
                                             X=1,
                                             {|RH5304:D =
                                             {
                                                 /* e */ {
                                                     1,
                                                     2
                                                 }
                                             }|}
                                         };
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Dictionary<int, int> D { get; } = new Dictionary<int, int>();

                                     int X { get; set; }

                                     C P=>new C
                                          {
                                              X=1,
                                              D = {
                                                      /* e */ {
                                                                  1,
                                                                  2
                                                              }
                                                  }
                                          };
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: the member assignment the fix formats holds a comment behind its <c>=</c>, which the
    /// formatter refuses, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-020")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentBehindTheEqualsOfTheMember(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class P
                              {
                                  public List<int> L { get; } = new List<int>();
                              }

                              class C
                              {
                                  object M()
                                  {
                                      return new P
                                             {
                                                 {|RH5304:L = /* c */ { 1,
                                                 2 }|}
                                             };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's example: the member assignment the fix formats holds a line comment behind its <c>=</c>, which
    /// the formatter refuses, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-020")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForALineCommentBehindTheEqualsOfTheMember(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class P
                              {
                                  public List<int> L { get; } = new List<int>();
                              }

                              class C
                              {
                                  object M()
                                  {
                                      return new P
                                             {
                                                 {|RH5304:L = // c
                                                 {
                                                     1
                                                 }|}
                                             };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix lays out the reported assignment and keeps an element written on one line, an object creation
    /// whose initializer sets a member through another initializer, as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixKeepsAnElementWithAMemberSettingInitializerWrittenOnOneLine()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }

                                    public D Inner { get; set; } = new D();

                                    public List<D> All { get; } = new List<D>();
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var b = new D
                                                {
                                                    {|#0:All =
                                                    {
                                                        new D { Inner = { X = 1 } }
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class D
                                 {
                                     public int X { get; set; }

                                     public D Inner { get; set; } = new D();

                                     public List<D> All { get; } = new List<D>();
                                 }

                                 class C
                                 {
                                     void M()
                                     {
                                         var b = new D
                                                 {
                                                     All = {
                                                               new D { Inner = { X = 1 } }
                                                           }
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the RH5304-004 example: the fix puts the opening brace on the line of the equals sign and keeps the spacing
    /// inside an element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfAnElement(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L =
                                                    {
                                                        1+2,
                                                        2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     L = {
                                                             1+2,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5304-004 example: the target of the assignment keeps its code, and the brace behind it, the elements, and
    /// the closing brace follow the target as kept
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-004")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutTheBraceAndTheElementsBehindATargetThatKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class X
                                {
                                    public List<int> this[int i]
                                    {
                                        get
                                        {
                                            return null;
                                        }
                                    }
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var x = new X
                                                {
                                                    {|RH5304:[1+2] =
                                                    {
                                                        1,
                                                        2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class X
                                 {
                                     public List<int> this[int i]
                                     {
                                         get
                                         {
                                             return null;
                                         }
                                     }
                                 }

                                 class C
                                 {
                                     void M()
                                     {
                                         var x = new X
                                                 {
                                                     [1+2] = {
                                                                 1,
                                                                 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break formatting would join inside an element is joined, and that the rest of the element and the
    /// other element keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-004")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAnElementAndKeepsTheRestOfItsCode(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M(string s)
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L =
                                                    {
                                                        s
                                                            .Length,
                                                        1+2
                                                    }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M(string s)
                                     {
                                         var a = new C
                                                 {
                                                     L = {
                                                             s.Length,
                                                             1+2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5304-004 example: a comment above an element is laid out with the elements, in the element's column, and
    /// does not move with the element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixLaysOutACommentAboveAnElementWithTheElements(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;
                                class X
                                {
                                    public List<int> L { get; } = new List<int>();
                                }
                                class C
                                {
                                    X M() => new X
                                             {
                                                 {|RH5304:L = { 1,
                                                         // c
                                                       2 }|}
                                             };
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 class X
                                 {
                                     public List<int> L { get; } = new List<int>();
                                 }
                                 class C
                                 {
                                     X M() => new X
                                              {
                                                  L = {
                                                          1,

                                                          // c
                                                          2
                                                      }
                                              };
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an element is laid out as formatting lays it out where the target's line starts in column 0 and the
    /// lines of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              using System.Collections.Generic;

                              class C { List<string> L { get; } = new();
                              C _x = new C { {|RH5304:L = { "abcdef", """
                              →→a
                              →→  b
                              →→""" }|} }; }
                              """";
        const string fixedSource = """"
                                   using System.Collections.Generic;

                                   class C { List<string> L { get; } = new();
                                   C _x = new C { L = {
                                                          "abcdef",
                                                          """
                                                          a
                                                            b
                                                          """
                                                      } }; }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which keeps the code of the lambda and moves it as one piece, leaves the lines of the inactive
    /// directives in its body as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfAnElementNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    public List<Func<int, int>> L { get; } = new List<Func<int, int>>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L = { x =>
                                                          {
                                                              int y = x;


                                {{KeptDirectiveLines.InsideAString}}


                                                              return y;
                                                          } }|}
                                                };
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     using System;
                                     using System.Collections.Generic;

                                     class C
                                     {
                                         public List<Func<int, int>> L { get; } = new List<Func<int, int>>();

                                         void M()
                                         {
                                             var a = new C
                                                     {
                                                         L = {
                                                                 x =>
                                                                 {
                                                                     int y = x;


                                     {{KeptDirectiveLines.InsideAString}}


                                                                     return y;
                                                                 }
                                                             }
                                                     };
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that an assignment inside a nested object initializer whose opening brace stands below the equals sign is reported, and
    /// that the fix changes only that assignment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task ASplitAssignmentInsideANestedObjectInitializerIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }
                                    C Inner { get; set; }
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = {
                                                                P=1,
                                                                {|RH5304:L =
                                                                {
                                                                    1
                                                                }|}
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }
                                     C Inner { get; set; }
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P=1,
                                                                 L = {
                                                                         1
                                                                     }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an element and a closing brace in their columns behind the last line of an element are reported, and so is an
    /// element out of its column inside a nested object initializer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-003")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-INIT-001")]
    public async Task ElementsAndBracesBehindAnElementAndInsideANestedObjectInitializerAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    C Inner { get; } = new C();
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L = {
                                                            int.Parse(
                                        "1"),               2
                                                        }|}
                                                };
                                        var b = new C
                                                {
                                                    {|RH5304:L = {
                                                            int.Parse(
                                        "1")            }|}
                                                };
                                        var c = new C
                                                {
                                                    Inner = {
                                                                {|RH5304:L = {
                                                                      1
                                                                    }|}
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     C Inner { get; } = new C();
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     L = {
                                                             int.Parse("1"),
                                                             2
                                                         }
                                                 };
                                         var b = new C
                                                 {
                                                     L = {
                                                             int.Parse("1")
                                                         }
                                                 };
                                         var c = new C
                                                 {
                                                     Inner = {
                                                                 L = {
                                                                         1
                                                                     }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that an assignment with an element behind a comma at the start of its line is reported in every comma-first layout,
    /// also with the element in its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-004")]
    [Requirement("SHARED-INIT-001")]
    public async Task ElementsBehindACommaAtTheStartOfTheirLineAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5304:L = {
                                                            1
                                                            , 2
                                                        }|}
                                                };
                                        var b = new C
                                                {
                                                    {|RH5304:L = {
                                                              1
                                                            , 2
                                                        }|}
                                                };
                                        var c = new C
                                                {
                                                    {|RH5304:L = {
                                                            1
                                                          , 2
                                                        }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     L = {
                                                             1,
                                                             2
                                                         }
                                                 };
                                         var b = new C
                                                 {
                                                     L = {
                                                             1,
                                                             2
                                                         }
                                                 };
                                         var c = new C
                                                 {
                                                     L = {
                                                             1,
                                                             2
                                                         }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that a collection initializer is reported inside an object initializer assigned to an index, and as the value of an
    /// index inside such an initializer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-002")]
    [Requirement("RH5304-004")]
    public async Task AssignmentsInsideAnIndexedInitializerAndToAnIndexAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<int> L { get; } = new List<int>();
                                    Dictionary<int, C> Map { get; } = new();
                                    Dictionary<int, Dictionary<int, List<int>>> Lists { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Map = {
                                                              [1] = {
                                                                        {|RH5304:L = {
                                                                                1
                                                                        }|}
                                                                    }
                                                          },
                                                    Lists = {
                                                                [0] = {
                                                                          {|RH5304:[0] = {
                                                                                      1
                                                                          }|},
                                                                          {|RH5304:[1] =
                                                                          {
                                                                              2
                                                                          }|}
                                                                      }
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     List<int> L { get; } = new List<int>();
                                     Dictionary<int, C> Map { get; } = new();
                                     Dictionary<int, Dictionary<int, List<int>>> Lists { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Map = {
                                                               [1] = {
                                                                         L = {
                                                                                 1
                                                                             }
                                                                     }
                                                           },
                                                     Lists = {
                                                                 [0] = {
                                                                           [0] = {
                                                                                     1
                                                                                 },
                                                                           [1] = {
                                                                                     2
                                                                                 }
                                                                       }
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that a collection initializer on one line and one laid out as a block are not reported inside nested object
    /// initializers
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5304-001")]
    [Requirement("RH5304-002")]
    public async Task LaidOutAndOneLineCollectionInitializersInsideNestedObjectInitializersAreNotReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    C Inner { get; set; }
                                    List<int> L { get; } = new List<int>();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Inner = {
                                                                Inner = {
                                                                            L = { 1, 2 }
                                                                        },
                                                                L = {
                                                                        1,
                                                                        2
                                                                    }
                                                            }
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Data;

                                internal class Example
                                {
                                    public Dictionary<string, Data> First { get; } = [];
                                    public Dictionary<string, Data> Second { get; } = [];

                                    private static void Method(Data firstValue, Data secondValue)
                                    {
                                        var value = new Example
                                                    {
                                                        {|#0:First = {
                                                                    {
                                                                        "first",
                                                                    firstValue
                                                                    }
                                                                }|},
                                                        {|#1:Second = {
                                                                     {
                                                                         "second",
                                                                     secondValue
                                                                     }
                                                                 }|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Data;

                                 internal class Example
                                 {
                                     public Dictionary<string, Data> First { get; } = [];
                                     public Dictionary<string, Data> Second { get; } = [];

                                     private static void Method(Data firstValue, Data secondValue)
                                     {
                                         var value = new Example
                                                     {
                                                         First = {
                                                                     {
                                                                         "first",
                                                                         firstValue
                                                                     }
                                                                 },
                                                         Second = {
                                                                      {
                                                                          "second",
                                                                          secondValue
                                                                      }
                                                                  }
                                                     };
                                     }
                                 }
                                 """;

        // Verifies that Fix All converges in one iteration for multiple assignment-owned complex elements
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId,
                                              MessageFormat,
                                              2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}