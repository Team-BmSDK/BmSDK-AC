namespace BmSDK.Engine;

/// <summary>
/// Base Weapon implementation.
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
    public unsafe virtual void CacheAIController()
    {
        if (__fn_CacheAIController?.IsValid != true) __fn_CacheAIController = this.FindFunction("CacheAIController", true);
        var funcManaged = __fn_CacheAIController;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WeaponIsDown;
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
    /// This function returns true if the weapon is still firing in a given mode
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
    /// Check if current fire mode can/should keep on firing.
    /// <br/>This is called from a firing state after each shot is fired to decide if the weapon should fire again, or stop and go to the active state. The default behavior, implemented here, is keep on firing while player presses fire and there is enough ammo. (Auto Fire).
    /// </summary>
    /// <returns>
    /// true to fire again, false to stop firing and return to Active State.
    /// </returns>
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
    /// AI function to handle a firing sequence (ie burst/melee strike/etc) being finished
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
    /// AI function to handle a single shot being fired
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
    /// Put Down current weapon
    /// <br/>Once the weapon is put down, the InventoryManager will switch to InvManager.PendingWeapon.
    /// </summary>
    /// <returns>
    /// returns true if the weapon can be put down.
    /// </returns>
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
    /// This function returns the world location for spawning the projectile, pulled in to the Pawn's collision along the AimDir direction.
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
    /// This function returns the world location for spawning the visual effects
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
    /// If the weapon isn't an instant hit, or a simple projectile, it should use the tyoe EWFT_Custom. In those cases this function will be called. It should be subclassed by the custom weapon.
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
    /// Fires a projectile.
    /// <br/>Spawns the projectile, but also increment the flash count for remote client effects.
    /// <br/>Network: Local Player and Server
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
    /// Processes a successful 'Instant Hit' trace and eventually spawns any effects.
    /// <br/>Network: LocalPlayer and Server
    /// </summary>
    /// <param name="FiringMode">
    /// index of firing mode being used
    /// </param>
    /// <param name="Impact">
    /// hit information
    /// </param>
    /// <param name="NumHits">
    /// (opt): number of hits to apply using this impact
    /// <br/>this is useful for handling multiple nearby impacts of multihit weapons (e.g. shotguns) without having to execute the entire damage code path for each one an omitted or &lt;= 0 value indicates a single hit
    /// </param>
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
    /// Performs an 'Instant Hit' shot.
    /// <br/>Also, sets up replication for remote clients, and processes all the impacts to deal proper damage and play effects.
    /// <para/>
    /// Network: Local Player and Server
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
    /// returns true if should pass trace through this hitactor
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
    /// Simulate an instant hit shot.
    /// <br/>This doesn't deal any damage nor trigger any effect. It just simulates a shot and returns the hit information, to be post-processed later.
    /// <para/>
    /// ImpactList returns a list of ImpactInfo containing all listed impacts during the simulation. CalcWeaponFire however returns one impact (return variable) being the first geometry impact straight, with no direction change. If you were to do refraction, reflection, bullet penetration or something like that, this would return exactly when the crosshair sees:
    /// <br/>The first 'real geometry' impact, skipping invisible triggers and volumes.
    /// <para/>
    /// Output: ImpactList list of all impacts that occured during simulation
    /// <br/>Note: if an impact didn't occur, and impact is still returned, with its HitLocation being the EndTrace value.
    /// </summary>
    /// <param name="StartTrace">
    /// world location to start trace from
    /// </param>
    /// <param name="EndTrace">
    /// world location to end trace at
    /// </param>
    /// <param name="Extent">
    /// extent of trace performed
    /// </param>
    /// <returns>
    /// first 'real geometry' impact that occured.
    /// </returns>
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
    /// <returns>
    /// the actor that 'owns' this weapon's traces (i.e. can't be hit by them)
    /// </returns>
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
    /// Range of weapon
    /// <br/>Used for Traces (CalcWeaponFire, InstantFire, ProjectileFire, AdjustAim...) State scoped accessor function. Override in proper state
    /// </summary>
    /// <returns>
    /// range of weapon, to be used mainly for traces.
    /// </returns>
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
    /// GetAdjustedAim begins a chain of function class that allows the weapon, the pawn and the controller to make on the fly adjustments to where this weapon is pointing.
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
    /// Perform all logic associated with firing a shot
    /// <list type="bullet">
    /// <item>Fires ammunition (instant hit or spawn projectile)</item>
    /// <item>Consumes ammunition</item>
    /// <item>Plays any associated effects (fire sound and whatnot)</item>
    /// </list>
    /// <para/>
    /// Network: LocalPlayer and Server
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
    /// Event called when Pawn.FiringMode has been changed. bViaReplication indicates if this was the result of a replication call.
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
    /// Set current firing mode.
    /// <br/>Network: Local Player and Server.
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
    /// Send weapon to proper firing state
    /// <br/>Also sets the CurrentFireMode.
    /// <br/>Network: LocalPlayer and Server
    /// </summary>
    /// <param name="FireModeNum">
    /// Fire Mode.
    /// </param>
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
    /// Clear all pending fires.
    /// <br/>This is non replicated flag.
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
    /// Like BeginFire, this function puts a client and the server in sync and shuts down the firing sequence on both.
    /// <br/>Network: LocalPlayer and Server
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
    /// When StopFire is called on a client, ServerStopFire is used to initiate the sequence on the server.
    /// <br/>Network: Dedicated Server only, or Listen Server for remote clients.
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
    /// This initiates the shutdown of a weapon that is firing.
    /// <br/>Network: Local Player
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
    /// BeginFire is the point at which the server and client sync up their code path. It's job is to set the weapon in to the firing state.
    /// <br/>Network: LocalPlayer and Server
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
    /// When StartFire() is called on a client, it replicates the start by calling ServerStartFire. This begins the event on server. Server side actors (such as bots) should not call ServerStartFire directly and should instead call StartFire().
    /// <para/>
    /// Network: Dedicated Server only, or Listen Server for remote clients.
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
    /// Called on the LocalPlayer, Fire sends the shoot request to the server (ServerStartFire) and them simulates the firing effects locally.
    /// <br/>Call path: PlayerController::StartFire -&gt; Pawn::StartFire -&gt; InventoryManager::StartFire
    /// <br/>Network: LocalPlayer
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
    /// is called by the server to tell the client about potential weapon changes after the player runs over a weapon (the client decides whether to actually switch weapons or not.
    /// <br/>Network: LocalPlayer
    /// </summary>
    /// <param name="bOptionalSet">
    /// Set to true if the switch is optional. (simple weapon pickup and weight against current weapon).
    /// </param>
    /// <param name="bDoNotActivate">
    /// Override, do not activate this weapon. It's just been received in the inventory.
    /// </param>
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
    /// Detach weapon components from instigator. Perform any clean up. Should be subclassed.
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
    /// Reset flash location variable. and call stop firing.
    /// <br/>Network: Server only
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
    /// This function sets up the Location of a hit to be replicated to all remote clients.
    /// <para/>
    /// Network: Server only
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
    /// Clear flashCount variable on Pawn. and call WeaponStoppedFiring event. Call this on the server and local player.
    /// <para/>
    /// Network: Server or Local Player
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
    /// Increment Pawn's FlashCount variable.
    /// <br/>This is used to play weapon fire effects on remote clients. Call this on the server and local player.
    /// <para/>
    /// Network: Server and Local Player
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
    /// Called when the weapon runs out of ammo during firing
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
    /// When you pickup an weapon, the inventory system has a chance to restrict the pickup.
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
    /// This function is called to put a weapon down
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
    /// All inventory use the Activate() function when an item is selected for use. For weapons, this function starts the Equipping process. If the weapon is the inactive state, it will go to the 'WeaponEquipping' followed by 'Active' state, and ready to be fired.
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
    /// Sets the timing for equipping a weapon.
    /// <br/>The WeaponEquipped event is trigged when expired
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
    /// Sets the timing for putting a weapon down. The WeaponIsDown event is trigged when expired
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
    /// Sets the timing for the firing state on server and local client. By default, a constant looping Rate Of Fire (ROF) is set up. When the delay has expired, the RefireCheckTimer event is triggered.
    /// <para/>
    /// Network: LocalPlayer and Server
    /// </summary>
    /// <param name="FireModeNum">
    /// Fire Mode.
    /// </param>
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
    /// Returns interval in seconds between each shot, for the firing state of FireModeNum firing mode.
    /// </summary>
    /// <param name="FireModeNum">
    /// fire mode
    /// </param>
    /// <returns>
    /// Period in seconds of firing mode
    /// </returns>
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
    /// Main function to stop any active effects
    /// <br/>This is called from Pawn::WeaponStoppedFiring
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
    /// Main function to play Weapon fire effects.
    /// <br/>This is called from Pawn::WeaponFired in the base implementation.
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
    /// Stops an animation on the weapon mesh
    /// <br/>Network: Local Player and clients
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
    /// Returns the AnimNodeSequence the weapon is using to play animations.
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
    /// Returns a weight reflecting the desire to use the given weapon, used for AI and player best weapon selection.
    /// </summary>
    /// <returns>
    /// weapon rating (range -1.f to 1.f)
    /// </returns>
    public unsafe virtual float GetWeaponRating()
    {
        if (__fn_GetWeaponRating?.IsValid != true) __fn_GetWeaponRating = this.FindFunction("GetWeaponRating", true);
        var funcManaged = __fn_GetWeaponRating;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetAIRating;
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
    /// Adds any fire spread offset to the passed in rotator
    /// </summary>
    /// <returns>
    /// the adjusted aim direction
    /// </returns>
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
    /// Returns the type of projectile to spawn. We use a function so subclasses can override it if needed (case in point, homing rockets).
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
    /// returns true if this weapon has any ammo left, regardless of the actual firing mode.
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
    /// This function checks to see if the weapon has any ammo available for a given fire mode.
    /// </summary>
    /// <param name="FireModeNum">
    /// The Fire Mode to Test For
    /// </param>
    /// <param name="Amount">
    /// Optional] Check to see if this amount is available.
    /// </param>
    /// <returns>
    /// true if ammo is available for Firemode FireModeNum.
    /// </returns>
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
    /// Consumes ammunition when firing a shot. Subclass me to define weapon ammunition consumption.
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
    /// Retrieves important weapon debug information as an array of strings. That can then be dumped or displayed on HUD.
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
    /// list important Weapon variables on canvas. HUD will call DisplayDebug() on the current ViewTarget when the ShowDebug exec is used
    /// <para/>
    /// <list type="bullet">
    /// <item>Input: out_YL - Height of the current font</item>
    /// <item>Input: out_YPos - Y position on Canvas. out_YPos += out_YL, gives position to draw text for next debug line.</item>
    /// </list>
    /// </summary>
    /// <param name="HUD">
    /// HUD with canvas to draw on
    /// </param>
    public unsafe override void DisplayDebug(BmSDK.Engine.HUD HUD, out float out_YL, out float out_YPos)
    {
        if (__name_DisplayDebug.Index == 0) __name_DisplayDebug = new("DisplayDebug");
        var funcManaged = this.FindFunction(__name_DisplayDebug, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HUD, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YL);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YL, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YPos, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_YL = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        out_YPos = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
        return;
    }

    private static BmSDK.Function __fn_DenyClientWeaponSet;
    /// <summary>
    /// Returns true if this weapon wants to deny a ClientWeaponSwitch call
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
    /// Returns true if the weapon is firing, used by AI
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
    /// This function is called when the client needs to discard the weapon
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
    /// Returns true if this item can be thrown out.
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
    /// Drop this weapon out in to the world
    /// </summary>
    /// <param name="StartLocation">
    /// The World Location to drop this item from
    /// </param>
    /// <param name="StartVelocity">
    /// The initial velocity for the item when dropped
    /// </param>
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
    /// Pawn holding this weapon as active weapon just died.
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
    /// A notification call when this weapon is removed from the Inventory of a pawn
    /// <br/>See: Inventory::ItemRemovedFromInvManager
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
    /// Event called when weapon actor is destroyed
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
    /// Current FireMode
    /// </summary>
    public unsafe byte CurrentFireMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// Array of firing states defining available firemodes
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> FiringStatesArray
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// Defines the type of fire (see Enum above) for each mode
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Weapon.EWeaponFireType> WeaponFireTypes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Weapon.EWeaponFireType>>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// The Class of Projectile to spawn
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> WeaponProjectiles
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// Holds the amount of time a single shot takes
    /// </summary>
    public unsafe BmSDK.TArray<float> FireInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// How much of a spread between shots
    /// </summary>
    public unsafe BmSDK.TArray<float> Spread
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// How much damage does a given instanthit shot do
    /// </summary>
    public unsafe BmSDK.TArray<float> InstantHitDamage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// momentum transfer scaling for instant hit damage
    /// </summary>
    public unsafe BmSDK.TArray<float> InstantHitMomentum
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// DamageTypes for Instant Hit Weapons
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> InstantHitDamageTypes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// How long does it take to Equip this weapon
    /// </summary>
    public unsafe float EquipTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 604); }
    }

    /// <summary>
    /// How long does it take to put this weapon down
    /// </summary>
    public unsafe float PutDownTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 608); }
    }

    /// <summary>
    /// Holds an offest for spawning protectile effects.
    /// </summary>
    public unsafe ref System.Numerics.Vector3 FireOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 612);

    /// <summary>
    /// Set to put weapon down at the end of a state. Typically used to change weapons on state changes (weapon up, stopped firing...)
    /// </summary>
    public unsafe bool bWeaponPutDown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// Can player toss his weapon out? Typically false for default inventory.
    /// </summary>
    public unsafe bool bCanThrow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// Set from ClientWeaponSet() when it has to go through PendingClientWeaponSet, to preserve those variables.
    /// </summary>
    public unsafe bool bWasOptionalSet
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// Set from ClientWeaponSet() when it has to go through PendingClientWeaponSet, to preserve those variables.
    /// </summary>
    public unsafe bool bWasDoNotActivate
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    public unsafe bool bInstantHit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    public unsafe bool bMeleeWeapon
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 624); }
    }

    /// <summary>
    /// Range of Weapon, used for Traces (InstantFire, ProjectileFire, AdjustAim...)
    /// </summary>
    public unsafe float WeaponRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }

    /// <summary>
    /// Weapon Mesh
    /// </summary>
    public unsafe BmSDK.Engine.MeshComponent Mesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MeshComponent>(Ptr + 632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 632); }
    }

    /// <summary>
    /// When no duration is specified, speed to play anims.
    /// </summary>
    public unsafe float DefaultAnimSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 636); }
    }

    /// <summary>
    /// Configurable weapon priority. Ties (mod weapons) are broken by GroupWeight
    /// </summary>
    public unsafe float Priority
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 640); }
    }

    /// <summary>
    /// Current AI controlling this weapon
    /// </summary>
    public unsafe BmSDK.Engine.AIController AIController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AIController>(Ptr + 644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 644); }
    }

    public unsafe BmSDK.TArray<byte> ShouldFireOnRelease
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<byte>>(Ptr + 648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 648); }
    }

    public unsafe float AIRating
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// Cache MaxRange of weapon
    /// </summary>
    public unsafe float CachedMaxRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// This enum defines the firing type for the weapon.
    /// <list type="bullet">
    /// <item>EWFT_InstantHit - The weapon traces a shot to determine a hit and immediately causes an effect</item>
    /// <item>EWFT_Projectile - The weapon spawns a new projectile pointed at the crosshair</item>
    /// <item>EWFT_Custom - Requires a custom fire sequence</item>
    /// </list>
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
