namespace BmSDK.BmGame;

public partial class RPlayerControllerBase : BmSDK.Engine.PlayerController, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RPlayerControllerBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPlayerControllerBase.
    /// </summary>
    public static RPlayerControllerBase DefaultObject => (RPlayerControllerBase)StaticClass().DefaultObject;

    internal RPlayerControllerBase() { }

    /// <summary>
    /// Constructs a new RPlayerControllerBase
    /// </summary>
    public RPlayerControllerBase(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPlayerControllerBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerControllerBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CheatDown;
    public unsafe virtual void CheatDown()
    {
        if (__name_CheatDown.Index == 0) __name_CheatDown = new("CheatDown");
        var funcManaged = this.FindFunction(__name_CheatDown, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatUp;
    public unsafe virtual void CheatUp()
    {
        if (__name_CheatUp.Index == 0) __name_CheatUp = new("CheatUp");
        var funcManaged = this.FindFunction(__name_CheatUp, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatRight;
    public unsafe virtual void CheatRight()
    {
        if (__name_CheatRight.Index == 0) __name_CheatRight = new("CheatRight");
        var funcManaged = this.FindFunction(__name_CheatRight, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatLeft;
    public unsafe virtual void CheatLeft()
    {
        if (__name_CheatLeft.Index == 0) __name_CheatLeft = new("CheatLeft");
        var funcManaged = this.FindFunction(__name_CheatLeft, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostBeginPlay;
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnDynamicPostProcess;
    public unsafe virtual void OnDynamicPostProcess(BmSDK.BmGame.RSeqAct_DynamicPostProcess inAction)
    {
        if (__fn_OnDynamicPostProcess?.IsValid != true) __fn_OnDynamicPostProcess = this.FindFunction("OnDynamicPostProcess", true);
        var funcManaged = __fn_OnDynamicPostProcess;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    public unsafe override void DrawHUD(BmSDK.Engine.HUD H)
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(H, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayerTick;
    public unsafe override void PlayerTick(float DeltaTime)
    {
        if (__name_PlayerTick.Index == 0) __name_PlayerTick = new("PlayerTick");
        var funcManaged = this.FindFunction(__name_PlayerTick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableCinematicMode;
    public unsafe virtual void DisableCinematicMode()
    {
        if (__fn_DisableCinematicMode?.IsValid != true) __fn_DisableCinematicMode = this.FindFunction("DisableCinematicMode", true);
        var funcManaged = __fn_DisableCinematicMode;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnSkippedCutscene;
    public unsafe virtual void OnSkippedCutscene()
    {
        if (__name_OnSkippedCutscene.Index == 0) __name_OnSkippedCutscene = new("OnSkippedCutscene");
        var funcManaged = this.FindFunction(__name_OnSkippedCutscene, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SkipCutscene;
    public unsafe virtual void SkipCutscene()
    {
        if (__name_SkipCutscene.Index == 0) __name_SkipCutscene = new("SkipCutscene");
        var funcManaged = this.FindFunction(__name_SkipCutscene, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnCinematicMode;
    public unsafe virtual void OnCinematicMode(BmSDK.BmGame.RSeqAct_CinematicMode Action)
    {
        if (__fn_OnCinematicMode?.IsValid != true) __fn_OnCinematicMode = this.FindFunction("OnCinematicMode", true);
        var funcManaged = __fn_OnCinematicMode;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerCauseEvent;
    public unsafe override void ServerCauseEvent(BmSDK.FName EventName)
    {
        if (__name_ServerCauseEvent.Index == 0) __name_ServerCauseEvent = new("ServerCauseEvent");
        var funcManaged = this.FindFunction(__name_ServerCauseEvent, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ToggleLookInvertControls;
    public unsafe virtual void ToggleLookInvertControls()
    {
        if (__name_ToggleLookInvertControls.Index == 0) __name_ToggleLookInvertControls = new("ToggleLookInvertControls");
        var funcManaged = this.FindFunction(__name_ToggleLookInvertControls, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DebugCamNormalSpeed;
    public unsafe virtual void DebugCamNormalSpeed()
    {
        if (__name_DebugCamNormalSpeed.Index == 0) __name_DebugCamNormalSpeed = new("DebugCamNormalSpeed");
        var funcManaged = this.FindFunction(__name_DebugCamNormalSpeed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DebugCamMoreSpeed;
    public unsafe virtual void DebugCamMoreSpeed()
    {
        if (__name_DebugCamMoreSpeed.Index == 0) __name_DebugCamMoreSpeed = new("DebugCamMoreSpeed");
        var funcManaged = this.FindFunction(__name_DebugCamMoreSpeed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DebugCamSingleFrameStep;
    public unsafe virtual void DebugCamSingleFrameStep()
    {
        if (__name_DebugCamSingleFrameStep.Index == 0) __name_DebugCamSingleFrameStep = new("DebugCamSingleFrameStep");
        var funcManaged = this.FindFunction(__name_DebugCamSingleFrameStep, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleSpeed;
    public unsafe virtual void ToggleSpeed(float Value)
    {
        if (__fn_ToggleSpeed?.IsValid != true) __fn_ToggleSpeed = this.FindFunction("ToggleSpeed", true);
        var funcManaged = __fn_ToggleSpeed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QuickLoad;
    public unsafe virtual void QuickLoad()
    {
        if (__fn_QuickLoad?.IsValid != true) __fn_QuickLoad = this.FindFunction("QuickLoad", true);
        var funcManaged = __fn_QuickLoad;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleGfx;
    public unsafe virtual void ToggleGfx()
    {
        if (__fn_ToggleGfx?.IsValid != true) __fn_ToggleGfx = this.FindFunction("ToggleGfx", true);
        var funcManaged = __fn_ToggleGfx;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_GPU;
    public unsafe virtual void GPU()
    {
        if (__fn_GPU?.IsValid != true) __fn_GPU = this.FindFunction("GPU", true);
        var funcManaged = __fn_GPU;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_ToggleMute;
    public unsafe virtual void ToggleMute()
    {
        if (__fn_ToggleMute?.IsValid != true) __fn_ToggleMute = this.FindFunction("ToggleMute", true);
        var funcManaged = __fn_ToggleMute;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_FlushPressedKeys;
    public unsafe virtual void FlushPressedKeys()
    {
        if (__fn_FlushPressedKeys?.IsValid != true) __fn_FlushPressedKeys = this.FindFunction("FlushPressedKeys", true);
        var funcManaged = __fn_FlushPressedKeys;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.FName __name_ResetPlayerMovementInput;
    public unsafe override void ResetPlayerMovementInput()
    {
        if (__name_ResetPlayerMovementInput.Index == 0) __name_ResetPlayerMovementInput = new("ResetPlayerMovementInput");
        var funcManaged = this.FindFunction(__name_ResetPlayerMovementInput, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuStepDown;
    public unsafe virtual void DebugMenuStepDown()
    {
        if (__fn_DebugMenuStepDown?.IsValid != true) __fn_DebugMenuStepDown = this.FindFunction("DebugMenuStepDown", true);
        var funcManaged = __fn_DebugMenuStepDown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuStepUp;
    public unsafe virtual void DebugMenuStepUp()
    {
        if (__fn_DebugMenuStepUp?.IsValid != true) __fn_DebugMenuStepUp = this.FindFunction("DebugMenuStepUp", true);
        var funcManaged = __fn_DebugMenuStepUp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuDownReleased;
    public unsafe virtual void DebugMenuDownReleased()
    {
        if (__fn_DebugMenuDownReleased?.IsValid != true) __fn_DebugMenuDownReleased = this.FindFunction("DebugMenuDownReleased", true);
        var funcManaged = __fn_DebugMenuDownReleased;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuDownPressed;
    public unsafe virtual void DebugMenuDownPressed()
    {
        if (__fn_DebugMenuDownPressed?.IsValid != true) __fn_DebugMenuDownPressed = this.FindFunction("DebugMenuDownPressed", true);
        var funcManaged = __fn_DebugMenuDownPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuUpReleased;
    public unsafe virtual void DebugMenuUpReleased()
    {
        if (__fn_DebugMenuUpReleased?.IsValid != true) __fn_DebugMenuUpReleased = this.FindFunction("DebugMenuUpReleased", true);
        var funcManaged = __fn_DebugMenuUpReleased;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuUpPressed;
    public unsafe virtual void DebugMenuUpPressed()
    {
        if (__fn_DebugMenuUpPressed?.IsValid != true) __fn_DebugMenuUpPressed = this.FindFunction("DebugMenuUpPressed", true);
        var funcManaged = __fn_DebugMenuUpPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuRightReleased;
    public unsafe virtual void DebugMenuRightReleased()
    {
        if (__fn_DebugMenuRightReleased?.IsValid != true) __fn_DebugMenuRightReleased = this.FindFunction("DebugMenuRightReleased", true);
        var funcManaged = __fn_DebugMenuRightReleased;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuRightPressed;
    public unsafe virtual void DebugMenuRightPressed()
    {
        if (__fn_DebugMenuRightPressed?.IsValid != true) __fn_DebugMenuRightPressed = this.FindFunction("DebugMenuRightPressed", true);
        var funcManaged = __fn_DebugMenuRightPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuLeftReleased;
    public unsafe virtual void DebugMenuLeftReleased()
    {
        if (__fn_DebugMenuLeftReleased?.IsValid != true) __fn_DebugMenuLeftReleased = this.FindFunction("DebugMenuLeftReleased", true);
        var funcManaged = __fn_DebugMenuLeftReleased;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuLeftPressed;
    public unsafe virtual void DebugMenuLeftPressed()
    {
        if (__fn_DebugMenuLeftPressed?.IsValid != true) __fn_DebugMenuLeftPressed = this.FindFunction("DebugMenuLeftPressed", true);
        var funcManaged = __fn_DebugMenuLeftPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuSelectY;
    public unsafe virtual void DebugMenuSelectY()
    {
        if (__fn_DebugMenuSelectY?.IsValid != true) __fn_DebugMenuSelectY = this.FindFunction("DebugMenuSelectY", true);
        var funcManaged = __fn_DebugMenuSelectY;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuSelectX;
    public unsafe virtual void DebugMenuSelectX()
    {
        if (__fn_DebugMenuSelectX?.IsValid != true) __fn_DebugMenuSelectX = this.FindFunction("DebugMenuSelectX", true);
        var funcManaged = __fn_DebugMenuSelectX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuSelectB;
    public unsafe virtual void DebugMenuSelectB()
    {
        if (__fn_DebugMenuSelectB?.IsValid != true) __fn_DebugMenuSelectB = this.FindFunction("DebugMenuSelectB", true);
        var funcManaged = __fn_DebugMenuSelectB;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuSelectA;
    public unsafe virtual void DebugMenuSelectA()
    {
        if (__fn_DebugMenuSelectA?.IsValid != true) __fn_DebugMenuSelectA = this.FindFunction("DebugMenuSelectA", true);
        var funcManaged = __fn_DebugMenuSelectA;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuNextPage;
    public unsafe virtual void DebugMenuNextPage()
    {
        if (__fn_DebugMenuNextPage?.IsValid != true) __fn_DebugMenuNextPage = this.FindFunction("DebugMenuNextPage", true);
        var funcManaged = __fn_DebugMenuNextPage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuPrevPage;
    public unsafe virtual void DebugMenuPrevPage()
    {
        if (__fn_DebugMenuPrevPage?.IsValid != true) __fn_DebugMenuPrevPage = this.FindFunction("DebugMenuPrevPage", true);
        var funcManaged = __fn_DebugMenuPrevPage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleDebugMenu;
    public unsafe virtual void ToggleDebugMenu()
    {
        if (__fn_ToggleDebugMenu?.IsValid != true) __fn_ToggleDebugMenu = this.FindFunction("ToggleDebugMenu", true);
        var funcManaged = __fn_ToggleDebugMenu;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuOff;
    public unsafe virtual void DebugMenuOff()
    {
        if (__fn_DebugMenuOff?.IsValid != true) __fn_DebugMenuOff = this.FindFunction("DebugMenuOff", true);
        var funcManaged = __fn_DebugMenuOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuOn;
    public unsafe virtual void DebugMenuOn()
    {
        if (__fn_DebugMenuOn?.IsValid != true) __fn_DebugMenuOn = this.FindFunction("DebugMenuOn", true);
        var funcManaged = __fn_DebugMenuOn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuQualifyOff;
    public unsafe virtual void DebugMenuQualifyOff()
    {
        if (__fn_DebugMenuQualifyOff?.IsValid != true) __fn_DebugMenuQualifyOff = this.FindFunction("DebugMenuQualifyOff", true);
        var funcManaged = __fn_DebugMenuQualifyOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugMenuQualifyOn;
    public unsafe virtual void DebugMenuQualifyOn()
    {
        if (__fn_DebugMenuQualifyOn?.IsValid != true) __fn_DebugMenuQualifyOn = this.FindFunction("DebugMenuQualifyOn", true);
        var funcManaged = __fn_DebugMenuQualifyOn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    public unsafe BmSDK.BmGame.RDynamicMenu ActiveMenu
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDynamicMenu>(Ptr + 1424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1424); }
    }

    public unsafe BmSDK.BmGame.RDynamicMenu StoredMenu
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDynamicMenu>(Ptr + 1428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1428); }
    }

    public unsafe BmSDK.BmGame.RDebugMenu DebugMenu
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDebugMenu>(Ptr + 1432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1432); }
    }

    public unsafe BmSDK.Class DebugMenuClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 1436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1436); }
    }

    public unsafe BmSDK.Engine.Pawn StoredPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 1440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1440); }
    }

    public unsafe int bSpectatorStepFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1444); }
    }

    public unsafe bool bUnpauseOnGPUProfileExit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1448); }
    }

    public unsafe bool bShowSurfaceTypes
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1448); }
    }

    public unsafe bool bCauseEventSkipCutscene
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1448); }
    }

    public unsafe bool bInBink
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1448); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1448); }
    }

    public unsafe BmSDK.BmGame.RSeqAct_CinematicMode ActiveCinematicMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_CinematicMode>(Ptr + 1452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1452); }
    }

    public unsafe BmSDK.TArray<BmSDK.FString> DebugActiveCinematicModes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 1456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1456); }
    }

    public unsafe int DebugMenuQualifierCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1468); }
    }
}
