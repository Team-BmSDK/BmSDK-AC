namespace BmSDK.Engine;

/// <summary>
/// Base class for all condition sequence objects which act as switch constructs.
/// </summary>
public partial class SeqCond_SwitchBase : BmSDK.Engine.SequenceCondition, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.SeqCond_SwitchBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as SeqCond_SwitchBase.
    /// </summary>
    public static SeqCond_SwitchBase DefaultObject => (SeqCond_SwitchBase)StaticClass().DefaultObject;

    internal SeqCond_SwitchBase() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected SeqCond_SwitchBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqCond_SwitchBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_RemoveValueEntry;
    /// <summary>
    /// Remove an element from this switch's value array at the specified index.
    /// </summary>
    public unsafe virtual void RemoveValueEntry(int RemoveIndex)
    {
        if (__name_RemoveValueEntry.Index == 0) __name_RemoveValueEntry = new("RemoveValueEntry");
        var funcManaged = this.FindFunction(__name_RemoveValueEntry, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemoveIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InsertValueEntry;
    /// <summary>
    /// Insert an empty element into this switch's value array at the specified index.
    /// </summary>
    public unsafe virtual void InsertValueEntry(int InsertIndex)
    {
        if (__name_InsertValueEntry.Index == 0) __name_InsertValueEntry = new("InsertValueEntry");
        var funcManaged = this.FindFunction(__name_InsertValueEntry, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InsertIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsFallThruEnabled;
    /// <summary>
    /// Returns whether fall through is enabled for the specified case value.
    /// </summary>
    public unsafe virtual bool IsFallThruEnabled(int ValueIndex)
    {
        if (__name_IsFallThruEnabled.Index == 0) __name_IsFallThruEnabled = new("IsFallThruEnabled");
        var funcManaged = this.FindFunction(__name_IsFallThruEnabled, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ValueIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_VerifyDefaultCaseValue;
    /// <summary>
    /// Ensures that the last item in the value array represents the "default" item. Child classes should override this method to ensure that
    /// their value array stays synchronized with the OutputLinks array.
    /// </summary>
    public unsafe virtual void VerifyDefaultCaseValue()
    {
        if (__name_VerifyDefaultCaseValue.Index == 0) __name_VerifyDefaultCaseValue = new("VerifyDefaultCaseValue");
        var funcManaged = this.FindFunction(__name_VerifyDefaultCaseValue, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }
}
