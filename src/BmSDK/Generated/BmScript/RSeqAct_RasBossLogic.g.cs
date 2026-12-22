#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RSeqAct_RasBossLogic<br/>
/// (size = 440)
/// (flags = 8210)
/// </summary>
public partial class RSeqAct_RasBossLogic : BmSDK.BmGame.RSeqAct_RasBossLogicBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSeqAct_RasBossLogic", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_RasBossLogic.
    /// </summary>
    public static RSeqAct_RasBossLogic DefaultObject => (RSeqAct_RasBossLogic)StaticClass().DefaultObject;

    internal RSeqAct_RasBossLogic() { }

    /// <summary>
    /// Constructs a new RSeqAct_RasBossLogic
    /// </summary>
    public RSeqAct_RasBossLogic(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_RasBossLogic Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_RasBossLogic(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_RasBossLogic>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_SetOrbitView;
    /// <summary>
    /// Function: SetOrbitView
    /// </summary>
    public unsafe override void SetOrbitView(bool bOrbit)
    {
        if (__name_SetOrbitView.Index == 0) __name_SetOrbitView = new("SetOrbitView");
        var funcManaged = this.FindFunction(__name_SetOrbitView, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOrbit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DestroySword;
    /// <summary>
    /// Function: DestroySword
    /// </summary>
    public unsafe override void DestroySword()
    {
        if (__name_DestroySword.Index == 0) __name_DestroySword = new("DestroySword");
        var funcManaged = this.FindFunction(__name_DestroySword, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateHud;
    /// <summary>
    /// Function: UpdateHud
    /// </summary>
    public unsafe override void UpdateHud(float Scalar)
    {
        if (__name_UpdateHud.Index == 0) __name_UpdateHud = new("UpdateHud");
        var funcManaged = this.FindFunction(__name_UpdateHud, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scalar, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanBeInBurlyAttack;
    /// <summary>
    /// Function: CanBeInBurlyAttack
    /// </summary>
    public unsafe virtual bool CanBeInBurlyAttack(BmSDK.BmGame.RPawnBossRasBase Ras)
    {
        if (__fn_CanBeInBurlyAttack?.IsValid != true) __fn_CanBeInBurlyAttack = this.FindFunction("CanBeInBurlyAttack", true);
        var funcManaged = __fn_CanBeInBurlyAttack;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Ras, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CanStartBurlyAttack;
    /// <summary>
    /// Function: CanStartBurlyAttack
    /// </summary>
    public unsafe virtual bool CanStartBurlyAttack()
    {
        if (__fn_CanStartBurlyAttack?.IsValid != true) __fn_CanStartBurlyAttack = this.FindFunction("CanStartBurlyAttack", true);
        var funcManaged = __fn_CanStartBurlyAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsBurlyAttackAllowed;
    /// <summary>
    /// Function: IsBurlyAttackAllowed
    /// </summary>
    public unsafe virtual bool IsBurlyAttackAllowed()
    {
        if (__fn_IsBurlyAttackAllowed?.IsValid != true) __fn_IsBurlyAttackAllowed = this.FindFunction("IsBurlyAttackAllowed", true);
        var funcManaged = __fn_IsBurlyAttackAllowed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SpawnBurlyBrawlAttack;
    /// <summary>
    /// Function: SpawnBurlyBrawlAttack
    /// </summary>
    public unsafe virtual void SpawnBurlyBrawlAttack(bool bFromGround = default)
    {
        if (__fn_SpawnBurlyBrawlAttack?.IsValid != true) __fn_SpawnBurlyBrawlAttack = this.FindFunction("SpawnBurlyBrawlAttack", true);
        var funcManaged = __fn_SpawnBurlyBrawlAttack;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFromGround, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryBurlyAttack;
    /// <summary>
    /// Function: TryBurlyAttack
    /// </summary>
    public unsafe virtual bool TryBurlyAttack()
    {
        if (__fn_TryBurlyAttack?.IsValid != true) __fn_TryBurlyAttack = this.FindFunction("TryBurlyAttack", true);
        var funcManaged = __fn_TryBurlyAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OnRasDestroyed;
    /// <summary>
    /// Function: OnRasDestroyed
    /// </summary>
    public unsafe override void OnRasDestroyed(BmSDK.BmGame.RPawnBossRasBase RasPawn)
    {
        if (__name_OnRasDestroyed.Index == 0) __name_OnRasDestroyed = new("OnRasDestroyed");
        var funcManaged = this.FindFunction(__name_OnRasDestroyed, false);
        byte* paramsPtr = stackalloc byte[128];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RasPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReplotSpawnPointsOnRas;
    /// <summary>
    /// Function: ReplotSpawnPointsOnRas
    /// </summary>
    public unsafe virtual void ReplotSpawnPointsOnRas()
    {
        if (__fn_ReplotSpawnPointsOnRas?.IsValid != true) __fn_ReplotSpawnPointsOnRas = this.FindFunction("ReplotSpawnPointsOnRas", true);
        var funcManaged = __fn_ReplotSpawnPointsOnRas;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClearLookAtPawn;
    /// <summary>
    /// Function: ClearLookAtPawn
    /// </summary>
    public unsafe override void ClearLookAtPawn()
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
    public unsafe override void SetLookAtPawn(BmSDK.BmGame.RPawnBossRasBase PawnToLookAt, float Duration = default)
    {
        if (__name_SetLookAtPawn.Index == 0) __name_SetLookAtPawn = new("SetLookAtPawn");
        var funcManaged = this.FindFunction(__name_SetLookAtPawn, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnToLookAt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Duration, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CycleOrbitViewPitch;
    /// <summary>
    /// Function: CycleOrbitViewPitch
    /// </summary>
    public unsafe virtual void CycleOrbitViewPitch()
    {
        if (__fn_CycleOrbitViewPitch?.IsValid != true) __fn_CycleOrbitViewPitch = this.FindFunction("CycleOrbitViewPitch", true);
        var funcManaged = __fn_CycleOrbitViewPitch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OrbitView;
    /// <summary>
    /// Function: OrbitView
    /// </summary>
    public unsafe virtual void OrbitView(float DeltaTime)
    {
        if (__fn_OrbitView?.IsValid != true) __fn_OrbitView = this.FindFunction("OrbitView", true);
        var funcManaged = __fn_OrbitView;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KeepInView;
    /// <summary>
    /// Function: KeepInView
    /// </summary>
    public unsafe virtual void KeepInView(BmSDK.Engine.Actor Pawn, float MaxYaw = default)
    {
        if (__fn_KeepInView?.IsValid != true) __fn_KeepInView = this.FindFunction("KeepInView", true);
        var funcManaged = __fn_KeepInView;
        byte* paramsPtr = stackalloc byte[57];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxYaw, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateKeepInViewTarget;
    /// <summary>
    /// Function: UpdateKeepInViewTarget
    /// </summary>
    public unsafe virtual void UpdateKeepInViewTarget(float DeltaTime)
    {
        if (__fn_UpdateKeepInViewTarget?.IsValid != true) __fn_UpdateKeepInViewTarget = this.FindFunction("UpdateKeepInViewTarget", true);
        var funcManaged = __fn_UpdateKeepInViewTarget;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableKeepInView;
    /// <summary>
    /// Function: EnableKeepInView
    /// </summary>
    public unsafe virtual void EnableKeepInView()
    {
        if (__fn_EnableKeepInView?.IsValid != true) __fn_EnableKeepInView = this.FindFunction("EnableKeepInView", true);
        var funcManaged = __fn_EnableKeepInView;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InputRightStick;
    /// <summary>
    /// Function: InputRightStick
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 InputRightStick()
    {
        if (__fn_InputRightStick?.IsValid != true) __fn_InputRightStick = this.FindFunction("InputRightStick", true);
        var funcManaged = __fn_InputRightStick;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetDefaultSandCloneCamSettings;
    /// <summary>
    /// Function: SetDefaultSandCloneCamSettings
    /// </summary>
    public unsafe override void SetDefaultSandCloneCamSettings()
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
    public unsafe override void SetDefaultManoCamSettings()
    {
        if (__name_SetDefaultManoCamSettings.Index == 0) __name_SetDefaultManoCamSettings = new("SetDefaultManoCamSettings");
        var funcManaged = this.FindFunction(__name_SetDefaultManoCamSettings, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClearCamera;
    /// <summary>
    /// Function: ClearCamera
    /// </summary>
    public unsafe override void ClearCamera()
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
    public unsafe override void SetLookSpeed(BmSDK.BmGame.RGameInfo.CameraLookAtSpeed Speed)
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
    public unsafe override void SetLockLook(bool bLock)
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
    public unsafe override void SetConstantCamLookYaw(bool bConstant)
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
    public unsafe override void SetConstantCamLook(bool bConstant)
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
    public unsafe override void SetLookAtHead(bool bLook)
    {
        if (__name_SetLookAtHead.Index == 0) __name_SetLookAtHead = new("SetLookAtHead");
        var funcManaged = this.FindFunction(__name_SetLookAtHead, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLook, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrabbedSword;
    /// <summary>
    /// Function: GrabbedSword
    /// </summary>
    public unsafe virtual void GrabbedSword(BmSDK.BmScript.RBMCombatThrownObject_RasSword Sword)
    {
        if (__fn_GrabbedSword?.IsValid != true) __fn_GrabbedSword = this.FindFunction("GrabbedSword", true);
        var funcManaged = __fn_GrabbedSword;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Sword, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearEnemies;
    /// <summary>
    /// Function: ClearEnemies
    /// </summary>
    public unsafe virtual void ClearEnemies()
    {
        if (__fn_ClearEnemies?.IsValid != true) __fn_ClearEnemies = this.FindFunction("ClearEnemies", true);
        var funcManaged = __fn_ClearEnemies;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveThisPawn;
    /// <summary>
    /// Function: RemoveThisPawn
    /// </summary>
    public unsafe override void RemoveThisPawn(BmSDK.BmGame.RPawnBossRasBase pawnToKill)
    {
        if (__name_RemoveThisPawn.Index == 0) __name_RemoveThisPawn = new("RemoveThisPawn");
        var funcManaged = this.FindFunction(__name_RemoveThisPawn, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pawnToKill, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndStage;
    /// <summary>
    /// Function: EndStage
    /// </summary>
    public unsafe override void EndStage()
    {
        if (__name_EndStage.Index == 0) __name_EndStage = new("EndStage");
        var funcManaged = this.FindFunction(__name_EndStage, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartIntro;
    /// <summary>
    /// Function: StartIntro
    /// </summary>
    public unsafe override void StartIntro()
    {
        if (__name_StartIntro.Index == 0) __name_StartIntro = new("StartIntro");
        var funcManaged = this.FindFunction(__name_StartIntro, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnBurlyEntrance;
    /// <summary>
    /// Function: SpawnBurlyEntrance
    /// </summary>
    public unsafe virtual void SpawnBurlyEntrance()
    {
        if (__fn_SpawnBurlyEntrance?.IsValid != true) __fn_SpawnBurlyEntrance = this.FindFunction("SpawnBurlyEntrance", true);
        var funcManaged = __fn_SpawnBurlyEntrance;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetLastBurlyAttackTime;
    /// <summary>
    /// Function: ResetLastBurlyAttackTime
    /// </summary>
    public unsafe virtual void ResetLastBurlyAttackTime()
    {
        if (__fn_ResetLastBurlyAttackTime?.IsValid != true) __fn_ResetLastBurlyAttackTime = this.FindFunction("ResetLastBurlyAttackTime", true);
        var funcManaged = __fn_ResetLastBurlyAttackTime;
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

    private static BmSDK.Function __fn_UpdateFOV;
    /// <summary>
    /// Function: UpdateFOV
    /// </summary>
    public unsafe virtual void UpdateFOV(float DeltaTime)
    {
        if (__fn_UpdateFOV?.IsValid != true) __fn_UpdateFOV = this.FindFunction("UpdateFOV", true);
        var funcManaged = __fn_UpdateFOV;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetTargetFOV;
    /// <summary>
    /// Function: SetTargetFOV
    /// </summary>
    public unsafe override void SetTargetFOV(float NewFOV, float TransitionTime)
    {
        if (__name_SetTargetFOV.Index == 0) __name_SetTargetFOV = new("SetTargetFOV");
        var funcManaged = this.FindFunction(__name_SetTargetFOV, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewFOV, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionTime, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateBatmansRasSpecificWeaponConfig;
    /// <summary>
    /// Function: CreateBatmansRasSpecificWeaponConfig
    /// </summary>
    public unsafe virtual void CreateBatmansRasSpecificWeaponConfig(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn)
    {
        if (__fn_CreateBatmansRasSpecificWeaponConfig?.IsValid != true) __fn_CreateBatmansRasSpecificWeaponConfig = this.FindFunction("CreateBatmansRasSpecificWeaponConfig", true);
        var funcManaged = __fn_CreateBatmansRasSpecificWeaponConfig;
        byte* paramsPtr = stackalloc byte[556];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoSpawn;
    /// <summary>
    /// Function: DoSpawn
    /// </summary>
    public unsafe virtual bool DoSpawn(BmSDK.Engine.Actor LocationActor, bool bUseDefaultSpawnBehaviour = default)
    {
        if (__fn_DoSpawn?.IsValid != true) __fn_DoSpawn = this.FindFunction("DoSpawn", true);
        var funcManaged = __fn_DoSpawn;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocationActor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUseDefaultSpawnBehaviour, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_SpawnEnemy;
    /// <summary>
    /// Function: SpawnEnemy
    /// </summary>
    public unsafe virtual bool SpawnEnemy(bool bUseDefaultSpawnBehaviour)
    {
        if (__fn_SpawnEnemy?.IsValid != true) __fn_SpawnEnemy = this.FindFunction("SpawnEnemy", true);
        var funcManaged = __fn_SpawnEnemy;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUseDefaultSpawnBehaviour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_DuplicateRas;
    /// <summary>
    /// Function: DuplicateRas
    /// </summary>
    public unsafe virtual void DuplicateRas(bool bUseDefaultSpawnBehaviour)
    {
        if (__fn_DuplicateRas?.IsValid != true) __fn_DuplicateRas = this.FindFunction("DuplicateRas", true);
        var funcManaged = __fn_DuplicateRas;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUseDefaultSpawnBehaviour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateTakeHostage;
    /// <summary>
    /// Function: ActivateTakeHostage
    /// </summary>
    public unsafe override void ActivateTakeHostage(BmSDK.GameObject NewTalia, BmSDK.GameObject NewRas)
    {
        if (__name_ActivateTakeHostage.Index == 0) __name_ActivateTakeHostage = new("ActivateTakeHostage");
        var funcManaged = this.FindFunction(__name_ActivateTakeHostage, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTalia, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewRas, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StaggerBatman;
    /// <summary>
    /// Function: StaggerBatman
    /// </summary>
    public unsafe override void StaggerBatman()
    {
        if (__name_StaggerBatman.Index == 0) __name_StaggerBatman = new("StaggerBatman");
        var funcManaged = this.FindFunction(__name_StaggerBatman, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetPushBackLocation;
    /// <summary>
    /// Function: GetPushBackLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetPushBackLocation(System.Numerics.Vector3 BatmanLocation)
    {
        if (__fn_GetPushBackLocation?.IsValid != true) __fn_GetPushBackLocation = this.FindFunction("GetPushBackLocation", true);
        var funcManaged = __fn_GetPushBackLocation;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatmanLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_HasFinishedManoTransition;
    /// <summary>
    /// Function: HasFinishedManoTransition
    /// </summary>
    public unsafe override bool HasFinishedManoTransition()
    {
        if (__name_HasFinishedManoTransition.Index == 0) __name_HasFinishedManoTransition = new("HasFinishedManoTransition");
        var funcManaged = this.FindFunction(__name_HasFinishedManoTransition, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_RemoveSpectral;
    /// <summary>
    /// Function: RemoveSpectral
    /// </summary>
    public unsafe override void RemoveSpectral()
    {
        if (__name_RemoveSpectral.Index == 0) __name_RemoveSpectral = new("RemoveSpectral");
        var funcManaged = this.FindFunction(__name_RemoveSpectral, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpectralHit;
    /// <summary>
    /// Function: SpectralHit
    /// </summary>
    public unsafe override void SpectralHit(bool bBig)
    {
        if (__name_SpectralHit.Index == 0) __name_SpectralHit = new("SpectralHit");
        var funcManaged = this.FindFunction(__name_SpectralHit, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetSpectralLocation;
    /// <summary>
    /// Function: GetSpectralLocation
    /// </summary>
    public unsafe override System.Numerics.Vector3 GetSpectralLocation()
    {
        if (__name_GetSpectralLocation.Index == 0) __name_GetSpectralLocation = new("GetSpectralLocation");
        var funcManaged = this.FindFunction(__name_GetSpectralLocation, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpawnSpectral;
    /// <summary>
    /// Function: SpawnSpectral
    /// </summary>
    public unsafe override void SpawnSpectral()
    {
        if (__name_SpawnSpectral.Index == 0) __name_SpawnSpectral = new("SpawnSpectral");
        var funcManaged = this.FindFunction(__name_SpawnSpectral, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartMano;
    /// <summary>
    /// Function: StartMano
    /// </summary>
    public unsafe override void StartMano()
    {
        if (__name_StartMano.Index == 0) __name_StartMano = new("StartMano");
        var funcManaged = this.FindFunction(__name_StartMano, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RestoreHealth;
    /// <summary>
    /// Function: RestoreHealth
    /// </summary>
    public unsafe virtual void RestoreHealth()
    {
        if (__fn_RestoreHealth?.IsValid != true) __fn_RestoreHealth = this.FindFunction("RestoreHealth", true);
        var funcManaged = __fn_RestoreHealth;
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
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ArrayProperty: SpawnList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> SpawnList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 320); }
    }

    /// <summary>
    /// IntProperty: Phase
    /// </summary>
    public unsafe int Phase
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 332); }
    }

    /// <summary>
    /// IntProperty: CurrentEnemies
    /// </summary>
    public unsafe int CurrentEnemies
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 336); }
    }

    /// <summary>
    /// IntProperty: EnemiesKilled
    /// </summary>
    public unsafe int EnemiesKilled
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 340); }
    }

    /// <summary>
    /// IntProperty: NumberOfEnemiesBeforeRas
    /// </summary>
    public unsafe int NumberOfEnemiesBeforeRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 344); }
    }

    /// <summary>
    /// ArrayProperty: NumberOfEnemiesDuringRas
    /// </summary>
    public unsafe BmSDK.TArray<int> NumberOfEnemiesDuringRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 348); }
    }

    /// <summary>
    /// ObjectProperty: CombatManager
    /// </summary>
    public unsafe BmSDK.BmGame.RBMCombatManager CombatManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMCombatManager>(Ptr + 360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 360); }
    }

    /// <summary>
    /// FloatProperty: EnableKeepInViewTimer
    /// </summary>
    public unsafe float EnableKeepInViewTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 364); }
    }

    /// <summary>
    /// FloatProperty: CurrMaxYawOffset
    /// </summary>
    public unsafe float CurrMaxYawOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 368); }
    }

    /// <summary>
    /// BoolProperty: bFinishPhaseSpawn
    /// </summary>
    public unsafe bool bFinishPhaseSpawn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 372); }
    }

    /// <summary>
    /// BoolProperty: bOrbitView
    /// </summary>
    public unsafe bool bOrbitView
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 372); }
    }

    /// <summary>
    /// BoolProperty: bLookAtHead
    /// </summary>
    public unsafe bool bLookAtHead
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 372); }
    }

    /// <summary>
    /// BoolProperty: bConstantCamLook
    /// </summary>
    public unsafe bool bConstantCamLook
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 372); }
    }

    /// <summary>
    /// BoolProperty: bConstantCamLookYaw
    /// </summary>
    public unsafe bool bConstantCamLookYaw
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 372); }
    }

    /// <summary>
    /// BoolProperty: bLockLook
    /// </summary>
    public unsafe bool bLockLook
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 372); }
    }

    /// <summary>
    /// IntProperty: NumRasPerLine
    /// </summary>
    public unsafe int NumRasPerLine
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 376); }
    }

    /// <summary>
    /// FloatProperty: LastBurlyAttackTime
    /// </summary>
    public unsafe float LastBurlyAttackTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 380); }
    }

    /// <summary>
    /// StructProperty: SpectralSpawnID
    /// </summary>
    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId SpectralSpawnID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 384);

    /// <summary>
    /// FloatProperty: StartIntroDelay
    /// </summary>
    public unsafe float StartIntroDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 388); }
    }

    /// <summary>
    /// FloatProperty: BurlyEntranceDelay
    /// </summary>
    public unsafe float BurlyEntranceDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 392); }
    }

    /// <summary>
    /// FloatProperty: TargetFOV
    /// </summary>
    public unsafe float TargetFOV
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 396); }
    }

    /// <summary>
    /// FloatProperty: FOVTransitionTimeSec
    /// </summary>
    public unsafe float FOVTransitionTimeSec
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 400); }
    }

    /// <summary>
    /// FloatProperty: TimeTillTaunt
    /// </summary>
    public unsafe float TimeTillTaunt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 404); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 404); }
    }

    /// <summary>
    /// ObjectProperty: LookAtPawn
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnBossRasBase LookAtPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase>(Ptr + 408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 408); }
    }

    /// <summary>
    /// ObjectProperty: SwordGrabbed
    /// </summary>
    public unsafe BmSDK.BmScript.RBMCombatThrownObject_RasSword SwordGrabbed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMCombatThrownObject_RasSword>(Ptr + 412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 412); }
    }

    /// <summary>
    /// StructProperty: LookAtRasOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector3 LookAtRasOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 416);

    /// <summary>
    /// ByteProperty: LookSpeed
    /// </summary>
    public unsafe BmSDK.BmGame.RGameInfo.CameraLookAtSpeed LookSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameInfo.CameraLookAtSpeed>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// FloatProperty: OrbitViewPitch
    /// </summary>
    public unsafe float OrbitViewPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// FloatProperty: NextOrbitViewSetTime
    /// </summary>
    public unsafe float NextOrbitViewSetTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }
}
