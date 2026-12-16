namespace BmSDK.Framework;

/// <summary>
/// Marks a static function as a global detour to a target method on a specified type.
/// The detour applies globally and unconditionally to every instance of the target type.
/// BmSDK performs registration automatically when this attribute is present.
/// </summary>
/// <remarks>The method being marked must be static. If the target UFunction is not static
/// the detour must take an artificial self parameter  of the <see cref="TargetType"/> as the first argument.
/// The return type and the parameter types that follow (the function signature) must match the actual method exactly
/// (both types and order). Names and the method's access modifier are irrelevant.
/// Declare <see langword="out"/> parameters as <see langword="ref"/> to also get the value that the caller passed in.
/// Native functions can't be redirected.
/// Multiple RedirectAttributes are allowed on the same function as long as the target type and/or (less commonly)
/// target UFunction is altered. In that case, multiple, independent redirects will be registered.</remarks>
/// <example>
/// [Redirect(typeof(RPawnPlayer), nameof(RPawnPlayer.ExperienceAwarded))]
/// private static void ExperienceAwardedRedirect(RPawnPlayer self, int xp, int teethXp)
/// {
///     Debug.Log("Experiencing less...");
///     self.ExperienceAwarded(xp / 10, teethXp / 10);
/// }
/// </example>
/// <param name="targetType">The type that contains the method of which calls are redirected.
/// Use <see langword="typeof"/> to get it safely.</param>
/// <param name="targetMethod">The name of the method on the target type to which calls are redirected.
/// Use <see langword="nameof"/> to get it safely.</param>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class RedirectAttribute(Type targetType, string targetMethod) : Attribute
{
    public Type TargetType { get; } = targetType;
    public string TargetMethod { get; } = targetMethod;

    /// <summary>
    /// Whether the redirect should apply to <see cref="TargetType"/> only or its children too.
    /// It's important to note that a redirect overrides a specific definition of a UFunction.
    /// If the child class overrides the target function, this option has no effect on that
    /// particular child type.
    /// </summary>
    public bool AllowSubtypes { get; init; } = true;

    /// <summary>
    /// The name of a state to redirect the method in, instead of the class-level method.
    /// The redirect then applies to the version an instance of the target type runs while in that state:
    /// the one declared in the state or, if the state doesn't declare it, in the state it extends.
    /// Calling the method on self from the redirect runs the state's original implementation.
    /// </summary>
    /// <remarks>
    /// The redirect also runs in other states that use the same version; check <c>self.IsInState(...)</c> to limit it.
    /// If no state in the chain declares the method, redirect the class-level method instead and check the state there.
    /// </remarks>
    /// <example>
    /// [Redirect(typeof(RPlayerController), nameof(RPlayerController.PlayerTick), State = "WalkingMode")]
    /// </example>
    public string? State { get; init; }
}
