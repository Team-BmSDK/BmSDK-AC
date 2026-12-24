namespace BmSDK.Engine;

public partial class AICommandBase : BmSDK.StateObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.AICommandBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as AICommandBase.
    /// </summary>
    public static AICommandBase DefaultObject => (AICommandBase)StaticClass().DefaultObject;

    internal AICommandBase() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected AICommandBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AICommandBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AICommandBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_GetUtility;
    /// <summary>
    /// When determining the utility value one can think of it in these terms:
    /// <para/>
    /// <list type="bullet">
    /// <item>how important is doing this action compared to other actions</item>
    /// <item>how exciting is doing this action compared to other actions</item>
    /// </list>
    /// <para/>
    /// e.g. I have 2 idle actions; reading a newspaper and picking on a pedestrian. Picking on the pedestrian is more existing
    /// so it should be higher rated than reading the newspaper
    /// <para/>
    /// e.g. I have an action am drinking ambrosia and responding to a threat. In this case drinking ambrosia is really
    /// important. At the same importance as "EngageThreat" classification. So we will add EngageThreat.UtilityStartVal
    /// to our utilty score to represent that.
    /// <para/>
    /// Utility functions should be checking for the data that says whether or not something occured. They should NOT be
    /// checking for things like: If you were in an Idle Action and/or if your current Action has some property set.
    /// That is bad as that is causing undue coupling between Actions.
    /// <para/>
    /// Additionally, the Utilty Function rules all. Period.
    /// <para/>
    /// If things are not correctly occurring then the utility function is broken in some way.
    /// One should not try to set special bools on blackboard/controller/active state and then look for them
    /// <para/>
    /// If the current set of stimuli is not "valid" / "able to have data for the utility" then we need to
    /// more than likely add some generalized functionality to it.
    /// <para/>
    /// If that can not be done then we need to start along the "bool cloud" path in the stimulus struct But that should be the last option.
    /// </summary>
    public unsafe static int GetUtility(BmSDK.Engine.AIController InAI)
    {
        if (__fn_GetUtility?.IsValid != true) __fn_GetUtility = StaticClass().DefaultObject.FindFunction("GetUtility", true);
        var funcManaged = __fn_GetUtility;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InAI, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }
}
