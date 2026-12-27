using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7309RegionsShouldFollowCategoryOrderAnalyzer"/> and <see cref="RH7309RegionsShouldFollowCategoryOrderCodeFixProvider"/> on types with region
/// directives that belong to no region of the type
/// </summary>
[TestClass]
public class RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests : BatchCodeFixTestsBase<RH7309RegionsShouldFollowCategoryOrderAnalyzer, RH7309RegionsShouldFollowCategoryOrderCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the region order is reported, and no fix is offered, when a region directive between the two regions has its
    /// partner outside the code between them, so the region would enclose other members after the move
    /// </summary>
    /// <param name="above">Lines above the type</param>
    /// <param name="header">Lines between the head of the type and its opening brace</param>
    /// <param name="before">Lines in front of the first region</param>
    /// <param name="between">Lines between the two regions</param>
    /// <param name="after">Lines behind the second region</param>
    /// <param name="behind">Lines behind the type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "#region Rest\n", "", "    #endregion\n\n", "", "", DisplayName = "#endregion of a region that starts in the header")]
    [DataRow("", "", "    int A() =>\n        #region Rest\n        1;\n\n    int B() => 2;\n\n", "    #endregion\n\n", "", "", DisplayName = "#endregion of a region that starts in an earlier expression body")]
    [DataRow("", "", "    void A()\n    {\n        #region Rest\n    }\n\n", "    #endregion\n\n", "", "", DisplayName = "#endregion of a region that starts in an earlier block body")]
    [DataRow("", "", "    class D\n    {\n        #region Rest\n\n        int _x;\n    }\n\n", "    #endregion\n\n", "", "", DisplayName = "#endregion of a region that starts among the members of an earlier nested type")]
    [DataRow("#region Rest\n", "", "", "    #endregion\n\n", "", "", DisplayName = "#endregion of a region that starts above the type")]
    [DataRow("", "", "", "    #region Rest\n\n", "\n    void A()\n    {\n        #endregion\n    }\n", "", DisplayName = "#region that ends in a later block body")]
    [DataRow("", "", "", "    #region Rest\n\n", "\n    int A() =>\n        #endregion\n        1;\n", "", DisplayName = "#region that ends in a later expression body")]
    [DataRow("", "", "", "    #region Rest\n\n", "", "\n#endregion", DisplayName = "#region that ends behind the type")]
    [DataRow("", "", "", "    int A() =>\n        #region Rest\n        1;\n\n", "\n    #endregion\n", "", DisplayName = "#region in an expression body between the regions that ends behind the second one")]
    [DataRow("", "", "", "    void A()\n    {\n        #region Rest\n    }\n\n", "\n    #endregion\n", "", DisplayName = "#region in a block body between the regions that ends behind the second one")]
    [Requirement("RH7309-005")]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task NoCodeFixWhenTheBlocksWouldMoveAcrossARegionDirectiveWhosePartnerStandsElsewhere(string above,
                                                                                                       string header,
                                                                                                       string before,
                                                                                                       string between,
                                                                                                       string after,
                                                                                                       string behind)
    {
        var source = $$"""
                       {{above}}class C : System.IDisposable
                       {{header}}{
                       {{before}}    #region IDisposable

                           public void Dispose()
                           {
                           }

                           #endregion

                       {{between}}    {|RH7309:#region Methods|}

                           public void M()
                           {
                           }

                           #endregion
                       {{after}}}{{behind}}
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies the specification example: a region that lies wholly inside a member between the two regions stays there with the
    /// member while the regions are swapped
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7309-005")]
    [Requirement("RH7309-004")]
    public async Task CodeFixReordersTheRegionsAroundAMemberThatHoldsAWholeRegion(string endOfLine)
    {
        const string testData = """
                                class C : System.IDisposable
                                {
                                    #region IDisposable

                                    public void Dispose()
                                    {
                                    }

                                    #endregion

                                    int A() =>
                                        #region Value
                                        1
                                        #endregion
                                        ;

                                    {|RH7309:#region Methods|}

                                    public void M()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        const string fixedData = """
                                 class C : System.IDisposable
                                 {
                                     #region Methods

                                     public void M()
                                     {
                                     }

                                     #endregion

                                     int A() =>
                                         #region Value
                                         1
                                         #endregion
                                         ;

                                     #region IDisposable

                                     public void Dispose()
                                     {
                                     }

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a region that starts in a member between the two regions and ends directly behind it lies wholly between them,
    /// so the fix swaps the regions around it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7309-005")]
    [Requirement("RH7309-004")]
    [Requirement("SHARED-TYPEREGION-007")]
    public async Task CodeFixReordersTheRegionsAroundARegionThatEndsDirectlyBehindItsMember(string endOfLine)
    {
        const string testData = """
                                class C : System.IDisposable
                                {
                                    #region IDisposable

                                    public void Dispose()
                                    {
                                    }

                                    #endregion

                                    int A() =>
                                        #region Value
                                        1;
                                        #endregion

                                    {|RH7309:#region Methods|}

                                    public void M()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        const string fixedData = """
                                 class C : System.IDisposable
                                 {
                                     #region Methods

                                     public void M()
                                     {
                                     }

                                     #endregion

                                     int A() =>
                                         #region Value
                                         1;
                                         #endregion

                                     #region IDisposable

                                     public void Dispose()
                                     {
                                     }

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a region that starts in a member in front of the first region and ends behind the last one encloses the same
    /// members after the reorder, so the fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7309-005")]
    [Requirement("RH7309-004")]
    public async Task CodeFixReordersTheRegionsInsideARegionThatEnclosesThemAll(string endOfLine)
    {
        const string testData = """
                                class C : System.IDisposable
                                {
                                    void A()
                                    {
                                        #region Rest
                                    }

                                    #region IDisposable

                                    public void Dispose()
                                    {
                                    }

                                    #endregion

                                    {|RH7309:#region Methods|}

                                    public void M()
                                    {
                                    }

                                    #endregion

                                    #endregion
                                }
                                """;

        const string fixedData = """
                                 class C : System.IDisposable
                                 {
                                     void A()
                                     {
                                         #region Rest
                                     }

                                     #region Methods

                                     public void M()
                                     {
                                     }

                                     #endregion

                                     #region IDisposable

                                     public void Dispose()
                                     {
                                     }

                                     #endregion

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a region that starts in the header and ends in front of the first region of the type is no region of the type, so
    /// the fix reorders the regions behind it and leaves both of its directives and the opening brace in place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7309-005")]
    [Requirement("RH7309-004")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task CodeFixReordersTheRegionsBehindTheEndOfARegionThatStartsInTheHeader(string endOfLine)
    {
        const string testData = """
                                interface IFoo
                                {
                                    void N();
                                }

                                class B
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : B, IFoo
                                #region IFoo
                                {
                                    public void N()
                                    {
                                    }

                                    #endregion

                                    #region B

                                    public override void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7309:#region Fields|}

                                    int _a;

                                    #endregion
                                }
                                """;

        const string fixedData = """
                                 interface IFoo
                                 {
                                     void N();
                                 }

                                 class B
                                 {
                                     public virtual void M()
                                     {
                                     }
                                 }

                                 class C : B, IFoo
                                 #region IFoo
                                 {
                                     public void N()
                                     {
                                     }

                                     #endregion

                                     #region Fields

                                     int _a;

                                     #endregion

                                     #region B

                                     public override void M()
                                     {
                                     }

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a region that starts in the header and ends in the body behind the last region of the type is no region of the
    /// type, so the fix reorders the regions inside it and leaves both of its directives and the opening brace in place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7309-005")]
    [Requirement("RH7309-004")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task CodeFixReordersTheRegionsInsideARegionThatStartsInTheHeaderAndEndsBehindThemAll(string endOfLine)
    {
        const string testData = """
                                interface IFoo
                                {
                                    void N();
                                }

                                class B
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : B, IFoo
                                #region IFoo
                                {
                                    public void N()
                                    {
                                    }

                                    #region B

                                    public override void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7309:#region Fields|}

                                    int _a;

                                    #endregion

                                    #endregion
                                }
                                """;

        const string fixedData = """
                                 interface IFoo
                                 {
                                     void N();
                                 }

                                 class B
                                 {
                                     public virtual void M()
                                     {
                                     }
                                 }

                                 class C : B, IFoo
                                 #region IFoo
                                 {
                                     public void N()
                                     {
                                     }

                                     #region Fields

                                     int _a;

                                     #endregion

                                     #region B

                                     public override void M()
                                     {
                                     }

                                     #endregion

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an <c>#endregion</c> with its partner elsewhere withholds the fix between any two consecutive regions, also
    /// where only the regions behind it change places
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7309-005")]
    public async Task NoCodeFixForALoneRegionDirectiveBetweenTwoRegionsThatNoRegionIsMovedAcross()
    {
        const string source = """
                              class C : System.IDisposable
                              #region Body
                              {
                                  #region Methods

                                  public void M()
                                  {
                                  }

                                  #endregion

                                  #endregion

                                  #region IDisposable

                                  public void Dispose()
                                  {
                                  }

                                  #endregion

                                  {|RH7309:#region Others|}

                                  public void O()
                                  {
                                  }

                                  #endregion
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that regions inside collection expressions are not regions of the type, so their order is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    [Requirement("RH7309-002")]
    public async Task RegionsInsideInitializersAreNoRegionsOfTheType()
    {
        const string testData = """
                                using System;

                                class C : IDisposable
                                {
                                    int[] _a =
                                    [
                                        #region IDisposable
                                        1,
                                        #endregion
                                        #region First
                                        2
                                        #endregion
                                    ];

                                    int[] _b =
                                    [
                                        #region First
                                        3
                                        #endregion
                                    ];

                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts in the header of a type and ends between two of its regions is left out as a pair, so the
    /// regions behind it follow the interface region in front of it and are reported, without a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    [Requirement("RH7309-001")]
    [Requirement("RH7309-005")]
    public async Task RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared()
    {
        const string source = """
                              class C : System.IDisposable
                              #region Body
                              {
                                  #region IDisposable

                                  public void Dispose()
                                  {
                                  }

                                  #endregion

                                  #endregion

                                  {|RH7309:#region Methods|}

                                  public void M()
                                  {
                                  }

                                  #endregion

                                  {|RH7309:#region Methods|}

                                  private int _a;

                                  #endregion
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example: an interface region that starts in the header of the type does not count, so the region
    /// behind it follows no interface region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionBehindAnInterfaceRegionThatStartsInTheHeaderIsNotReported()
    {
        const string testData = """
                                class C : System.IDisposable
                                #region IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }

                                    #endregion

                                    #region Methods

                                    public void M()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C : System.IDisposable
                                #region Body
                                {
                                    #region IDisposable

                                    public void Dispose()
                                    {
                                    }

                                    #endregion

                                    {|#0:#region Methods|}

                                    public void M()
                                    {
                                    }

                                    #endregion

                                    {|#1:#region Methods|}

                                    private int _a;

                                    #endregion
                                }
                                #endregion
                                """;

        const string fixedData = """
                                 class C : System.IDisposable
                                 #region Body
                                 {
                                     #region Methods

                                     public void M()
                                     {
                                     }

                                     #endregion

                                     #region Methods

                                     private int _a;

                                     #endregion

                                     #region IDisposable

                                     public void Dispose()
                                     {
                                     }

                                     #endregion
                                 }
                                 #endregion
                                 """;

        // A region that starts in the header and ends behind the type encloses every region of the type, so all three are its
        // top-level regions, and one application of the fix corrects both diagnostics
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7309RegionsShouldFollowCategoryOrderAnalyzer.DiagnosticId,
                                              string.Format(MessageFormat, "Methods"),
                                              2));
    }

    #endregion // BatchCodeFixTestsBase
}