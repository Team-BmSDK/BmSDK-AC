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

    /// <summary>
    /// Function: GetObjClassVersion
    /// </summary>
    public unsafe static int GetObjClassVersion()
    {
        var funcManaged = StaticClass().DefaultObject.FindFunction("GetObjClassVersion", true);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: ActivateFirstLookup
    /// </summary>
    public unsafe virtual void ActivateFirstLookup()
    {
        var funcManaged = this.FindFunction("ActivateFirstLookup", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: HideRECHelp
    /// </summary>
    public unsafe virtual void HideRECHelp()
    {
        var funcManaged = this.FindFunction("HideRECHelp", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ShowRECHelp
    /// </summary>
    public unsafe virtual void ShowRECHelp()
    {
        var funcManaged = this.FindFunction("ShowRECHelp", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ChangeBatmanDamageLevel
    /// </summary>
    public unsafe virtual void ChangeBatmanDamageLevel()
    {
        var funcManaged = this.FindFunction("ChangeBatmanDamageLevel", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ShowNewGadgetScreen
    /// </summary>
    public unsafe virtual void ShowNewGadgetScreen()
    {
        var funcManaged = this.FindFunction("ShowNewGadgetScreen", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RasHit
    /// </summary>
    public unsafe virtual void RasHit()
    {
        var funcManaged = this.FindFunction("RasHit", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateFirstCharge
    /// </summary>
    public unsafe virtual void ActivateFirstCharge()
    {
        var funcManaged = this.FindFunction("ActivateFirstCharge", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TeleportOut
    /// </summary>
    public unsafe virtual void TeleportOut()
    {
        var funcManaged = this.FindFunction("TeleportOut", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TeleportIn
    /// </summary>
    public unsafe virtual void TeleportIn()
    {
        var funcManaged = this.FindFunction("TeleportIn", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RasZapped
    /// </summary>
    public unsafe virtual void RasZapped()
    {
        var funcManaged = this.FindFunction("RasZapped", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RasBurstOut
    /// </summary>
    public unsafe virtual void RasBurstOut()
    {
        var funcManaged = this.FindFunction("RasBurstOut", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateBurlySlowMoEnd
    /// </summary>
    public unsafe virtual void ActivateBurlySlowMoEnd()
    {
        var funcManaged = this.FindFunction("ActivateBurlySlowMoEnd", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateBurlySlowMoStart
    /// </summary>
    public unsafe virtual void ActivateBurlySlowMoStart()
    {
        var funcManaged = this.FindFunction("ActivateBurlySlowMoStart", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateTakeHostage
    /// </summary>
    public unsafe virtual void ActivateTakeHostage(BmSDK.GameObject NewTalia, BmSDK.GameObject NewRas)
    {
        var funcManaged = this.FindFunction("ActivateTakeHostage", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTalia, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewRas, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateEOStage3
    /// </summary>
    public unsafe virtual void ActivateEOStage3()
    {
        var funcManaged = this.FindFunction("ActivateEOStage3", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateEOStage2
    /// </summary>
    public unsafe virtual void ActivateEOStage2()
    {
        var funcManaged = this.FindFunction("ActivateEOStage2", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateEOStage1
    /// </summary>
    public unsafe virtual void ActivateEOStage1()
    {
        var funcManaged = this.FindFunction("ActivateEOStage1", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateDefeated
    /// </summary>
    public unsafe virtual void ActivateDefeated()
    {
        var funcManaged = this.FindFunction("ActivateDefeated", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateRasChoked
    /// </summary>
    public unsafe virtual void ActivateRasChoked(BmSDK.GameObject NewTalia)
    {
        var funcManaged = this.FindFunction("ActivateRasChoked", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTalia, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateSkyIntense
    /// </summary>
    public unsafe virtual void ActivateSkyIntense()
    {
        var funcManaged = this.FindFunction("ActivateSkyIntense", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ActivateSkyMild
    /// </summary>
    public unsafe virtual void ActivateSkyMild()
    {
        var funcManaged = this.FindFunction("ActivateSkyMild", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IntroTaunt
    /// </summary>
    public unsafe virtual void IntroTaunt(BmSDK.Engine.Actor SpeechActor)
    {
        var funcManaged = this.FindFunction("IntroTaunt", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: GiantAppearTaunt
    /// </summary>
    public unsafe virtual void GiantAppearTaunt(BmSDK.Engine.Actor SpeechActor)
    {
        var funcManaged = this.FindFunction("GiantAppearTaunt", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: PlayRasSpeech
    /// </summary>
    public unsafe virtual void PlayRasSpeech(BmSDK.BmGame.RSeqAct_RasBossLogicBase.RasSpeech Speech, BmSDK.Engine.Actor SpeechActor, bool bHighPriority = default)
    {
        var funcManaged = this.FindFunction("PlayRasSpeech", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speech, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechActor, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHighPriority, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CanTeleport
    /// </summary>
    public unsafe virtual bool CanTeleport()
    {
        var funcManaged = this.FindFunction("CanTeleport", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: TauntPlayed
    /// </summary>
    public unsafe virtual void TauntPlayed()
    {
        var funcManaged = this.FindFunction("TauntPlayed", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CanTaunt
    /// </summary>
    public unsafe virtual bool CanTaunt()
    {
        var funcManaged = this.FindFunction("CanTaunt", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: ClearCamera
    /// </summary>
    public unsafe virtual void ClearCamera()
    {
        var funcManaged = this.FindFunction("ClearCamera", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetLookSpeed
    /// </summary>
    public unsafe virtual void SetLookSpeed(BmSDK.BmGame.RGameInfo.CameraLookAtSpeed Speed)
    {
        var funcManaged = this.FindFunction("SetLookSpeed", false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speed, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetLockLook
    /// </summary>
    public unsafe virtual void SetLockLook(bool bLock)
    {
        var funcManaged = this.FindFunction("SetLockLook", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLock, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetConstantCamLookYaw
    /// </summary>
    public unsafe virtual void SetConstantCamLookYaw(bool bConstant)
    {
        var funcManaged = this.FindFunction("SetConstantCamLookYaw", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bConstant, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetConstantCamLook
    /// </summary>
    public unsafe virtual void SetConstantCamLook(bool bConstant)
    {
        var funcManaged = this.FindFunction("SetConstantCamLook", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bConstant, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetLookAtHead
    /// </summary>
    public unsafe virtual void SetLookAtHead(bool bLook)
    {
        var funcManaged = this.FindFunction("SetLookAtHead", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLook, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: GetBossDifficulty
    /// </summary>
    public unsafe virtual int GetBossDifficulty()
    {
        var funcManaged = this.FindFunction("GetBossDifficulty", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: IsOnlyOneSandCloneAlive
    /// </summary>
    public unsafe virtual bool IsOnlyOneSandCloneAlive()
    {
        var funcManaged = this.FindFunction("IsOnlyOneSandCloneAlive", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: InitSandClones
    /// </summary>
    public unsafe virtual void InitSandClones()
    {
        var funcManaged = this.FindFunction("InitSandClones", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AreSandClonesInLine
    /// </summary>
    public unsafe virtual bool AreSandClonesInLine()
    {
        var funcManaged = this.FindFunction("AreSandClonesInLine", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: OnDamageBatman
    /// </summary>
    public unsafe virtual void OnDamageBatman()
    {
        var funcManaged = this.FindFunction("OnDamageBatman", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CanDamageBatman
    /// </summary>
    public unsafe virtual bool CanDamageBatman()
    {
        var funcManaged = this.FindFunction("CanDamageBatman", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: GetLandLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetLandLocation()
    {
        var funcManaged = this.FindFunction("GetLandLocation", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: CreateRealRas
    /// </summary>
    public unsafe virtual void CreateRealRas(BmSDK.BmGame.RPawnBossRasBase PawnToBoss)
    {
        var funcManaged = this.FindFunction("CreateRealRas", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnToBoss, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IncStage
    /// </summary>
    public unsafe virtual void IncStage()
    {
        var funcManaged = this.FindFunction("IncStage", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetOrbitView
    /// </summary>
    public unsafe virtual void SetOrbitView(bool bOrbit)
    {
        var funcManaged = this.FindFunction("SetOrbitView", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOrbit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartIntro
    /// </summary>
    public unsafe virtual void StartIntro()
    {
        var funcManaged = this.FindFunction("StartIntro", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DestroySword
    /// </summary>
    public unsafe virtual void DestroySword()
    {
        var funcManaged = this.FindFunction("DestroySword", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ClearLookAtPawn
    /// </summary>
    public unsafe virtual void ClearLookAtPawn()
    {
        var funcManaged = this.FindFunction("ClearLookAtPawn", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetLookAtPawn
    /// </summary>
    public unsafe virtual void SetLookAtPawn(BmSDK.BmGame.RPawnBossRasBase PawnToLookAt, float Duration = default)
    {
        var funcManaged = this.FindFunction("SetLookAtPawn", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnToLookAt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Duration, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: UpdateHud
    /// </summary>
    public unsafe virtual void UpdateHud(float Scalar)
    {
        var funcManaged = this.FindFunction("UpdateHud", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scalar, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetDefaultSandCloneCamSettings
    /// </summary>
    public unsafe virtual void SetDefaultSandCloneCamSettings()
    {
        var funcManaged = this.FindFunction("SetDefaultSandCloneCamSettings", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetDefaultManoCamSettings
    /// </summary>
    public unsafe virtual void SetDefaultManoCamSettings()
    {
        var funcManaged = this.FindFunction("SetDefaultManoCamSettings", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetTargetFOV
    /// </summary>
    public unsafe virtual void SetTargetFOV(float NewFOV, float TransitionTime)
    {
        var funcManaged = this.FindFunction("SetTargetFOV", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewFOV, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionTime, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StaggerBatman
    /// </summary>
    public unsafe virtual void StaggerBatman()
    {
        var funcManaged = this.FindFunction("StaggerBatman", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: HasFinishedManoTransition
    /// </summary>
    public unsafe virtual bool HasFinishedManoTransition()
    {
        var funcManaged = this.FindFunction("HasFinishedManoTransition", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: GetSpectralLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetSpectralLocation()
    {
        var funcManaged = this.FindFunction("GetSpectralLocation", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: SpectralHit
    /// </summary>
    public unsafe virtual void SpectralHit(bool bBig)
    {
        var funcManaged = this.FindFunction("SpectralHit", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RemoveSpectral
    /// </summary>
    public unsafe virtual void RemoveSpectral()
    {
        var funcManaged = this.FindFunction("RemoveSpectral", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SpawnSpectral
    /// </summary>
    public unsafe virtual void SpawnSpectral()
    {
        var funcManaged = this.FindFunction("SpawnSpectral", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: OnRasDestroyed
    /// </summary>
    public unsafe virtual void OnRasDestroyed(BmSDK.BmGame.RPawnBossRasBase RasPawn)
    {
        var funcManaged = this.FindFunction("OnRasDestroyed", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RasPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartMano
    /// </summary>
    public unsafe virtual void StartMano()
    {
        var funcManaged = this.FindFunction("StartMano", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RemoveThisPawn
    /// </summary>
    public unsafe virtual void RemoveThisPawn(BmSDK.BmGame.RPawnBossRasBase pawnToKill)
    {
        var funcManaged = this.FindFunction("RemoveThisPawn", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pawnToKill, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: EndStage
    /// </summary>
    public unsafe virtual void EndStage()
    {
        var funcManaged = this.FindFunction("EndStage", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetRas
    /// </summary>
    public unsafe virtual void SetRas(BmSDK.GameObject NewSpawn)
    {
        var funcManaged = this.FindFunction("SetRas", false);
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
    /// Function: SetTalia
    /// </summary>
    public unsafe virtual void SetTalia(BmSDK.GameObject NewSpawn)
    {
        var funcManaged = this.FindFunction("SetTalia", false);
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
