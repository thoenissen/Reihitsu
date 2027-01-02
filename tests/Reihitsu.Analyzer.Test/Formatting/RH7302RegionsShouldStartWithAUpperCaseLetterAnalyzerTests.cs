using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer"/>
/// </summary>
[TestClass]
public class RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzerTests : BatchCodeFixTestsBase<RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer, RH7302RegionsShouldStartWithAUpperCaseLetterCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that region names starting with lowercase are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionNamesAreDetected()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    #region Properties
                                    public int P1 { get; set; }
                                    #endregion // Properties
                                    {|#0:#region properties|}
                                    public int P2 { get; set; }
                                    #endregion // properties
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region Properties
                                     public int P1 { get; set; }
                                     #endregion // Properties
                                     #region Properties
                                     public int P2 { get; set; }
                                     #endregion // Properties
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix also updates a matching endregion comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-004")]
    [Requirement("RH7302-005")]
    public async Task VerifyCodeFixUpdatesMatchingEndRegionComment()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    {|#0:#region members|}
                                    internal bool Method()
                                    {
                                        var value = true;
                                        return value;
                                    }
                                    #endregion // members
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region Members
                                     internal bool Method()
                                     {
                                         var value = true;
                                         return value;
                                     }
                                     #endregion // Members
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that unrelated endregion text is not changed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-005")]
    public async Task VerifyCodeFixDoesNotChangeUnrelatedEndRegionText()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    {|#0:#region members|}
                                    internal bool Method()
                                    {
                                        var value = true;
                                        return value;
                                    }
                                    #endregion // helpers
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region Members
                                     internal bool Method()
                                     {
                                         var value = true;
                                         return value;
                                     }
                                     #endregion // helpers
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that unrelated source is not changed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-004")]
    public async Task VerifyCodeFixDoesNotChangeUnrelatedSource()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    {|#0:#region members|}
                                    internal bool Method()
                                    {
                                    var value=true;return value;
                                    }
                                    #endregion // members
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region Members
                                     internal bool Method()
                                     {
                                     var value=true;return value;
                                     }
                                     #endregion // Members
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix leaves an endregion text unchanged that repeats the region name twice, because it is
    /// not exactly the region name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-005")]
    public async Task VerifyCodeFixLeavesAnEndRegionTextThatRepeatsTheNameTwiceUnchanged()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    {|#0:#region members|}
                                    internal bool Method()
                                    {
                                        var value = true;
                                        return value;
                                    }
                                    #endregion // members members
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region Members
                                     internal bool Method()
                                     {
                                         var value = true;
                                         return value;
                                     }
                                     #endregion // members members
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an uppercase description with extra leading whitespace is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-002")]
    public async Task VerifyNoDiagnosticForUppercaseNameWithExtraLeadingWhitespace()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    #region  Fields
                                    public int P1 { get; set; }
                                    #endregion // Fields
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a description starting with a digit is not flagged because it cannot be capitalized
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-002")]
    public async Task VerifyNoDiagnosticForDigitLeadingRegionName()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    #region 1Values
                                    public int P1 { get; set; }
                                    #endregion // 1Values
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a lowercase description with extra leading whitespace is detected and capitalized
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-004")]
    public async Task VerifyLowercaseRegionNameWithExtraLeadingWhitespaceIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    {|#0:#region  members|}
                                    internal bool Method()
                                    {
                                        var value = true;
                                        return value;
                                    }
                                    #endregion // members
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region  Members
                                     internal bool Method()
                                     {
                                         var value = true;
                                         return value;
                                     }
                                     #endregion // Members
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix renames an <c>#endregion</c> comment that repeats the name of the region it renames, and
    /// keeps an <c>#endregion</c> comment that does not repeat it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("RH7302-005")]
    public async Task VerifyCodeFixRenamesOnlyTheEndRegionCommentThatRepeatsTheRegionName()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region members|}
                                    #endregion // members

                                    {|RH7302:#region values|}
                                    #endregion // helpers
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     #region Members
                                     #endregion // Members

                                     #region Values
                                     #endregion // helpers
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that every region whose description starts with a lower-case letter is reported, between members, in an element body, and in an excluded branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task EveryRegionStartingWithALowerCaseLetterIsReported()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region äpfel und birnen|}

                                    int _a;

                                    #endregion // äpfel und birnen

                                    {|RH7302:#region   members|}

                                    int _b;

                                    #endregion // members

                                    void M()
                                    {
                                        {|RH7302:#region local|}
                                        var a = 1;
                                        #endregion
                                    }

                                #if false
                                    {|RH7302:#region test|}

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that upper-case letters, characters without an upper-case form, missing descriptions, and end directives are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-002")]
    public async Task OtherFirstCharactersAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region   Fields

                                    int _a;

                                    #endregion // fields

                                    #region 1st fields

                                    int _b;

                                    #endregion // 1st fields

                                    #region _private

                                    int _c;

                                    #endregion // _private

                                    #region

                                    int _d;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix capitalizes the first letter and keeps the whitespace in front of the description
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-004")]
    public async Task CodeFixCapitalizesTheFirstLetterAndKeepsTheSpacing()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region   äpfel und birnen|}

                                    int _a;

                                    #endregion
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region   Äpfel und birnen

                                     int _a;

                                     #endregion
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the code fix renames an end directive that repeats the old description, with or without a double slash, and leaves one naming something else
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-005")]
    public async Task CodeFixRenamesOnlyTheEndRegionThatRepeatsTheName()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region members|}
                                    #endregion // members

                                    {|RH7302:#region values|}
                                    #endregion values

                                    {|RH7302:#region helpers|}
                                    #endregion // other
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region Members
                                     #endregion // Members

                                     #region Values
                                     #endregion Values

                                     #region Helpers
                                     #endregion // other
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying the specification example: an <c>#endregion</c> that contains the name together with other text stays
    /// unchanged, also where the name occurs inside a word, and one that is exactly the name behind <c>//</c> is renamed
    /// with its spacing kept
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7302-005")]
    public async Task CodeFixLeavesAnEndRegionThatSaysMoreThanTheNameUnchanged(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region members|}
                                    #endregion // end of members

                                    {|RH7302:#region a|}
                                    #endregion // a cat

                                    {|RH7302:#region items|}
                                    #endregion   //items
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region Members
                                     #endregion // end of members

                                     #region A
                                     #endregion // a cat

                                     #region Items
                                     #endregion   //Items
                                 }
                                 """;

        await Verify(testData.Replace("\r\n", "\n").Replace("\n", endOfLine), fixedData.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifying the specification example: whitespace behind the <c>#region</c> description is not part of it, so the
    /// <c>#endregion</c> that repeats the name is renamed, and the <c>#region</c> line keeps its trailing whitespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7302-005")]
    public async Task CodeFixRenamesTheEndRegionWhenTheRegionLineEndsWithWhitespace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region members··|}
                                    int _a;
                                    #endregion // members
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region Members··
                                     int _a;
                                     #endregion // Members
                                 }
                                 """;

        var source = testData.Replace("·", " ").Replace("\r\n", "\n").Replace("\n", endOfLine);
        var fixedSource = fixedData.Replace("·", " ").Replace("\r\n", "\n").Replace("\n", endOfLine);

        await Verify(source, fixedSource);

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(source.Replace("{|RH7302:", string.Empty).Replace("|}", string.Empty)));
    }

    /// <summary>
    /// Verifying the specification example: the <c>#endregion</c> keyword is never renamed, also where the region's name is
    /// part of it; an <c>#endregion</c> without text stays unchanged, and one whose description is exactly the name has only
    /// that description renamed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7302-005")]
    [Requirement("SHARED-FIX-003")]
    public async Task CodeFixNeverRenamesTheEndRegionKeyword(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region end|}
                                    #endregion

                                    {|RH7302:#region e|}
                                    #endregion // e
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region End
                                     #endregion

                                     #region E
                                     #endregion // E
                                 }
                                 """;

        await Verify(testData.Replace("\r\n", "\n").Replace("\n", endOfLine), fixedData.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifying that the code fix leaves the <c>#endregion</c> keyword unchanged for a region named <c>region</c>, whose
    /// name is part of the keyword, and renames the description behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-005")]
    public async Task CodeFixLeavesTheEndRegionKeywordOfARegionNamedRegionUnchanged()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:#region region|}
                                    #endregion // region
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region Region
                                     #endregion // Region
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a lower-case region in front of the closing brace of a class with a primary constructor is reported
    /// once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfClosingBraceOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Service(int value)
                                {
                                    #region Properties
                                    public int Value => value;
                                    #endregion // Properties

                                    {|#0:#region lower|}
                                    #endregion
                                }
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix capitalizes a lower-case region in front of the closing brace of a class with a primary
    /// constructor in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfClosingBraceOfClassWithPrimaryConstructorIsFixed()
    {
        const string testData = """
                                public class Service(int value)
                                {
                                    #region Properties
                                    public int Value => value;
                                    #endregion // Properties

                                    {|#0:#region lower|}
                                    #endregion // lower
                                }
                                """;
        const string fixedData = """
                                 public class Service(int value)
                                 {
                                     #region Properties
                                     public int Value => value;
                                     #endregion // Properties

                                     #region Lower
                                     #endregion // Lower
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lower-case region in front of a struct with a primary constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfStructWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                {|#0:#region lower region|}
                                public struct S(int a)
                                {
                                    public int A => a;
                                }
                                #endregion
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lower-case region in front of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                {|#0:#region lower region|}
                                public record R(int A);
                                #endregion
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lower-case region between the attribute list and the modifiers of a class with a primary
    /// constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionAfterAttributeListOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                [System.Obsolete]
                                {|#0:#region lower|}
                                #endregion
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lower-case region in front of a positional record nested in a class is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfNestedPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                public class Outer
                                {
                                    {|#0:#region lower|}
                                    public sealed record Inner(int A);
                                    #endregion
                                }
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lower-case region inside the parameter list of a positional record is still reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInsideParameterListOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                public record R(
                                    {|#0:#region lower|}
                                    int A
                                    #endregion
                                    );
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a lower-case region in front of the defining part of a partial constructor
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-013")]
    public async Task VerifyLowercaseRegionInFrontOfDefiningPartOfPartialConstructorIsNotReported()
    {
        const string testData = """
                                public partial class C
                                {
                                    #region lower
                                    public partial C(int value);
                                    #endregion

                                    public partial C(int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a lower-case region in front of the argument list of the base type of a class with a primary
    /// constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfBaseTypeArgumentListOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Base(int value)
                                {
                                    public int Value => value;
                                }

                                public class Derived(int value) : Base
                                    {|#0:#region lower|}
                                    #endregion
                                    (value);
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lower-case region in front of the parameter list of a class with a primary constructor is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    public async Task VerifyLowercaseRegionInFrontOfParameterListOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Service
                                    {|#0:#region lower|}
                                    #endregion
                                    (int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix and Fix All capitalize the other names of a type and leave the name of its base type
    /// unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-006")]
    [Requirement("RH7302-004")]
    public async Task CodeFixAndFixAllLeaveAPrescribedNameUnchanged()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                    #region myBase

                                    public override void M()
                                    {
                                    }

                                    #endregion // myBase

                                    {|RH7302:#region fields|}

                                    int _a;

                                    #endregion // fields

                                    {|RH7302:#region values|}

                                    int _b;

                                    #endregion // values
                                }
                                """;

        const string fixedData = """
                                 class myBase
                                 {
                                     public virtual void M()
                                     {
                                     }
                                 }

                                 class C : myBase
                                 {
                                     #region myBase

                                     public override void M()
                                     {
                                     }

                                     #endregion // myBase

                                     #region Fields

                                     int _a;

                                     #endregion // Fields

                                     #region Values

                                     int _b;

                                     #endregion // Values
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a description that starts with a lower-case letter is reported whatever whitespace stands behind the <c>#</c>,
    /// between members, in an element body, and in an excluded branch, and that a tab there withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-001")]
    [Requirement("RH7302-003")]
    [Requirement("SHARED-REGDESC-001")]
    [Requirement("SHARED-FIX-015")]
    public async Task ALowerCaseDescriptionBehindWhitespaceBehindTheHashIsReported()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7302:# region values|}

                                    int _a;

                                    # endregion // values

                                    {|RH7302:#→region   members|}

                                    int _b;

                                    #endregion // members

                                    void M()
                                    {
                                        {|RH7302:#   region local|}
                                        var a = 1;
                                        # endregion
                                    }

                                #if false
                                    {|RH7302:# region test|}

                                    #endregion
                                #endif
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a description that starts with an upper-case letter or with a character that has no upper-case form, and a
    /// region without a description, are not reported whatever whitespace stands behind the <c>#</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-002")]
    [Requirement("SHARED-REGDESC-001")]
    public async Task SpecExampleOtherFirstCharactersBehindWhitespaceBehindTheHashAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region   Fields

                                    int _a;

                                    #endregion // fields

                                    #region 1st fields

                                    int _b;

                                    #endregion // 1st fields

                                    #region _private

                                    int _c;

                                    #endregion // _private

                                    #region

                                    int _d;

                                    #endregion

                                    # region Properties

                                    int P { get; }

                                    # endregion // Properties

                                    #  region 2nd fields

                                    int _e;

                                    # endregion

                                    # region

                                    int _f;

                                    # endregion

                                    #→region Methods
                                    # endregion

                                    #  region   Events
                                    #endregion

                                    # region // values
                                    # endregion
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that the fix capitalizes the first letter and keeps the whitespace behind the <c>#</c> and in front of the
    /// description, and that its result is not reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH7302-004")]
    public async Task SpecExampleTheFixKeepsTheWhitespaceBehindTheHash(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH7302:#region   äpfel und birnen|}

                                  int _a;

                                  #endregion

                                  {|RH7302:#  region members|}

                                  int _b;

                                  #  endregion
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       #region   Äpfel und birnen

                                       int _a;

                                       #endregion

                                       #  region Members

                                       int _b;

                                       #  endregion
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix renames the end directive that repeats the name, keeping the whitespace behind the <c>#</c> of both
    /// directives, where only one of the two holds some as well, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH7302-005")]
    public async Task SpecExampleTheFixKeepsTheWhitespaceBehindTheHashOfTheEndRegion(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH7302:#region members|}
                                  #endregion // members

                                  {|RH7302:#region values|}
                                  #endregion values

                                  {|RH7302:#region helpers|}
                                  #endregion // other

                                  {|RH7302:# region events|}
                                  #  endregion // events

                                  {|RH7302:# region values|}
                                  #endregion // values

                                  {|RH7302:#region fields|}
                                  #   endregion   //   fields
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       #region Members
                                       #endregion // Members

                                       #region Values
                                       #endregion Values

                                       #region Helpers
                                       #endregion // other

                                       # region Events
                                       #  endregion // Events

                                       # region Values
                                       #endregion // Values

                                       #region Fields
                                       #   endregion   //   Fields
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a description that starts with <c>//</c> starts with a character that has no upper-case form, so the
    /// lower-case letter behind the slashes is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-002")]
    public async Task LowerCaseLetterBehindSlashesOfTheDescriptionIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region // fields

                                    int _a;

                                    #endregion // // fields
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the spec example: a region name that starts with a lower-case letter in the uncompiled code of a file with an
    /// <c>@"</c> there is reported, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedOnADirectiveLineNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  {|RH7302:#region fields|}
                                  string _s = @"C:\temp";
                                  #endregion // fields
                              #endif

                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for a region name that starts with a lower-case letter that is text of a string in the build
    /// that compiles the branch, also where a tab, which is not reported there, stands on the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedOnADirectiveLineInsideAStringOfAnotherBuild(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              {|RH7302:#region na→me|}
                              x
                              #endregion // na→me
                              ";
                              #endif

                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that the opening of a string withholds the fix in the uncompiled branch only: the fix, also as Fix All, corrects
    /// the directive in compiled code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixAllCorrectsTheCompiledDirectiveAndKeepsTheOneNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  {|RH7302:#region fields|}
                                  string _s = @"C:\temp";
                                  #endregion // fields
                              #endif

                                  {|RH7302:#region more|}
                                  int _a;
                                  #endregion // more
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       {|RH7302:#region fields|}
                                       string _s = @"C:\temp";
                                       #endregion // fields
                                   #endif

                                       #region More
                                       int _a;
                                       #endregion // More
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static test =>
                            {
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                            });
    }

    /// <summary>
    /// Verifies the other side: a regular string is no opening, so the directive in the uncompiled branch is corrected as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedOnADirectiveLineOfAnUncompiledBranchNextToARegularString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  {|RH7302:#region fields|}
                                  string _s = "C";
                                  #endregion // fields
                              #endif

                                  {|RH7302:#region more|}
                                  int _a;
                                  #endregion // more
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       #region Fields
                                       string _s = "C";
                                       #endregion // Fields
                                   #endif

                                       #region More
                                       int _a;
                                       #endregion // More
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class RH7302
                                {
                                    {|#0:#region members|}
                                    internal bool Method()
                                    {
                                        var value = true;
                                        return value;
                                    }
                                    #endregion // members

                                    {|#1:#region helpers|}
                                    internal bool Helper()
                                    {
                                        var value = true;
                                        return value;
                                    }
                                    #endregion // helpers
                                }
                                """;
        const string fixedData = """
                                 internal class RH7302
                                 {
                                     #region Members
                                     internal bool Method()
                                     {
                                         var value = true;
                                         return value;
                                     }
                                     #endregion // Members

                                     #region Helpers
                                     internal bool Helper()
                                     {
                                         var value = true;
                                         return value;
                                     }
                                     #endregion // Helpers
                                 }
                                 """;

        // Two lowercase regions sit back to back in the same type; each fix only capitalizes its own
        // #region/#endregion pair, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}