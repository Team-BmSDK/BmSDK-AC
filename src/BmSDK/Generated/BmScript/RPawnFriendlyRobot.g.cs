#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnFriendlyRobot<br/>
/// (size = 2808)
/// (flags = 10485814)
/// </summary>
public partial class RPawnFriendlyRobot : BmSDK.BmGame.RPawnFriendlyRobotBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnFriendlyRobot", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnFriendlyRobot.
    /// </summary>
    public static RPawnFriendlyRobot DefaultObject => (RPawnFriendlyRobot)StaticClass().DefaultObject;

    internal RPawnFriendlyRobot() { }

    /// <summary>
    /// Constructs a new RPawnFriendlyRobot
    /// </summary>
    public RPawnFriendlyRobot(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnFriendlyRobot(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnFriendlyRobot>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetBrainElectricityActive;
    /// <summary>
    /// Function: SetBrainElectricityActive
    /// </summary>
    public unsafe virtual void SetBrainElectricityActive(bool make_active)
    {
        if (__fn_SetBrainElectricityActive?.IsValid != true) __fn_SetBrainElectricityActive = this.FindFunction("SetBrainElectricityActive", true);
        var funcManaged = __fn_SetBrainElectricityActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(make_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExplodeFx;
    /// <summary>
    /// Function: ExplodeFx
    /// </summary>
    public unsafe virtual void ExplodeFx()
    {
        if (__fn_ExplodeFx?.IsValid != true) __fn_ExplodeFx = this.FindFunction("ExplodeFx", true);
        var funcManaged = __fn_ExplodeFx;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ScanComplete;
    /// <summary>
    /// Function: ScanComplete
    /// </summary>
    public unsafe override void ScanComplete()
    {
        if (__name_ScanComplete.Index == 0) __name_ScanComplete = new("ScanComplete");
        var funcManaged = this.FindFunction(__name_ScanComplete, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInDisabledState;
    /// <summary>
    /// Function: SetInDisabledState
    /// </summary>
    public unsafe virtual void SetInDisabledState()
    {
        if (__fn_SetInDisabledState?.IsValid != true) __fn_SetInDisabledState = this.FindFunction("SetInDisabledState", true);
        var funcManaged = __fn_SetInDisabledState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ScanningBegins;
    /// <summary>
    /// Function: ScanningBegins
    /// </summary>
    public unsafe override void ScanningBegins()
    {
        if (__name_ScanningBegins.Index == 0) __name_ScanningBegins = new("ScanningBegins");
        var funcManaged = this.FindFunction(__name_ScanningBegins, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetInXrayMode;
    /// <summary>
    /// Function: SetInXrayMode
    /// </summary>
    public unsafe override void SetInXrayMode(bool show, bool bForceOff)
    {
        if (__name_SetInXrayMode.Index == 0) __name_SetInXrayMode = new("SetInXrayMode");
        var funcManaged = this.FindFunction(__name_SetInXrayMode, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(show, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceOff, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InitDisabledRobot;
    /// <summary>
    /// Function: InitDisabledRobot
    /// </summary>
    public unsafe override void InitDisabledRobot()
    {
        if (__name_InitDisabledRobot.Index == 0) __name_InitDisabledRobot = new("InitDisabledRobot");
        var funcManaged = this.FindFunction(__name_InitDisabledRobot, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InitRobot;
    /// <summary>
    /// Function: InitRobot
    /// </summary>
    public unsafe override void InitRobot()
    {
        if (__name_InitRobot.Index == 0) __name_InitRobot = new("InitRobot");
        var funcManaged = this.FindFunction(__name_InitRobot, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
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
    /// ObjectProperty: EyeMaterialConstant
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant EyeMaterialConstant
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 2788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2788); }
    }

    /// <summary>
    /// ComponentProperty: BrainElectricityFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent BrainElectricityFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 2792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2792); }
    }

    /// <summary>
    /// BoolProperty: bBrainElectricityActive
    /// </summary>
    public unsafe bool bBrainElectricityActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2796) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2796); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 2796); }
    }

    /// <summary>
    /// ObjectProperty: ExplosionFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem ExplosionFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 2800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2800); }
    }

    /// <summary>
    /// ObjectProperty: ExplosionSound
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent ExplosionSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 2804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2804); }
    }
}
