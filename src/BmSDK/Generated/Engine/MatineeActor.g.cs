namespace BmSDK.Engine;

/// <summary>
/// Actor used by matinee (SeqAct_Interp) objects to replicate activation, playback, and other relevant flags to net clients
/// </summary>
public partial class MatineeActor : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.MatineeActor", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as MatineeActor.
    /// </summary>
    public static MatineeActor DefaultObject => (MatineeActor)StaticClass().DefaultObject;

    internal MatineeActor() { }

    /// <summary>
    /// Constructs a new MatineeActor
    /// </summary>
    public MatineeActor(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected MatineeActor(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<MatineeActor>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<MatineeActor>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_CheckPriorityRefresh;
    /// <summary>
    /// check if we should perform a network positional update of this matinee
    /// to make sure it's in sync even if it hasn't had significant changes
    /// because it's really important (e.g. a player is standing on it or being controlled by it)
    /// </summary>
    public unsafe virtual void CheckPriorityRefresh()
    {
        if (__fn_CheckPriorityRefresh?.IsValid != true) __fn_CheckPriorityRefresh = this.FindFunction("CheckPriorityRefresh", true);
        var funcManaged = __fn_CheckPriorityRefresh;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Update;
    /// <summary>
    /// called by InterpAction when significant changes occur. Updates replicated data.
    /// </summary>
    public unsafe virtual void Update()
    {
        if (__fn_Update?.IsValid != true) __fn_Update = this.FindFunction("Update", true);
        var funcManaged = __fn_Update;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddAIGroupActor;
    /// <summary>
    /// Add AI group actors to this actor
    /// </summary>
    public unsafe virtual void AddAIGroupActor(BmSDK.Engine.InterpGroupInstAI AIGroupInst)
    {
        if (__fn_AddAIGroupActor?.IsValid != true) __fn_AddAIGroupActor = this.FindFunction("AddAIGroupActor", true);
        var funcManaged = __fn_AddAIGroupActor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AIGroupInst, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    /// <summary>
    /// the SeqAct_Interp associated with this actor (this is set in C++ by the action that spawns this actor)
    /// on the client, the MatineeActor will tick this SeqAct_Interp and notify the actors it should be affecting
    /// </summary>
    public unsafe BmSDK.Engine.SeqAct_Interp InterpAction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SeqAct_Interp>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// properties that may change on InterpAction that we need to notify clients about, since the object's properties will not be replicated
    /// </summary>
    public unsafe bool bIsPlaying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    /// <summary>
    /// properties that may change on InterpAction that we need to notify clients about, since the object's properties will not be replicated
    /// </summary>
    public unsafe bool bReversePlayback
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    /// <summary>
    /// properties that may change on InterpAction that we need to notify clients about, since the object's properties will not be replicated
    /// </summary>
    public unsafe bool bPaused
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    /// <summary>
    /// This is just optimization flag to skip checking it again. If all is initialized, it will set this to be TRUE
    /// </summary>
    public unsafe bool AllAIGroupsInitialized
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    public unsafe float PlayRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    public unsafe float Position
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public InlineArray<BmSDK.FName> AIGroupNames => new(10, Ptr + 444, 8, this);

    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 468); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_8
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }
    /// <summary>
    /// to replicate AIGroup actors - for now up to 10 it can replicate
    /// </summary>
    public unsafe BmSDK.FName AIGroupNames_9
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    public InlineArray<BmSDK.Engine.Pawn> AIGroupPawns => new(10, Ptr + 524, 4, this);

    public unsafe BmSDK.Engine.Pawn AIGroupPawns_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_8
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }
    public unsafe BmSDK.Engine.Pawn AIGroupPawns_9
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }

    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public InlineArray<int> AIGroupInitStage => new(10, Ptr + 564, 4, this);

    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 572); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_8
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 596); }
    }
    /// <summary>
    /// This flag is used by multiple purpose. At the end of initializtion, it will be set.
    /// <list type="bullet">
    /// <item>0: not initialized</item>
    /// <item>1: called InitGroup</item>
    /// <item>2: set init interpolation or physics stuff == DONE</item>
    /// </list>
    /// </summary>
    public unsafe int AIGroupInitStage_9
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 600); }
    }

    /// <summary>
    /// How much error is tolerated in the client-side position before the position that the server replicated is applied
    /// </summary>
    public unsafe float ClientSidePositionErrorTolerance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 604); }
    }
}
