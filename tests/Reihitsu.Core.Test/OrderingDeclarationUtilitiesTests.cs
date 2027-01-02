using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Core.Enumerations;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="OrderingDeclarationUtilities"/>
/// </summary>
[TestClass]
public class OrderingDeclarationUtilitiesTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that compound accessibility modifiers are mapped to the expected accessibility group
    /// </summary>
    [TestMethod]
    public void GetAccessibilityGroupReturnsProtectedInternalForCompoundAccessibility()
    {
        var methodDeclaration = CoreSyntaxTestHelper.GetSingleMember<MethodDeclarationSyntax>("""
                                                                                              internal class Sample
                                                                                              {
                                                                                                  protected internal void Run()
                                                                                                  {
                                                                                                  }
                                                                                              }
                                                                                              """);

        var accessibilityGroup = OrderingDeclarationUtilities.GetAccessibilityGroup(methodDeclaration);

        Assert.AreEqual(OrderingAccessibilityGroup.ProtectedInternal, accessibilityGroup);
    }

    /// <summary>
    /// Verifies that member kind, static detection, and const detection are derived from the declaration
    /// </summary>
    [TestMethod]
    public void MemberClassificationHelpersReturnExpectedValues()
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                             internal class Sample
                                                             {
                                                                 private const int Value = 0;

                                                                 private static void Run()
                                                                 {
                                                                 }
                                                             }
                                                             """);
        var fieldDeclaration = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single();
        var methodDeclaration = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

        Assert.AreEqual(OrderingMemberKindGroup.Field, OrderingDeclarationUtilities.GetMemberKind(fieldDeclaration));
        Assert.AreEqual(OrderingMemberKindGroup.Method, OrderingDeclarationUtilities.GetMemberKind(methodDeclaration));
        Assert.IsTrue(OrderingDeclarationUtilities.IsConst(fieldDeclaration));
        Assert.IsTrue(OrderingDeclarationUtilities.IsStatic(methodDeclaration));
    }

    /// <summary>
    /// Verifies that the diagnostic-based lookup finds the expected member and containing type, and that the diagnostic location is the member's name
    /// </summary>
    [TestMethod]
    public void DiagnosticLookupFindsContainingTypeAndMember()
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                             internal class Sample
                                                             {
                                                                 public void Run()
                                                                 {
                                                                 }
                                                             }
                                                             """);
        var typeDeclaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
        var methodDeclaration = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
        var diagnostic = CoreSyntaxTestHelper.CreateDiagnostic(methodDeclaration.Identifier.GetLocation());

        var hasContainingTypeAndMember = OrderingDeclarationUtilities.TryGetContainingTypeAndMember(root,
                                                                                                    diagnostic,
                                                                                                    out var resolvedTypeDeclaration,
                                                                                                    out var resolvedMemberDeclaration);
        var diagnosticLocation = OrderingDeclarationUtilities.GetDiagnosticLocation(methodDeclaration);
        var diagnosticLocationText = diagnosticLocation.SourceTree.GetText(TestContext.CancellationToken)
                                                                  .ToString(diagnosticLocation.SourceSpan);

        Assert.IsTrue(hasContainingTypeAndMember);
        Assert.AreSame(typeDeclaration, resolvedTypeDeclaration);
        Assert.AreSame(methodDeclaration, resolvedMemberDeclaration);
        Assert.AreEqual("Run", diagnosticLocationText);
    }

    /// <summary>
    /// Verifies that a preprocessor directive in the leading trivia of a crossed member is detected
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsTrueWhenLeadingTriviaContainsDirective()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                            #region Fields

                                                                                private int _instance;

                                                                                private static int _static;

                                                                            #endregion
                                                                            }
                                                                            """);
        var instanceField = typeDeclaration.Members[0];
        var staticField = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, staticField, instanceField);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a preprocessor directive placed between an attribute list and the declaration keyword is detected.
    /// The directive attaches to a token after the first token of the member, so it is invisible to a leading-trivia-only scan
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsTrueWhenDirectiveFollowsAttributeList()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                                }

                                                                                [System.Obsolete]
                                                                            #if !DEBUG
                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            #endif
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a preprocessor directive placed between two modifiers is detected
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsTrueWhenDirectiveFollowsModifier()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                                }

                                                                                private
                                                                            #region Second
                                                                                static void Second()
                                                                                {
                                                                                }
                                                                            #endregion
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a conditional directive pair contained completely inside the body of a crossed member does not
    /// block the move. The pair stays intact and the moved member is outside it before and after the move
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsFalseWhenCrossedMemberBodyContainsBalancedConditional()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                            #if DEBUG
                                                                                    Log();
                                                                            #endif
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a conditional directive pair contained completely inside the body of the moved member does not
    /// block the move, since the pair travels together with the member
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsFalseWhenMovedMemberBodyContainsBalancedConditional()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                            #if DEBUG
                                                                                    Log();
                                                                            #endif
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a region pair contained completely inside a crossed nested type does not block the move
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsFalseWhenCrossedMemberContainsBalancedRegion()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                            #region Body

                                                                                    Log();

                                                                            #endregion
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a conditional directive whose partner sits outside the moved member blocks the move
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsTrueWhenMovedMemberBodyContainsUnbalancedConditional()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                            #if !DEBUG
                                                                                }

                                                                                private void Third()
                                                                                {
                                                                                }
                                                                            #endif
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> pair that ends its own effect inside the body of a crossed member does not
    /// block the move: the pair stays with the member it lies in
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-011")]
    public void MoveRangeContainsDirectivesReturnsFalseWhenCrossedMemberBodyContainsClosedWarningPair()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                            #pragma warning disable CS0219
                                                                                    var unused = 0;
                                                                            #pragma warning restore CS0219
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning disable</c> inside the body of a crossed member that no <c>restore</c> closes
    /// there blocks the move: it governs the moved member as long as that member stands behind it
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-011")]
    public void MoveRangeContainsDirectivesReturnsTrueWhenCrossedMemberBodyContainsUnclosedWarningDirective()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                            #pragma warning disable CS0219
                                                                                    var unused = 0;
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a directive inside the body of a crossed member that is neither a conditional, a region, a
    /// <c>#pragma warning</c>, nor a <c>#nullable</c> directive blocks the move
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-011")]
    public void MoveRangeContainsDirectivesReturnsTrueWhenCrossedMemberBodyContainsLineDirective()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                            #line hidden
                                                                                    var unused = 0;
                                                                            #line default
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a directive on a member outside the moved range does not block the move,
    /// so the widened scan stays limited to the members the move actually touches
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsFalseWhenDirectiveSitsOutsideTheMovedRange()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private void First()
                                                                                {
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }

                                                                            #region Untouched

                                                                                private int _untouched;

                                                                            #endregion
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a type declaration without preprocessor directives is reported as safe to reorder
    /// </summary>
    [TestMethod]
    public void MoveRangeContainsDirectivesReturnsFalseWhenNoDirectivesArePresent()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                [System.Obsolete]
                                                                                private void First()
                                                                                {
                                                                                }

                                                                                private static void Second()
                                                                                {
                                                                                }
                                                                            }
                                                                            """);
        var firstMethod = typeDeclaration.Members[0];
        var secondMethod = typeDeclaration.Members[1];

        var result = OrderingDeclarationUtilities.MoveRangeContainsDirectives(typeDeclaration, secondMethod, firstMethod);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that moving a static member past a static event field initializer is flagged as changing initializer execution order
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-007")]
    public void ChangesMemberOrderReturnsTrueWhenMemberIsMovedPastStaticEventFieldInitializer()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                public static event System.EventHandler E = Handler;

                                                                                private static readonly int _order = Register();

                                                                                private static System.EventHandler Handler => null;

                                                                                private static int Register()
                                                                                {
                                                                                    return 0;
                                                                                }
                                                                            }
                                                                            """);
        var eventField = typeDeclaration.Members.OfType<EventFieldDeclarationSyntax>().Single();
        var orderField = typeDeclaration.Members.OfType<FieldDeclarationSyntax>().Single();

        var changesOrder = OrderingDeclarationUtilities.ChangesMemberOrder(typeDeclaration, GetTypeSymbol(typeDeclaration), orderField, eventField);

        Assert.IsTrue(changesOrder);
    }

    /// <summary>
    /// Verifies that moving an instance member past an instance event field initializer is flagged as changing initializer execution order
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-007")]
    public void ChangesMemberOrderReturnsTrueWhenMemberIsMovedPastInstanceEventFieldInitializer()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                public event System.EventHandler E = Handler;

                                                                                private readonly int _order = Register();

                                                                                private static System.EventHandler Handler => null;

                                                                                private static int Register()
                                                                                {
                                                                                    return 0;
                                                                                }
                                                                            }
                                                                            """);
        var eventField = typeDeclaration.Members.OfType<EventFieldDeclarationSyntax>().Single();
        var orderField = typeDeclaration.Members.OfType<FieldDeclarationSyntax>().Single();

        var changesOrder = OrderingDeclarationUtilities.ChangesMemberOrder(typeDeclaration, GetTypeSymbol(typeDeclaration), orderField, eventField);

        Assert.IsTrue(changesOrder);
    }

    /// <summary>
    /// Verifies that moving an event field that carries an initializer past another initialized member is itself flagged as changing initializer execution order
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-007")]
    public void ChangesMemberOrderReturnsTrueWhenEventFieldWithInitializerIsMovedPastInitializedMember()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                private static readonly int _order = Register();

                                                                                public static event System.EventHandler E = Handler;

                                                                                private static System.EventHandler Handler => null;

                                                                                private static int Register()
                                                                                {
                                                                                    return 0;
                                                                                }
                                                                            }
                                                                            """);
        var orderField = typeDeclaration.Members.OfType<FieldDeclarationSyntax>().Single();
        var eventField = typeDeclaration.Members.OfType<EventFieldDeclarationSyntax>().Single();

        var changesOrder = OrderingDeclarationUtilities.ChangesMemberOrder(typeDeclaration, GetTypeSymbol(typeDeclaration), eventField, orderField);

        Assert.IsTrue(changesOrder);
    }

    /// <summary>
    /// Verifies that an event field without an initializer does not block a move, since it carries no runtime side effect
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ORDER-007")]
    public void ChangesMemberOrderReturnsFalseWhenPassedOverEventFieldHasNoInitializer()
    {
        var typeDeclaration = CoreSyntaxTestHelper.GetSingleTypeDeclaration("""
                                                                            internal class Sample
                                                                            {
                                                                                public static event System.EventHandler E;

                                                                                private static readonly int _order = Register();

                                                                                private static int Register()
                                                                                {
                                                                                    return 0;
                                                                                }
                                                                            }
                                                                            """);
        var eventField = typeDeclaration.Members.OfType<EventFieldDeclarationSyntax>().Single();
        var orderField = typeDeclaration.Members.OfType<FieldDeclarationSyntax>().Single();

        var changesOrder = OrderingDeclarationUtilities.ChangesMemberOrder(typeDeclaration, GetTypeSymbol(typeDeclaration), orderField, eventField);

        Assert.IsFalse(changesOrder);
    }

    /// <summary>
    /// Verifies that an operator or a conversion operator is static exactly when it carries the <c>static</c> modifier
    /// </summary>
    /// <param name="member">The operator or conversion operator declaration</param>
    /// <param name="expected">Whether the declaration is expected to be static</param>
    [TestMethod]
    [DataRow("public void operator +=(int x) { }", false, DisplayName = "Instance compound assignment operator")]
    [DataRow("public void operator ++() { }", false, DisplayName = "Instance increment operator")]
    [DataRow("public Sample operator -(Sample a, Sample b) => a;", false, DisplayName = "Binary operator without static")]
    [DataRow("public static Sample operator +(Sample a, int x) => a;", true, DisplayName = "Static binary operator")]
    [DataRow("public implicit operator int(Sample a) => 0;", false, DisplayName = "Conversion operator without static")]
    [DataRow("public static explicit operator long(Sample a) => 0;", true, DisplayName = "Static conversion operator")]
    [Requirement("RH7103-002")]
    public void IsStaticOfAnOperatorFollowsTheStaticModifier(string member, bool expected)
    {
        var memberDeclaration = CoreSyntaxTestHelper.GetSingleMember<BaseMethodDeclarationSyntax>($$"""
                                                                                                    public class Sample
                                                                                                    {
                                                                                                        {{member}}
                                                                                                    }
                                                                                                    """);

        Assert.AreEqual(expected, OrderingDeclarationUtilities.IsStatic(memberDeclaration));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the symbol a type declaration declares
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns>The declared type</returns>
    private static INamedTypeSymbol GetTypeSymbol(TypeDeclarationSyntax typeDeclaration)
    {
        return CSharpCompilation.Create("Test", [typeDeclaration.SyntaxTree])
                                .GetSemanticModel(typeDeclaration.SyntaxTree)
                                .GetDeclaredSymbol(typeDeclaration);
    }

    #endregion // Methods
}