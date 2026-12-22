#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RHudExtensionTargets<br/>
/// (size = 356)
/// (flags = 134217874)
/// </summary>
public partial class RHudExtensionTargets : BmSDK.BmGame.RHudExtension, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RHudExtensionTargets", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RHudExtensionTargets.
    /// </summary>
    public static RHudExtensionTargets DefaultObject => (RHudExtensionTargets)StaticClass().DefaultObject;

    internal RHudExtensionTargets() { }

    /// <summary>
    /// Constructs a new RHudExtensionTargets
    /// </summary>
    public RHudExtensionTargets(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RHudExtensionTargets Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RHudExtensionTargets(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionTargets>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetTargetJammerLockonProportion;
    /// <summary>
    /// Function: SetTargetJammerLockonProportion
    /// </summary>
    public unsafe virtual void SetTargetJammerLockonProportion(int CursorID, float Proportion)
    {
        if (__fn_SetTargetJammerLockonProportion?.IsValid != true) __fn_SetTargetJammerLockonProportion = this.FindFunction("SetTargetJammerLockonProportion", true);
        var funcManaged = __fn_SetTargetJammerLockonProportion;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CursorID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Proportion, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TargetCursorPrivate;
    /// <summary>
    /// Function: TargetCursorPrivate
    /// </summary>
    public unsafe virtual void TargetCursorPrivate(int CursorID, BmSDK.FString AnimName, bool bVisible, bool bSnapToPosition, float X, float Y, float Depth, bool Pulsing, int Charges, int MaxCharges)
    {
        if (__fn_TargetCursorPrivate?.IsValid != true) __fn_TargetCursorPrivate = this.FindFunction("TargetCursorPrivate", true);
        var funcManaged = __fn_TargetCursorPrivate;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CursorID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSnapToPosition, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Depth, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pulsing, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Charges, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxCharges, paramsPtr + 44);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TargetCursor;
    /// <summary>
    /// Function: TargetCursor
    /// </summary>
    public unsafe virtual void TargetCursor(int CursorID, BmSDK.FString AnimName, bool bVisible, bool bSnapToPosition, float X, float Y, float Depth, bool Pulsing = default, int Charges = default, int MaxCharges = default)
    {
        if (__fn_TargetCursor?.IsValid != true) __fn_TargetCursor = this.FindFunction("TargetCursor", true);
        var funcManaged = __fn_TargetCursor;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CursorID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSnapToPosition, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Depth, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pulsing, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Charges, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxCharges, paramsPtr + 44);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearAllCursors;
    /// <summary>
    /// Function: ClearAllCursors
    /// </summary>
    public unsafe virtual void ClearAllCursors()
    {
        if (__fn_ClearAllCursors?.IsValid != true) __fn_ClearAllCursors = this.FindFunction("ClearAllCursors", true);
        var funcManaged = __fn_ClearAllCursors;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayMissileLaunchText;
    /// <summary>
    /// Function: DisplayMissileLaunchText
    /// </summary>
    public unsafe virtual void DisplayMissileLaunchText(BmSDK.FString TextToDisplay, float DisplayDuration)
    {
        if (__fn_DisplayMissileLaunchText?.IsValid != true) __fn_DisplayMissileLaunchText = this.FindFunction("DisplayMissileLaunchText", true);
        var funcManaged = __fn_DisplayMissileLaunchText;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextToDisplay, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisplayDuration, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideGrenadeWarning;
    /// <summary>
    /// Function: HideGrenadeWarning
    /// </summary>
    public unsafe virtual void HideGrenadeWarning()
    {
        if (__fn_HideGrenadeWarning?.IsValid != true) __fn_HideGrenadeWarning = this.FindFunction("HideGrenadeWarning", true);
        var funcManaged = __fn_HideGrenadeWarning;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Private_CachedFunction_SetGrenadeWarning;
    /// <summary>
    /// Function: Private_CachedFunction_SetGrenadeWarning
    /// </summary>
    public unsafe virtual void Private_CachedFunction_SetGrenadeWarning(float grenade_x, float grenade_y, bool is_grenade)
    {
        if (__fn_Private_CachedFunction_SetGrenadeWarning?.IsValid != true) __fn_Private_CachedFunction_SetGrenadeWarning = this.FindFunction("Private_CachedFunction_SetGrenadeWarning", true);
        var funcManaged = __fn_Private_CachedFunction_SetGrenadeWarning;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(grenade_x, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(grenade_y, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_grenade, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGrenadeWarning;
    /// <summary>
    /// Function: SetGrenadeWarning
    /// </summary>
    public unsafe virtual void SetGrenadeWarning(System.Numerics.Vector3 GrenadePosition, bool IsGrenadeType = default)
    {
        if (__fn_SetGrenadeWarning?.IsValid != true) __fn_SetGrenadeWarning = this.FindFunction("SetGrenadeWarning", true);
        var funcManaged = __fn_SetGrenadeWarning;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GrenadePosition, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IsGrenadeType, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateMissileWarning;
    /// <summary>
    /// Function: UpdateMissileWarning
    /// </summary>
    public unsafe virtual void UpdateMissileWarning()
    {
        if (__fn_UpdateMissileWarning?.IsValid != true) __fn_UpdateMissileWarning = this.FindFunction("UpdateMissileWarning", true);
        var funcManaged = __fn_UpdateMissileWarning;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMissileWarning;
    /// <summary>
    /// Function: SetMissileWarning
    /// </summary>
    public unsafe virtual void SetMissileWarning(System.Numerics.Vector3 _MissilePosition)
    {
        if (__fn_SetMissileWarning?.IsValid != true) __fn_SetMissileWarning = this.FindFunction("SetMissileWarning", true);
        var funcManaged = __fn_SetMissileWarning;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_MissilePosition, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMarkerAttributes;
    /// <summary>
    /// Function: SetMarkerAttributes
    /// </summary>
    public unsafe virtual void SetMarkerAttributes(int MarkerIndex, bool MarkerVisible, float MarkerAngle)
    {
        if (__fn_SetMarkerAttributes?.IsValid != true) __fn_SetMarkerAttributes = this.FindFunction("SetMarkerAttributes", true);
        var funcManaged = __fn_SetMarkerAttributes;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerVisible, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerAngle, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsMarkerVisible;
    /// <summary>
    /// Function: IsMarkerVisible
    /// </summary>
    public unsafe virtual bool IsMarkerVisible(int MarkerIndex)
    {
        if (__fn_IsMarkerVisible?.IsValid != true) __fn_IsMarkerVisible = this.FindFunction("IsMarkerVisible", true);
        var funcManaged = __fn_IsMarkerVisible;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_NotifyMarkerLocationChanged;
    /// <summary>
    /// Function: NotifyMarkerLocationChanged
    /// </summary>
    public unsafe virtual void NotifyMarkerLocationChanged(int MarkerIndex)
    {
        if (__fn_NotifyMarkerLocationChanged?.IsValid != true) __fn_NotifyMarkerLocationChanged = this.FindFunction("NotifyMarkerLocationChanged", true);
        var funcManaged = __fn_NotifyMarkerLocationChanged;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCustomMarkerFrameString;
    /// <summary>
    /// Function: SetCustomMarkerFrameString
    /// </summary>
    public unsafe virtual void SetCustomMarkerFrameString(BmSDK.FString FrameString)
    {
        if (__fn_SetCustomMarkerFrameString?.IsValid != true) __fn_SetCustomMarkerFrameString = this.FindFunction("SetCustomMarkerFrameString", true);
        var funcManaged = __fn_SetCustomMarkerFrameString;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FrameString, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckCustomMarkerFrame;
    /// <summary>
    /// Function: CheckCustomMarkerFrame
    /// </summary>
    public unsafe virtual bool CheckCustomMarkerFrame(BmSDK.FString TestSubstring, BmSDK.FString FrameToSet)
    {
        if (__fn_CheckCustomMarkerFrame?.IsValid != true) __fn_CheckCustomMarkerFrame = this.FindFunction("CheckCustomMarkerFrame", true);
        var funcManaged = __fn_CheckCustomMarkerFrame;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestSubstring, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FrameToSet, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_SetCustomMarkerIconTypeName;
    /// <summary>
    /// Function: SetCustomMarkerIconTypeName
    /// </summary>
    public unsafe virtual void SetCustomMarkerIconTypeName(BmSDK.FString _CustomMarkerIconName)
    {
        if (__fn_SetCustomMarkerIconTypeName?.IsValid != true) __fn_SetCustomMarkerIconTypeName = this.FindFunction("SetCustomMarkerIconTypeName", true);
        var funcManaged = __fn_SetCustomMarkerIconTypeName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CustomMarkerIconName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideCompass;
    /// <summary>
    /// Function: HideCompass
    /// </summary>
    public unsafe virtual void HideCompass()
    {
        if (__fn_HideCompass?.IsValid != true) __fn_HideCompass = this.FindFunction("HideCompass", true);
        var funcManaged = __fn_HideCompass;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCompassAnglePrivate;
    /// <summary>
    /// Function: SetCompassAnglePrivate
    /// </summary>
    public unsafe virtual void SetCompassAnglePrivate(float CompassAngle)
    {
        if (__fn_SetCompassAnglePrivate?.IsValid != true) __fn_SetCompassAnglePrivate = this.FindFunction("SetCompassAnglePrivate", true);
        var funcManaged = __fn_SetCompassAnglePrivate;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CompassAngle, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCompassAngle;
    /// <summary>
    /// Function: SetCompassAngle
    /// </summary>
    public unsafe virtual void SetCompassAngle(float CompassAngle)
    {
        if (__fn_SetCompassAngle?.IsValid != true) __fn_SetCompassAngle = this.FindFunction("SetCompassAngle", true);
        var funcManaged = __fn_SetCompassAngle;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CompassAngle, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetAnytimeAngle;
    /// <summary>
    /// Function: SetAnytimeAngle
    /// </summary>
    public unsafe virtual void SetAnytimeAngle(bool bVisible, float anytimeAngle)
    {
        if (__fn_SetAnytimeAngle?.IsValid != true) __fn_SetAnytimeAngle = this.FindFunction("SetAnytimeAngle", true);
        var funcManaged = __fn_SetAnytimeAngle;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(anytimeAngle, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawGrappleIconAtEndOfHudUpdate;
    /// <summary>
    /// Function: DrawGrappleIconAtEndOfHudUpdate
    /// </summary>
    public unsafe virtual void DrawGrappleIconAtEndOfHudUpdate()
    {
        if (__fn_DrawGrappleIconAtEndOfHudUpdate?.IsValid != true) __fn_DrawGrappleIconAtEndOfHudUpdate = this.FindFunction("DrawGrappleIconAtEndOfHudUpdate", true);
        var funcManaged = __fn_DrawGrappleIconAtEndOfHudUpdate;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Private_SendAnytime;
    /// <summary>
    /// Function: Private_SendAnytime
    /// </summary>
    public unsafe virtual void Private_SendAnytime(bool bVisible, float X, float Y, BmSDK.FString AnimName, bool bRestart, float Depth)
    {
        if (__fn_Private_SendAnytime?.IsValid != true) __fn_Private_SendAnytime = this.FindFunction("Private_SendAnytime", true);
        var funcManaged = __fn_Private_SendAnytime;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRestart, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Depth, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowGrappleIcon;
    /// <summary>
    /// Function: ShowGrappleIcon
    /// </summary>
    public unsafe virtual void ShowGrappleIcon(bool bVisible, float X, float Y, BmSDK.FString AnimName, bool bRestart, float Depth)
    {
        if (__fn_ShowGrappleIcon?.IsValid != true) __fn_ShowGrappleIcon = this.FindFunction("ShowGrappleIcon", true);
        var funcManaged = __fn_ShowGrappleIcon;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRestart, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Depth, paramsPtr + 28);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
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
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RPC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionPath, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    /// <summary>
    /// Enum: EObjectiveMarkerTypes
    /// </summary>
    public enum EObjectiveMarkerTypes : byte
    {
        OMT_Objective = 0,
        OMT_Custom = 1,
        OMT_MAX = 2,
    }

    /// <summary>
    /// BoolProperty: Anytime_bVisible
    /// </summary>
    public unsafe bool Anytime_bVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: Anytime_bRestart
    /// </summary>
    public unsafe bool Anytime_bRestart
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: AnytimeAngleVisible
    /// </summary>
    public unsafe bool AnytimeAngleVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: bInSplitscreen
    /// </summary>
    public unsafe bool bInSplitscreen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: bCompassVisible
    /// </summary>
    public unsafe bool bCompassVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: bGrenadeWarningActive
    /// </summary>
    public unsafe bool bGrenadeWarningActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: CustomMarkerSuppressesExtraHud
    /// </summary>
    public unsafe bool CustomMarkerSuppressesExtraHud
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// BoolProperty: MissileIsActive
    /// </summary>
    public unsafe bool MissileIsActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 132); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 132); }
    }

    /// <summary>
    /// FloatProperty: Anytime_X
    /// </summary>
    public unsafe float Anytime_X
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 136); }
    }

    /// <summary>
    /// FloatProperty: Anytime_Y
    /// </summary>
    public unsafe float Anytime_Y
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// FloatProperty: Anytime_Depth
    /// </summary>
    public unsafe float Anytime_Depth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 144); }
    }

    /// <summary>
    /// StrProperty: Anytime_AnimName
    /// </summary>
    public unsafe BmSDK.FString Anytime_AnimName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// FloatProperty: AnytimeAngleValue
    /// </summary>
    public unsafe float AnytimeAngleValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// ArrayProperty: abMarkersVisible
    /// </summary>
    public unsafe BmSDK.TArray<bool> abMarkersVisible
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// ArrayProperty: abMarkerAngles
    /// </summary>
    public unsafe BmSDK.TArray<float> abMarkerAngles
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 176); }
    }

    /// <summary>
    /// ArrayProperty: avMarkerWorldPositions
    /// </summary>
    public unsafe BmSDK.TArray<System.Numerics.Vector3> avMarkerWorldPositions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.Numerics.Vector3>>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }

    /// <summary>
    /// ArrayProperty: abReticlesVisible
    /// </summary>
    public unsafe BmSDK.TArray<bool> abReticlesVisible
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }

    /// <summary>
    /// ArrayProperty: avReticlesPositions
    /// </summary>
    public unsafe BmSDK.TArray<System.Numerics.Vector3> avReticlesPositions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.Numerics.Vector3>>(Ptr + 212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 212); }
    }

    /// <summary>
    /// IntProperty: IgnoreCompassCountdown
    /// </summary>
    public unsafe int IgnoreCompassCountdown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    /// <summary>
    /// FloatProperty: LastCompassAngle
    /// </summary>
    public unsafe float LastCompassAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    /// <summary>
    /// StrProperty: CustomMarkerFrameString
    /// </summary>
    public unsafe BmSDK.FString CustomMarkerFrameString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }

    /// <summary>
    /// StrProperty: CustomMarkerIconName
    /// </summary>
    public unsafe BmSDK.FString CustomMarkerIconName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_ShowAnyTimePrompt
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_ShowAnyTimePrompt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_DrawTargetNow
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_DrawTargetNow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetAnyTimeAngle
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetAnyTimeAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 280); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetCompassAngle
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetCompassAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 292); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_TargetCursorShow
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_TargetCursorShow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 304); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetLockonProportion
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetLockonProportion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetGrenadeWarning
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetGrenadeWarning
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 328); }
    }

    /// <summary>
    /// StructProperty: MissilePosition
    /// </summary>
    public unsafe ref System.Numerics.Vector3 MissilePosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 340);

    /// <summary>
    /// IntProperty: MaxTargetCursorIndex
    /// </summary>
    public unsafe int MaxTargetCursorIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 352); }
    }
}
