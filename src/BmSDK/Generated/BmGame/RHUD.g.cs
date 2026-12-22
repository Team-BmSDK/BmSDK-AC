#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RHUD<br/>
/// (size = 1128)
/// (flags = 8388638)
/// </summary>
public partial class RHUD : BmSDK.BmGame.RHUDBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RHUD", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RHUD.
    /// </summary>
    public static RHUD DefaultObject => (RHUD)StaticClass().DefaultObject;

    internal RHUD() { }

    /// <summary>
    /// Constructs a new RHUD
    /// </summary>
    public RHUD(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RHUD(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHUD>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHUD>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_ShouldDrawHUD;
    /// <summary>
    /// Function: ShouldDrawHUD
    /// </summary>
    public unsafe override bool ShouldDrawHUD()
    {
        if (__name_ShouldDrawHUD.Index == 0) __name_ShouldDrawHUD = new("ShouldDrawHUD");
        var funcManaged = this.FindFunction(__name_ShouldDrawHUD, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SavedGame;
    /// <summary>
    /// Function: SavedGame
    /// </summary>
    public unsafe virtual void SavedGame(BmSDK.FString Filename)
    {
        if (__fn_SavedGame?.IsValid != true) __fn_SavedGame = this.FindFunction("SavedGame", true);
        var funcManaged = __fn_SavedGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Filename, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    /// <summary>
    /// Function: DrawHUD
    /// </summary>
    public unsafe override void DrawHUD()
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawDroneBombDebug;
    /// <summary>
    /// Function: DrawDroneBombDebug
    /// </summary>
    public unsafe virtual void DrawDroneBombDebug(BmSDK.Engine.Canvas C)
    {
        if (__fn_DrawDroneBombDebug?.IsValid != true) __fn_DrawDroneBombDebug = this.FindFunction("DrawDroneBombDebug", true);
        var funcManaged = __fn_DrawDroneBombDebug;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawRouterDebug;
    /// <summary>
    /// Function: DrawRouterDebug
    /// </summary>
    public unsafe virtual void DrawRouterDebug(BmSDK.Engine.Canvas C)
    {
        if (__fn_DrawRouterDebug?.IsValid != true) __fn_DrawRouterDebug = this.FindFunction("DrawRouterDebug", true);
        var funcManaged = __fn_DrawRouterDebug;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawThoughts;
    /// <summary>
    /// Function: DrawThoughts
    /// </summary>
    public unsafe virtual void DrawThoughts()
    {
        if (__fn_DrawThoughts?.IsValid != true) __fn_DrawThoughts = this.FindFunction("DrawThoughts", true);
        var funcManaged = __fn_DrawThoughts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawThoughtList;
    /// <summary>
    /// Function: DrawThoughtList
    /// </summary>
    public unsafe virtual void DrawThoughtList(out BmSDK.TArray<BmSDK.Engine.Actor.FThought> ThoughtList, System.Numerics.Vector3 WorldPos)
    {
        if (__fn_DrawThoughtList?.IsValid != true) __fn_DrawThoughtList = this.FindFunction("DrawThoughtList", true);
        var funcManaged = __fn_DrawThoughtList;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WorldPos, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ThoughtList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor.FThought>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_DrawShadowedText;
    /// <summary>
    /// Function: DrawShadowedText
    /// </summary>
    public unsafe virtual void DrawShadowedText(float tx, float ty, BmSDK.FString Text)
    {
        if (__fn_DrawShadowedText?.IsValid != true) __fn_DrawShadowedText = this.FindFunction("DrawShadowedText", true);
        var funcManaged = __fn_DrawShadowedText;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(tx, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ty, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveOverlay;
    /// <summary>
    /// Function: RemoveOverlay
    /// </summary>
    public unsafe virtual void RemoveOverlay(BmSDK.BmGame.RHUDInterface hInterface)
    {
        if (__fn_RemoveOverlay?.IsValid != true) __fn_RemoveOverlay = this.FindFunction("RemoveOverlay", true);
        var funcManaged = __fn_RemoveOverlay;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(hInterface, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNewOverlay;
    /// <summary>
    /// Function: SetNewOverlay
    /// </summary>
    public unsafe virtual void SetNewOverlay(BmSDK.BmGame.RHUD.ECinematicPriorities Priority, BmSDK.BmGame.RHUDInterface hInterface)
    {
        if (__fn_SetNewOverlay?.IsValid != true) __fn_SetNewOverlay = this.FindFunction("SetNewOverlay", true);
        var funcManaged = __fn_SetNewOverlay;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Priority, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(hInterface, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BlockLevelName;
    /// <summary>
    /// Function: BlockLevelName
    /// </summary>
    public unsafe virtual bool BlockLevelName()
    {
        if (__name_BlockLevelName.Index == 0) __name_BlockLevelName = new("BlockLevelName");
        var funcManaged = this.FindFunction(__name_BlockLevelName, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DrawCinematicOverlay;
    /// <summary>
    /// Function: DrawCinematicOverlay
    /// </summary>
    public unsafe virtual void DrawCinematicOverlay()
    {
        if (__fn_DrawCinematicOverlay?.IsValid != true) __fn_DrawCinematicOverlay = this.FindFunction("DrawCinematicOverlay", true);
        var funcManaged = __fn_DrawCinematicOverlay;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowLoadingPrompt;
    /// <summary>
    /// Function: ShowLoadingPrompt
    /// </summary>
    public unsafe virtual void ShowLoadingPrompt()
    {
        if (__fn_ShowLoadingPrompt?.IsValid != true) __fn_ShowLoadingPrompt = this.FindFunction("ShowLoadingPrompt", true);
        var funcManaged = __fn_ShowLoadingPrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearSkipPrompt;
    /// <summary>
    /// Function: ClearSkipPrompt
    /// </summary>
    public unsafe virtual void ClearSkipPrompt()
    {
        if (__fn_ClearSkipPrompt?.IsValid != true) __fn_ClearSkipPrompt = this.FindFunction("ClearSkipPrompt", true);
        var funcManaged = __fn_ClearSkipPrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowSkipPrompt;
    /// <summary>
    /// Function: ShowSkipPrompt
    /// </summary>
    public unsafe virtual void ShowSkipPrompt()
    {
        if (__fn_ShowSkipPrompt?.IsValid != true) __fn_ShowSkipPrompt = this.FindFunction("ShowSkipPrompt", true);
        var funcManaged = __fn_ShowSkipPrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsShowingSkipPrompt;
    /// <summary>
    /// Function: IsShowingSkipPrompt
    /// </summary>
    public unsafe virtual bool IsShowingSkipPrompt()
    {
        if (__fn_IsShowingSkipPrompt?.IsValid != true) __fn_IsShowingSkipPrompt = this.FindFunction("IsShowingSkipPrompt", true);
        var funcManaged = __fn_IsShowingSkipPrompt;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_PostRender;
    /// <summary>
    /// Function: PostRender
    /// </summary>
    public unsafe override void PostRender()
    {
        if (__name_PostRender.Index == 0) __name_PostRender = new("PostRender");
        var funcManaged = this.FindFunction(__name_PostRender, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ArrayProperty: CinematicOverlay
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RHUDInterface> CinematicOverlay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHUDInterface>>(Ptr + 1084); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1084); }
    }

    /// <summary>
    /// StrProperty: SavedGameName
    /// </summary>
    public unsafe BmSDK.FString SavedGameName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1096); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1096); }
    }

    /// <summary>
    /// FloatProperty: SavedGameTime
    /// </summary>
    public unsafe float SavedGameTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1108); }
    }

    /// <summary>
    /// FloatProperty: ShowSkipPromptTime
    /// </summary>
    public unsafe float ShowSkipPromptTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1112); }
    }

    /// <summary>
    /// FloatProperty: ShowLoadingPromptTime
    /// </summary>
    public unsafe float ShowLoadingPromptTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1116); }
    }

    /// <summary>
    /// FloatProperty: CinematicPromptFadeTime
    /// </summary>
    public unsafe float CinematicPromptFadeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1120); }
    }

    /// <summary>
    /// FloatProperty: CinematicPromptShowTime
    /// </summary>
    public unsafe float CinematicPromptShowTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1124); }
    }

    /// <summary>
    /// Enum: ECinematicPriorities
    /// </summary>
    public enum ECinematicPriorities : byte
    {
        CP_Front = 0,
        CP_Middle = 1,
        CP_End = 2,
        CP_MAX = 3,
    }
}
