namespace BmSDK;

public partial class StateObject : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Core.StateObject", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as StateObject.
    /// </summary>
    public static StateObject DefaultObject => (StateObject)StaticClass().DefaultObject;

    internal StateObject() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected StateObject(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<StateObject>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<StateObject>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_Disable;
    public unsafe virtual void Disable(BmSDK.FName ProbeFunc)
    {
        if (__fn_Disable?.IsValid != true) __fn_Disable = this.FindFunction("Disable", true);
        var funcManaged = __fn_Disable;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ProbeFunc, paramsPtr + 0);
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

    private static BmSDK.FName __name_ContinuedState;
    /// <summary>
    /// Called on the state that is no longer paused because of a PopState().
    /// </summary>
    public unsafe virtual void ContinuedState()
    {
        if (__name_ContinuedState.Index == 0) __name_ContinuedState = new("ContinuedState");
        var funcManaged = this.FindFunction(__name_ContinuedState, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PausedState;
    /// <summary>
    /// Called on the state that is being paused because of a PushState().
    /// </summary>
    public unsafe virtual void PausedState()
    {
        if (__name_PausedState.Index == 0) __name_PausedState = new("PausedState");
        var funcManaged = this.FindFunction(__name_PausedState, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PoppedState;
    /// <summary>
    /// Called immediately in the current state that is being popped off of the state stack, before the new state is activated.
    /// </summary>
    public unsafe virtual void PoppedState()
    {
        if (__name_PoppedState.Index == 0) __name_PoppedState = new("PoppedState");
        var funcManaged = this.FindFunction(__name_PoppedState, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PushedState;
    /// <summary>
    /// Called immediately in the new state that was pushed onto the state stack, before any state code is executed.
    /// </summary>
    public unsafe virtual void PushedState()
    {
        if (__name_PushedState.Index == 0) __name_PushedState = new("PushedState");
        var funcManaged = this.FindFunction(__name_PushedState, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndState;
    /// <summary>
    /// Called immediately before going out of the current state, while within the GotoState() call that caused the state change, and before BeginState() is called within the new state.
    /// </summary>
    public unsafe virtual void EndState(BmSDK.FName NextStateName)
    {
        if (__name_EndState.Index == 0) __name_EndState = new("EndState");
        var funcManaged = this.FindFunction(__name_EndState, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NextStateName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BeginState;
    /// <summary>
    /// Called immediately when entering a state, while within the GotoState() call that caused the state change (before any state code is executed).
    /// </summary>
    public unsafe virtual void BeginState(BmSDK.FName PreviousStateName)
    {
        if (__name_BeginState.Index == 0) __name_BeginState = new("BeginState");
        var funcManaged = this.FindFunction(__name_BeginState, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PreviousStateName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpStateStack;
    /// <summary>
    /// Logs the current state stack for debugging purposes.
    /// </summary>
    public unsafe virtual void DumpStateStack()
    {
        if (__fn_DumpStateStack?.IsValid != true) __fn_DumpStateStack = this.FindFunction("DumpStateStack", true);
        var funcManaged = __fn_DumpStateStack;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_PopState;
    /// <summary>
    /// Pops the current pushed state, returning execution to the previous state at the same code point. Note: PopState() will have no effect if no state has been pushed onto the stack.
    /// <para/>
    /// This will call PoppedState when entering the state that was just pushed on the state stack. It will not call EndState.
    /// <br/>See: event PoppedState
    /// <br/>See: event PausedState
    /// </summary>
    /// <param name="bPopAll">
    /// optionally pop all states on the stack to the originally executing one
    /// </param>
    public unsafe virtual void PopState(bool bPopAll = default)
    {
        if (__fn_PopState?.IsValid != true) __fn_PopState = this.FindFunction("PopState", true);
        var funcManaged = __fn_PopState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPopAll, paramsPtr + 0);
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

    private static BmSDK.Function __fn_PushState;
    /// <summary>
    /// Pushes the new state onto the state stack, setting it as the current state until a matching PopState() is called. Note that multiple states may be pushed on top of each other. You may not push the same state multiple times.
    /// <para/>
    /// This will call PushedState when entering the state that was just pushed on the state stack. It will not call BeginState.
    /// <br/>See: event PushedState
    /// <br/>See: event ContinuedState
    /// </summary>
    /// <param name="NewState">
    /// name of the state to push on the stack
    /// </param>
    /// <param name="NewLabel">
    /// optional name of the state label to jump to
    /// </param>
    public unsafe virtual void PushState(BmSDK.FName NewState, BmSDK.FName NewLabel = default)
    {
        if (__fn_PushState?.IsValid != true) __fn_PushState = this.FindFunction("PushState", true);
        var funcManaged = __fn_PushState;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewLabel, paramsPtr + 8);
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

    private static BmSDK.Function __fn_GetStateName;
    /// <summary>
    /// Returns the current state name, useful for determining current state similar to IsInState. Note: This *doesn't* work with inherited states, in that it will only compare at the lowest state level.
    /// </summary>
    /// <returns>
    /// Name of the current state
    /// </returns>
    public unsafe virtual BmSDK.FName GetStateName()
    {
        if (__fn_GetStateName?.IsValid != true) __fn_GetStateName = this.FindFunction("GetStateName", true);
        var funcManaged = __fn_GetStateName;
        byte* paramsPtr = stackalloc byte[8];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsChildState;
    /// <summary>
    /// Returns true if TestState derives from TestParentState.
    /// </summary>
    public unsafe virtual bool IsChildState(BmSDK.FName TestState, BmSDK.FName TestParentState)
    {
        if (__fn_IsChildState?.IsValid != true) __fn_IsChildState = this.FindFunction("IsChildState", true);
        var funcManaged = __fn_IsChildState;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestParentState, paramsPtr + 8);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_IsInState;
    /// <summary>
    /// Checks the current state and determines whether or not this object is actively in the specified state. Note: This does work with inherited states.
    /// </summary>
    /// <param name="TestState">
    /// state to check for
    /// </param>
    /// <param name="bTestStateStack">
    /// check the state stack? (does *NOT* work with inherited states in the stack)
    /// </param>
    /// <returns>
    /// True if currently in TestState
    /// </returns>
    public unsafe virtual bool IsInState(BmSDK.FName TestState, bool bTestStateStack = default)
    {
        if (__fn_IsInState?.IsValid != true) __fn_IsInState = this.FindFunction("IsInState", true);
        var funcManaged = __fn_IsInState;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTestStateStack, paramsPtr + 8);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GotoState;
    /// <summary>
    /// Transitions to the desired state and label if specified, generating the EndState event in the current state if applicable and BeginState in the new state, unless transitioning to the same state.
    /// </summary>
    /// <param name="NewState">
    /// new state to transition to
    /// </param>
    /// <param name="Label">
    /// optional Label to jump to
    /// </param>
    /// <param name="bForceEvents">
    /// optionally force EndState/BeginState to be called even if transitioning to the same state.
    /// </param>
    /// <param name="bKeepStack">
    /// prevents state stack from being cleared
    /// </param>
    public unsafe virtual void GotoState(BmSDK.FName NewState = default, BmSDK.FName Label = default, bool bForceEvents = default, bool bKeepStack = default)
    {
        if (__fn_GotoState?.IsValid != true) __fn_GotoState = this.FindFunction("GotoState", true);
        var funcManaged = __fn_GotoState;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceEvents, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKeepStack, paramsPtr + 20);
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

    public unsafe System.IntPtr StateFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }
}
