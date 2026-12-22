#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RSeqAct_MadHatterMindControl<br/>
/// (size = 544)
/// (flags = 2105362)
/// </summary>
public partial class RSeqAct_MadHatterMindControl : BmSDK.Engine.SeqAct_Latent, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSeqAct_MadHatterMindControl", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_MadHatterMindControl.
    /// </summary>
    public static RSeqAct_MadHatterMindControl DefaultObject => (RSeqAct_MadHatterMindControl)StaticClass().DefaultObject;

    internal RSeqAct_MadHatterMindControl() { }

    /// <summary>
    /// Constructs a new RSeqAct_MadHatterMindControl
    /// </summary>
    public RSeqAct_MadHatterMindControl(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_MadHatterMindControl Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_MadHatterMindControl(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_MadHatterMindControl>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_GetObjClassVersion;
    /// <summary>
    /// Function: GetObjClassVersion
    /// </summary>
    public unsafe static int GetObjClassVersion()
    {
        if (__fn_GetObjClassVersion?.IsValid != true) __fn_GetObjClassVersion = StaticClass().DefaultObject.FindFunction("GetObjClassVersion", true);
        var funcManaged = __fn_GetObjClassVersion;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckInputs;
    /// <summary>
    /// Function: CheckInputs
    /// </summary>
    public unsafe virtual void CheckInputs()
    {
        if (__fn_CheckInputs?.IsValid != true) __fn_CheckInputs = this.FindFunction("CheckInputs", true);
        var funcManaged = __fn_CheckInputs;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Complete;
    /// <summary>
    /// Function: Complete
    /// </summary>
    public unsafe virtual void Complete()
    {
        if (__fn_Complete?.IsValid != true) __fn_Complete = this.FindFunction("Complete", true);
        var funcManaged = __fn_Complete;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MindControlFinished;
    /// <summary>
    /// Function: MindControlFinished
    /// </summary>
    public unsafe virtual void MindControlFinished()
    {
        if (__fn_MindControlFinished?.IsValid != true) __fn_MindControlFinished = this.FindFunction("MindControlFinished", true);
        var funcManaged = __fn_MindControlFinished;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartMindControl;
    /// <summary>
    /// Function: StartMindControl
    /// </summary>
    public unsafe virtual void StartMindControl()
    {
        if (__fn_StartMindControl?.IsValid != true) __fn_StartMindControl = this.FindFunction("StartMindControl", true);
        var funcManaged = __fn_StartMindControl;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrepareMindControl;
    /// <summary>
    /// Function: PrepareMindControl
    /// </summary>
    public unsafe virtual void PrepareMindControl()
    {
        if (__fn_PrepareMindControl?.IsValid != true) __fn_PrepareMindControl = this.FindFunction("PrepareMindControl", true);
        var funcManaged = __fn_PrepareMindControl;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapToBMRabbitHead;
    /// <summary>
    /// Function: SwapToBMRabbitHead
    /// </summary>
    public unsafe virtual void SwapToBMRabbitHead()
    {
        if (__fn_SwapToBMRabbitHead?.IsValid != true) __fn_SwapToBMRabbitHead = this.FindFunction("SwapToBMRabbitHead", true);
        var funcManaged = __fn_SwapToBMRabbitHead;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ThugsLookAtBM;
    /// <summary>
    /// Function: ThugsLookAtBM
    /// </summary>
    public unsafe virtual void ThugsLookAtBM()
    {
        if (__fn_ThugsLookAtBM?.IsValid != true) __fn_ThugsLookAtBM = this.FindFunction("ThugsLookAtBM", true);
        var funcManaged = __fn_ThugsLookAtBM;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartPuttingMaskOn;
    /// <summary>
    /// Function: StartPuttingMaskOn
    /// </summary>
    public unsafe virtual void StartPuttingMaskOn()
    {
        if (__fn_StartPuttingMaskOn?.IsValid != true) __fn_StartPuttingMaskOn = this.FindFunction("StartPuttingMaskOn", true);
        var funcManaged = __fn_StartPuttingMaskOn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartHatterWalkingAcrossTable;
    /// <summary>
    /// Function: StartHatterWalkingAcrossTable
    /// </summary>
    public unsafe virtual void StartHatterWalkingAcrossTable()
    {
        if (__fn_StartHatterWalkingAcrossTable?.IsValid != true) __fn_StartHatterWalkingAcrossTable = this.FindFunction("StartHatterWalkingAcrossTable", true);
        var funcManaged = __fn_StartHatterWalkingAcrossTable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBMSpecialMove;
    /// <summary>
    /// Function: StartBMSpecialMove
    /// </summary>
    public unsafe virtual void StartBMSpecialMove()
    {
        if (__fn_StartBMSpecialMove?.IsValid != true) __fn_StartBMSpecialMove = this.FindFunction("StartBMSpecialMove", true);
        var funcManaged = __fn_StartBMSpecialMove;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartTeaParty;
    /// <summary>
    /// Function: StartTeaParty
    /// </summary>
    public unsafe virtual void StartTeaParty()
    {
        if (__fn_StartTeaParty?.IsValid != true) __fn_StartTeaParty = this.FindFunction("StartTeaParty", true);
        var funcManaged = __fn_StartTeaParty;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePuttingMaskOn;
    /// <summary>
    /// Function: UpdatePuttingMaskOn
    /// </summary>
    public unsafe virtual void UpdatePuttingMaskOn(float DeltaTime)
    {
        if (__fn_UpdatePuttingMaskOn?.IsValid != true) __fn_UpdatePuttingMaskOn = this.FindFunction("UpdatePuttingMaskOn", true);
        var funcManaged = __fn_UpdatePuttingMaskOn;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateMindControlPP;
    /// <summary>
    /// Function: UpdateMindControlPP
    /// </summary>
    public unsafe virtual void UpdateMindControlPP(float DeltaTime, float topPanVal, float bottomPanVal)
    {
        if (__fn_UpdateMindControlPP?.IsValid != true) __fn_UpdateMindControlPP = this.FindFunction("UpdateMindControlPP", true);
        var funcManaged = __fn_UpdateMindControlPP;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(topPanVal, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bottomPanVal, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateMindControlCamera;
    /// <summary>
    /// Function: UpdateMindControlCamera
    /// </summary>
    public unsafe virtual void UpdateMindControlCamera()
    {
        if (__fn_UpdateMindControlCamera?.IsValid != true) __fn_UpdateMindControlCamera = this.FindFunction("UpdateMindControlCamera", true);
        var funcManaged = __fn_UpdateMindControlCamera;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ButtonPressed;
    /// <summary>
    /// Function: ButtonPressed
    /// </summary>
    public unsafe virtual void ButtonPressed()
    {
        if (__fn_ButtonPressed?.IsValid != true) __fn_ButtonPressed = this.FindFunction("ButtonPressed", true);
        var funcManaged = __fn_ButtonPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrintDebugText;
    /// <summary>
    /// Function: PrintDebugText
    /// </summary>
    public unsafe virtual void PrintDebugText()
    {
        if (__fn_PrintDebugText?.IsValid != true) __fn_PrintDebugText = this.FindFunction("PrintDebugText", true);
        var funcManaged = __fn_PrintDebugText;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCinematicCamExtraRot;
    /// <summary>
    /// Function: UpdateCinematicCamExtraRot
    /// </summary>
    public unsafe virtual void UpdateCinematicCamExtraRot(float DeltaTime)
    {
        if (__fn_UpdateCinematicCamExtraRot?.IsValid != true) __fn_UpdateCinematicCamExtraRot = this.FindFunction("UpdateCinematicCamExtraRot", true);
        var funcManaged = __fn_UpdateCinematicCamExtraRot;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerRumble;
    /// <summary>
    /// Function: TriggerRumble
    /// </summary>
    public unsafe virtual void TriggerRumble()
    {
        if (__fn_TriggerRumble?.IsValid != true) __fn_TriggerRumble = this.FindFunction("TriggerRumble", true);
        var funcManaged = __fn_TriggerRumble;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateMindControlProgress;
    /// <summary>
    /// Function: UpdateMindControlProgress
    /// </summary>
    public unsafe virtual void UpdateMindControlProgress(float DeltaTime)
    {
        if (__fn_UpdateMindControlProgress?.IsValid != true) __fn_UpdateMindControlProgress = this.FindFunction("UpdateMindControlProgress", true);
        var funcManaged = __fn_UpdateMindControlProgress;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MidStruggleChatFinished;
    /// <summary>
    /// Function: MidStruggleChatFinished
    /// </summary>
    public unsafe virtual void MidStruggleChatFinished()
    {
        if (__fn_MidStruggleChatFinished?.IsValid != true) __fn_MidStruggleChatFinished = this.FindFunction("MidStruggleChatFinished", true);
        var funcManaged = __fn_MidStruggleChatFinished;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartMidStruggleChat;
    /// <summary>
    /// Function: StartMidStruggleChat
    /// </summary>
    public unsafe virtual void StartMidStruggleChat(int Index)
    {
        if (__fn_StartMidStruggleChat?.IsValid != true) __fn_StartMidStruggleChat = this.FindFunction("StartMidStruggleChat", true);
        var funcManaged = __fn_StartMidStruggleChat;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartIdleChat;
    /// <summary>
    /// Function: StartIdleChat
    /// </summary>
    public unsafe virtual void StartIdleChat()
    {
        if (__fn_StartIdleChat?.IsValid != true) __fn_StartIdleChat = this.FindFunction("StartIdleChat", true);
        var funcManaged = __fn_StartIdleChat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Update;
    /// <summary>
    /// Function: Update
    /// </summary>
    public unsafe override bool Update(float DeltaTime)
    {
        if (__name_Update.Index == 0) __name_Update = new("Update");
        var funcManaged = this.FindFunction(__name_Update, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// BoolProperty: bDrawDebug
    /// </summary>
    public unsafe bool bDrawDebug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bPuttingMaskOn
    /// </summary>
    public unsafe bool bPuttingMaskOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bMindControlInProgress
    /// </summary>
    public unsafe bool bMindControlInProgress
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bInCompletionDelay
    /// </summary>
    public unsafe bool bInCompletionDelay
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bInControllableCinematicCam
    /// </summary>
    public unsafe bool bInControllableCinematicCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: enabledCamControl
    /// </summary>
    public unsafe bool enabledCamControl
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bInConversation
    /// </summary>
    public unsafe bool bInConversation
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: reachedScoreMin
    /// </summary>
    public unsafe bool reachedScoreMin
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bCompleted
    /// </summary>
    public unsafe bool bCompleted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bNeedPrompt
    /// </summary>
    public unsafe bool bNeedPrompt
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// BoolProperty: bPassedAThreshold
    /// </summary>
    public unsafe bool bPassedAThreshold
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 220); }
    }

    /// <summary>
    /// FloatProperty: timeBetweenDebugSpam
    /// </summary>
    public unsafe float timeBetweenDebugSpam
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    /// <summary>
    /// FloatProperty: lastDebugSpamTime
    /// </summary>
    public unsafe float lastDebugSpamTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    /// <summary>
    /// ObjectProperty: PC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController PC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }

    /// <summary>
    /// ObjectProperty: PlayerCam
    /// </summary>
    public unsafe BmSDK.BmGame.R3rdPersonCamera PlayerCam
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.R3rdPersonCamera>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }

    /// <summary>
    /// ObjectProperty: Hatter
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnVillainMadHatter Hatter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainMadHatter>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    /// <summary>
    /// FloatProperty: maskFadeDuration
    /// </summary>
    public unsafe float maskFadeDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    /// <summary>
    /// FloatProperty: maskFadeStartTime
    /// </summary>
    public unsafe float maskFadeStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }

    /// <summary>
    /// FloatProperty: ppMaskTopPanStart
    /// </summary>
    public unsafe float ppMaskTopPanStart
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }

    /// <summary>
    /// FloatProperty: ppMaskTopPanEnd
    /// </summary>
    public unsafe float ppMaskTopPanEnd
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// FloatProperty: ppMaskBottomPan
    /// </summary>
    public unsafe float ppMaskBottomPan
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// FloatProperty: ppMaskRoundness
    /// </summary>
    public unsafe float ppMaskRoundness
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 264); }
    }

    /// <summary>
    /// FloatProperty: ScoreDecayRate
    /// </summary>
    public unsafe float ScoreDecayRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }

    /// <summary>
    /// FloatProperty: scoreDecayRateDuringConversation
    /// </summary>
    public unsafe float scoreDecayRateDuringConversation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// FloatProperty: scoreIncreasePerButtonPress
    /// </summary>
    public unsafe float scoreIncreasePerButtonPress
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    /// <summary>
    /// FloatProperty: Score
    /// </summary>
    public unsafe float Score
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 280); }
    }

    /// <summary>
    /// FloatProperty: scoreMin
    /// </summary>
    public unsafe float scoreMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }

    /// <summary>
    /// FloatProperty: postChatScoreBonus
    /// </summary>
    public unsafe float postChatScoreBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 288); }
    }

    /// <summary>
    /// ObjectProperty: MoveConfig
    /// </summary>
    public unsafe BmSDK.BmScript.RSpecialMoveConfig_MadHatterMindControl MoveConfig
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RSpecialMoveConfig_MadHatterMindControl>(Ptr + 292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 292); }
    }

    /// <summary>
    /// ObjectProperty: hatterPP
    /// </summary>
    public unsafe BmSDK.BmGame.RViewPostProcess hatterPP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RViewPostProcess>(Ptr + 296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 296); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlBottomPanInitial
    /// </summary>
    public unsafe float ppMindControlBottomPanInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 300); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlBottomPanWin
    /// </summary>
    public unsafe float ppMindControlBottomPanWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 304); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlBottomPanComplete
    /// </summary>
    public unsafe float ppMindControlBottomPanComplete
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 308); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlTopPanInitial
    /// </summary>
    public unsafe float ppMindControlTopPanInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlTopPanWin
    /// </summary>
    public unsafe float ppMindControlTopPanWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlTopPanComplete
    /// </summary>
    public unsafe float ppMindControlTopPanComplete
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 320); }
    }

    /// <summary>
    /// FloatProperty: ppMindControlRoundness
    /// </summary>
    public unsafe float ppMindControlRoundness
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 324); }
    }

    /// <summary>
    /// FloatProperty: blurKernelInitial
    /// </summary>
    public unsafe float blurKernelInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 328); }
    }

    /// <summary>
    /// FloatProperty: blurKernelWin
    /// </summary>
    public unsafe float blurKernelWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 332); }
    }

    /// <summary>
    /// FloatProperty: maxNearBlurAmountInitial
    /// </summary>
    public unsafe float maxNearBlurAmountInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 336); }
    }

    /// <summary>
    /// FloatProperty: maxNearBlurAmountWin
    /// </summary>
    public unsafe float maxNearBlurAmountWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 340); }
    }

    /// <summary>
    /// FloatProperty: maxFarBlurAmountInitial
    /// </summary>
    public unsafe float maxFarBlurAmountInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 344); }
    }

    /// <summary>
    /// FloatProperty: maxFarBlurAmountWin
    /// </summary>
    public unsafe float maxFarBlurAmountWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 348); }
    }

    /// <summary>
    /// FloatProperty: blurKernelToAmountTransitionPoint
    /// </summary>
    public unsafe float blurKernelToAmountTransitionPoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 352); }
    }

    /// <summary>
    /// FloatProperty: dofInterpDuration
    /// </summary>
    public unsafe float dofInterpDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 356); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 356); }
    }

    /// <summary>
    /// FloatProperty: dofFalloffExponentInitial
    /// </summary>
    public unsafe float dofFalloffExponentInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 360); }
    }

    /// <summary>
    /// FloatProperty: dofFalloffExponentWin
    /// </summary>
    public unsafe float dofFalloffExponentWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 364); }
    }

    /// <summary>
    /// FloatProperty: dofFocusDistanceInitial
    /// </summary>
    public unsafe float dofFocusDistanceInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 368); }
    }

    /// <summary>
    /// FloatProperty: dofFocusDistanceWin
    /// </summary>
    public unsafe float dofFocusDistanceWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 372); }
    }

    /// <summary>
    /// FloatProperty: dofFocusInnerRadiusInitial
    /// </summary>
    public unsafe float dofFocusInnerRadiusInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 376); }
    }

    /// <summary>
    /// FloatProperty: dofFocusInnerRadiusWin
    /// </summary>
    public unsafe float dofFocusInnerRadiusWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 380); }
    }

    /// <summary>
    /// FloatProperty: bloomScaleInitial
    /// </summary>
    public unsafe float bloomScaleInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 384); }
    }

    /// <summary>
    /// FloatProperty: bloomScaleWin
    /// </summary>
    public unsafe float bloomScaleWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 388); }
    }

    /// <summary>
    /// FloatProperty: bloomThresholdInitial
    /// </summary>
    public unsafe float bloomThresholdInitial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 392); }
    }

    /// <summary>
    /// FloatProperty: bloomThresholdWin
    /// </summary>
    public unsafe float bloomThresholdWin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 396); }
    }

    /// <summary>
    /// ObjectProperty: BMCombatLocator
    /// </summary>
    public unsafe BmSDK.Engine.Actor BMCombatLocator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 400); }
    }

    /// <summary>
    /// ObjectProperty: CamTeaPartyLocator
    /// </summary>
    public unsafe BmSDK.Engine.Actor CamTeaPartyLocator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 404); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 404); }
    }

    /// <summary>
    /// ObjectProperty: BMTeaPartyLocator
    /// </summary>
    public unsafe BmSDK.Engine.Actor BMTeaPartyLocator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 408); }
    }

    /// <summary>
    /// ObjectProperty: MindControlCamera
    /// </summary>
    public unsafe BmSDK.BmGame.RCameraActor MindControlCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCameraActor>(Ptr + 412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 412); }
    }

    /// <summary>
    /// ObjectProperty: BMRabbitHead
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMesh BMRabbitHead
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMesh>(Ptr + 416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 416); }
    }

    /// <summary>
    /// ObjectProperty: BMRabbitHeadPhysics
    /// </summary>
    public unsafe BmSDK.Engine.PhysicsAsset BMRabbitHeadPhysics
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PhysicsAsset>(Ptr + 420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 420); }
    }

    /// <summary>
    /// FloatProperty: timeBetweenHatAndMindControl
    /// </summary>
    public unsafe float timeBetweenHatAndMindControl
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 424); }
    }

    /// <summary>
    /// FloatProperty: mindControlStartDelay
    /// </summary>
    public unsafe float mindControlStartDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// StructProperty: lookRot
    /// </summary>
    public unsafe ref BmSDK.Rotator lookRot
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 432);

    /// <summary>
    /// FloatProperty: timeSinceLook
    /// </summary>
    public unsafe float timeSinceLook
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// FloatProperty: postCompletionDelay
    /// </summary>
    public unsafe float postCompletionDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// FloatProperty: completionTimer
    /// </summary>
    public unsafe float completionTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// FloatProperty: regainFocusDuration
    /// </summary>
    public unsafe float regainFocusDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }

    /// <summary>
    /// FloatProperty: regainFocusTimer
    /// </summary>
    public unsafe float regainFocusTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }

    /// <summary>
    /// FloatProperty: camControlCountDown
    /// </summary>
    public unsafe float camControlCountDown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: scoreThresholds
    /// </summary>
    public InlineArray<float> scoreThresholds => new(4, Ptr + 468, 4, this);

    /// <summary>
    /// FloatProperty: scoreThresholds
    /// </summary>
    public unsafe float scoreThresholds_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 468); }
    }
    /// <summary>
    /// FloatProperty: scoreThresholds
    /// </summary>
    public unsafe float scoreThresholds_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 472); }
    }
    /// <summary>
    /// FloatProperty: scoreThresholds
    /// </summary>
    public unsafe float scoreThresholds_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }
    /// <summary>
    /// FloatProperty: scoreThresholds
    /// </summary>
    public unsafe float scoreThresholds_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    /// <summary>
    /// IntProperty: nextThreshold
    /// </summary>
    public unsafe int nextThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }

    /// <summary>
    /// FloatProperty: idleChatMinInterval
    /// </summary>
    public unsafe float idleChatMinInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    /// <summary>
    /// FloatProperty: idleChatMaxInterval
    /// </summary>
    public unsafe float idleChatMaxInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    /// <summary>
    /// FloatProperty: idleChatInterval
    /// </summary>
    public unsafe float idleChatInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// FloatProperty: idleChatTimer
    /// </summary>
    public unsafe float idleChatTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// IntProperty: nextConversation
    /// </summary>
    public unsafe int nextConversation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// FloatProperty: timeTillMindControlHelpPrompt
    /// </summary>
    public unsafe float timeTillMindControlHelpPrompt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// FloatProperty: helpPromptTimer
    /// </summary>
    public unsafe float helpPromptTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// ObjectProperty: rumbleWaveForm
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform rumbleWaveForm
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// FloatProperty: rumbleInterval
    /// </summary>
    public unsafe float rumbleInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// FloatProperty: nextRumbleTime
    /// </summary>
    public unsafe float nextRumbleTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// FloatProperty: minRumbleDuration
    /// </summary>
    public unsafe float minRumbleDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// FloatProperty: maxRumbleDuration
    /// </summary>
    public unsafe float maxRumbleDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// FloatProperty: minRumbleStrength
    /// </summary>
    public unsafe float minRumbleStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// FloatProperty: maxRumbleStrength
    /// </summary>
    public unsafe float maxRumbleStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }
}
