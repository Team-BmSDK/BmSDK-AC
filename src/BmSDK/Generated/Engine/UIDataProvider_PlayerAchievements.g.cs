namespace BmSDK.Engine;

/// <summary>
/// This class is responsible for providing access to information about the achievements available to the player
/// </summary>
public partial class UIDataProvider_PlayerAchievements : BmSDK.Engine.UIDataProvider_OnlinePlayerDataBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIDataProvider_PlayerAchievements", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIDataProvider_PlayerAchievements.
    /// </summary>
    public static UIDataProvider_PlayerAchievements DefaultObject => (UIDataProvider_PlayerAchievements)StaticClass().DefaultObject;

    internal UIDataProvider_PlayerAchievements() { }

    /// <summary>
    /// Constructs a new UIDataProvider_PlayerAchievements
    /// </summary>
    public UIDataProvider_PlayerAchievements(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UIDataProvider_PlayerAchievements Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIDataProvider_PlayerAchievements(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_PlayerAchievements>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_UpdateAchievements;
    /// <summary>
    /// Queries the online service for the player's list of achievements.
    /// </summary>
    public unsafe virtual void UpdateAchievements()
    {
        if (__fn_UpdateAchievements?.IsValid != true) __fn_UpdateAchievements = this.FindFunction("UpdateAchievements", true);
        var funcManaged = __fn_UpdateAchievements;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginChange;
    /// <summary>
    /// Handlers for the player's login changed delegate. Refreshes the list of achievements.
    /// </summary>
    /// <param name="LocalUserNum">
    /// the player that logged in/out
    /// </param>
    public unsafe virtual void OnLoginChange(byte LocalUserNum)
    {
        if (__fn_OnLoginChange?.IsValid != true) __fn_OnLoginChange = this.FindFunction("OnLoginChange", true);
        var funcManaged = __fn_OnLoginChange;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnUnregister;
    /// <summary>
    /// Clears our delegate for getting login change notifications
    /// </summary>
    public unsafe override void OnUnregister()
    {
        if (__name_OnUnregister.Index == 0) __name_OnUnregister = new("OnUnregister");
        var funcManaged = this.FindFunction(__name_OnUnregister, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnRegister;
    /// <summary>
    /// Binds the player to this provider. Starts the async friends list gathering
    /// </summary>
    /// <param name="InPlayer">
    /// the player that we are retrieving friends for
    /// </param>
    public unsafe override void OnRegister(BmSDK.Engine.LocalPlayer InPlayer)
    {
        if (__name_OnRegister.Index == 0) __name_OnRegister = new("OnRegister");
        var funcManaged = this.FindFunction(__name_OnRegister, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnPlayerAchievementUnlocked;
    /// <summary>
    /// Handler for online service's callback for the player unlocking an achievement.
    /// </summary>
    public unsafe virtual void OnPlayerAchievementUnlocked(bool bWasSuccessful)
    {
        if (__fn_OnPlayerAchievementUnlocked?.IsValid != true) __fn_OnPlayerAchievementUnlocked = this.FindFunction("OnPlayerAchievementUnlocked", true);
        var funcManaged = __fn_OnPlayerAchievementUnlocked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnPlayerAchievementsChanged;
    /// <summary>
    /// Called when the async achievements read has completed
    /// </summary>
    /// <param name="TitleId">
    /// the title id that the read was for (0 means current title)
    /// </param>
    public unsafe virtual void OnPlayerAchievementsChanged(int TitleId)
    {
        if (__fn_OnPlayerAchievementsChanged?.IsValid != true) __fn_OnPlayerAchievementsChanged = this.FindFunction("OnPlayerAchievementsChanged", true);
        var funcManaged = __fn_OnPlayerAchievementsChanged;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TitleId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PopulateAchievementIcons;
    /// <summary>
    /// Loads the achievement icons from the .ini and applies them to the list of achievements.
    /// </summary>
    public unsafe virtual void PopulateAchievementIcons()
    {
        if (__name_PopulateAchievementIcons.Index == 0) __name_PopulateAchievementIcons = new("PopulateAchievementIcons");
        var funcManaged = this.FindFunction(__name_PopulateAchievementIcons, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FAchievementDetails> Achievements
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FAchievementDetails>>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }
}
