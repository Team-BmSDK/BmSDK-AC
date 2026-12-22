#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RSeqAct_IceMeter<br/>
/// (size = 344)
/// (flags = 8210)
/// </summary>
public partial class RSeqAct_IceMeter : BmSDK.BmGame.RSeqAct_IceMeterBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSeqAct_IceMeter", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_IceMeter.
    /// </summary>
    public static RSeqAct_IceMeter DefaultObject => (RSeqAct_IceMeter)StaticClass().DefaultObject;

    internal RSeqAct_IceMeter() { }

    /// <summary>
    /// Constructs a new RSeqAct_IceMeter
    /// </summary>
    public RSeqAct_IceMeter(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_IceMeter Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_IceMeter(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_IceMeter>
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

    private static BmSDK.Function __fn_BatmanExceedsAmbient;
    /// <summary>
    /// Function: BatmanExceedsAmbient
    /// </summary>
    public unsafe virtual bool BatmanExceedsAmbient()
    {
        if (__fn_BatmanExceedsAmbient?.IsValid != true) __fn_BatmanExceedsAmbient = this.FindFunction("BatmanExceedsAmbient", true);
        var funcManaged = __fn_BatmanExceedsAmbient;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AddBatmanSound;
    /// <summary>
    /// Function: AddBatmanSound
    /// </summary>
    public unsafe virtual void AddBatmanSound(BmSDK.BmGame.RSeqAct_IceMeterBase.SoundMeterVolume ffv)
    {
        if (__fn_AddBatmanSound?.IsValid != true) __fn_AddBatmanSound = this.FindFunction("AddBatmanSound", true);
        var funcManaged = __fn_AddBatmanSound;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ffv, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateHud;
    /// <summary>
    /// Function: UpdateHud
    /// </summary>
    public unsafe override void UpdateHud()
    {
        if (__name_UpdateHud.Index == 0) __name_UpdateHud = new("UpdateHud");
        var funcManaged = this.FindFunction(__name_UpdateHud, false);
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

    private static BmSDK.FName __name_PlayBMWobbleAnimation;
    /// <summary>
    /// Function: PlayBMWobbleAnimation
    /// </summary>
    public unsafe override void PlayBMWobbleAnimation()
    {
        if (__name_PlayBMWobbleAnimation.Index == 0) __name_PlayBMWobbleAnimation = new("PlayBMWobbleAnimation");
        var funcManaged = this.FindFunction(__name_PlayBMWobbleAnimation, false);
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateTiles;
    /// <summary>
    /// Function: UpdateTiles
    /// </summary>
    public unsafe override void UpdateTiles(float DeltaTime)
    {
        if (__name_UpdateTiles.Index == 0) __name_UpdateTiles = new("UpdateTiles");
        var funcManaged = this.FindFunction(__name_UpdateTiles, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsWeakAndBatmanWalking;
    /// <summary>
    /// Function: IsWeakAndBatmanWalking
    /// </summary>
    public unsafe override bool IsWeakAndBatmanWalking()
    {
        if (__name_IsWeakAndBatmanWalking.Index == 0) __name_IsWeakAndBatmanWalking = new("IsWeakAndBatmanWalking");
        var funcManaged = this.FindFunction(__name_IsWeakAndBatmanWalking, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_BreakTile;
    /// <summary>
    /// Function: BreakTile
    /// </summary>
    public unsafe override void BreakTile()
    {
        if (__name_BreakTile.Index == 0) __name_BreakTile = new("BreakTile");
        var funcManaged = this.FindFunction(__name_BreakTile, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CrackTile;
    /// <summary>
    /// Function: CrackTile
    /// </summary>
    public unsafe override void CrackTile()
    {
        if (__name_CrackTile.Index == 0) __name_CrackTile = new("CrackTile");
        var funcManaged = this.FindFunction(__name_CrackTile, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsOnIceBaseAndSetValues;
    /// <summary>
    /// Function: IsOnIceBaseAndSetValues
    /// </summary>
    public unsafe override bool IsOnIceBaseAndSetValues()
    {
        if (__name_IsOnIceBaseAndSetValues.Index == 0) __name_IsOnIceBaseAndSetValues = new("IsOnIceBaseAndSetValues");
        var funcManaged = this.FindFunction(__name_IsOnIceBaseAndSetValues, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsBeingNoisyThisFrame;
    /// <summary>
    /// Function: IsBeingNoisyThisFrame
    /// </summary>
    public unsafe override bool IsBeingNoisyThisFrame()
    {
        if (__name_IsBeingNoisyThisFrame.Index == 0) __name_IsBeingNoisyThisFrame = new("IsBeingNoisyThisFrame");
        var funcManaged = this.FindFunction(__name_IsBeingNoisyThisFrame, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_UpdateNoiseLevel;
    /// <summary>
    /// Function: UpdateNoiseLevel
    /// </summary>
    public unsafe override void UpdateNoiseLevel(float UpdateTime)
    {
        if (__name_UpdateNoiseLevel.Index == 0) __name_UpdateNoiseLevel = new("UpdateNoiseLevel");
        var funcManaged = this.FindFunction(__name_UpdateNoiseLevel, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetAmbientLevel;
    /// <summary>
    /// Function: SetAmbientLevel
    /// </summary>
    public unsafe virtual void SetAmbientLevel(float fLev)
    {
        if (__fn_SetAmbientLevel?.IsValid != true) __fn_SetAmbientLevel = this.FindFunction("SetAmbientLevel", true);
        var funcManaged = __fn_SetAmbientLevel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(fLev, paramsPtr + 0);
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
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddBatWalkIfCan;
    /// <summary>
    /// Function: AddBatWalkIfCan
    /// </summary>
    public unsafe override void AddBatWalkIfCan()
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
    public unsafe override void RemoveBatWalkIfCan()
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
    public unsafe override void RemoveBatWalk()
    {
        if (__name_RemoveBatWalk.Index == 0) __name_RemoveBatWalk = new("RemoveBatWalk");
        var funcManaged = this.FindFunction(__name_RemoveBatWalk, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: BatmanIceWeapon
    /// </summary>
    public unsafe BmSDK.BmScript.RBMWeaponBatmanIceWalker BatmanIceWeapon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMWeaponBatmanIceWalker>(Ptr + 328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 328); }
    }

    /// <summary>
    /// BoolProperty: bEasyMode
    /// </summary>
    public unsafe bool bEasyMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 332) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 332); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 332); }
    }

    /// <summary>
    /// IntProperty: IceBreakProximityDist
    /// </summary>
    public unsafe int IceBreakProximityDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 336); }
    }

    /// <summary>
    /// FloatProperty: BatmanLevelExtraLast
    /// </summary>
    public unsafe float BatmanLevelExtraLast
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 340); }
    }
}
