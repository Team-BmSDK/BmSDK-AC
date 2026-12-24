namespace BmSDK.Engine;

/// <summary>
/// This is the PhysicalMaterialPropertyBase which the PhysicalMaterial has.
/// Individual games should derive their own MyGamPhysicalMaterialProperty.
/// <para/>
/// Then inside that object you can either have a bunch of properties or have it
/// point to your game specific objects.
/// <para/>
/// (e.g. You have have impact sounds and impact effects for all of the weapons
/// in your game. So you have an .uc object which contains the data needed per
/// material type and then you have your MyGamePhysicalMaterialProperty point to
/// that. )
/// <para/>
/// class MyGamePhysicalMaterialProperty extends PhysicalMaterialPropertyBase
/// editinlinenew;
/// <para/>
/// var() editinline MyGameSpecificImpactEffects ImpactEffects;
/// var() editinline MyGameSpecificImpactSounds ImpactSounds;
/// </summary>
public partial class PhysicalMaterialPropertyBase : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.PhysicalMaterialPropertyBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as PhysicalMaterialPropertyBase.
    /// </summary>
    public static PhysicalMaterialPropertyBase DefaultObject => (PhysicalMaterialPropertyBase)StaticClass().DefaultObject;

    internal PhysicalMaterialPropertyBase() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected PhysicalMaterialPropertyBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PhysicalMaterialPropertyBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

}
