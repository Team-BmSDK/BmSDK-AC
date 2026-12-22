#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// ABSTRACT Class: RSeqAct_IceMeterBase<br/>
/// (size = 328)
/// (flags = 201334931)
/// </summary>
public partial class RSeqAct_IceMeterBase : BmSDK.Engine.SeqAct_Latent, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RSeqAct_IceMeterBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_IceMeterBase.
    /// </summary>
    public static RSeqAct_IceMeterBase DefaultObject => (RSeqAct_IceMeterBase)StaticClass().DefaultObject;

    internal RSeqAct_IceMeterBase() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_IceMeterBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeterBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_IsBeingNoisyThisFrame;
    /// <summary>
    /// Function: IsBeingNoisyThisFrame
    /// </summary>
    public unsafe virtual bool IsBeingNoisyThisFrame()
    {
        if (__name_IsBeingNoisyThisFrame.Index == 0) __name_IsBeingNoisyThisFrame = new("IsBeingNoisyThisFrame");
        var funcManaged = this.FindFunction(__name_IsBeingNoisyThisFrame, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CrackTile;
    /// <summary>
    /// Function: CrackTile
    /// </summary>
    public unsafe virtual void CrackTile()
    {
        if (__name_CrackTile.Index == 0) __name_CrackTile = new("CrackTile");
        var funcManaged = this.FindFunction(__name_CrackTile, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayBMWobbleAnimation;
    /// <summary>
    /// Function: PlayBMWobbleAnimation
    /// </summary>
    public unsafe virtual void PlayBMWobbleAnimation()
    {
        if (__name_PlayBMWobbleAnimation.Index == 0) __name_PlayBMWobbleAnimation = new("PlayBMWobbleAnimation");
        var funcManaged = this.FindFunction(__name_PlayBMWobbleAnimation, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BreakTile;
    /// <summary>
    /// Function: BreakTile
    /// </summary>
    public unsafe virtual void BreakTile()
    {
        if (__name_BreakTile.Index == 0) __name_BreakTile = new("BreakTile");
        var funcManaged = this.FindFunction(__name_BreakTile, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsWeakAndBatmanWalking;
    /// <summary>
    /// Function: IsWeakAndBatmanWalking
    /// </summary>
    public unsafe virtual bool IsWeakAndBatmanWalking()
    {
        if (__name_IsWeakAndBatmanWalking.Index == 0) __name_IsWeakAndBatmanWalking = new("IsWeakAndBatmanWalking");
        var funcManaged = this.FindFunction(__name_IsWeakAndBatmanWalking, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_UpdateTiles;
    /// <summary>
    /// Function: UpdateTiles
    /// </summary>
    public unsafe virtual void UpdateTiles(float DeltaTime)
    {
        if (__name_UpdateTiles.Index == 0) __name_UpdateTiles = new("UpdateTiles");
        var funcManaged = this.FindFunction(__name_UpdateTiles, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateHud;
    /// <summary>
    /// Function: UpdateHud
    /// </summary>
    public unsafe virtual void UpdateHud()
    {
        if (__name_UpdateHud.Index == 0) __name_UpdateHud = new("UpdateHud");
        var funcManaged = this.FindFunction(__name_UpdateHud, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateNoiseLevel;
    /// <summary>
    /// Function: UpdateNoiseLevel
    /// </summary>
    public unsafe virtual void UpdateNoiseLevel(float UpdateTime)
    {
        if (__name_UpdateNoiseLevel.Index == 0) __name_UpdateNoiseLevel = new("UpdateNoiseLevel");
        var funcManaged = this.FindFunction(__name_UpdateNoiseLevel, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddBatWalkIfCan;
    /// <summary>
    /// Function: AddBatWalkIfCan
    /// </summary>
    public unsafe virtual void AddBatWalkIfCan()
    {
        if (__name_AddBatWalkIfCan.Index == 0) __name_AddBatWalkIfCan = new("AddBatWalkIfCan");
        var funcManaged = this.FindFunction(__name_AddBatWalkIfCan, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveBatWalkIfCan;
    /// <summary>
    /// Function: RemoveBatWalkIfCan
    /// </summary>
    public unsafe virtual void RemoveBatWalkIfCan()
    {
        if (__name_RemoveBatWalkIfCan.Index == 0) __name_RemoveBatWalkIfCan = new("RemoveBatWalkIfCan");
        var funcManaged = this.FindFunction(__name_RemoveBatWalkIfCan, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveBatWalk;
    /// <summary>
    /// Function: RemoveBatWalk
    /// </summary>
    public unsafe virtual void RemoveBatWalk()
    {
        if (__name_RemoveBatWalk.Index == 0) __name_RemoveBatWalk = new("RemoveBatWalk");
        var funcManaged = this.FindFunction(__name_RemoveBatWalk, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsOnIceBaseAndSetValues;
    /// <summary>
    /// Function: IsOnIceBaseAndSetValues
    /// </summary>
    public unsafe virtual bool IsOnIceBaseAndSetValues()
    {
        if (__name_IsOnIceBaseAndSetValues.Index == 0) __name_IsOnIceBaseAndSetValues = new("IsOnIceBaseAndSetValues");
        var funcManaged = this.FindFunction(__name_IsOnIceBaseAndSetValues, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NativeUpdate;
    /// <summary>
    /// Function: NativeUpdate
    /// </summary>
    public unsafe virtual bool NativeUpdate(float DeltaTime)
    {
        if (__fn_NativeUpdate?.IsValid != true) __fn_NativeUpdate = this.FindFunction("NativeUpdate", true);
        var funcManaged = __fn_NativeUpdate;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// ArrayProperty: Floors
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RWeakIceBase> Floors
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RWeakIceBase>>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    /// <summary>
    /// IntProperty: CurrentFloorIndex
    /// </summary>
    public unsafe int CurrentFloorIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }

    /// <summary>
    /// FloatProperty: TimeOffFloor
    /// </summary>
    public unsafe float TimeOffFloor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }

    /// <summary>
    /// BoolProperty: bHasWobbled
    /// </summary>
    public unsafe bool bHasWobbled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 240); }
    }

    /// <summary>
    /// BoolProperty: bWabbling
    /// </summary>
    public unsafe bool bWabbling
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 240); }
    }

    /// <summary>
    /// BoolProperty: bRunning
    /// </summary>
    public unsafe bool bRunning
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 240); }
    }

    /// <summary>
    /// BoolProperty: bHasTripped
    /// </summary>
    public unsafe bool bHasTripped
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 240); }
    }

    /// <summary>
    /// BoolProperty: bImmune
    /// </summary>
    public unsafe bool bImmune
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 240); }
    }

    /// <summary>
    /// BoolProperty: bHudActive
    /// </summary>
    public unsafe bool bHudActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 240); }
    }

    /// <summary>
    /// FloatProperty: AmbientLevel
    /// </summary>
    public unsafe float AmbientLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    /// <summary>
    /// FloatProperty: AmbientLevelExtra
    /// </summary>
    public unsafe float AmbientLevelExtra
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }

    /// <summary>
    /// FloatProperty: AmbientLevelDeviation
    /// </summary>
    public unsafe float AmbientLevelDeviation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }

    /// <summary>
    /// FloatProperty: AmbientLevelTarget
    /// </summary>
    public unsafe float AmbientLevelTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// FloatProperty: AmbientLevelFallOffTime
    /// </summary>
    public unsafe float AmbientLevelFallOffTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevel
    /// </summary>
    public unsafe float BatmanLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 264); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevelExtra
    /// </summary>
    public unsafe float BatmanLevelExtra
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevelDeviation
    /// </summary>
    public unsafe float BatmanLevelDeviation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevelTarget
    /// </summary>
    public unsafe float BatmanLevelTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevelFallOffTime
    /// </summary>
    public unsafe float BatmanLevelFallOffTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 280); }
    }

    /// <summary>
    /// FloatProperty: AmbientLevelPlusDeviation
    /// </summary>
    public unsafe float AmbientLevelPlusDeviation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevelPlusDeviation
    /// </summary>
    public unsafe float BatmanLevelPlusDeviation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 288); }
    }

    /// <summary>
    /// FloatProperty: BatmanExceedingAmbientTimer
    /// </summary>
    public unsafe float BatmanExceedingAmbientTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 292); }
    }

    /// <summary>
    /// FloatProperty: BatmanLastNoiseTimer
    /// </summary>
    public unsafe float BatmanLastNoiseTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 296); }
    }

    /// <summary>
    /// IntProperty: LastBiggestNoise
    /// </summary>
    public unsafe int LastBiggestNoise
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 300); }
    }

    /// <summary>
    /// IntProperty: LastBiggestAmbientNoise
    /// </summary>
    public unsafe int LastBiggestAmbientNoise
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 304); }
    }

    /// <summary>
    /// FloatProperty: TimeTillUpdate
    /// </summary>
    public unsafe float TimeTillUpdate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 308); }
    }

    /// <summary>
    /// ObjectProperty: WobbleMove
    /// </summary>
    public unsafe BmSDK.BmGame.RSpecialMoveConfig WobbleMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }

    /// <summary>
    /// FloatProperty: AnimTimeTillTapWrist
    /// </summary>
    public unsafe float AnimTimeTillTapWrist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }

    /// <summary>
    /// FloatProperty: TimeTillHudActivation
    /// </summary>
    public unsafe float TimeTillHudActivation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 320); }
    }

    /// <summary>
    /// FloatProperty: AudioTimer
    /// </summary>
    public unsafe float AudioTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 324); }
    }

    /// <summary>
    /// Enum: SoundMeterVolume
    /// </summary>
    public enum SoundMeterVolume : byte
    {
        CSMV_VeryQuiet = 0,
        CSMV_Quiet = 1,
        CSMV_Medium = 2,
        CSMV_Loud = 3,
        CSMV_MAX = 4,
    }
}
