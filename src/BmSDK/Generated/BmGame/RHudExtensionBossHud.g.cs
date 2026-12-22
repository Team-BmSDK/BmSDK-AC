#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RHudExtensionBossHud<br/>
/// (size = 172)
/// (flags = 18)
/// </summary>
public partial class RHudExtensionBossHud : BmSDK.BmGame.RHudExtension, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RHudExtensionBossHud", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RHudExtensionBossHud.
    /// </summary>
    public static RHudExtensionBossHud DefaultObject => (RHudExtensionBossHud)StaticClass().DefaultObject;

    internal RHudExtensionBossHud() { }

    /// <summary>
    /// Constructs a new RHudExtensionBossHud
    /// </summary>
    public RHudExtensionBossHud(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RHudExtensionBossHud Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RHudExtensionBossHud(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionBossHud>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetTelemetryInformation;
    /// <summary>
    /// Function: SetTelemetryInformation
    /// </summary>
    public unsafe virtual void SetTelemetryInformation(BmSDK.FString ColourMode, BmSDK.FString TelemetryMessage)
    {
        if (__fn_SetTelemetryInformation?.IsValid != true) __fn_SetTelemetryInformation = this.FindFunction("SetTelemetryInformation", true);
        var funcManaged = __fn_SetTelemetryInformation;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ColourMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TelemetryMessage, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FailedJammingAlert;
    /// <summary>
    /// Function: FailedJammingAlert
    /// </summary>
    public unsafe virtual void FailedJammingAlert()
    {
        if (__fn_FailedJammingAlert?.IsValid != true) __fn_FailedJammingAlert = this.FindFunction("FailedJammingAlert", true);
        var funcManaged = __fn_FailedJammingAlert;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AbortDetectiveJamming;
    /// <summary>
    /// Function: AbortDetectiveJamming
    /// </summary>
    public unsafe virtual void AbortDetectiveJamming()
    {
        if (__fn_AbortDetectiveJamming?.IsValid != true) __fn_AbortDetectiveJamming = this.FindFunction("AbortDetectiveJamming", true);
        var funcManaged = __fn_AbortDetectiveJamming;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitiateDetectiveJamming;
    /// <summary>
    /// Function: InitiateDetectiveJamming
    /// </summary>
    public unsafe virtual void InitiateDetectiveJamming()
    {
        if (__fn_InitiateDetectiveJamming?.IsValid != true) __fn_InitiateDetectiveJamming = this.FindFunction("InitiateDetectiveJamming", true);
        var funcManaged = __fn_InitiateDetectiveJamming;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowLockingOnState;
    /// <summary>
    /// Function: ShowLockingOnState
    /// </summary>
    public unsafe virtual void ShowLockingOnState(bool bShow)
    {
        if (__fn_ShowLockingOnState?.IsValid != true) __fn_ShowLockingOnState = this.FindFunction("ShowLockingOnState", true);
        var funcManaged = __fn_ShowLockingOnState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShow, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDetectiveJammerLevel;
    /// <summary>
    /// Function: SetDetectiveJammerLevel
    /// </summary>
    public unsafe virtual void SetDetectiveJammerLevel(float zeroToOne)
    {
        if (__fn_SetDetectiveJammerLevel?.IsValid != true) __fn_SetDetectiveJammerLevel = this.FindFunction("SetDetectiveJammerLevel", true);
        var funcManaged = __fn_SetDetectiveJammerLevel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(zeroToOne, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvestigateModeActive;
    /// <summary>
    /// Function: SetInvestigateModeActive
    /// </summary>
    public unsafe virtual void SetInvestigateModeActive(bool InvModeActive)
    {
        if (__fn_SetInvestigateModeActive?.IsValid != true) __fn_SetInvestigateModeActive = this.FindFunction("SetInvestigateModeActive", true);
        var funcManaged = __fn_SetInvestigateModeActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InvModeActive, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetIsInvestigateModeAuto;
    /// <summary>
    /// Function: SetIsInvestigateModeAuto
    /// </summary>
    public unsafe virtual void SetIsInvestigateModeAuto()
    {
        if (__fn_SetIsInvestigateModeAuto?.IsValid != true) __fn_SetIsInvestigateModeAuto = this.FindFunction("SetIsInvestigateModeAuto", true);
        var funcManaged = __fn_SetIsInvestigateModeAuto;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopRechargeGeneric;
    /// <summary>
    /// Function: StopRechargeGeneric
    /// </summary>
    public unsafe virtual void StopRechargeGeneric()
    {
        if (__fn_StopRechargeGeneric?.IsValid != true) __fn_StopRechargeGeneric = this.FindFunction("StopRechargeGeneric", true);
        var funcManaged = __fn_StopRechargeGeneric;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartRechargeGeneric;
    /// <summary>
    /// Function: StartRechargeGeneric
    /// </summary>
    public unsafe virtual void StartRechargeGeneric()
    {
        if (__fn_StartRechargeGeneric?.IsValid != true) __fn_StartRechargeGeneric = this.FindFunction("StartRechargeGeneric", true);
        var funcManaged = __fn_StartRechargeGeneric;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShakeBossHealthBarGeneric;
    /// <summary>
    /// Function: ShakeBossHealthBarGeneric
    /// </summary>
    public unsafe virtual void ShakeBossHealthBarGeneric()
    {
        if (__fn_ShakeBossHealthBarGeneric?.IsValid != true) __fn_ShakeBossHealthBarGeneric = this.FindFunction("ShakeBossHealthBarGeneric", true);
        var funcManaged = __fn_ShakeBossHealthBarGeneric;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShakeBossHealthBar;
    /// <summary>
    /// Function: ShakeBossHealthBar
    /// </summary>
    public unsafe virtual void ShakeBossHealthBar(int shake_magnitude, float shake_duration)
    {
        if (__fn_ShakeBossHealthBar?.IsValid != true) __fn_ShakeBossHealthBar = this.FindFunction("ShakeBossHealthBar", true);
        var funcManaged = __fn_ShakeBossHealthBar;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(shake_magnitude, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(shake_duration, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetBossArmour;
    /// <summary>
    /// Function: SetBossArmour
    /// </summary>
    public unsafe virtual void SetBossArmour(float current_armour)
    {
        if (__fn_SetBossArmour?.IsValid != true) __fn_SetBossArmour = this.FindFunction("SetBossArmour", true);
        var funcManaged = __fn_SetBossArmour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_armour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetBossHealthNoShake;
    /// <summary>
    /// Function: SetBossHealthNoShake
    /// </summary>
    public unsafe virtual void SetBossHealthNoShake(float new_health)
    {
        if (__fn_SetBossHealthNoShake?.IsValid != true) __fn_SetBossHealthNoShake = this.FindFunction("SetBossHealthNoShake", true);
        var funcManaged = __fn_SetBossHealthNoShake;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_health, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitHealthBar;
    /// <summary>
    /// Function: InitHealthBar
    /// </summary>
    public unsafe virtual void InitHealthBar(float init_health)
    {
        if (__fn_InitHealthBar?.IsValid != true) __fn_InitHealthBar = this.FindFunction("InitHealthBar", true);
        var funcManaged = __fn_InitHealthBar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(init_health, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Close;
    /// <summary>
    /// Function: Close
    /// </summary>
    public unsafe override void Close()
    {
        if (__name_Close.Index == 0) __name_Close = new("Close");
        var funcManaged = this.FindFunction(__name_Close, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe override bool Init(BmSDK.BmGame.RPlayerController _RPC, BmSDK.FString _ExtensionName, BmSDK.FString _ExtensionPath)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RPC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionPath, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetDMMLevel
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetDMMLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 132); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetTelemetryInformation
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetTelemetryInformation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 144); }
    }

    /// <summary>
    /// BoolProperty: bInvestigateModeActive
    /// </summary>
    public unsafe bool bInvestigateModeActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 156) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 156); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 156); }
    }

    /// <summary>
    /// BoolProperty: ShowPlayerHealthWhenBossHealthFirstShown
    /// </summary>
    public unsafe bool ShowPlayerHealthWhenBossHealthFirstShown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 156) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 156); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 156); }
    }

    /// <summary>
    /// StrProperty: CurrentTelemetryMessage
    /// </summary>
    public unsafe BmSDK.FString CurrentTelemetryMessage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }
}
