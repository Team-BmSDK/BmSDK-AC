#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RSpecialMoveInstance_HarpoonDragBoat<br/>
/// (size = 688)
/// (flags = 10485778)
/// </summary>
public partial class RSpecialMoveInstance_HarpoonDragBoat : BmSDK.BmGame.RSpecialMoveInstance_HarpoonDragBoatBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSpecialMoveInstance_HarpoonDragBoat", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSpecialMoveInstance_HarpoonDragBoat.
    /// </summary>
    public static RSpecialMoveInstance_HarpoonDragBoat DefaultObject => (RSpecialMoveInstance_HarpoonDragBoat)StaticClass().DefaultObject;

    internal RSpecialMoveInstance_HarpoonDragBoat() { }

    /// <summary>
    /// Constructs a new RSpecialMoveInstance_HarpoonDragBoat
    /// </summary>
    public RSpecialMoveInstance_HarpoonDragBoat(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSpecialMoveInstance_HarpoonDragBoat(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSpecialMoveInstance_HarpoonDragBoat>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GetHelpPrompt;
    /// <summary>
    /// Function: GetHelpPrompt
    /// </summary>
    public unsafe override void GetHelpPrompt(BmSDK.BmGame.RHUDPrompt HelpPrompt, bool bKismetHelpOn)
    {
        if (__name_GetHelpPrompt.Index == 0) __name_GetHelpPrompt = new("GetHelpPrompt");
        var funcManaged = this.FindFunction(__name_GetHelpPrompt, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HelpPrompt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKismetHelpOn, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandleAction;
    /// <summary>
    /// Function: HandleAction
    /// </summary>
    public unsafe override void HandleAction(BmSDK.FName ActionName)
    {
        if (__name_HandleAction.Index == 0) __name_HandleAction = new("HandleAction");
        var funcManaged = this.FindFunction(__name_HandleAction, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActionName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CancelSpecialMove;
    /// <summary>
    /// Function: CancelSpecialMove
    /// </summary>
    public unsafe override void CancelSpecialMove(BmSDK.BmGame.RSpecialMoveConfig NextSpecialMove)
    {
        if (__name_CancelSpecialMove.Index == 0) __name_CancelSpecialMove = new("CancelSpecialMove");
        var funcManaged = this.FindFunction(__name_CancelSpecialMove, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NextSpecialMove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FinishSpecialMove;
    /// <summary>
    /// Function: FinishSpecialMove
    /// </summary>
    public unsafe override void FinishSpecialMove()
    {
        if (__name_FinishSpecialMove.Index == 0) __name_FinishSpecialMove = new("FinishSpecialMove");
        var funcManaged = this.FindFunction(__name_FinishSpecialMove, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetRopeEndLoc;
    /// <summary>
    /// Function: GetRopeEndLoc
    /// </summary>
    public unsafe override System.Numerics.Vector3 GetRopeEndLoc()
    {
        if (__name_GetRopeEndLoc.Index == 0) __name_GetRopeEndLoc = new("GetRopeEndLoc");
        var funcManaged = this.FindFunction(__name_GetRopeEndLoc, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RopeObstructed;
    /// <summary>
    /// Function: RopeObstructed
    /// </summary>
    public unsafe virtual void RopeObstructed()
    {
        if (__fn_RopeObstructed?.IsValid != true) __fn_RopeObstructed = this.FindFunction("RopeObstructed", true);
        var funcManaged = __fn_RopeObstructed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReleaseClaws;
    /// <summary>
    /// Function: ReleaseClaws
    /// </summary>
    public unsafe override void ReleaseClaws()
    {
        if (__name_ReleaseClaws.Index == 0) __name_ReleaseClaws = new("ReleaseClaws");
        var funcManaged = this.FindFunction(__name_ReleaseClaws, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateRope;
    /// <summary>
    /// Function: UpdateRope
    /// </summary>
    public unsafe override void UpdateRope(float DeltaTime)
    {
        if (__name_UpdateRope.Index == 0) __name_UpdateRope = new("UpdateRope");
        var funcManaged = this.FindFunction(__name_UpdateRope, false);
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DragObjectEndingNotCancelled;
    /// <summary>
    /// Function: DragObjectEndingNotCancelled
    /// </summary>
    public unsafe override void DragObjectEndingNotCancelled()
    {
        if (__name_DragObjectEndingNotCancelled.Index == 0) __name_DragObjectEndingNotCancelled = new("DragObjectEndingNotCancelled");
        var funcManaged = this.FindFunction(__name_DragObjectEndingNotCancelled, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsRopeTooShort;
    /// <summary>
    /// Function: IsRopeTooShort
    /// </summary>
    public unsafe override bool IsRopeTooShort()
    {
        if (__name_IsRopeTooShort.Index == 0) __name_IsRopeTooShort = new("IsRopeTooShort");
        var funcManaged = this.FindFunction(__name_IsRopeTooShort, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopPull;
    /// <summary>
    /// Function: StopPull
    /// </summary>
    public unsafe virtual void StopPull()
    {
        if (__fn_StopPull?.IsValid != true) __fn_StopPull = this.FindFunction("StopPull", true);
        var funcManaged = __fn_StopPull;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartPull;
    /// <summary>
    /// Function: StartPull
    /// </summary>
    public unsafe override void StartPull()
    {
        if (__name_StartPull.Index == 0) __name_StartPull = new("StartPull");
        var funcManaged = this.FindFunction(__name_StartPull, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBoat;
    /// <summary>
    /// Function: GetBoat
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RFloatingRaft GetBoat()
    {
        if (__fn_GetBoat?.IsValid != true) __fn_GetBoat = this.FindFunction("GetBoat", true);
        var funcManaged = __fn_GetBoat;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RFloatingRaft>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetupRope;
    /// <summary>
    /// Function: SetupRope
    /// </summary>
    public unsafe override void SetupRope()
    {
        if (__name_SetupRope.Index == 0) __name_SetupRope = new("SetupRope");
        var funcManaged = this.FindFunction(__name_SetupRope, false);
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// FloatProperty: CurrentForce
    /// </summary>
    public unsafe float CurrentForce
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 656); }
    }

    /// <summary>
    /// BoolProperty: bApplyingForce
    /// </summary>
    public unsafe bool bApplyingForce
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 660); }
    }

    /// <summary>
    /// BoolProperty: bWaitingToReleaseCrouch
    /// </summary>
    public unsafe bool bWaitingToReleaseCrouch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 660); }
    }

    /// <summary>
    /// StructProperty: FixedConstraintLocation
    /// </summary>
    public unsafe ref System.Numerics.Vector3 FixedConstraintLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 664);

    /// <summary>
    /// StructProperty: BoatConstraintOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector3 BoatConstraintOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 676);
}
