#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RHudExtensionExtra<br/>
/// (size = 320)
/// (flags = 18)
/// </summary>
public partial class RHudExtensionExtra : BmSDK.BmGame.RHudExtension, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RHudExtensionExtra", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RHudExtensionExtra.
    /// </summary>
    public static RHudExtensionExtra DefaultObject => (RHudExtensionExtra)StaticClass().DefaultObject;

    internal RHudExtensionExtra() { }

    /// <summary>
    /// Constructs a new RHudExtensionExtra
    /// </summary>
    public RHudExtensionExtra(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RHudExtensionExtra Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RHudExtensionExtra(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionExtra>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_HideProximityInfo;
    /// <summary>
    /// Function: HideProximityInfo
    /// </summary>
    public unsafe virtual void HideProximityInfo(int enemy_index)
    {
        if (__fn_HideProximityInfo?.IsValid != true) __fn_HideProximityInfo = this.FindFunction("HideProximityInfo", true);
        var funcManaged = __fn_HideProximityInfo;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(enemy_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendProximityInfo;
    /// <summary>
    /// Function: SendProximityInfo
    /// </summary>
    public unsafe virtual void SendProximityInfo(int enemy_index, float Angle, float Proximity)
    {
        if (__fn_SendProximityInfo?.IsValid != true) __fn_SendProximityInfo = this.FindFunction("SendProximityInfo", true);
        var funcManaged = __fn_SendProximityInfo;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(enemy_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Angle, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Proximity, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearProximityData;
    /// <summary>
    /// Function: ClearProximityData
    /// </summary>
    public unsafe virtual void ClearProximityData()
    {
        if (__fn_ClearProximityData?.IsValid != true) __fn_ClearProximityData = this.FindFunction("ClearProximityData", true);
        var funcManaged = __fn_ClearProximityData;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNoise;
    /// <summary>
    /// Function: SetNoise
    /// </summary>
    public unsafe virtual void SetNoise(int Percentage, int AmbientPercentage, bool bWarning)
    {
        if (__fn_SetNoise?.IsValid != true) __fn_SetNoise = this.FindFunction("SetNoise", true);
        var funcManaged = __fn_SetNoise;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Percentage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AmbientPercentage, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWarning, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetIceMeterNoise;
    /// <summary>
    /// Function: SetIceMeterNoise
    /// </summary>
    public unsafe virtual bool SetIceMeterNoise(int Percentage, int AmbientPercentage, bool bWarning)
    {
        if (__name_SetIceMeterNoise.Index == 0) __name_SetIceMeterNoise = new("SetIceMeterNoise");
        var funcManaged = this.FindFunction(__name_SetIceMeterNoise, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Percentage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AmbientPercentage, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWarning, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SetInvestigateJammerSource;
    /// <summary>
    /// Function: SetInvestigateJammerSource
    /// </summary>
    public unsafe virtual void SetInvestigateJammerSource(bool source_visible, float source_x, float source_y)
    {
        if (__fn_SetInvestigateJammerSource?.IsValid != true) __fn_SetInvestigateJammerSource = this.FindFunction("SetInvestigateJammerSource", true);
        var funcManaged = __fn_SetInvestigateJammerSource;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(source_visible, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(source_x, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(source_y, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCompassDir;
    /// <summary>
    /// Function: SetCompassDir
    /// </summary>
    public unsafe virtual void SetCompassDir(float Direction)
    {
        if (__fn_SetCompassDir?.IsValid != true) __fn_SetCompassDir = this.FindFunction("SetCompassDir", true);
        var funcManaged = __fn_SetCompassDir;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Direction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRangeFloat;
    /// <summary>
    /// Function: SetRangeFloat
    /// </summary>
    public unsafe virtual void SetRangeFloat(float Range, float MaxRange)
    {
        if (__fn_SetRangeFloat?.IsValid != true) __fn_SetRangeFloat = this.FindFunction("SetRangeFloat", true);
        var funcManaged = __fn_SetRangeFloat;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Range, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxRange, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRange;
    /// <summary>
    /// Function: SetRange
    /// </summary>
    public unsafe virtual void SetRange(int Range)
    {
        if (__fn_SetRange?.IsValid != true) __fn_SetRange = this.FindFunction("SetRange", true);
        var funcManaged = __fn_SetRange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Range, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayNoSignalFound;
    /// <summary>
    /// Function: DisplayNoSignalFound
    /// </summary>
    public unsafe virtual void DisplayNoSignalFound()
    {
        if (__fn_DisplayNoSignalFound?.IsValid != true) __fn_DisplayNoSignalFound = this.FindFunction("DisplayNoSignalFound", true);
        var funcManaged = __fn_DisplayNoSignalFound;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetJammerTrackingDetails;
    /// <summary>
    /// Function: SetJammerTrackingDetails
    /// </summary>
    public unsafe virtual void SetJammerTrackingDetails(float distance_metres, float yaw_zero_to_one, float pitch_zero_to_one)
    {
        if (__fn_SetJammerTrackingDetails?.IsValid != true) __fn_SetJammerTrackingDetails = this.FindFunction("SetJammerTrackingDetails", true);
        var funcManaged = __fn_SetJammerTrackingDetails;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_metres, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(yaw_zero_to_one, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pitch_zero_to_one, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRadioTrackingDetails;
    /// <summary>
    /// Function: SetRadioTrackingDetails
    /// </summary>
    public unsafe virtual void SetRadioTrackingDetails(float distance_metres, float distance_log, float yaw_zero_to_one, float pitch_zero_to_one)
    {
        if (__fn_SetRadioTrackingDetails?.IsValid != true) __fn_SetRadioTrackingDetails = this.FindFunction("SetRadioTrackingDetails", true);
        var funcManaged = __fn_SetRadioTrackingDetails;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_metres, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_log, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(yaw_zero_to_one, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pitch_zero_to_one, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LostTrackerSignal;
    /// <summary>
    /// Function: LostTrackerSignal
    /// </summary>
    public unsafe virtual void LostTrackerSignal()
    {
        if (__fn_LostTrackerSignal?.IsValid != true) __fn_LostTrackerSignal = this.FindFunction("LostTrackerSignal", true);
        var funcManaged = __fn_LostTrackerSignal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetNinjaTrackingDepth;
    /// <summary>
    /// Function: SetNinjaTrackingDepth
    /// </summary>
    public unsafe virtual void SetNinjaTrackingDepth(float NewDepth)
    {
        if (__name_SetNinjaTrackingDepth.Index == 0) __name_SetNinjaTrackingDepth = new("SetNinjaTrackingDepth");
        var funcManaged = this.FindFunction(__name_SetNinjaTrackingDepth, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewDepth, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_JustShowDistance;
    /// <summary>
    /// Function: JustShowDistance
    /// </summary>
    public unsafe virtual void JustShowDistance(int distance_to_target, int elevation)
    {
        if (__fn_JustShowDistance?.IsValid != true) __fn_JustShowDistance = this.FindFunction("JustShowDistance", true);
        var funcManaged = __fn_JustShowDistance;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_to_target, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(elevation, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FirePulse;
    /// <summary>
    /// Function: FirePulse
    /// </summary>
    public unsafe virtual void FirePulse(int distance_to_target, int elevation)
    {
        if (__fn_FirePulse?.IsValid != true) __fn_FirePulse = this.FindFunction("FirePulse", true);
        var funcManaged = __fn_FirePulse;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_to_target, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(elevation, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetReticleScreenLocation;
    /// <summary>
    /// Function: SetReticleScreenLocation
    /// </summary>
    public unsafe virtual void SetReticleScreenLocation(float screen_x, float screen_y)
    {
        if (__fn_SetReticleScreenLocation?.IsValid != true) __fn_SetReticleScreenLocation = this.FindFunction("SetReticleScreenLocation", true);
        var funcManaged = __fn_SetReticleScreenLocation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(screen_x, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(screen_y, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RestoreInvestigateModeAuto;
    /// <summary>
    /// Function: RestoreInvestigateModeAuto
    /// </summary>
    public unsafe virtual void RestoreInvestigateModeAuto()
    {
        if (__fn_RestoreInvestigateModeAuto?.IsValid != true) __fn_RestoreInvestigateModeAuto = this.FindFunction("RestoreInvestigateModeAuto", true);
        var funcManaged = __fn_RestoreInvestigateModeAuto;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_CloseScreen;
    /// <summary>
    /// Function: CloseScreen
    /// </summary>
    public unsafe virtual void CloseScreen()
    {
        if (__fn_CloseScreen?.IsValid != true) __fn_CloseScreen = this.FindFunction("CloseScreen", true);
        var funcManaged = __fn_CloseScreen;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideItem;
    /// <summary>
    /// Function: HideItem
    /// </summary>
    public unsafe virtual void HideItem(BmSDK.FString ItemName)
    {
        if (__fn_HideItem?.IsValid != true) __fn_HideItem = this.FindFunction("HideItem", true);
        var funcManaged = __fn_HideItem;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowItem;
    /// <summary>
    /// Function: ShowItem
    /// </summary>
    public unsafe virtual void ShowItem(BmSDK.FString ItemName)
    {
        if (__fn_ShowItem?.IsValid != true) __fn_ShowItem = this.FindFunction("ShowItem", true);
        var funcManaged = __fn_ShowItem;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KismetControlsInOut;
    /// <summary>
    /// Function: KismetControlsInOut
    /// </summary>
    public unsafe virtual void KismetControlsInOut(bool bTrue)
    {
        if (__fn_KismetControlsInOut?.IsValid != true) __fn_KismetControlsInOut = this.FindFunction("KismetControlsInOut", true);
        var funcManaged = __fn_KismetControlsInOut;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVisibilityPrivate;
    /// <summary>
    /// Function: UpdateVisibilityPrivate
    /// </summary>
    public unsafe virtual void UpdateVisibilityPrivate(bool bTrue)
    {
        if (__fn_UpdateVisibilityPrivate?.IsValid != true) __fn_UpdateVisibilityPrivate = this.FindFunction("UpdateVisibilityPrivate", true);
        var funcManaged = __fn_UpdateVisibilityPrivate;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVisibilityAuto;
    /// <summary>
    /// Function: UpdateVisibilityAuto
    /// </summary>
    public unsafe virtual void UpdateVisibilityAuto()
    {
        if (__fn_UpdateVisibilityAuto?.IsValid != true) __fn_UpdateVisibilityAuto = this.FindFunction("UpdateVisibilityAuto", true);
        var funcManaged = __fn_UpdateVisibilityAuto;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetExtraHudSuppressedByGadget;
    /// <summary>
    /// Function: SetExtraHudSuppressedByGadget
    /// </summary>
    public unsafe virtual void SetExtraHudSuppressedByGadget(bool bTrue)
    {
        if (__fn_SetExtraHudSuppressedByGadget?.IsValid != true) __fn_SetExtraHudSuppressedByGadget = this.FindFunction("SetExtraHudSuppressedByGadget", true);
        var funcManaged = __fn_SetExtraHudSuppressedByGadget;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetExtraHudSuppressedByObjective;
    /// <summary>
    /// Function: SetExtraHudSuppressedByObjective
    /// </summary>
    public unsafe virtual void SetExtraHudSuppressedByObjective(bool bTrue)
    {
        if (__fn_SetExtraHudSuppressedByObjective?.IsValid != true) __fn_SetExtraHudSuppressedByObjective = this.FindFunction("SetExtraHudSuppressedByObjective", true);
        var funcManaged = __fn_SetExtraHudSuppressedByObjective;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetExtraHudVisible;
    /// <summary>
    /// Function: SetExtraHudVisible
    /// </summary>
    public unsafe virtual void SetExtraHudVisible(bool bTrue)
    {
        if (__fn_SetExtraHudVisible?.IsValid != true) __fn_SetExtraHudVisible = this.FindFunction("SetExtraHudVisible", true);
        var funcManaged = __fn_SetExtraHudVisible;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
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
    /// ObjectProperty: CachedMovieInfo
    /// </summary>
    public unsafe BmSDK.GFxUI.SwfMovie CachedMovieInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: bShowHudOnlyInDetectiveMode
    /// </summary>
    public unsafe bool bShowHudOnlyInDetectiveMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// BoolProperty: bJammerSourceVisible
    /// </summary>
    public unsafe bool bJammerSourceVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// BoolProperty: SuppressedByObjective
    /// </summary>
    public unsafe bool SuppressedByObjective
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// BoolProperty: SuppressedByGadget
    /// </summary>
    public unsafe bool SuppressedByGadget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// BoolProperty: ExtraHudSetVisible
    /// </summary>
    public unsafe bool ExtraHudSetVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// BoolProperty: ExtraHudCurrentlyVisible
    /// </summary>
    public unsafe bool ExtraHudCurrentlyVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// BoolProperty: ShowSpecialIntroOnInit
    /// </summary>
    public unsafe bool ShowSpecialIntroOnInit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 136); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 136); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetReticleScreenLocation
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetReticleScreenLocation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_FirePulse
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_FirePulse
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 152); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_JustShowDistance
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_JustShowDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetRadioTrackingDetails
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetRadioTrackingDetails
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 176); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetJammerTrackingDetails
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetJammerTrackingDetails
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_DisplayNoSignalFound
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_DisplayNoSignalFound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetRange
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 212); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetCompassDir
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetCompassDir
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetRangeAndAngle
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetRangeAndAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetNoise
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetNoise
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_ClearProximityData
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_ClearProximityData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SendProximityInfo
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SendProximityInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_HideProximityInfo
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_HideProximityInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetJammerSource
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetJammerSource
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 296); }
    }

    /// <summary>
    /// FloatProperty: fJammerSourceX
    /// </summary>
    public unsafe float fJammerSourceX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 308); }
    }

    /// <summary>
    /// FloatProperty: fJammerSourceY
    /// </summary>
    public unsafe float fJammerSourceY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }

    /// <summary>
    /// FloatProperty: NinjaTrackingDepth
    /// </summary>
    public unsafe float NinjaTrackingDepth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }
}
