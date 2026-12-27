using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer, RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying diagnostics for case 1
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyDiagnosticsCase1()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Text;

                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH7301
                                    {
                                        public RH7301()
                                        {
                                            var tmp1 = {|#0:new RH7301
                                            {
                                                Test1 = "123"
                                            }|};
                                        }

                                        public string Test1 { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;
                                  using System.Collections.Generic;
                                  using System.Text;

                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH7301
                                      {
                                          public RH7301()
                                          {
                                              var tmp1 = new RH7301
                                                         {
                                                             Test1 = "123"
                                                         };
                                          }

                                          public string Test1 { get; set; }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for case 2
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyDiagnosticsCase2()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Text;

                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH7301
                                    {
                                        public RH7301()
                                        {
                                            var tmp2 = new RH7301
                                                       {
                                                {|#0:Test1 = "123"|}
                                                       };
                                        }

                                        public string Test1 { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;
                                  using System.Collections.Generic;
                                  using System.Text;

                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH7301
                                      {
                                          public RH7301()
                                          {
                                              var tmp2 = new RH7301
                                                         {
                                                             Test1 = "123"
                                                         };
                                          }

                                          public string Test1 { get; set; }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for case 3
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyDiagnosticsCase3()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Text;

                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH7301
                                    {
                                        public RH7301()
                                        {
                                            var tmp3 = {|#0:new RH7301
                                                                        {
                                                                            Test1 = "123"
                                                                        }|};
                                        }

                                        public string Test1 { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;
                                  using System.Collections.Generic;
                                  using System.Text;

                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH7301
                                      {
                                          public RH7301()
                                          {
                                              var tmp3 = new RH7301
                                                         {
                                                             Test1 = "123"
                                                         };
                                          }

                                          public string Test1 { get; set; }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for case 4
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyDiagnosticsCase4()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Text;

                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH7301
                                    {
                                        public RH7301()
                                        {
                                            var tmp4 = {|#0:new RH7301
                                                {
                                                Test1 = "123",
                                                   Test2 = "123",
                                                   Test3 = "123",
                                                   Test4 = "123"
                                                }|};
                                        }

                                        public string Test1 { get; set; }
                                        public string Test2 { get; set; }
                                        public string Test3 { get; set; }
                                        public string Test4 { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;
                                  using System.Collections.Generic;
                                  using System.Text;

                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH7301
                                      {
                                          public RH7301()
                                          {
                                              var tmp4 = new RH7301
                                                         {
                                                             Test1 = "123",
                                                             Test2 = "123",
                                                             Test3 = "123",
                                                             Test4 = "123"
                                                         };
                                          }

                                          public string Test1 { get; set; }
                                          public string Test2 { get; set; }
                                          public string Test3 { get; set; }
                                          public string Test4 { get; set; }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for case 5
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyDiagnosticsCase5()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;
                                using System.Text;

                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH7301
                                    {
                                        public RH7301()
                                        {
                                            var list = new List<string>();

                                            var tmp4 = {|#0:new RH7301
                                                {
                                                Test1 = "123",
                                                   Test2 = "123",
                                                   Test3 = list.Where(s => s == "123")
                                                            .FirstOrDefault(),
                                                   Test4 = "123"
                                                }|};
                                        }

                                        public string Test1 { get; set; }
                                        public string Test2 { get; set; }
                                        public string Test3 { get; set; }
                                        public string Test4 { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;
                                  using System.Collections.Generic;
                                  using System.Linq;
                                  using System.Text;

                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH7301
                                      {
                                          public RH7301()
                                          {
                                              var list = new List<string>();

                                              var tmp4 = new RH7301
                                                         {
                                                             Test1 = "123",
                                                             Test2 = "123",
                                                             Test3 = list.Where(s => s == "123")
                                                                         .FirstOrDefault(),
                                                             Test4 = "123"
                                                         };
                                          }

                                          public string Test1 { get; set; }
                                          public string Test2 { get; set; }
                                          public string Test3 { get; set; }
                                          public string Test4 { get; set; }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for target-typed object initializers
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyDiagnosticsCase6()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Design.Resources
                                {
                                    internal class RH7301
                                    {
                                        public RH7301()
                                        {
                                            RH7301 tmp6 = {|#0:new()
                                                {
                                                    Test1 = "123"
                                                }|};
                                        }

                                        public string Test1 { get; set; }
                                    }
                                }
                                """;

        const string resultData = """
                                  namespace Reihitsu.Analyzer.Test.Design.Resources
                                  {
                                      internal class RH7301
                                      {
                                          public RH7301()
                                          {
                                              RH7301 tmp6 = new()
                                                            {
                                                                Test1 = "123"
                                                            };
                                          }

                                          public string Test1 { get; set; }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a formatter-stable same-line comment can prefix the opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForCommentPrefixedOpeningBrace()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    /* Keep open. */ {
                                                        Value = 1
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a formatter-stable same-line comment can prefix the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForCommentPrefixedClosingBrace()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        Value = 1
                                                    /* Keep close. */ };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a formatter-stable same-line comment can prefix an object member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForCommentPrefixedAssignment()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        /* Keep value. */ Value = 1
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a shifted same-line comment before an object member reports and is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task VerifyShiftedCommentBeforeAssignmentIsDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                        /* Keep value. */ {|#0:Value = 1|}
                                                    };
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public int Value { get; set; }

                                     private static void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         /* Keep value. */ Value = 1
                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an object initializer on the line of new and one whose braces are not in the column of new are
    /// reported on the whole object creation, while braces in the column of new are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    public async Task VerifyBracesOutsideColumnOfNewAreReportedOnCreation()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C { P = 1 }|};
                                        C b = {|RH5301:new()
                                            {
                                                P = 1
                                            }|};
                                        var c = new C
                                                {
                                                    P = 1
                                                };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a closing brace one column to the right of new is reported on the whole object creation while the
    /// opening brace is in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    public async Task VerifyClosingBraceOneColumnRightOfNewIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = {|RH5301:new C
                                                {
                                                    P = 1
                                                 }|};
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a member outside the column four to the right of new is reported on the member while its braces
    /// are in place, and that the members of an initializer whose brace is reported are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    public async Task VerifyMembersOutsideTheirColumnAreReportedOnTheMember()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                            {|RH5301:P = 1|},
                                                    Q = 2
                                                };
                                        var b = {|RH5301:new C
                                            {
                                            P = 1,
                                               Q = 2
                                            }|};
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix lays out the object creation with its braces in the column of new and every member on its own line
    /// one level deeper
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-004")]
    public async Task VerifyFixLaysOutObjectCreation()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C { P = 1,
                                            Q = 2 }|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     P = 1,
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix lays out the object creation with its braces in the column of new and every member on its own line
    /// one level deeper, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-004")]
    public async Task VerifyFixLaysOutObjectCreationWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C { P = 1,
                                            Q = 2 }|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     P = 1,
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that comments in front of the braces and the members anchor their lines at the expected column, and
    /// that a comment which starts above a closing brace one level deeper lets the brace follow it on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    public async Task VerifyCommentsInFrontOfTokensAnchorTheirLines()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                /* open */ {
                                                    // first
                                                    P = 1,
                                                    /* second */ Q = 2
                                                    // end
                                                };
                                        var d = new C
                                                {
                                                    P = 1
                                                    /* last
                                                       one */ };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a comment which starts the line of a member in the wrong column is reported on the member, and
    /// that a comment which starts above a closing brace in the column of the brace is reported on the object creation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyCommentsOutsideTheirColumnAreReported()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                            /* shifted */ {|RH5301:P = 1|}
                                                };
                                        var d = {|RH5301:new C
                                                {
                                                    P = 1
                                                /* last
                                                   one */ }|};
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a documentation comment whose further line does not start its /// in the column of its first line
    /// is reported on the member behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyDocumentationContinuationOutsideColumnOfFirstLineIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    /// first
                                                  /// second
                                                    {|RH5301:P = 1|}
                                                };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment that starts the line of an object member in the member's column
    /// is treated like any other comment there, so the member behind it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForDelimitedDocumentationCommentPrefixedAssignment()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        /** Keep value. */ Value = 1
                                                    };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment that starts the line of an object member in the member's column
    /// does not get the member reported when documentation comments are not parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForDelimitedDocumentationCommentPrefixedAssignmentWithoutDocumentationParsing()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        /** Keep value. */ Value = 1
                                                    };
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a comment that starts the line of an object member in the member's column does not get the member
    /// reported under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyNoDiagnosticForCommentPrefixedAssignmentWithCrLf()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                                        /* Keep value. */ Value = 1
                                                    };
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that an object member behind a block comment which starts its line in column zero is reported,
    /// although the member stands in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyMemberInItsColumnBehindMisplacedBlockCommentIsDetected()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                /* c */                 {|#0:Value = 1|}
                                                    };
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an object member behind a block comment which starts its line in column zero is reported,
    /// although the member stands in its column, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyMemberInItsColumnBehindMisplacedBlockCommentIsDetectedWithCrLf()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                                    {
                                /* c */                 {|#0:Value = 1|}
                                                    };
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an object creation whose member holds a complex element behind the closing line of a comment that spans several lines
    /// is reported, and the formatter refuses the code the fix would format,
    /// so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("RH5301-001")]
    public async Task VerifyCreationWithComplexElementBehindTheLastLineOfAMultiLineCommentIsReportedWithoutFix()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D { get; set; }

                                    void M()
                                    {
                                        var c = {|RH5301:new C
                                              {
                                                    D = new Dictionary<int, int>
                                                        {
                                                            /* a
                                                               b */ {
                                                                        1,
                                                                        2
                                                                    }
                                                        }
                                                }|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"));
    }

    /// <summary>
    /// Verifies that the result of the RH5111 fix of a declarator that starts a later line of its declaration, whose object
    /// creation has its braces under <c>new</c>, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForObjectCreationOfADeclaratorOnALaterLine()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        C a = null,
                                              b = new C
                                                  {
                                                      P = 1
                                                  };
                                    }
                                }
                                """;

        await Verify(testData);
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
                              internal class Inner
                              {
                                  public string Name { get; set; }
                              }

                              internal class Container
                              {
                                  public Inner Value { get; set; }
                              }

                              internal class Example
                              {
                                  private static void Method()
                                  {
                                      var container = new Container
                                          {
                                              Value = new Inner
                                                  {
                                                      Name = "test"
                                                  }
                                          };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that the fix of an object initializer whose comma starts a line moves the comma behind the member in front of it,
    /// as whole-document formatting does, and places the member behind it at the members' column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5301-004")]
    [Requirement("FMT-BREAK-038")]
    public async Task VerifyFixMovesACommaThatStartsALineBehindTheMember(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              internal class C
                              {
                                  internal void M()
                                  {
                                      var d = new D { X = 3
                                          , Y = 4 };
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
                                        var d = new D
                                                {
                                                    X = 3,
                                                    Y = 4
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
    /// Verifies that the fix of an object initializer whose trailing comma starts a line moves the comma behind the last member,
    /// as whole-document formatting does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5301-004")]
    [Requirement("FMT-BREAK-038")]
    public async Task VerifyFixMovesATrailingCommaThatStartsALineBehindTheLastMember(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              internal class C
                              {
                                  internal void M()
                                  {
                                      var d = new D { X = 3
                                          , };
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
                                        var d = new D
                                                {
                                                    X = 3,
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
    /// Verifies that the fix is withheld for an object initializer whose comma a comment keeps off the line of the member in
    /// front of it, which the formatter refuses as unsupported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-009")]
    public async Task VerifyNoCodeFixWhenACommentHoldsACommaAtTheStartOfItsLine()
    {
        const string source = """
                              using System.Collections.Generic;

                              internal class C
                              {
                                  internal void M()
                                  {
                                      var e = new D { X = 3 // k
                                          , Y = 4 };
                                  }
                              }

                              internal class D
                              {
                                  public int X { get; set; }

                                  public int Y { get; set; }

                                  public List<int> Items { get; } = new List<int>();
                              }
                              """;

        Assert.IsNull(await TryApplyCodeFixAsync(source), "No code fix may be offered for an initializer the formatter refuses.");
    }

    /// <summary>
    /// Verifies the spec example: a member behind two comments, the first of which starts its line outside the member column, is reported on the member, and the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyMemberBehindTwoMisplacedLeadingCommentsIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                            /* a */ /* b */ {|RH5301:P = 1|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     /* a */ /* b */ P = 1
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a member behind a line of its own that holds two comments, the first of which starts the line in the expected column, is not reported: the further comment is not checked
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyMemberBelowLineOfTwoCommentsInExpectedColumnIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    /* a */ /* b */
                                                    P = 1,
                                                    Q = 2
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a member behind a further comment that starts on an earlier line behind a comment in the expected column and ends on the member's line is not reported: neither the further comment nor the member is checked
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyMemberBehindFurtherCommentEndingOnItsLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    P = 1,
                                                    /* a */ /* b
                                            */ Q = 2
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a member below a line of its own that holds two comments, the first of which starts the line outside the expected column, is reported, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyMemberBelowLineOfTwoCommentsOutsideExpectedColumnIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                            /* a */ /* b */
                                                    {|RH5301:P = 1|},
                                                    Q = 2
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     /* a */ /* b */
                                                     P = 1,
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a member behind a further comment that starts on an earlier line behind a comment outside the expected column and ends on the member's line is reported, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyMemberBehindFurtherCommentWhoseLineStartsOutsideExpectedColumnIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    P = 1,
                                            /* a */ /* b
                                            */ {|RH5301:Q = 2|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     P = 1,
                                                     /* a */ /* b
                                             */ Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of an object initializer whose assigned value's argument list stands on the line below the invoked
    /// name joins the argument list onto the name
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-039")]
    public async Task VerifyFixJoinsAssignedValueArgumentListBelowItsName(string endOfLine)
    {
        const string testData = """
                                internal class P
                                {
                                    public int X { get; set; }
                                }

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var p = {|RH5301:new P { X = Get
                                        (4) }|};
                                    }

                                    private static int Get(int value)
                                    {
                                        return value;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class P
                                 {
                                     public int X { get; set; }
                                 }

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var p = new P
                                                 {
                                                     X = Get(4)
                                                 };
                                     }

                                     private static int Get(int value)
                                     {
                                         return value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: the object creation the fix formats holds a comment behind the <c>=</c> of a member,
    /// which the formatter refuses, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-020")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentBehindTheEqualsOfAMember(string endOfLine)
    {
        const string source = """
                              class R
                              {
                                  public int A { get; set; }
                              }

                              class C
                              {
                                  object M()
                                  {
                                      var o = {|RH5301:new R { A = /* three */ 3 }|};

                                      return o;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix stays offered for an object creation behind a comment behind an assignment operator: the object
    /// creation the fix formats holds neither the operator nor the comment, although the document is refused as a whole
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIsOfferedForAnObjectCreationBehindACommentedAssignmentOperator(string endOfLine)
    {
        const string testData = """
                                class R
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    object M()
                                    {
                                        object o;
                                        o = // c
                                            {|RH5301:new R { A = 1 }|};

                                        return o;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class R
                                 {
                                     public int A { get; set; }
                                 }

                                 class C
                                 {
                                     object M()
                                     {
                                         object o;
                                         o = // c
                                             new R
                                             {
                                                 A = 1
                                             };

                                         return o;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies an object initializer inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while an object initializer that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task ObjectInitializerInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """

                                class C
                                {
                                    int P { get; set; }

                                    string M() => $"a {new C { P = 1 }.P} b";

                                    string N() => $@"x {$"a {new C { P = 1 }.P} b"} y";

                                    void O()
                                    {
                                        var a = {|RH5301:new C { P = $"{1}".Length }|};
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies an object initializer inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task ObjectInitializerInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """

                                class C
                                {
                                    int P { get; set; }

                                    string M() => $"a {{|RH5301:new C { P = 1 }|}.P} b";

                                    string N() => $@"x {$"a {{|RH5301:new C { P = 1 }|}.P} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies an object initializer inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task ObjectInitializerInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """

                                class C
                                {
                                    int P { get; set; }

                                    string M() => $@"a {{|RH5301:new C { P = 1 }|}.P} b";

                                    string Q() => @$"a {{|RH5301:new C { P = 1 }|}.P} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies an object initializer that holds a block comment or a delimited documentation comment, inside an interpolation
    /// of a non-verbatim interpolated string, is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task ObjectInitializerWithCommentsInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """

                                class C
                                {
                                    int P { get; set; }

                                    string M() => $"a {new C { /* c */ P = 1 }.P} b";

                                    string N() => $"a {new C { P = 1 /** c */ }.P} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies an object initializer inside a non-verbatim interpolated string, inside a verbatim one, inside an interpolation
    /// of a non-verbatim one, is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task ObjectInitializerThreeInterpolationsDeepIsNotReportedBeforeCSharp11()
    {
        const string testCode = """

                                class C
                                {
                                    int P { get; set; }

                                    string M() => $"x {$@"y {$"a {new C { P = 1 }.P} b"} z"} w";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies an object initializer inside an interpolation of a verbatim interpolated string, next to but outside a
    /// non-verbatim interpolated string in that interpolation, is reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task ObjectInitializerInsideAVerbatimInterpolationNextToANonVerbatimStringIsReportedBeforeCSharp11()
    {
        const string testCode = """

                                class C
                                {
                                    int P { get; set; }

                                    string M(int x) => $@"a {$"c {x}" + {|RH5301:new C { P = 2 }|}.P} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a nested member initializer, an indexer initializer, and an object initializer inside an anonymous object, each
    /// inside an interpolation of a non-verbatim interpolated string, are not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-003")]
    public async Task NestedAndIndexerInitializersInsideANonVerbatimInterpolationAreNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }

                                    C Q { get; set; } = null!;

                                    string M() => $"a {new C { Q = { P = 1 } }.Q.P} b";

                                    string N() => $"a {new Dictionary<int, int> { [1] = 2 }.Count} b";

                                    string O() => $"a {new { A = new C { P = 1 } }.A.P} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the code-fix result of the change that joins every assigned initializer: the fix lays out the object creation,
    /// and the initializer that sets members inside it keeps its opening brace on the line of its equals sign, with its member one
    /// level deeper than the brace and its closing brace under it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-004")]
    [Requirement("FMT-BREAK-016")]
    public async Task VerifyFixKeepsTheBraceOfAMemberSettingInitializerOnItsEqualsLine()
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
                                        var b = {|#0:new D { Inner = { X = 1 } }|};
                                    }
                                }
                                """;
        const string resultData = """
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
                                                      Inner = {
                                                                  X = 1
                                                              }
                                                  };
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix lays out an object creation whose initializer that sets members holds a documentation comment in
    /// front of its closing brace: the opening brace stays on the line of its equals sign, the comment stays at the end of the
    /// member's line, and the closing brace starts the next line under the opening brace, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">The line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5301-004")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-021")]
    public async Task VerifyFixKeepsADocumentationCommentInFrontOfTheClosingBraceOfAMemberSettingInitializerOnTheMemberLine(string endOfLine)
    {
        const string testData = """"
                                class D
                                {
                                    public int X { get; set; }

                                    public D Inner { get; set; } = new D();
                                }

                                class C
                                {
                                    string M() => $"""
                                        {{|RH5301:new D
                                        {
                                        Inner = { X = 1 /** d */ }
                                        }|}}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class D
                                 {
                                     public int X { get; set; }

                                     public D Inner { get; set; } = new D();
                                 }

                                 class C
                                 {
                                     string M() => $"""
                                         {new D
                                          {
                                              Inner = {
                                                          X = 1 /** d */
                                                      }
                                          }}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix removes the blank line below the initializer's opening brace when an ordinary comment follows a
    /// documentation comment behind the brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-BLANK-007")]
    public async Task VerifyFixRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationCommentBehindBrace()
    {
        const string testData = """
                                class C
                                {
                                    int X { get; set; }

                                    int Y { get; set; }

                                    void M()
                                    {
                                        var c = {|RH5301:new C
                                           { /** a */ // b

                                              X = 1,
                                              Y = 2
                                           }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int X { get; set; }

                                     int Y { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                                 { /** a */ // b
                                                     X = 1,
                                                     Y = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that an initializer whose closing brace stands behind the closing line of a comment that spans several lines is reported, and the formatter refuses the
    /// code the fix would format, so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("SHARED-FIX-010")]
    public async Task InitializerWithItsClosingBraceBehindTheClosingLineOfACommentIsReportedWithoutFix()
    {
        const string source = """
                              class C
                              {
                                  int P { get; set; }

                                  object M()
                                  {
                                      return {|RH5301:new C
                                             {
                                                 P = 1
                                          /* one
                                          two */ }|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Inner
                                {
                                    public string Name { get; set; }
                                }

                                internal class Container
                                {
                                    public Inner Value { get; set; }
                                }

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var container = {|#0:new Container
                                            {
                                                Value = {|#1:new Inner
                                                    {
                                                        Name = "test"
                                                    }|}
                                            }|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class Inner
                                 {
                                     public string Name { get; set; }
                                 }

                                 internal class Container
                                 {
                                     public Inner Value { get; set; }
                                 }

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var container = new Container
                                                         {
                                                             Value = new Inner
                                                                     {
                                                                         Name = "test"
                                                                     }
                                                         };
                                     }
                                 }
                                 """;

        // The outer object creation's fix reformats the whole "new Container { ... }" expression, whose span
        // fully contains the nested "new Inner { ... }" flagged by the second diagnostic, so the batch fixer
        // discards the overlapping inner change while the outer rewrite already re-aligns the nested initializer
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}