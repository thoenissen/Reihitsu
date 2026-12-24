namespace System.Runtime.CompilerServices;

/// <summary>
/// The type the compiler needs for <see langword="init"/> accessors, which .NET Standard 2.0 does not ship
/// </summary>
#pragma warning disable S2094 // The compiler only looks the type up by its name
internal static class IsExternalInit;
#pragma warning restore S2094