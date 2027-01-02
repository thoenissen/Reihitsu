using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for which side of which token a comment may touch, for <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/> and
/// <see cref="RH6025CommentsMustNotTouchCodeCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6025CommentsMustNotTouchCodeTokenTests : BatchCodeFixTestsBase<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a comment may touch the parenthesis or the bracket in front of it when that token takes no space behind it next
    /// to code, and needs its space in front of the token behind it
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use(§a);", "Use(/* c */ a);", DisplayName = "Parenthesis")]
    [DataRow("Use(v[§0]);", "Use(v[/* c */ 0]);", DisplayName = "Element access")]
    [DataRow("v = [§1, 2];", "v = [/* c */ 1, 2];", DisplayName = "Collection expression")]
    [DataRow("var t = (§a, b);", "var t = (/* c */ a, b);", DisplayName = "Tuple")]
    [DataRow("Use(o is (§1, 2));", "Use(o is (/* c */ 1, 2));", DisplayName = "Positional pattern")]
    [DataRow("Use(new List<§int>());", "Use(new List</* c */ int>());", DisplayName = "Type arguments")]
    [DataRow("var f = (delegate*<§int, void>)p;", "var f = (delegate*</* c */ int, void>)p;", DisplayName = "Function pointer")]
    public async Task CommentBehindAnOpeningDelimiterMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the operator of an access, a qualified name, or a range in front of it when that token
    /// takes no space behind it next to code, and needs its space in front of the token behind it
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use(s.§Length);", "Use(s./* c */ Length);", DisplayName = "Member access")]
    [DataRow("Use(v?.§Length ?? v[0]);", "Use(v?./* c */ Length ?? v[0]);", DisplayName = "Conditional access")]
    [DataRow("Use(q->§X);", "Use(q->/* c */ X);", DisplayName = "Pointer member access")]
    [DataRow("global::§System.GC.Collect();", "global::/* c */ System.GC.Collect();", DisplayName = "Alias qualifier")]
    [DataRow("Use(v[..§2]);", "Use(v[../* c */ 2]);", DisplayName = "Range in front of its right operand")]
    public async Task CommentBehindAnAccessOrARangeOperatorMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the prefix operator in front of it when that token takes no space behind it next to code,
    /// and needs its space in front of the token behind it
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("a = -§b;", "a = -/* c */ b;", DisplayName = "Minus")]
    [DataRow("a = +§b;", "a = +/* c */ b;", DisplayName = "Plus")]
    [DataRow("Use(!§(a > 1));", "Use(!/* c */ (a > 1));", DisplayName = "Negation")]
    [DataRow("a = ~§b;", "a = ~/* c */ b;", DisplayName = "Complement")]
    [DataRow("++§a;", "++/* c */ a;", DisplayName = "Increment")]
    [DataRow("p = &§a;", "p = &/* c */ a;", DisplayName = "Address-of")]
    [DataRow("a = *§p;", "a = */* c */ p;", DisplayName = "Indirection")]
    [DataRow("Use(v[^§1]);", "Use(v[^/* c */ 1]);", DisplayName = "Index from the end")]
    public async Task CommentBehindAPrefixOperatorMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the closing bracket or the separator behind it when that token takes no space in front of
    /// it next to code, and needs its space behind the token in front of it
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use(a§);", "Use(a /* c */);", DisplayName = "Closing parenthesis")]
    [DataRow("Use(v[0§]);", "Use(v[0 /* c */]);", DisplayName = "Closing bracket")]
    [DataRow("Use(a§, b);", "Use(a /* c */, b);", DisplayName = "Comma")]
    [DataRow("Use(a)§;", "Use(a) /* c */;", DisplayName = "Semicolon")]
    [DataRow("Use(a);§;", "Use(a); /* c */;", DisplayName = "Semicolon of an empty statement behind no label")]
    [DataRow("for (a = 0§; a < 3; a++) { }", "for (a = 0 /* c */; a < 3; a++) { }", DisplayName = "Semicolon of a for header")]
    [DataRow("Named(x§: 1);", "Named(x /* c */: 1);", DisplayName = "Name colon")]
    [DataRow("Use(s is { Length§: 1 });", "Use(s is { Length /* c */: 1 });", DisplayName = "Property pattern colon")]
    public async Task CommentInFrontOfAClosingBracketOrASeparatorMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the token of a type behind it when that token takes no space in front of it next to code,
    /// and needs its space behind the token in front of it
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use(new List§<int>());", "Use(new List /* c */<int>());", DisplayName = "Opening angle bracket")]
    [DataRow("Use(new List<int§>());", "Use(new List<int /* c */>());", DisplayName = "Closing angle bracket")]
    [DataRow("var f = (delegate*<int, void§>)p;", "var f = (delegate*<int, void /* c */>)p;", DisplayName = "Function pointer")]
    [DataRow("int§? n = null;", "int /* c */? n = null;", DisplayName = "Nullable type")]
    public async Task CommentInFrontOfATokenOfATypeMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the operator of an access, a qualified name, or a range, or the postfix operator behind it
    /// when that token takes no space in front of it next to code, and needs its space behind the token in front of it
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use(s§.Length);", "Use(s /* c */.Length);", DisplayName = "Member access")]
    [DataRow("Use(s§?.Length);", "Use(s /* c */?.Length);", DisplayName = "Conditional access")]
    [DataRow("Use(q§->X);", "Use(q /* c */->X);", DisplayName = "Pointer member access")]
    [DataRow("a§++;", "a /* c */++;", DisplayName = "Increment")]
    [DataRow("Use(s§!);", "Use(s /* c */!);", DisplayName = "Null-forgiving operator")]
    [DataRow("global§::System.GC.Collect();", "global /* c */::System.GC.Collect();", DisplayName = "Alias qualifier")]
    [DataRow("Use(v[1§..]);", "Use(v[1 /* c */..]);", DisplayName = "Range behind its left operand")]
    public async Task CommentInFrontOfAnAccessOrAPostfixOperatorMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the parenthesis behind it when what it opens takes no space in front of it, in a statement
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use§(a);", "Use /* c */(a);", DisplayName = "Invocation")]
    [DataRow("Use(new C§());", "Use(new C /* c */());", DisplayName = "Object creation")]
    [DataRow("C c = new§();", "C c = new /* c */();", DisplayName = "Target-typed creation")]
    [DataRow("Use(typeof§(int));", "Use(typeof /* c */(int));", DisplayName = "typeof")]
    [DataRow("Use(default§(int));", "Use(default /* c */(int));", DisplayName = "default")]
    [DataRow("Use(sizeof§(int));", "Use(sizeof /* c */(int));", DisplayName = "sizeof")]
    [DataRow("Use(nameof§(a));", "Use(nameof /* c */(a));", DisplayName = "nameof")]
    [DataRow("Use(checked§(a + 1));", "Use(checked /* c */(a + 1));", DisplayName = "checked")]
    [DataRow("Action<int> f = delegate§(int x) { };", "Action<int> f = delegate /* c */(int x) { };", DisplayName = "Anonymous method")]
    [DataRow("void L§() { }", "void L /* c */() { }", DisplayName = "Local function")]
    public async Task CommentInFrontOfAnOpeningParenthesisInAStatementMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the bracket behind it when what it opens takes no space in front of it, in a statement
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("Use(v§[0]);", "Use(v /* c */[0]);", DisplayName = "Element access")]
    [DataRow("Use(v§?[0]);", "Use(v /* c */?[0]);", DisplayName = "Conditional element access is decided by the question mark")]
    [DataRow("int§[] w = v;", "int /* c */[] w = v;", DisplayName = "Array rank")]
    [DataRow("Use(new int§[3]);", "Use(new int /* c */[3]);", DisplayName = "Array size")]
    [DataRow("Use(new§[] { 1 });", "Use(new /* c */[] { 1 });", DisplayName = "Implicitly typed array")]
    [DataRow("int* r = stackalloc int§[3];", "int* r = stackalloc int /* c */[3];", DisplayName = "stackalloc with a type")]
    public async Task CommentInFrontOfAnOpeningBracketInAStatementMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the parenthesis behind it in a declaration
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("void N§() { }", "void N /* c */() { }", DisplayName = "Method")]
    [DataRow("D§(int a) { }", "D /* c */(int a) { }", DisplayName = "Constructor")]
    [DataRow("D(int a) : this§() { }\n\n    D() { }", "D(int a) : this /* c */() { }\n\n    D() { }", DisplayName = "Constructor initializer")]
    [DataRow("~D§() { }", "~D /* c */() { }", DisplayName = "Finalizer")]
    [DataRow("public static D operator +§(D a, D b) => a;", "public static D operator + /* c */(D a, D b) => a;", DisplayName = "Operator")]
    [DataRow("delegate void E§();", "delegate void E /* c */();", DisplayName = "Delegate")]
    [DataRow("[Obsolete§(\"x\")] int _a;", "[Obsolete /* c */(\"x\")] int _a;", DisplayName = "Attribute arguments")]
    [DataRow("class E§(int a) { int A => a; }", "class E /* c */(int a) { int A => a; }", DisplayName = "Primary constructor")]
    [DataRow("class F(int x);\n\n    class E(int a) : F§(a);", "class F(int x);\n\n    class E(int a) : F /* c */(a);", DisplayName = "Base type of a primary constructor")]
    [DataRow("void N<T>() where T : new§() { }", "void N<T>() where T : new /* c */() { }", DisplayName = "Constructor constraint")]
    public async Task CommentInFrontOfAParenthesisOfADeclarationMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InClass(code), InClass(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the bracket, the colon, or the dot behind it in a declaration
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-004")]
    [DataRow("int this§[int i] => i;", "int this /* c */[int i] => i;", DisplayName = "Indexer")]
    [DataRow("unsafe struct S { fixed int _b§[4]; }", "unsafe struct S { fixed int _b /* c */[4]; }", DisplayName = "Fixed-size buffer")]
    [DataRow("void N§<T>() { }", "void N /* c */<T>() { }", DisplayName = "Type parameters")]
    [DataRow("void N<T§>() { }", "void N<T /* c */>() { }", DisplayName = "Closing bracket of the type parameters")]
    [DataRow("[field§: Obsolete] int A { get; }", "[field /* c */: Obsolete] int A { get; }", DisplayName = "Attribute target")]
    [DataRow("[Obsolete§] int _a;", "[Obsolete /* c */] int _a;", DisplayName = "Attribute list")]
    [DataRow("unsafe delegate* unmanaged§[Cdecl]<void> _p;", "unsafe delegate* unmanaged /* c */[Cdecl]<void> _p;", DisplayName = "Calling convention")]
    [DataRow("class E : IDisposable { void IDisposable§.Dispose() { } }", "class E : IDisposable { void IDisposable /* c */.Dispose() { } }", DisplayName = "Explicit interface member")]
    public async Task CommentInFrontOfAnotherTokenOfADeclarationMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InClass(code), InClass(fixedCode));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a comment needs its space next to an operator that has a space on that side next to
    /// code, or none only because of its neighbour
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("a = b§+§a;", "a = b /* c */ + /* c */ a;", DisplayName = "Binary operator")]
    [DataRow("Use(a§<§b);", "Use(a /* c */ < /* c */ b);", DisplayName = "Comparison")]
    [DataRow("a§=§b;", "a /* c */ = /* c */ b;", DisplayName = "Assignment")]
    [DataRow("Func<int, int> f = x§=>§x;", "Func<int, int> f = x /* c */ => /* c */ x;", DisplayName = "Lambda arrow")]
    [DataRow("a = a > 1§?§a§:§b;", "a = a > 1 /* c */ ? /* c */ a /* c */ : /* c */ b;", DisplayName = "Conditional expression")]
    [DataRow("a = b + §(a);", "a = b + /* c */ (a);", DisplayName = "Parenthesized operand")]
    [DataRow("a = -§(b);", "a = -/* c */ (b);", DisplayName = "Parenthesis behind an operator")]
    [DataRow("a = a++§+ b;", "a = a++ /* c */ + b;", DisplayName = "Behind a postfix operator")]
    public async Task CommentNextToAnOperatorWithASpaceNextToCodeNeedsItsSpace(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a comment needs its space next to a keyword that has a space on that side next to
    /// code, or none only because of its neighbour
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("if§(a > 1) { }", "if /* c */ (a > 1) { }", DisplayName = "Statement keyword")]
    [DataRow("Func<int, int> f = static§(x) => x;", "Func<int, int> f = static /* c */ (x) => x;", DisplayName = "Lambda parameters")]
    [DataRow("int* r = stackalloc§[] { 1 };", "int* r = stackalloc /* c */ [] { 1 };", DisplayName = "stackalloc without a type")]
    [DataRow("var§(x, y) = (a, b);", "var /* c */ (x, y) = (a, b);", DisplayName = "Designation")]
    [DataRow("Use((a, b) is§(1, 2));", "Use((a, b) is /* c */ (1, 2));", DisplayName = "Positional pattern without a type")]
    [DataRow("if (a > 1) throw§null;", "if (a > 1) throw /* c */ null;", DisplayName = "Keyword and literal")]
    public async Task CommentBehindAKeywordWithASpaceNextToCodeNeedsItsSpace(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a comment needs its space next to a separator, a closing parenthesis, or the end of
    /// a type that has a space on that side next to code, or none only because of its neighbour
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("Use(a)§.ToString();", "Use(a) /* c */.ToString();", DisplayName = "Closing parenthesis behind")]
    [DataRow("List<int>§l = null;", "List<int> /* c */ l = null;", DisplayName = "Behind a closing angle bracket")]
    [DataRow("int?§n = null;", "int? /* c */ n = null;", DisplayName = "Behind the question mark of a nullable type")]
    [DataRow("Use(a);§Use(b);", "Use(a); /* c */ Use(b);", DisplayName = "Behind a semicolon")]
    [DataRow("for (;;§) { }", "for (;; /* c */) { }", DisplayName = "Behind the last semicolon of a for header")]
    [DataRow("Named(x:§1);", "Named(x: /* c */ 1);", DisplayName = "Behind a name colon")]
    [DataRow("Use(a,§b);", "Use(a, /* c */ b);", DisplayName = "Behind a comma")]
    [DataRow("int*§r = p;", "int* /* c */ r = p;", DisplayName = "Pointer declaration")]
    public async Task CommentBehindASeparatorOrTheEndOfATypeWithASpaceNextToCodeNeedsItsSpace(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies the other side of the boundary: a comment needs its space next to a token of an initializer, a collection
    /// expression, a range, or a pattern that has a space on that side next to code, or none only because of its neighbour
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("v = new[] {§1§};", "v = new[] { /* c */ 1 /* c */ };", DisplayName = "Braces of an initializer")]
    [DataRow("Values(§[1, 2], 1);", "Values(/* c */ [1, 2], 1);", DisplayName = "Bracket of an argument")]
    [DataRow("Use(a is >§1);", "Use(a is > /* c */ 1);", DisplayName = "Relational pattern")]
    [DataRow("v = [§..§v§];", "v = [/* c */ .. /* c */ v /* c */];", DisplayName = "Spread element")]
    [DataRow("Use(v is [1,§..§]);", "Use(v is [1, /* c */ .. /* c */]);", DisplayName = "Slice pattern")]
    [DataRow("Use(v is [§..]);", "Use(v is [/* c */ ..]);", DisplayName = "Slice pattern behind the bracket")]
    [DataRow("Use(v[§..§]);", "Use(v[/* c */ .. /* c */]);", DisplayName = "Range without operands")]
    [DataRow("var e = new Dictionary<int, int> {§[1] = 2 };", "var e = new Dictionary<int, int> { /* c */ [1] = 2 };", DisplayName = "Element initializer")]
    [DataRow("Use(s is§{ Length: 1 });", "Use(s is /* c */ { Length: 1 });", DisplayName = "Property pattern")]
    public async Task CommentInAnInitializerACollectionOrAPatternNeedsItsSpace(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies the tokens of a label whose spacing next to code the author decides: a comment may touch the side that is usually
    /// tight, and no other
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-003")]
    [Requirement("RH6025-004")]
    [DataRow("switch (a) { case 1§: break; }", "switch (a) { case 1 /* c */: break; }", DisplayName = "Switch label")]
    [DataRow("switch (a) { case > 1 when b > 1§: break; }", "switch (a) { case > 1 when b > 1 /* c */: break; }", DisplayName = "Pattern label")]
    [DataRow("switch (a) { default§: break; }", "switch (a) { default /* c */: break; }", DisplayName = "Default label")]
    [DataRow("switch (a) { case 1:§break; }", "switch (a) { case 1: /* c */ break; }", DisplayName = "Behind a switch label")]
    [DataRow("goto L;\n        L§: Use(a);", "goto L;\n        L /* c */: Use(a);", DisplayName = "Labeled statement")]
    public async Task CommentNextToAColonOfALabelMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies the tokens of an interpolation whose spacing next to code the author decides: a comment may touch the side that is
    /// usually tight, and no other
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-003")]
    [Requirement("RH6025-004")]
    [DataRow("s = $\"{§a§}\";", "s = $\"{/* c */ a /* c */}\";", DisplayName = "Interpolation braces")]
    [DataRow("s = $@\"x\n{§a§}\";", "s = $@\"x\n{/* c */ a /* c */}\";", DisplayName = "Verbatim interpolation")]
    [DataRow("s = $\"{a§:N2}\";", "s = $\"{a /* c */:N2}\";", DisplayName = "Format clause")]
    [DataRow("s = $\"{a,5§:N2}\";", "s = $\"{a,5 /* c */:N2}\";", DisplayName = "Format clause behind an alignment")]
    [DataRow("s = $\"\"\"x {§a§}\"\"\";", "s = $\"\"\"x {/* c */ a /* c */}\"\"\";", DisplayName = "Raw interpolation")]
    [DataRow("s = $\"{a§+§b}\";", "s = $\"{a /* c */ + /* c */ b}\";", DisplayName = "Operator inside an interpolation")]
    public async Task CommentNextToAUsuallyTightTokenOfAnInterpolationMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies the tokens of a type, a pattern, or a cast whose spacing next to code the author decides: a comment may touch the
    /// side that is usually tight, and no other
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-003")]
    [Requirement("RH6025-004")]
    [DataRow("Use((int§*)p == p);", "Use((int /* c */*)p == p);", DisplayName = "Pointer type")]
    [DataRow("int*§* r = null;", "int* /* c */* r = null;", DisplayName = "Pointer to a pointer")]
    [DataRow("var f = (delegate§*<void>)p;", "var f = (delegate /* c */*<void>)p;", DisplayName = "Function pointer")]
    [DataRow("Use(o is R§(1, 2));", "Use(o is R /* c */(1, 2));", DisplayName = "Positional pattern behind its type")]
    [DataRow("a = (int)§b;", "a = (int) /* c */ b;", DisplayName = "Cast")]
    public async Task CommentNextToAUsuallyTightTokenOfATypeAPatternOrACastMayTouchIt(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment may touch the braces of a hole in a raw string with two dollar signs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-003")]
    [Requirement("RH6025-004")]
    public async Task CommentMayTouchTheBracesOfAHoleWithTwoDollarSigns()
    {
        const string source = "class C\n{\n    string M(int a) => $$\"\"\"x {{/* c */a/* d */}}\"\"\";\n}";
        const string fixedSource = "class C\n{\n    string M(int a) => $$\"\"\"x {{/* c */ a /* d */}}\"\"\";\n}";

        // The markup of the test framework reads two dollar signs as a position, so the diagnostics are given as spans
        await Verify(source,
                     fixedSource,
                     static test =>
                            {
                                test.TestState.MarkupHandling = MarkupMode.None;
                                test.FixedState.MarkupHandling = MarkupMode.None;
                            },
                     Diagnostic(RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId).WithSpan(3, 33, 3, 40).WithMessage(MessageFormat),
                     Diagnostic(RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId).WithSpan(3, 41, 3, 48).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment never touches the comma in front of it, whether or not the comma takes a space next to code
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-004")]
    [Requirement("RH6025-004")]
    [DataRow("s = $\"{a,§5}\";", "s = $\"{a, /* c */ 5}\";", DisplayName = "Alignment")]
    [DataRow("Use(typeof(int[,§]));", "Use(typeof(int[, /* c */]));", DisplayName = "Rank specifier")]
    [DataRow("Use(typeof(int[,§,]));", "Use(typeof(int[, /* c */,]));", DisplayName = "Rank specifier between two commas")]
    [DataRow("Use(typeof(Dictionary<,§>));", "Use(typeof(Dictionary<, /* c */>));", DisplayName = "Unbound generic type")]
    [DataRow("Use(a,§b);", "Use(a, /* c */ b);", DisplayName = "Argument list")]
    public async Task CommentBehindACommaNeedsItsSpace(string code, string fixedCode)
    {
        await VerifyTokenRow(InMethod(code), InMethod(fixedCode));
    }

    /// <summary>
    /// Verifies that a comment is not reported where both tokens next to it may be touched
    /// </summary>
    /// <param name="code">The statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-002")]
    [Requirement("SHARED-TOUCH-002")]
    [DataRow("Use(/* c */);")]
    [DataRow("Use(v[1../* c */ v.Length].Length);")]
    [DataRow("for (/* c */;;) { }")]
    [DataRow("Use(typeof(int[/* c */]));")]
    [DataRow("Use(typeof(int[/* c */,]));")]
    [DataRow("Use(new List<int>(/* c */));")]
    [DataRow("Use(s?/* c */.Length);")]
    [DataRow("Use(v?/* c */[0]);")]
    [DataRow("v = [/* c */];")]
    public async Task CommentBetweenTwoTokensThatTakeNoSpaceIsNotReported(string code)
    {
        await Verify(ConvertEndOfLine(InMethod(code), "\n"), AllowUnsafe);
        await Verify(ConvertEndOfLine(InMethod(code), "\r\n"), AllowUnsafe);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Allows unsafe code in the fixture
    /// </summary>
    /// <param name="test">The test to configure</param>
    private static void AllowUnsafe(AnalyzerTest<DefaultVerifier> test)
    {
        test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject);
    }

    /// <summary>
    /// Wraps the members in a class
    /// </summary>
    /// <param name="members">The members</param>
    /// <returns>The source text</returns>
    private static string InClass(string members)
    {
        return $"using System;\n\nclass D\n{{\n    {members}\n}}";
    }

    /// <summary>
    /// Wraps the statements in a method that declares every variable the rows use
    /// </summary>
    /// <param name="statements">The statements</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        return $$"""
                 using System;
                 using System.Collections.Generic;

                 record R(int X, int Y);

                 struct S
                 {
                     public int X;
                 }

                 unsafe class C
                 {
                     static int Use(params object[] values) => 0;

                     static void Values(int[] values, int count) { }

                     static void Named(int x) { }

                     void M(int a, int b, int[] v, string s, object o, int* p, S* q)
                     {
                         {{statements}}
                     }
                 }
                 """;
    }

    /// <summary>
    /// Verifies the diagnostics and the fix of a row under LF and CRLF
    /// </summary>
    /// <param name="code">The code, in which <c>§</c> marks each reported comment</param>
    /// <param name="fixedCode">The code behind the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTokenRow(string code, string fixedCode)
    {
        var source = code.Replace("§", "{|RH6025:/* c */|}");

        Assert.AreNotEqual(code, source, "The row must mark a comment.");

        await Verify(ConvertEndOfLine(source, "\n"), ConvertEndOfLine(fixedCode, "\n"), AllowUnsafe);
        await Verify(ConvertEndOfLine(source, "\r\n"), ConvertEndOfLine(fixedCode, "\r\n"), AllowUnsafe);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      a = a{|#0:/* c */|}+{|#1:/* d */|}b;{|#2:// e|}
                                      a = a{|#3:/* one */|}{|#4:/* two */|}+ b;

                                      return a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           a = a /* c */ + /* d */ b; // e
                                           a = a /* one *//* two */ + b;

                                           return a;
                                       }
                                   }
                                   """;

        // Verifies that comments around one token and two comments in one gap are fixed in one Fix All iteration
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId, MessageFormat, 5),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}