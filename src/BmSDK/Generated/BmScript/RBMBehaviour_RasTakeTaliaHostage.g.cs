#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RBMBehaviour_RasTakeTaliaHostage<br/>
/// (size = 460)
/// (flags = 8396818)
/// </summary>
public partial class RBMBehaviour_RasTakeTaliaHostage : BmSDK.BmGame.RBMBehaviour, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RBMBehaviour_RasTakeTaliaHostage", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RBMBehaviour_RasTakeTaliaHostage.
    /// </summary>
    public static RBMBehaviour_RasTakeTaliaHostage DefaultObject => (RBMBehaviour_RasTakeTaliaHostage)StaticClass().DefaultObject;

    internal RBMBehaviour_RasTakeTaliaHostage() { }

    /// <summary>
    /// Constructs a new RBMBehaviour_RasTakeTaliaHostage
    /// </summary>
    public RBMBehaviour_RasTakeTaliaHostage(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RBMBehaviour_RasTakeTaliaHostage Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RBMBehaviour_RasTakeTaliaHostage(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_RasTakeTaliaHostage>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_OnDeactivate;
    /// <summary>
    /// Function: OnDeactivate
    /// </summary>
    public unsafe override void OnDeactivate()
    {
        if (__name_OnDeactivate.Index == 0) __name_OnDeactivate = new("OnDeactivate");
        var funcManaged = this.FindFunction(__name_OnDeactivate, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawBat;
    /// <summary>
    /// Function: DrawBat
    /// </summary>
    public unsafe virtual void DrawBat()
    {
        if (__fn_DrawBat?.IsValid != true) __fn_DrawBat = this.FindFunction("DrawBat", true);
        var funcManaged = __fn_DrawBat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BringInCinematicBatarang;
    /// <summary>
    /// Function: BringInCinematicBatarang
    /// </summary>
    public unsafe virtual void BringInCinematicBatarang()
    {
        if (__fn_BringInCinematicBatarang?.IsValid != true) __fn_BringInCinematicBatarang = this.FindFunction("BringInCinematicBatarang", true);
        var funcManaged = __fn_BringInCinematicBatarang;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayCameraAnim;
    /// <summary>
    /// Function: PlayCameraAnim
    /// </summary>
    public unsafe virtual void PlayCameraAnim(BmSDK.BmGame.RPlayerController PC, System.Numerics.Vector3 CamRootLocation, BmSDK.Rotator CamRootRotation, BmSDK.FName AnimName, BmSDK.Engine.AnimSet TheAnimSet)
    {
        if (__fn_PlayCameraAnim?.IsValid != true) __fn_PlayCameraAnim = this.FindFunction("PlayCameraAnim", true);
        var funcManaged = __fn_PlayCameraAnim;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CamRootLocation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CamRootRotation, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheAnimSet, paramsPtr + 36);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DestroyThrownBatarang;
    /// <summary>
    /// Function: DestroyThrownBatarang
    /// </summary>
    public unsafe virtual void DestroyThrownBatarang()
    {
        if (__fn_DestroyThrownBatarang?.IsValid != true) __fn_DestroyThrownBatarang = this.FindFunction("DestroyThrownBatarang", true);
        var funcManaged = __fn_DestroyThrownBatarang;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatarangHit;
    /// <summary>
    /// Function: BatarangHit
    /// </summary>
    public unsafe virtual void BatarangHit()
    {
        if (__fn_BatarangHit?.IsValid != true) __fn_BatarangHit = this.FindFunction("BatarangHit", true);
        var funcManaged = __fn_BatarangHit;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DestroyCinematicBatarang;
    /// <summary>
    /// Function: DestroyCinematicBatarang
    /// </summary>
    public unsafe virtual void DestroyCinematicBatarang()
    {
        if (__fn_DestroyCinematicBatarang?.IsValid != true) __fn_DestroyCinematicBatarang = this.FindFunction("DestroyCinematicBatarang", true);
        var funcManaged = __fn_DestroyCinematicBatarang;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DestroyDagger;
    /// <summary>
    /// Function: DestroyDagger
    /// </summary>
    public unsafe virtual void DestroyDagger()
    {
        if (__fn_DestroyDagger?.IsValid != true) __fn_DestroyDagger = this.FindFunction("DestroyDagger", true);
        var funcManaged = __fn_DestroyDagger;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InTheFace;
    /// <summary>
    /// Function: InTheFace
    /// </summary>
    public unsafe virtual void InTheFace()
    {
        if (__fn_InTheFace?.IsValid != true) __fn_InTheFace = this.FindFunction("InTheFace", true);
        var funcManaged = __fn_InTheFace;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinalSlowmo;
    /// <summary>
    /// Function: FinalSlowmo
    /// </summary>
    public unsafe virtual void FinalSlowmo()
    {
        if (__fn_FinalSlowmo?.IsValid != true) __fn_FinalSlowmo = this.FindFunction("FinalSlowmo", true);
        var funcManaged = __fn_FinalSlowmo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NormalSpeed;
    /// <summary>
    /// Function: NormalSpeed
    /// </summary>
    public unsafe virtual void NormalSpeed()
    {
        if (__fn_NormalSpeed?.IsValid != true) __fn_NormalSpeed = this.FindFunction("NormalSpeed", true);
        var funcManaged = __fn_NormalSpeed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SlowMo;
    /// <summary>
    /// Function: SlowMo
    /// </summary>
    public unsafe virtual void SlowMo()
    {
        if (__fn_SlowMo?.IsValid != true) __fn_SlowMo = this.FindFunction("SlowMo", true);
        var funcManaged = __fn_SlowMo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnDagger;
    /// <summary>
    /// Function: SpawnDagger
    /// </summary>
    public unsafe virtual void SpawnDagger()
    {
        if (__fn_SpawnDagger?.IsValid != true) __fn_SpawnDagger = this.FindFunction("SpawnDagger", true);
        var funcManaged = __fn_SpawnDagger;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpeechStart;
    /// <summary>
    /// Function: SpeechStart
    /// </summary>
    public unsafe virtual void SpeechStart()
    {
        if (__fn_SpeechStart?.IsValid != true) __fn_SpeechStart = this.FindFunction("SpeechStart", true);
        var funcManaged = __fn_SpeechStart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Killed;
    /// <summary>
    /// Function: Killed
    /// </summary>
    public unsafe virtual void Killed()
    {
        if (__fn_Killed?.IsValid != true) __fn_Killed = this.FindFunction("Killed", true);
        var funcManaged = __fn_Killed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: Talia
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnFriendly Talia
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnFriendly>(Ptr + 396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 396); }
    }

    /// <summary>
    /// ObjectProperty: Ras
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossRas Ras
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossRas>(Ptr + 400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 400); }
    }

    /// <summary>
    /// StructProperty: RasAnimID
    /// </summary>
    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId RasAnimID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 404);

    /// <summary>
    /// StructProperty: TranslationVelocity
    /// </summary>
    public unsafe ref System.Numerics.Vector3 TranslationVelocity
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 408);

    /// <summary>
    /// FloatProperty: YawVelocity
    /// </summary>
    public unsafe float YawVelocity
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 420); }
    }

    /// <summary>
    /// FloatProperty: DriftSpeed
    /// </summary>
    public unsafe float DriftSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 424); }
    }

    /// <summary>
    /// FloatProperty: LastFollow
    /// </summary>
    public unsafe float LastFollow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// FloatProperty: DistanceToMaintain
    /// </summary>
    public unsafe float DistanceToMaintain
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// FloatProperty: PauseTime
    /// </summary>
    public unsafe float PauseTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    /// <summary>
    /// FloatProperty: TimeTillTaunt
    /// </summary>
    public unsafe float TimeTillTaunt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// ObjectProperty: Dagger
    /// </summary>
    public unsafe BmSDK.BmScript.RBMWeaponRasDagger Dagger
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMWeaponRasDagger>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// ObjectProperty: DummyBackarang
    /// </summary>
    public unsafe BmSDK.BmScript.RBMCombatThrownObject_CinematicBatarang DummyBackarang
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMCombatThrownObject_CinematicBatarang>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// ComponentProperty: BackarangTrail
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent BackarangTrail
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// ObjectProperty: BackarangTemplate
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem BackarangTemplate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }
}
