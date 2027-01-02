using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;

using Assembly = System.Reflection.Assembly;

namespace Reihitsu.ArchitectureTests.Helpers;

/// <summary>
/// Finds the members of an assembly that no other assembly of an architecture reaches, neither directly nor through live
/// members of the assembly itself. A member whose only callers are unused members is unused as well.
/// <para>
/// Not reported, because the compiled code holds no trace of a use: constants and enum members, whose value the compiler
/// writes into the using code. A type is not reported either, only its members are.
/// </para>
/// <para>
/// Not reported, because it is covered elsewhere or is no unit of its own: private members, which no other type can use and
/// which the compiler's analyzers check, and a property as such, which is judged through its accessors.
/// </para>
/// <para>
/// Not reported, although nothing reads it: a field that is written outside the constructors and field initializers of its own
/// type, because the data does not tell a write from a read.
/// </para>
/// <para>
/// Reported although a caller may exist: an override and an interface implementation, because a call names the overridden
/// member or the interface member, and a member of a generic type, because a call names the constructed type.
/// <c>Reihitsu.Core</c> declares none of them, so the first one added needs a decision here.
/// </para>
/// <para>
/// Reported although it is read: a field that only the constructors and field initializers of its own type read, because these
/// references do not count (see <see cref="IsOwnInitialization"/>). Make such a field private instead of removing it
/// </para>
/// </summary>
internal static class UnusedMemberScan
{
    #region Constants

    /// <summary>
    /// Name of an instance constructor
    /// </summary>
    private const string ConstructorName = ".ctor";

    /// <summary>
    /// Name of a static constructor, which also runs the initializers of the static fields
    /// </summary>
    private const string StaticConstructorName = ".cctor";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Finds the unused members of an assembly
    /// </summary>
    /// <param name="architecture">The assembly and its callers</param>
    /// <param name="assembly">The assembly whose members are judged</param>
    /// <returns>The full names of the unused members in ordinal order</returns>
    public static List<string> FindUnusedMembers(Architecture architecture, Assembly assembly)
    {
        var assemblyName = assembly.GetName().Name;
        var constants = GetConstants(assembly);
        var ownMembers = new Dictionary<string, IMember>(StringComparer.Ordinal);
        var callers = new Stack<IMember>();

        foreach (var member in architecture.Members)
        {
            if (member.DeclaringType.Assembly.Name != assemblyName)
            {
                callers.Push(member);
            }
            else if (member is not PropertyMember)
            {
                // A property repeats the calls of its getter, so it would keep the callees of an unused getter alive
                ownMembers.Add(GetKey(member), member);
            }
        }

        var usedMembers = GetReachableMembers(callers, ownMembers);

        return ownMembers.Where(entry => usedMembers.Contains(entry.Key) == false)
                         .Select(entry => entry.Value)
                         .Where(member => member.Visibility != Visibility.Private
                                          && member.DeclaringType is not ArchUnitNET.Domain.Enum
                                          && constants.Contains((member.DeclaringType.FullName, member.Name)) == false)
                         .Select(member => member.FullName)
                         .Order(StringComparer.Ordinal)
                         .ToList();
    }

    /// <summary>
    /// Follows the references of the callers until no further member is found
    /// </summary>
    /// <param name="callers">The members outside the assembly</param>
    /// <param name="ownMembers">The members of the assembly by key</param>
    /// <returns>The keys of the members reached</returns>
    private static HashSet<string> GetReachableMembers(Stack<IMember> callers, Dictionary<string, IMember> ownMembers)
    {
        var staticConstructors = ownMembers.Values
                                           .Where(IsStaticConstructor)
                                           .ToDictionary(member => member.DeclaringType.FullName, StringComparer.Ordinal);
        var reached = new HashSet<string>(StringComparer.Ordinal);

        while (callers.TryPop(out var caller))
        {
            foreach (var target in caller.MemberDependencies
                                         .OfType<IMemberMemberDependency>()
                                         .Select(dependency => dependency.TargetMember)
                                         .Where(target => IsOwnInitialization(caller, target) == false))
            {
                var key = GetKey(target);

                if (ownMembers.TryGetValue(key, out var member) == false
                    || reached.Add(key) == false)
                {
                    continue;
                }

                callers.Push(member);

                // No code names a static constructor: it runs as soon as a member of its type is used
                if (staticConstructors.TryGetValue(member.DeclaringType.FullName, out var staticConstructor)
                    && reached.Add(GetKey(staticConstructor)))
                {
                    callers.Push(staticConstructor);
                }
            }
        }

        return reached;
    }

    /// <summary>
    /// Determines whether a reference is a constructor's access to a field of its own type, which also covers the field
    /// initializers. The data does not tell a write from a read, so a field that only its initializer or its constructor sets
    /// would count as used if these references counted. A read there is left out with the writes
    /// </summary>
    /// <param name="caller">The referencing member</param>
    /// <param name="target">The referenced member</param>
    /// <returns><see langword="true"/> if a constructor or a field initializer of the field's own type makes the reference</returns>
    private static bool IsOwnInitialization(IMember caller, IMember target)
    {
        return target is FieldMember
               && caller.DeclaringType.FullName == target.DeclaringType.FullName
               && (IsStaticConstructor(caller) || caller.Name.StartsWith(ConstructorName + "(", StringComparison.Ordinal));
    }

    /// <summary>
    /// Determines whether a member is a static constructor
    /// </summary>
    /// <param name="member">Member</param>
    /// <returns><see langword="true"/> if the member is a static constructor</returns>
    private static bool IsStaticConstructor(IMember member)
    {
        return member.Name.StartsWith(StaticConstructorName + "(", StringComparison.Ordinal);
    }

    /// <summary>
    /// Gets the name that identifies a member both where it is declared and where it is referenced. A reference from another
    /// assembly names the type parameters of a generic method by position, the declaration by name
    /// </summary>
    /// <param name="member">Member</param>
    /// <returns>The full name with the type parameters of a generic method given by position</returns>
    private static string GetKey(IMember member)
    {
        var key = member.FullName;

        if (member is MethodMember method)
        {
            for (var index = 0; index < method.GenericParameters.Count; index++)
            {
                key = Regex.Replace(key,
                                    $@"(?<![\w.!]){Regex.Escape(method.GenericParameters[index].Name)}(?![\w.])",
                                    $"!!{index}",
                                    RegexOptions.None,
                                    Regex.InfiniteMatchTimeout);
            }
        }

        return key;
    }

    /// <summary>
    /// Gets the constants an assembly declares. The architecture data does not tell a constant from a static field
    /// </summary>
    /// <param name="assembly">Assembly</param>
    /// <returns>The declaring type's full name and the name of every constant</returns>
    private static HashSet<(string TypeName, string FieldName)> GetConstants(Assembly assembly)
    {
        return assembly.GetTypes()
                       .SelectMany(type => type.GetFields(BindingFlags.Public
                                                          | BindingFlags.NonPublic
                                                          | BindingFlags.Static
                                                          | BindingFlags.DeclaredOnly))
                       .Where(field => field.IsLiteral)
                       .Select(field => (field.DeclaringType.FullName, field.Name))
                       .ToHashSet();
    }

    #endregion // Methods
}