using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies that the rules that check a written element check the elements of every documentation comment of a declaration
/// as if the comments were one
/// </summary>
[TestClass]
public class LaterDocumentationCommentTests : DocumentationRulesTestsBase
{
    #region Properties

    /// <summary>
    /// The rules that check a written element
    /// </summary>
    private static IEnumerable<string> WrittenElementRules => [
                                                                  "RH8102",
                                                                  "RH8103",
                                                                  "RH8104",
                                                                  "RH8106",
                                                                  "RH8107",
                                                                  "RH8109",
                                                                  "RH8110",
                                                                  "RH8111",
                                                                  "RH8201",
                                                                  "RH8202",
                                                                  "RH8306"
                                                              ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification example: the elements of a later comment are reported, and the elements are counted on from
    /// one comment to the next
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8102")]
    [DataRow("RH8103")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8107")]
    [DataRow("RH8110")]
    [DataRow("RH8111")]
    [DataRow("RH8202")]
    [Requirement("SHARED-DOC-027")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifySpecificationExampleElementsOfLaterCommentsAreChecked(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Adds
                                  /// </summary>

                                  /// {|RH8104:<param name="a"></param>|}
                                  /// {|RH8102:<param name="z">Second</param>|}
                                  /// {|RH8106:<returns></returns>|}
                                  public int Add(int a, int b) => a + b;

                                  /// <summary>
                                  /// Subtracts
                                  /// </summary>
                                  /// <param name="a">First</param>

                                  /// <param name="b">Second</param>
                                  /// <returns>Difference</returns>
                                  public int Subtract(int a, int b) => a - b;

                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// {|RH8103:<param>First</param>|}
                                  /// {|RH8111:<typeparam name="T"></typeparam>|}
                                  /// {|RH8110:<typeparam>Second</typeparam>|}
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  /// {|RH8202:<value>Value</value>|}
                                  public void Run<T>(int a)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for every rule that checks a written element whether it reports an element of a later comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrittenElementRules))]
    [Requirement("SHARED-DOC-027")]
    public async Task VerifyEveryRuleChecksTheElementsOfALaterComment(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class Service
                              {
                                  /// <summary>Adds</summary>

                                  /// {|RH8104:<param name="a"></param>|}
                                  /// {|RH8102:<param name="z">Z</param>|}
                                  /// {|RH8106:<returns></returns>|}
                                  public int Add(int a, int b) => a + b;

                                  /// <summary>Subtracts</summary>
                                  /// <param name="a">A</param>

                                  /// <param name="b">B</param>
                                  /// <returns>Difference</returns>
                                  public int Subtract(int a, int b) => a - b;

                                  /// <summary>Runs</summary>

                                  /// {|RH8111:<typeparam name="T"></typeparam>|}
                                  /// {|RH8110:<typeparam>Second</typeparam>|}
                                  /// {|RH8109:<typeparam name="X">X</typeparam>|}
                                  /// {|RH8103:<param>First</param>|}
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  /// {|RH8202:<value>Value</value>|}
                                  public void Run<T>(int a) { }

                                  /// <remarks>Fast</remarks>

                                  /// {|RH8306:<summary>Gets the size.</summary>|}
                                  public int Size { get; }

                                  /// <summary>Text</summary>

                                  /// <inheritdoc/>
                                  public override string ToString() => "";

                                  /// <summary>Text</summary>

                                  /// <remarks><inheritdoc/></remarks>
                                  public override int GetHashCode() => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that the position of a param or typeparam element counts on over three comments, whichever comment form they
    /// have, and that every comment is checked
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8102")]
    [DataRow("RH8107")]
    [DataRow("RH8109")]
    [Requirement("SHARED-DOC-027")]
    [Requirement("SHARED-DOC-015")]
    public async Task VerifyElementsAreCountedOnAcrossThreeComments(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class Service
                              {
                                  /// <typeparam name="T">First</typeparam>
                                  /// <param name="a">First</param>

                                  /// <typeparam name="U">Second</typeparam>
                                  /// <param name="b">Second</param>

                                  /// {|RH8109:<typeparam name="T">Third</typeparam>|}
                                  /// {|RH8102:<param name="a">Third</param>|}
                                  public void Run<T, U>(int a, int b) { }

                                  /** <typeparam name="T">First</typeparam> <param name="a">First</param> */
                                  /// {|RH8109:<typeparam name="T">Second</typeparam>|}
                                  /// {|RH8102:<param name="a">Second</param>|}
                                  /** <typeparam name="V">Third</typeparam> <param name="c">Third</param> */
                                  public void Stop<T, U, V>(int a, int b, int c) { }

                                  /// {|RH8107:<returns>First</returns>|}

                                  /// {|RH8107:<returns>Second</returns>|}

                                  /// {|RH8107:<returns>Third</returns>|}
                                  public void Close() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    #endregion // Tests
}