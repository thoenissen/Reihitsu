using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Tooling;

/// <summary>
/// The settings of the ad-hoc project a fixture is analyzed and fixed in
/// </summary>
/// <param name="LanguageVersion">C# language version of every parse and compilation</param>
/// <param name="ConfigurationText">Text of the Reihitsu configuration file the project carries as an additional file, or <see langword="null"/> for a project without one</param>
public sealed record FixtureProjectSettings(LanguageVersion LanguageVersion, string ConfigurationText);