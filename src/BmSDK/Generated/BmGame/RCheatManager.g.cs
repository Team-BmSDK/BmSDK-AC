#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RCheatManager<br/>
/// (size = 80)
/// (flags = 54)
/// </summary>
public partial class RCheatManager : BmSDK.Engine.CheatManager, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RCheatManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RCheatManager.
    /// </summary>
    public static RCheatManager DefaultObject => (RCheatManager)StaticClass().DefaultObject;

    internal RCheatManager() { }

    /// <summary>
    /// Constructs a new RCheatManager
    /// </summary>
    public RCheatManager(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RCheatManager Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RCheatManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCheatManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCheatManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_TestStatsRevenge;
    /// <summary>
    /// Function: TestStatsRevenge
    /// </summary>
    public unsafe virtual void TestStatsRevenge(int Batman, int Catwoman, int Robin, int Nightwing)
    {
        if (__name_TestStatsRevenge.Index == 0) __name_TestStatsRevenge = new("TestStatsRevenge");
        var funcManaged = this.FindFunction(__name_TestStatsRevenge, false);
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Batman, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Catwoman, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Robin, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Nightwing, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsUpgrades;
    /// <summary>
    /// Function: TestStatsUpgrades
    /// </summary>
    public unsafe virtual void TestStatsUpgrades(int Batman, int Catwoman)
    {
        if (__name_TestStatsUpgrades.Index == 0) __name_TestStatsUpgrades = new("TestStatsUpgrades");
        var funcManaged = this.FindFunction(__name_TestStatsUpgrades, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Batman, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Catwoman, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsRiddlerGrid100;
    /// <summary>
    /// Function: TestStatsRiddlerGrid100
    /// </summary>
    public unsafe virtual void TestStatsRiddlerGrid100()
    {
        if (__name_TestStatsRiddlerGrid100.Index == 0) __name_TestStatsRiddlerGrid100 = new("TestStatsRiddlerGrid100");
        var funcManaged = this.FindFunction(__name_TestStatsRiddlerGrid100, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsRiddlerGrid;
    /// <summary>
    /// Function: TestStatsRiddlerGrid
    /// </summary>
    public unsafe virtual void TestStatsRiddlerGrid(int Batman, int Catwoman)
    {
        if (__name_TestStatsRiddlerGrid.Index == 0) __name_TestStatsRiddlerGrid = new("TestStatsRiddlerGrid");
        var funcManaged = this.FindFunction(__name_TestStatsRiddlerGrid, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Batman, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Catwoman, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsClearRiddlerGrid;
    /// <summary>
    /// Function: TestStatsClearRiddlerGrid
    /// </summary>
    public unsafe virtual void TestStatsClearRiddlerGrid()
    {
        if (__name_TestStatsClearRiddlerGrid.Index == 0) __name_TestStatsClearRiddlerGrid = new("TestStatsClearRiddlerGrid");
        var funcManaged = this.FindFunction(__name_TestStatsClearRiddlerGrid, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsCWLoot;
    /// <summary>
    /// Function: TestStatsCWLoot
    /// </summary>
    public unsafe virtual void TestStatsCWLoot(int Quantity)
    {
        if (__name_TestStatsCWLoot.Index == 0) __name_TestStatsCWLoot = new("TestStatsCWLoot");
        var funcManaged = this.FindFunction(__name_TestStatsCWLoot, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Quantity, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsSide100;
    /// <summary>
    /// Function: TestStatsSide100
    /// </summary>
    public unsafe virtual void TestStatsSide100()
    {
        if (__name_TestStatsSide100.Index == 0) __name_TestStatsSide100 = new("TestStatsSide100");
        var funcManaged = this.FindFunction(__name_TestStatsSide100, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsSide;
    /// <summary>
    /// Function: TestStatsSide
    /// </summary>
    public unsafe virtual void TestStatsSide(int Azrael, int Bane, int Deadshot, int Hush, int Hatter, int Nora, int Riddler, int Zsasz, int ARTrain, int Iceberg, int Freeze, int Bullies)
    {
        if (__name_TestStatsSide.Index == 0) __name_TestStatsSide = new("TestStatsSide");
        var funcManaged = this.FindFunction(__name_TestStatsSide, false);
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Azrael, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Bane, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Deadshot, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Hush, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Hatter, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Nora, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Riddler, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Zsasz, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ARTrain, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Iceberg, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Freeze, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Bullies, paramsPtr + 44);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TestStatsStory;
    /// <summary>
    /// Function: TestStatsStory
    /// </summary>
    public unsafe virtual void TestStatsStory(int Percentage)
    {
        if (__name_TestStatsStory.Index == 0) __name_TestStatsStory = new("TestStatsStory");
        var funcManaged = this.FindFunction(__name_TestStatsStory, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Percentage, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GFxSafeFrame;
    /// <summary>
    /// Function: GFxSafeFrame
    /// </summary>
    public unsafe virtual void GFxSafeFrame(bool bShow)
    {
        if (__name_GFxSafeFrame.Index == 0) __name_GFxSafeFrame = new("GFxSafeFrame");
        var funcManaged = this.FindFunction(__name_GFxSafeFrame, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShow, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpamBatarangs;
    /// <summary>
    /// Function: SpamBatarangs
    /// </summary>
    public unsafe virtual void SpamBatarangs()
    {
        if (__fn_SpamBatarangs?.IsValid != true) __fn_SpamBatarangs = this.FindFunction("SpamBatarangs", true);
        var funcManaged = __fn_SpamBatarangs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MassJam;
    /// <summary>
    /// Function: MassJam
    /// </summary>
    public unsafe virtual void MassJam()
    {
        if (__fn_MassJam?.IsValid != true) __fn_MassJam = this.FindFunction("MassJam", true);
        var funcManaged = __fn_MassJam;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOffSickness;
    /// <summary>
    /// Function: TurnOffSickness
    /// </summary>
    public unsafe virtual void TurnOffSickness()
    {
        if (__fn_TurnOffSickness?.IsValid != true) __fn_TurnOffSickness = this.FindFunction("TurnOffSickness", true);
        var funcManaged = __fn_TurnOffSickness;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestBatmanInc;
    /// <summary>
    /// Function: TestBatmanInc
    /// </summary>
    public unsafe virtual void TestBatmanInc()
    {
        if (__fn_TestBatmanInc?.IsValid != true) __fn_TestBatmanInc = this.FindFunction("TestBatmanInc", true);
        var funcManaged = __fn_TestBatmanInc;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RiddlerPickupDebug;
    /// <summary>
    /// Function: RiddlerPickupDebug
    /// </summary>
    public unsafe virtual void RiddlerPickupDebug()
    {
        if (__fn_RiddlerPickupDebug?.IsValid != true) __fn_RiddlerPickupDebug = this.FindFunction("RiddlerPickupDebug", true);
        var funcManaged = __fn_RiddlerPickupDebug;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpPDat;
    /// <summary>
    /// Function: DumpPDat
    /// </summary>
    public unsafe virtual void DumpPDat()
    {
        if (__fn_DumpPDat?.IsValid != true) __fn_DumpPDat = this.FindFunction("DumpPDat", true);
        var funcManaged = __fn_DumpPDat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RiddlerRevealItems;
    /// <summary>
    /// Function: RiddlerRevealItems
    /// </summary>
    public unsafe virtual void RiddlerRevealItems(BmSDK.FString MapName = default)
    {
        if (__fn_RiddlerRevealItems?.IsValid != true) __fn_RiddlerRevealItems = this.FindFunction("RiddlerRevealItems", true);
        var funcManaged = __fn_RiddlerRevealItems;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerHeatConcealEffect;
    /// <summary>
    /// Function: TriggerHeatConcealEffect
    /// </summary>
    public unsafe virtual void TriggerHeatConcealEffect()
    {
        if (__fn_TriggerHeatConcealEffect?.IsValid != true) __fn_TriggerHeatConcealEffect = this.FindFunction("TriggerHeatConcealEffect", true);
        var funcManaged = __fn_TriggerHeatConcealEffect;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddScreenShake;
    /// <summary>
    /// Function: AddScreenShake
    /// </summary>
    public unsafe virtual void AddScreenShake(float Strength = default)
    {
        if (__fn_AddScreenShake?.IsValid != true) __fn_AddScreenShake = this.FindFunction("AddScreenShake", true);
        var funcManaged = __fn_AddScreenShake;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Strength, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BmRagDoll;
    /// <summary>
    /// Function: BmRagDoll
    /// </summary>
    public unsafe virtual void BmRagDoll()
    {
        if (__fn_BmRagDoll?.IsValid != true) __fn_BmRagDoll = this.FindFunction("BmRagDoll", true);
        var funcManaged = __fn_BmRagDoll;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetControlType;
    /// <summary>
    /// Function: SetControlType
    /// </summary>
    public unsafe virtual void SetControlType(int Type)
    {
        if (__fn_SetControlType?.IsValid != true) __fn_SetControlType = this.FindFunction("SetControlType", true);
        var funcManaged = __fn_SetControlType;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Zsasz;
    /// <summary>
    /// Function: SetSideStoryDebug_Zsasz
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Zsasz(int Value)
    {
        if (__fn_SetSideStoryDebug_Zsasz?.IsValid != true) __fn_SetSideStoryDebug_Zsasz = this.FindFunction("SetSideStoryDebug_Zsasz", true);
        var funcManaged = __fn_SetSideStoryDebug_Zsasz;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Riddler;
    /// <summary>
    /// Function: SetSideStoryDebug_Riddler
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Riddler(int Value)
    {
        if (__fn_SetSideStoryDebug_Riddler?.IsValid != true) __fn_SetSideStoryDebug_Riddler = this.FindFunction("SetSideStoryDebug_Riddler", true);
        var funcManaged = __fn_SetSideStoryDebug_Riddler;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Nora;
    /// <summary>
    /// Function: SetSideStoryDebug_Nora
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Nora(int Value)
    {
        if (__fn_SetSideStoryDebug_Nora?.IsValid != true) __fn_SetSideStoryDebug_Nora = this.FindFunction("SetSideStoryDebug_Nora", true);
        var funcManaged = __fn_SetSideStoryDebug_Nora;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_MadHatter;
    /// <summary>
    /// Function: SetSideStoryDebug_MadHatter
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_MadHatter(int Value)
    {
        if (__fn_SetSideStoryDebug_MadHatter?.IsValid != true) __fn_SetSideStoryDebug_MadHatter = this.FindFunction("SetSideStoryDebug_MadHatter", true);
        var funcManaged = __fn_SetSideStoryDebug_MadHatter;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Hush;
    /// <summary>
    /// Function: SetSideStoryDebug_Hush
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Hush(int Value)
    {
        if (__fn_SetSideStoryDebug_Hush?.IsValid != true) __fn_SetSideStoryDebug_Hush = this.FindFunction("SetSideStoryDebug_Hush", true);
        var funcManaged = __fn_SetSideStoryDebug_Hush;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Deadshot;
    /// <summary>
    /// Function: SetSideStoryDebug_Deadshot
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Deadshot(int Value)
    {
        if (__fn_SetSideStoryDebug_Deadshot?.IsValid != true) __fn_SetSideStoryDebug_Deadshot = this.FindFunction("SetSideStoryDebug_Deadshot", true);
        var funcManaged = __fn_SetSideStoryDebug_Deadshot;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Bane;
    /// <summary>
    /// Function: SetSideStoryDebug_Bane
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Bane(int Value)
    {
        if (__fn_SetSideStoryDebug_Bane?.IsValid != true) __fn_SetSideStoryDebug_Bane = this.FindFunction("SetSideStoryDebug_Bane", true);
        var funcManaged = __fn_SetSideStoryDebug_Bane;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSideStoryDebug_Azrael;
    /// <summary>
    /// Function: SetSideStoryDebug_Azrael
    /// </summary>
    public unsafe virtual void SetSideStoryDebug_Azrael(int Value)
    {
        if (__fn_SetSideStoryDebug_Azrael?.IsValid != true) __fn_SetSideStoryDebug_Azrael = this.FindFunction("SetSideStoryDebug_Azrael", true);
        var funcManaged = __fn_SetSideStoryDebug_Azrael;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SS_Reveal;
    /// <summary>
    /// Function: SS_Reveal
    /// </summary>
    public unsafe virtual void SS_Reveal()
    {
        if (__fn_SS_Reveal?.IsValid != true) __fn_SS_Reveal = this.FindFunction("SS_Reveal", true);
        var funcManaged = __fn_SS_Reveal;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SS_Unlock;
    /// <summary>
    /// Function: SS_Unlock
    /// </summary>
    public unsafe virtual void SS_Unlock(bool bLock = default)
    {
        if (__fn_SS_Unlock?.IsValid != true) __fn_SS_Unlock = this.FindFunction("SS_Unlock", true);
        var funcManaged = __fn_SS_Unlock;
        byte* paramsPtr = stackalloc byte[13];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLock, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugLoadGame;
    /// <summary>
    /// Function: DebugLoadGame
    /// </summary>
    public unsafe virtual void DebugLoadGame()
    {
        if (__fn_DebugLoadGame?.IsValid != true) __fn_DebugLoadGame = this.FindFunction("DebugLoadGame", true);
        var funcManaged = __fn_DebugLoadGame;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CycleAIPhysWalking;
    /// <summary>
    /// Function: CycleAIPhysWalking
    /// </summary>
    public unsafe virtual void CycleAIPhysWalking()
    {
        if (__fn_CycleAIPhysWalking?.IsValid != true) __fn_CycleAIPhysWalking = this.FindFunction("CycleAIPhysWalking", true);
        var funcManaged = __fn_CycleAIPhysWalking;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpPawns;
    /// <summary>
    /// Function: DumpPawns
    /// </summary>
    public unsafe virtual void DumpPawns()
    {
        if (__fn_DumpPawns?.IsValid != true) __fn_DumpPawns = this.FindFunction("DumpPawns", true);
        var funcManaged = __fn_DumpPawns;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowVPointAttackCache;
    /// <summary>
    /// Function: ShowVPointAttackCache
    /// </summary>
    public unsafe virtual void ShowVPointAttackCache()
    {
        if (__fn_ShowVPointAttackCache?.IsValid != true) __fn_ShowVPointAttackCache = this.FindFunction("ShowVPointAttackCache", true);
        var funcManaged = __fn_ShowVPointAttackCache;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowProgress;
    /// <summary>
    /// Function: ShowProgress
    /// </summary>
    public unsafe virtual void ShowProgress()
    {
        if (__fn_ShowProgress?.IsValid != true) __fn_ShowProgress = this.FindFunction("ShowProgress", true);
        var funcManaged = __fn_ShowProgress;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SplitScreenMovieCapture;
    /// <summary>
    /// Function: SplitScreenMovieCapture
    /// </summary>
    public unsafe virtual void SplitScreenMovieCapture()
    {
        if (__fn_SplitScreenMovieCapture?.IsValid != true) __fn_SplitScreenMovieCapture = this.FindFunction("SplitScreenMovieCapture", true);
        var funcManaged = __fn_SplitScreenMovieCapture;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCamera2Pad;
    /// <summary>
    /// Function: DebugCamera2Pad
    /// </summary>
    public unsafe virtual void DebugCamera2Pad()
    {
        if (__fn_DebugCamera2Pad?.IsValid != true) __fn_DebugCamera2Pad = this.FindFunction("DebugCamera2Pad", true);
        var funcManaged = __fn_DebugCamera2Pad;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillMe;
    /// <summary>
    /// Function: KillMe
    /// </summary>
    public unsafe virtual void KillMe()
    {
        if (__fn_KillMe?.IsValid != true) __fn_KillMe = this.FindFunction("KillMe", true);
        var funcManaged = __fn_KillMe;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestLevelHidden;
    /// <summary>
    /// Function: TestLevelHidden
    /// </summary>
    public unsafe virtual void TestLevelHidden(BmSDK.FName LevelName, bool Value)
    {
        if (__fn_TestLevelHidden?.IsValid != true) __fn_TestLevelHidden = this.FindFunction("TestLevelHidden", true);
        var funcManaged = __fn_TestLevelHidden;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EraseAllLeaderBoards;
    /// <summary>
    /// Function: EraseAllLeaderBoards
    /// </summary>
    public unsafe virtual void EraseAllLeaderBoards()
    {
        if (__fn_EraseAllLeaderBoards?.IsValid != true) __fn_EraseAllLeaderBoards = this.FindFunction("EraseAllLeaderBoards", true);
        var funcManaged = __fn_EraseAllLeaderBoards;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EraseLeaderBoard;
    /// <summary>
    /// Function: EraseLeaderBoard
    /// </summary>
    public unsafe virtual void EraseLeaderBoard(int BoardID)
    {
        if (__fn_EraseLeaderBoard?.IsValid != true) __fn_EraseLeaderBoard = this.FindFunction("EraseLeaderBoard", true);
        var funcManaged = __fn_EraseLeaderBoard;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BoardID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EraseMeFromLeaderBoard;
    /// <summary>
    /// Function: EraseMeFromLeaderBoard
    /// </summary>
    public unsafe virtual void EraseMeFromLeaderBoard(int BoardID)
    {
        if (__fn_EraseMeFromLeaderBoard?.IsValid != true) __fn_EraseMeFromLeaderBoard = this.FindFunction("EraseMeFromLeaderBoard", true);
        var funcManaged = __fn_EraseMeFromLeaderBoard;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BoardID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHard;
    /// <summary>
    /// Function: SetHard
    /// </summary>
    public unsafe virtual void SetHard()
    {
        if (__fn_SetHard?.IsValid != true) __fn_SetHard = this.FindFunction("SetHard", true);
        var funcManaged = __fn_SetHard;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNormal;
    /// <summary>
    /// Function: SetNormal
    /// </summary>
    public unsafe virtual void SetNormal()
    {
        if (__fn_SetNormal?.IsValid != true) __fn_SetNormal = this.FindFunction("SetNormal", true);
        var funcManaged = __fn_SetNormal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetEasy;
    /// <summary>
    /// Function: SetEasy
    /// </summary>
    public unsafe virtual void SetEasy()
    {
        if (__fn_SetEasy?.IsValid != true) __fn_SetEasy = this.FindFunction("SetEasy", true);
        var funcManaged = __fn_SetEasy;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHardDifficulty;
    /// <summary>
    /// Function: SetHardDifficulty
    /// </summary>
    public unsafe virtual void SetHardDifficulty()
    {
        if (__fn_SetHardDifficulty?.IsValid != true) __fn_SetHardDifficulty = this.FindFunction("SetHardDifficulty", true);
        var funcManaged = __fn_SetHardDifficulty;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNormalDifficulty;
    /// <summary>
    /// Function: SetNormalDifficulty
    /// </summary>
    public unsafe virtual void SetNormalDifficulty()
    {
        if (__fn_SetNormalDifficulty?.IsValid != true) __fn_SetNormalDifficulty = this.FindFunction("SetNormalDifficulty", true);
        var funcManaged = __fn_SetNormalDifficulty;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetEasyDifficulty;
    /// <summary>
    /// Function: SetEasyDifficulty
    /// </summary>
    public unsafe virtual void SetEasyDifficulty()
    {
        if (__fn_SetEasyDifficulty?.IsValid != true) __fn_SetEasyDifficulty = this.FindFunction("SetEasyDifficulty", true);
        var funcManaged = __fn_SetEasyDifficulty;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestTargetCursor;
    /// <summary>
    /// Function: TestTargetCursor
    /// </summary>
    public unsafe virtual void TestTargetCursor(BmSDK.FString cursorstr, BmSDK.FString Str)
    {
        if (__fn_TestTargetCursor?.IsValid != true) __fn_TestTargetCursor = this.FindFunction("TestTargetCursor", true);
        var funcManaged = __fn_TestTargetCursor;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(cursorstr, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Str, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestScoreSetHP;
    /// <summary>
    /// Function: TestScoreSetHP
    /// </summary>
    public unsafe virtual void TestScoreSetHP(int InCurrent, int InMaximum)
    {
        if (__fn_TestScoreSetHP?.IsValid != true) __fn_TestScoreSetHP = this.FindFunction("TestScoreSetHP", true);
        var funcManaged = __fn_TestScoreSetHP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InCurrent, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InMaximum, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestScoreSetXP;
    /// <summary>
    /// Function: TestScoreSetXP
    /// </summary>
    public unsafe virtual void TestScoreSetXP(int InCurrent, int InMaximum)
    {
        if (__fn_TestScoreSetXP?.IsValid != true) __fn_TestScoreSetXP = this.FindFunction("TestScoreSetXP", true);
        var funcManaged = __fn_TestScoreSetXP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InCurrent, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InMaximum, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestScoreSetPoints;
    /// <summary>
    /// Function: TestScoreSetPoints
    /// </summary>
    public unsafe virtual void TestScoreSetPoints(int InCurrent)
    {
        if (__fn_TestScoreSetPoints?.IsValid != true) __fn_TestScoreSetPoints = this.FindFunction("TestScoreSetPoints", true);
        var funcManaged = __fn_TestScoreSetPoints;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InCurrent, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestScoreShow;
    /// <summary>
    /// Function: TestScoreShow
    /// </summary>
    public unsafe virtual void TestScoreShow(BmSDK.FString show)
    {
        if (__fn_TestScoreShow?.IsValid != true) __fn_TestScoreShow = this.FindFunction("TestScoreShow", true);
        var funcManaged = __fn_TestScoreShow;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(show, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestCombo;
    /// <summary>
    /// Function: TestCombo
    /// </summary>
    public unsafe virtual void TestCombo(int InValue, int PowerUpValue)
    {
        if (__fn_TestCombo?.IsValid != true) __fn_TestCombo = this.FindFunction("TestCombo", true);
        var funcManaged = __fn_TestCombo;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InValue, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PowerUpValue, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestZoomMode;
    /// <summary>
    /// Function: TestZoomMode
    /// </summary>
    public unsafe virtual void TestZoomMode(BmSDK.FString InString)
    {
        if (__fn_TestZoomMode?.IsValid != true) __fn_TestZoomMode = this.FindFunction("TestZoomMode", true);
        var funcManaged = __fn_TestZoomMode;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InString, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GiveRiddlerMap;
    /// <summary>
    /// Function: GiveRiddlerMap
    /// </summary>
    public unsafe virtual void GiveRiddlerMap()
    {
        if (__fn_GiveRiddlerMap?.IsValid != true) __fn_GiveRiddlerMap = this.FindFunction("GiveRiddlerMap", true);
        var funcManaged = __fn_GiveRiddlerMap;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockRiddler;
    /// <summary>
    /// Function: UnlockRiddler
    /// </summary>
    public unsafe virtual void UnlockRiddler()
    {
        if (__fn_UnlockRiddler?.IsValid != true) __fn_UnlockRiddler = this.FindFunction("UnlockRiddler", true);
        var funcManaged = __fn_UnlockRiddler;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockCatwomanEpisodes;
    /// <summary>
    /// Function: UnlockCatwomanEpisodes
    /// </summary>
    public unsafe virtual void UnlockCatwomanEpisodes(bool bJustCharacter = default)
    {
        if (__fn_UnlockCatwomanEpisodes?.IsValid != true) __fn_UnlockCatwomanEpisodes = this.FindFunction("UnlockCatwomanEpisodes", true);
        var funcManaged = __fn_UnlockCatwomanEpisodes;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bJustCharacter, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockTapes;
    /// <summary>
    /// Function: UnlockTapes
    /// </summary>
    public unsafe virtual void UnlockTapes()
    {
        if (__fn_UnlockTapes?.IsValid != true) __fn_UnlockTapes = this.FindFunction("UnlockTapes", true);
        var funcManaged = __fn_UnlockTapes;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockBios;
    /// <summary>
    /// Function: UnlockBios
    /// </summary>
    public unsafe virtual void UnlockBios()
    {
        if (__fn_UnlockBios?.IsValid != true) __fn_UnlockBios = this.FindFunction("UnlockBios", true);
        var funcManaged = __fn_UnlockBios;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockGallery;
    /// <summary>
    /// Function: UnlockGallery
    /// </summary>
    public unsafe virtual void UnlockGallery()
    {
        if (__fn_UnlockGallery?.IsValid != true) __fn_UnlockGallery = this.FindFunction("UnlockGallery", true);
        var funcManaged = __fn_UnlockGallery;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockTape;
    /// <summary>
    /// Function: UnlockTape
    /// </summary>
    public unsafe virtual void UnlockTape(int Id)
    {
        if (__fn_UnlockTape?.IsValid != true) __fn_UnlockTape = this.FindFunction("UnlockTape", true);
        var funcManaged = __fn_UnlockTape;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockCityStory;
    /// <summary>
    /// Function: UnlockCityStory
    /// </summary>
    public unsafe virtual void UnlockCityStory(int StoryId = default)
    {
        if (__fn_UnlockCityStory?.IsValid != true) __fn_UnlockCityStory = this.FindFunction("UnlockCityStory", true);
        var funcManaged = __fn_UnlockCityStory;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StoryId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockBio;
    /// <summary>
    /// Function: UnlockBio
    /// </summary>
    public unsafe virtual void UnlockBio(int Id)
    {
        if (__fn_UnlockBio?.IsValid != true) __fn_UnlockBio = this.FindFunction("UnlockBio", true);
        var funcManaged = __fn_UnlockBio;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockChallengeMode;
    /// <summary>
    /// Function: UnlockChallengeMode
    /// </summary>
    public unsafe virtual void UnlockChallengeMode()
    {
        if (__fn_UnlockChallengeMode?.IsValid != true) __fn_UnlockChallengeMode = this.FindFunction("UnlockChallengeMode", true);
        var funcManaged = __fn_UnlockChallengeMode;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockChallengeID;
    /// <summary>
    /// Function: UnlockChallengeID
    /// </summary>
    public unsafe virtual void UnlockChallengeID(int Id)
    {
        if (__fn_UnlockChallengeID?.IsValid != true) __fn_UnlockChallengeID = this.FindFunction("UnlockChallengeID", true);
        var funcManaged = __fn_UnlockChallengeID;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UCM;
    /// <summary>
    /// Function: UCM
    /// </summary>
    public unsafe virtual void UCM()
    {
        if (__fn_UCM?.IsValid != true) __fn_UCM = this.FindFunction("UCM", true);
        var funcManaged = __fn_UCM;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockCharacter;
    /// <summary>
    /// Function: UnlockCharacter
    /// </summary>
    public unsafe virtual void UnlockCharacter(BmSDK.FString CharName)
    {
        if (__fn_UnlockCharacter?.IsValid != true) __fn_UnlockCharacter = this.FindFunction("UnlockCharacter", true);
        var funcManaged = __fn_UnlockCharacter;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestAchievement;
    /// <summary>
    /// Function: TestAchievement
    /// </summary>
    public unsafe virtual void TestAchievement(int IDNumber)
    {
        if (__fn_TestAchievement?.IsValid != true) __fn_TestAchievement = this.FindFunction("TestAchievement", true);
        var funcManaged = __fn_TestAchievement;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IDNumber, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockAllAchievements;
    /// <summary>
    /// Function: UnlockAllAchievements
    /// </summary>
    public unsafe virtual void UnlockAllAchievements()
    {
        if (__fn_UnlockAllAchievements?.IsValid != true) __fn_UnlockAllAchievements = this.FindFunction("UnlockAllAchievements", true);
        var funcManaged = __fn_UnlockAllAchievements;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockWayneTech;
    /// <summary>
    /// Function: UnlockWayneTech
    /// </summary>
    public unsafe virtual void UnlockWayneTech()
    {
        if (__fn_UnlockWayneTech?.IsValid != true) __fn_UnlockWayneTech = this.FindFunction("UnlockWayneTech", true);
        var funcManaged = __fn_UnlockWayneTech;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockAll;
    /// <summary>
    /// Function: UnlockAll
    /// </summary>
    public unsafe virtual void UnlockAll()
    {
        if (__fn_UnlockAll?.IsValid != true) __fn_UnlockAll = this.FindFunction("UnlockAll", true);
        var funcManaged = __fn_UnlockAll;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UA;
    /// <summary>
    /// Function: UA
    /// </summary>
    public unsafe virtual void UA()
    {
        if (__fn_UA?.IsValid != true) __fn_UA = this.FindFunction("UA", true);
        var funcManaged = __fn_UA;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockNewGamePlus;
    /// <summary>
    /// Function: UnlockNewGamePlus
    /// </summary>
    public unsafe virtual void UnlockNewGamePlus()
    {
        if (__fn_UnlockNewGamePlus?.IsValid != true) __fn_UnlockNewGamePlus = this.FindFunction("UnlockNewGamePlus", true);
        var funcManaged = __fn_UnlockNewGamePlus;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestSetGlobalFlag;
    /// <summary>
    /// Function: TestSetGlobalFlag
    /// </summary>
    public unsafe virtual void TestSetGlobalFlag(BmSDK.FString FlagName, bool bSet = default)
    {
        if (__fn_TestSetGlobalFlag?.IsValid != true) __fn_TestSetGlobalFlag = this.FindFunction("TestSetGlobalFlag", true);
        var funcManaged = __fn_TestSetGlobalFlag;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlagName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSet, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestNoSaving;
    /// <summary>
    /// Function: TestNoSaving
    /// </summary>
    public unsafe virtual void TestNoSaving()
    {
        if (__fn_TestNoSaving?.IsValid != true) __fn_TestNoSaving = this.FindFunction("TestNoSaving", true);
        var funcManaged = __fn_TestNoSaving;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetRoom;
    /// <summary>
    /// Function: ResetRoom
    /// </summary>
    public unsafe virtual void ResetRoom()
    {
        if (__fn_ResetRoom?.IsValid != true) __fn_ResetRoom = this.FindFunction("ResetRoom", true);
        var funcManaged = __fn_ResetRoom;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpPawnLevelVol;
    /// <summary>
    /// Function: DumpPawnLevelVol
    /// </summary>
    public unsafe virtual void DumpPawnLevelVol()
    {
        if (__fn_DumpPawnLevelVol?.IsValid != true) __fn_DumpPawnLevelVol = this.FindFunction("DumpPawnLevelVol", true);
        var funcManaged = __fn_DumpPawnLevelVol;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpRoomState;
    /// <summary>
    /// Function: DumpRoomState
    /// </summary>
    public unsafe virtual void DumpRoomState()
    {
        if (__fn_DumpRoomState?.IsValid != true) __fn_DumpRoomState = this.FindFunction("DumpRoomState", true);
        var funcManaged = __fn_DumpRoomState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpDialogueCoord;
    /// <summary>
    /// Function: DumpDialogueCoord
    /// </summary>
    public unsafe virtual void DumpDialogueCoord()
    {
        if (__fn_DumpDialogueCoord?.IsValid != true) __fn_DumpDialogueCoord = this.FindFunction("DumpDialogueCoord", true);
        var funcManaged = __fn_DumpDialogueCoord;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpAllNav;
    /// <summary>
    /// Function: DumpAllNav
    /// </summary>
    public unsafe virtual void DumpAllNav()
    {
        if (__fn_DumpAllNav?.IsValid != true) __fn_DumpAllNav = this.FindFunction("DumpAllNav", true);
        var funcManaged = __fn_DumpAllNav;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakeTerrified;
    /// <summary>
    /// Function: MakeTerrified
    /// </summary>
    public unsafe virtual void MakeTerrified()
    {
        if (__fn_MakeTerrified?.IsValid != true) __fn_MakeTerrified = this.FindFunction("MakeTerrified", true);
        var funcManaged = __fn_MakeTerrified;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BarkDewedge;
    /// <summary>
    /// Function: BarkDewedge
    /// </summary>
    public unsafe virtual void BarkDewedge()
    {
        if (__fn_BarkDewedge?.IsValid != true) __fn_BarkDewedge = this.FindFunction("BarkDewedge", true);
        var funcManaged = __fn_BarkDewedge;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BarkWTF;
    /// <summary>
    /// Function: BarkWTF
    /// </summary>
    public unsafe virtual void BarkWTF()
    {
        if (__fn_BarkWTF?.IsValid != true) __fn_BarkWTF = this.FindFunction("BarkWTF", true);
        var funcManaged = __fn_BarkWTF;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DebugTomMiller;
    /// <summary>
    /// Function: DebugTomMiller
    /// </summary>
    public unsafe virtual void DebugTomMiller()
    {
        if (__name_DebugTomMiller.Index == 0) __name_DebugTomMiller = new("DebugTomMiller");
        var funcManaged = this.FindFunction(__name_DebugTomMiller, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugInteractableItems;
    /// <summary>
    /// Function: DebugInteractableItems
    /// </summary>
    public unsafe virtual void DebugInteractableItems()
    {
        if (__fn_DebugInteractableItems?.IsValid != true) __fn_DebugInteractableItems = this.FindFunction("DebugInteractableItems", true);
        var funcManaged = __fn_DebugInteractableItems;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugPlayerObstructions;
    /// <summary>
    /// Function: DebugPlayerObstructions
    /// </summary>
    public unsafe virtual void DebugPlayerObstructions()
    {
        if (__fn_DebugPlayerObstructions?.IsValid != true) __fn_DebugPlayerObstructions = this.FindFunction("DebugPlayerObstructions", true);
        var funcManaged = __fn_DebugPlayerObstructions;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LockGlideButton;
    /// <summary>
    /// Function: LockGlideButton
    /// </summary>
    public unsafe virtual void LockGlideButton()
    {
        if (__fn_LockGlideButton?.IsValid != true) __fn_LockGlideButton = this.FindFunction("LockGlideButton", true);
        var funcManaged = __fn_LockGlideButton;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InstantCasualty;
    /// <summary>
    /// Function: InstantCasualty
    /// </summary>
    public unsafe virtual void InstantCasualty()
    {
        if (__fn_InstantCasualty?.IsValid != true) __fn_InstantCasualty = this.FindFunction("InstantCasualty", true);
        var funcManaged = __fn_InstantCasualty;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugUpgradeEquipment;
    /// <summary>
    /// Function: DebugUpgradeEquipment
    /// </summary>
    public unsafe virtual void DebugUpgradeEquipment()
    {
        if (__fn_DebugUpgradeEquipment?.IsValid != true) __fn_DebugUpgradeEquipment = this.FindFunction("DebugUpgradeEquipment", true);
        var funcManaged = __fn_DebugUpgradeEquipment;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InfiniteGadgets;
    /// <summary>
    /// Function: InfiniteGadgets
    /// </summary>
    public unsafe virtual void InfiniteGadgets()
    {
        if (__fn_InfiniteGadgets?.IsValid != true) __fn_InfiniteGadgets = this.FindFunction("InfiniteGadgets", true);
        var funcManaged = __fn_InfiniteGadgets;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugRemoveArmour;
    /// <summary>
    /// Function: DebugRemoveArmour
    /// </summary>
    public unsafe virtual void DebugRemoveArmour()
    {
        if (__fn_DebugRemoveArmour?.IsValid != true) __fn_DebugRemoveArmour = this.FindFunction("DebugRemoveArmour", true);
        var funcManaged = __fn_DebugRemoveArmour;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugGiveArmour;
    /// <summary>
    /// Function: DebugGiveArmour
    /// </summary>
    public unsafe virtual void DebugGiveArmour()
    {
        if (__fn_DebugGiveArmour?.IsValid != true) __fn_DebugGiveArmour = this.FindFunction("DebugGiveArmour", true);
        var funcManaged = __fn_DebugGiveArmour;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpgradeEquipmentMenu;
    /// <summary>
    /// Function: UpgradeEquipmentMenu
    /// </summary>
    public unsafe virtual void UpgradeEquipmentMenu()
    {
        if (__fn_UpgradeEquipmentMenu?.IsValid != true) __fn_UpgradeEquipmentMenu = this.FindFunction("UpgradeEquipmentMenu", true);
        var funcManaged = __fn_UpgradeEquipmentMenu;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugGiveFreezeBlast;
    /// <summary>
    /// Function: DebugGiveFreezeBlast
    /// </summary>
    public unsafe virtual void DebugGiveFreezeBlast()
    {
        if (__fn_DebugGiveFreezeBlast?.IsValid != true) __fn_DebugGiveFreezeBlast = this.FindFunction("DebugGiveFreezeBlast", true);
        var funcManaged = __fn_DebugGiveFreezeBlast;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockAllUpgrades;
    /// <summary>
    /// Function: UnlockAllUpgrades
    /// </summary>
    public unsafe virtual void UnlockAllUpgrades(bool Unlock = default)
    {
        if (__fn_UnlockAllUpgrades?.IsValid != true) __fn_UnlockAllUpgrades = this.FindFunction("UnlockAllUpgrades", true);
        var funcManaged = __fn_UnlockAllUpgrades;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Unlock, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugGiveAllGadgets;
    /// <summary>
    /// Function: DebugGiveAllGadgets
    /// </summary>
    public unsafe virtual void DebugGiveAllGadgets()
    {
        if (__fn_DebugGiveAllGadgets?.IsValid != true) __fn_DebugGiveAllGadgets = this.FindFunction("DebugGiveAllGadgets", true);
        var funcManaged = __fn_DebugGiveAllGadgets;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_WeaponConfigWTF;
    /// <summary>
    /// Function: WeaponConfigWTF
    /// </summary>
    public unsafe virtual void WeaponConfigWTF()
    {
        if (__fn_WeaponConfigWTF?.IsValid != true) __fn_WeaponConfigWTF = this.FindFunction("WeaponConfigWTF", true);
        var funcManaged = __fn_WeaponConfigWTF;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PPWTF;
    /// <summary>
    /// Function: PPWTF
    /// </summary>
    public unsafe virtual void PPWTF()
    {
        if (__fn_PPWTF?.IsValid != true) __fn_PPWTF = this.FindFunction("PPWTF", true);
        var funcManaged = __fn_PPWTF;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlinkWBID;
    /// <summary>
    /// Function: UnlinkWBID
    /// </summary>
    public unsafe virtual void UnlinkWBID()
    {
        if (__fn_UnlinkWBID?.IsValid != true) __fn_UnlinkWBID = this.FindFunction("UnlinkWBID", true);
        var funcManaged = __fn_UnlinkWBID;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayerWTF;
    /// <summary>
    /// Function: PlayerWTF
    /// </summary>
    public unsafe virtual void PlayerWTF()
    {
        if (__fn_PlayerWTF?.IsValid != true) __fn_PlayerWTF = this.FindFunction("PlayerWTF", true);
        var funcManaged = __fn_PlayerWTF;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpecialActionXP;
    /// <summary>
    /// Function: SpecialActionXP
    /// </summary>
    public unsafe virtual void SpecialActionXP()
    {
        if (__fn_SpecialActionXP?.IsValid != true) __fn_SpecialActionXP = this.FindFunction("SpecialActionXP", true);
        var funcManaged = __fn_SpecialActionXP;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddXP;
    /// <summary>
    /// Function: AddXP
    /// </summary>
    public unsafe virtual void AddXP()
    {
        if (__fn_AddXP?.IsValid != true) __fn_AddXP = this.FindFunction("AddXP", true);
        var funcManaged = __fn_AddXP;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugForce3rdPersonCamera;
    /// <summary>
    /// Function: DebugForce3rdPersonCamera
    /// </summary>
    public unsafe virtual void DebugForce3rdPersonCamera()
    {
        if (__fn_DebugForce3rdPersonCamera?.IsValid != true) __fn_DebugForce3rdPersonCamera = this.FindFunction("DebugForce3rdPersonCamera", true);
        var funcManaged = __fn_DebugForce3rdPersonCamera;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCamera;
    /// <summary>
    /// Function: DebugCamera
    /// </summary>
    public unsafe virtual void DebugCamera()
    {
        if (__fn_DebugCamera?.IsValid != true) __fn_DebugCamera = this.FindFunction("DebugCamera", true);
        var funcManaged = __fn_DebugCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleMagicGunStartle;
    /// <summary>
    /// Function: ToggleMagicGunStartle
    /// </summary>
    public unsafe virtual void ToggleMagicGunStartle()
    {
        if (__fn_ToggleMagicGunStartle?.IsValid != true) __fn_ToggleMagicGunStartle = this.FindFunction("ToggleMagicGunStartle", true);
        var funcManaged = __fn_ToggleMagicGunStartle;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleMagicSmasher;
    /// <summary>
    /// Function: ToggleMagicSmasher
    /// </summary>
    public unsafe virtual void ToggleMagicSmasher()
    {
        if (__fn_ToggleMagicSmasher?.IsValid != true) __fn_ToggleMagicSmasher = this.FindFunction("ToggleMagicSmasher", true);
        var funcManaged = __fn_ToggleMagicSmasher;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleAIPaths;
    /// <summary>
    /// Function: ToggleAIPaths
    /// </summary>
    public unsafe virtual void ToggleAIPaths()
    {
        if (__fn_ToggleAIPaths?.IsValid != true) __fn_ToggleAIPaths = this.FindFunction("ToggleAIPaths", true);
        var funcManaged = __fn_ToggleAIPaths;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TogglePaths;
    /// <summary>
    /// Function: TogglePaths
    /// </summary>
    public unsafe virtual void TogglePaths()
    {
        if (__fn_TogglePaths?.IsValid != true) __fn_TogglePaths = this.FindFunction("TogglePaths", true);
        var funcManaged = __fn_TogglePaths;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TogglePhysicsGrabber;
    /// <summary>
    /// Function: TogglePhysicsGrabber
    /// </summary>
    public unsafe virtual void TogglePhysicsGrabber()
    {
        if (__fn_TogglePhysicsGrabber?.IsValid != true) __fn_TogglePhysicsGrabber = this.FindFunction("TogglePhysicsGrabber", true);
        var funcManaged = __fn_TogglePhysicsGrabber;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOffEnemiesCanAttack;
    /// <summary>
    /// Function: TurnOffEnemiesCanAttack
    /// </summary>
    public unsafe virtual void TurnOffEnemiesCanAttack()
    {
        if (__fn_TurnOffEnemiesCanAttack?.IsValid != true) __fn_TurnOffEnemiesCanAttack = this.FindFunction("TurnOffEnemiesCanAttack", true);
        var funcManaged = __fn_TurnOffEnemiesCanAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleEnemiesCanAttack;
    /// <summary>
    /// Function: ToggleEnemiesCanAttack
    /// </summary>
    public unsafe virtual void ToggleEnemiesCanAttack()
    {
        if (__fn_ToggleEnemiesCanAttack?.IsValid != true) __fn_ToggleEnemiesCanAttack = this.FindFunction("ToggleEnemiesCanAttack", true);
        var funcManaged = __fn_ToggleEnemiesCanAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayThoughtsOnAll;
    /// <summary>
    /// Function: DisplayThoughtsOnAll
    /// </summary>
    public unsafe virtual void DisplayThoughtsOnAll()
    {
        if (__fn_DisplayThoughtsOnAll?.IsValid != true) __fn_DisplayThoughtsOnAll = this.FindFunction("DisplayThoughtsOnAll", true);
        var funcManaged = __fn_DisplayThoughtsOnAll;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StepPawnDisplayingThoughts;
    /// <summary>
    /// Function: StepPawnDisplayingThoughts
    /// </summary>
    public unsafe virtual void StepPawnDisplayingThoughts()
    {
        if (__fn_StepPawnDisplayingThoughts?.IsValid != true) __fn_StepPawnDisplayingThoughts = this.FindFunction("StepPawnDisplayingThoughts", true);
        var funcManaged = __fn_StepPawnDisplayingThoughts;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleThoughts;
    /// <summary>
    /// Function: ToggleThoughts
    /// </summary>
    public unsafe virtual void ToggleThoughts()
    {
        if (__fn_ToggleThoughts?.IsValid != true) __fn_ToggleThoughts = this.FindFunction("ToggleThoughts", true);
        var funcManaged = __fn_ToggleThoughts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugViewDist;
    /// <summary>
    /// Function: DebugViewDist
    /// </summary>
    public unsafe virtual void DebugViewDist(float newdist)
    {
        if (__fn_DebugViewDist?.IsValid != true) __fn_DebugViewDist = this.FindFunction("DebugViewDist", true);
        var funcManaged = __fn_DebugViewDist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newdist, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugFocusViewDist;
    /// <summary>
    /// Function: DebugFocusViewDist
    /// </summary>
    public unsafe virtual void DebugFocusViewDist(float newdist)
    {
        if (__fn_DebugFocusViewDist?.IsValid != true) __fn_DebugFocusViewDist = this.FindFunction("DebugFocusViewDist", true);
        var funcManaged = __fn_DebugFocusViewDist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newdist, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugExtendedViewDist;
    /// <summary>
    /// Function: DebugExtendedViewDist
    /// </summary>
    public unsafe virtual void DebugExtendedViewDist(float newdist)
    {
        if (__fn_DebugExtendedViewDist?.IsValid != true) __fn_DebugExtendedViewDist = this.FindFunction("DebugExtendedViewDist", true);
        var funcManaged = __fn_DebugExtendedViewDist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newdist, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugVertFov;
    /// <summary>
    /// Function: DebugVertFov
    /// </summary>
    public unsafe virtual void DebugVertFov(int NewFOV)
    {
        if (__fn_DebugVertFov?.IsValid != true) __fn_DebugVertFov = this.FindFunction("DebugVertFov", true);
        var funcManaged = __fn_DebugVertFov;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewFOV, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugFov;
    /// <summary>
    /// Function: DebugFov
    /// </summary>
    public unsafe virtual void DebugFov(int NewFOV)
    {
        if (__fn_DebugFov?.IsValid != true) __fn_DebugFov = this.FindFunction("DebugFov", true);
        var funcManaged = __fn_DebugFov;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewFOV, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopDebugCameraMovement;
    /// <summary>
    /// Function: StopDebugCameraMovement
    /// </summary>
    public unsafe virtual void StopDebugCameraMovement()
    {
        if (__fn_StopDebugCameraMovement?.IsValid != true) __fn_StopDebugCameraMovement = this.FindFunction("StopDebugCameraMovement", true);
        var funcManaged = __fn_StopDebugCameraMovement;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraZoomOut;
    /// <summary>
    /// Function: DebugCameraZoomOut
    /// </summary>
    public unsafe virtual void DebugCameraZoomOut()
    {
        if (__fn_DebugCameraZoomOut?.IsValid != true) __fn_DebugCameraZoomOut = this.FindFunction("DebugCameraZoomOut", true);
        var funcManaged = __fn_DebugCameraZoomOut;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraZoomIn;
    /// <summary>
    /// Function: DebugCameraZoomIn
    /// </summary>
    public unsafe virtual void DebugCameraZoomIn()
    {
        if (__fn_DebugCameraZoomIn?.IsValid != true) __fn_DebugCameraZoomIn = this.FindFunction("DebugCameraZoomIn", true);
        var funcManaged = __fn_DebugCameraZoomIn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraBack;
    /// <summary>
    /// Function: DebugCameraBack
    /// </summary>
    public unsafe virtual void DebugCameraBack()
    {
        if (__fn_DebugCameraBack?.IsValid != true) __fn_DebugCameraBack = this.FindFunction("DebugCameraBack", true);
        var funcManaged = __fn_DebugCameraBack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraForward;
    /// <summary>
    /// Function: DebugCameraForward
    /// </summary>
    public unsafe virtual void DebugCameraForward()
    {
        if (__fn_DebugCameraForward?.IsValid != true) __fn_DebugCameraForward = this.FindFunction("DebugCameraForward", true);
        var funcManaged = __fn_DebugCameraForward;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraRight;
    /// <summary>
    /// Function: DebugCameraRight
    /// </summary>
    public unsafe virtual void DebugCameraRight()
    {
        if (__fn_DebugCameraRight?.IsValid != true) __fn_DebugCameraRight = this.FindFunction("DebugCameraRight", true);
        var funcManaged = __fn_DebugCameraRight;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraLeft;
    /// <summary>
    /// Function: DebugCameraLeft
    /// </summary>
    public unsafe virtual void DebugCameraLeft()
    {
        if (__fn_DebugCameraLeft?.IsValid != true) __fn_DebugCameraLeft = this.FindFunction("DebugCameraLeft", true);
        var funcManaged = __fn_DebugCameraLeft;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraUp;
    /// <summary>
    /// Function: DebugCameraUp
    /// </summary>
    public unsafe virtual void DebugCameraUp()
    {
        if (__fn_DebugCameraUp?.IsValid != true) __fn_DebugCameraUp = this.FindFunction("DebugCameraUp", true);
        var funcManaged = __fn_DebugCameraUp;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraDown;
    /// <summary>
    /// Function: DebugCameraDown
    /// </summary>
    public unsafe virtual void DebugCameraDown()
    {
        if (__fn_DebugCameraDown?.IsValid != true) __fn_DebugCameraDown = this.FindFunction("DebugCameraDown", true);
        var funcManaged = __fn_DebugCameraDown;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugKillAllEnemies;
    /// <summary>
    /// Function: DebugKillAllEnemies
    /// </summary>
    public unsafe virtual void DebugKillAllEnemies()
    {
        if (__fn_DebugKillAllEnemies?.IsValid != true) __fn_DebugKillAllEnemies = this.FindFunction("DebugKillAllEnemies", true);
        var funcManaged = __fn_DebugKillAllEnemies;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetSpotted;
    /// <summary>
    /// Function: ResetSpotted
    /// </summary>
    public unsafe virtual void ResetSpotted()
    {
        if (__fn_ResetSpotted?.IsValid != true) __fn_ResetSpotted = this.FindFunction("ResetSpotted", true);
        var funcManaged = __fn_ResetSpotted;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpecialMoveCheat;
    /// <summary>
    /// Function: SpecialMoveCheat
    /// </summary>
    public unsafe virtual void SpecialMoveCheat()
    {
        if (__fn_SpecialMoveCheat?.IsValid != true) __fn_SpecialMoveCheat = this.FindFunction("SpecialMoveCheat", true);
        var funcManaged = __fn_SpecialMoveCheat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RestoreHealth;
    /// <summary>
    /// Function: RestoreHealth
    /// </summary>
    public unsafe virtual void RestoreHealth()
    {
        if (__fn_RestoreHealth?.IsValid != true) __fn_RestoreHealth = this.FindFunction("RestoreHealth", true);
        var funcManaged = __fn_RestoreHealth;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Invisible;
    /// <summary>
    /// Function: Invisible
    /// </summary>
    public unsafe virtual void Invisible()
    {
        if (__fn_Invisible?.IsValid != true) __fn_Invisible = this.FindFunction("Invisible", true);
        var funcManaged = __fn_Invisible;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpgradeMag;
    /// <summary>
    /// Function: UpgradeMag
    /// </summary>
    public unsafe virtual void UpgradeMag()
    {
        if (__fn_UpgradeMag?.IsValid != true) __fn_UpgradeMag = this.FindFunction("UpgradeMag", true);
        var funcManaged = __fn_UpgradeMag;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PauseAndPan;
    /// <summary>
    /// Function: PauseAndPan
    /// </summary>
    public unsafe virtual void PauseAndPan()
    {
        if (__fn_PauseAndPan?.IsValid != true) __fn_PauseAndPan = this.FindFunction("PauseAndPan", true);
        var funcManaged = __fn_PauseAndPan;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Teleport;
    /// <summary>
    /// Function: Teleport
    /// </summary>
    public unsafe override void Teleport()
    {
        if (__name_Teleport.Index == 0) __name_Teleport = new("Teleport");
        var funcManaged = this.FindFunction(__name_Teleport, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerRandomOverlay;
    /// <summary>
    /// Function: TriggerRandomOverlay
    /// </summary>
    public unsafe virtual void TriggerRandomOverlay()
    {
        if (__fn_TriggerRandomOverlay?.IsValid != true) __fn_TriggerRandomOverlay = this.FindFunction("TriggerRandomOverlay", true);
        var funcManaged = __fn_TriggerRandomOverlay;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshPaths;
    /// <summary>
    /// Function: RefreshPaths
    /// </summary>
    public unsafe virtual void RefreshPaths()
    {
        if (__fn_RefreshPaths?.IsValid != true) __fn_RefreshPaths = this.FindFunction("RefreshPaths", true);
        var funcManaged = __fn_RefreshPaths;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EnableDebugCamera;
    /// <summary>
    /// Function: EnableDebugCamera
    /// </summary>
    public unsafe override void EnableDebugCamera()
    {
        if (__name_EnableDebugCamera.Index == 0) __name_EnableDebugCamera = new("EnableDebugCamera");
        var funcManaged = this.FindFunction(__name_EnableDebugCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleLowSpeed;
    /// <summary>
    /// Function: ToggleLowSpeed
    /// </summary>
    public unsafe virtual void ToggleLowSpeed()
    {
        if (__fn_ToggleLowSpeed?.IsValid != true) __fn_ToggleLowSpeed = this.FindFunction("ToggleLowSpeed", true);
        var funcManaged = __fn_ToggleLowSpeed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleSuperHighSpeed;
    /// <summary>
    /// Function: ToggleSuperHighSpeed
    /// </summary>
    public unsafe virtual void ToggleSuperHighSpeed()
    {
        if (__fn_ToggleSuperHighSpeed?.IsValid != true) __fn_ToggleSuperHighSpeed = this.FindFunction("ToggleSuperHighSpeed", true);
        var funcManaged = __fn_ToggleSuperHighSpeed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleHighSpeed;
    /// <summary>
    /// Function: ToggleHighSpeed
    /// </summary>
    public unsafe virtual void ToggleHighSpeed()
    {
        if (__fn_ToggleHighSpeed?.IsValid != true) __fn_ToggleHighSpeed = this.FindFunction("ToggleHighSpeed", true);
        var funcManaged = __fn_ToggleHighSpeed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Slomo;
    /// <summary>
    /// Function: Slomo
    /// </summary>
    public unsafe override void Slomo(float T)
    {
        if (__name_Slomo.Index == 0) __name_Slomo = new("Slomo");
        var funcManaged = this.FindFunction(__name_Slomo, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(T, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleGhost;
    /// <summary>
    /// Function: ToggleGhost
    /// </summary>
    public unsafe virtual void ToggleGhost()
    {
        if (__fn_ToggleGhost?.IsValid != true) __fn_ToggleGhost = this.FindFunction("ToggleGhost", true);
        var funcManaged = __fn_ToggleGhost;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReloadLevel;
    /// <summary>
    /// Function: ReloadLevel
    /// </summary>
    public unsafe virtual void ReloadLevel()
    {
        if (__fn_ReloadLevel?.IsValid != true) __fn_ReloadLevel = this.FindFunction("ReloadLevel", true);
        var funcManaged = __fn_ReloadLevel;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleScreenshotCamera;
    /// <summary>
    /// Function: ToggleScreenshotCamera
    /// </summary>
    public unsafe virtual void ToggleScreenshotCamera()
    {
        if (__fn_ToggleScreenshotCamera?.IsValid != true) __fn_ToggleScreenshotCamera = this.FindFunction("ToggleScreenshotCamera", true);
        var funcManaged = __fn_ToggleScreenshotCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleLookInvert;
    /// <summary>
    /// Function: ToggleLookInvert
    /// </summary>
    public unsafe virtual void ToggleLookInvert()
    {
        if (__fn_ToggleLookInvert?.IsValid != true) __fn_ToggleLookInvert = this.FindFunction("ToggleLookInvert", true);
        var funcManaged = __fn_ToggleLookInvert;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GotoName;
    /// <summary>
    /// Function: GotoName
    /// </summary>
    public unsafe virtual void GotoName(BmSDK.FString InName)
    {
        if (__fn_GotoName?.IsValid != true) __fn_GotoName = this.FindFunction("GotoName", true);
        var funcManaged = __fn_GotoName;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ListNames;
    /// <summary>
    /// Function: ListNames
    /// </summary>
    public unsafe virtual void ListNames(BmSDK.FString InName)
    {
        if (__fn_ListNames?.IsValid != true) __fn_ListNames = this.FindFunction("ListNames", true);
        var funcManaged = __fn_ListNames;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ListDynamicActors;
    /// <summary>
    /// Function: ListDynamicActors
    /// </summary>
    public unsafe override void ListDynamicActors()
    {
        if (__name_ListDynamicActors.Index == 0) __name_ListDynamicActors = new("ListDynamicActors");
        var funcManaged = this.FindFunction(__name_ListDynamicActors, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// BoolProperty: bIgnoreDamage
    /// </summary>
    public unsafe bool bIgnoreDamage
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 76); }
    }

    /// <summary>
    /// BoolProperty: bCapeForwards
    /// </summary>
    public unsafe bool bCapeForwards
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 76); }
    }

    /// <summary>
    /// BoolProperty: bCapeGliding
    /// </summary>
    public unsafe bool bCapeGliding
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 76); }
    }

    /// <summary>
    /// BoolProperty: bUnlockedAllUpgrades
    /// </summary>
    public unsafe bool bUnlockedAllUpgrades
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 76); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 76); }
    }
}
