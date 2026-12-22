#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RExperienceSystem<br/>
/// (size = 496)
/// (flags = 8388626)
/// </summary>
public partial class RExperienceSystem : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RExperienceSystem", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RExperienceSystem.
    /// </summary>
    public static RExperienceSystem DefaultObject => (RExperienceSystem)StaticClass().DefaultObject;

    internal RExperienceSystem() { }

    /// <summary>
    /// Constructs a new RExperienceSystem
    /// </summary>
    public RExperienceSystem(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RExperienceSystem(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RExperienceSystem>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_HideXPBar;
    /// <summary>
    /// Function: HideXPBar
    /// </summary>
    public unsafe virtual void HideXPBar()
    {
        if (__fn_HideXPBar?.IsValid != true) __fn_HideXPBar = this.FindFunction("HideXPBar", true);
        var funcManaged = __fn_HideXPBar;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowXPBar;
    /// <summary>
    /// Function: ShowXPBar
    /// </summary>
    public unsafe virtual void ShowXPBar()
    {
        if (__fn_ShowXPBar?.IsValid != true) __fn_ShowXPBar = this.FindFunction("ShowXPBar", true);
        var funcManaged = __fn_ShowXPBar;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpentXP;
    /// <summary>
    /// Function: SpentXP
    /// </summary>
    public unsafe virtual void SpentXP()
    {
        if (__fn_SpentXP?.IsValid != true) __fn_SpentXP = this.FindFunction("SpentXP", true);
        var funcManaged = __fn_SpentXP;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowXPCutscene;
    /// <summary>
    /// Function: AllowXPCutscene
    /// </summary>
    public unsafe virtual void AllowXPCutscene()
    {
        if (__fn_AllowXPCutscene?.IsValid != true) __fn_AllowXPCutscene = this.FindFunction("AllowXPCutscene", true);
        var funcManaged = __fn_AllowXPCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SuppressXPCutscene;
    /// <summary>
    /// Function: SuppressXPCutscene
    /// </summary>
    public unsafe virtual void SuppressXPCutscene()
    {
        if (__fn_SuppressXPCutscene?.IsValid != true) __fn_SuppressXPCutscene = this.FindFunction("SuppressXPCutscene", true);
        var funcManaged = __fn_SuppressXPCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetActualXPBar;
    /// <summary>
    /// Function: SetActualXPBar
    /// </summary>
    public unsafe virtual void SetActualXPBar(int NewValue)
    {
        if (__fn_SetActualXPBar?.IsValid != true) __fn_SetActualXPBar = this.FindFunction("SetActualXPBar", true);
        var funcManaged = __fn_SetActualXPBar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewValue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearActualXPBar;
    /// <summary>
    /// Function: ClearActualXPBar
    /// </summary>
    public unsafe virtual void ClearActualXPBar()
    {
        if (__fn_ClearActualXPBar?.IsValid != true) __fn_ClearActualXPBar = this.FindFunction("ClearActualXPBar", true);
        var funcManaged = __fn_ClearActualXPBar;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetFadedXPBar;
    /// <summary>
    /// Function: SetFadedXPBar
    /// </summary>
    public unsafe virtual void SetFadedXPBar(int NewValue)
    {
        if (__fn_SetFadedXPBar?.IsValid != true) __fn_SetFadedXPBar = this.FindFunction("SetFadedXPBar", true);
        var funcManaged = __fn_SetFadedXPBar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewValue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndLevelUp;
    /// <summary>
    /// Function: EndLevelUp
    /// </summary>
    public unsafe virtual void EndLevelUp()
    {
        if (__fn_EndLevelUp?.IsValid != true) __fn_EndLevelUp = this.FindFunction("EndLevelUp", true);
        var funcManaged = __fn_EndLevelUp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LevelUp;
    /// <summary>
    /// Function: LevelUp
    /// </summary>
    public unsafe virtual void LevelUp()
    {
        if (__fn_LevelUp?.IsValid != true) __fn_LevelUp = this.FindFunction("LevelUp", true);
        var funcManaged = __fn_LevelUp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckXPAfterLoad;
    /// <summary>
    /// Function: CheckXPAfterLoad
    /// </summary>
    public unsafe virtual void CheckXPAfterLoad()
    {
        if (__fn_CheckXPAfterLoad?.IsValid != true) __fn_CheckXPAfterLoad = this.FindFunction("CheckXPAfterLoad", true);
        var funcManaged = __fn_CheckXPAfterLoad;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndUnbankedXP;
    /// <summary>
    /// Function: EndUnbankedXP
    /// </summary>
    public unsafe virtual void EndUnbankedXP()
    {
        if (__fn_EndUnbankedXP?.IsValid != true) __fn_EndUnbankedXP = this.FindFunction("EndUnbankedXP", true);
        var funcManaged = __fn_EndUnbankedXP;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BankXP;
    /// <summary>
    /// Function: BankXP
    /// </summary>
    public unsafe virtual void BankXP(bool bForSave = default)
    {
        if (__fn_BankXP?.IsValid != true) __fn_BankXP = this.FindFunction("BankXP", true);
        var funcManaged = __fn_BankXP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForSave, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FlushPendingLevelUp;
    /// <summary>
    /// Function: FlushPendingLevelUp
    /// </summary>
    public unsafe virtual void FlushPendingLevelUp()
    {
        if (__name_FlushPendingLevelUp.Index == 0) __name_FlushPendingLevelUp = new("FlushPendingLevelUp");
        var funcManaged = this.FindFunction(__name_FlushPendingLevelUp, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BankIfRoomClear;
    /// <summary>
    /// Function: BankIfRoomClear
    /// </summary>
    public unsafe virtual void BankIfRoomClear()
    {
        if (__fn_BankIfRoomClear?.IsValid != true) __fn_BankIfRoomClear = this.FindFunction("BankIfRoomClear", true);
        var funcManaged = __fn_BankIfRoomClear;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceBankIfRoomClear;
    /// <summary>
    /// Function: ForceBankIfRoomClear
    /// </summary>
    public unsafe virtual void ForceBankIfRoomClear()
    {
        if (__fn_ForceBankIfRoomClear?.IsValid != true) __fn_ForceBankIfRoomClear = this.FindFunction("ForceBankIfRoomClear", true);
        var funcManaged = __fn_ForceBankIfRoomClear;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddUnbankedXP;
    /// <summary>
    /// Function: AddUnbankedXP
    /// </summary>
    public unsafe virtual void AddUnbankedXP(int XPAwarded, bool bTeeth)
    {
        if (__fn_AddUnbankedXP?.IsValid != true) __fn_AddUnbankedXP = this.FindFunction("AddUnbankedXP", true);
        var funcManaged = __fn_AddUnbankedXP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAwarded, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTeeth, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnXPSequence;
    /// <summary>
    /// Function: SpawnXPSequence
    /// </summary>
    public unsafe virtual void SpawnXPSequence(int XPAwarded, BmSDK.Engine.Actor XPTarget, BmSDK.BmGame.RGameInfo.EGameAction Type, float BatMultiplier = default)
    {
        if (__fn_SpawnXPSequence?.IsValid != true) __fn_SpawnXPSequence = this.FindFunction("SpawnXPSequence", true);
        var funcManaged = __fn_SpawnXPSequence;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAwarded, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatMultiplier, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowXPBarForUnbanked;
    /// <summary>
    /// Function: ShowXPBarForUnbanked
    /// </summary>
    public unsafe virtual void ShowXPBarForUnbanked()
    {
        if (__fn_ShowXPBarForUnbanked?.IsValid != true) __fn_ShowXPBarForUnbanked = this.FindFunction("ShowXPBarForUnbanked", true);
        var funcManaged = __fn_ShowXPBarForUnbanked;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddCombatXPBonus;
    /// <summary>
    /// Function: AddCombatXPBonus
    /// </summary>
    public unsafe virtual void AddCombatXPBonus(int MaxCombo, int MaxVariation, int MaxGadgetVariation, int IntimidationTakedowns, int PredatorVariation)
    {
        if (__fn_AddCombatXPBonus?.IsValid != true) __fn_AddCombatXPBonus = this.FindFunction("AddCombatXPBonus", true);
        var funcManaged = __fn_AddCombatXPBonus;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxCombo, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxVariation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxGadgetVariation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IntimidationTakedowns, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PredatorVariation, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterCombatKO;
    /// <summary>
    /// Function: RegisterCombatKO
    /// </summary>
    public unsafe virtual void RegisterCombatKO(BmSDK.BmGame.RGameInfo.EGameAction Type, BmSDK.Engine.Actor XPTarget, int XPAmount)
    {
        if (__fn_RegisterCombatKO?.IsValid != true) __fn_RegisterCombatKO = this.FindFunction("RegisterCombatKO", true);
        var funcManaged = __fn_RegisterCombatKO;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAmount, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterSpecialAction;
    /// <summary>
    /// Function: RegisterSpecialAction
    /// </summary>
    public unsafe virtual void RegisterSpecialAction(BmSDK.BmGame.RGameInfo.EGameAction Type, BmSDK.Engine.Actor XPTarget, int XPAmount = default)
    {
        if (__fn_RegisterSpecialAction?.IsValid != true) __fn_RegisterSpecialAction = this.FindFunction("RegisterSpecialAction", true);
        var funcManaged = __fn_RegisterSpecialAction;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAmount, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterRepeatedAction;
    /// <summary>
    /// Function: RegisterRepeatedAction
    /// </summary>
    public unsafe virtual void RegisterRepeatedAction(BmSDK.BmGame.RGameInfo.EGameAction Type, BmSDK.Engine.Actor XPTarget, int XPAmount = default)
    {
        if (__fn_RegisterRepeatedAction?.IsValid != true) __fn_RegisterRepeatedAction = this.FindFunction("RegisterRepeatedAction", true);
        var funcManaged = __fn_RegisterRepeatedAction;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAmount, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterTakedown;
    /// <summary>
    /// Function: RegisterTakedown
    /// </summary>
    public unsafe virtual void RegisterTakedown(BmSDK.BmGame.RGameInfo.EGameAction Type, BmSDK.Engine.Actor XPTarget, int XPAmount)
    {
        if (__fn_RegisterTakedown?.IsValid != true) __fn_RegisterTakedown = this.FindFunction("RegisterTakedown", true);
        var funcManaged = __fn_RegisterTakedown;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAmount, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldAwardCombatXP;
    /// <summary>
    /// Function: ShouldAwardCombatXP
    /// </summary>
    public unsafe virtual bool ShouldAwardCombatXP()
    {
        if (__fn_ShouldAwardCombatXP?.IsValid != true) __fn_ShouldAwardCombatXP = this.FindFunction("ShouldAwardCombatXP", true);
        var funcManaged = __fn_ShouldAwardCombatXP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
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
    /// ObjectProperty: RPC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController RPC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// ObjectProperty: PData
    /// </summary>
    public unsafe BmSDK.BmGame.RPersistentData PData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// ObjectProperty: PShared
    /// </summary>
    public unsafe BmSDK.BmGame.RPersistentShared PShared
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentShared>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    /// <summary>
    /// ArrayProperty: XPValue
    /// </summary>
    public unsafe BmSDK.TArray<float> XPValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// ArrayProperty: XPCurve
    /// </summary>
    public unsafe BmSDK.TArray<float> XPCurve
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// FloatProperty: TargetPreXP
    /// </summary>
    public unsafe float TargetPreXP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }

    /// <summary>
    /// BoolProperty: bWaitingForUpgrade
    /// </summary>
    public unsafe bool bWaitingForUpgrade
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 468); }
    }

    /// <summary>
    /// BoolProperty: bSuppressCutscene
    /// </summary>
    public unsafe bool bSuppressCutscene
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 468); }
    }

    /// <summary>
    /// BoolProperty: bShownBarForLevelUp
    /// </summary>
    public unsafe bool bShownBarForLevelUp
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 468); }
    }

    /// <summary>
    /// BoolProperty: bShownBarForBanking
    /// </summary>
    public unsafe bool bShownBarForBanking
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 468); }
    }

    /// <summary>
    /// BoolProperty: bShownBarForUnbanked
    /// </summary>
    public unsafe bool bShownBarForUnbanked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 468); }
    }

    /// <summary>
    /// IntProperty: ShowBar
    /// </summary>
    public unsafe int ShowBar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 472); }
    }

    /// <summary>
    /// IntProperty: UnbankedXP
    /// </summary>
    public unsafe int UnbankedXP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }

    /// <summary>
    /// IntProperty: UnbankedTeethXP
    /// </summary>
    public unsafe int UnbankedTeethXP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    /// <summary>
    /// IntProperty: MaxComboBonus
    /// </summary>
    public unsafe int MaxComboBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }

    /// <summary>
    /// IntProperty: MaxVariationBonus
    /// </summary>
    public unsafe int MaxVariationBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    /// <summary>
    /// IntProperty: MaxGadgetVariationBonus
    /// </summary>
    public unsafe int MaxGadgetVariationBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }
}
