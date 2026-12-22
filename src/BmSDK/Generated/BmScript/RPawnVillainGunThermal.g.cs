#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnVillainGunThermal<br/>
/// (size = 3672)
/// (flags = 10485814)
/// </summary>
public partial class RPawnVillainGunThermal : BmSDK.BmScript.RPawnVillainGun, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnVillainGunThermal", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnVillainGunThermal.
    /// </summary>
    public static RPawnVillainGunThermal DefaultObject => (RPawnVillainGunThermal)StaticClass().DefaultObject;

    internal RPawnVillainGunThermal() { }

    /// <summary>
    /// Constructs a new RPawnVillainGunThermal
    /// </summary>
    public RPawnVillainGunThermal(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnVillainGunThermal(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainGunThermal>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GetGargoyleScanFX;
    /// <summary>
    /// Function: GetGargoyleScanFX
    /// </summary>
    public unsafe override BmSDK.Engine.ParticleSystem GetGargoyleScanFX()
    {
        if (__name_GetGargoyleScanFX.Index == 0) __name_GetGargoyleScanFX = new("GetGargoyleScanFX");
        var funcManaged = this.FindFunction(__name_GetGargoyleScanFX, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetThermalAnimset;
    /// <summary>
    /// Function: GetThermalAnimset
    /// </summary>
    public unsafe override BmSDK.Engine.AnimSet GetThermalAnimset()
    {
        if (__name_GetThermalAnimset.Index == 0) __name_GetThermalAnimset = new("GetThermalAnimset");
        var funcManaged = this.FindFunction(__name_GetThermalAnimset, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_PlayGoggleOffSFX;
    /// <summary>
    /// Function: PlayGoggleOffSFX
    /// </summary>
    public unsafe override void PlayGoggleOffSFX()
    {
        if (__name_PlayGoggleOffSFX.Index == 0) __name_PlayGoggleOffSFX = new("PlayGoggleOffSFX");
        var funcManaged = this.FindFunction(__name_PlayGoggleOffSFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FakeThermalSwitchOff;
    /// <summary>
    /// Function: FakeThermalSwitchOff
    /// </summary>
    public unsafe virtual void FakeThermalSwitchOff()
    {
        if (__fn_FakeThermalSwitchOff?.IsValid != true) __fn_FakeThermalSwitchOff = this.FindFunction("FakeThermalSwitchOff", true);
        var funcManaged = __fn_FakeThermalSwitchOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FakeThermalSwitchOn;
    /// <summary>
    /// Function: FakeThermalSwitchOn
    /// </summary>
    public unsafe virtual void FakeThermalSwitchOn()
    {
        if (__fn_FakeThermalSwitchOn?.IsValid != true) __fn_FakeThermalSwitchOn = this.FindFunction("FakeThermalSwitchOn", true);
        var funcManaged = __fn_FakeThermalSwitchOn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayGoggleOnSFX;
    /// <summary>
    /// Function: PlayGoggleOnSFX
    /// </summary>
    public unsafe override void PlayGoggleOnSFX()
    {
        if (__name_PlayGoggleOnSFX.Index == 0) __name_PlayGoggleOnSFX = new("PlayGoggleOnSFX");
        var funcManaged = this.FindFunction(__name_PlayGoggleOnSFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddPawnProps;
    /// <summary>
    /// Function: AddPawnProps
    /// </summary>
    public unsafe override void AddPawnProps()
    {
        if (__name_AddPawnProps.Index == 0) __name_AddPawnProps = new("AddPawnProps");
        var funcManaged = this.FindFunction(__name_AddPawnProps, false);
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostInitCharacter;
    /// <summary>
    /// Function: PostInitCharacter
    /// </summary>
    public unsafe override void PostInitCharacter()
    {
        if (__name_PostInitCharacter.Index == 0) __name_PostInitCharacter = new("PostInitCharacter");
        var funcManaged = this.FindFunction(__name_PostInitCharacter, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// NameProperty: ThermalSocket
    /// </summary>
    public unsafe BmSDK.FName ThermalSocket
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3652); }
    }

    /// <summary>
    /// ObjectProperty: VisionOnSFX
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent VisionOnSFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 3660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3660); }
    }

    /// <summary>
    /// ObjectProperty: VisionOffSFX
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent VisionOffSFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 3664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3664); }
    }

    /// <summary>
    /// ObjectProperty: GargoyleScanSystem
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem GargoyleScanSystem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3668); }
    }
}
