using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer"/>
/// </summary>
[TestClass]
public class RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzerTests : AnalyzerTestsBase<RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer>
{
    #region Constants

    /// <summary>
    /// The global analyzer option of a project that the build marks as a test project
    /// </summary>
    private const string TestProject = "build_property.IsTestProject = true";

    /// <summary>
    /// Example of RH2011-001: a type without a test attribute that uses the temporary directory
    /// </summary>
    private const string TypeWithoutTestAttribute = """
                                                    using System.IO;

                                                    class C
                                                    {
                                                        void M()
                                                        {
                                                            var directory = {|RH2011:Path.GetTempPath|}();
                                                        }
                                                    }
                                                    """;

    #endregion // Constants

    #region Tests — judged code (RH2011-001)

    /// <summary>
    /// Verifies that a type without a test attribute is judged when one of the two MSBuild properties marks the project as a
    /// test project
    /// </summary>
    /// <param name="globalConfiguration">Global analyzer options of the project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-001")]
    [DataRow(TestProject)]
    [DataRow("build_property.IsTestProject = TRUE")]
    [DataRow("build_property.IsTestProject = \nbuild_property.IsTestingPlatformApplication = true")]
    public async Task CodeOfATestProjectIsJudged(string globalConfiguration)
    {
        await VerifyInProject(TypeWithoutTestAttribute, globalConfiguration);
    }

    /// <summary>
    /// Verifies that the same type is not judged when the build does not mark the project as a test project
    /// </summary>
    /// <param name="globalConfiguration">Global analyzer options of the project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-001")]
    [DataRow("")]
    [DataRow("build_property.IsTestProject = false\nbuild_property.IsTestingPlatformApplication = false")]
    [DataRow("build_property.IsTestProject = \nbuild_property.IsTestingPlatformApplication = ")]
    public async Task CodeOutsideATestProjectIsNotJudged(string globalConfiguration)
    {
        await VerifyInProject(RemoveMarkup(TypeWithoutTestAttribute), globalConfiguration);
    }

    /// <summary>
    /// Verifies that a project without any global analyzer options is not judged, as one that loads the analyzer without
    /// the package's build files
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-001")]
    public async Task CodeWithoutGlobalOptionsIsNotJudged()
    {
        await Verify(RemoveMarkup(TypeWithoutTestAttribute));
    }

    /// <summary>
    /// Verifies that a test base class in a project that only uses a test framework is not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-001")]
    public async Task TestBaseClassOutsideATestProjectIsNotJudged()
    {
        const string source = """
                              using System;
                              using System.IO;

                              using Microsoft.VisualStudio.TestTools.UnitTesting;

                              namespace Microsoft.VisualStudio.TestTools.UnitTesting
                              {
                                  class TestClassAttribute : Attribute
                                  {
                                  }
                              }

                              [TestClass]
                              abstract class TestBase
                              {
                                  protected string Directory { get; } = Path.GetTempPath();
                              }
                              """;

        await VerifyInProject(source, "build_property.IsTestProject = false");
    }

    /// <summary>
    /// Verifies that every file of a test project is judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-001")]
    public async Task EveryFileOfATestProjectIsJudged()
    {
        const string helper = """
                              static class Helper
                              {
                                  static string M() => {|RH2011:System.IO.Path.GetTempFileName|}();
                              }
                              """;

        await VerifyInTestProject(TypeWithoutTestAttribute, static test => test.TestState.Sources.Add(("Helper.cs", helper)));
    }

    #endregion // Tests — judged code (RH2011-001)

    #region Tests — calls (RH2011-002)

    /// <summary>
    /// Verifies that a call of each of the four methods is reported, in a field, a property, and a method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallsOfEveryListedMethodAreReported()
    {
        const string source = """
                              using System.IO;

                              using Microsoft.VisualBasic.FileIO;

                              class C
                              {
                                  string _field = {|RH2011:Path.GetTempPath|}();

                                  string Property { get; } = {|RH2011:System.IO.Path.GetTempPath|}();

                                  void M()
                                  {
                                      var file = {|RH2011:Path.GetTempFileName|}();
                                      var directory = {|RH2011:Directory.CreateTempSubdirectory|}();
                                      var named = {|RH2011:Directory.CreateTempSubdirectory|}("prefix");
                                      var other = {|RH2011:FileSystem.GetTempFileName|}();
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a call with a <see langword="dynamic"/> argument is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallWithDynamicArgumentIsReported()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M(dynamic prefix)
                                  {
                                      var directory = {|RH2011:Directory.CreateTempSubdirectory|}(prefix);
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a call is reported in a statement and in the kinds of expressions a member body holds
    /// </summary>
    /// <param name="member">Member that holds the call, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    [DataRow("void M() { {|RH2011:Path.GetTempPath|}(); }")]
    [DataRow("string M() { return {|RH2011:Path.GetTempPath|}(); }")]
    [DataRow("string M() => $\"{{|RH2011:Path.GetTempPath|}()}/x\";")]
    [DataRow("int M() => {|RH2011:Path.GetTempPath|}().Length;")]
    [DataRow("string M() => {|RH2011:Path.GetTempPath|}()?.Trim();")]
    [DataRow("(string, int) M() => ({|RH2011:Path.GetTempPath|}(), 1);")]
    [DataRow("int M() => {|RH2011:Path.GetTempPath|}() switch { \"\" => 1, _ => 2 };")]
    public async Task CallInExpressionIsReported(string member)
    {
        await VerifyInTestProject($$"""
                                    using System.IO;

                                    class C
                                    {
                                        {{member}}
                                    }
                                    """);
    }

    /// <summary>
    /// Verifies that a call is reported in a lambda, an expression tree, a local function, an iterator, and a
    /// constructor initializer
    /// </summary>
    /// <param name="member">Member that holds the call, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    [DataRow("Func<string> M() => () => {|RH2011:Path.GetTempPath|}();")]
    [DataRow("Expression<Func<string>> M() => () => {|RH2011:Path.GetTempPath|}();")]
    [DataRow("string M() { return Get(); static string Get() => {|RH2011:Path.GetTempPath|}(); }")]
    [DataRow("IEnumerable<string> M() { yield return {|RH2011:Path.GetTempPath|}(); }")]
    [DataRow("C() : this({|RH2011:Path.GetTempPath|}()) { } C(string directory) { }")]
    public async Task CallInNestedFunctionOrInitializerIsReported(string member)
    {
        await VerifyInTestProject($$"""
                                    using System;
                                    using System.Collections.Generic;
                                    using System.IO;
                                    using System.Linq.Expressions;

                                    class C
                                    {
                                        {{member}}
                                    }
                                    """);
    }

    /// <summary>
    /// Verifies that a call in the base call of a primary constructor is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallInPrimaryConstructorBaseIsReported()
    {
        const string source = """
                              using System.IO;

                              class Base(string directory)
                              {
                                  string Directory { get; } = directory;
                              }

                              class Derived() : Base({|RH2011:Path.GetTempPath|}());
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a call in a top-level statement is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallInTopLevelStatementIsReported()
    {
        const string source = """
                              using System;
                              using System.IO;

                              Console.WriteLine({|RH2011:Path.GetTempPath|}());
                              """;

        await VerifyInTestProject(source, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    #endregion // Tests — calls (RH2011-002)

    #region Tests — spelling (RH2011-002)

    /// <summary>
    /// Verifies that a call is reported through <c>using static</c> and through a <c>using</c> alias of the type and of its
    /// namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallsThroughUsingStaticAndAliasesAreReported()
    {
        const string source = """
                              using static System.IO.Path;

                              using P = System.IO.Path;
                              using S = System.IO;

                              class C
                              {
                                  string A() => {|RH2011:GetTempPath|}();

                                  string B() => {|RH2011:P.GetTempPath|}();

                                  string D() => {|RH2011:S::Path.GetTempPath|}();
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a call through a <c>global using static</c> directive in another file is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallThroughGlobalUsingStaticIsReported()
    {
        const string source = """
                              class C
                              {
                                  string M() => {|RH2011:GetTempPath|}();
                              }
                              """;

        await VerifyInTestProject(source, static test => test.TestState.Sources.Add(("Usings.cs", "global using static System.IO.Path;")));
    }

    /// <summary>
    /// Verifies that a call is reported when its name is written behind <c>global::</c>, or as a verbatim identifier with
    /// a comment inside the qualified name, and that the diagnostic covers the name as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    [Requirement("RH2011-005")]
    public async Task CallWithUnusualSpellingIsReported()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  string A() => {|RH2011:global::System.IO.Path.GetTempPath|}();

                                  string B() => {|RH2011:Path . /* c */ @GetTempPath|}();
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a listed method is reported when it is called through a type that inherits it, by its bare name inside
    /// that type and by the name of that type outside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task CallThroughDerivedTypeIsReported()
    {
        const string source = """
                              using Microsoft.VisualBasic.FileIO;

                              class Derived : FileSystem
                              {
                                  string M() => {|RH2011:GetTempFileName|}();
                              }

                              class C
                              {
                                  string M() => {|RH2011:Derived.GetTempFileName|}();
                              }
                              """;

        await VerifyInTestProject(source);
    }

    #endregion // Tests — spelling (RH2011-002)

    #region Tests — method groups (RH2011-002)

    /// <summary>
    /// Verifies that a method group is reported in a local variable, a delegate creation, and an argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task MethodGroupsAreReported()
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      Func<string> get = {|RH2011:Path.GetTempPath|};
                                      var created = new Func<string>({|RH2011:Path.GetTempFileName|});

                                      Use({|RH2011:Path.GetTempPath|});
                                  }

                                  void Use(Func<string> get)
                                  {
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a method group converted to <see cref="object"/> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task MethodGroupConvertedToObjectIsReported()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      object get = {|RH2011:Path.GetTempPath|};
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a method group is reported whatever type it is converted to, through a <c>using static</c> as well as
    /// qualified
    /// </summary>
    /// <param name="member">Member that holds the method group, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    [DataRow("void M() { var get = {|RH2011:Path.GetTempPath|}; }")]
    [DataRow("Delegate M() => {|RH2011:Path.GetTempPath|};")]
    [DataRow("object M() { return {|RH2011:Path.GetTempPath|}; }")]
    [DataRow("void M() { Console.WriteLine((object){|RH2011:Path.GetTempPath|}); }")]
    [DataRow("bool M(object other) => Equals(other, {|RH2011:Path.GetTempPath|});")]
    [DataRow("object M() => {|RH2011:GetTempPath|};")]
    [DataRow("Func<string> M() => {|RH2011:GetTempPath|};")]
    public async Task MethodGroupOfAnyConvertedTypeIsReported(string member)
    {
        await VerifyInTestProject(CreateMethodGroupSource(member));
    }

    /// <summary>
    /// Verifies that a method group is reported inside the expressions that pass it on, and that the diagnostic covers the
    /// method alone
    /// </summary>
    /// <param name="member">Member that holds the method group, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    [Requirement("RH2011-005")]
    [DataRow("Func<string> M() => ({|RH2011:Path.GetTempPath|});")]
    [DataRow("object M() => (Func<string>){|RH2011:Path.GetTempPath|};")]
    [DataRow("Func<string> M() => {|RH2011:Path.GetTempPath|}!;")]
    [DataRow("void M(Func<string> get) { get += {|RH2011:Path.GetTempPath|}; }")]
    [DataRow("Func<string> M(bool condition) => condition ? {|RH2011:Path.GetTempPath|} : null;")]
    [DataRow("Func<string>[] M() => [{|RH2011:Path.GetTempPath|}];")]
    public async Task MethodGroupInsideAnExpressionIsReported(string member)
    {
        await VerifyInTestProject(CreateMethodGroupSource(member));
    }

    /// <summary>
    /// Verifies that a method group whose address is taken for a function pointer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-002")]
    public async Task MethodGroupOfAFunctionPointerIsReported()
    {
        await VerifyInTestProject(CreateMethodGroupSource("unsafe void M() { delegate*<string> get = &{|RH2011:Path.GetTempPath|}; }"),
                                  static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    #endregion // Tests — method groups (RH2011-002)

    #region Tests — other ways to the directory (RH2011-003)

    /// <summary>
    /// Verifies that code that uses none of the four methods is not reported, also when it reaches the temporary directory
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-003")]
    public async Task OtherWaysToTheDirectoryAreNotReported()
    {
        const string source = """
                              using System;
                              using System.IO;

                              using Microsoft.VisualBasic.FileIO;

                              interface IPath
                              {
                                  string GetTempPath();
                              }

                              static class Directories
                              {
                                  public static string GetTempPath() => "";
                              }

                              class C
                              {
                                  void M(IPath path)
                                  {
                                      var variable = Environment.GetEnvironmentVariable("TEMP");
                                      var special = SpecialDirectories.Temp;
                                      var name = Path.GetRandomFileName();
                                      var wrapped = path.GetTempPath();
                                      var own = Directories.GetTempPath();
                                      var literal = "/tmp/x";
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a method that calls a listed method is reported at that call alone, not where the method itself is
    /// called
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-003")]
    public async Task CallOfAMethodThatCallsAListedMethodIsNotReported()
    {
        const string source = """
                              static class Directories
                              {
                                  public static string GetTempPath() => {|RH2011:System.IO.Path.GetTempPath|}();
                              }

                              class C
                              {
                                  string M() => Directories.GetTempPath();
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a method of another type is not reported although the code reads like a use of a listed method: a type of
    /// its own named <c>Path</c>, and a method of the type itself that hides the one a <c>using static</c> brings in
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-003")]
    public async Task MethodOfAnotherTypeWithTheSameTextIsNotReported()
    {
        const string source = """
                              using static System.IO.Path;

                              namespace Sample
                              {
                                  static class Path
                                  {
                                      public static string GetTempPath() => "";
                                  }

                                  class C
                                  {
                                      string A() => Path.GetTempPath();

                                      string B() => GetTempFileName();

                                      static string GetTempFileName() => "";
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that an extension member on <c>Directory</c> with the name of a listed method is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-003")]
    public async Task ExtensionMemberWithTheSameTextIsNotReported()
    {
        const string source = """
                              using System.IO;

                              static class Extensions
                              {
                                  extension(Directory)
                                  {
                                      public static DirectoryInfo CreateTempSubdirectory(int number) => null;
                                  }
                              }

                              class C
                              {
                                  DirectoryInfo M() => Directory.CreateTempSubdirectory(1);
                              }
                              """;

        await VerifyInTestProject(source);
    }

    #endregion // Tests — other ways to the directory (RH2011-003)

    #region Tests — mentions (RH2011-004)

    /// <summary>
    /// Verifies that a listed method named in a <c>nameof</c> expression and in the <c>cref</c> of a documentation comment is
    /// not reported, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-004")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task MentionsAreNotReported(DocumentationMode documentationMode)
    {
        const string source = """
                              using System.IO;

                              /// <summary>
                              /// Replaces <see cref="Path.GetTempPath"/>
                              /// </summary>
                              class C
                              {
                                  string M() => nameof(Path.GetTempPath);
                              }
                              """;

        await VerifyInTestProject(source,
                                  test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                                   projectId,
                                                                                                                                   documentationMode)));
    }

    /// <summary>
    /// Verifies that a <c>nameof</c> expression is not reported with a bare name, as the default value of a parameter, and as
    /// the argument of an attribute
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-004")]
    public async Task NameofExpressionsAreNotReported()
    {
        const string source = """
                              using System;

                              using static System.IO.Path;

                              class C
                              {
                                  [Obsolete(nameof(System.IO.Path.GetTempFileName))]
                                  string A() => nameof(GetTempPath);

                                  void B(string name = nameof(System.IO.Path.GetTempPath))
                                  {
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that a method group passed to a method that the code itself names <c>nameof</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-004")]
    public async Task MethodGroupPassedToAMethodNamedNameofIsReported()
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  string M() => nameof({|RH2011:Path.GetTempPath|});

                                  string nameof(Func<string> get) => get();
                              }
                              """;

        await VerifyInTestProject(source);
    }

    #endregion // Tests — mentions (RH2011-004)

    #region Tests — location and message (RH2011-005)

    /// <summary>
    /// Verifies that two uses in one statement are two diagnostics with the message of the rule, each on the method without
    /// the argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-005")]
    public async Task EveryUseIsReportedOnTheMethodAsWritten()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      var path = Path.Combine({|#0:Path.GetTempPath|}(), Path.GetFileName({|#1:System.IO.Path.GetTempFileName|}()));
                                      var directory = {|#2:Directory.CreateTempSubdirectory|}("prefix");
                                  }
                              }
                              """;

        await VerifyInTestProject(source,
                                  null,
                                  Diagnostics("RH2011", MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a use inside the argument list of another use is a diagnostic of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-005")]
    public async Task UseInsideTheArgumentsOfAnotherUseIsReported()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  DirectoryInfo M() => {|RH2011:Directory.CreateTempSubdirectory|}({|RH2011:Path.GetTempFileName|}());
                              }
                              """;

        await VerifyInTestProject(source);
    }

    /// <summary>
    /// Verifies that the diagnostic of a call written over several lines covers the method, not the argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2011-005")]
    public async Task CallOverSeveralLinesIsReportedOnTheMethod()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      var directory = {|RH2011:Directory
                                          .CreateTempSubdirectory|}
                                          (
                                              "prefix"
                                          );
                                  }
                              }
                              """;

        await VerifyInTestProject(source);
    }

    #endregion // Tests — location and message (RH2011-005)

    #region Methods

    /// <summary>
    /// Creates a type with one member that uses a method group
    /// </summary>
    /// <param name="member">Member, with markup</param>
    /// <returns>Source with markup</returns>
    private static string CreateMethodGroupSource(string member)
    {
        return $$"""
                 using System;
                 using System.IO;

                 using static System.IO.Path;

                 class C
                 {
                     {{member}}
                 }
                 """;
    }

    /// <summary>
    /// Removes the markup of the expected diagnostics from a source
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <returns>Source without markup</returns>
    private static string RemoveMarkup(string source)
    {
        return source.Replace("{|RH2011:", string.Empty).Replace("|}", string.Empty);
    }

    /// <summary>
    /// Verifies the diagnostics of a source in a test project
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="onConfigure">Additional configuration of the test, or <see langword="null"/> for none</param>
    /// <param name="expected">Expected diagnostics in addition to those the markup defines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInTestProject(string source,
                                                  Action<CSharpAnalyzerVerifierTest<RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer>> onConfigure = null,
                                                  params DiagnosticResult[] expected)
    {
        await VerifyInProject(source, TestProject, onConfigure, expected);
    }

    /// <summary>
    /// Verifies the diagnostics of a source in a project with the given global analyzer options
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="globalConfiguration">Global analyzer options of the project</param>
    /// <param name="onConfigure">Additional configuration of the test, or <see langword="null"/> for none</param>
    /// <param name="expected">Expected diagnostics in addition to those the markup defines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInProject(string source,
                                              string globalConfiguration,
                                              Action<CSharpAnalyzerVerifierTest<RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer>> onConfigure = null,
                                              params DiagnosticResult[] expected)
    {
        await Verify(source,
                     test =>
                     {
                         test.TestState.AnalyzerConfigFiles.Add(("/.globalconfig", $"is_global = true\n{globalConfiguration}\n"));

                         onConfigure?.Invoke(test);
                     },
                     expected);
    }

    #endregion // Methods
}