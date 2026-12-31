using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer"/> on constructors: which constructor of the base
/// type matches
/// </summary>
[TestClass]
public class RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests : AnalyzerTestsBase<RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer>
{
    #region Properties

    /// <summary>
    /// Every pair of the reference kinds of a base and a derived parameter, and whether the two match
    /// </summary>
    private static IEnumerable<object[]> PairsOfReferenceKinds => [
                                                                      [string.Empty, string.Empty, true],
                                                                      [string.Empty, "ref", false],
                                                                      [string.Empty, "out", false],
                                                                      [string.Empty, "in", false],
                                                                      [string.Empty, "ref readonly", false],
                                                                      ["ref", string.Empty, false],
                                                                      ["ref", "ref", true],
                                                                      ["ref", "out", false],
                                                                      ["ref", "in", false],
                                                                      ["ref", "ref readonly", false],
                                                                      ["out", string.Empty, false],
                                                                      ["out", "ref", false],
                                                                      ["out", "out", true],
                                                                      ["out", "in", false],
                                                                      ["out", "ref readonly", false],
                                                                      ["in", string.Empty, false],
                                                                      ["in", "ref", false],
                                                                      ["in", "out", false],
                                                                      ["in", "in", true],
                                                                      ["in", "ref readonly", true],
                                                                      ["ref readonly", string.Empty, false],
                                                                      ["ref readonly", "ref", false],
                                                                      ["ref readonly", "out", false],
                                                                      ["ref readonly", "in", true],
                                                                      ["ref readonly", "ref readonly", true]
                                                                  ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification example of the reference kinds of a parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleComparesReferenceKinds()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  protected B()
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a counter
                                  /// </summary>
                                  /// <param name="counter">Counter</param>
                                  protected B(ref int counter)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a size
                                  /// </summary>
                                  /// <param name="size">Size</param>
                                  protected B(in long size)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a factor
                                  /// </summary>
                                  /// <param name="factor">Factor</param>
                                  protected B(ref readonly double factor)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Repeats the reference kinds
                              /// </summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(ref int counter)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(ref readonly long size)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(in double factor)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Takes other reference kinds
                              /// </summary>
                              public class E : B
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public E(int counter)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public E(ref long size)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public E(ref double factor)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Takes other reference kinds
                              /// </summary>
                              public class F : B
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public F(out int counter)
                                  {
                                      counter = 0;
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public F(long size)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies every pair of reference kinds: only equal ones, and <c>in</c> and <c>ref readonly</c> in both directions, match
    /// </summary>
    /// <param name="baseKind">Reference kind of the parameter of the base constructor</param>
    /// <param name="derivedKind">Reference kind of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the two match</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(PairsOfReferenceKinds))]
    [Requirement("RH8203-003")]
    public async Task VerifyEveryPairOfReferenceKinds(string baseKind, string derivedKind, bool isMatch)
    {
        var inheritdoc = GetInheritdoc(isMatch);
        var source = $$"""
                       /// <summary>Base</summary>
                       public class B
                       {
                           /// <summary>Creates</summary>
                           protected B()
                           {
                           }

                           /// <summary>Creates from a value</summary>
                           /// <param name="value">Value</param>
                           protected B({{baseKind}} int value) => throw null;
                       }

                       /// <summary>Derived</summary>
                       public class D : B
                       {
                           /// {{inheritdoc}}
                           public D({{derivedKind}} int value) => throw null;
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a constructor is reported when a single one of its three parameters has another reference kind, whatever its position
    /// </summary>
    /// <param name="parameters">Parameters of the reported constructor</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int first, ref int second, ref int third")]
    [DataRow("ref int first, int second, ref int third")]
    [DataRow("ref int first, ref int second, int third")]
    [Requirement("RH8203-003")]
    public async Task VerifyReferenceKindIsComparedAtEveryPosition(string parameters)
    {
        var source = $$"""
                       /// <summary>Base</summary>
                       public class B
                       {
                           /// <summary>Creates</summary>
                           protected B()
                           {
                           }

                           /// <summary>Creates from values</summary>
                           /// <param name="first">First</param>
                           /// <param name="second">Second</param>
                           /// <param name="third">Third</param>
                           protected B(ref int first, ref int second, ref int third)
                           {
                           }
                       }

                       /// <summary>Derived</summary>
                       public class D : B
                       {
                           /// {|RH8203:<inheritdoc/>|}
                           public D({{parameters}})
                           {
                           }

                           /// <inheritdoc/>
                           public D(ref int first, ref int second, ref int third)
                           {
                           }
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies one matching base constructor is enough, whatever its position among base constructors that do not match
    /// </summary>
    /// <param name="firstModifiers">Modifiers of the first base constructor</param>
    /// <param name="firstParameter">Parameter of the first base constructor</param>
    /// <param name="secondModifiers">Modifiers of the second base constructor</param>
    /// <param name="secondParameter">Parameter of the second base constructor</param>
    /// <param name="thirdModifiers">Modifiers of the third base constructor</param>
    /// <param name="thirdParameter">Parameter of the third base constructor</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("protected", "int value", "protected", "ref int value", "private", "long value")]
    [DataRow("protected", "ref int value", "protected", "int value", "private", "long value")]
    [DataRow("private", "long value", "protected", "ref int value", "protected", "int value")]
    [Requirement("RH8203-003")]
    public async Task VerifyOneMatchingBaseConstructorIsEnoughAtEveryPosition(string firstModifiers,
                                                                              string firstParameter,
                                                                              string secondModifiers,
                                                                              string secondParameter,
                                                                              string thirdModifiers,
                                                                              string thirdParameter)
    {
        var source = $$"""
                       /// <summary>Base</summary>
                       public class B
                       {
                           /// <summary>Creates</summary>
                           protected B()
                           {
                           }

                           {{firstModifiers}} B({{firstParameter}}) => throw null;

                           {{secondModifiers}} B({{secondParameter}}) => throw null;

                           {{thirdModifiers}} B({{thirdParameter}}) => throw null;
                       }

                       /// <summary>Derived</summary>
                       public class D : B
                       {
                           /// <inheritdoc/>
                           public D(int value)
                           {
                           }

                           /// {|RH8203:<inheritdoc/>|}
                           public D(long value)
                           {
                           }
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of the types of a parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleComparesParameterTypes()
    {
        const string source = """
                              #nullable enable
                              using System.Collections.Generic;

                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  protected B()
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a point
                                  /// </summary>
                                  /// <param name="point">Point</param>
                                  protected B((int X, int Y) point)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a value
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  protected B(object value)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from names
                                  /// </summary>
                                  /// <param name="names">Names</param>
                                  protected B(List<string> names)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a count
                                  /// </summary>
                                  /// <param name="count">Count</param>
                                  protected B(int count)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Repeats the parameter types
                              /// </summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D((int A, int B) point)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(dynamic value)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(List<string?> names)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D((int X, long Y) point)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(int? count)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies two parameter types that differ only in <c>dynamic</c>, the name of a native integer, or the
    /// nullability of a reference type, at any depth of the type, match, as the compiler refuses two constructors of
    /// one class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("object[]", "dynamic[]", true)]
    [DataRow("dynamic", "object", true)]
    [DataRow("List<object>", "List<dynamic>", true)]
    [DataRow("G<object>.N", "G<dynamic>.N", true)]
    [DataRow("IntPtr", "nint", true)]
    [DataRow("nuint[]", "UIntPtr[]", true)]
    [DataRow("string", "string?", true)]
    [DataRow("string?[]", "string[]?", true)]
    [Requirement("RH8203-003")]
    public async Task VerifyDifferentlyWrittenParameterTypesMatch(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies two parameter types that are or hold tuples match exactly when the compiler refuses two constructors of
    /// one class that differ only in them, at any depth of the type
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("(int A, int B)?", "(int C, int D)?", true)]
    [DataRow("G<(int A, int B)>.N", "G<(int C, int D)>.N", true)]
    [DataRow("(int A, int B)", "ValueTuple<int, int>", true)]
    [DataRow("ValueTuple<int, int>", "(int A, int B)", true)]
    [DataRow("(int, int)", "(int A, int B)", true)]
    [DataRow("(int A, int B, int C, int D, int E, int F, int G, int H)", "(int, int, int, int, int, int, int, int)", true)]
    [DataRow("((int A, int B) E, object F)", "((int C, int D) G, dynamic H)", true)]
    [DataRow("(int A, int B)", "(int A, int B)?", false)]
    [DataRow("(int A, int B)", "(int A, int B, int C)", false)]
    [DataRow("(object A, object B)", "(string A, string B)", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyTupleParameterTypesMatchWhenTheCompilerRefusesTwoConstructors(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies two parameter types that differ in an array rank, a pointer, a type argument, or the type itself do not
    /// match, as the compiler accepts two constructors of one class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int[]", "int[,]", false)]
    [DataRow("int[]", "int[][]", false)]
    [DataRow("int*", "void*", false)]
    [DataRow("int*", "int**", false)]
    [DataRow("List<int>", "List<long>", false)]
    [DataRow("List<int>", "List<int?>", false)]
    [DataRow("List<object>", "IList<dynamic>", false)]
    [DataRow("G<int>.N", "G<long>.N", false)]
    [DataRow("dynamic", "string", false)]
    [DataRow("nint", "nuint", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyDifferentParameterTypesDoNotMatch(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies the specification example of function pointer types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleComparesFunctionPointerTypes()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public unsafe class B
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  protected B()
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from an action
                                  /// </summary>
                                  /// <param name="action">Action</param>
                                  protected B(delegate*<ref int, void> action)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a source
                                  /// </summary>
                                  /// <param name="source">Source</param>
                                  protected B(delegate*<ref long> source)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Derived
                              /// </summary>
                              public unsafe class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(delegate*<out int, void> action)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(delegate*<ref readonly long> source)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(delegate*<int, void> action)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(delegate*<long> source)
                                  {
                                  }
                              }
                              """;

        await Verify(source, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies two function pointer types that differ only in how a parameter or the return value is passed by
    /// reference match, as the compiler refuses two constructors of one class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate*<ref int, void>", "delegate*<in int, void>", true)]
    [DataRow("delegate*<in int, void>", "delegate*<ref int, void>", true)]
    [DataRow("delegate*<ref int, void>", "delegate*<ref readonly int, void>", true)]
    [DataRow("delegate*<out int, void>", "delegate*<in int, void>", true)]
    [DataRow("delegate*<out int, void>", "delegate*<ref readonly int, void>", true)]
    [DataRow("delegate*<in int, void>", "delegate*<ref readonly int, void>", true)]
    [DataRow("delegate*<ref readonly long>", "delegate*<ref long>", true)]
    [Requirement("RH8203-003")]
    public async Task VerifyFunctionPointerTypesThatDifferInTheKindOfReferenceMatch(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies two function pointer types of which only one passes a parameter or the return value by reference do not
    /// match, as the compiler accepts two constructors of one class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate*<in int, void>", "delegate*<int, void>", false)]
    [DataRow("delegate*<int, void>", "delegate*<out int, void>", false)]
    [DataRow("delegate*<int, void>", "delegate*<ref readonly int, void>", false)]
    [DataRow("delegate*<ref readonly long>", "delegate*<long>", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyFunctionPointerTypesThatDifferInPassingByReferenceDoNotMatch(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies two types that hold function pointers match exactly when the compiler refuses two constructors of one
    /// class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate*<ref int, void>[]", "delegate*<in int, void>[]", true)]
    [DataRow("List<delegate*<ref int, void>[]>", "List<delegate*<in int, void>[]>", true)]
    [DataRow("G<delegate*<ref int, void>[]>.N", "G<delegate*<in int, void>[]>.N", true)]
    [DataRow("delegate*<ref int, void>*", "delegate*<in int, void>*", true)]
    [DataRow("(delegate*<ref int, void>[] A, int B)", "(delegate*<in int, void>[] C, int D)", true)]
    [DataRow("delegate*<delegate*<ref int, void>, void>", "delegate*<delegate*<out int, void>, void>", true)]
    [DataRow("delegate*<delegate*<ref int, void>>", "delegate*<delegate*<out int, void>>", true)]
    [DataRow("delegate*<delegate*<ref int, void>, void>", "delegate*<delegate*<int, void>, void>", false)]
    [DataRow("List<delegate*<ref int, void>[]>", "List<delegate*<int, void>[]>", false)]
    [DataRow("delegate*<ref int, void>", "delegate*<in int, void>*", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyTypesThatHoldFunctionPointersMatchWhenTheCompilerRefusesTwoConstructors(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies two function pointer types that differ in the types or the number of their parameters or in their
    /// return type match exactly when the compiler refuses two constructors of one class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate*<object, void>", "delegate*<dynamic, void>", true)]
    [DataRow("delegate*<(int A, int B)>", "delegate*<(int C, int D)>", true)]
    [DataRow("delegate*<string, void>", "delegate*<string?, void>", true)]
    [DataRow("delegate*<ref (int A, int B), void>", "delegate*<in (int C, int D), void>", true)]
    [DataRow("delegate*<ref object, ref long>", "delegate*<out dynamic, ref readonly long>", true)]
    [DataRow("delegate*<ref int, void>", "delegate*<in long, void>", false)]
    [DataRow("delegate*<ref int>", "delegate*<ref readonly long>", false)]
    [DataRow("delegate*<ref int, void>", "delegate*<in int, int, void>", false)]
    [DataRow("delegate*<ref int, int, void>", "delegate*<int, in int, void>", false)]
    [DataRow("delegate*<ref int, void>", "delegate*<in int, int>", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyFunctionPointerTypesWithOtherTypesMatchWhenTheCompilerRefusesTwoConstructors(string baseType,
                                                                                                         string derivedType,
                                                                                                         bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies two function pointer types with calling conventions match exactly when the compiler refuses two
    /// constructors of one class that differ only in them
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate* unmanaged[Cdecl]<ref int, void>", "delegate* unmanaged[Cdecl]<in int, void>", true)]
    [DataRow("delegate* unmanaged[Cdecl, SuppressGCTransition]<void>", "delegate* unmanaged[SuppressGCTransition, Cdecl]<void>", true)]
    [DataRow("delegate*<int, void>", "delegate* unmanaged<int, void>", false)]
    [DataRow("delegate*<ref int, void>", "delegate* unmanaged<in int, void>", false)]
    [DataRow("delegate* unmanaged[Cdecl]<ref int, void>", "delegate* unmanaged[Stdcall]<in int, void>", false)]
    [DataRow("delegate* unmanaged<ref int, void>", "delegate* unmanaged[SuppressGCTransition]<in int, void>", false)]
    [DataRow("delegate* unmanaged[Cdecl, SuppressGCTransition]<void>", "delegate* unmanaged[SuppressGCTransition]<void>", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyFunctionPointerTypesWithCallingConventionsMatchWhenTheCompilerRefusesTwoConstructors(string baseType,
                                                                                                                 string derivedType,
                                                                                                                 bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, TestReferenceAssemblies.Value);
    }

    /// <summary>
    /// Verifies the specification example of <c>nint</c> and <c>IntPtr</c> on a target framework that makes them two types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleMatchesNativeIntegerAndPointerStructure()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  protected B()
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a handle
                                  /// </summary>
                                  /// <param name="handle">Handle</param>
                                  protected B(System.IntPtr handle)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Derived
                              /// </summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(nint handle)
                                  {
                                  }
                              }
                              """;

        await Verify(source, static test => test.ReferenceAssemblies = ReferenceAssemblies.NetStandard.NetStandard20);
    }

    /// <summary>
    /// Verifies native integers and pointer structures match exactly when the compiler refuses two constructors of one
    /// class that differ only in them, on a target framework that makes them two types
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("nint", "IntPtr", true)]
    [DataRow("UIntPtr", "nuint", true)]
    [DataRow("nuint", "UIntPtr", true)]
    [DataRow("List<IntPtr>", "List<nint>", true)]
    [DataRow("IntPtr[]", "nint[]", true)]
    [DataRow("(IntPtr A, int B)", "(nint C, int D)", true)]
    [DataRow("IntPtr", "nuint", false)]
    [DataRow("nint", "UIntPtr", false)]
    [DataRow("List<IntPtr>", "List<int>", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyNativeIntegerTypesOnFrameworkThatMakesThemTwoTypes(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, ReferenceAssemblies.NetStandard.NetStandard20);
    }

    /// <summary>
    /// Verifies function pointer types with native integers and pointer structures match exactly when the compiler
    /// refuses two constructors of one class that differ only in them, on a target framework that makes them two types
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the compiler refuses two constructors of one class that differ only in them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate*<IntPtr, void>", "delegate*<nint, void>", true)]
    [DataRow("delegate*<ref IntPtr, void>", "delegate*<in nint, void>", true)]
    [DataRow("delegate*<ref IntPtr, void>", "delegate*<nint, void>", false)]
    [Requirement("RH8203-003")]
    public async Task VerifyNativeIntegerTypesInFunctionPointersOnFrameworkThatMakesThemTwoTypes(string baseType, string derivedType, bool isMatch)
    {
        await VerifyParameterTypes(baseType, derivedType, isMatch, ReferenceAssemblies.NetStandard.NetStandard20);
    }

    /// <summary>
    /// Verifies the parameters of a generic base type are compared after its type arguments are substituted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifyConstructorsOfSubstitutedBaseType()
    {
        const string source = """
                              /// <summary>Base</summary>
                              /// <typeparam name="T">Type</typeparam>
                              public class G<T>
                              {
                                  /// <summary>Creates</summary>
                                  protected G()
                                  {
                                  }

                                  /// <summary>Creates from a value</summary>
                                  /// <param name="value">Value</param>
                                  protected G(ref T value)
                                  {
                                  }

                                  /// <summary>Creates from values</summary>
                                  /// <param name="values">Values</param>
                                  protected G(T[] values)
                                  {
                                  }
                              }

                              /// <summary>Derived</summary>
                              public class D : G<(int A, int B)>
                              {
                                  /// <inheritdoc/>
                                  public D(ref (int C, int D) value)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D((int A, int B) value)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D((int C, int D)[] values)
                                  {
                                  }
                              }

                              /// <summary>Generic derived</summary>
                              /// <typeparam name="T">Type</typeparam>
                              public class E<T> : G<T>
                              {
                                  /// <inheritdoc/>
                                  public E(ref T value)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public E(T value)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of the accessibility within one assembly and of a static constructor
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleJudgesAccessibilityAndStaticConstructor()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  static B()
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a name
                                  /// </summary>
                                  /// <param name="name">Name</param>
                                  protected B(string name)
                                  {
                                  }

                                  private B(int count)
                                  {
                                  }

                                  /// <summary>
                                  /// Nested
                                  /// </summary>
                                  public class Nested : B
                                  {
                                      /// {|RH8203:<inheritdoc/>|}
                                      public Nested()
                                          : base(0)
                                      {
                                      }

                                      /// <inheritdoc/>
                                      public Nested(int count)
                                          : base(count)
                                      {
                                      }
                                  }
                              }

                              /// <summary>
                              /// Derived
                              /// </summary>
                              public class D : B
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public D()
                                      : base(string.Empty)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(string name)
                                      : base(name)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(int count)
                                      : base(string.Empty)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a constructor that repeats a <c>private</c> base constructor is reported, also when the two types are nested in the same
    /// type, and that one that repeats an accessible base constructor is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifyConstructorRepeatingPrivateBaseConstructorIsReported()
    {
        const string source = """
                              /// <summary>Base</summary>
                              public class B
                              {
                                  /// <summary>Creates</summary>
                                  protected B()
                                  {
                                  }

                                  private B(int count)
                                  {
                                  }

                                  /// <summary>Creates from a size</summary>
                                  /// <param name="size">Size</param>
                                  protected B(long size)
                                  {
                                  }
                              }

                              /// <summary>Derived</summary>
                              public class D : B
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(int count)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(long size)
                                  {
                                  }
                              }

                              /// <summary>Outer</summary>
                              public class Outer
                              {
                                  /// <summary>Base</summary>
                                  public class Inner
                                  {
                                      /// <summary>Creates from a count</summary>
                                      /// <param name="count">Count</param>
                                      protected Inner(int count)
                                      {
                                      }

                                      private Inner()
                                      {
                                      }
                                  }

                                  /// <summary>Sibling</summary>
                                  public class Sibling : Inner
                                  {
                                      /// {|RH8203:<inheritdoc/>|}
                                      public Sibling()
                                          : base(0)
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a type nested in its base type, at any depth and also when the base type is generic, matches a <c>private</c> constructor
    /// of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifyConstructorOfTypeNestedInBaseTypeMatchesPrivateConstructor()
    {
        const string source = """
                              /// <summary>Base</summary>
                              public class B
                              {
                                  private B(int count)
                                  {
                                  }

                                  /// <summary>Middle</summary>
                                  public class Middle
                                  {
                                      /// <summary>Nested</summary>
                                      public class Nested : B
                                      {
                                          /// <inheritdoc/>
                                          public Nested(int count)
                                              : base(count)
                                          {
                                          }

                                          /// {|RH8203:<inheritdoc/>|}
                                          public Nested(ref int count)
                                              : base(count)
                                          {
                                          }
                                      }
                                  }
                              }

                              /// <summary>Generic base</summary>
                              /// <typeparam name="T">Type</typeparam>
                              public class G<T>
                              {
                                  private G(T[] values)
                                  {
                                  }

                                  /// <summary>Nested</summary>
                                  public class Nested : G<int>
                                  {
                                      /// <inheritdoc/>
                                      public Nested(int[] values)
                                          : base(values)
                                      {
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a parameterless constructor and a copy constructor that the compiler adds to the base type match, also next to a static
    /// constructor
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifyConstructorsTheCompilerAddsMatch()
    {
        const string source = """
                              /// <summary>Base</summary>
                              public class B
                              {
                                  static B()
                                  {
                                  }
                              }

                              /// <summary>Derived</summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D()
                                  {
                                  }
                              }

                              /// <summary>Abstract base</summary>
                              public abstract class A
                              {
                              }

                              /// <summary>Derived</summary>
                              public class E : A
                              {
                                  /// <inheritdoc/>
                                  public E()
                                  {
                                  }
                              }

                              /// <summary>Base record</summary>
                              public record R;

                              /// <summary>Derived record</summary>
                              public record S : R
                              {
                                  /// <inheritdoc/>
                                  public S(R original)
                                      : base(original)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public S(ref R original)
                                      : base(original)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a primary and a partial constructor of the base type are compared like any other constructor, and that the copy
    /// constructor of a derived record, whose parameter is the derived type, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifyPrimaryAndPartialBaseConstructors()
    {
        const string source = """
                              /// <summary>Base</summary>
                              /// <param name="size">Size</param>
                              public class P(ref readonly long size)
                              {
                                  /// <summary>Size</summary>
                                  public long Size { get; } = size;
                              }

                              /// <summary>Derived</summary>
                              public class Q : P
                              {
                                  /// <inheritdoc/>
                                  public Q(in long size)
                                      : base(in size)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public Q(long size)
                                      : base(in size)
                                  {
                                  }
                              }

                              /// <summary>Base record</summary>
                              /// <param name="Count">Count</param>
                              public record R(int Count);

                              /// <summary>Derived record</summary>
                              public record S : R
                              {
                                  /// <inheritdoc/>
                                  public S(int count)
                                      : base(count)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  protected S(S original)
                                      : base(original)
                                  {
                                  }
                              }

                              /// <summary>Partial base</summary>
                              public partial class T
                              {
                                  /// <summary>Creates</summary>
                                  /// <param name="count">Count</param>
                                  protected partial T(ref int count);

                                  protected partial T(ref int count)
                                  {
                                  }
                              }

                              /// <summary>Derived</summary>
                              public class U : T
                              {
                                  /// <inheritdoc/>
                                  public U(ref int count)
                                      : base(ref count)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public U(int count)
                                      : base(ref count)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the first file of the specification example of an <c>internal</c> and a <c>private protected</c> constructor, whose types
    /// are in one assembly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleMatchesInternalConstructorsInSameAssembly()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  protected B()
                                  {
                                  }

                                  internal B(int count)
                                  {
                                  }

                                  private protected B(long size)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Derived in the same assembly
                              /// </summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(int count)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(long size)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies both files of the specification example of an <c>internal</c> and a <c>private protected</c> constructor, each in an
    /// assembly of its own
    /// </summary>
    /// <param name="isCompiled">Whether the base type comes from a compiled assembly instead of a referenced project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleReportsInternalConstructorsOfAnotherAssembly(bool isCompiled)
    {
        const string baseSource = """
                                  /// <summary>
                                  /// Base
                                  /// </summary>
                                  public class B
                                  {
                                      /// <summary>
                                      /// Creates
                                      /// </summary>
                                      protected B()
                                      {
                                      }

                                      internal B(int count)
                                      {
                                      }

                                      private protected B(long size)
                                      {
                                      }
                                  }

                                  /// <summary>
                                  /// Derived in the same assembly
                                  /// </summary>
                                  public class D : B
                                  {
                                      /// <inheritdoc/>
                                      public D(int count)
                                      {
                                      }

                                      /// <inheritdoc/>
                                      public D(long size)
                                      {
                                      }
                                  }
                                  """;

        const string derivedSource = """
                                     /// <summary>
                                     /// Derived in another assembly
                                     /// </summary>
                                     public class E : B
                                     {
                                         /// {|RH8203:<inheritdoc/>|}
                                         public E(int count)
                                         {
                                         }

                                         /// {|RH8203:<inheritdoc/>|}
                                         public E(long size)
                                         {
                                         }
                                     }
                                     """;

        await VerifyAcrossAssemblies(baseSource, derivedSource, isCompiled);
    }

    /// <summary>
    /// Verifies a constructor that repeats a <c>private</c> base constructor of another assembly is reported and one that repeats a
    /// <c>protected internal</c> one is not
    /// </summary>
    /// <param name="isCompiled">Whether the base type comes from a compiled assembly instead of a referenced project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    [Requirement("RH8203-003")]
    public async Task VerifyPrivateAndProtectedInternalConstructorsOfAnotherAssembly(bool isCompiled)
    {
        const string baseSource = """
                                  /// <summary>Base</summary>
                                  public class B
                                  {
                                      /// <summary>Creates</summary>
                                      protected B()
                                      {
                                      }

                                      private B(string name)
                                      {
                                      }

                                      internal B(int count)
                                      {
                                      }

                                      private protected B(long size)
                                      {
                                      }

                                      /// <summary>Creates from a factor</summary>
                                      /// <param name="factor">Factor</param>
                                      protected internal B(double factor)
                                      {
                                      }
                                  }
                                  """;

        const string derivedSource = """
                                     /// <summary>Derived in another assembly</summary>
                                     public class E : B
                                     {
                                         /// {|RH8203:<inheritdoc/>|}
                                         public E(string name)
                                         {
                                         }

                                         /// {|RH8203:<inheritdoc/>|}
                                         public E(int count)
                                         {
                                         }

                                         /// {|RH8203:<inheritdoc/>|}
                                         public E(long size)
                                         {
                                         }

                                         /// <inheritdoc/>
                                         public E(double factor)
                                         {
                                         }
                                     }
                                     """;

        await VerifyAcrossAssemblies(baseSource, derivedSource, isCompiled);
    }

    /// <summary>
    /// Verifies <c>internal</c> and <c>private protected</c> base constructors of another assembly match when its internals are visible, and
    /// a <c>private</c> one does not
    /// </summary>
    /// <param name="isCompiled">Whether the base type comes from a compiled assembly instead of a referenced project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    [Requirement("RH8203-003")]
    public async Task VerifyConstructorsOfAnotherAssemblyWhoseInternalsAreVisible(bool isCompiled)
    {
        const string baseSource = """
                                  [assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestProject")]

                                  /// <summary>Base</summary>
                                  public class B
                                  {
                                      /// <summary>Creates</summary>
                                      protected B()
                                      {
                                      }

                                      private B(string name)
                                      {
                                      }

                                      internal B(int count)
                                      {
                                      }

                                      private protected B(long size)
                                      {
                                      }

                                      /// <summary>Creates from a factor</summary>
                                      /// <param name="factor">Factor</param>
                                      protected internal B(double factor)
                                      {
                                      }
                                  }
                                  """;

        const string derivedSource = """
                                     /// <summary>Derived in another assembly</summary>
                                     public class E : B
                                     {
                                         /// {|RH8203:<inheritdoc/>|}
                                         public E(string name)
                                         {
                                         }

                                         /// <inheritdoc/>
                                         public E(int count)
                                         {
                                         }

                                         /// <inheritdoc/>
                                         public E(long size)
                                         {
                                         }

                                         /// <inheritdoc/>
                                         public E(double factor)
                                         {
                                         }
                                     }
                                     """;

        await VerifyAcrossAssemblies(baseSource, derivedSource, isCompiled);
    }

    /// <summary>
    /// Verifies the specification example of a name, a default value, an attribute, <c>params</c>, and <c>scoped</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleIgnoresOtherParameterDifferences()
    {
        const string source = """
                              using System.Runtime.InteropServices;

                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates from numbers
                                  /// </summary>
                                  /// <param name="numbers">Numbers</param>
                                  protected B(params int[] numbers)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a counter
                                  /// </summary>
                                  /// <param name="counter">Counter</param>
                                  protected B(ref int counter)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from a factor
                                  /// </summary>
                                  /// <param name="factor">Factor</param>
                                  protected B(double factor = 1)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Derived
                              /// </summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(int[] values)
                                      : base(values)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(scoped ref int counter)
                                      : base(ref counter)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D([Optional] double value)
                                      : base(value)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of <c>__arglist</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifySpecificationExampleComparesArgumentLists()
    {
        const string source = """
                              /// <summary>
                              /// Base
                              /// </summary>
                              public class B
                              {
                                  /// <summary>
                                  /// Creates from a count
                                  /// </summary>
                                  /// <param name="count">Count</param>
                                  public B(int count)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates from any arguments
                                  /// </summary>
                                  public B(__arglist)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Repeats the argument list
                              /// </summary>
                              public class D : B
                              {
                                  /// <inheritdoc/>
                                  public D(__arglist)
                                      : base(0)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Takes no argument list
                              /// </summary>
                              public class E : B
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public E()
                                      : base(0)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies an <c>__arglist</c> behind another parameter counts, and that a constructor with an <c>__arglist</c> does not match a base
    /// constructor without one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8203-003")]
    public async Task VerifyArgumentListCountsNextToOtherParametersAndInBothDirections()
    {
        const string source = """
                              /// <summary>Base</summary>
                              public class B
                              {
                                  /// <summary>Creates</summary>
                                  protected B()
                                  {
                                  }

                                  /// <summary>Creates from a count and any arguments</summary>
                                  /// <param name="count">Count</param>
                                  protected B(int count, __arglist)
                                  {
                                  }

                                  /// <summary>Creates from a size</summary>
                                  /// <param name="size">Size</param>
                                  protected B(long size)
                                  {
                                  }
                              }

                              /// <summary>Derived</summary>
                              public class D : B
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(__arglist)
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public D(int count, __arglist)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(int count)
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  public D(long size, __arglist)
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the element a derived constructor carries, marked as reported unless its constructor matches one of the base type
    /// </summary>
    /// <param name="isMatch">Whether the constructor matches one of the base type</param>
    /// <returns>The element, with markup when it is reported</returns>
    private static string GetInheritdoc(bool isMatch)
    {
        return isMatch ? "<inheritdoc/>" : "{|RH8203:<inheritdoc/>|}";
    }

    /// <summary>
    /// Verifies that the compiler refuses two constructors of one class with the two parameter types exactly when they are
    /// expected to match, and that a derived constructor with one of them is reported exactly when they are not
    /// </summary>
    /// <param name="baseType">Type of the parameter of the base constructor</param>
    /// <param name="derivedType">Type of the parameter of the derived constructor</param>
    /// <param name="isMatch">Whether the two types are expected to match</param>
    /// <param name="referenceAssemblies">Reference assemblies of the target framework</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyParameterTypes(string baseType, string derivedType, bool isMatch, ReferenceAssemblies referenceAssemblies)
    {
        const string header = """
                              #nullable enable
                              using System;
                              using System.Collections.Generic;

                              /// <summary>Outer</summary>
                              /// <typeparam name="T">Type</typeparam>
                              public class G<T>
                              {
                                  /// <summary>Nested</summary>
                                  public class N
                                  {
                                  }
                              }

                              """;

        var bothInOneClass = $$"""
                               {{header}}
                               public unsafe class C
                               {
                                   public C({{baseType}} value)
                                   {
                                   }

                                   public C({{derivedType}} value)
                                   {
                                   }
                               }
                               """;
        var inheritdoc = GetInheritdoc(isMatch);
        var source = $$"""
                       {{header}}
                       /// <summary>Base</summary>
                       public unsafe class B
                       {
                           /// <summary>Creates</summary>
                           protected B()
                           {
                           }

                           /// <summary>Creates from a value</summary>
                           /// <param name="value">Value</param>
                           protected B({{baseType}} value)
                           {
                           }
                       }

                       /// <summary>Derived</summary>
                       public unsafe class D : B
                       {
                           /// {{inheritdoc}}
                           public D({{derivedType}} value)
                           {
                           }
                       }
                       """;

        Assert.AreSequenceEqual(isMatch ? ["CS0111"] : [],
                                await GetCompilerErrors(bothInOneClass, referenceAssemblies).ConfigureAwait(false),
                                "The compiler must refuse the two constructors in one class exactly when they match.");

        await Verify(source,
                     test =>
                     {
                         test.ReferenceAssemblies = referenceAssemblies;
                         test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject);
                     });
    }

    /// <summary>
    /// Gets the IDs of the errors the compiler reports for a source
    /// </summary>
    /// <param name="source">Source</param>
    /// <param name="referenceAssemblies">Reference assemblies of the target framework</param>
    /// <returns>The IDs of the errors</returns>
    private static async Task<IReadOnlyList<string>> GetCompilerErrors(string source, ReferenceAssemblies referenceAssemblies)
    {
        var references = await referenceAssemblies.ResolveAsync(LanguageNames.CSharp, CancellationToken.None).ConfigureAwait(false);
        var compilation = CSharpCompilation.Create("Both",
                                                   [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest))],
                                                   references,
                                                   new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));

        return [
                   .. compilation.GetDiagnostics()
                                 .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                                 .Select(static diagnostic => diagnostic.Id)
               ];
    }

    /// <summary>
    /// Verifies the diagnostics of a derived type whose base type is in another assembly
    /// </summary>
    /// <param name="baseSource">Source of the assembly with the base type</param>
    /// <param name="derivedSource">Source of the assembly with the derived type, with markup</param>
    /// <param name="isCompiled">Whether the assembly with the base type is referenced as a compiled assembly instead of as a project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyAcrossAssemblies(string baseSource, string derivedSource, bool isCompiled)
    {
        var compiledReference = isCompiled ? await CompiledAssemblyReference.CreateAsync("Library", baseSource).ConfigureAwait(false) : null;

        await Verify(derivedSource,
                     test =>
                     {
                         if (compiledReference != null)
                         {
                             test.TestState.AdditionalReferences.Add(compiledReference);
                         }
                         else
                         {
                             test.TestState.AdditionalProjects["Library"].Sources.Add(("/Library/Test0.cs", baseSource));
                             test.TestState.AdditionalProjectReferences.Add("Library");
                         }
                     });
    }

    #endregion // Methods
}