using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

using Bunit;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the download of the .NET type information: when it starts, what the page shows while it runs, and what
/// happens when it fails
/// </summary>
[TestClass]
public class ComplexityDownloadTests
{
    #region Constants

    /// <summary>
    /// The first PLAY-021 example without the method that is not marked, so that every member is marked
    /// </summary>
    private const string AllMarkedSource = """
                                           using System.CodeDom.Compiler;

                                           class C
                                           {
                                               [GeneratedCode("tool", "1.0")]
                                               int First(int value)
                                               {
                                                   return value > 0 ? 1 : 0;
                                               }
                                           }
                                           """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that the page requests nothing before the checkbox is ticked, asks only its own site, and requests nothing twice:
    /// not while the download runs, nor after it, when the checkbox is ticked again or another code is formatted
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-023")]
    public void TypeInformationIsDownloadedOnceAtTheFirstTick()
    {
        using (var page = new ComplexityPage())
        {
            page.Format(ComplexitySamples.Sum);

            Assert.IsEmpty(page.Site.Requests, "Nothing may be downloaded before the first tick.");

            page.Site.Hold();
            page.Tick();
            page.WaitForRequestAfter(0);
            page.Untick();
            page.Tick();
            page.Format(ComplexitySamples.Marked);
            page.Site.Release();
            page.WaitForDownload();

            Assert.AreEqual(ComplexitySamples.MarkedNotes, page.GetNotes());

            var requests = page.Site.Requests;

            page.Untick();
            page.Tick();
            page.Format(ComplexitySamples.Types);

            Assert.IsNotEmpty(page.GetRows());
            Assert.HasCount(requests.Count, page.Site.Requests, "Nothing may be downloaded again.");
            Assert.HasCount(requests.Count, requests.Distinct().ToList(), "Nothing may be downloaded twice.");
            Assert.IsTrue(requests.All(PlaygroundSite.Address.IsBaseOf),
                          $"The page must ask only its own site: {string.Join(", ", requests.Take(3))}");
        }
    }

    /// <summary>
    /// Verifies the specification example: while the download runs, the page shows the line and no notes, and formats as usual;
    /// then the notes of the output shown by then appear without a further action, and the line stays until they do
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-023")]
    public void SpecExamplePageStaysUsableDuringTheDownload()
    {
        using (var page = new ComplexityPage())
        {
            page.Site.Hold();
            page.Format(ComplexitySamples.Sum);
            page.Tick();

            Assert.AreEqual(ComplexityPage.LoadingLine, page.Line);
            Assert.IsEmpty(page.GetRows());

            page.Format("class C{int M(){return 1;}}");

            Assert.AreEqual("class C\n{\n    int M()\n    {\n        return 1;\n    }\n}", page.Output);
            Assert.AreEqual(ComplexityPage.LoadingLine, page.Line);
            Assert.IsEmpty(page.GetRows());

            var states = new List<string>();

            page.Page.OnMarkupUpdated += (_, _) =>
                                         {
                                             lock (states)
                                             {
                                                 states.Add($"{page.Line}|{string.Join(",", page.GetNoteTexts())}");
                                             }
                                         };

            page.Site.Release();
            page.WaitForDownload();
            PlaygroundMarkup.Settle(page.Page);

            Assert.AreEqual("M: total 0 |     int M()", page.GetNotes());
            Assert.AreEqual(string.Empty, page.Line);

            lock (states)
            {
                Assert.IsNotEmpty(states);
                Assert.DoesNotContain("|", states, "The line must stay until the notes appear.");
            }
        }
    }

    /// <summary>
    /// Verifies that unticking the checkbox during the download removes the line, that the end of the download then shows nothing,
    /// and that ticking it again shows the notes at once
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-016")]
    [Requirement("PLAY-023")]
    public void DownloadThatEndsAfterUntickingShowsNothing()
    {
        using (var page = new ComplexityPage())
        {
            page.Site.Hold();
            page.Tick();
            page.WaitForRequestAfter(0);
            page.Untick();

            Assert.AreEqual(string.Empty, page.Line);

            page.Tick();

            Assert.AreEqual(ComplexityPage.LoadingLine, page.Line);

            page.Untick();
            page.Site.Release();
            page.WaitForAnswers();

            Assert.AreEqual(string.Empty, page.Line);
            Assert.IsEmpty(page.GetRows());

            page.Tick();
            page.WaitForDownload();

            Assert.AreEqual("Add: total 0 |     public int Add(int a, int b)", page.GetNotes());
        }
    }

    /// <summary>
    /// Verifies the specification example: when one request fails, the page shows the line about the failure instead of the first
    /// one and no notes; unticking the checkbox removes it, and ticking it again starts the download again, which then succeeds
    /// </summary>
    /// <param name="failure">What happens to the request: a status code, or <c>0</c> for a broken connection</param>
    [TestMethod]
    [Requirement("PLAY-023")]
    [DataRow(503, DisplayName = "server error")]
    [DataRow(404, DisplayName = "not found")]
    [DataRow(0, DisplayName = "broken connection")]
    public void SpecExampleFailedDownloadIsStartedAgainByTheNextTick(int failure)
    {
        using (var page = new ComplexityPage())
        {
            FailNextRequest(page, failure);
            page.Tick();
            page.WaitForLine(ComplexityPage.FailedLine);

            Assert.IsEmpty(page.GetRows());

            page.Untick();

            Assert.AreEqual(string.Empty, page.Line);

            var count = page.Site.Requests.Count;

            page.Site.Hold();
            page.Tick();

            Assert.AreEqual(ComplexityPage.LoadingLine, page.Line);

            page.WaitForRequestAfter(count);
            page.Site.Release();
            page.WaitForDownload();

            Assert.AreEqual("Add: total 0 |     public int Add(int a, int b)", page.GetNotes());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies the specification example's table: while the download runs and after it failed, input without a reliable score
    /// shows its message box alone, code without a member to score only the line that says so, and code whose members may be
    /// scored the line about the download, below the message box when there is one
    /// </summary>
    /// <param name="source">The input</param>
    /// <param name="line">The line; <see langword="null"/> for the one about the download</param>
    /// <param name="message">Whether the message box is shown</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [Requirement("PLAY-023")]
    [DataRow("public class Sample{ int x }", "", true, DisplayName = "syntax error")]
    [DataRow("// <auto-generated/>\npublic class Sample{public int Add(int a,int b){return a+b;}}", "", true, DisplayName = "generated")]
    [DataRow(ComplexitySamples.NoMember, ComplexityPage.NoMemberLine, false, DisplayName = "no member to score")]
    [DataRow(AllMarkedSource, null, false, DisplayName = "every member marked")]
    [DataRow(ComplexitySamples.Unsupported, null, true, DisplayName = "unsupported syntax")]
    [DataRow("class C{int _x = 1;}", null, false, DisplayName = "initializer")]
    public void SpecExampleLinesWithoutTheTypeInformation(string source, string line, bool message)
    {
        using (var page = new ComplexityPage())
        {
            FailNextRequest(page, 503);
            page.Site.Hold();
            page.Tick();
            page.Format(source);

            AssertShown(line ?? ComplexityPage.LoadingLine);

            page.Format("class C{int M(){return 1;}}");

            Assert.AreEqual(ComplexityPage.LoadingLine, page.Line);

            page.Site.Release();
            page.WaitForLine(ComplexityPage.FailedLine);
            page.Format(source);

            AssertShown(line ?? ComplexityPage.FailedLine);

            void AssertShown(string expected)
            {
                Assert.AreEqual(expected, page.Line);
                Assert.IsEmpty(page.GetRows());
                Assert.HasCount(message ? 1 : 0, page.Page.FindAll(".playground-message"));
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: for code whose members are all marked, the line about the download is replaced by the
    /// one that no member is scored once the type information is there
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-021")]
    [Requirement("PLAY-023")]
    public void SpecExampleCodeWhoseMembersAreAllMarkedShowsTheDownloadFirst()
    {
        using (var page = new ComplexityPage())
        {
            page.Format(AllMarkedSource);
            page.Site.Hold();
            page.Tick();

            Assert.AreEqual(ComplexityPage.LoadingLine, page.Line);

            page.Site.Release();
            page.WaitForLine(ComplexityPage.NoMemberLine);

            Assert.IsEmpty(page.GetRows());
        }
    }

    /// <summary>
    /// Makes the page's next request fail
    /// </summary>
    /// <param name="page">The page</param>
    /// <param name="failure">The status code of the answer, or <c>0</c> for a broken connection</param>
    private static void FailNextRequest(ComplexityPage page, int failure)
    {
        page.Site.FailNextRequest(() => failure == 0
                                            ? throw new HttpRequestException("The connection was closed.")
                                            : new HttpResponseMessage((HttpStatusCode)failure)
                                              {
                                                  Content = new StringContent("Failure")
                                              });
    }

    #endregion // Methods
}