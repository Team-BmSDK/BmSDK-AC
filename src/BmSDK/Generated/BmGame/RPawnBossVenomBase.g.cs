namespace BmSDK.BmGame;

public partial class RPawnBossVenomBase : BmSDK.BmGame.RPawnVillain, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RPawnBossVenomBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnBossVenomBase.
    /// </summary>
    public static RPawnBossVenomBase DefaultObject => (RPawnBossVenomBase)StaticClass().DefaultObject;

    internal RPawnBossVenomBase() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnBossVenomBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossVenomBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_IsInBeatUp;
    public unsafe virtual bool IsInBeatUp()
    {
        if (__name_IsInBeatUp.Index == 0) __name_IsInBeatUp = new("IsInBeatUp");
        var funcManaged = this.FindFunction(__name_IsInBeatUp, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetDeathTip;
    public unsafe virtual BmSDK.FString GetDeathTip()
    {
        if (__name_GetDeathTip.Index == 0) __name_GetDeathTip = new("GetDeathTip");
        var funcManaged = this.FindFunction(__name_GetDeathTip, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_HitDisruptableLaserGrid;
    public unsafe virtual bool HitDisruptableLaserGrid()
    {
        if (__name_HitDisruptableLaserGrid.Index == 0) __name_HitDisruptableLaserGrid = new("HitDisruptableLaserGrid");
        var funcManaged = this.FindFunction(__name_HitDisruptableLaserGrid, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetDeadThugPickupPoint;
    public unsafe virtual System.Numerics.Vector3 GetDeadThugPickupPoint(BmSDK.BmGame.RPawnCombat DeadThug)
    {
        if (__name_GetDeadThugPickupPoint.Index == 0) __name_GetDeadThugPickupPoint = new("GetDeadThugPickupPoint");
        var funcManaged = this.FindFunction(__name_GetDeadThugPickupPoint, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeadThug, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_GetDeadThug;
    public unsafe virtual BmSDK.BmGame.RPawnCombat GetDeadThug(float SearchRange)
    {
        if (__name_GetDeadThug.Index == 0) __name_GetDeadThug = new("GetDeadThug");
        var funcManaged = this.FindFunction(__name_GetDeadThug, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SearchRange, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_GetClampedTargetDirection;
    public unsafe virtual System.Numerics.Vector3 GetClampedTargetDirection(System.Numerics.Vector3 Heading, System.Numerics.Vector3 TargetPos, float MaxYawDelta)
    {
        if (__name_GetClampedTargetDirection.Index == 0) __name_GetClampedTargetDirection = new("GetClampedTargetDirection");
        var funcManaged = this.FindFunction(__name_GetClampedTargetDirection, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Heading, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPos, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxYawDelta, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 28);
    }

    private static BmSDK.FName __name_GetRightStrikeHitReaction;
    public unsafe virtual void GetRightStrikeHitReaction(out BmSDK.FName HitReaction, out BmSDK.FName PoseName, BmSDK.Class dmgType)
    {
        if (__name_GetRightStrikeHitReaction.Index == 0) __name_GetRightStrikeHitReaction = new("GetRightStrikeHitReaction");
        var funcManaged = this.FindFunction(__name_GetRightStrikeHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 8);
        return;
    }

    private static BmSDK.FName __name_GetLeftStrikeHitReaction;
    public unsafe virtual void GetLeftStrikeHitReaction(out BmSDK.FName HitReaction, out BmSDK.FName PoseName, BmSDK.Class dmgType)
    {
        if (__name_GetLeftStrikeHitReaction.Index == 0) __name_GetLeftStrikeHitReaction = new("GetLeftStrikeHitReaction");
        var funcManaged = this.FindFunction(__name_GetLeftStrikeHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 8);
        return;
    }

    private static BmSDK.FName __name_GetRearStrikeHitReaction;
    public unsafe virtual void GetRearStrikeHitReaction(out BmSDK.FName HitReaction, out BmSDK.FName PoseName, BmSDK.Class dmgType)
    {
        if (__name_GetRearStrikeHitReaction.Index == 0) __name_GetRearStrikeHitReaction = new("GetRearStrikeHitReaction");
        var funcManaged = this.FindFunction(__name_GetRearStrikeHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 8);
        return;
    }

    private static BmSDK.FName __name_GetFrontStrikeHitReaction;
    public unsafe virtual void GetFrontStrikeHitReaction(out BmSDK.FName HitReaction, out BmSDK.FName PoseName, BmSDK.Class dmgType)
    {
        if (__name_GetFrontStrikeHitReaction.Index == 0) __name_GetFrontStrikeHitReaction = new("GetFrontStrikeHitReaction");
        var funcManaged = this.FindFunction(__name_GetFrontStrikeHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 8);
        return;
    }

    private static BmSDK.FName __name_GetRightExplosionHitReaction;
    public unsafe virtual void GetRightExplosionHitReaction(bool bThresholdReached, out BmSDK.FName HitReaction, out BmSDK.FName PoseName)
    {
        if (__name_GetRightExplosionHitReaction.Index == 0) __name_GetRightExplosionHitReaction = new("GetRightExplosionHitReaction");
        var funcManaged = this.FindFunction(__name_GetRightExplosionHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bThresholdReached, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 12);
        return;
    }

    private static BmSDK.FName __name_GetLeftExplosionHitReaction;
    public unsafe virtual void GetLeftExplosionHitReaction(bool bThresholdReached, out BmSDK.FName HitReaction, out BmSDK.FName PoseName)
    {
        if (__name_GetLeftExplosionHitReaction.Index == 0) __name_GetLeftExplosionHitReaction = new("GetLeftExplosionHitReaction");
        var funcManaged = this.FindFunction(__name_GetLeftExplosionHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bThresholdReached, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 12);
        return;
    }

    private static BmSDK.FName __name_GetRearExplosionHitReaction;
    public unsafe virtual void GetRearExplosionHitReaction(bool bThresholdReached, out BmSDK.FName HitReaction, out BmSDK.FName PoseName)
    {
        if (__name_GetRearExplosionHitReaction.Index == 0) __name_GetRearExplosionHitReaction = new("GetRearExplosionHitReaction");
        var funcManaged = this.FindFunction(__name_GetRearExplosionHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bThresholdReached, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 12);
        return;
    }

    private static BmSDK.FName __name_GetFrontExplosionHitReaction;
    public unsafe virtual void GetFrontExplosionHitReaction(bool bThresholdReached, out BmSDK.FName HitReaction, out BmSDK.FName PoseName)
    {
        if (__name_GetFrontExplosionHitReaction.Index == 0) __name_GetFrontExplosionHitReaction = new("GetFrontExplosionHitReaction");
        var funcManaged = this.FindFunction(__name_GetFrontExplosionHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bThresholdReached, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 12);
        return;
    }

    private static BmSDK.FName __name_GetWallHitReaction;
    public unsafe virtual void GetWallHitReaction(bool bThresholdReached, out BmSDK.FName HitReaction, out BmSDK.FName PoseName)
    {
        if (__name_GetWallHitReaction.Index == 0) __name_GetWallHitReaction = new("GetWallHitReaction");
        var funcManaged = this.FindFunction(__name_GetWallHitReaction, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bThresholdReached, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitReaction);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitReaction, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PoseName);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        HitReaction = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
        PoseName = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 12);
        return;
    }

    private static BmSDK.FName __name_ShockwaveTriggered;
    public unsafe virtual void ShockwaveTriggered()
    {
        if (__name_ShockwaveTriggered.Index == 0) __name_ShockwaveTriggered = new("ShockwaveTriggered");
        var funcManaged = this.FindFunction(__name_ShockwaveTriggered, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateCollision;
    public unsafe virtual void DeactivateCollision()
    {
        if (__name_DeactivateCollision.Index == 0) __name_DeactivateCollision = new("DeactivateCollision");
        var funcManaged = this.FindFunction(__name_DeactivateCollision, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ChargedIntoDisruptableLaserGrid;
    public unsafe virtual void ChargedIntoDisruptableLaserGrid(bool bQuickBatarang)
    {
        if (__name_ChargedIntoDisruptableLaserGrid.Index == 0) __name_ChargedIntoDisruptableLaserGrid = new("ChargedIntoDisruptableLaserGrid");
        var funcManaged = this.FindFunction(__name_ChargedIntoDisruptableLaserGrid, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bQuickBatarang, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ChargedIntoWall;
    public unsafe virtual void ChargedIntoWall(bool bQuickBatarang)
    {
        if (__name_ChargedIntoWall.Index == 0) __name_ChargedIntoWall = new("ChargedIntoWall");
        var funcManaged = this.FindFunction(__name_ChargedIntoWall, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bQuickBatarang, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CreateBatmansVenomWeaponConfig;
    public unsafe virtual void CreateBatmansVenomWeaponConfig(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn)
    {
        if (__name_CreateBatmansVenomWeaponConfig.Index == 0) __name_CreateBatmansVenomWeaponConfig = new("CreateBatmansVenomWeaponConfig");
        var funcManaged = this.FindFunction(__name_CreateBatmansVenomWeaponConfig, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EvadeableAttackHitPlayer;
    public unsafe virtual void EvadeableAttackHitPlayer()
    {
        if (__name_EvadeableAttackHitPlayer.Index == 0) __name_EvadeableAttackHitPlayer = new("EvadeableAttackHitPlayer");
        var funcManaged = this.FindFunction(__name_EvadeableAttackHitPlayer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AttackCompleted;
    public unsafe virtual void AttackCompleted()
    {
        if (__name_AttackCompleted.Index == 0) __name_AttackCompleted = new("AttackCompleted");
        var funcManaged = this.FindFunction(__name_AttackCompleted, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BerserkTimedOut;
    public unsafe virtual void BerserkTimedOut()
    {
        if (__name_BerserkTimedOut.Index == 0) __name_BerserkTimedOut = new("BerserkTimedOut");
        var funcManaged = this.FindFunction(__name_BerserkTimedOut, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BerserkEnd;
    public unsafe virtual void BerserkEnd()
    {
        if (__name_BerserkEnd.Index == 0) __name_BerserkEnd = new("BerserkEnd");
        var funcManaged = this.FindFunction(__name_BerserkEnd, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BerserkBegin;
    public unsafe virtual void BerserkBegin()
    {
        if (__name_BerserkBegin.Index == 0) __name_BerserkBegin = new("BerserkBegin");
        var funcManaged = this.FindFunction(__name_BerserkBegin, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ChargeDodged;
    public unsafe virtual void ChargeDodged()
    {
        if (__name_ChargeDodged.Index == 0) __name_ChargeDodged = new("ChargeDodged");
        var funcManaged = this.FindFunction(__name_ChargeDodged, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SuccessfulEvade;
    public unsafe virtual void SuccessfulEvade()
    {
        if (__name_SuccessfulEvade.Index == 0) __name_SuccessfulEvade = new("SuccessfulEvade");
        var funcManaged = this.FindFunction(__name_SuccessfulEvade, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SuccessfulBeatUp;
    public unsafe virtual void SuccessfulBeatUp()
    {
        if (__name_SuccessfulBeatUp.Index == 0) __name_SuccessfulBeatUp = new("SuccessfulBeatUp");
        var funcManaged = this.FindFunction(__name_SuccessfulBeatUp, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SuccessfulBatarang;
    public unsafe virtual void SuccessfulBatarang()
    {
        if (__name_SuccessfulBatarang.Index == 0) __name_SuccessfulBatarang = new("SuccessfulBatarang");
        var funcManaged = this.FindFunction(__name_SuccessfulBatarang, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetStunnedPfx;
    public unsafe virtual void SetStunnedPfx(bool bOn)
    {
        if (__name_SetStunnedPfx.Index == 0) __name_SetStunnedPfx = new("SetStunnedPfx");
        var funcManaged = this.FindFunction(__name_SetStunnedPfx, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayAdditiveBatarangReaction;
    public unsafe virtual void PlayAdditiveBatarangReaction()
    {
        if (__name_PlayAdditiveBatarangReaction.Index == 0) __name_PlayAdditiveBatarangReaction = new("PlayAdditiveBatarangReaction");
        var funcManaged = this.FindFunction(__name_PlayAdditiveBatarangReaction, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayBatarangHitFX;
    public unsafe virtual void PlayBatarangHitFX()
    {
        if (__name_PlayBatarangHitFX.Index == 0) __name_PlayBatarangHitFX = new("PlayBatarangHitFX");
        var funcManaged = this.FindFunction(__name_PlayBatarangHitFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StopLookAtBatman;
    public unsafe virtual void StopLookAtBatman()
    {
        if (__name_StopLookAtBatman.Index == 0) __name_StopLookAtBatman = new("StopLookAtBatman");
        var funcManaged = this.FindFunction(__name_StopLookAtBatman, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_LookAtBatman;
    public unsafe virtual void LookAtBatman()
    {
        if (__name_LookAtBatman.Index == 0) __name_LookAtBatman = new("LookAtBatman");
        var funcManaged = this.FindFunction(__name_LookAtBatman, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetThugThrowHitSoundCue;
    public unsafe virtual BmSDK.Engine.AkEvent GetThugThrowHitSoundCue()
    {
        if (__name_GetThugThrowHitSoundCue.Index == 0) __name_GetThugThrowHitSoundCue = new("GetThugThrowHitSoundCue");
        var funcManaged = this.FindFunction(__name_GetThugThrowHitSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerThrowHitSoundCue;
    public unsafe virtual BmSDK.Engine.AkEvent GetPlayerThrowHitSoundCue()
    {
        if (__name_GetPlayerThrowHitSoundCue.Index == 0) __name_GetPlayerThrowHitSoundCue = new("GetPlayerThrowHitSoundCue");
        var funcManaged = this.FindFunction(__name_GetPlayerThrowHitSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetThugChargedSoundCue;
    public unsafe virtual BmSDK.Engine.AkEvent GetThugChargedSoundCue()
    {
        if (__name_GetThugChargedSoundCue.Index == 0) __name_GetThugChargedSoundCue = new("GetThugChargedSoundCue");
        var funcManaged = this.FindFunction(__name_GetThugChargedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerChargedSoundCue;
    public unsafe virtual BmSDK.Engine.AkEvent GetPlayerChargedSoundCue()
    {
        if (__name_GetPlayerChargedSoundCue.Index == 0) __name_GetPlayerChargedSoundCue = new("GetPlayerChargedSoundCue");
        var funcManaged = this.FindFunction(__name_GetPlayerChargedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetThugPunchedSoundCue;
    public unsafe virtual BmSDK.Engine.AkEvent GetThugPunchedSoundCue()
    {
        if (__name_GetThugPunchedSoundCue.Index == 0) __name_GetThugPunchedSoundCue = new("GetThugPunchedSoundCue");
        var funcManaged = this.FindFunction(__name_GetThugPunchedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerPunchedSoundCue;
    public unsafe virtual BmSDK.Engine.AkEvent GetPlayerPunchedSoundCue()
    {
        if (__name_GetPlayerPunchedSoundCue.Index == 0) __name_GetPlayerPunchedSoundCue = new("GetPlayerPunchedSoundCue");
        var funcManaged = this.FindFunction(__name_GetPlayerPunchedSoundCue, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetTargetPriority;
    public unsafe override float GetTargetPriority(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class dmgType)
    {
        if (__name_GetTargetPriority.Index == 0) __name_GetTargetPriority = new("GetTargetPriority");
        var funcManaged = this.FindFunction(__name_GetTargetPriority, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_IsValidForStrike;
    public unsafe virtual bool IsValidForStrike(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn, BmSDK.BmGame.RPawnCombat TestPawn, BmSDK.Class DamageType)
    {
        if (__fn_IsValidForStrike?.IsValid != true) __fn_IsValidForStrike = this.FindFunction("IsValidForStrike", true);
        var funcManaged = __fn_IsValidForStrike;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_ForceChargeAttack;
    public unsafe virtual void ForceChargeAttack()
    {
        if (__fn_ForceChargeAttack?.IsValid != true) __fn_ForceChargeAttack = this.FindFunction("ForceChargeAttack", true);
        var funcManaged = __fn_ForceChargeAttack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetMaxWalkAttackRange;
    public unsafe virtual float GetMaxWalkAttackRange()
    {
        if (__fn_GetMaxWalkAttackRange?.IsValid != true) __fn_GetMaxWalkAttackRange = this.FindFunction("GetMaxWalkAttackRange", true);
        var funcManaged = __fn_GetMaxWalkAttackRange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetChargeHomingValue;
    public unsafe virtual float GetChargeHomingValue()
    {
        if (__fn_GetChargeHomingValue?.IsValid != true) __fn_GetChargeHomingValue = this.FindFunction("GetChargeHomingValue", true);
        var funcManaged = __fn_GetChargeHomingValue;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsBeingRidden;
    public unsafe virtual bool IsBeingRidden()
    {
        if (__fn_IsBeingRidden?.IsValid != true) __fn_IsBeingRidden = this.FindFunction("IsBeingRidden", true);
        var funcManaged = __fn_IsBeingRidden;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsVulnerableToExplosion;
    public unsafe virtual bool IsVulnerableToExplosion()
    {
        if (__name_IsVulnerableToExplosion.Index == 0) __name_IsVulnerableToExplosion = new("IsVulnerableToExplosion");
        var funcManaged = this.FindFunction(__name_IsVulnerableToExplosion, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetSmokeBombReactionClass;
    public unsafe override BmSDK.Class GetSmokeBombReactionClass()
    {
        if (__name_GetSmokeBombReactionClass.Index == 0) __name_GetSmokeBombReactionClass = new("GetSmokeBombReactionClass");
        var funcManaged = this.FindFunction(__name_GetSmokeBombReactionClass, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsHenchman;
    public unsafe virtual bool IsHenchman()
    {
        if (__name_IsHenchman.Index == 0) __name_IsHenchman = new("IsHenchman");
        var funcManaged = this.FindFunction(__name_IsHenchman, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetLastCombatMoveClass;
    public unsafe virtual BmSDK.Class GetLastCombatMoveClass()
    {
        if (__fn_GetLastCombatMoveClass?.IsValid != true) __fn_GetLastCombatMoveClass = this.FindFunction("GetLastCombatMoveClass", true);
        var funcManaged = __fn_GetLastCombatMoveClass;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsVirtuallyDead;
    public unsafe virtual bool IsVirtuallyDead()
    {
        if (__fn_IsVirtuallyDead?.IsValid != true) __fn_IsVirtuallyDead = this.FindFunction("IsVirtuallyDead", true);
        var funcManaged = __fn_IsVirtuallyDead;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetHealth;
    public unsafe override int GetHealth()
    {
        if (__name_GetHealth.Index == 0) __name_GetHealth = new("GetHealth");
        var funcManaged = this.FindFunction(__name_GetHealth, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetBehaviour;
    public unsafe virtual BmSDK.BmGame.RBMBehaviour_Venom GetBehaviour()
    {
        if (__fn_GetBehaviour?.IsValid != true) __fn_GetBehaviour = this.FindFunction("GetBehaviour", true);
        var funcManaged = __fn_GetBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour_Venom>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsPathClear;
    public unsafe virtual bool IsPathClear(System.Numerics.Vector3 FromPoint, System.Numerics.Vector3 EndPoint, float Radius, out System.Numerics.Vector3 CollidePoint, out System.Numerics.Vector3 CollideNormal)
    {
        if (__fn_IsPathClear?.IsValid != true) __fn_IsPathClear = this.FindFunction("IsPathClear", true);
        var funcManaged = __fn_IsPathClear;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FromPoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndPoint, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Radius, paramsPtr + 24);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out CollidePoint);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CollidePoint, paramsPtr + 28);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out CollideNormal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CollideNormal, paramsPtr + 40);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        CollidePoint = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 28);
        CollideNormal = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 40);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 52);
    }

    private static BmSDK.Function __fn_GetCollideFreePosition;
    public unsafe virtual bool GetCollideFreePosition(out System.Numerics.Vector3 Position)
    {
        if (__fn_GetCollideFreePosition?.IsValid != true) __fn_GetCollideFreePosition = this.FindFunction("GetCollideFreePosition", true);
        var funcManaged = __fn_GetCollideFreePosition;
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Position);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Position, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        Position = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FCombatMoveInfo
    {
        public unsafe BmSDK.Class CombatMoveClass
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int NumTimesUsed
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe float Time
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public readonly bool Equals(FCombatMoveInfo other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public unsafe float ShortRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3560); }
    }

    public unsafe float MediumRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3564); }
    }

    public unsafe float LongRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3568); }
    }

    public unsafe float MaxAttackDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3572); }
    }

    public unsafe int Id
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3576); }
    }

    public unsafe BmSDK.Engine.AnimSet BossAnimset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3580); }
    }

    public unsafe BmSDK.Engine.AnimSet BMAnimset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3584); }
    }

    public unsafe BmSDK.Engine.AnimSet RedirectAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3588); }
    }

    public unsafe BmSDK.Engine.AnimSet VHThrowAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3592); }
    }

    public unsafe BmSDK.Engine.AnimSet RidingAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3596); }
    }

    public unsafe BmSDK.Engine.AnimSet VHTakeDownAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3600); }
    }

    public unsafe BmSDK.Engine.AnimSet MainCombatAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3604); }
    }

    public unsafe BmSDK.Engine.AnimSet MainHenchmanAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3608); }
    }

    public unsafe BmSDK.GFxUI.SwfMovie HudMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 3612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3612); }
    }

    public unsafe BmSDK.FString HudMovieString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 3616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3616); }
    }

    public unsafe bool bExhausted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool bChargeOvershoot
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool bCharging
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool bForceChargeAttack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool bTauntEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool bNeverBataranged
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool bNeverUsedAgainstEachOther
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe bool SlowRideIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3628); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3628); }
    }

    public unsafe BmSDK.Engine.ParticleSystem HitParticleSystem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3632); }
    }

    public unsafe BmSDK.Engine.ParticleSystem ChargeHitParticleSystem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3636); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent StunnedFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3640); }
    }

    public unsafe ref BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct ImpactScreenShake
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct>(Ptr + 3644);

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPawnBossVenomBase.FCombatMoveInfo> CombatMoveHistory
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPawnBossVenomBase.FCombatMoveInfo>>(Ptr + 3788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3788); }
    }

    public unsafe BmSDK.Class LastCombatMoveClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3800); }
    }

    public unsafe BmSDK.Class PreferedCombatMoveClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3804); }
    }

    public unsafe BmSDK.Engine.MaterialInstanceConstant HeadMic0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3808); }
    }

    public unsafe BmSDK.Engine.MaterialInstanceConstant HeadMic1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3812); }
    }

    public unsafe BmSDK.Engine.MaterialInstanceConstant BodyMic0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3816); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3816); }
    }

    public unsafe BmSDK.Engine.MaterialInstanceConstant BodyMic1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3820); }
    }

    public unsafe int ThresholdIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3824); }
    }

    public unsafe BmSDK.TArray<int> HealthThresholds
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 3828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3828); }
    }

    public unsafe int AttackPriority
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3840); }
    }

    public unsafe float ChargeHomingValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3844); }
    }

    public unsafe float MaxBerserkWindowTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3848); }
    }

    public unsafe BmSDK.BmGame.RPawnCombat DeadThugToThrow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat>(Ptr + 3852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3852); }
    }

    public unsafe BmSDK.Engine.RInteractionComponent BatarangOverride
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionComponent>(Ptr + 3856); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3856); }
    }

    public unsafe float BerserkDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3860); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3860); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent AttackingPS
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3864); }
    }

    public unsafe BmSDK.Engine.AnimSet TakedownCameraAnimset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3868); }
    }

    public unsafe int TotalTimesRidden
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3872); }
    }
}
