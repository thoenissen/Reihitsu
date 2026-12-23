using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Performance;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.SelfHosting.Utilities;

namespace Reihitsu.Analyzer.Test.Performance;

/// <summary>
/// Test methods for <see cref="RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer"/>
/// </summary>
[TestClass]
public class RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzerTests : AnalyzerTestsBase<RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer>
{
    #region Methods

    /// <summary>
    /// Verifying that non-constant string concatenation chains are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    [Requirement("RH1003-004")]
    public async Task VerifyNonConstantStringConcatenationChainIsReported()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                internal class RH1003
                                {
                                    public string GetMessage(string userName, int userId, string role)
                                    {
                                        return {|#0:"User: " + userName + ", Id: " + userId + ", Role: " + role|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that compile-time constant string concatenation chains are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-002")]
    public async Task VerifyCompileTimeConstantStringConcatenationChainIsIgnored()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                internal class RH1003
                                {
                                    public string GetMessage()
                                    {
                                        const string prefix = "User";
                                        const string suffix = "Name";

                                        return prefix + ": " + suffix;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that two-part string concatenations are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifyTwoPartStringConcatenationIsIgnored()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                internal class RH1003
                                {
                                    public string GetMessage(string prefix, string name)
                                    {
                                        return prefix + name;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that nested add expressions inside a single concatenation chain only report once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-003")]
    [Requirement("RH1003-004")]
    public async Task VerifyNestedConcatenationChainOnlyReportsOnce()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                internal class RH1003
                                {
                                    public string GetMessage(string prefix, string name, string suffix)
                                    {
                                        return {|#0:(prefix + name) + suffix|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that non-string addition expressions are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifyNonStringAdditionExpressionIsIgnored()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                internal class RH1003
                                {
                                    public int GetValue(int left, int right)
                                    {
                                        return left + right;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that constant nested expressions within a reported chain do not prevent reporting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    [Requirement("RH1003-002")]
    public async Task VerifyStringConcatenationChainWithConstantSubExpressionIsReported()
    {
        const string testData = """
                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                internal class RH1003
                                {
                                    public string GetMessage(string name)
                                    {
                                        return {|#0:"Hello " + (1 + 2) + name|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the specification example of chains of three or more parts: a chain with a runtime value is reported,
    /// a two-part concatenation is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    [Requirement("RH1003-004")]
    public async Task VerifySpecExampleOfNonConstantChainsIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(string name, int id, object o)
                                    {
                                        var a = {|#0:"User: " + name + ", Id: " + id|};
                                        var b = "User: " + name;
                                        var g = {|#1:name + o + name|};
                                        var j = {|#2:"a" + name + 'c'|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying the specification example of a chain converted to <see cref="object"/>: it is reported by the assignment
    /// to an <see cref="object"/> variable and as an argument of an <see cref="object"/> parameter, like the chain used as
    /// a <see cref="string"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    [Requirement("RH1003-004")]
    public async Task VerifySpecExampleOfChainConvertedToObjectIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(string name)
                                    {
                                        object o = {|#0:"a" + name + "b"|};
                                        var f = string.Format("{0}", {|#1:"a" + name + "b"|});
                                        string s = {|#2:"a" + name + "b"|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a chain converted to another type than <see cref="string"/> is reported in every place that converts
    /// it: a <see langword="return"/>, an expression body, a lambda body, a <see langword="yield"/> <see langword="return"/>,
    /// an array initializer, a <see langword="params"/> argument, a parenthesized chain, and an interface or span
    /// conversion
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifyChainConvertedToOtherTypeIsReportedInEveryParent()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    object Get(string name)
                                    {
                                        return {|#0:"a" + name + "b"|};
                                    }

                                    object Arrow(string name) => {|#1:"a" + name + "b"|};

                                    IEnumerable<object> Items(string name)
                                    {
                                        yield return {|#2:"a" + name + "b"|};
                                    }

                                    void M(string name)
                                    {
                                        Func<object> f = () => {|#3:"a" + name + "b"|};
                                        var array = new object[] { {|#4:"a" + name + "b"|} };
                                        Console.WriteLine("{0} {1}", {|#5:"a" + name + "b"|}, name);
                                        object p = ({|#6:"a" + name + "b"|});
                                        IComparable c = {|#7:"a" + name + "b"|};
                                        ReadOnlySpan<char> span = {|#8:"a" + name + "b"|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat, 9));
    }

    /// <summary>
    /// Verifying that a two-part concatenation converted to <see cref="object"/> is not reported: the conversion does not
    /// change the number of parts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifyTwoPartConcatenationConvertedToObjectIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    void M(string name)
                                    {
                                        object o = "a" + name;
                                        var f = string.Format("{0}", name + "b");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the specification example of chains whose non-<see cref="string"/> addition counts as one part: each
    /// chain still has three parts and is reported, and a nested <see cref="string"/> addition is flattened
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    [Requirement("RH1003-001")]
    public async Task VerifySpecExampleOfThreePartChainsWithNonStringAdditionIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x, int y, string name)
                                    {
                                        var a = {|#0:"Hello " + (1 + 2) + name|};
                                        var b = {|#1:x + y + "a" + name|};
                                        var c = {|#2:"a" + (x + y) + "b"|};
                                        var d = {|#3:name + 'a' + 'b'|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying the specification example of chains that have two parts once their non-<see cref="string"/> addition
    /// counts as one: none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifySpecExampleOfTwoPartChainsWithNonStringAdditionIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x, int y, string name)
                                    {
                                        var a = x + y + "a";
                                        var b = "a" + (x + y);
                                        var c = 'a' + 'b' + name;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an unparenthesized <see cref="int"/> addition at the head of a chain counts as one part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifyIntegerAdditionAtHeadOfTwoPartChainIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    string M(int x, int y)
                                    {
                                        return x + y + "a";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a parenthesized <see cref="int"/> addition behind a literal counts as one part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifyParenthesizedIntegerAdditionInTwoPartChainIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    string M(int x, int y)
                                    {
                                        return "a" + (x + y);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that the <see cref="int"/> addition of two <see cref="char"/> operands counts as one part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifyCharacterAdditionInTwoPartChainIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    string M(string name)
                                    {
                                        return 'a' + 'b' + name;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a <see cref="string"/> addition of a <see cref="char"/> nested in a chain is flattened, so the
    /// chain has three parts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    [Requirement("RH1003-001")]
    public async Task VerifyNestedStringAdditionWithCharacterIsFlattened()
    {
        const string testData = """
                                class C
                                {
                                    string M(string name)
                                    {
                                        return {|#0:name + 'a' + 'b'|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that additions of other non-<see cref="string"/> types — nullable, <see cref="decimal"/>, enumeration,
    /// delegate, and <see cref="long"/> — count as one part each, so two-part chains are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifyAdditionsOfOtherNonStringTypesInTwoPartChainsAreIgnored()
    {
        const string testData = """
                                using System;

                                enum E
                                {
                                    A,
                                }

                                class C
                                {
                                    void M(int? x, int? y, decimal d, char ch, string name, E e, Action p, Action q, long l)
                                    {
                                        var a = x + y + "a";
                                        var b = d + d + "a";
                                        var c = ch + 1 + name;
                                        var f = e + 1 + "a";
                                        var g = (p + q) + "a";
                                        var h = "a" + (l + 1);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a chain with two non-<see cref="string"/> additions behind a literal has three parts and is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    [Requirement("RH1003-001")]
    public async Task VerifyChainWithTwoNonStringAdditionsIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int? x, int? y, decimal d)
                                    {
                                        var k = {|#0:"a" + (x + y) + (d + d)|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a non-<see cref="string"/> addition inside double parentheses still counts as one part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifyDoublyParenthesizedIntegerAdditionIsOnePart()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x, int y, string name)
                                    {
                                        var a = "a" + ((x + y));
                                        var b = {|#0:"a" + ((x + y)) + name|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line chain whose <see cref="int"/> addition spans lines counts that addition as one part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    public async Task VerifyMultiLineIntegerAdditionInTwoPartChainIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    string M(int x, int y)
                                    {
                                        return "a"
                                               + (x
                                                  + y);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the specification example of chains whose own type is <see langword="dynamic"/> and whose context converts
    /// them to <see cref="string"/>: each chain is reported whole, its <see cref="string"/> sub-chain and its
    /// <see langword="dynamic"/> addition included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    [Requirement("RH1003-003")]
    [Requirement("RH1003-004")]
    public async Task VerifySpecExampleOfDynamicChainConvertedToStringIsReported()
    {
        const string testData = """
                                class C
                                {
                                    string M(dynamic d, string name, int x)
                                    {
                                        string s = {|#0:"a" + d + "b"|};
                                        string t = {|#1:"a" + name + "b" + d|};
                                        string u = {|#2:"a" + name + "b" + d + "c"|};
                                        string v = {|#3:x + d + "b"|};
                                        return {|#4:"Hello " + d + "!"|};
                                    }

                                    string N(dynamic d, string name) => {|#5:name + ", " + d|};
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying the specification example of chains whose own type is <see langword="dynamic"/> and whose converted type
    /// is <see langword="dynamic"/> or <see cref="object"/>, or which are cast explicitly: no <see langword="dynamic"/>
    /// chain is reported, and a <see cref="string"/> sub-chain under a <see langword="dynamic"/> head that is not reported
    /// heads a chain of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifySpecExampleOfDynamicChainNotConvertedToStringIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(dynamic d, string name)
                                    {
                                        dynamic p = {|#0:"a" + name + "b"|} + d;
                                        dynamic q = "a" + d + "b";
                                        object o = "a" + d + "b";
                                        string c = (string)("a" + d + "b");
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a <see cref="string"/> sub-chain under a <see langword="dynamic"/> addition of a chain used as a
    /// <see cref="string"/> is flattened into that chain and reported once, on the whole chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-003")]
    [Requirement("RH1003-004")]
    public async Task VerifyStringSubChainOfDynamicChainUsedAsStringIsReportedOnce()
    {
        const string testData = """
                                class C
                                {
                                    void M(dynamic d, string name)
                                    {
                                        string u = {|#0:"a" + name + "b" + d + "c"|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a <see langword="dynamic"/> chain is reported in every place that converts it to
    /// <see cref="string"/> implicitly: a field initializer, a <see langword="yield"/> <see langword="return"/>, a
    /// parenthesized chain, a lambda body, an array initializer, and a chain whose <see langword="dynamic"/> operand is
    /// its last part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifyDynamicChainConvertedToStringIsReportedInEveryParent()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    string F = {|#0:"a" + D() + "b"|};

                                    static dynamic D() => null;

                                    IEnumerable<string> Items(dynamic d)
                                    {
                                        yield return {|#1:"a" + d + "b"|};
                                    }

                                    void M(dynamic d, string name)
                                    {
                                        string p = ({|#2:"a" + d + "b"|});
                                        Func<string> f = () => {|#3:"a" + d + "b"|};
                                        var array = new string[] { {|#4:"a" + d + "b"|} };
                                        string last = {|#5:"a" + name + d|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying that a two-part <see langword="dynamic"/> concatenation converted to <see cref="string"/> is not reported:
    /// the conversion does not change the number of parts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-001")]
    public async Task VerifyTwoPartDynamicConcatenationConvertedToStringIsIgnored()
    {
        const string testData = """
                                class C
                                {
                                    string M(dynamic d, string name)
                                    {
                                        string a = name + d;
                                        string b = "a" + d;
                                        return d + "!";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the specification example of an <see cref="int"/> addition inside a <see langword="dynamic"/> chain used
    /// as a <see cref="string"/>: the addition counts as one part, so the two-part chain is not reported and the
    /// three-part chain is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1003-005")]
    [Requirement("RH1003-001")]
    public async Task VerifySpecExampleOfIntegerAdditionInDynamicChainIsOnePart()
    {
        const string testData = """
                                class C
                                {
                                    void M(dynamic d, int x, int y)
                                    {
                                        string w = d + (x + y);
                                        string z = {|#0:d + (x + y) + "a"|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that no code fix provider is registered for the rule
    /// </summary>
    [TestMethod]
    public void VerifyNoCodeFixIsOffered()
    {
        var codeFixProviders = AnalyzerMetadataDiscovery.DiscoverCodeFixProviders();

        Assert.DoesNotContain(codeFixProvider => codeFixProvider.DiagnosticId
                                                 == RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.DiagnosticId,
                              codeFixProviders);
    }

    #endregion // Methods
}