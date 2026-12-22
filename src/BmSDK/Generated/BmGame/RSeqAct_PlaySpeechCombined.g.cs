#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RSeqAct_PlaySpeechCombined<br/>
/// (size = 484)
/// (flags = 134226066)
/// </summary>
public partial class RSeqAct_PlaySpeechCombined : BmSDK.BmGame.RSeqAct_PlaySpeechBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RSeqAct_PlaySpeechCombined", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_PlaySpeechCombined.
    /// </summary>
    public static RSeqAct_PlaySpeechCombined DefaultObject => (RSeqAct_PlaySpeechCombined)StaticClass().DefaultObject;

    internal RSeqAct_PlaySpeechCombined() { }

    /// <summary>
    /// Constructs a new RSeqAct_PlaySpeechCombined
    /// </summary>
    public RSeqAct_PlaySpeechCombined(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_PlaySpeechCombined Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_PlaySpeechCombined(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PlaySpeechCombined>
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

    private static BmSDK.Function __fn_DeactivateCutsceneMix;
    /// <summary>
    /// Function: DeactivateCutsceneMix
    /// </summary>
    public unsafe virtual void DeactivateCutsceneMix()
    {
        if (__fn_DeactivateCutsceneMix?.IsValid != true) __fn_DeactivateCutsceneMix = this.FindFunction("DeactivateCutsceneMix", true);
        var funcManaged = __fn_DeactivateCutsceneMix;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateCutsceneMix;
    /// <summary>
    /// Function: ActivateCutsceneMix
    /// </summary>
    public unsafe virtual void ActivateCutsceneMix()
    {
        if (__fn_ActivateCutsceneMix?.IsValid != true) __fn_ActivateCutsceneMix = this.FindFunction("ActivateCutsceneMix", true);
        var funcManaged = __fn_ActivateCutsceneMix;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivatedRadio;
    /// <summary>
    /// Function: ActivatedRadio
    /// </summary>
    public unsafe virtual void ActivatedRadio()
    {
        if (__fn_ActivatedRadio?.IsValid != true) __fn_ActivatedRadio = this.FindFunction("ActivatedRadio", true);
        var funcManaged = __fn_ActivatedRadio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeactivatedRadio;
    /// <summary>
    /// Function: DeactivatedRadio
    /// </summary>
    public unsafe virtual void DeactivatedRadio()
    {
        if (__fn_DeactivatedRadio?.IsValid != true) __fn_DeactivatedRadio = this.FindFunction("DeactivatedRadio", true);
        var funcManaged = __fn_DeactivatedRadio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CueFinishedRadio;
    /// <summary>
    /// Function: CueFinishedRadio
    /// </summary>
    public unsafe virtual void CueFinishedRadio()
    {
        if (__fn_CueFinishedRadio?.IsValid != true) __fn_CueFinishedRadio = this.FindFunction("CueFinishedRadio", true);
        var funcManaged = __fn_CueFinishedRadio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CueAbortedRadio;
    /// <summary>
    /// Function: CueAbortedRadio
    /// </summary>
    public unsafe virtual void CueAbortedRadio()
    {
        if (__fn_CueAbortedRadio?.IsValid != true) __fn_CueAbortedRadio = this.FindFunction("CueAbortedRadio", true);
        var funcManaged = __fn_CueAbortedRadio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechRadio;
    /// <summary>
    /// Function: PlaySpeechRadio
    /// </summary>
    public unsafe virtual void PlaySpeechRadio(BmSDK.BmGame.RPawn Speaker, BmSDK.Engine.RDialogueLine DialogueLine, bool ChangeCamera, bool LastLine, BmSDK.FName AnimationToPlay = default)
    {
        if (__fn_PlaySpeechRadio?.IsValid != true) __fn_PlaySpeechRadio = this.FindFunction("PlaySpeechRadio", true);
        var funcManaged = __fn_PlaySpeechRadio;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangeCamera, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LastLine, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimationToPlay, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForNewLineRadio;
    /// <summary>
    /// Function: CheckForNewLineRadio
    /// </summary>
    public unsafe virtual void CheckForNewLineRadio()
    {
        if (__fn_CheckForNewLineRadio?.IsValid != true) __fn_CheckForNewLineRadio = this.FindFunction("CheckForNewLineRadio", true);
        var funcManaged = __fn_CheckForNewLineRadio;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateRadio;
    /// <summary>
    /// Function: UpdateRadio
    /// </summary>
    public unsafe virtual void UpdateRadio(float DeltaTime)
    {
        if (__fn_UpdateRadio?.IsValid != true) __fn_UpdateRadio = this.FindFunction("UpdateRadio", true);
        var funcManaged = __fn_UpdateRadio;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryToBeginRadio;
    /// <summary>
    /// Function: TryToBeginRadio
    /// </summary>
    public unsafe virtual void TryToBeginRadio()
    {
        if (__fn_TryToBeginRadio?.IsValid != true) __fn_TryToBeginRadio = this.FindFunction("TryToBeginRadio", true);
        var funcManaged = __fn_TryToBeginRadio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetIsFalling;
    /// <summary>
    /// Function: SetIsFalling
    /// </summary>
    public unsafe virtual void SetIsFalling()
    {
        if (__fn_SetIsFalling?.IsValid != true) __fn_SetIsFalling = this.FindFunction("SetIsFalling", true);
        var funcManaged = __fn_SetIsFalling;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CueFinishedCutscene;
    /// <summary>
    /// Function: CueFinishedCutscene
    /// </summary>
    public unsafe virtual bool CueFinishedCutscene()
    {
        if (__fn_CueFinishedCutscene?.IsValid != true) __fn_CueFinishedCutscene = this.FindFunction("CueFinishedCutscene", true);
        var funcManaged = __fn_CueFinishedCutscene;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CueAbortedCutscene;
    /// <summary>
    /// Function: CueAbortedCutscene
    /// </summary>
    public unsafe virtual void CueAbortedCutscene()
    {
        if (__fn_CueAbortedCutscene?.IsValid != true) __fn_CueAbortedCutscene = this.FindFunction("CueAbortedCutscene", true);
        var funcManaged = __fn_CueAbortedCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExitSpeechCutscene;
    /// <summary>
    /// Function: ExitSpeechCutscene
    /// </summary>
    public unsafe virtual void ExitSpeechCutscene()
    {
        if (__fn_ExitSpeechCutscene?.IsValid != true) __fn_ExitSpeechCutscene = this.FindFunction("ExitSpeechCutscene", true);
        var funcManaged = __fn_ExitSpeechCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsBatmanToStart;
    /// <summary>
    /// Function: IsBatmanToStart
    /// </summary>
    public unsafe virtual bool IsBatmanToStart()
    {
        if (__fn_IsBatmanToStart?.IsValid != true) __fn_IsBatmanToStart = this.FindFunction("IsBatmanToStart", true);
        var funcManaged = __fn_IsBatmanToStart;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DeactivatedCutscene;
    /// <summary>
    /// Function: DeactivatedCutscene
    /// </summary>
    public unsafe virtual void DeactivatedCutscene()
    {
        if (__fn_DeactivatedCutscene?.IsValid != true) __fn_DeactivatedCutscene = this.FindFunction("DeactivatedCutscene", true);
        var funcManaged = __fn_DeactivatedCutscene;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCutscene;
    /// <summary>
    /// Function: UpdateCutscene
    /// </summary>
    public unsafe virtual void UpdateCutscene(float DeltaTime)
    {
        if (__fn_UpdateCutscene?.IsValid != true) __fn_UpdateCutscene = this.FindFunction("UpdateCutscene", true);
        var funcManaged = __fn_UpdateCutscene;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryToBeginCutscene;
    /// <summary>
    /// Function: TryToBeginCutscene
    /// </summary>
    public unsafe virtual void TryToBeginCutscene()
    {
        if (__fn_TryToBeginCutscene?.IsValid != true) __fn_TryToBeginCutscene = this.FindFunction("TryToBeginCutscene", true);
        var funcManaged = __fn_TryToBeginCutscene;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivatedCutscene;
    /// <summary>
    /// Function: ActivatedCutscene
    /// </summary>
    public unsafe virtual void ActivatedCutscene()
    {
        if (__fn_ActivatedCutscene?.IsValid != true) __fn_ActivatedCutscene = this.FindFunction("ActivatedCutscene", true);
        var funcManaged = __fn_ActivatedCutscene;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSingleSpeaker;
    /// <summary>
    /// Function: GetSingleSpeaker
    /// </summary>
    public unsafe virtual void GetSingleSpeaker()
    {
        if (__fn_GetSingleSpeaker?.IsValid != true) __fn_GetSingleSpeaker = this.FindFunction("GetSingleSpeaker", true);
        var funcManaged = __fn_GetSingleSpeaker;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechLineCutscene;
    /// <summary>
    /// Function: PlaySpeechLineCutscene
    /// </summary>
    public unsafe virtual void PlaySpeechLineCutscene()
    {
        if (__fn_PlaySpeechLineCutscene?.IsValid != true) __fn_PlaySpeechLineCutscene = this.FindFunction("PlaySpeechLineCutscene", true);
        var funcManaged = __fn_PlaySpeechLineCutscene;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechCutscene;
    /// <summary>
    /// Function: PlaySpeechCutscene
    /// </summary>
    public unsafe virtual void PlaySpeechCutscene(BmSDK.BmGame.RPawn Speaker, BmSDK.Engine.RDialogueLine DialogueLine, bool ChangeCamera, bool LastLine, BmSDK.FName AnimationToPlay = default)
    {
        if (__fn_PlaySpeechCutscene?.IsValid != true) __fn_PlaySpeechCutscene = this.FindFunction("PlaySpeechCutscene", true);
        var funcManaged = __fn_PlaySpeechCutscene;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangeCamera, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LastLine, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimationToPlay, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCamera;
    /// <summary>
    /// Function: UpdateCamera
    /// </summary>
    public unsafe virtual void UpdateCamera(BmSDK.BmGame.RPawn Speaker, bool ChangeCamera, bool newTalker, BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_UpdateCamera?.IsValid != true) __fn_UpdateCamera = this.FindFunction("UpdateCamera", true);
        var funcManaged = __fn_UpdateCamera;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangeCamera, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newTalker, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CameraTagOnLine;
    /// <summary>
    /// Function: CameraTagOnLine
    /// </summary>
    public unsafe virtual bool CameraTagOnLine(BmSDK.BmGame.RPawn Speaker, BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_CameraTagOnLine?.IsValid != true) __fn_CameraTagOnLine = this.FindFunction("CameraTagOnLine", true);
        var funcManaged = __fn_CameraTagOnLine;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_MakePawnsFaceTalkerCutscene;
    /// <summary>
    /// Function: MakePawnsFaceTalkerCutscene
    /// </summary>
    public unsafe virtual void MakePawnsFaceTalkerCutscene(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_MakePawnsFaceTalkerCutscene?.IsValid != true) __fn_MakePawnsFaceTalkerCutscene = this.FindFunction("MakePawnsFaceTalkerCutscene", true);
        var funcManaged = __fn_MakePawnsFaceTalkerCutscene;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TaggedLookAt;
    /// <summary>
    /// Function: TaggedLookAt
    /// </summary>
    public unsafe virtual void TaggedLookAt(BmSDK.BmGame.RPawnCharacter Looker, BmSDK.BmGame.RPawnCharacter LookerAt)
    {
        if (__fn_TaggedLookAt?.IsValid != true) __fn_TaggedLookAt = this.FindFunction("TaggedLookAt", true);
        var funcManaged = __fn_TaggedLookAt;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Looker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LookerAt, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AnimationTriggerCallbackCutscene;
    /// <summary>
    /// Function: AnimationTriggerCallbackCutscene
    /// </summary>
    public unsafe virtual void AnimationTriggerCallbackCutscene(BmSDK.FName TagName, BmSDK.TArray<BmSDK.FString> Params, BmSDK.Engine.AnimSet TagAnimSet, float Time)
    {
        if (__fn_AnimationTriggerCallbackCutscene?.IsValid != true) __fn_AnimationTriggerCallbackCutscene = this.FindFunction("AnimationTriggerCallbackCutscene", true);
        var funcManaged = __fn_AnimationTriggerCallbackCutscene;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TagName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Params, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TagAnimSet, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Time, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForNewLineCutscene;
    /// <summary>
    /// Function: CheckForNewLineCutscene
    /// </summary>
    public unsafe virtual void CheckForNewLineCutscene()
    {
        if (__fn_CheckForNewLineCutscene?.IsValid != true) __fn_CheckForNewLineCutscene = this.FindFunction("CheckForNewLineCutscene", true);
        var funcManaged = __fn_CheckForNewLineCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSpeakingTo;
    /// <summary>
    /// Function: GetSpeakingTo
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPawnCharacter GetSpeakingTo(int Index)
    {
        if (__fn_GetSpeakingTo?.IsValid != true) __fn_GetSpeakingTo = this.FindFunction("GetSpeakingTo", true);
        var funcManaged = __fn_GetSpeakingTo;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCharacter>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetSpeakerFromString;
    /// <summary>
    /// Function: GetSpeakerFromString
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPawnCharacter GetSpeakerFromString(BmSDK.FString ScriptName)
    {
        if (__fn_GetSpeakerFromString?.IsValid != true) __fn_GetSpeakerFromString = this.FindFunction("GetSpeakerFromString", true);
        var funcManaged = __fn_GetSpeakerFromString;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScriptName, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCharacter>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetSpeakerFromName;
    /// <summary>
    /// Function: GetSpeakerFromName
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPawnCharacter GetSpeakerFromName(BmSDK.FName ScriptName)
    {
        if (__fn_GetSpeakerFromName?.IsValid != true) __fn_GetSpeakerFromName = this.FindFunction("GetSpeakerFromName", true);
        var funcManaged = __fn_GetSpeakerFromName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScriptName, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCharacter>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_LookAtTagOnLine;
    /// <summary>
    /// Function: LookAtTagOnLine
    /// </summary>
    public unsafe virtual bool LookAtTagOnLine(BmSDK.BmGame.RPawnCharacter Looker, BmSDK.FName CharName, BmSDK.Engine.RDialogueLine SpeechToPlay)
    {
        if (__fn_LookAtTagOnLine?.IsValid != true) __fn_LookAtTagOnLine = this.FindFunction("LookAtTagOnLine", true);
        var funcManaged = __fn_LookAtTagOnLine;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Looker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechToPlay, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_UpdateNormalConversation;
    /// <summary>
    /// Function: UpdateNormalConversation
    /// </summary>
    public unsafe virtual void UpdateNormalConversation(float DeltaTime)
    {
        if (__fn_UpdateNormalConversation?.IsValid != true) __fn_UpdateNormalConversation = this.FindFunction("UpdateNormalConversation", true);
        var funcManaged = __fn_UpdateNormalConversation;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExitSpeechNormalConversation;
    /// <summary>
    /// Function: ExitSpeechNormalConversation
    /// </summary>
    public unsafe virtual void ExitSpeechNormalConversation()
    {
        if (__fn_ExitSpeechNormalConversation?.IsValid != true) __fn_ExitSpeechNormalConversation = this.FindFunction("ExitSpeechNormalConversation", true);
        var funcManaged = __fn_ExitSpeechNormalConversation;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CueFinishedNormalConversation;
    /// <summary>
    /// Function: CueFinishedNormalConversation
    /// </summary>
    public unsafe virtual bool CueFinishedNormalConversation()
    {
        if (__fn_CueFinishedNormalConversation?.IsValid != true) __fn_CueFinishedNormalConversation = this.FindFunction("CueFinishedNormalConversation", true);
        var funcManaged = __fn_CueFinishedNormalConversation;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CueAbortedNormalConversation;
    /// <summary>
    /// Function: CueAbortedNormalConversation
    /// </summary>
    public unsafe virtual bool CueAbortedNormalConversation()
    {
        if (__fn_CueAbortedNormalConversation?.IsValid != true) __fn_CueAbortedNormalConversation = this.FindFunction("CueAbortedNormalConversation", true);
        var funcManaged = __fn_CueAbortedNormalConversation;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ActivatedNormalConversation;
    /// <summary>
    /// Function: ActivatedNormalConversation
    /// </summary>
    public unsafe virtual void ActivatedNormalConversation()
    {
        if (__fn_ActivatedNormalConversation?.IsValid != true) __fn_ActivatedNormalConversation = this.FindFunction("ActivatedNormalConversation", true);
        var funcManaged = __fn_ActivatedNormalConversation;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechLineNormalConversation;
    /// <summary>
    /// Function: PlaySpeechLineNormalConversation
    /// </summary>
    public unsafe virtual void PlaySpeechLineNormalConversation()
    {
        if (__fn_PlaySpeechLineNormalConversation?.IsValid != true) __fn_PlaySpeechLineNormalConversation = this.FindFunction("PlaySpeechLineNormalConversation", true);
        var funcManaged = __fn_PlaySpeechLineNormalConversation;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopNormalConversationLookAts;
    /// <summary>
    /// Function: StopNormalConversationLookAts
    /// </summary>
    public unsafe virtual void StopNormalConversationLookAts()
    {
        if (__fn_StopNormalConversationLookAts?.IsValid != true) __fn_StopNormalConversationLookAts = this.FindFunction("StopNormalConversationLookAts", true);
        var funcManaged = __fn_StopNormalConversationLookAts;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakePawnsFaceTalkerNormalConversation;
    /// <summary>
    /// Function: MakePawnsFaceTalkerNormalConversation
    /// </summary>
    public unsafe virtual void MakePawnsFaceTalkerNormalConversation(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_MakePawnsFaceTalkerNormalConversation?.IsValid != true) __fn_MakePawnsFaceTalkerNormalConversation = this.FindFunction("MakePawnsFaceTalkerNormalConversation", true);
        var funcManaged = __fn_MakePawnsFaceTalkerNormalConversation;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInConversation;
    /// <summary>
    /// Function: SetInConversation
    /// </summary>
    public unsafe virtual void SetInConversation(bool InConversation, BmSDK.TArray<BmSDK.BmGame.RPawn> Pawns)
    {
        if (__fn_SetInConversation?.IsValid != true) __fn_SetInConversation = this.FindFunction("SetInConversation", true);
        var funcManaged = __fn_SetInConversation;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InConversation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pawns, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSpeakerList;
    /// <summary>
    /// Function: GetSpeakerList
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FBM2CharList GetSpeakerList(BmSDK.FName ScriptName)
    {
        if (__fn_GetSpeakerList?.IsValid != true) __fn_GetSpeakerList = this.FindFunction("GetSpeakerList", true);
        var funcManaged = __fn_GetSpeakerList;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScriptName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FBM2CharList>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_AnimationTriggerCallbackNormalConversation;
    /// <summary>
    /// Function: AnimationTriggerCallbackNormalConversation
    /// </summary>
    public unsafe virtual void AnimationTriggerCallbackNormalConversation(BmSDK.FName TagName, BmSDK.TArray<BmSDK.FString> Params, BmSDK.Engine.AnimSet TagAnimSet, float Time)
    {
        if (__fn_AnimationTriggerCallbackNormalConversation?.IsValid != true) __fn_AnimationTriggerCallbackNormalConversation = this.FindFunction("AnimationTriggerCallbackNormalConversation", true);
        var funcManaged = __fn_AnimationTriggerCallbackNormalConversation;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TagName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Params, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TagAnimSet, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Time, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForNewLineNormalConversation;
    /// <summary>
    /// Function: CheckForNewLineNormalConversation
    /// </summary>
    public unsafe virtual void CheckForNewLineNormalConversation()
    {
        if (__fn_CheckForNewLineNormalConversation?.IsValid != true) __fn_CheckForNewLineNormalConversation = this.FindFunction("CheckForNewLineNormalConversation", true);
        var funcManaged = __fn_CheckForNewLineNormalConversation;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSpeakerNormalSingleLine;
    /// <summary>
    /// Function: GetSpeakerNormalSingleLine
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPawnCharacter GetSpeakerNormalSingleLine(BmSDK.FName SpeakersName)
    {
        if (__fn_GetSpeakerNormalSingleLine?.IsValid != true) __fn_GetSpeakerNormalSingleLine = this.FindFunction("GetSpeakerNormalSingleLine", true);
        var funcManaged = __fn_GetSpeakerNormalSingleLine;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeakersName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCharacter>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CueAbortedNormalSingleLine;
    /// <summary>
    /// Function: CueAbortedNormalSingleLine
    /// </summary>
    public unsafe virtual void CueAbortedNormalSingleLine()
    {
        if (__fn_CueAbortedNormalSingleLine?.IsValid != true) __fn_CueAbortedNormalSingleLine = this.FindFunction("CueAbortedNormalSingleLine", true);
        var funcManaged = __fn_CueAbortedNormalSingleLine;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeactivatedNormalSingleLine;
    /// <summary>
    /// Function: DeactivatedNormalSingleLine
    /// </summary>
    public unsafe virtual void DeactivatedNormalSingleLine()
    {
        if (__fn_DeactivatedNormalSingleLine?.IsValid != true) __fn_DeactivatedNormalSingleLine = this.FindFunction("DeactivatedNormalSingleLine", true);
        var funcManaged = __fn_DeactivatedNormalSingleLine;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivatedNormalSingleLine;
    /// <summary>
    /// Function: ActivatedNormalSingleLine
    /// </summary>
    public unsafe virtual void ActivatedNormalSingleLine()
    {
        if (__fn_ActivatedNormalSingleLine?.IsValid != true) __fn_ActivatedNormalSingleLine = this.FindFunction("ActivatedNormalSingleLine", true);
        var funcManaged = __fn_ActivatedNormalSingleLine;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateNormalSingleLine;
    /// <summary>
    /// Function: UpdateNormalSingleLine
    /// </summary>
    public unsafe virtual void UpdateNormalSingleLine(float DeltaTime)
    {
        if (__fn_UpdateNormalSingleLine?.IsValid != true) __fn_UpdateNormalSingleLine = this.FindFunction("UpdateNormalSingleLine", true);
        var funcManaged = __fn_UpdateNormalSingleLine;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVariableLinkType;
    /// <summary>
    /// Function: SetVariableLinkType
    /// </summary>
    public unsafe virtual void SetVariableLinkType(int I)
    {
        if (__fn_SetVariableLinkType?.IsValid != true) __fn_SetVariableLinkType = this.FindFunction("SetVariableLinkType", true);
        var funcManaged = __fn_SetVariableLinkType;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(I, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeech;
    /// <summary>
    /// Function: PlaySpeech
    /// </summary>
    public unsafe virtual void PlaySpeech(BmSDK.BmGame.RPawn Speaker, BmSDK.Engine.RDialogueLine DialogueLine, bool ChangeCamera, bool LastLine, BmSDK.FName AnimationToPlay = default)
    {
        if (__fn_PlaySpeech?.IsValid != true) __fn_PlaySpeech = this.FindFunction("PlaySpeech", true);
        var funcManaged = __fn_PlaySpeech;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangeCamera, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LastLine, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimationToPlay, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ExitSpeech;
    /// <summary>
    /// Function: ExitSpeech
    /// </summary>
    public unsafe override void ExitSpeech()
    {
        if (__name_ExitSpeech.Index == 0) __name_ExitSpeech = new("ExitSpeech");
        var funcManaged = this.FindFunction(__name_ExitSpeech, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakePawnsFaceTalker;
    /// <summary>
    /// Function: MakePawnsFaceTalker
    /// </summary>
    public unsafe virtual void MakePawnsFaceTalker(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_MakePawnsFaceTalker?.IsValid != true) __fn_MakePawnsFaceTalker = this.FindFunction("MakePawnsFaceTalker", true);
        var funcManaged = __fn_MakePawnsFaceTalker;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechLine;
    /// <summary>
    /// Function: PlaySpeechLine
    /// </summary>
    public unsafe virtual void PlaySpeechLine()
    {
        if (__fn_PlaySpeechLine?.IsValid != true) __fn_PlaySpeechLine = this.FindFunction("PlaySpeechLine", true);
        var funcManaged = __fn_PlaySpeechLine;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AnimationTriggerCallback;
    /// <summary>
    /// Function: AnimationTriggerCallback
    /// </summary>
    public unsafe override void AnimationTriggerCallback(BmSDK.FName TagName, BmSDK.TArray<BmSDK.FString> Params, BmSDK.Engine.AnimSet TagAnimSet, float Time)
    {
        if (__name_AnimationTriggerCallback.Index == 0) __name_AnimationTriggerCallback = new("AnimationTriggerCallback");
        var funcManaged = this.FindFunction(__name_AnimationTriggerCallback, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TagName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Params, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TagAnimSet, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Time, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForNewLine;
    /// <summary>
    /// Function: CheckForNewLine
    /// </summary>
    public unsafe virtual void CheckForNewLine()
    {
        if (__fn_CheckForNewLine?.IsValid != true) __fn_CheckForNewLine = this.FindFunction("CheckForNewLine", true);
        var funcManaged = __fn_CheckForNewLine;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryToBegin;
    /// <summary>
    /// Function: TryToBegin
    /// </summary>
    public unsafe virtual void TryToBegin()
    {
        if (__fn_TryToBegin?.IsValid != true) __fn_TryToBegin = this.FindFunction("TryToBegin", true);
        var funcManaged = __fn_TryToBegin;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSpeaker;
    /// <summary>
    /// Function: GetSpeaker
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPawnCharacter GetSpeaker(BmSDK.FName SpeakersName)
    {
        if (__fn_GetSpeaker?.IsValid != true) __fn_GetSpeaker = this.FindFunction("GetSpeaker", true);
        var funcManaged = __fn_GetSpeaker;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeakersName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCharacter>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_CueFinished;
    /// <summary>
    /// Function: CueFinished
    /// </summary>
    public unsafe override void CueFinished()
    {
        if (__name_CueFinished.Index == 0) __name_CueFinished = new("CueFinished");
        var funcManaged = this.FindFunction(__name_CueFinished, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CueAborted;
    /// <summary>
    /// Function: CueAborted
    /// </summary>
    public unsafe override void CueAborted()
    {
        if (__name_CueAborted.Index == 0) __name_CueAborted = new("CueAborted");
        var funcManaged = this.FindFunction(__name_CueAborted, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Deactivated;
    /// <summary>
    /// Function: Deactivated
    /// </summary>
    public unsafe override void Deactivated()
    {
        if (__name_Deactivated.Index == 0) __name_Deactivated = new("Deactivated");
        var funcManaged = this.FindFunction(__name_Deactivated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Activated;
    /// <summary>
    /// Function: Activated
    /// </summary>
    public unsafe override void Activated()
    {
        if (__name_Activated.Index == 0) __name_Activated = new("Activated");
        var funcManaged = this.FindFunction(__name_Activated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivatedFromDialogueManager;
    /// <summary>
    /// Function: ActivatedFromDialogueManager
    /// </summary>
    public unsafe override void ActivatedFromDialogueManager()
    {
        if (__name_ActivatedFromDialogueManager.Index == 0) __name_ActivatedFromDialogueManager = new("ActivatedFromDialogueManager");
        var funcManaged = this.FindFunction(__name_ActivatedFromDialogueManager, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SuspendStasis;
    /// <summary>
    /// Function: SuspendStasis
    /// </summary>
    public unsafe virtual void SuspendStasis(bool bSuspendStasis)
    {
        if (__fn_SuspendStasis?.IsValid != true) __fn_SuspendStasis = this.FindFunction("SuspendStasis", true);
        var funcManaged = __fn_SuspendStasis;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSuspendStasis, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPlayerInDialogue;
    /// <summary>
    /// Function: SetPlayerInDialogue
    /// </summary>
    public unsafe virtual void SetPlayerInDialogue()
    {
        if (__fn_SetPlayerInDialogue?.IsValid != true) __fn_SetPlayerInDialogue = this.FindFunction("SetPlayerInDialogue", true);
        var funcManaged = __fn_SetPlayerInDialogue;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPlayerOutOfDialogue;
    /// <summary>
    /// Function: SetPlayerOutOfDialogue
    /// </summary>
    public unsafe virtual void SetPlayerOutOfDialogue()
    {
        if (__fn_SetPlayerOutOfDialogue?.IsValid != true) __fn_SetPlayerOutOfDialogue = this.FindFunction("SetPlayerOutOfDialogue", true);
        var funcManaged = __fn_SetPlayerOutOfDialogue;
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
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsDialogueSkippable;
    /// <summary>
    /// Function: IsDialogueSkippable
    /// </summary>
    public unsafe virtual bool IsDialogueSkippable()
    {
        if (__fn_IsDialogueSkippable?.IsValid != true) __fn_IsDialogueSkippable = this.FindFunction("IsDialogueSkippable", true);
        var funcManaged = __fn_IsDialogueSkippable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NoSkipTagOnLine;
    /// <summary>
    /// Function: NoSkipTagOnLine
    /// </summary>
    public unsafe virtual bool NoSkipTagOnLine()
    {
        if (__fn_NoSkipTagOnLine?.IsValid != true) __fn_NoSkipTagOnLine = this.FindFunction("NoSkipTagOnLine", true);
        var funcManaged = __fn_NoSkipTagOnLine;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsRadioOrThought;
    /// <summary>
    /// Function: IsRadioOrThought
    /// </summary>
    public unsafe virtual bool IsRadioOrThought()
    {
        if (__fn_IsRadioOrThought?.IsValid != true) __fn_IsRadioOrThought = this.FindFunction("IsRadioOrThought", true);
        var funcManaged = __fn_IsRadioOrThought;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PlayEarcon;
    /// <summary>
    /// Function: PlayEarcon
    /// </summary>
    public unsafe virtual void PlayEarcon()
    {
        if (__fn_PlayEarcon?.IsValid != true) __fn_PlayEarcon = this.FindFunction("PlayEarcon", true);
        var funcManaged = __fn_PlayEarcon;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsThisGoingToPlay;
    /// <summary>
    /// Function: IsThisGoingToPlay
    /// </summary>
    public unsafe virtual bool IsThisGoingToPlay()
    {
        if (__fn_IsThisGoingToPlay?.IsValid != true) __fn_IsThisGoingToPlay = this.FindFunction("IsThisGoingToPlay", true);
        var funcManaged = __fn_IsThisGoingToPlay;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UnregisterSpeechWithDialogueManager;
    /// <summary>
    /// Function: UnregisterSpeechWithDialogueManager
    /// </summary>
    public unsafe virtual void UnregisterSpeechWithDialogueManager(bool bDestroy)
    {
        if (__fn_UnregisterSpeechWithDialogueManager?.IsValid != true) __fn_UnregisterSpeechWithDialogueManager = this.FindFunction("UnregisterSpeechWithDialogueManager", true);
        var funcManaged = __fn_UnregisterSpeechWithDialogueManager;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDestroy, paramsPtr + 0);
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

    private static BmSDK.Function __fn_CPPActivatedFromDialogue;
    /// <summary>
    /// Function: CPPActivatedFromDialogue
    /// </summary>
    public unsafe virtual void CPPActivatedFromDialogue()
    {
        if (__fn_CPPActivatedFromDialogue?.IsValid != true) __fn_CPPActivatedFromDialogue = this.FindFunction("CPPActivatedFromDialogue", true);
        var funcManaged = __fn_CPPActivatedFromDialogue;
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

    private static BmSDK.Function __fn_MarkDirty;
    /// <summary>
    /// Function: MarkDirty
    /// </summary>
    public unsafe virtual void MarkDirty()
    {
        if (__fn_MarkDirty?.IsValid != true) __fn_MarkDirty = this.FindFunction("MarkDirty", true);
        var funcManaged = __fn_MarkDirty;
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

    private static BmSDK.Function __fn_ReBuildScriptNames;
    /// <summary>
    /// Function: ReBuildScriptNames
    /// </summary>
    public unsafe virtual void ReBuildScriptNames()
    {
        if (__fn_ReBuildScriptNames?.IsValid != true) __fn_ReBuildScriptNames = this.FindFunction("ReBuildScriptNames", true);
        var funcManaged = __fn_ReBuildScriptNames;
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

    /// <summary>
    /// Struct: FThoughtParams
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FThoughtParams
    {
        /// <summary>
        /// ByteProperty: MinimumHelpLevel
        /// </summary>
        public unsafe BmSDK.BmGame.RPersistentOptions.HelpTextLevel MinimumHelpLevel
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentOptions.HelpTextLevel>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// BoolProperty: HelpTextExit
        /// </summary>
        public unsafe bool HelpTextExit
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 4); }; }
        }

        /// <summary>
        /// IntProperty: Padding
        /// </summary>
        public unsafe int Padding
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }
    }

    /// <summary>
    /// Struct: FRadioParams
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 20)]
    public partial record struct FRadioParams
    {
        /// <summary>
        /// BoolProperty: bLastLineIsIncedental
        /// </summary>
        public unsafe bool bLastLineIsIncedental
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// BoolProperty: bBatmanFreeToMoveAbout
        /// </summary>
        public unsafe bool bBatmanFreeToMoveAbout
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// StrProperty: BroadcastRadioName
        /// </summary>
        public unsafe BmSDK.FString BroadcastRadioName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        /// <summary>
        /// BoolProperty: bAllowPersistentLevelChange
        /// </summary>
        public unsafe bool bAllowPersistentLevelChange
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 16); }; }
        }
    }

    /// <summary>
    /// Struct: FCutsceneParams
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 48)]
    public partial record struct FCutsceneParams
    {
        /// <summary>
        /// ObjectProperty: BatsFirstPosition
        /// </summary>
        public unsafe BmSDK.Engine.Actor BatsFirstPosition
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// BoolProperty: bBatsPosIsAbsolute
        /// </summary>
        public unsafe bool bBatsPosIsAbsolute
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 4); }; }
        }

        /// <summary>
        /// ArrayProperty: NPCFirstPosition
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Engine.Actor> NPCFirstPosition
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        /// <summary>
        /// ObjectProperty: BatsFirstCamera
        /// </summary>
        public unsafe BmSDK.BmGame.RCinematicCameraActor BatsFirstCamera
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCinematicCameraActor>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        /// <summary>
        /// FloatProperty: BatsDistance
        /// </summary>
        public unsafe float BatsDistance
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        /// <summary>
        /// BoolProperty: bCopyCamerasFromClipboard
        /// </summary>
        public unsafe bool bCopyCamerasFromClipboard
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 28); }; }
        }

        /// <summary>
        /// FloatProperty: HoldCameraTime
        /// </summary>
        public unsafe float HoldCameraTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        /// <summary>
        /// BoolProperty: bForceBlendBackFinalCam
        /// </summary>
        public unsafe bool bForceBlendBackFinalCam
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 36); }; }
        }

        /// <summary>
        /// BoolProperty: bLeavePlayerLockedOnExit
        /// </summary>
        public unsafe bool bLeavePlayerLockedOnExit
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 36); }; }
        }

        /// <summary>
        /// ObjectProperty: NPCAnimSet
        /// </summary>
        public unsafe BmSDK.Engine.AnimSet NPCAnimSet
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        /// <summary>
        /// ObjectProperty: BMAnimset
        /// </summary>
        public unsafe BmSDK.Engine.AnimSet BMAnimset
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }
    }

    /// <summary>
    /// Struct: FBM2CharList
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 48)]
    public partial record struct FBM2CharList
    {
        /// <summary>
        /// ArrayProperty: PawnCharacter
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Engine.Actor> PawnCharacter
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// ArrayProperty: CharacterActive
        /// </summary>
        public unsafe BmSDK.TArray<bool> CharacterActive
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// ArrayProperty: DistanceToPlayer
        /// </summary>
        public unsafe BmSDK.TArray<float> DistanceToPlayer
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        /// <summary>
        /// ArrayProperty: Closest
        /// </summary>
        public unsafe BmSDK.TArray<bool> Closest
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }
    }

    /// <summary>
    /// Struct: FNormalConversationParams
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FNormalConversationParams
    {
        /// <summary>
        /// BoolProperty: bUseAiming
        /// </summary>
        public unsafe bool bUseAiming
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }
    }

    /// <summary>
    /// Struct: FNormalParams
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FNormalParams
    {
        /// <summary>
        /// BoolProperty: bInterruptCurrentSpeech
        /// </summary>
        public unsafe bool bInterruptCurrentSpeech
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// BoolProperty: bBatmanShouldFace
        /// </summary>
        public unsafe bool bBatmanShouldFace
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }
    }

    /// <summary>
    /// Struct: FOverrideLineData
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 8)]
    public partial record struct FOverrideLineData
    {
        /// <summary>
        /// IntProperty: LineToInterrupt
        /// </summary>
        public unsafe int LineToInterrupt
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// ObjectProperty: Line
        /// </summary>
        public unsafe BmSDK.Engine.RDialogueLine Line
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RDialogueLine>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }
    }

    /// <summary>
    /// ObjectProperty: SingleDialogueLine
    /// </summary>
    public unsafe BmSDK.Engine.RDialogueLine SingleDialogueLine
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RDialogueLine>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    /// <summary>
    /// ObjectProperty: Conversation
    /// </summary>
    public unsafe BmSDK.BmGame.RScriptConversation Conversation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RScriptConversation>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    /// <summary>
    /// ArrayProperty: ScriptName_Clients
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> ScriptName_Clients
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }

    /// <summary>
    /// IntProperty: CurrentSpeechIndex
    /// </summary>
    public unsafe int CurrentSpeechIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bLineWaiting
    /// </summary>
    public unsafe bool bLineWaiting
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bCutRequested
    /// </summary>
    public unsafe bool bCutRequested
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bHasSilentNPCLink
    /// </summary>
    public unsafe bool bHasSilentNPCLink
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bInvolvesBatman
    /// </summary>
    public unsafe bool bInvolvesBatman
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: FindClosestInArray
    /// </summary>
    public unsafe bool FindClosestInArray
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: DialogueTriggersOnce
    /// </summary>
    public unsafe bool DialogueTriggersOnce
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: DoNotPlayRadioStartBlip
    /// </summary>
    public unsafe bool DoNotPlayRadioStartBlip
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: DoNotPlayRadioEndBlip
    /// </summary>
    public unsafe bool DoNotPlayRadioEndBlip
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: UseExternalPackageForLine
    /// </summary>
    public unsafe bool UseExternalPackageForLine
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bPlayEarcon
    /// </summary>
    public unsafe bool bPlayEarcon
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bRegisteredConversation
    /// </summary>
    public unsafe bool bRegisteredConversation
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bAborting
    /// </summary>
    public unsafe bool bAborting
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bIgnoreFinish
    /// </summary>
    public unsafe bool bIgnoreFinish
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bSingleLineIsBatman
    /// </summary>
    public unsafe bool bSingleLineIsBatman
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: DontLockInput
    /// </summary>
    public unsafe bool DontLockInput
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bIsInIncedentalLine
    /// </summary>
    public unsafe bool bIsInIncedentalLine
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bIsThought
    /// </summary>
    public unsafe bool bIsThought
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bPlayerDamaged
    /// </summary>
    public unsafe bool bPlayerDamaged
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bInKillZone
    /// </summary>
    public unsafe bool bInKillZone
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bDied
    /// </summary>
    public unsafe bool bDied
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bSpeechAborting
    /// </summary>
    public unsafe bool bSpeechAborting
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: bRadioStarted
    /// </summary>
    public unsafe bool bRadioStarted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: LockedPlayerInCinematic
    /// </summary>
    public unsafe bool LockedPlayerInCinematic
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// BoolProperty: DoNotOutputLogWarnings
    /// </summary>
    public unsafe bool DoNotOutputLogWarnings
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 264); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 264); }
    }

    /// <summary>
    /// FloatProperty: DelayTimer
    /// </summary>
    public unsafe float DelayTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }

    /// <summary>
    /// FloatProperty: CutTimer
    /// </summary>
    public unsafe float CutTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// ObjectProperty: PC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController PC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    /// <summary>
    /// ArrayProperty: SilentNPCs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> SilentNPCs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 280); }
    }

    /// <summary>
    /// ArrayProperty: Cameras
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FCameraLocation> Cameras
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FCameraLocation>>(Ptr + 292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 292); }
    }

    /// <summary>
    /// ArrayProperty: TagCameras
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FCameraLocation> TagCameras
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FCameraLocation>>(Ptr + 304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 304); }
    }

    /// <summary>
    /// StrProperty: ConversationTriggeredFlagName
    /// </summary>
    public unsafe BmSDK.FString ConversationTriggeredFlagName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }

    /// <summary>
    /// ArrayProperty: OverrideLines
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FOverrideLineData> OverrideLines
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FOverrideLineData>>(Ptr + 328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 328); }
    }

    /// <summary>
    /// StructProperty: NormalParameters
    /// </summary>
    public unsafe ref BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FNormalParams NormalParameters
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FNormalParams>(Ptr + 340);

    /// <summary>
    /// ArrayProperty: Talk_To_Pawns
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FBM2CharList> Talk_To_Pawns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FBM2CharList>>(Ptr + 344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 344); }
    }

    /// <summary>
    /// StructProperty: NormalConversationParameters
    /// </summary>
    public unsafe ref BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FNormalConversationParams NormalConversationParameters
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FNormalConversationParams>(Ptr + 356);

    /// <summary>
    /// IntProperty: IgnoreAborts
    /// </summary>
    public unsafe int IgnoreAborts
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 360); }
    }

    /// <summary>
    /// ObjectProperty: TalkingPawn
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnCombat TalkingPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat>(Ptr + 364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 364); }
    }

    /// <summary>
    /// IntProperty: AdditionalVariableLinks
    /// </summary>
    public unsafe int AdditionalVariableLinks
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 368); }
    }

    /// <summary>
    /// FloatProperty: TimeElapsedInConv
    /// </summary>
    public unsafe float TimeElapsedInConv
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 372); }
    }

    /// <summary>
    /// StructProperty: CutsceneParameters
    /// </summary>
    public unsafe ref BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FCutsceneParams CutsceneParameters
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FCutsceneParams>(Ptr + 376);

    /// <summary>
    /// IntProperty: WaitForBeginFrames
    /// </summary>
    public unsafe int WaitForBeginFrames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 424); }
    }

    /// <summary>
    /// IntProperty: CurrentTagOutputLink
    /// </summary>
    public unsafe int CurrentTagOutputLink
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// ArrayProperty: NPCSpeechBehaviour
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMBehaviour_Conversation> NPCSpeechBehaviour
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMBehaviour_Conversation>>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// ObjectProperty: SingleSpeakerTarget
    /// </summary>
    public unsafe BmSDK.Engine.Actor SingleSpeakerTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// ObjectProperty: InterrogationTarget
    /// </summary>
    public unsafe BmSDK.Engine.Actor InterrogationTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// StructProperty: RadioParameters
    /// </summary>
    public unsafe ref BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FRadioParams RadioParameters
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FRadioParams>(Ptr + 452);

    /// <summary>
    /// StructProperty: ThoughtParameters
    /// </summary>
    public unsafe ref BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FThoughtParams ThoughtParameters
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RSeqAct_PlaySpeechCombined.FThoughtParams>(Ptr + 472);

    /// <summary>
    /// Struct: FCameraLocation
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 32)]
    public partial record struct FCameraLocation
    {
        /// <summary>
        /// StructProperty: Location
        /// </summary>
        public unsafe System.Numerics.Vector3 Location
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// StructProperty: Rotation
        /// </summary>
        public unsafe BmSDK.Rotator Rotation
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// IntProperty: FOV
        /// </summary>
        public unsafe int FOV
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        /// <summary>
        /// BoolProperty: bActive
        /// </summary>
        public unsafe bool bActive
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 28); }; }
        }

        /// <summary>
        /// BoolProperty: bNewSystem
        /// </summary>
        public unsafe bool bNewSystem
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 28); }; }
        }

        /// <summary>
        /// BoolProperty: bDisableDoF
        /// </summary>
        public unsafe bool bDisableDoF
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28) & 4) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 28); }; }
        }
    }
}
