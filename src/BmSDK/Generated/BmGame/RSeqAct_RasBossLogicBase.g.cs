#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// ABSTRACT Class: RSeqAct_RasBossLogicBase<br/>
/// (size = 320)
/// (flags = 134226067)
/// </summary>
public partial class RSeqAct_RasBossLogicBase : BmSDK.BmGame.RSeqAct_CombatSpawnerBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RSeqAct_RasBossLogicBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_RasBossLogicBase.
    /// </summary>
    public static RSeqAct_RasBossLogicBase DefaultObject => (RSeqAct_RasBossLogicBase)StaticClass().DefaultObject;

    internal RSeqAct_RasBossLogicBase() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_RasBossLogicBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogicBase>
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

    private static BmSDK.FName __name_ActivateFirstLookup;
    /// <summary>
    /// Function: ActivateFirstLookup
    /// </summary>
    public unsafe virtual void ActivateFirstLookup()
    {
        if (__name_ActivateFirstLookup.Index == 0) __name_ActivateFirstLookup = new("ActivateFirstLookup");
        var funcManaged = this.FindFunction(__name_ActivateFirstLookup, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideRECHelp;
    /// <summary>
    /// Function: HideRECHelp
    /// </summary>
    public unsafe virtual void HideRECHelp()
    {
        if (__fn_HideRECHelp?.IsValid != true) __fn_HideRECHelp = this.FindFunction("HideRECHelp", true);
        var funcManaged = __fn_HideRECHelp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowRECHelp;
    /// <summary>
    /// Function: ShowRECHelp
    /// </summary>
    public unsafe virtual void ShowRECHelp()
    {
        if (__fn_ShowRECHelp?.IsValid != true) __fn_ShowRECHelp = this.FindFunction("ShowRECHelp", true);
        var funcManaged = __fn_ShowRECHelp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeBatmanDamageLevel;
    /// <summary>
    /// Function: ChangeBatmanDamageLevel
    /// </summary>
    public unsafe virtual void ChangeBatmanDamageLevel()
    {
        if (__fn_ChangeBatmanDamageLevel?.IsValid != true) __fn_ChangeBatmanDamageLevel = this.FindFunction("ChangeBatmanDamageLevel", true);
        var funcManaged = __fn_ChangeBatmanDamageLevel;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowNewGadgetScreen;
    /// <summary>
    /// Function: ShowNewGadgetScreen
    /// </summary>
    public unsafe virtual void ShowNewGadgetScreen()
    {
        if (__fn_ShowNewGadgetScreen?.IsValid != true) __fn_ShowNewGadgetScreen = this.FindFunction("ShowNewGadgetScreen", true);
        var funcManaged = __fn_ShowNewGadgetScreen;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasHit;
    /// <summary>
    /// Function: RasHit
    /// </summary>
    public unsafe virtual void RasHit()
    {
        if (__fn_RasHit?.IsValid != true) __fn_RasHit = this.FindFunction("RasHit", true);
        var funcManaged = __fn_RasHit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateFirstCharge;
    /// <summary>
    /// Function: ActivateFirstCharge
    /// </summary>
    public unsafe virtual void ActivateFirstCharge()
    {
        if (__fn_ActivateFirstCharge?.IsValid != true) __fn_ActivateFirstCharge = this.FindFunction("ActivateFirstCharge", true);
        var funcManaged = __fn_ActivateFirstCharge;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TeleportOut;
    /// <summary>
    /// Function: TeleportOut
    /// </summary>
    public unsafe virtual void TeleportOut()
    {
        if (__fn_TeleportOut?.IsValid != true) __fn_TeleportOut = this.FindFunction("TeleportOut", true);
        var funcManaged = __fn_TeleportOut;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TeleportIn;
    /// <summary>
    /// Function: TeleportIn
    /// </summary>
    public unsafe virtual void TeleportIn()
    {
        if (__fn_TeleportIn?.IsValid != true) __fn_TeleportIn = this.FindFunction("TeleportIn", true);
        var funcManaged = __fn_TeleportIn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasZapped;
    /// <summary>
    /// Function: RasZapped
    /// </summary>
    public unsafe virtual void RasZapped()
    {
        if (__fn_RasZapped?.IsValid != true) __fn_RasZapped = this.FindFunction("RasZapped", true);
        var funcManaged = __fn_RasZapped;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasBurstOut;
    /// <summary>
    /// Function: RasBurstOut
    /// </summary>
    public unsafe virtual void RasBurstOut()
    {
        if (__fn_RasBurstOut?.IsValid != true) __fn_RasBurstOut = this.FindFunction("RasBurstOut", true);
        var funcManaged = __fn_RasBurstOut;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateBurlySlowMoEnd;
    /// <summary>
    /// Function: ActivateBurlySlowMoEnd
    /// </summary>
    public unsafe virtual void ActivateBurlySlowMoEnd()
    {
        if (__fn_ActivateBurlySlowMoEnd?.IsValid != true) __fn_ActivateBurlySlowMoEnd = this.FindFunction("ActivateBurlySlowMoEnd", true);
        var funcManaged = __fn_ActivateBurlySlowMoEnd;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateBurlySlowMoStart;
    /// <summary>
    /// Function: ActivateBurlySlowMoStart
    /// </summary>
    public unsafe virtual void ActivateBurlySlowMoStart()
    {
        if (__fn_ActivateBurlySlowMoStart?.IsValid != true) __fn_ActivateBurlySlowMoStart = this.FindFunction("ActivateBurlySlowMoStart", true);
        var funcManaged = __fn_ActivateBurlySlowMoStart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateTakeHostage;
    /// <summary>
    /// Function: ActivateTakeHostage
    /// </summary>
    public unsafe virtual void ActivateTakeHostage(BmSDK.GameObject NewTalia, BmSDK.GameObject NewRas)
    {
        if (__name_ActivateTakeHostage.Index == 0) __name_ActivateTakeHostage = new("ActivateTakeHostage");
        var funcManaged = this.FindFunction(__name_ActivateTakeHostage, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTalia, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewRas, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateEOStage3;
    /// <summary>
    /// Function: ActivateEOStage3
    /// </summary>
    public unsafe virtual void ActivateEOStage3()
    {
        if (__fn_ActivateEOStage3?.IsValid != true) __fn_ActivateEOStage3 = this.FindFunction("ActivateEOStage3", true);
        var funcManaged = __fn_ActivateEOStage3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateEOStage2;
    /// <summary>
    /// Function: ActivateEOStage2
    /// </summary>
    public unsafe virtual void ActivateEOStage2()
    {
        if (__fn_ActivateEOStage2?.IsValid != true) __fn_ActivateEOStage2 = this.FindFunction("ActivateEOStage2", true);
        var funcManaged = __fn_ActivateEOStage2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateEOStage1;
    /// <summary>
    /// Function: ActivateEOStage1
    /// </summary>
    public unsafe virtual void ActivateEOStage1()
    {
        if (__fn_ActivateEOStage1?.IsValid != true) __fn_ActivateEOStage1 = this.FindFunction("ActivateEOStage1", true);
        var funcManaged = __fn_ActivateEOStage1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateDefeated;
    /// <summary>
    /// Function: ActivateDefeated
    /// </summary>
    public unsafe virtual void ActivateDefeated()
    {
        if (__fn_ActivateDefeated?.IsValid != true) __fn_ActivateDefeated = this.FindFunction("ActivateDefeated", true);
        var funcManaged = __fn_ActivateDefeated;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateRasChoked;
    /// <summary>
    /// Function: ActivateRasChoked
    /// </summary>
    public unsafe virtual void ActivateRasChoked(BmSDK.GameObject NewTalia)
    {
        if (__fn_ActivateRasChoked?.IsValid != true) __fn_ActivateRasChoked = this.FindFunction("ActivateRasChoked", true);
        var funcManaged = __fn_ActivateRasChoked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTalia, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateSkyIntense;
    /// <summary>
    /// Function: ActivateSkyIntense
    /// </summary>
    public unsafe virtual void ActivateSkyIntense()
    {
        if (__fn_ActivateSkyIntense?.IsValid != true) __fn_ActivateSkyIntense = this.FindFunction("ActivateSkyIntense", true);
        var funcManaged = __fn_ActivateSkyIntense;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateSkyMild;
    /// <summary>
    /// Function: ActivateSkyMild
    /// </summary>
    public unsafe virtual void ActivateSkyMild()
    {
        if (__fn_ActivateSkyMild?.IsValid != true) __fn_ActivateSkyMild = this.FindFunction("ActivateSkyMild", true);
        var funcManaged = __fn_ActivateSkyMild;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IntroTaunt;
    /// <summary>
    /// Function: IntroTaunt
    /// </summary>
    public unsafe virtual void IntroTaunt(BmSDK.Engine.Actor SpeechActor)
    {
        if (__fn_IntroTaunt?.IsValid != true) __fn_IntroTaunt = this.FindFunction("IntroTaunt", true);
        var funcManaged = __fn_IntroTaunt;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GiantAppearTaunt;
    /// <summary>
    /// Function: GiantAppearTaunt
    /// </summary>
    public unsafe virtual void GiantAppearTaunt(BmSDK.Engine.Actor SpeechActor)
    {
        if (__fn_GiantAppearTaunt?.IsValid != true) __fn_GiantAppearTaunt = this.FindFunction("GiantAppearTaunt", true);
        var funcManaged = __fn_GiantAppearTaunt;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayRasSpeech;
    /// <summary>
    /// Function: PlayRasSpeech
    /// </summary>
    public unsafe virtual void PlayRasSpeech(BmSDK.BmGame.RSeqAct_RasBossLogicBase.RasSpeech Speech, BmSDK.Engine.Actor SpeechActor, bool bHighPriority = default)
    {
        if (__fn_PlayRasSpeech?.IsValid != true) __fn_PlayRasSpeech = this.FindFunction("PlayRasSpeech", true);
        var funcManaged = __fn_PlayRasSpeech;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speech, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechActor, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHighPriority, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanTeleport;
    /// <summary>
    /// Function: CanTeleport
    /// </summary>
    public unsafe virtual bool CanTeleport()
    {
        if (__fn_CanTeleport?.IsValid != true) __fn_CanTeleport = this.FindFunction("CanTeleport", true);
        var funcManaged = __fn_CanTeleport;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TauntPlayed;
    /// <summary>
    /// Function: TauntPlayed
    /// </summary>
    public unsafe virtual void TauntPlayed()
    {
        if (__fn_TauntPlayed?.IsValid != true) __fn_TauntPlayed = this.FindFunction("TauntPlayed", true);
        var funcManaged = __fn_TauntPlayed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanTaunt;
    /// <summary>
    /// Function: CanTaunt
    /// </summary>
    public unsafe virtual bool CanTaunt()
    {
        if (__fn_CanTaunt?.IsValid != true) __fn_CanTaunt = this.FindFunction("CanTaunt", true);
        var funcManaged = __fn_CanTaunt;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ClearCamera;
    /// <summary>
    /// Function: ClearCamera
    /// </summary>
    public unsafe virtual void ClearCamera()
    {
        if (__name_ClearCamera.Index == 0) __name_ClearCamera = new("ClearCamera");
        var funcManaged = this.FindFunction(__name_ClearCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetLookSpeed;
    /// <summary>
    /// Function: SetLookSpeed
    /// </summary>
    public unsafe virtual void SetLookSpeed(BmSDK.BmGame.RGameInfo.CameraLookAtSpeed Speed)
    {
        if (__name_SetLookSpeed.Index == 0) __name_SetLookSpeed = new("SetLookSpeed");
        var funcManaged = this.FindFunction(__name_SetLookSpeed, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speed, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetLockLook;
    /// <summary>
    /// Function: SetLockLook
    /// </summary>
    public unsafe virtual void SetLockLook(bool bLock)
    {
        if (__name_SetLockLook.Index == 0) __name_SetLockLook = new("SetLockLook");
        var funcManaged = this.FindFunction(__name_SetLockLook, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLock, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetConstantCamLookYaw;
    /// <summary>
    /// Function: SetConstantCamLookYaw
    /// </summary>
    public unsafe virtual void SetConstantCamLookYaw(bool bConstant)
    {
        if (__name_SetConstantCamLookYaw.Index == 0) __name_SetConstantCamLookYaw = new("SetConstantCamLookYaw");
        var funcManaged = this.FindFunction(__name_SetConstantCamLookYaw, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bConstant, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetConstantCamLook;
    /// <summary>
    /// Function: SetConstantCamLook
    /// </summary>
    public unsafe virtual void SetConstantCamLook(bool bConstant)
    {
        if (__name_SetConstantCamLook.Index == 0) __name_SetConstantCamLook = new("SetConstantCamLook");
        var funcManaged = this.FindFunction(__name_SetConstantCamLook, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bConstant, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetLookAtHead;
    /// <summary>
    /// Function: SetLookAtHead
    /// </summary>
    public unsafe virtual void SetLookAtHead(bool bLook)
    {
        if (__name_SetLookAtHead.Index == 0) __name_SetLookAtHead = new("SetLookAtHead");
        var funcManaged = this.FindFunction(__name_SetLookAtHead, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLook, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBossDifficulty;
    /// <summary>
    /// Function: GetBossDifficulty
    /// </summary>
    public unsafe virtual int GetBossDifficulty()
    {
        if (__fn_GetBossDifficulty?.IsValid != true) __fn_GetBossDifficulty = this.FindFunction("GetBossDifficulty", true);
        var funcManaged = __fn_GetBossDifficulty;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsOnlyOneSandCloneAlive;
    /// <summary>
    /// Function: IsOnlyOneSandCloneAlive
    /// </summary>
    public unsafe virtual bool IsOnlyOneSandCloneAlive()
    {
        if (__fn_IsOnlyOneSandCloneAlive?.IsValid != true) __fn_IsOnlyOneSandCloneAlive = this.FindFunction("IsOnlyOneSandCloneAlive", true);
        var funcManaged = __fn_IsOnlyOneSandCloneAlive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InitSandClones;
    /// <summary>
    /// Function: InitSandClones
    /// </summary>
    public unsafe virtual void InitSandClones()
    {
        if (__fn_InitSandClones?.IsValid != true) __fn_InitSandClones = this.FindFunction("InitSandClones", true);
        var funcManaged = __fn_InitSandClones;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AreSandClonesInLine;
    /// <summary>
    /// Function: AreSandClonesInLine
    /// </summary>
    public unsafe virtual bool AreSandClonesInLine()
    {
        if (__fn_AreSandClonesInLine?.IsValid != true) __fn_AreSandClonesInLine = this.FindFunction("AreSandClonesInLine", true);
        var funcManaged = __fn_AreSandClonesInLine;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnDamageBatman;
    /// <summary>
    /// Function: OnDamageBatman
    /// </summary>
    public unsafe virtual void OnDamageBatman()
    {
        if (__fn_OnDamageBatman?.IsValid != true) __fn_OnDamageBatman = this.FindFunction("OnDamageBatman", true);
        var funcManaged = __fn_OnDamageBatman;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanDamageBatman;
    /// <summary>
    /// Function: CanDamageBatman
    /// </summary>
    public unsafe virtual bool CanDamageBatman()
    {
        if (__fn_CanDamageBatman?.IsValid != true) __fn_CanDamageBatman = this.FindFunction("CanDamageBatman", true);
        var funcManaged = __fn_CanDamageBatman;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetLandLocation;
    /// <summary>
    /// Function: GetLandLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetLandLocation()
    {
        if (__fn_GetLandLocation?.IsValid != true) __fn_GetLandLocation = this.FindFunction("GetLandLocation", true);
        var funcManaged = __fn_GetLandLocation;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CreateRealRas;
    /// <summary>
    /// Function: CreateRealRas
    /// </summary>
    public unsafe virtual void CreateRealRas(BmSDK.BmGame.RPawnBossRasBase PawnToBoss)
    {
        if (__fn_CreateRealRas?.IsValid != true) __fn_CreateRealRas = this.FindFunction("CreateRealRas", true);
        var funcManaged = __fn_CreateRealRas;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnToBoss, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IncStage;
    /// <summary>
    /// Function: IncStage
    /// </summary>
    public unsafe virtual void IncStage()
    {
        if (__fn_IncStage?.IsValid != true) __fn_IncStage = this.FindFunction("IncStage", true);
        var funcManaged = __fn_IncStage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetOrbitView;
    /// <summary>
    /// Function: SetOrbitView
    /// </summary>
    public unsafe virtual void SetOrbitView(bool bOrbit)
    {
        if (__name_SetOrbitView.Index == 0) __name_SetOrbitView = new("SetOrbitView");
        var funcManaged = this.FindFunction(__name_SetOrbitView, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOrbit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartIntro;
    /// <summary>
    /// Function: StartIntro
    /// </summary>
    public unsafe virtual void StartIntro()
    {
        if (__name_StartIntro.Index == 0) __name_StartIntro = new("StartIntro");
        var funcManaged = this.FindFunction(__name_StartIntro, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DestroySword;
    /// <summary>
    /// Function: DestroySword
    /// </summary>
    public unsafe virtual void DestroySword()
    {
        if (__name_DestroySword.Index == 0) __name_DestroySword = new("DestroySword");
        var funcManaged = this.FindFunction(__name_DestroySword, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClearLookAtPawn;
    /// <summary>
    /// Function: ClearLookAtPawn
    /// </summary>
    public unsafe virtual void ClearLookAtPawn()
    {
        if (__name_ClearLookAtPawn.Index == 0) __name_ClearLookAtPawn = new("ClearLookAtPawn");
        var funcManaged = this.FindFunction(__name_ClearLookAtPawn, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetLookAtPawn;
    /// <summary>
    /// Function: SetLookAtPawn
    /// </summary>
    public unsafe virtual void SetLookAtPawn(BmSDK.BmGame.RPawnBossRasBase PawnToLookAt, float Duration = default)
    {
        if (__name_SetLookAtPawn.Index == 0) __name_SetLookAtPawn = new("SetLookAtPawn");
        var funcManaged = this.FindFunction(__name_SetLookAtPawn, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnToLookAt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Duration, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateHud;
    /// <summary>
    /// Function: UpdateHud
    /// </summary>
    public unsafe virtual void UpdateHud(float Scalar)
    {
        if (__name_UpdateHud.Index == 0) __name_UpdateHud = new("UpdateHud");
        var funcManaged = this.FindFunction(__name_UpdateHud, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scalar, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetDefaultSandCloneCamSettings;
    /// <summary>
    /// Function: SetDefaultSandCloneCamSettings
    /// </summary>
    public unsafe virtual void SetDefaultSandCloneCamSettings()
    {
        if (__name_SetDefaultSandCloneCamSettings.Index == 0) __name_SetDefaultSandCloneCamSettings = new("SetDefaultSandCloneCamSettings");
        var funcManaged = this.FindFunction(__name_SetDefaultSandCloneCamSettings, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetDefaultManoCamSettings;
    /// <summary>
    /// Function: SetDefaultManoCamSettings
    /// </summary>
    public unsafe virtual void SetDefaultManoCamSettings()
    {
        if (__name_SetDefaultManoCamSettings.Index == 0) __name_SetDefaultManoCamSettings = new("SetDefaultManoCamSettings");
        var funcManaged = this.FindFunction(__name_SetDefaultManoCamSettings, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetTargetFOV;
    /// <summary>
    /// Function: SetTargetFOV
    /// </summary>
    public unsafe virtual void SetTargetFOV(float NewFOV, float TransitionTime)
    {
        if (__name_SetTargetFOV.Index == 0) __name_SetTargetFOV = new("SetTargetFOV");
        var funcManaged = this.FindFunction(__name_SetTargetFOV, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewFOV, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionTime, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StaggerBatman;
    /// <summary>
    /// Function: StaggerBatman
    /// </summary>
    public unsafe virtual void StaggerBatman()
    {
        if (__name_StaggerBatman.Index == 0) __name_StaggerBatman = new("StaggerBatman");
        var funcManaged = this.FindFunction(__name_StaggerBatman, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HasFinishedManoTransition;
    /// <summary>
    /// Function: HasFinishedManoTransition
    /// </summary>
    public unsafe virtual bool HasFinishedManoTransition()
    {
        if (__name_HasFinishedManoTransition.Index == 0) __name_HasFinishedManoTransition = new("HasFinishedManoTransition");
        var funcManaged = this.FindFunction(__name_HasFinishedManoTransition, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetSpectralLocation;
    /// <summary>
    /// Function: GetSpectralLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetSpectralLocation()
    {
        if (__name_GetSpectralLocation.Index == 0) __name_GetSpectralLocation = new("GetSpectralLocation");
        var funcManaged = this.FindFunction(__name_GetSpectralLocation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpectralHit;
    /// <summary>
    /// Function: SpectralHit
    /// </summary>
    public unsafe virtual void SpectralHit(bool bBig)
    {
        if (__name_SpectralHit.Index == 0) __name_SpectralHit = new("SpectralHit");
        var funcManaged = this.FindFunction(__name_SpectralHit, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveSpectral;
    /// <summary>
    /// Function: RemoveSpectral
    /// </summary>
    public unsafe virtual void RemoveSpectral()
    {
        if (__name_RemoveSpectral.Index == 0) __name_RemoveSpectral = new("RemoveSpectral");
        var funcManaged = this.FindFunction(__name_RemoveSpectral, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnSpectral;
    /// <summary>
    /// Function: SpawnSpectral
    /// </summary>
    public unsafe virtual void SpawnSpectral()
    {
        if (__name_SpawnSpectral.Index == 0) __name_SpawnSpectral = new("SpawnSpectral");
        var funcManaged = this.FindFunction(__name_SpawnSpectral, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnRasDestroyed;
    /// <summary>
    /// Function: OnRasDestroyed
    /// </summary>
    public unsafe virtual void OnRasDestroyed(BmSDK.BmGame.RPawnBossRasBase RasPawn)
    {
        if (__name_OnRasDestroyed.Index == 0) __name_OnRasDestroyed = new("OnRasDestroyed");
        var funcManaged = this.FindFunction(__name_OnRasDestroyed, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RasPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartMano;
    /// <summary>
    /// Function: StartMano
    /// </summary>
    public unsafe virtual void StartMano()
    {
        if (__name_StartMano.Index == 0) __name_StartMano = new("StartMano");
        var funcManaged = this.FindFunction(__name_StartMano, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveThisPawn;
    /// <summary>
    /// Function: RemoveThisPawn
    /// </summary>
    public unsafe virtual void RemoveThisPawn(BmSDK.BmGame.RPawnBossRasBase pawnToKill)
    {
        if (__name_RemoveThisPawn.Index == 0) __name_RemoveThisPawn = new("RemoveThisPawn");
        var funcManaged = this.FindFunction(__name_RemoveThisPawn, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pawnToKill, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndStage;
    /// <summary>
    /// Function: EndStage
    /// </summary>
    public unsafe virtual void EndStage()
    {
        if (__name_EndStage.Index == 0) __name_EndStage = new("EndStage");
        var funcManaged = this.FindFunction(__name_EndStage, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRas;
    /// <summary>
    /// Function: SetRas
    /// </summary>
    public unsafe virtual void SetRas(BmSDK.GameObject NewSpawn)
    {
        if (__fn_SetRas?.IsValid != true) __fn_SetRas = this.FindFunction("SetRas", true);
        var funcManaged = __fn_SetRas;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSpawn, paramsPtr + 0);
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

    private static BmSDK.Function __fn_SetTalia;
    /// <summary>
    /// Function: SetTalia
    /// </summary>
    public unsafe virtual void SetTalia(BmSDK.GameObject NewSpawn)
    {
        if (__fn_SetTalia?.IsValid != true) __fn_SetTalia = this.FindFunction("SetTalia", true);
        var funcManaged = __fn_SetTalia;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSpawn, paramsPtr + 0);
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
    /// Enum: RasSpeech
    /// </summary>
    public enum RasSpeech : byte
    {
        RSSP_Intro = 0,
        RSSP_ArmyAngry = 1,
        RSSP_ArmySpoken = 2,
        RSSP_ArmyWhispered = 3,
        RSSP_GiantIntro = 4,
        RSSP_GiantTaunt1 = 5,
        RSSP_GiantTaunt2 = 6,
        RSSP_GiantLaugh = 7,
        RSSP_HitLight03 = 8,
        RSSP_HitLight04 = 9,
        RSSP_HitLight05 = 10,
        RSSP_HitLight06 = 11,
        RSSP_HitLight08 = 12,
        RSSP_HitLight09 = 13,
        RSSP_HitLight10 = 14,
        RSSP_BigScreamPain = 15,
        RSSP_HeavySword = 16,
        RSSP_ShortRoar = 17,
        RSSP_SwordGrunts = 18,
        RSSP_SwordStruggle = 19,
        RSSP_SwordStruggleBM = 20,
        RSSP_SwordRaised01 = 21,
        RSSP_SwordRaised02 = 22,
        RSSP_SwordRaised03 = 23,
        RSSP_SwordRaised04 = 24,
        RSSP_TaliaIdles = 25,
        RSSP_ChargeAttack = 26,
        RSSP_PostSkyAttack = 27,
        RSSP_NumRasSpeech = 28,
        RSSP_MAX = 29,
    }

    /// <summary>
    /// Enum: ERasStage
    /// </summary>
    public enum ERasStage : byte
    {
        RS_Sand = 0,
        RS_Mano = 1,
        RS_SandFinal = 2,
        RS_ManoFinal = 3,
        RS_MAX = 4,
    }

    /// <summary>
    /// IntProperty: KeepInViewTolerance
    /// </summary>
    public unsafe int KeepInViewTolerance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    /// <summary>
    /// IntProperty: NumTimesDefeated
    /// </summary>
    public unsafe int NumTimesDefeated
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    /// <summary>
    /// IntProperty: NumTimesToDefeatRas
    /// </summary>
    public unsafe int NumTimesToDefeatRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }

    /// <summary>
    /// ByteProperty: RasStage
    /// </summary>
    public unsafe BmSDK.BmGame.RSeqAct_RasBossLogicBase.ERasStage RasStage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_RasBossLogicBase.ERasStage>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }

    /// <summary>
    /// ArrayProperty: ActiveEnemies
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RPawnBossRasBase> ActiveEnemies
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPawnBossRasBase>>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    /// <summary>
    /// ObjectProperty: RealRas
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnBossRasBase RealRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }

    /// <summary>
    /// ObjectProperty: Talia
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnFriendly Talia
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnFriendly>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// ObjectProperty: LevelCentreLocator
    /// </summary>
    public unsafe BmSDK.Engine.Actor LevelCentreLocator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// FloatProperty: LastRasAttackTime
    /// </summary>
    public unsafe float LastRasAttackTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 264); }
    }

    /// <summary>
    /// FloatProperty: ManoDelay
    /// </summary>
    public unsafe float ManoDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }

    /// <summary>
    /// FloatProperty: DuplicateDelay
    /// </summary>
    public unsafe float DuplicateDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// ObjectProperty: Batman
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController Batman
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    /// <summary>
    /// BoolProperty: bSuspendKeepInView
    /// </summary>
    public unsafe bool bSuspendKeepInView
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 280); }
    }

    /// <summary>
    /// BoolProperty: bStallAttack
    /// </summary>
    public unsafe bool bStallAttack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 280); }
    }

    /// <summary>
    /// BoolProperty: bFailedBurly
    /// </summary>
    public unsafe bool bFailedBurly
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 280); }
    }

    /// <summary>
    /// BoolProperty: bRasZapped
    /// </summary>
    public unsafe bool bRasZapped
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 280); }
    }

    /// <summary>
    /// BoolProperty: bStartFromMano
    /// </summary>
    public unsafe bool bStartFromMano
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 280); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 280); }
    }

    /// <summary>
    /// ObjectProperty: SpectralRas
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnBossRasBase SpectralRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }

    /// <summary>
    /// FloatProperty: LandOffset
    /// </summary>
    public unsafe float LandOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 288); }
    }

    /// <summary>
    /// FloatProperty: LastTauntTime
    /// </summary>
    public unsafe float LastTauntTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 292); }
    }

    /// <summary>
    /// FloatProperty: LastBMDamageTime
    /// </summary>
    public unsafe float LastBMDamageTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 296); }
    }

    /// <summary>
    /// IntProperty: MaxNumClones
    /// </summary>
    public unsafe int MaxNumClones
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 300); }
    }

    /// <summary>
    /// ArrayProperty: SpeechList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.RDialogueLine> SpeechList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.RDialogueLine>>(Ptr + 304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 304); }
    }

    /// <summary>
    /// ObjectProperty: SpectralArmBlockingVol
    /// </summary>
    public unsafe BmSDK.BmGame.RDynamicBlockingVolume SpectralArmBlockingVol
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDynamicBlockingVolume>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }
}
