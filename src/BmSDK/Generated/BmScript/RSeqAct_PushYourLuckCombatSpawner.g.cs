#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RSeqAct_PushYourLuckCombatSpawner<br/>
/// (size = 440)
/// (flags = 8210)
/// </summary>
public partial class RSeqAct_PushYourLuckCombatSpawner : BmSDK.BmGame.RSeqAct_HeadToHeadCombatSpawnerBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSeqAct_PushYourLuckCombatSpawner", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_PushYourLuckCombatSpawner.
    /// </summary>
    public static RSeqAct_PushYourLuckCombatSpawner DefaultObject => (RSeqAct_PushYourLuckCombatSpawner)StaticClass().DefaultObject;

    internal RSeqAct_PushYourLuckCombatSpawner() { }

    /// <summary>
    /// Constructs a new RSeqAct_PushYourLuckCombatSpawner
    /// </summary>
    public RSeqAct_PushYourLuckCombatSpawner(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_PushYourLuckCombatSpawner Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_PushYourLuckCombatSpawner(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_PushYourLuckCombatSpawner>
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

    private static BmSDK.Function __fn_StopFighting;
    /// <summary>
    /// Function: StopFighting
    /// </summary>
    public unsafe virtual void StopFighting()
    {
        if (__fn_StopFighting?.IsValid != true) __fn_StopFighting = this.FindFunction("StopFighting", true);
        var funcManaged = __fn_StopFighting;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Fight;
    /// <summary>
    /// Function: Fight
    /// </summary>
    public unsafe virtual void Fight()
    {
        if (__fn_Fight?.IsValid != true) __fn_Fight = this.FindFunction("Fight", true);
        var funcManaged = __fn_Fight;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddBonusScore;
    /// <summary>
    /// Function: AddBonusScore
    /// </summary>
    public unsafe virtual void AddBonusScore(int bonus_score)
    {
        if (__fn_AddBonusScore?.IsValid != true) __fn_AddBonusScore = this.FindFunction("AddBonusScore", true);
        var funcManaged = __fn_AddBonusScore;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bonus_score, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddBonusTime;
    /// <summary>
    /// Function: AddBonusTime
    /// </summary>
    public unsafe virtual void AddBonusTime(float Bonus_Time)
    {
        if (__fn_AddBonusTime?.IsValid != true) __fn_AddBonusTime = this.FindFunction("AddBonusTime", true);
        var funcManaged = __fn_AddBonusTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Bonus_Time, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AutoSpawnEnemy;
    /// <summary>
    /// Function: AutoSpawnEnemy
    /// </summary>
    public unsafe virtual bool AutoSpawnEnemy()
    {
        if (__fn_AutoSpawnEnemy?.IsValid != true) __fn_AutoSpawnEnemy = this.FindFunction("AutoSpawnEnemy", true);
        var funcManaged = __fn_AutoSpawnEnemy;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SpawnInitialEnemies;
    /// <summary>
    /// Function: SpawnInitialEnemies
    /// </summary>
    public unsafe virtual void SpawnInitialEnemies()
    {
        if (__fn_SpawnInitialEnemies?.IsValid != true) __fn_SpawnInitialEnemies = this.FindFunction("SpawnInitialEnemies", true);
        var funcManaged = __fn_SpawnInitialEnemies;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AcquirePlayer;
    /// <summary>
    /// Function: AcquirePlayer
    /// </summary>
    public unsafe virtual void AcquirePlayer()
    {
        if (__fn_AcquirePlayer?.IsValid != true) __fn_AcquirePlayer = this.FindFunction("AcquirePlayer", true);
        var funcManaged = __fn_AcquirePlayer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetRandomCharacterClass;
    /// <summary>
    /// Function: GetRandomCharacterClass
    /// </summary>
    public unsafe virtual BmSDK.Class GetRandomCharacterClass(BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.MySpawnTypes spawn_feature)
    {
        if (__fn_GetRandomCharacterClass?.IsValid != true) __fn_GetRandomCharacterClass = this.FindFunction("GetRandomCharacterClass", true);
        var funcManaged = __fn_GetRandomCharacterClass;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(spawn_feature, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_SpawnEnemy;
    /// <summary>
    /// Function: SpawnEnemy
    /// </summary>
    public unsafe virtual void SpawnEnemy(BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.MySpawnTypes spawn_feature, BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.MySpawnTypes optional_weapon, BmSDK.Engine.Actor EnemySpawnPoint)
    {
        if (__fn_SpawnEnemy?.IsValid != true) __fn_SpawnEnemy = this.FindFunction("SpawnEnemy", true);
        var funcManaged = __fn_SpawnEnemy;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(spawn_feature, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(optional_weapon, paramsPtr + 1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EnemySpawnPoint, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetScoreForSpawnPoint;
    /// <summary>
    /// Function: GetScoreForSpawnPoint
    /// </summary>
    public unsafe virtual float GetScoreForSpawnPoint(BmSDK.Engine.Actor TestPoint, BmSDK.BmGame.RPawnPlayerCombat Batman)
    {
        if (__fn_GetScoreForSpawnPoint?.IsValid != true) __fn_GetScoreForSpawnPoint = this.FindFunction("GetScoreForSpawnPoint", true);
        var funcManaged = __fn_GetScoreForSpawnPoint;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Batman, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetRandomSpawnPoint;
    /// <summary>
    /// Function: GetRandomSpawnPoint
    /// </summary>
    public unsafe virtual BmSDK.Engine.Actor GetRandomSpawnPoint()
    {
        if (__fn_GetRandomSpawnPoint?.IsValid != true) __fn_GetRandomSpawnPoint = this.FindFunction("GetRandomSpawnPoint", true);
        var funcManaged = __fn_GetRandomSpawnPoint;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SpawnFeature;
    /// <summary>
    /// Function: SpawnFeature
    /// </summary>
    public unsafe virtual void SpawnFeature(BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.MySpawnTypes spawn_feature, BmSDK.Engine.Actor OptionalSpawnPoint)
    {
        if (__fn_SpawnFeature?.IsValid != true) __fn_SpawnFeature = this.FindFunction("SpawnFeature", true);
        var funcManaged = __fn_SpawnFeature;
        byte* paramsPtr = stackalloc byte[17];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(spawn_feature, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OptionalSpawnPoint, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsActiveOrDead;
    /// <summary>
    /// Function: IsActiveOrDead
    /// </summary>
    public unsafe virtual bool IsActiveOrDead(BmSDK.BmGame.RPawn test_pawn)
    {
        if (__fn_IsActiveOrDead?.IsValid != true) __fn_IsActiveOrDead = this.FindFunction("IsActiveOrDead", true);
        var funcManaged = __fn_IsActiveOrDead;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(test_pawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ClearDeadPawns;
    /// <summary>
    /// Function: ClearDeadPawns
    /// </summary>
    public unsafe virtual void ClearDeadPawns()
    {
        if (__fn_ClearDeadPawns?.IsValid != true) __fn_ClearDeadPawns = this.FindFunction("ClearDeadPawns", true);
        var funcManaged = __fn_ClearDeadPawns;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsOffScreen;
    /// <summary>
    /// Function: IsOffScreen
    /// </summary>
    public unsafe virtual bool IsOffScreen(BmSDK.BmGame.RPawn Pawn)
    {
        if (__fn_IsOffScreen?.IsValid != true) __fn_IsOffScreen = this.FindFunction("IsOffScreen", true);
        var funcManaged = __fn_IsOffScreen;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckForDeadPawns;
    /// <summary>
    /// Function: CheckForDeadPawns
    /// </summary>
    public unsafe virtual void CheckForDeadPawns()
    {
        if (__fn_CheckForDeadPawns?.IsValid != true) __fn_CheckForDeadPawns = this.FindFunction("CheckForDeadPawns", true);
        var funcManaged = __fn_CheckForDeadPawns;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddDeadPawnToList;
    /// <summary>
    /// Function: AddDeadPawnToList
    /// </summary>
    public unsafe virtual void AddDeadPawnToList(BmSDK.BmGame.RPawn NewDeadPawn)
    {
        if (__fn_AddDeadPawnToList?.IsValid != true) __fn_AddDeadPawnToList = this.FindFunction("AddDeadPawnToList", true);
        var funcManaged = __fn_AddDeadPawnToList;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewDeadPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetVillainType;
    /// <summary>
    /// Function: GetVillainType
    /// </summary>
    public unsafe virtual int GetVillainType(BmSDK.BmGame.RPawn the_villain)
    {
        if (__fn_GetVillainType?.IsValid != true) __fn_GetVillainType = this.FindFunction("GetVillainType", true);
        var funcManaged = __fn_GetVillainType;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_villain, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckForExternalSpawns;
    /// <summary>
    /// Function: CheckForExternalSpawns
    /// </summary>
    public unsafe virtual void CheckForExternalSpawns()
    {
        if (__fn_CheckForExternalSpawns?.IsValid != true) __fn_CheckForExternalSpawns = this.FindFunction("CheckForExternalSpawns", true);
        var funcManaged = __fn_CheckForExternalSpawns;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayerTakesDamage;
    /// <summary>
    /// Function: PlayerTakesDamage
    /// </summary>
    public unsafe override void PlayerTakesDamage()
    {
        if (__name_PlayerTakesDamage.Index == 0) __name_PlayerTakesDamage = new("PlayerTakesDamage");
        var funcManaged = this.FindFunction(__name_PlayerTakesDamage, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshEnemyTotals;
    /// <summary>
    /// Function: RefreshEnemyTotals
    /// </summary>
    public unsafe virtual void RefreshEnemyTotals()
    {
        if (__fn_RefreshEnemyTotals?.IsValid != true) __fn_RefreshEnemyTotals = this.FindFunction("RefreshEnemyTotals", true);
        var funcManaged = __fn_RefreshEnemyTotals;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshWeaponTotals;
    /// <summary>
    /// Function: RefreshWeaponTotals
    /// </summary>
    public unsafe virtual void RefreshWeaponTotals()
    {
        if (__fn_RefreshWeaponTotals?.IsValid != true) __fn_RefreshWeaponTotals = this.FindFunction("RefreshWeaponTotals", true);
        var funcManaged = __fn_RefreshWeaponTotals;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BankGaugePoints;
    /// <summary>
    /// Function: BankGaugePoints
    /// </summary>
    public unsafe virtual void BankGaugePoints(bool ScoreBonusPoints = default)
    {
        if (__fn_BankGaugePoints?.IsValid != true) __fn_BankGaugePoints = this.FindFunction("BankGaugePoints", true);
        var funcManaged = __fn_BankGaugePoints;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScoreBonusPoints, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGaugeValue;
    /// <summary>
    /// Function: SetGaugeValue
    /// </summary>
    public unsafe virtual void SetGaugeValue(int new_value)
    {
        if (__fn_SetGaugeValue?.IsValid != true) __fn_SetGaugeValue = this.FindFunction("SetGaugeValue", true);
        var funcManaged = __fn_SetGaugeValue;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGaugeLevel;
    /// <summary>
    /// Function: SetGaugeLevel
    /// </summary>
    public unsafe virtual void SetGaugeLevel(int new_level)
    {
        if (__fn_SetGaugeLevel?.IsValid != true) __fn_SetGaugeLevel = this.FindFunction("SetGaugeLevel", true);
        var funcManaged = __fn_SetGaugeLevel;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_level, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TauntJoker;
    /// <summary>
    /// Function: TauntJoker
    /// </summary>
    public unsafe virtual void TauntJoker()
    {
        if (__fn_TauntJoker?.IsValid != true) __fn_TauntJoker = this.FindFunction("TauntJoker", true);
        var funcManaged = __fn_TauntJoker;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideEveryone;
    /// <summary>
    /// Function: HideEveryone
    /// </summary>
    public unsafe virtual void HideEveryone()
    {
        if (__fn_HideEveryone?.IsValid != true) __fn_HideEveryone = this.FindFunction("HideEveryone", true);
        var funcManaged = __fn_HideEveryone;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CompareToTimeStamp;
    /// <summary>
    /// Function: CompareToTimeStamp
    /// </summary>
    public unsafe virtual bool CompareToTimeStamp(float time_stamp, float test_latency)
    {
        if (__fn_CompareToTimeStamp?.IsValid != true) __fn_CompareToTimeStamp = this.FindFunction("CompareToTimeStamp", true);
        var funcManaged = __fn_CompareToTimeStamp;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(time_stamp, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(test_latency, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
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

    private static BmSDK.Function __fn_PlayHudSound;
    /// <summary>
    /// Function: PlayHudSound
    /// </summary>
    public unsafe virtual void PlayHudSound(BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.PYL_HudSounds sound_to_play)
    {
        if (__fn_PlayHudSound?.IsValid != true) __fn_PlayHudSound = this.FindFunction("PlayHudSound", true);
        var funcManaged = __fn_PlayHudSound;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(sound_to_play, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitialiseEverything;
    /// <summary>
    /// Function: InitialiseEverything
    /// </summary>
    public unsafe virtual void InitialiseEverything()
    {
        if (__fn_InitialiseEverything?.IsValid != true) __fn_InitialiseEverything = this.FindFunction("InitialiseEverything", true);
        var funcManaged = __fn_InitialiseEverything;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Struct: FLevelInfo
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 100)]
    public partial record struct FLevelInfo
    {
        /// <summary>
        /// StrProperty: LevelTitle
        /// </summary>
        public unsafe BmSDK.FString LevelTitle
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// IntProperty: HitsRequiredForNextLevel
        /// </summary>
        public unsafe int HitsRequiredForNextLevel
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// IntProperty: GainPointsWhenBanked
        /// </summary>
        public unsafe int GainPointsWhenBanked
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        /// <summary>
        /// FloatProperty: GainTimeWhenBanked
        /// </summary>
        public unsafe float GainTimeWhenBanked
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        /// <summary>
        /// IntProperty: ActiveKnives
        /// </summary>
        public unsafe int ActiveKnives
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        /// <summary>
        /// IntProperty: ActiveGuns
        /// </summary>
        public unsafe int ActiveGuns
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        /// <summary>
        /// IntProperty: ActiveShields
        /// </summary>
        public unsafe int ActiveShields
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        /// <summary>
        /// IntProperty: ActiveStunsticks
        /// </summary>
        public unsafe int ActiveStunsticks
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        /// <summary>
        /// IntProperty: ActivePipes
        /// </summary>
        public unsafe int ActivePipes
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        /// <summary>
        /// IntProperty: NumNinjas
        /// </summary>
        public unsafe int NumNinjas
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        /// <summary>
        /// IntProperty: NumLunatics
        /// </summary>
        public unsafe int NumLunatics
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        /// <summary>
        /// IntProperty: NumEnemiesActiveMin
        /// </summary>
        public unsafe int NumEnemiesActiveMin
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }; }
        }

        /// <summary>
        /// IntProperty: NumEnemiesActiveMax
        /// </summary>
        public unsafe int NumEnemiesActiveMax
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }; }
        }

        /// <summary>
        /// IntProperty: EveryNthThugIsArmoured
        /// </summary>
        public unsafe int EveryNthThugIsArmoured
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }; }
        }

        /// <summary>
        /// FloatProperty: EnemyDifficultyLevel
        /// </summary>
        public unsafe float EnemyDifficultyLevel
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 64); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }; }
        }

        /// <summary>
        /// BoolProperty: SpawnTitan
        /// </summary>
        public unsafe bool SpawnTitan
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 68) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 68); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 68); }; }
        }

        /// <summary>
        /// BoolProperty: SpawnLieutenant
        /// </summary>
        public unsafe bool SpawnLieutenant
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 68) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 68); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 68); }; }
        }

        /// <summary>
        /// ArrayProperty: RandomThugCharacterClasses
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Class> RandomThugCharacterClasses
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 72); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }; }
        }

        /// <summary>
        /// ArrayProperty: ArmouredThugCharacterClasses
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Class> ArmouredThugCharacterClasses
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 84); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }; }
        }

        /// <summary>
        /// FloatProperty: TimeBonusDecayWhenBanked
        /// </summary>
        public unsafe float TimeBonusDecayWhenBanked
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 96); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }; }
        }
    }

    /// <summary>
    /// Enum: MySpawnTypes
    /// </summary>
    public enum MySpawnTypes : byte
    {
        MST_Thug = 0,
        MST_ThugArmoured = 1,
        MST_Ninja = 2,
        MST_Lunatic = 3,
        MST_Titan = 4,
        MST_Lieutenant = 5,
        MST_Gun = 6,
        MST_Pipe = 7,
        MST_Shield = 8,
        MST_Knife = 9,
        MST_StunStick = 10,
        MST_Joker = 11,
        MST_MAX = 12,
    }

    /// <summary>
    /// Enum: PYL_Output
    /// </summary>
    public enum PYL_Output : byte
    {
        PYL_GameOver = 0,
        PYL_SpawnGun = 1,
        PYL_SpawnPipe = 2,
        PYL_SpawnShield = 3,
        PYL_SpawnKnife = 4,
        PYL_SpawnStunStick = 5,
        PYL_SpawnNinja = 6,
        PYL_SpawnLunatic = 7,
        PYL_SpawnTitan = 8,
        PYL_SpawnLieutenant = 9,
        PYL_SpawnJoker = 10,
        PYL_4MinutesLeft = 11,
        PYL_3MinutesLeft = 12,
        PYL_2MinutesLeft = 13,
        PYL_1MinutesLeft = 14,
        PYL_Spawn2Ninjas = 15,
        PYL_Spawn3Ninjas = 16,
        PYL_MaxGaugeAutoBank = 17,
        PYL_PlayerBanks = 18,
        PYL_GaugeResetByInjury = 19,
        PYL_MAX = 20,
    }

    /// <summary>
    /// Enum: PYL_HudSounds
    /// </summary>
    public enum PYL_HudSounds : byte
    {
        PHS_CounterChange = 0,
        PHS_Bank = 1,
        PHS_LevelUp = 2,
        PHS_GaugeEmptied = 3,
        PHS_AutoBank = 4,
        PHS_MAX = 5,
    }

    /// <summary>
    /// ArrayProperty: SpawnPoints
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> SpawnPoints
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    /// <summary>
    /// ArrayProperty: InitialSpawnPoints
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> InitialSpawnPoints
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    /// <summary>
    /// IntProperty: LastSpawnPointUsed
    /// </summary>
    public unsafe int LastSpawnPointUsed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }

    /// <summary>
    /// ObjectProperty: Joker
    /// </summary>
    public unsafe BmSDK.BmGame.RPawn Joker
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawn>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// BoolProperty: JokerHasBeenTaunted
    /// </summary>
    public unsafe bool JokerHasBeenTaunted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: JokerHasBeenSpawned
    /// </summary>
    public unsafe bool JokerHasBeenSpawned
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bHasInitialised
    /// </summary>
    public unsafe bool bHasInitialised
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bHasBegun
    /// </summary>
    public unsafe bool bHasBegun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bIsOver
    /// </summary>
    public unsafe bool bIsOver
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bTitanSpawnedSinceLevelChange
    /// </summary>
    public unsafe bool bTitanSpawnedSinceLevelChange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bLieutenantSpawnedSinceLevelChange
    /// </summary>
    public unsafe bool bLieutenantSpawnedSinceLevelChange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bNinjaSpawnedSinceLevelChange
    /// </summary>
    public unsafe bool bNinjaSpawnedSinceLevelChange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: bNoMoreSpawnsUntilDeathOrLevelChange
    /// </summary>
    public unsafe bool bNoMoreSpawnsUntilDeathOrLevelChange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// BoolProperty: SpawnThugsBehindCamera
    /// </summary>
    public unsafe bool SpawnThugsBehindCamera
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 260); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 260); }
    }

    /// <summary>
    /// ArrayProperty: ActivePawnList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RPawn> ActivePawnList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPawn>>(Ptr + 264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 264); }
    }

    /// <summary>
    /// ArrayProperty: DeadPawnList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RPawn> DeadPawnList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPawn>>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    /// <summary>
    /// ArrayProperty: ActiveSpawnTypes
    /// </summary>
    public unsafe BmSDK.TArray<int> ActiveSpawnTypes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 288); }
    }

    /// <summary>
    /// IntProperty: NumExternalSpawnsWeAreWaitingFor
    /// </summary>
    public unsafe int NumExternalSpawnsWeAreWaitingFor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 300); }
    }

    /// <summary>
    /// FloatProperty: fTimeStampLastCheckedForExternalSpawns
    /// </summary>
    public unsafe float fTimeStampLastCheckedForExternalSpawns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 304); }
    }

    /// <summary>
    /// FloatProperty: fTimeStampLastCheckedForDeadPawns
    /// </summary>
    public unsafe float fTimeStampLastCheckedForDeadPawns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 308); }
    }

    /// <summary>
    /// FloatProperty: fTimeStampWhenAllowNextGrandEntrance
    /// </summary>
    public unsafe float fTimeStampWhenAllowNextGrandEntrance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }

    /// <summary>
    /// FloatProperty: fTimeStampWhenAllowNextThugSpawn
    /// </summary>
    public unsafe float fTimeStampWhenAllowNextThugSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }

    /// <summary>
    /// FloatProperty: fTimeStampWhenAllowNextWeaponActivation
    /// </summary>
    public unsafe float fTimeStampWhenAllowNextWeaponActivation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 320); }
    }

    /// <summary>
    /// FloatProperty: fMinWaitAfterGrandEntranceSpawn
    /// </summary>
    public unsafe float fMinWaitAfterGrandEntranceSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 324); }
    }

    /// <summary>
    /// FloatProperty: fMinWaitAfterJokerSpawn
    /// </summary>
    public unsafe float fMinWaitAfterJokerSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 328); }
    }

    /// <summary>
    /// FloatProperty: fMinWaitAfterWeaponActivated
    /// </summary>
    public unsafe float fMinWaitAfterWeaponActivated
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 332); }
    }

    /// <summary>
    /// FloatProperty: fMinWaitAfterBasicThugSpawn
    /// </summary>
    public unsafe float fMinWaitAfterBasicThugSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 336); }
    }

    /// <summary>
    /// IntProperty: CurrentGaugeValue
    /// </summary>
    public unsafe int CurrentGaugeValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 340); }
    }

    /// <summary>
    /// IntProperty: CurrentGaugeLevel
    /// </summary>
    public unsafe int CurrentGaugeLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 344); }
    }

    /// <summary>
    /// FloatProperty: ProportionOfGaugeLostWhenHit
    /// </summary>
    public unsafe float ProportionOfGaugeLostWhenHit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 348); }
    }

    /// <summary>
    /// FloatProperty: PointsAndTimeMultiplierForMaxGauge
    /// </summary>
    public unsafe float PointsAndTimeMultiplierForMaxGauge
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 352); }
    }

    /// <summary>
    /// IntProperty: MaxPawnsOnScreen
    /// </summary>
    public unsafe int MaxPawnsOnScreen
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 356); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 356); }
    }

    /// <summary>
    /// IntProperty: MaxPawnsOnScreenAbsoluteLimit
    /// </summary>
    public unsafe int MaxPawnsOnScreenAbsoluteLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 360); }
    }

    /// <summary>
    /// ObjectProperty: RPCC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerControllerCombat RPCC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerControllerCombat>(Ptr + 364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 364); }
    }

    /// <summary>
    /// IntProperty: iArmouredThugCounter
    /// </summary>
    public unsafe int iArmouredThugCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 368); }
    }

    /// <summary>
    /// IntProperty: PlayerComboLastFrame
    /// </summary>
    public unsafe int PlayerComboLastFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 372); }
    }

    /// <summary>
    /// IntProperty: TimeRemainingOutputLevel
    /// </summary>
    public unsafe int TimeRemainingOutputLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 376); }
    }

    /// <summary>
    /// ArrayProperty: HudSounds
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.AkEvent> HudSounds
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.AkEvent>>(Ptr + 380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 380); }
    }

    /// <summary>
    /// ArrayProperty: PushYourLuckLevels
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.FLevelInfo> PushYourLuckLevels
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RSeqAct_PushYourLuckCombatSpawner.FLevelInfo>>(Ptr + 392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 392); }
    }

    /// <summary>
    /// ArrayProperty: AssociatedWeapons
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> AssociatedWeapons
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 404); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 404); }
    }

    /// <summary>
    /// ArrayProperty: AssociatedPawnClass
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> AssociatedPawnClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 416); }
    }

    /// <summary>
    /// FloatProperty: SpawnRadiusMin
    /// </summary>
    public unsafe float SpawnRadiusMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// FloatProperty: SpawnRadiusPreferred
    /// </summary>
    public unsafe float SpawnRadiusPreferred
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// ObjectProperty: Stats
    /// </summary>
    public unsafe BmSDK.BmScript.RSeqAct_PYLCStats Stats
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RSeqAct_PYLCStats>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }
}
