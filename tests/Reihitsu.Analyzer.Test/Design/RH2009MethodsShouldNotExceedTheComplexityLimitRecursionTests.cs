using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for what <see cref="RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer"/> counts as recursion (RH2009-003),
/// and for the independence of the complexity from every declaration outside of the member (RH2009-008)
/// </summary>
[TestClass]
public class RH2009MethodsShouldNotExceedTheComplexityLimitRecursionTests : AnalyzerTestsBase<RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer>
{
    #region Constants

    /// <summary>
    /// Template whose method <c>M</c> holds two nested <c>if</c> statements (1 and 2) and the placeholder
    /// <c>CALL</c> inside the inner one
    /// </summary>
    private const string RecursionTemplate = """
                                             using System.Linq;

                                             class C
                                             {
                                                 public C Left;

                                                 public C this[int index] => Left;

                                                 int {|#0:M|}(int n)
                                                 {
                                                     if (n > 0)
                                                     {
                                                         if (n > 1)
                                                         {
                                                             CALL
                                                         }
                                                     }

                                                     return n;
                                                 }

                                                 int M(string text)
                                                 {
                                                     return text.Length;
                                                 }

                                                 int M(int n, bool strict)
                                                 {
                                                     return strict ? n : 0;
                                                 }

                                                 C Self(int n)
                                                 {
                                                     return this;
                                                 }

                                                 static int S(int n)
                                                 {
                                                     return n;
                                                 }

                                                 int G<T>(int n)
                                                 {
                                                     return n;
                                                 }
                                             }
                                             """;

    /// <summary>
    /// Example of RH2009-008: <c>M</c> has a cognitive complexity of 3 — <c>if</c> 1, <c>while</c> 2 (nesting 1)
    /// </summary>
    private const string IndependentExample = """
                                              class C
                                              {
                                                  bool {|#0:M|}(Order order, bool strict)
                                                  {
                                                      if (strict)
                                                      {
                                                          while (order.State & Order.Mask)
                                                          {
                                                              order.Next();
                                                          }
                                                      }

                                                      return strict;
                                                  }
                                              }

                                              """;

    /// <summary>
    /// An <c>Order</c> for <see cref="IndependentExample"/> whose operands are <c>bool</c> values
    /// </summary>
    private const string BooleanOrder = "class Order { public static bool Mask; public bool State; public void Next() { } }";

    /// <summary>
    /// An <c>Order</c> for <see cref="IndependentExample"/> whose operands are of a type whose <c>&amp;</c> gives a <c>bool</c>
    /// </summary>
    private const string OperatorOrder = "class Order { public static Flag Mask; public Flag State; public void Next() { } } struct Flag { public static bool operator &(Flag left, Flag right) => true; }";

    #endregion // Constants

    #region Tests — recursion (RH2009-003)

    /// <summary>
    /// Verifies that an invocation of the method's name with no receiver or on <c>this</c>, also inside a lambda, adds
    /// 1 once, in a method with two nested <c>if</c> statements (3)
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("M(n - 1);", 4)]
    [DataRow("this.M(n - 1);", 4)]
    [DataRow("M(n - 1); M(n - 2);", 4)]
    [DataRow("M(n - 1); this.M(n - 2); M(n - 3);", 4)]
    [DataRow("System.Func<int> f = () => M(n - 1);", 4)]
    public async Task InvocationByTheOwnNameIsRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that an invocation of the method's name adds 1, whatever its arguments are and whatever the name binds
    /// to, in a method with two nested <c>if</c> statements (3)
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("M(\"text\");", 4)]
    [DataRow("this.M(\"text\");", 4)]
    [DataRow("M(n, true);", 4)]
    [DataRow("M(n); int M(int value) { return value; }", 4)]
    [DataRow("System.Func<int, int> M = value => value; M(n);", 4)]
    public async Task InvocationByTheOwnNameIsRecursionWhateverTheNameBindsTo(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that an invocation on another receiver adds nothing, and that a self-call next to it still adds 1, in a
    /// method with two nested <c>if</c> statements (3)
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("new C().M(n - 1);", 3)]
    [DataRow("new C().M(n - 1); M(n - 2);", 4)]
    [DataRow("new C().M(\"text\");", 3)]
    [DataRow("System.Func<int, int> M = value => value; M.Invoke(n);", 3)]
    public async Task InvocationOnAnotherReceiverIsNoRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that an invocation of another method, a method group, the name in <c>nameof</c>, and a self-call inside
    /// a local function add nothing, in a method with two nested <c>if</c> statements (3)
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("S(n);", 3)]
    [DataRow("G<int>(n);", 3)]
    [DataRow("System.Func<int, int> f = M;", 3)]
    [DataRow("System.Func<int, int> f = this.M;", 3)]
    [DataRow("var name = nameof(M);", 3)]
    [DataRow("Local(n); int Local(int value) { return M(value); }", 3)]
    public async Task UseOfTheMethodWithoutAnInvocationByTheOwnNameIsNoRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call by the own name on <c>this</c> counts: parentheses, a <c>!</c>, and a <c>?.</c> do not
    /// change the receiver, nor does a chain behind the call
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("(this).M(n - 1);", 4)]
    [DataRow("((this)).M(n - 1);", 4)]
    [DataRow("this!.M(n - 1);", 4)]
    [DataRow("(this!).M(n - 1);", 4)]
    [DataRow("this?.M(n - 1);", 4)]
    [DataRow("(this)?.M(n - 1);", 4)]
    [DataRow("(this!)?.M(n - 1);", 4)]
    [DataRow("this?.M(n - 1).ToString();", 4)]
    [DataRow("this?.M(n - 1).ToString()?.Trim();", 4)]
    public async Task CallOnThisIsRecursionInEverySpelling(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call counts when the own name, alone or on <c>this</c>, stands in parentheses
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("(this.M)(n - 1);", 4)]
    [DataRow("((this.M))(n - 1);", 4)]
    [DataRow("((this)!.M)(n - 1);", 4)]
    [DataRow("((M))(n - 1);", 4)]
    public async Task CallByAParenthesizedOwnNameIsRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that only <c>this</c> itself, not a converted one or another expression that can yield it, makes the
    /// call count
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("((C)this).M(n - 1);", 3)]
    [DataRow("((C)this)?.M(n - 1);", 3)]
    [DataRow("(this as C).M(n - 1);", 3)]
    [DataRow("(((C)this).M)(n - 1);", 3)]
    [DataRow("(Left ?? this).M(n - 1);", 3)]
    public async Task CallOnAnExpressionThatYieldsThisIsNoRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call by the own name on a property does not count, also when the property is read from
    /// <c>this</c>: the receiver is the expression directly in front of the name
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("Left.M(n - 1);", 3)]
    [DataRow("(Left).M(n - 1);", 3)]
    [DataRow("Left!.M(n - 1);", 3)]
    [DataRow("Left?.M(n - 1);", 3)]
    [DataRow("((Left.M))(n - 1);", 3)]
    [DataRow("this.Left.M(n - 1);", 3)]
    [DataRow("this?.Left.M(n - 1);", 3)]
    [DataRow("this?.Left?.M(n - 1);", 3)]
    [DataRow("(this?.Left)?.M(n - 1);", 3)]
    [DataRow("(this?.Left).M(n - 1);", 3)]
    public async Task CallOnAPropertyIsNoRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call by the own name on an element of <c>this</c> or on the result of a call on <c>this</c> does
    /// not count: the receiver is the expression directly in front of the name
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("this[n].M(n - 1);", 3)]
    [DataRow("this?[n].M(n - 1);", 3)]
    [DataRow("this?[n]?.M(n - 1);", 3)]
    [DataRow("this.Self(n).M(n - 1);", 3)]
    [DataRow("this?.Self(n).M(n - 1);", 3)]
    [DataRow("this?.Self(n)?.M(n - 1);", 3)]
    public async Task CallOnAnElementOrAResultIsNoRecursion(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call by the own name inside an argument of another call is judged by its own receiver
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("Left.M(M(n - 1));", 4)]
    [DataRow("Left?.M(M(n - 1));", 4)]
    [DataRow("Left?.M(this.M(n - 1));", 4)]
    [DataRow("Left?.Self(this?.M(n - 1) ?? 0);", 4)]
    [DataRow("this?.Self(Left?.M(n - 1) ?? 0);", 3)]
    public async Task CallInsideAnArgumentOfAnotherCallIsJudgedByItsOwnReceiver(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call by the own name counts wherever the body holds it: 3 for the two nested <c>if</c>
    /// statements and 1 for the recursion
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("return M(n - 1);", 4, DisplayName = "return")]
    [DataRow("var value = M(n - 1);", 4, DisplayName = "initializer")]
    [DataRow("n = M(n - 1);", 4, DisplayName = "assignment")]
    [DataRow("S(M(n - 1));", 4, DisplayName = "argument")]
    [DataRow("M(M(n - 1));", 4, DisplayName = "own argument")]
    [DataRow("var text = $\"{M(n - 1)}\";", 4, DisplayName = "interpolation")]
    [DataRow("var text = M(n - 1).ToString();", 4, DisplayName = "receiver of a chain")]
    [DataRow("var values = new[] { M(n - 1) };", 4, DisplayName = "element of an array")]
    [DataRow("var values = from value in new[] { 1 } select M(value);", 4, DisplayName = "query clause")]
    [DataRow("System.Func<int> f = delegate { return M(n - 1); };", 4, DisplayName = "anonymous method")]
    public async Task CallByTheOwnNameCountsWhereverItStands(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a call by the own name counts in the condition or an arm of a further structure: 3 for the two
    /// nested <c>if</c> statements, the points of the structure around the call, and 1 for the recursion
    /// </summary>
    /// <param name="call">Statements inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("while (M(n - 1) > 0) { }", 7, DisplayName = "condition")]
    [DataRow("n = n switch { 1 => M(n - 1), _ => 0 };", 7, DisplayName = "switch arm")]
    [DataRow("n = n switch { 1 when M(n - 1) > 0 => 1, _ => 0 };", 7, DisplayName = "when clause of an arm")]
    [DataRow("switch (n) { case > 1 when M(n - 1) > 0: break; }", 7, DisplayName = "when clause of a case label")]
    public async Task CallByTheOwnNameCountsInsideAnotherStructure(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that the own name is the name an identifier stands for: a call written with an <c>@</c> or with a Unicode
    /// escape counts, and a call of a name that differs in its case does not
    /// </summary>
    /// <param name="call">Statement inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("@M(n - 1);", 4)]
    [DataRow("this.@M(n - 1);", 4)]
    [DataRow("\\u004D(n - 1);", 4)]
    [DataRow("this?.\\u004D(n - 1);", 4)]
    [DataRow("m(n); int m(int value) { return value; }", 3)]
    public async Task OwnNameIsComparedByTheNameItStandsFor(string call, int complexity)
    {
        await VerifyComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies the other side of <see cref="OwnNameIsComparedByTheNameItStandsFor"/>: a member declared with an <c>@</c> or
    /// with a Unicode escape is called by its plain name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task PlainNameCallsAMemberDeclaredWithAnotherSpelling()
    {
        const string source = """
                              class C
                              {
                                  void {|#0:@Verbatim|}(int n) { if (n > 0) { while (n > 1) { Verbatim(n - 1); } } }
                                  void {|#1:\u0045scaped|}(int n) { if (n > 0) { while (n > 1) { Escaped(n - 1); } } }
                                  void {|#2:@if|}(int n) { if (n > 0) { while (n > 1) { @if(n - 1); } } }
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 4, 1), Complexity(1, 4, 1), Complexity(2, 4, 1));
    }

    /// <summary>
    /// Verifies the example of RH2009-003 on calls by the own name: each method that holds the <c>if</c> and the <c>while</c>
    /// has 3, and 4 with the point for recursion where it calls its own name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task CallsByTheOwnNameExample()
    {
        const string source = """
                              using System;

                              interface IStore
                              {
                                  void Save(int n);
                              }

                              class Base
                              {
                                  public virtual void Close(int n)
                                  {
                                  }
                              }

                              class Node : Base, IStore
                              {
                                  private readonly bool _a;

                                  private readonly IStore _store;

                                  public Node Left;

                                  void {|#0:Plain|}(int n) { if (_a) { while (_a) { Plain(n - 1); } } }
                                  void {|#1:This|}(int n) { if (_a) { while (_a) { this.This(n - 1); } } }
                                  void {|#2:Parens|}(int n) { if (_a) { while (_a) { (this).Parens(n - 1); } } }
                                  void {|#3:Bang|}(int n) { if (_a) { while (_a) { this!.Bang(n - 1); } } }
                                  void {|#4:Access|}(int n) { if (_a) { while (_a) { this?.Access(n - 1); } } }
                                  void {|#5:Whole|}(int n) { if (_a) { while (_a) { (this.Whole)(n - 1); } } }
                                  void {|#6:@Verbatim|}(int n) { if (_a) { while (_a) { Verbatim(n - 1); } } }
                                  void {|#7:Generic|}<T>(int n) { if (_a) { while (_a) { Generic<T>(n - 1); } } }
                                  void {|#8:Text|}(int n) { if (_a) { while (_a) { Text("x"); } } }
                                  void {|#9:Count|}(int n) { if (_a) { while (_a) { Count(n, true); } } }
                                  void {|#10:Run|}(int n, Action<int> Run) { if (_a) { while (_a) { Run(n); } } }

                                  void Other(int n) { if (_a) { while (_a) { Left.Other(n - 1); } } }
                                  void Maybe(int n) { if (_a) { while (_a) { Left?.Maybe(n - 1); } } }
                                  void Next(int n) { if (_a) { while (_a) { this?.Left.Next(n - 1); } } }
                                  void Cast(int n) { if (_a) { while (_a) { ((Node)this).Cast(n - 1); } } }
                                  void As(int n) { if (_a) { while (_a) { (this as Node).As(n - 1); } } }
                                  static void Type(int n) { if (n > 0) { while (n > 1) { Node.Type(n - 1); } } }
                                  public void Save(int n) { if (_a) { while (_a) { _store.Save(n); } } }
                                  public override void Close(int n) { if (_a) { while (_a) { base.Close(n); } } }
                                  void IStore.Save(int n) { if (_a) { while (_a) { Save(n); } } }

                                  void Text(string text)
                                  {
                                  }

                                  void Count(int n, bool all)
                                  {
                                  }
                              }
                              """;

        await VerifyComplexity(source,
                               Limit(3),
                               Complexity(0, 4, 3),
                               Complexity(1, 4, 3),
                               Complexity(2, 4, 3),
                               Complexity(3, 4, 3),
                               Complexity(4, 4, 3),
                               Complexity(5, 4, 3),
                               Complexity(6, 4, 3),
                               Complexity(7, 4, 3),
                               Complexity(8, 4, 3),
                               Complexity(9, 4, 3),
                               Complexity(10, 4, 3));
    }

    /// <summary>
    /// Verifies that no call in an explicit interface implementation is recursion, also with <c>this</c>, on a converted
    /// <c>this</c>, and in a static or generic member: 3 each. A local function in it is called by its own name: 4
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task CallsInAnExplicitInterfaceImplementationAreNotRecursion()
    {
        const string source = """
                              interface IStore
                              {
                                  void Plain(int n);

                                  void This(int n);

                                  void Converted(int n);

                                  void Generic<T>(int n);

                                  static abstract void Static(int n);

                                  void Holder(int n);
                              }

                              class C : IStore
                              {
                                  void IStore.{|#0:Plain|}(int n) { if (n > 0) { while (n > 1) { Plain(n - 1); } } }
                                  void IStore.{|#1:This|}(int n) { if (n > 0) { while (n > 1) { this.This(n - 1); } } }
                                  void IStore.{|#2:Converted|}(int n) { if (n > 0) { while (n > 1) { ((IStore)this).Converted(n - 1); } } }
                                  void IStore.{|#3:Generic|}<T>(int n) { if (n > 0) { while (n > 1) { Generic<T>(n - 1); } } }
                                  static void IStore.{|#4:Static|}(int n) { if (n > 0) { while (n > 1) { Static(n - 1); } } }

                                  void IStore.Holder(int n)
                                  {
                                      Holder(n);

                                      void {|#5:Holder|}(int depth) { if (depth > 0) { while (depth > 1) { Holder(depth - 1); } } }
                                  }

                                  void Plain(int n) { }
                                  void This(int n) { }
                                  void Generic<T>(int n) { }
                                  static void Static(int n) { }
                              }
                              """;

        await VerifyComplexity(source,
                               Limit(1),
                               Complexity(0, 3, 1),
                               Complexity(1, 3, 1),
                               Complexity(2, 3, 1),
                               Complexity(3, 3, 1),
                               Complexity(4, 3, 1),
                               Complexity(5, 4, 1));
    }

    /// <summary>
    /// Verifies that an extension method is called by its own name only as a static method, never on its receiver, for a
    /// <c>this</c> parameter and for an extension block alike: 3 on the receiver and 4 with no receiver
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task ExtensionMethodCalledOnItsReceiverIsNotRecursion()
    {
        const string source = """
                              static class E
                              {
                                  static void {|#0:Ext|}(this string s) { if (s != null) { while (s.Length > 1) { s.Ext(); } } }
                                  static void {|#1:ExtStatic|}(this string s) { if (s != null) { while (s.Length > 1) { ExtStatic(s); } } }

                                  extension(string s)
                                  {
                                      void {|#2:Block|}() { if (s != null) { while (s.Length > 1) { s.Block(); } } }
                                      void {|#3:BlockStatic|}() { if (s != null) { while (s.Length > 1) { BlockStatic(s); } } }
                                  }
                              }
                              """;

        await VerifyComplexity(source,
                               Limit(1),
                               Complexity(0, 3, 1),
                               Complexity(1, 4, 1),
                               Complexity(2, 3, 1),
                               Complexity(3, 4, 1));
    }

    /// <summary>
    /// Verifies that a property and an accessor that invoke the delegate their own property holds are not recursion, because
    /// only a method or a local function is called by its name: 6 and 3. The implementing part of a <c>partial</c> method and a
    /// method with an expression body are: 4 each
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task OnlyAMethodIsCalledByItsOwnName()
    {
        const string source = """
                              using System;

                              partial class C
                              {
                                  private int _value;

                                  Func<int, int> {|#0:Arrow|} => _value > 0 ? (_value > 1 ? Arrow(1) > 0 ? null : null : null) : null;

                                  Func<int, int> Accessor
                                  {
                                      {|#1:get|}
                                      {
                                          if (_value > 0)
                                          {
                                              while (_value > 1)
                                              {
                                                  Accessor(1);
                                                  this.Accessor(1);
                                              }
                                          }

                                          return null;
                                      }
                                  }

                                  partial void Split(int n);

                                  partial void {|#2:Split|}(int n) { if (n > 0) { while (n > 1) { Split(n - 1); } } }

                                  int {|#3:Expression|}(int n) => n > 0 ? (n > 1 ? Expression(n - 1) : 1) : 0;
                              }
                              """;

        await VerifyComplexity(source,
                               Limit(1),
                               Complexity(0, 6, 1),
                               Complexity(1, 3, 1),
                               Complexity(2, 4, 1),
                               Complexity(3, 4, 1));
    }

    /// <summary>
    /// Verifies that a static method called through its type name scores nothing for recursion, and a generic method called
    /// with type arguments scores 1: 3 and 4
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task GenericSelfCallIsRecursionAndQualifiedOneIsNot()
    {
        const string source = """
                              class C
                              {
                                  static int {|#0:S|}(int n)
                                  {
                                      if (n > 0)
                                      {
                                          if (n > 1)
                                          {
                                              return C.S(n - 1);
                                          }
                                      }

                                      return n;
                                  }

                                  int {|#1:G|}<T>(int n)
                                  {
                                      if (n > 0)
                                      {
                                          if (n > 1)
                                          {
                                              return G<T>(n - 1);
                                          }
                                      }

                                      return n;
                                  }
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 3, 1), Complexity(1, 4, 1));
    }

    /// <summary>
    /// Verifies the example of RH2009-003 on a tree walk: <c>Depth</c> calls itself on <c>Left</c> and <c>Right</c>, which is no
    /// recursion, so it has a cognitive complexity of 3 — <c>if</c> 1, <c>if</c> 2 (nesting 1) — and is not reported at a limit
    /// of 3
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task CallOnAnotherInstanceExample()
    {
        const string source = """
                              using System;

                              class Node
                              {
                                  public Node Left;

                                  public Node Right;

                                  public int Depth()
                                  {
                                      if (Left != null)
                                      {
                                          if (Right != null)
                                          {
                                              return 1 + Math.Max(Left.Depth(), Right.Depth());
                                          }
                                      }

                                      return 1;
                                  }
                              }
                              """;

        await VerifyComplexity(source, Limit(3));
    }

    /// <summary>
    /// Verifies the example of RH2009-003 on local functions: <c>Walk</c> calls itself by its own name and has 4, and
    /// <c>Visit</c> calls the method of the class through <c>this</c> and has 3
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task LocalFunctionIsCalledByItsOwnNameWithNoReceiverExample()
    {
        const string source = """
                              class C
                              {
                                  void M(int n)
                                  {
                                      Walk(n);

                                      void {|#0:Walk|}(int depth)
                                      {
                                          if (depth > 0)
                                          {
                                              while (depth > 1)
                                              {
                                                  Walk(depth - 1);
                                              }
                                          }
                                      }
                                  }

                                  void N(int n)
                                  {
                                      Visit(n);

                                      void Visit(int depth)
                                      {
                                          if (depth > 0)
                                          {
                                              while (depth > 1)
                                              {
                                                  this.Visit(depth - 1);
                                              }
                                          }
                                      }
                                  }

                                  void Visit(int depth)
                                  {
                                  }
                              }
                              """;

        await VerifyComplexity(source, Limit(3), Complexity(0, 4, 3));
    }

    /// <summary>
    /// Verifies both sides of the calls in a local function, whose two nested structures give 3: a call by its own name with no
    /// receiver counts, and one on <c>this</c>, however it is written, does not
    /// </summary>
    /// <param name="call">Statement inside the inner structure</param>
    /// <param name="complexity">Cognitive complexity of the local function</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [DataRow("Visit(depth - 1);", 4)]
    [DataRow("((Visit))(depth - 1);", 4)]
    [DataRow("@Visit(depth - 1);", 4)]
    [DataRow("this.Visit(depth - 1);", 3)]
    [DataRow("(this).Visit(depth - 1);", 3)]
    [DataRow("this!.Visit(depth - 1);", 3)]
    [DataRow("this?.Visit(depth - 1);", 3)]
    [DataRow("(this.Visit)(depth - 1);", 3)]
    [DataRow("this.Visit(depth - 1); Visit(depth - 1);", 4)]
    [DataRow("M(depth - 1);", 3)]
    public async Task CallOnThisIsNoRecursionOfALocalFunction(string call, int complexity)
    {
        const string source = """
                              class C
                              {
                                  void M(int n)
                                  {
                                      Visit(n);

                                      void {|#0:Visit|}(int depth)
                                      {
                                          if (depth > 0)
                                          {
                                              while (depth > 1)
                                              {
                                                  CALL
                                              }
                                          }
                                      }
                                  }

                                  void Visit(int depth)
                                  {
                                  }
                              }
                              """;

        await VerifyComplexity(source.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a <c>static</c> local function that calls itself scores 1 for recursion: 4
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task StaticLocalFunctionIsCalledByItsOwnName()
    {
        const string source = """
                              class C
                              {
                                  void M(int n)
                                  {
                                      Walk(n);

                                      static void {|#0:Walk|}(int n) { if (n > 0) { while (n > 1) { Walk(n - 1); } } }
                                  }
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 4, 1));
    }

    /// <summary>
    /// Verifies that long and deep expressions are counted: a long run of <c>&amp;</c>, <c>&amp;</c> and <c>&amp;&amp;</c> that
    /// hold each other in parentheses, <c>this</c> in many parentheses, and a long chain behind <c>this?.</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    public async Task LongAndDeepExpressionsAreCounted()
    {
        const int depth = 100;

        var run = string.Join(" & ", Enumerable.Repeat("a", 400));
        var mixed = $"{string.Concat(Enumerable.Repeat("(a & (a && ", depth))}a{new string(')', 2 * depth)}";
        var parentheses = $"{new string('(', depth)}this{new string(')', depth)}";
        var chain = string.Concat(Enumerable.Repeat(".Chain(a)", 400));
        var source = $$"""
                       class C
                       {
                           void {|#0:Run|}(bool a) { if (a) { while ({{run}}) { } } }
                           void {|#1:Mixed|}(bool a) { if (a) { while ({{mixed}}) { } } }
                           void {|#2:Parentheses|}(bool a) { if (a) { while (a) { {{parentheses}}.Parentheses(a); } } }
                           C {|#3:Chain|}(bool a) { if (a) { while (a) { this?{{chain}}; } } return this; }
                       }
                       """;

        await VerifyComplexity(source,
                               Limit(1),
                               Complexity(0, 3, 1),
                               Complexity(1, 3 + depth, 1),
                               Complexity(2, 4, 1),
                               Complexity(3, 4, 1));
    }

    #endregion // Tests — recursion (RH2009-003)

    #region Tests — independence from other declarations (RH2009-008)

    /// <summary>
    /// Verifies the example of RH2009-008: <c>M</c> has 3, whatever the operands of its <c>&amp;</c> are, so it is not reported
    /// at a limit of 3
    /// </summary>
    /// <param name="order">Declaration of <c>Order</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-008")]
    [DataRow(BooleanOrder, DisplayName = "bool members")]
    [DataRow(OperatorOrder, DisplayName = "type of its own")]
    [DataRow("", DisplayName = "not declared")]
    public async Task OperandTypesDoNotChangeTheComplexityExample(string order)
    {
        await VerifyUnresolvedComplexity(IndependentExample.Replace("{|#0:M|}", "M") + order, Limit(3));
    }

    /// <summary>
    /// Verifies the complexity the example of RH2009-008 states: 3, reported at a limit of 2
    /// </summary>
    /// <param name="order">Declaration of <c>Order</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-008")]
    [DataRow(BooleanOrder, DisplayName = "bool members")]
    [DataRow(OperatorOrder, DisplayName = "type of its own")]
    [DataRow("", DisplayName = "not declared")]
    public async Task OperandTypesDoNotChangeTheComplexity(string order)
    {
        await VerifyUnresolvedComplexity(IndependentExample + order, Limit(2), Complexity(0, 3, 2));
    }

    /// <summary>
    /// Verifies that code that does not compile is counted like any other: a call by the own name counts with an undeclared
    /// name in its arguments, with a <c>dynamic</c> argument, and with a wrong number of arguments, a call on an undeclared
    /// receiver does not count, and of <c>&amp;&amp;</c> and <c>&amp;</c> between undeclared names only <c>&amp;&amp;</c> scores
    /// </summary>
    /// <param name="call">Statement inside the inner <c>if</c></param>
    /// <param name="complexity">Cognitive complexity of <c>M</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [Requirement("RH2009-008")]
    [DataRow("M(unknown);", 4)]
    [DataRow("M(unknown.Next.Skip(1));", 4)]
    [DataRow("this.M(new Unknown());", 4)]
    [DataRow("dynamic value = n; M(value);", 4)]
    [DataRow("M();", 4)]
    [DataRow("M(n, n, n);", 4)]
    [DataRow("unknown.M(n);", 3)]
    [DataRow("Unknown.M(n);", 3)]
    [DataRow("while (unknown && Unknown.Value) { }", 7)]
    [DataRow("while (unknown & Unknown.Value) { }", 6)]
    public async Task UnresolvedCodeIsCountedLikeAnyOther(string call, int complexity)
    {
        await VerifyUnresolvedComplexity(RecursionTemplate.Replace("CALL", call), Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that a declaration in another part of the type, which another file can hold, does not change the complexity:
    /// <c>Get("a")</c> counts whether it reaches the method itself or an overload
    /// </summary>
    /// <param name="part">Another part of the type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-003")]
    [Requirement("RH2009-008")]
    [DataRow("", DisplayName = "no other part")]
    [DataRow("partial class C { int Get(string value) { return 0; } }", DisplayName = "part with a better overload")]
    public async Task AnotherPartOfTheTypeDoesNotChangeTheComplexity(string part)
    {
        const string source = """
                              partial class C
                              {
                                  int {|#0:Get|}(object value)
                                  {
                                      if (value != null)
                                      {
                                          while (value != this)
                                          {
                                              return Get("a");
                                          }
                                      }

                                      return 0;
                                  }
                              }

                              """;

        await VerifyComplexity(source + part, Limit(1), Complexity(0, 4, 1));
    }

    /// <summary>
    /// Verifies that a symbol the file defines itself selects the code that counts, on both sides: the nested <c>if</c> behind
    /// the symbol counts only with the <c>#define</c>
    /// </summary>
    /// <param name="directive">First line of the file</param>
    /// <param name="isReported">Whether the method is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-008")]
    [DataRow("#define LOCAL", true)]
    [DataRow("", false)]
    public async Task SymbolDefinedInTheFileSelectsTheCodeThatCounts(string directive, bool isReported)
    {
        const string source = """

                              class C
                              {
                                  int {|#0:M|}(int value)
                                  {
                                      if (value > 0)
                                      {
                              #if LOCAL
                                          if (value > 1)
                                          {
                                              return 2;
                                          }
                              #endif
                                          return 1;
                                      }

                                      return 0;
                                  }
                              }
                              """;

        DiagnosticResult[] expected = isReported ? [Complexity(0, 3, 1)] : [];

        await VerifyComplexity(directive + (isReported ? source : source.Replace("{|#0:M|}", "M")), Limit(1), expected);
    }

    #endregion // Tests — independence from other declarations (RH2009-008)

    #region Methods

    /// <summary>
    /// Creates the expected diagnostic at a markup location with the message that states the complexity and the limit
    /// </summary>
    /// <param name="markupKey">Markup key of the location</param>
    /// <param name="complexity">Cognitive complexity of the member's body</param>
    /// <param name="limit">Limit that applies</param>
    /// <returns>Expected diagnostic</returns>
    private static DiagnosticResult Complexity(int markupKey, int complexity, int limit)
    {
        return Diagnostic(RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.DiagnosticId).WithLocation(markupKey,
                                                                                                            DiagnosticLocationOptions.InterpretAsMarkupKey)
                                                                                              .WithMessage(string.Format(MessageFormat,
                                                                                                                         complexity,
                                                                                                                         limit));
    }

    /// <summary>
    /// Creates the text of a <c>reihitsu.json</c> that sets the complexity limit
    /// </summary>
    /// <param name="limit">Value of <c>design.maximumMethodComplexity</c></param>
    /// <returns>Text of <c>reihitsu.json</c></returns>
    private static string Limit(int limit)
    {
        return $$"""{ "design": { "maximumMethodComplexity": {{limit}} } }""";
    }

    /// <summary>
    /// Verifies the analyzer in a production project with the given configuration file
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c></param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyComplexity(string source, string configuration, params DiagnosticResult[] expected)
    {
        await Verify(source, test => test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration)), expected);
    }

    /// <summary>
    /// Verifies the analyzer on code that may not compile
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c></param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnresolvedComplexity(string source, string configuration, params DiagnosticResult[] expected)
    {
        await Verify(source,
                     test =>
                     {
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.CompilerDiagnostics = CompilerDiagnostics.None;
                     },
                     expected);
    }

    #endregion // Methods
}