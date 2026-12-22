#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RCombatMove_FreezeBeatUp<br/>
/// (size = 1040)
/// (flags = 8388626)
/// </summary>
public partial class RCombatMove_FreezeBeatUp : BmSDK.BmGame.RCombatMove_FreezeBeatUpBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RCombatMove_FreezeBeatUp", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RCombatMove_FreezeBeatUp.
    /// </summary>
    public static RCombatMove_FreezeBeatUp DefaultObject => (RCombatMove_FreezeBeatUp)StaticClass().DefaultObject;

    internal RCombatMove_FreezeBeatUp() { }

    /// <summary>
    /// Constructs a new RCombatMove_FreezeBeatUp
    /// </summary>
    public RCombatMove_FreezeBeatUp(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RCombatMove_FreezeBeatUp(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_FreezeBeatUp>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CanPerformNextComboMove;
    /// <summary>
    /// Function: CanPerformNextComboMove
    /// </summary>
    public unsafe override bool CanPerformNextComboMove(bool bSpecialMove = default, bool bStrike = default)
    {
        if (__name_CanPerformNextComboMove.Index == 0) __name_CanPerformNextComboMove = new("CanPerformNextComboMove");
        var funcManaged = this.FindFunction(__name_CanPerformNextComboMove, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSpecialMove, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bStrike, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_PlayFreezeReaction;
    /// <summary>
    /// Function: PlayFreezeReaction
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId PlayFreezeReaction()
    {
        if (__fn_PlayFreezeReaction?.IsValid != true) __fn_PlayFreezeReaction = this.FindFunction("PlayFreezeReaction", true);
        var funcManaged = __fn_PlayFreezeReaction;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ReturnToNormalCamera;
    /// <summary>
    /// Function: ReturnToNormalCamera
    /// </summary>
    public unsafe virtual void ReturnToNormalCamera()
    {
        if (__fn_ReturnToNormalCamera?.IsValid != true) __fn_ReturnToNormalCamera = this.FindFunction("ReturnToNormalCamera", true);
        var funcManaged = __fn_ReturnToNormalCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StrikeContact;
    /// <summary>
    /// Function: StrikeContact
    /// </summary>
    public unsafe override void StrikeContact(bool bPreStrike)
    {
        if (__name_StrikeContact.Index == 0) __name_StrikeContact = new("StrikeContact");
        var funcManaged = this.FindFunction(__name_StrikeContact, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPreStrike, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SafeToInitiateNextAttack;
    /// <summary>
    /// Function: SafeToInitiateNextAttack
    /// </summary>
    public unsafe virtual void SafeToInitiateNextAttack()
    {
        if (__fn_SafeToInitiateNextAttack?.IsValid != true) __fn_SafeToInitiateNextAttack = this.FindFunction("SafeToInitiateNextAttack", true);
        var funcManaged = __fn_SafeToInitiateNextAttack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateSlowMo;
    /// <summary>
    /// Function: UpdateSlowMo
    /// </summary>
    public unsafe override void UpdateSlowMo(float DeltaTime)
    {
        if (__name_UpdateSlowMo.Index == 0) __name_UpdateSlowMo = new("UpdateSlowMo");
        var funcManaged = this.FindFunction(__name_UpdateSlowMo, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoesCameraMaintainLos;
    /// <summary>
    /// Function: DoesCameraMaintainLos
    /// </summary>
    public unsafe override bool DoesCameraMaintainLos(BmSDK.BmGame.RInGameCinematicCam CinematicCamera)
    {
        if (__name_DoesCameraMaintainLos.Index == 0) __name_DoesCameraMaintainLos = new("DoesCameraMaintainLos");
        var funcManaged = this.FindFunction(__name_DoesCameraMaintainLos, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CinematicCamera, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_TryToPlayCamera;
    /// <summary>
    /// Function: TryToPlayCamera
    /// </summary>
    public unsafe virtual bool TryToPlayCamera(BmSDK.BmGame.RInGameCinematicCam CinematicCamera, BmSDK.FName AnimName, BmSDK.Engine.AnimSet TheAnimSet, bool bCamMirrored, float FOV = default, bool bHardCut = default)
    {
        if (__fn_TryToPlayCamera?.IsValid != true) __fn_TryToPlayCamera = this.FindFunction("TryToPlayCamera", true);
        var funcManaged = __fn_TryToPlayCamera;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CinematicCamera, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheAnimSet, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCamMirrored, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FOV, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHardCut, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_PlayFinisherCameraAnim;
    /// <summary>
    /// Function: PlayFinisherCameraAnim
    /// </summary>
    public unsafe virtual void PlayFinisherCameraAnim(System.Numerics.Vector3 ref_position, System.Numerics.Vector3 ref_direction, BmSDK.FName primary_camera, BmSDK.FName backup_camera)
    {
        if (__fn_PlayFinisherCameraAnim?.IsValid != true) __fn_PlayFinisherCameraAnim = this.FindFunction("PlayFinisherCameraAnim", true);
        var funcManaged = __fn_PlayFinisherCameraAnim;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ref_position, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ref_direction, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(primary_camera, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(backup_camera, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartFinalBlowCamera;
    /// <summary>
    /// Function: StartFinalBlowCamera
    /// </summary>
    public unsafe virtual void StartFinalBlowCamera()
    {
        if (__name_StartFinalBlowCamera.Index == 0) __name_StartFinalBlowCamera = new("StartFinalBlowCamera");
        var funcManaged = this.FindFunction(__name_StartFinalBlowCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetFlipOverHeadAnim;
    /// <summary>
    /// Function: GetFlipOverHeadAnim
    /// </summary>
    public unsafe virtual BmSDK.FName GetFlipOverHeadAnim()
    {
        if (__fn_GetFlipOverHeadAnim?.IsValid != true) __fn_GetFlipOverHeadAnim = this.FindFunction("GetFlipOverHeadAnim", true);
        var funcManaged = __fn_GetFlipOverHeadAnim;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetBeatdownStrikeAnim;
    /// <summary>
    /// Function: GetBeatdownStrikeAnim
    /// </summary>
    public unsafe virtual BmSDK.FName GetBeatdownStrikeAnim()
    {
        if (__fn_GetBeatdownStrikeAnim?.IsValid != true) __fn_GetBeatdownStrikeAnim = this.FindFunction("GetBeatdownStrikeAnim", true);
        var funcManaged = __fn_GetBeatdownStrikeAnim;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetCustomStrikeAnim;
    /// <summary>
    /// Function: GetCustomStrikeAnim
    /// </summary>
    public unsafe virtual BmSDK.FName GetCustomStrikeAnim()
    {
        if (__fn_GetCustomStrikeAnim?.IsValid != true) __fn_GetCustomStrikeAnim = this.FindFunction("GetCustomStrikeAnim", true);
        var funcManaged = __fn_GetCustomStrikeAnim;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsFinalBlow;
    /// <summary>
    /// Function: IsFinalBlow
    /// </summary>
    public unsafe virtual bool IsFinalBlow()
    {
        if (__fn_IsFinalBlow?.IsValid != true) __fn_IsFinalBlow = this.FindFunction("IsFinalBlow", true);
        var funcManaged = __fn_IsFinalBlow;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ShouldSlowMo;
    /// <summary>
    /// Function: ShouldSlowMo
    /// </summary>
    public unsafe override bool ShouldSlowMo()
    {
        if (__name_ShouldSlowMo.Index == 0) __name_ShouldSlowMo = new("ShouldSlowMo");
        var funcManaged = this.FindFunction(__name_ShouldSlowMo, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ShouldStartFinalBlowCam;
    /// <summary>
    /// Function: ShouldStartFinalBlowCam
    /// </summary>
    public unsafe override bool ShouldStartFinalBlowCam()
    {
        if (__name_ShouldStartFinalBlowCam.Index == 0) __name_ShouldStartFinalBlowCam = new("ShouldStartFinalBlowCam");
        var funcManaged = this.FindFunction(__name_ShouldStartFinalBlowCam, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetImpactPS;
    /// <summary>
    /// Function: GetImpactPS
    /// </summary>
    public unsafe override BmSDK.Engine.ParticleSystem GetImpactPS(BmSDK.BmGame.RPawnCombat.DamageResult DmgResult, BmSDK.BmGame.RPawnCombat HitPawn)
    {
        if (__name_GetImpactPS.Index == 0) __name_GetImpactPS = new("GetImpactPS");
        var funcManaged = this.FindFunction(__name_GetImpactPS, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgResult, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPawn, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_GetStrikeTargetLocation;
    /// <summary>
    /// Function: GetStrikeTargetLocation
    /// </summary>
    public unsafe override System.Numerics.Vector3 GetStrikeTargetLocation()
    {
        if (__name_GetStrikeTargetLocation.Index == 0) __name_GetStrikeTargetLocation = new("GetStrikeTargetLocation");
        var funcManaged = this.FindFunction(__name_GetStrikeTargetLocation, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_Initialise;
    /// <summary>
    /// Function: Initialise
    /// </summary>
    public unsafe override void Initialise()
    {
        if (__name_Initialise.Index == 0) __name_Initialise = new("Initialise");
        var funcManaged = this.FindFunction(__name_Initialise, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// BoolProperty: bIsSomersaultAttack
    /// </summary>
    public unsafe bool bIsSomersaultAttack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1036); }
    }

    /// <summary>
    /// BoolProperty: bMirroredStrike
    /// </summary>
    public unsafe bool bMirroredStrike
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1036); }
    }

    /// <summary>
    /// BoolProperty: StrikeIsKillingBlow
    /// </summary>
    public unsafe bool StrikeIsKillingBlow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1036); }
    }

    /// <summary>
    /// BoolProperty: StrikeIsFinalBlowInSequence
    /// </summary>
    public unsafe bool StrikeIsFinalBlowInSequence
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1036); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1036); }
    }
}
