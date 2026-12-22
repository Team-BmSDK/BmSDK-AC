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
        var funcManaged = this.FindFunction(ref __name_GetSuperStunHitReactionAnimset, "GetSuperStunHitReactionAnimset", false);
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
        var funcManaged = this.FindFunction(ref __name_IsVulnerableToExplosion, "IsVulnerableToExplosion", false);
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
        var funcManaged = this.FindFunction(ref __name_GetThugThrowHitSoundCue, "GetThugThrowHitSoundCue", false);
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
        var funcManaged = this.FindFunction(ref __name_GetPlayerThrowHitSoundCue, "GetPlayerThrowHitSoundCue", false);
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
        var funcManaged = this.FindFunction(ref __name_GetThugChargedSoundCue, "GetThugChargedSoundCue", false);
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
        var funcManaged = this.FindFunction(ref __name_GetPlayerChargedSoundCue, "GetPlayerChargedSoundCue", false);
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
        var funcManaged = this.FindFunction(ref __name_GetThugPunchedSoundCue, "GetThugPunchedSoundCue", false);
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
        var funcManaged = this.FindFunction(ref __name_GetPlayerPunchedSoundCue, "GetPlayerPunchedSoundCue", false);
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
        var funcManaged = this.FindFunction(ref __name_ChargedIntoWall, "ChargedIntoWall", false);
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
        var funcManaged = this.FindFunction(ref __name_IsHenchman, "IsHenchman", false);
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
        var funcManaged = this.FindFunction(ref __name_CreateBatmansVenomWeaponConfig, "CreateBatmansVenomWeaponConfig", false);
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
        var funcManaged = this.FindFunction(ref __name_GetHeartBeatType, "GetHeartBeatType", false);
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
        var funcManaged = this.FindFunction(ref __name_PostBeginPlay, "PostBeginPlay", false);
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
