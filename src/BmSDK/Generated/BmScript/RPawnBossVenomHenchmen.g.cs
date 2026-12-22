#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnBossVenomHenchmen<br/>
/// (size = 3888)
/// (flags = 10485814)
/// </summary>
public partial class RPawnBossVenomHenchmen : BmSDK.BmScript.RPawnBossVenom, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnBossVenomHenchmen", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnBossVenomHenchmen.
    /// </summary>
    public static RPawnBossVenomHenchmen DefaultObject => (RPawnBossVenomHenchmen)StaticClass().DefaultObject;

    internal RPawnBossVenomHenchmen() { }

    /// <summary>
    /// Constructs a new RPawnBossVenomHenchmen
    /// </summary>
    public RPawnBossVenomHenchmen(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnBossVenomHenchmen(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomHenchmen>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GetSuperStunHitReactionAnimset;
    /// <summary>
    /// Function: GetSuperStunHitReactionAnimset
    /// </summary>
    public unsafe override BmSDK.Engine.AnimSet GetSuperStunHitReactionAnimset()
    {
        if (__name_GetSuperStunHitReactionAnimset.Index == 0) __name_GetSuperStunHitReactionAnimset = new("GetSuperStunHitReactionAnimset");
        var funcManaged = this.FindFunction(__name_GetSuperStunHitReactionAnimset, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsVulnerableToExplosion;
    /// <summary>
    /// Function: IsVulnerableToExplosion
    /// </summary>
    public unsafe override bool IsVulnerableToExplosion()
    {
        if (__name_IsVulnerableToExplosion.Index == 0) __name_IsVulnerableToExplosion = new("IsVulnerableToExplosion");
        var funcManaged = this.FindFunction(__name_IsVulnerableToExplosion, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetThugThrowHitSoundCue;
    /// <summary>
    /// Function: GetThugThrowHitSoundCue
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetThugThrowHitSoundCue()
    {
        if (__name_GetThugThrowHitSoundCue.Index == 0) __name_GetThugThrowHitSoundCue = new("GetThugThrowHitSoundCue");
        var funcManaged = this.FindFunction(__name_GetThugThrowHitSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerThrowHitSoundCue;
    /// <summary>
    /// Function: GetPlayerThrowHitSoundCue
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetPlayerThrowHitSoundCue()
    {
        if (__name_GetPlayerThrowHitSoundCue.Index == 0) __name_GetPlayerThrowHitSoundCue = new("GetPlayerThrowHitSoundCue");
        var funcManaged = this.FindFunction(__name_GetPlayerThrowHitSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetThugChargedSoundCue;
    /// <summary>
    /// Function: GetThugChargedSoundCue
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetThugChargedSoundCue()
    {
        if (__name_GetThugChargedSoundCue.Index == 0) __name_GetThugChargedSoundCue = new("GetThugChargedSoundCue");
        var funcManaged = this.FindFunction(__name_GetThugChargedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerChargedSoundCue;
    /// <summary>
    /// Function: GetPlayerChargedSoundCue
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetPlayerChargedSoundCue()
    {
        if (__name_GetPlayerChargedSoundCue.Index == 0) __name_GetPlayerChargedSoundCue = new("GetPlayerChargedSoundCue");
        var funcManaged = this.FindFunction(__name_GetPlayerChargedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetThugPunchedSoundCue;
    /// <summary>
    /// Function: GetThugPunchedSoundCue
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetThugPunchedSoundCue()
    {
        if (__name_GetThugPunchedSoundCue.Index == 0) __name_GetThugPunchedSoundCue = new("GetThugPunchedSoundCue");
        var funcManaged = this.FindFunction(__name_GetThugPunchedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerPunchedSoundCue;
    /// <summary>
    /// Function: GetPlayerPunchedSoundCue
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetPlayerPunchedSoundCue()
    {
        if (__name_GetPlayerPunchedSoundCue.Index == 0) __name_GetPlayerPunchedSoundCue = new("GetPlayerPunchedSoundCue");
        var funcManaged = this.FindFunction(__name_GetPlayerPunchedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ChargedIntoWall;
    /// <summary>
    /// Function: ChargedIntoWall
    /// </summary>
    public unsafe override void ChargedIntoWall(bool bQuickBatarang)
    {
        if (__name_ChargedIntoWall.Index == 0) __name_ChargedIntoWall = new("ChargedIntoWall");
        var funcManaged = this.FindFunction(__name_ChargedIntoWall, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bQuickBatarang, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsHenchman;
    /// <summary>
    /// Function: IsHenchman
    /// </summary>
    public unsafe override bool IsHenchman()
    {
        if (__name_IsHenchman.Index == 0) __name_IsHenchman = new("IsHenchman");
        var funcManaged = this.FindFunction(__name_IsHenchman, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CreateBatmansVenomWeaponConfig;
    /// <summary>
    /// Function: CreateBatmansVenomWeaponConfig
    /// </summary>
    public unsafe override void CreateBatmansVenomWeaponConfig(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn)
    {
        if (__name_CreateBatmansVenomWeaponConfig.Index == 0) __name_CreateBatmansVenomWeaponConfig = new("CreateBatmansVenomWeaponConfig");
        var funcManaged = this.FindFunction(__name_CreateBatmansVenomWeaponConfig, false);
        byte* paramsPtr = stackalloc byte[4364];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetHeartBeatType;
    /// <summary>
    /// Function: GetHeartBeatType
    /// </summary>
    public unsafe override int GetHeartBeatType()
    {
        if (__name_GetHeartBeatType.Index == 0) __name_GetHeartBeatType = new("GetHeartBeatType");
        var funcManaged = this.FindFunction(__name_GetHeartBeatType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_PostBeginPlay;
    /// <summary>
    /// Function: PostBeginPlay
    /// </summary>
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: WallCollisionEffect
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem WallCollisionEffect
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3884); }
    }
}
