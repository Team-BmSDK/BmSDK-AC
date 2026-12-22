#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.Engine;

/// <summary>
/// ABSTRACT Class: Weapon<br/>
/// (size = 668)
/// (flags = 142606519)
/// </summary>
public partial class Weapon : BmSDK.Engine.Inventory, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.Weapon", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as Weapon.
    /// </summary>
    public static Weapon DefaultObject => (Weapon)StaticClass().DefaultObject;

    internal Weapon() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected Weapon(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Weapon>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Weapon>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_CacheAIController;
    /// <summary>
    /// Function: CacheAIController
    /// </summary>
    public unsafe virtual void CacheAIController()
    {
        if (__fn_CacheAIController?.IsValid != true) __fn_CacheAIController = this.FindFunction("CacheAIController", true);
        var funcManaged = __fn_CacheAIController;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WeaponIsDown;
    /// <summary>
    /// Function: WeaponIsDown
    /// </summary>
    public unsafe virtual void WeaponIsDown()
    {
        if (__name_WeaponIsDown.Index == 0) __name_WeaponIsDown = new("WeaponIsDown");
        var funcManaged = this.FindFunction(__name_WeaponIsDown, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StillFiring;
    /// <summary>
    /// Function: StillFiring
    /// </summary>
    public unsafe virtual bool StillFiring(byte FireMode)
    {
        if (__fn_StillFiring?.IsValid != true) __fn_StillFiring = this.FindFunction("StillFiring", true);
        var funcManaged = __fn_StillFiring;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ShouldRefire;
    /// <summary>
    /// Function: ShouldRefire
    /// </summary>
    public unsafe virtual bool ShouldRefire()
    {
        if (__fn_ShouldRefire?.IsValid != true) __fn_ShouldRefire = this.FindFunction("ShouldRefire", true);
        var funcManaged = __fn_ShouldRefire;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NotifyWeaponFinishedFiring;
    /// <summary>
    /// Function: NotifyWeaponFinishedFiring
    /// </summary>
    public unsafe virtual void NotifyWeaponFinishedFiring(byte FireMode)
    {
        if (__fn_NotifyWeaponFinishedFiring?.IsValid != true) __fn_NotifyWeaponFinishedFiring = this.FindFunction("NotifyWeaponFinishedFiring", true);
        var funcManaged = __fn_NotifyWeaponFinishedFiring;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyWeaponFired;
    /// <summary>
    /// Function: NotifyWeaponFired
    /// </summary>
    public unsafe virtual void NotifyWeaponFired(byte FireMode)
    {
        if (__fn_NotifyWeaponFired?.IsValid != true) __fn_NotifyWeaponFired = this.FindFunction("NotifyWeaponFired", true);
        var funcManaged = __fn_NotifyWeaponFired;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HandleFinishedFiring;
    /// <summary>
    /// Function: HandleFinishedFiring
    /// </summary>
    public unsafe virtual void HandleFinishedFiring()
    {
        if (__fn_HandleFinishedFiring?.IsValid != true) __fn_HandleFinishedFiring = this.FindFunction("HandleFinishedFiring", true);
        var funcManaged = __fn_HandleFinishedFiring;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TryPutDown;
    /// <summary>
    /// Function: TryPutDown
    /// </summary>
    public unsafe virtual bool TryPutDown()
    {
        if (__name_TryPutDown.Index == 0) __name_TryPutDown = new("TryPutDown");
        var funcManaged = this.FindFunction(__name_TryPutDown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetPhysicalFireStartLoc;
    /// <summary>
    /// Function: GetPhysicalFireStartLoc
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetPhysicalFireStartLoc(System.Numerics.Vector3 AimDir = default)
    {
        if (__fn_GetPhysicalFireStartLoc?.IsValid != true) __fn_GetPhysicalFireStartLoc = this.FindFunction("GetPhysicalFireStartLoc", true);
        var funcManaged = __fn_GetPhysicalFireStartLoc;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AimDir, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetMuzzleLoc;
    /// <summary>
    /// Function: GetMuzzleLoc
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetMuzzleLoc()
    {
        if (__fn_GetMuzzleLoc?.IsValid != true) __fn_GetMuzzleLoc = this.FindFunction("GetMuzzleLoc", true);
        var funcManaged = __fn_GetMuzzleLoc;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CustomFire;
    /// <summary>
    /// Function: CustomFire
    /// </summary>
    public unsafe virtual void CustomFire()
    {
        if (__name_CustomFire.Index == 0) __name_CustomFire = new("CustomFire");
        var funcManaged = this.FindFunction(__name_CustomFire, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ProjectileFire;
    /// <summary>
    /// Function: ProjectileFire
    /// </summary>
    public unsafe virtual BmSDK.Engine.Projectile ProjectileFire()
    {
        if (__fn_ProjectileFire?.IsValid != true) __fn_ProjectileFire = this.FindFunction("ProjectileFire", true);
        var funcManaged = __fn_ProjectileFire;
        byte* paramsPtr = stackalloc byte[144];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Projectile>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ProcessInstantHit;
    /// <summary>
    /// Function: ProcessInstantHit
    /// </summary>
    public unsafe virtual void ProcessInstantHit(byte FiringMode, BmSDK.Engine.Actor.FImpactInfo Impact, int NumHits = default)
    {
        if (__fn_ProcessInstantHit?.IsValid != true) __fn_ProcessInstantHit = this.FindFunction("ProcessInstantHit", true);
        var funcManaged = __fn_ProcessInstantHit;
        byte* paramsPtr = stackalloc byte[108];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FiringMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Impact, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumHits, paramsPtr + 92);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InstantFire;
    /// <summary>
    /// Function: InstantFire
    /// </summary>
    public unsafe virtual void InstantFire()
    {
        if (__fn_InstantFire?.IsValid != true) __fn_InstantFire = this.FindFunction("InstantFire", true);
        var funcManaged = __fn_InstantFire;
        byte* paramsPtr = stackalloc byte[128];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PassThroughDamage;
    /// <summary>
    /// Function: PassThroughDamage
    /// </summary>
    public unsafe static bool PassThroughDamage(BmSDK.Engine.Actor HitActor)
    {
        if (__fn_PassThroughDamage?.IsValid != true) __fn_PassThroughDamage = StaticClass().DefaultObject.FindFunction("PassThroughDamage", true);
        var funcManaged = __fn_PassThroughDamage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CalcWeaponFire;
    /// <summary>
    /// Function: CalcWeaponFire
    /// </summary>
    public unsafe virtual BmSDK.Engine.Actor.FImpactInfo CalcWeaponFire(System.Numerics.Vector3 StartTrace, System.Numerics.Vector3 EndTrace, out BmSDK.TArray<BmSDK.Engine.Actor.FImpactInfo> ImpactList, System.Numerics.Vector3 Extent)
    {
        if (__fn_CalcWeaponFire?.IsValid != true) __fn_CalcWeaponFire = this.FindFunction("CalcWeaponFire", true);
        var funcManaged = __fn_CalcWeaponFire;
        byte* paramsPtr = stackalloc byte[316];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartTrace, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndTrace, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Extent, paramsPtr + 36);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ImpactList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor.FImpactInfo>>(paramsPtr + 24);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor.FImpactInfo>(paramsPtr + 48);
    }

    private static BmSDK.Function __fn_GetTraceOwner;
    /// <summary>
    /// Function: GetTraceOwner
    /// </summary>
    public unsafe virtual BmSDK.Engine.Actor GetTraceOwner()
    {
        if (__fn_GetTraceOwner?.IsValid != true) __fn_GetTraceOwner = this.FindFunction("GetTraceOwner", true);
        var funcManaged = __fn_GetTraceOwner;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetTraceRange;
    /// <summary>
    /// Function: GetTraceRange
    /// </summary>
    public unsafe virtual float GetTraceRange()
    {
        if (__fn_GetTraceRange?.IsValid != true) __fn_GetTraceRange = this.FindFunction("GetTraceRange", true);
        var funcManaged = __fn_GetTraceRange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetAdjustedAim;
    /// <summary>
    /// Function: GetAdjustedAim
    /// </summary>
    public unsafe virtual BmSDK.Rotator GetAdjustedAim(System.Numerics.Vector3 StartFireLoc)
    {
        if (__fn_GetAdjustedAim?.IsValid != true) __fn_GetAdjustedAim = this.FindFunction("GetAdjustedAim", true);
        var funcManaged = __fn_GetAdjustedAim;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartFireLoc, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_FireAmmunition;
    /// <summary>
    /// Function: FireAmmunition
    /// </summary>
    public unsafe virtual void FireAmmunition()
    {
        if (__fn_FireAmmunition?.IsValid != true) __fn_FireAmmunition = this.FindFunction("FireAmmunition", true);
        var funcManaged = __fn_FireAmmunition;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FireModeUpdated;
    /// <summary>
    /// Function: FireModeUpdated
    /// </summary>
    public unsafe virtual void FireModeUpdated(byte FiringMode, bool bViaReplication)
    {
        if (__name_FireModeUpdated.Index == 0) __name_FireModeUpdated = new("FireModeUpdated");
        var funcManaged = this.FindFunction(__name_FireModeUpdated, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FiringMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bViaReplication, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCurrentFireMode;
    /// <summary>
    /// Function: SetCurrentFireMode
    /// </summary>
    public unsafe virtual void SetCurrentFireMode(byte FiringModeNum)
    {
        if (__fn_SetCurrentFireMode?.IsValid != true) __fn_SetCurrentFireMode = this.FindFunction("SetCurrentFireMode", true);
        var funcManaged = __fn_SetCurrentFireMode;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FiringModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendToFiringState;
    /// <summary>
    /// Function: SendToFiringState
    /// </summary>
    public unsafe virtual void SendToFiringState(byte FireModeNum)
    {
        if (__fn_SendToFiringState?.IsValid != true) __fn_SendToFiringState = this.FindFunction("SendToFiringState", true);
        var funcManaged = __fn_SendToFiringState;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceEndFire;
    /// <summary>
    /// Function: ForceEndFire
    /// </summary>
    public unsafe virtual void ForceEndFire()
    {
        if (__fn_ForceEndFire?.IsValid != true) __fn_ForceEndFire = this.FindFunction("ForceEndFire", true);
        var funcManaged = __fn_ForceEndFire;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndFire;
    /// <summary>
    /// Function: EndFire
    /// </summary>
    public unsafe virtual void EndFire(byte FireModeNum)
    {
        if (__fn_EndFire?.IsValid != true) __fn_EndFire = this.FindFunction("EndFire", true);
        var funcManaged = __fn_EndFire;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerStopFire;
    /// <summary>
    /// Function: ServerStopFire
    /// </summary>
    public unsafe virtual void ServerStopFire(byte FireModeNum)
    {
        if (__name_ServerStopFire.Index == 0) __name_ServerStopFire = new("ServerStopFire");
        var funcManaged = this.FindFunction(__name_ServerStopFire, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopFire;
    /// <summary>
    /// Function: StopFire
    /// </summary>
    public unsafe virtual void StopFire(byte FireModeNum)
    {
        if (__fn_StopFire?.IsValid != true) __fn_StopFire = this.FindFunction("StopFire", true);
        var funcManaged = __fn_StopFire;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BeginFire;
    /// <summary>
    /// Function: BeginFire
    /// </summary>
    public unsafe virtual void BeginFire(byte FireModeNum)
    {
        if (__name_BeginFire.Index == 0) __name_BeginFire = new("BeginFire");
        var funcManaged = this.FindFunction(__name_BeginFire, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerStartFire;
    /// <summary>
    /// Function: ServerStartFire
    /// </summary>
    public unsafe virtual void ServerStartFire(byte FireModeNum)
    {
        if (__name_ServerStartFire.Index == 0) __name_ServerStartFire = new("ServerStartFire");
        var funcManaged = this.FindFunction(__name_ServerStartFire, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartFire;
    /// <summary>
    /// Function: StartFire
    /// </summary>
    public unsafe virtual void StartFire(byte FireModeNum)
    {
        if (__name_StartFire.Index == 0) __name_StartFire = new("StartFire");
        var funcManaged = this.FindFunction(__name_StartFire, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientWeaponSet;
    /// <summary>
    /// Function: ClientWeaponSet
    /// </summary>
    public unsafe virtual void ClientWeaponSet(bool bOptionalSet, bool bDoNotActivate = default)
    {
        if (__fn_ClientWeaponSet?.IsValid != true) __fn_ClientWeaponSet = this.FindFunction("ClientWeaponSet", true);
        var funcManaged = __fn_ClientWeaponSet;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOptionalSet, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoNotActivate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientGivenTo;
    /// <summary>
    /// Function: ClientGivenTo
    /// </summary>
    public unsafe override void ClientGivenTo(BmSDK.Engine.Pawn NewOwner, bool bDoNotActivate)
    {
        if (__name_ClientGivenTo.Index == 0) __name_ClientGivenTo = new("ClientGivenTo");
        var funcManaged = this.FindFunction(__name_ClientGivenTo, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOwner, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoNotActivate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DetachWeapon;
    /// <summary>
    /// Function: DetachWeapon
    /// </summary>
    public unsafe virtual void DetachWeapon()
    {
        if (__name_DetachWeapon.Index == 0) __name_DetachWeapon = new("DetachWeapon");
        var funcManaged = this.FindFunction(__name_DetachWeapon, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearFlashLocation;
    /// <summary>
    /// Function: ClearFlashLocation
    /// </summary>
    public unsafe virtual void ClearFlashLocation()
    {
        if (__fn_ClearFlashLocation?.IsValid != true) __fn_ClearFlashLocation = this.FindFunction("ClearFlashLocation", true);
        var funcManaged = __fn_ClearFlashLocation;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetFlashLocation;
    /// <summary>
    /// Function: SetFlashLocation
    /// </summary>
    public unsafe virtual void SetFlashLocation(System.Numerics.Vector3 HitLocation)
    {
        if (__fn_SetFlashLocation?.IsValid != true) __fn_SetFlashLocation = this.FindFunction("SetFlashLocation", true);
        var funcManaged = __fn_SetFlashLocation;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearFlashCount;
    /// <summary>
    /// Function: ClearFlashCount
    /// </summary>
    public unsafe virtual void ClearFlashCount()
    {
        if (__fn_ClearFlashCount?.IsValid != true) __fn_ClearFlashCount = this.FindFunction("ClearFlashCount", true);
        var funcManaged = __fn_ClearFlashCount;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IncrementFlashCount;
    /// <summary>
    /// Function: IncrementFlashCount
    /// </summary>
    public unsafe virtual void IncrementFlashCount()
    {
        if (__fn_IncrementFlashCount?.IsValid != true) __fn_IncrementFlashCount = this.FindFunction("IncrementFlashCount", true);
        var funcManaged = __fn_IncrementFlashCount;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WeaponEmpty;
    /// <summary>
    /// Function: WeaponEmpty
    /// </summary>
    public unsafe virtual void WeaponEmpty()
    {
        if (__name_WeaponEmpty.Index == 0) __name_WeaponEmpty = new("WeaponEmpty");
        var funcManaged = this.FindFunction(__name_WeaponEmpty, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DenyPickupQuery;
    /// <summary>
    /// Function: DenyPickupQuery
    /// </summary>
    public unsafe override bool DenyPickupQuery(BmSDK.Class ItemClass, BmSDK.Engine.Actor Pickup)
    {
        if (__name_DenyPickupQuery.Index == 0) __name_DenyPickupQuery = new("DenyPickupQuery");
        var funcManaged = this.FindFunction(__name_DenyPickupQuery, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pickup, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_PutDownWeapon;
    /// <summary>
    /// Function: PutDownWeapon
    /// </summary>
    public unsafe virtual void PutDownWeapon()
    {
        if (__fn_PutDownWeapon?.IsValid != true) __fn_PutDownWeapon = this.FindFunction("PutDownWeapon", true);
        var funcManaged = __fn_PutDownWeapon;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Activate;
    /// <summary>
    /// Function: Activate
    /// </summary>
    public unsafe virtual void Activate()
    {
        if (__name_Activate.Index == 0) __name_Activate = new("Activate");
        var funcManaged = this.FindFunction(__name_Activate, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TimeWeaponEquipping;
    /// <summary>
    /// Function: TimeWeaponEquipping
    /// </summary>
    public unsafe virtual void TimeWeaponEquipping()
    {
        if (__fn_TimeWeaponEquipping?.IsValid != true) __fn_TimeWeaponEquipping = this.FindFunction("TimeWeaponEquipping", true);
        var funcManaged = __fn_TimeWeaponEquipping;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TimeWeaponPutDown;
    /// <summary>
    /// Function: TimeWeaponPutDown
    /// </summary>
    public unsafe virtual void TimeWeaponPutDown()
    {
        if (__fn_TimeWeaponPutDown?.IsValid != true) __fn_TimeWeaponPutDown = this.FindFunction("TimeWeaponPutDown", true);
        var funcManaged = __fn_TimeWeaponPutDown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RefireCheckTimer;
    /// <summary>
    /// Function: RefireCheckTimer
    /// </summary>
    public unsafe virtual void RefireCheckTimer()
    {
        if (__name_RefireCheckTimer.Index == 0) __name_RefireCheckTimer = new("RefireCheckTimer");
        var funcManaged = this.FindFunction(__name_RefireCheckTimer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TimeWeaponFiring;
    /// <summary>
    /// Function: TimeWeaponFiring
    /// </summary>
    public unsafe virtual void TimeWeaponFiring(byte FireModeNum)
    {
        if (__fn_TimeWeaponFiring?.IsValid != true) __fn_TimeWeaponFiring = this.FindFunction("TimeWeaponFiring", true);
        var funcManaged = __fn_TimeWeaponFiring;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetFireInterval;
    /// <summary>
    /// Function: GetFireInterval
    /// </summary>
    public unsafe virtual float GetFireInterval(byte FireModeNum)
    {
        if (__fn_GetFireInterval?.IsValid != true) __fn_GetFireInterval = this.FindFunction("GetFireInterval", true);
        var funcManaged = __fn_GetFireInterval;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_StopFireEffects;
    /// <summary>
    /// Function: StopFireEffects
    /// </summary>
    public unsafe virtual void StopFireEffects(byte FireModeNum)
    {
        if (__name_StopFireEffects.Index == 0) __name_StopFireEffects = new("StopFireEffects");
        var funcManaged = this.FindFunction(__name_StopFireEffects, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayFireEffects;
    /// <summary>
    /// Function: PlayFireEffects
    /// </summary>
    public unsafe virtual void PlayFireEffects(byte FireModeNum, System.Numerics.Vector3 HitLocation = default)
    {
        if (__name_PlayFireEffects.Index == 0) __name_PlayFireEffects = new("PlayFireEffects");
        var funcManaged = this.FindFunction(__name_PlayFireEffects, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopWeaponAnimation;
    /// <summary>
    /// Function: StopWeaponAnimation
    /// </summary>
    public unsafe virtual void StopWeaponAnimation()
    {
        if (__fn_StopWeaponAnimation?.IsValid != true) __fn_StopWeaponAnimation = this.FindFunction("StopWeaponAnimation", true);
        var funcManaged = __fn_StopWeaponAnimation;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetWeaponAnimNodeSeq;
    /// <summary>
    /// Function: GetWeaponAnimNodeSeq
    /// </summary>
    public unsafe virtual BmSDK.Engine.AnimNodeSequence GetWeaponAnimNodeSeq()
    {
        if (__fn_GetWeaponAnimNodeSeq?.IsValid != true) __fn_GetWeaponAnimNodeSeq = this.FindFunction("GetWeaponAnimNodeSeq", true);
        var funcManaged = __fn_GetWeaponAnimNodeSeq;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimNodeSequence>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetWeaponRating;
    /// <summary>
    /// Function: GetWeaponRating
    /// </summary>
    public unsafe virtual float GetWeaponRating()
    {
        if (__fn_GetWeaponRating?.IsValid != true) __fn_GetWeaponRating = this.FindFunction("GetWeaponRating", true);
        var funcManaged = __fn_GetWeaponRating;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetAIRating;
    /// <summary>
    /// Function: GetAIRating
    /// </summary>
    public unsafe virtual float GetAIRating()
    {
        if (__fn_GetAIRating?.IsValid != true) __fn_GetAIRating = this.FindFunction("GetAIRating", true);
        var funcManaged = __fn_GetAIRating;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AddSpread;
    /// <summary>
    /// Function: AddSpread
    /// </summary>
    public unsafe virtual BmSDK.Rotator AddSpread(BmSDK.Rotator BaseAim)
    {
        if (__fn_AddSpread?.IsValid != true) __fn_AddSpread = this.FindFunction("AddSpread", true);
        var funcManaged = __fn_AddSpread;
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BaseAim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetProjectileClass;
    /// <summary>
    /// Function: GetProjectileClass
    /// </summary>
    public unsafe virtual BmSDK.Class GetProjectileClass()
    {
        if (__fn_GetProjectileClass?.IsValid != true) __fn_GetProjectileClass = this.FindFunction("GetProjectileClass", true);
        var funcManaged = __fn_GetProjectileClass;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearPendingFire;
    /// <summary>
    /// Function: ClearPendingFire
    /// </summary>
    public unsafe virtual void ClearPendingFire(int FireMode)
    {
        if (__fn_ClearPendingFire?.IsValid != true) __fn_ClearPendingFire = this.FindFunction("ClearPendingFire", true);
        var funcManaged = __fn_ClearPendingFire;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPendingFire;
    /// <summary>
    /// Function: SetPendingFire
    /// </summary>
    public unsafe virtual void SetPendingFire(int FireMode)
    {
        if (__fn_SetPendingFire?.IsValid != true) __fn_SetPendingFire = this.FindFunction("SetPendingFire", true);
        var funcManaged = __fn_SetPendingFire;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PendingFire;
    /// <summary>
    /// Function: PendingFire
    /// </summary>
    public unsafe virtual bool PendingFire(int FireMode)
    {
        if (__fn_PendingFire?.IsValid != true) __fn_PendingFire = this.FindFunction("PendingFire", true);
        var funcManaged = __fn_PendingFire;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPendingFireLength;
    /// <summary>
    /// Function: GetPendingFireLength
    /// </summary>
    public unsafe virtual int GetPendingFireLength()
    {
        if (__fn_GetPendingFireLength?.IsValid != true) __fn_GetPendingFireLength = this.FindFunction("GetPendingFireLength", true);
        var funcManaged = __fn_GetPendingFireLength;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_HasAnyAmmo;
    /// <summary>
    /// Function: HasAnyAmmo
    /// </summary>
    public unsafe virtual bool HasAnyAmmo()
    {
        if (__fn_HasAnyAmmo?.IsValid != true) __fn_HasAnyAmmo = this.FindFunction("HasAnyAmmo", true);
        var funcManaged = __fn_HasAnyAmmo;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_HasAmmo;
    /// <summary>
    /// Function: HasAmmo
    /// </summary>
    public unsafe virtual bool HasAmmo(byte FireModeNum, int Amount = default)
    {
        if (__fn_HasAmmo?.IsValid != true) __fn_HasAmmo = this.FindFunction("HasAmmo", true);
        var funcManaged = __fn_HasAmmo;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Amount, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_ConsumeAmmo;
    /// <summary>
    /// Function: ConsumeAmmo
    /// </summary>
    public unsafe virtual void ConsumeAmmo(byte FireModeNum)
    {
        if (__name_ConsumeAmmo.Index == 0) __name_ConsumeAmmo = new("ConsumeAmmo");
        var funcManaged = this.FindFunction(__name_ConsumeAmmo, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetWeaponDebug;
    /// <summary>
    /// Function: GetWeaponDebug
    /// </summary>
    public unsafe virtual void GetWeaponDebug(out BmSDK.TArray<BmSDK.FString> DebugInfo)
    {
        if (__fn_GetWeaponDebug?.IsValid != true) __fn_GetWeaponDebug = this.FindFunction("GetWeaponDebug", true);
        var funcManaged = __fn_GetWeaponDebug;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DebugInfo = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_DisplayDebug;
    /// <summary>
    /// Function: DisplayDebug
    /// </summary>
    public unsafe override void DisplayDebug(BmSDK.Engine.HUD HUD, out float out_YL, out float out_YPos)
    {
        if (__name_DisplayDebug.Index == 0) __name_DisplayDebug = new("DisplayDebug");
        var funcManaged = this.FindFunction(__name_DisplayDebug, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HUD, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_YL = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        out_YPos = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
        return;
    }

    private static BmSDK.Function __fn_DenyClientWeaponSet;
    /// <summary>
    /// Function: DenyClientWeaponSet
    /// </summary>
    public unsafe virtual bool DenyClientWeaponSet()
    {
        if (__fn_DenyClientWeaponSet?.IsValid != true) __fn_DenyClientWeaponSet = this.FindFunction("DenyClientWeaponSet", true);
        var funcManaged = __fn_DenyClientWeaponSet;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsFiring;
    /// <summary>
    /// Function: IsFiring
    /// </summary>
    public unsafe virtual bool IsFiring()
    {
        if (__name_IsFiring.Index == 0) __name_IsFiring = new("IsFiring");
        var funcManaged = this.FindFunction(__name_IsFiring, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ClientWeaponThrown;
    /// <summary>
    /// Function: ClientWeaponThrown
    /// </summary>
    public unsafe virtual void ClientWeaponThrown()
    {
        if (__name_ClientWeaponThrown.Index == 0) __name_ClientWeaponThrown = new("ClientWeaponThrown");
        var funcManaged = this.FindFunction(__name_ClientWeaponThrown, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanThrow;
    /// <summary>
    /// Function: CanThrow
    /// </summary>
    public unsafe virtual bool CanThrow()
    {
        if (__fn_CanThrow?.IsValid != true) __fn_CanThrow = this.FindFunction("CanThrow", true);
        var funcManaged = __fn_CanThrow;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DropFrom;
    /// <summary>
    /// Function: DropFrom
    /// </summary>
    public unsafe override void DropFrom(System.Numerics.Vector3 StartLocation, System.Numerics.Vector3 StartVelocity)
    {
        if (__name_DropFrom.Index == 0) __name_DropFrom = new("DropFrom");
        var funcManaged = this.FindFunction(__name_DropFrom, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartVelocity, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HolderDied;
    /// <summary>
    /// Function: HolderDied
    /// </summary>
    public unsafe virtual void HolderDied()
    {
        if (__fn_HolderDied?.IsValid != true) __fn_HolderDied = this.FindFunction("HolderDied", true);
        var funcManaged = __fn_HolderDied;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ItemRemovedFromInvManager;
    /// <summary>
    /// Function: ItemRemovedFromInvManager
    /// </summary>
    public unsafe override void ItemRemovedFromInvManager()
    {
        if (__name_ItemRemovedFromInvManager.Index == 0) __name_ItemRemovedFromInvManager = new("ItemRemovedFromInvManager");
        var funcManaged = this.FindFunction(__name_ItemRemovedFromInvManager, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Destroyed;
    /// <summary>
    /// Function: Destroyed
    /// </summary>
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ByteProperty: CurrentFireMode
    /// </summary>
    public unsafe byte CurrentFireMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// ArrayProperty: FiringStatesArray
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> FiringStatesArray
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// ArrayProperty: WeaponFireTypes
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Weapon.EWeaponFireType> WeaponFireTypes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Weapon.EWeaponFireType>>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// ArrayProperty: WeaponProjectiles
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> WeaponProjectiles
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// ArrayProperty: FireInterval
    /// </summary>
    public unsafe BmSDK.TArray<float> FireInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// ArrayProperty: Spread
    /// </summary>
    public unsafe BmSDK.TArray<float> Spread
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// ArrayProperty: InstantHitDamage
    /// </summary>
    public unsafe BmSDK.TArray<float> InstantHitDamage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// ArrayProperty: InstantHitMomentum
    /// </summary>
    public unsafe BmSDK.TArray<float> InstantHitMomentum
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// ArrayProperty: InstantHitDamageTypes
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> InstantHitDamageTypes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// FloatProperty: EquipTime
    /// </summary>
    public unsafe float EquipTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 604); }
    }

    /// <summary>
    /// FloatProperty: PutDownTime
    /// </summary>
    public unsafe float PutDownTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 608); }
    }

    /// <summary>
    /// StructProperty: FireOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector3 FireOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 612);

    /// <summary>
    /// BoolProperty: bWeaponPutDown
    /// </summary>
    public unsafe bool bWeaponPutDown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// BoolProperty: bCanThrow
    /// </summary>
    public unsafe bool bCanThrow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// BoolProperty: bWasOptionalSet
    /// </summary>
    public unsafe bool bWasOptionalSet
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// BoolProperty: bWasDoNotActivate
    /// </summary>
    public unsafe bool bWasDoNotActivate
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// BoolProperty: bInstantHit
    /// </summary>
    public unsafe bool bInstantHit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// BoolProperty: bMeleeWeapon
    /// </summary>
    public unsafe bool bMeleeWeapon
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// FloatProperty: WeaponRange
    /// </summary>
    public unsafe float WeaponRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }

    /// <summary>
    /// ComponentProperty: Mesh
    /// </summary>
    public unsafe BmSDK.Engine.MeshComponent Mesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MeshComponent>(Ptr + 632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 632); }
    }

    /// <summary>
    /// FloatProperty: DefaultAnimSpeed
    /// </summary>
    public unsafe float DefaultAnimSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 636); }
    }

    /// <summary>
    /// FloatProperty: Priority
    /// </summary>
    public unsafe float Priority
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 640); }
    }

    /// <summary>
    /// ObjectProperty: AIController
    /// </summary>
    public unsafe BmSDK.Engine.AIController AIController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AIController>(Ptr + 644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 644); }
    }

    /// <summary>
    /// ArrayProperty: ShouldFireOnRelease
    /// </summary>
    public unsafe BmSDK.TArray<byte> ShouldFireOnRelease
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<byte>>(Ptr + 648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 648); }
    }

    /// <summary>
    /// FloatProperty: AIRating
    /// </summary>
    public unsafe float AIRating
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// FloatProperty: CachedMaxRange
    /// </summary>
    public unsafe float CachedMaxRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// Enum: EWeaponFireType
    /// </summary>
    public enum EWeaponFireType : byte
    {
        EWFT_InstantHit = 0,
        EWFT_Projectile = 1,
        EWFT_Custom = 2,
        EWFT_None = 3,
        EWFT_MAX = 4,
    }
}
