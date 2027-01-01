using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Test methods for a Fix All, at every scope, in a document in which some diagnostics stand in trivia that holds text the parser skips
/// </summary>
[TestClass]
public class FixAllNextToSkippedTextTests
{
    #region Tests

    /// <summary>
    /// Verifies that neither of two malformed comments in front of a stray parenthesis has a fix and that Fix All changes nothing, although each fix alone would leave the other comment to hide the error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task TwoCommentsInFrontOfSkippedTextAreNotChanged()
    {
        const string source = """
                              {|withheld:///|} <see cref="A B"/>

                              {|withheld:///|} <see cref="A C"/>
                              )
                              using System;

                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no single fix is offered for either of two malformed comments in front of a stray parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task SingleFixesOfTwoCommentsInFrontOfSkippedTextAreWithheld()
    {
        const string source = """
                              {|withheld:///|} <see cref="A B"/>

                              {|withheld:///|} <see cref="A C"/>
                              )
                              using System;

                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that Fix All over fixes registered one by one corrects the comment in another place and leaves the one next to the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task RegisteredFixesSkipTheCommentNextToSkippedText()
    {
        const string source = """
                              {|withheld:///|} <see cref="A B"/>
                              )
                              using System;

                              class C
                              {
                                  void M(int a)
                                  {
                                      {|offered:///|} <see cref="A C"/>
                                      a++;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <see cref="A B"/>
                                   )
                                   using System;

                                   class C
                                   {
                                       void M(int a)
                                       {
                                           // <see cref="A C"/>
                                           a++;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source,
                                                                                                                                                                                                            fixedSource);
    }

    /// <summary>
    /// Verifies that a Fix All that applies the fixes in document order corrects the element in another place and leaves the one next to the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task DocumentOrderFixesSkipTheElementNextToSkippedText()
    {
        const string source = """
                              #pragma foo
                              /// {|withheld:<placeholder>a</placeholder>|}
                              )
                              class C;

                              /// <summary>{|offered:<placeholder>b</placeholder>|}</summary>
                              class D;
                              """;
        const string fixedSource = """
                                   #pragma foo
                                   /// <placeholder>a</placeholder>
                                   )
                                   class C;

                                   /// <summary>b</summary>
                                   class D;
                                   """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8204DoNotUsePlaceholderElementsAnalyzer, RH8204DoNotUsePlaceholderElementsCodeFixProvider>(source,
                                                                                                                                                        fixedSource);
    }

    /// <summary>
    /// Verifies that the Fix All for tags, which registers no fixes, corrects the tag in another place and leaves the one next to the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task UnregisteredTagFixesSkipTheTagNextToSkippedText()
    {
        const string source = """
                              /// <{|withheld:Summary|}>a</summary>
                              )
                              class C;

                              /// <{|offered:Summary|}>b</summary>
                              class D;
                              """;
        const string fixedSource = """
                                   /// <Summary>a</summary>
                                   )
                                   class C;

                                   /// <summary>b</summary>
                                   class D;
                                   """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer, RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider>(source,
                                                                                                                                                                        fixedSource);
    }

    /// <summary>
    /// Verifies that the Fix All for tags changes nothing when its only diagnostic stands next to the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task UnregisteredTagFixAloneNextToSkippedTextIsNotApplied()
    {
        const string source = """
                              /// <{|withheld:Summary|}>a</summary>
                              )
                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer, RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that the Fix All for empty regions, which registers no fixes, removes the region in another place and leaves the one next to the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task UnregisteredEmptyRegionFixesSkipTheRegionNextToSkippedText()
    {
        const string source = """
                              enum E
                              {
                                  A,
                                  /// <summary>
                                  {|withheld:#region X|}

                                  #endregion
                                  /// </summary>
                                  )
                                  B
                              }

                              enum F
                              {
                                  A,

                                  {|offered:#region Y|}

                                  #endregion

                                  B
                              }
                              """;
        const string fixedSource = """
                                   enum E
                                   {
                                       A,
                                       /// <summary>
                                       #region X

                                       #endregion
                                       /// </summary>
                                       )
                                       B
                                   }

                                   enum F
                                   {
                                       A,

                                       B
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH7310EmptyRegionsShouldBeRemovedAnalyzer, RH7310EmptyRegionsShouldBeRemovedCodeFixProvider>(source,
                                                                                                                                                        fixedSource);
    }

    /// <summary>
    /// Verifies that the Fix All for regions inside elements, which registers no fixes, removes the region in another place and leaves the one whose <c>#region</c> stands next to the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task UnregisteredRegionFixesSkipTheRegionThatStartsNextToSkippedText()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;
                                      /// <summary>
                                      {|withheld:#region A|}
                                      /// </summary>
                                      )
                                      a++;
                                      {|withheld:#endregion|}
                                  }

                                  void N(int a)
                                  {
                                      a++;

                                      {|offered:#region B|}

                                      a++;

                                      {|offered:#endregion|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++;
                                           /// <summary>
                                           #region A
                                           /// </summary>
                                           )
                                           a++;
                                           #endregion
                                       }

                                       void N(int a)
                                       {
                                           a++;

                                           a++;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source,
                                                                                                                                                                fixedSource);
    }

    /// <summary>
    /// Verifies that a region whose <c>#endregion</c> stands next to the text keeps its directives and does not take the fix from another region of the document, neither alone nor in a Fix All
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task UnregisteredRegionFixesSkipTheRegionThatEndsNextToSkippedText()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      {|withheld:#region x|}
                                      a++;
                                      {|withheld:#endregion|}
                              #pragma foo
                                      )
                                      a++;
                                  }

                                  void N(int a)
                                  {
                                      a++;

                                      {|offered:#region B|}

                                      a++;

                                      {|offered:#endregion|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           #region x
                                           a++;
                                           #endregion
                                   #pragma foo
                                           )
                                           a++;
                                       }

                                       void N(int a)
                                       {
                                           a++;

                                           a++;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source,
                                                                                                                                                                fixedSource);
    }

    #endregion // Tests
}