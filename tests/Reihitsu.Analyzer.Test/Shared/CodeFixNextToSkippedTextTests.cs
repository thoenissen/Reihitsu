using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Test methods for the shared rule that no code fix is offered for a diagnostic in trivia that holds text the parser skips
/// </summary>
[TestClass]
public class CodeFixNextToSkippedTextTests
{
    #region Tests

    /// <summary>
    /// Verifies that no fix is offered for a <c>///</c> comment in front of a stray parenthesis, whose error the malformed reference hides
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH8401-004")]
    public async Task TripleSlashCommentInFrontOfSkippedTextHasNoFix()
    {
        const string source = """
                              {|withheld:///|} <see cref="A B"/>
                              )
                              using System;

                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a comment behind code and in front of a stray parenthesis, with or without an unknown <c>#pragma</c> elsewhere, between declarations and between statements
    /// </summary>
    /// <param name="source">Source text with markup for every diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH5104-004")]
    [DataRow("using System;\nnamespace N; {|withheld:/** <see cref=\"A B\"/> */|} )\nclass C;", DisplayName = "Between declarations")]
    [DataRow("#pragma foo\nusing System;\nnamespace N; {|withheld:/** <see cref=\"A B\"/> */|} )\nclass C;", DisplayName = "Behind an unknown pragma")]
    [DataRow("class C\n{\n    void M(int a)\n    {\n        a++; {|withheld:/** <see cref=\"A B\"/> */|} )\n        a++;\n    }\n}", DisplayName = "Between statements")]
    public async Task CommentOnTheLineOfSkippedTextHasNoFix(string source)
    {
        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a <c>///</c> comment in front of skipped text, whatever token in front holds both
    /// </summary>
    /// <param name="source">Source text with markup for every diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH8401-004")]
    [DataRow("class C;\n{|withheld:///|} <see cref=\"A B\"/>\n)\nclass D;", DisplayName = "Between declarations")]
    [DataRow("class C\n{\n    void M(int a)\n    {\n        a++;\n        {|withheld:///|} <see cref=\"A B\"/>\n        {|withheld:///|} x\n        ) ]\n        a++;\n    }\n}", DisplayName = "Two lines and two skipped tokens between statements")]
    [DataRow("enum E\n{\n    A,\n    {|withheld:///|} <see cref=\"A B\"/>\n    )\n    B\n}", DisplayName = "Enum")]
    [DataRow("class C\n{\n    int P\n    {\n        get;\n        {|withheld:///|} <see cref=\"A B\"/>\n        )\n        set;\n    }\n}", DisplayName = "Accessor list")]
    [DataRow("[System.Serializable,\n{|withheld:///|} <see cref=\"A B\"/>\n)\nSystem.Obsolete]\nclass C;", DisplayName = "Attribute list")]
    [DataRow("class C\n{\n    int[] a =\n    {\n        1,\n        {|withheld:///|} <see cref=\"A B\"/>\n        )\n        2\n    };\n}", DisplayName = "Initializer")]
    [DataRow("class C;\n{|withheld:///|} <see cref=\"A B\"/>\n)", DisplayName = "End of the file")]
    public async Task TripleSlashCommentInFrontOfSkippedTextHasNoFixInEveryPlace(string source)
    {
        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a <c>&lt;returns&gt;</c> element next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH8107-006")]
    public async Task ElementOfAMemberWithoutAReturnValueHasNoFix()
    {
        const string source = """
                              /// {|withheld:<returns><see cref="A B"/></returns>|}
                              )
                              delegate void D(int q);
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8107VoidReturnValueMustNotBeDocumentedAnalyzer, RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a <c>&lt;value&gt;</c> element next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH8202-003")]
    public async Task ValueElementHasNoFix()
    {
        const string source = """
                              /// {|withheld:<value><see cref="A B"/></value>|}
                              )
                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8202ValueTagMustNotBeUsedAnalyzer, RH8202ValueTagMustNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a <c>&lt;placeholder&gt;</c> element next to skipped text, although its result compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH8204-003")]
    public async Task PlaceholderElementHasNoFix()
    {
        const string source = """
                              #pragma foo
                              /// {|withheld:<placeholder>a</placeholder>|}
                              )
                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8204DoNotUsePlaceholderElementsAnalyzer, RH8204DoNotUsePlaceholderElementsCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a tag whose casing makes the comment malformed next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task TagInDifferentCasingHasNoFix()
    {
        const string source = """
                              /// <{|withheld:Summary|}>a</summary>
                              )
                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer, RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for malformed content behind a closing tag next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task ContentBehindAClosingTagHasNoFix()
    {
        const string source = """
                              /// <summary>a</summary> {|withheld:</b>|}
                              )
                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer, RH8308NoContentShouldAppearAfterClosingXmlTagsCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a blank line that splits a documentation comment next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task BlankLineInDocumentationHasNoFix()
    {
        const string source = """
                              /// <summary>
                              {|withheld:
                              |}/// a
                              /// </summary>
                              )
                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer, RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a blank line behind an opening brace that splits a documentation comment next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task BlankLineBehindAnOpeningBraceHasNoFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  { /// <summary>
                              {|withheld:
                              |}        /// </summary>
                                      )
                                      a++;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer, RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a blank line behind an opening brace that keeps a directive behind a comment valid, when text the parser skips follows
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task BlankLineThatKeepsADirectiveValidHasNoFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  { /** a */ /* b */ /// c
                              {|withheld:
                              |}#pragma foo
                                      )
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer, RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for an empty comment between two halves of a documentation comment next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH3201-005")]
    public async Task EmptyCommentHasNoFix()
    {
        const string source = """
                              enum F { /// <summary>
                              {|withheld://|}
                              /// a
                              /// </summary>
                              )
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH3201CommentsMustContainTextAnalyzer, RH3201CommentsMustContainTextCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for an empty region between two halves of a documentation comment next to skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task EmptyRegionHasNoFix()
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
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7310EmptyRegionsShouldBeRemovedAnalyzer, RH7310EmptyRegionsShouldBeRemovedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for either directive of a region whose <c>#region</c> stands next to skipped text, also not for the <c>#endregion</c> in the trivia of another token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-021")]
    public async Task RegionWithItsStartNextToSkippedTextHasNoFix()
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
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for either directive of a region whose <c>#endregion</c> stands next to skipped text, also not for the <c>#region</c> in the trivia of another token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task RegionWithItsEndNextToSkippedTextHasNoFix()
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
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for a comment that touches code next to skipped text, although the result would compile
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    [Requirement("RH6025-004")]
    public async Task HarmlessFixNextToSkippedTextIsWithheld()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;{|withheld:/* c */|}
                              #pragma foo
                                      )
                                      a++;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that the fix for tabs is withheld next to skipped text like every other one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task TabNextToSkippedTextHasNoFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;{|withheld:→|}// c
                              #pragma foo
                                      )
                                      a++;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH5601UseTabsCorrectlyAnalyzer, RH5601UseTabsCorrectlyCodeFixProvider>(source.Replace("→",
                                                                                                                                                       "\t"));
    }

    /// <summary>
    /// Verifies that the place of the text decides, not whether the compiler reports an error about it: no fix is offered where the error is visible in every mode
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task WellFormedCommentNextToSkippedTextHasNoFix()
    {
        const string source = """
                              {|withheld:///|} a
                              )
                              using System;

                              class C;
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source,
                                                                                                                                                                                                                  compiles: false);
    }

    /// <summary>
    /// Verifies that no fix is offered for an ordinary comment behind code and in front of a stray parenthesis, whose error is visible
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task OrdinaryCommentInFrontOfSkippedTextHasNoFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|withheld:/* c */|} )
                                      a++;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>(source,
                                                                                                                                                                compiles: false);
    }

    /// <summary>
    /// Verifies that skipped text in front of the reported position counts like text behind it
    /// </summary>
    /// <param name="source">Source text with markup for every diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    [DataRow("#pragma foo\n)\n{|withheld:///|} <see cref=\"A B\"/>\nusing System;\n\nclass C;", DisplayName = "In front of the first token")]
    [DataRow("class C\n{\n    void M(int a)\n    {\n        a++;\n#pragma foo\n        )\n        {|withheld:///|} <see cref=\"A B\"/>\n        )\n        a++;\n    }\n}", DisplayName = "Between two skipped tokens")]
    public async Task CommentBehindSkippedTextInTheSameTriviaHasNoFix(string source)
    {
        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that whitespace behind the text on its line, which the parser attaches to the skipped token itself, lies in the trivia that holds the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task WhitespaceBehindSkippedTextOnItsLineHasNoFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;
                              #pragma foo
                                      ){|withheld: |}
                                      a++;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH5602CodeMustNotContainTrailingWhitespaceAnalyzer, RH5602CodeMustNotContainTrailingWhitespaceCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that a stray character on the line of a directive or in a comment is no skipped text, and that skipped text in the trivia of the token in front does not withhold the fix, neither alone nor in a Fix All
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task SkippedTextInTheTriviaOfAnotherTokenDoesNotWithholdTheFix()
    {
        const string source = """
                              {|offered:///|} <see cref="A B"/>
                              #pragma foo )
                              // )
                              using System;

                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;
                              #pragma foo
                                      )
                                      {|offered:///|} <see cref="A C"/>
                                      a++;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   // <see cref="A B"/>
                                   #pragma foo )
                                   // )
                                   using System;

                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++;
                                   #pragma foo
                                           )
                                           // <see cref="A C"/>
                                           a++;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source,
                                                                                                                                                                                                            fixedSource);
    }

    /// <summary>
    /// Verifies that a malformed comment keeps its fix when the skipped text stands in the leading trivia of the first token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task CommentWithoutSkippedTextKeepsItsFix()
    {
        const string source = """
                              #pragma foo
                              )
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;
                                      {|offered:///|} <see cref="A C"/>
                                      a++;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   #pragma foo
                                   )
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++;
                                           // <see cref="A C"/>
                                           a++;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source,
                                                                                                                                                                                                            fixedSource);
    }

    /// <summary>
    /// Verifies that skipped text in the trailing trivia of a token does not withhold the fix of a comment in its leading trivia
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task SkippedTextInTheTrailingTriviaDoesNotWithholdAFixInTheLeadingTrivia()
    {
        const string source = """
                              class C
                              {
                                  int a;
                                  {|offered:///|} <see cref="A C"/>
                              }
                              #pragma foo
                              )
                              class D;
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int a;
                                       // <see cref="A C"/>
                                   }
                                   #pragma foo
                                   )
                                   class D;
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(source,
                                                                                                                                                                                                            fixedSource);
    }

    /// <summary>
    /// Verifies that skipped text in the leading trivia of a token does not withhold the fix of a comment in its trailing trivia
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task SkippedTextInTheLeadingTriviaDoesNotWithholdAFixInTheTrailingTrivia()
    {
        const string source = """
                              #pragma foo
                              )
                              using{|offered:/* c */|} System;

                              class C;
                              """;
        const string fixedSource = """
                                   #pragma foo
                                   )
                                   using /* c */ System;

                                   class C;
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>(source,
                                                                                                                                                  fixedSource);
    }

    /// <summary>
    /// Verifies that the fix of a region is offered when skipped text stands between its directives but in the trivia of neither
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task SkippedTextInsideARegionDoesNotWithholdTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;

                                      {|offered:#region A|}

                                      a++;
                              #pragma foo
                                      )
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

                                           a++;
                                   #pragma foo
                                           )
                                           a++;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>(source,
                                                                                                                                                                fixedSource);
    }

    /// <summary>
    /// Verifies that the fix of a diagnostic on a token of the code is offered when skipped text stands in the same method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task DiagnosticOnATokenKeepsItsFix()
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      var {|offered:Value|} = a;
                              #pragma foo
                                      )
                                      return Value;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a)
                                       {
                                           var value = a;
                                   #pragma foo
                                           )
                                           return value;
                                       }
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH4115LocalVariableCasingAnalyzer, RH4115LocalVariableCasingCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH4115LocalVariableCasingAnalyzer, RH4115LocalVariableCasingCodeFixProvider>(source,
                                                                                                                                        fixedSource);
    }

    /// <summary>
    /// Verifies that the fix of a diagnostic on a token is offered when the skipped text stands in the trivia of that very token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-021")]
    public async Task DiagnosticOnATokenWhoseTriviaHoldsSkippedTextKeepsItsFix()
    {
        const string source = """
                              enum E
                              {
                                  {|offered:first|}
                              #pragma foo
                                  )
                              }
                              """;
        const string fixedSource = """
                                   enum E
                                   {
                                       First
                                   #pragma foo
                                       )
                                   }
                                   """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH4101EnumMemberCasingAnalyzer, RH4101EnumMemberCasingCodeFixProvider>(source);
        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH4101EnumMemberCasingAnalyzer, RH4101EnumMemberCasingCodeFixProvider>(source,
                                                                                                                                  fixedSource);
    }

    #endregion // Tests
}