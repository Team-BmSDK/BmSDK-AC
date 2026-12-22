#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RDynamicMenu<br/>
/// (size = 596)
/// (flags = 142606482)
/// </summary>
public partial class RDynamicMenu : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RDynamicMenu", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RDynamicMenu.
    /// </summary>
    public static RDynamicMenu DefaultObject => (RDynamicMenu)StaticClass().DefaultObject;

    internal RDynamicMenu() { }

    /// <summary>
    /// Constructs a new RDynamicMenu
    /// </summary>
    public RDynamicMenu(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RDynamicMenu(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RDynamicMenu>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_DrawText;
    /// <summary>
    /// Function: DrawText
    /// </summary>
    public unsafe void DrawText(float tx, float ty, BmSDK.FString Text)
    {
        if (__fn_DrawText?.IsValid != true) __fn_DrawText = StaticClass().DefaultObject.FindFunction("DrawText", true);
        var funcManaged = __fn_DrawText;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(tx, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ty, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RenderItem;
    /// <summary>
    /// Function: RenderItem
    /// </summary>
    public unsafe virtual void RenderItem(BmSDK.FString Label, BmSDK.FString Item)
    {
        if (__fn_RenderItem?.IsValid != true) __fn_RenderItem = this.FindFunction("RenderItem", true);
        var funcManaged = __fn_RenderItem;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Item, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RenderCustomItem;
    /// <summary>
    /// Function: RenderCustomItem
    /// </summary>
    public unsafe virtual void RenderCustomItem(BmSDK.FString Label, BmSDK.FString Item, byte R, byte G, byte B)
    {
        if (__fn_RenderCustomItem?.IsValid != true) __fn_RenderCustomItem = this.FindFunction("RenderCustomItem", true);
        var funcManaged = __fn_RenderCustomItem;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Item, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(R, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(G, paramsPtr + 25);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(B, paramsPtr + 26);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldRenderItem;
    /// <summary>
    /// Function: ShouldRenderItem
    /// </summary>
    public unsafe virtual bool ShouldRenderItem(BmSDK.FString Label, bool readOnly = default, bool labelOnly = default)
    {
        if (__fn_ShouldRenderItem?.IsValid != true) __fn_ShouldRenderItem = this.FindFunction("ShouldRenderItem", true);
        var funcManaged = __fn_ShouldRenderItem;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(readOnly, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(labelOnly, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_ReadPad;
    /// <summary>
    /// Function: ReadPad
    /// </summary>
    public unsafe void ReadPad(float DeltaTime)
    {
        if (__fn_ReadPad?.IsValid != true) __fn_ReadPad = StaticClass().DefaultObject.FindFunction("ReadPad", true);
        var funcManaged = __fn_ReadPad;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetPageFormatting;
    /// <summary>
    /// Function: ResetPageFormatting
    /// </summary>
    public unsafe void ResetPageFormatting()
    {
        if (__fn_ResetPageFormatting?.IsValid != true) __fn_ResetPageFormatting = StaticClass().DefaultObject.FindFunction("ResetPageFormatting", true);
        var funcManaged = __fn_ResetPageFormatting;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoMenu;
    /// <summary>
    /// Function: DoMenu
    /// </summary>
    public unsafe virtual bool DoMenu(BmSDK.Engine.Canvas C, float DeltaTime)
    {
        if (__name_DoMenu.Index == 0) __name_DoMenu = new("DoMenu");
        var funcManaged = this.FindFunction(__name_DoMenu, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_DoMenuInternal;
    /// <summary>
    /// Function: DoMenuInternal
    /// </summary>
    public unsafe virtual bool DoMenuInternal(BmSDK.Engine.Canvas C)
    {
        if (__fn_DoMenuInternal?.IsValid != true) __fn_DoMenuInternal = this.FindFunction("DoMenuInternal", true);
        var funcManaged = __fn_DoMenuInternal;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PressedStepDown;
    /// <summary>
    /// Function: PressedStepDown
    /// </summary>
    public unsafe virtual void PressedStepDown()
    {
        if (__fn_PressedStepDown?.IsValid != true) __fn_PressedStepDown = this.FindFunction("PressedStepDown", true);
        var funcManaged = __fn_PressedStepDown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PressedStepUp;
    /// <summary>
    /// Function: PressedStepUp
    /// </summary>
    public unsafe virtual void PressedStepUp()
    {
        if (__fn_PressedStepUp?.IsValid != true) __fn_PressedStepUp = this.FindFunction("PressedStepUp", true);
        var funcManaged = __fn_PressedStepUp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReleasedInput;
    /// <summary>
    /// Function: ReleasedInput
    /// </summary>
    public unsafe virtual void ReleasedInput(int Input)
    {
        if (__fn_ReleasedInput?.IsValid != true) __fn_ReleasedInput = this.FindFunction("ReleasedInput", true);
        var funcManaged = __fn_ReleasedInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Input, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PressedInput;
    /// <summary>
    /// Function: PressedInput
    /// </summary>
    public unsafe virtual void PressedInput(int Input)
    {
        if (__fn_PressedInput?.IsValid != true) __fn_PressedInput = this.FindFunction("PressedInput", true);
        var funcManaged = __fn_PressedInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Input, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectCurrentItemY;
    /// <summary>
    /// Function: SelectCurrentItemY
    /// </summary>
    public unsafe virtual void SelectCurrentItemY()
    {
        if (__fn_SelectCurrentItemY?.IsValid != true) __fn_SelectCurrentItemY = this.FindFunction("SelectCurrentItemY", true);
        var funcManaged = __fn_SelectCurrentItemY;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectCurrentItemX;
    /// <summary>
    /// Function: SelectCurrentItemX
    /// </summary>
    public unsafe virtual void SelectCurrentItemX()
    {
        if (__fn_SelectCurrentItemX?.IsValid != true) __fn_SelectCurrentItemX = this.FindFunction("SelectCurrentItemX", true);
        var funcManaged = __fn_SelectCurrentItemX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectCurrentItemB;
    /// <summary>
    /// Function: SelectCurrentItemB
    /// </summary>
    public unsafe virtual void SelectCurrentItemB()
    {
        if (__fn_SelectCurrentItemB?.IsValid != true) __fn_SelectCurrentItemB = this.FindFunction("SelectCurrentItemB", true);
        var funcManaged = __fn_SelectCurrentItemB;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectCurrentItemA;
    /// <summary>
    /// Function: SelectCurrentItemA
    /// </summary>
    public unsafe virtual void SelectCurrentItemA()
    {
        if (__fn_SelectCurrentItemA?.IsValid != true) __fn_SelectCurrentItemA = this.FindFunction("SelectCurrentItemA", true);
        var funcManaged = __fn_SelectCurrentItemA;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GoToNextPage;
    /// <summary>
    /// Function: GoToNextPage
    /// </summary>
    public unsafe virtual void GoToNextPage()
    {
        if (__fn_GoToNextPage?.IsValid != true) __fn_GoToNextPage = this.FindFunction("GoToNextPage", true);
        var funcManaged = __fn_GoToNextPage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GoToPrevPage;
    /// <summary>
    /// Function: GoToPrevPage
    /// </summary>
    public unsafe virtual void GoToPrevPage()
    {
        if (__fn_GoToPrevPage?.IsValid != true) __fn_GoToPrevPage = this.FindFunction("GoToPrevPage", true);
        var funcManaged = __fn_GoToPrevPage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDisplayed;
    /// <summary>
    /// Function: SetDisplayed
    /// </summary>
    public unsafe virtual void SetDisplayed(bool On)
    {
        if (__fn_SetDisplayed?.IsValid != true) __fn_SetDisplayed = this.FindFunction("SetDisplayed", true);
        var funcManaged = __fn_SetDisplayed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(On, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPage;
    /// <summary>
    /// Function: SetPage
    /// </summary>
    public unsafe virtual void SetPage(BmSDK.FString PageTitle)
    {
        if (__fn_SetPage?.IsValid != true) __fn_SetPage = this.FindFunction("SetPage", true);
        var funcManaged = __fn_SetPage;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PageTitle, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldPauseGame;
    /// <summary>
    /// Function: ShouldPauseGame
    /// </summary>
    public unsafe virtual bool ShouldPauseGame()
    {
        if (__fn_ShouldPauseGame?.IsValid != true) __fn_ShouldPauseGame = this.FindFunction("ShouldPauseGame", true);
        var funcManaged = __fn_ShouldPauseGame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ItemGap;
    /// <summary>
    /// Function: ItemGap
    /// </summary>
    public unsafe virtual void ItemGap()
    {
        if (__fn_ItemGap?.IsValid != true) __fn_ItemGap = this.FindFunction("ItemGap", true);
        var funcManaged = __fn_ItemGap;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ItemRO;
    /// <summary>
    /// Function: ItemRO
    /// </summary>
    public unsafe virtual void ItemRO(BmSDK.FString Label, byte R = default, byte G = default, byte B = default)
    {
        if (__fn_ItemRO?.IsValid != true) __fn_ItemRO = this.FindFunction("ItemRO", true);
        var funcManaged = __fn_ItemRO;
        byte* paramsPtr = stackalloc byte[15];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(R, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(G, paramsPtr + 13);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(B, paramsPtr + 14);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RItemFExp;
    /// <summary>
    /// Function: RItemFExp
    /// </summary>
    public unsafe virtual float RItemFExp(BmSDK.FString Label, float Value, float MinValue, float MaxValue, float stepMult)
    {
        if (__fn_RItemFExp?.IsValid != true) __fn_RItemFExp = this.FindFunction("RItemFExp", true);
        var funcManaged = __fn_RItemFExp;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stepMult, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_RItemF;
    /// <summary>
    /// Function: RItemF
    /// </summary>
    public unsafe virtual float RItemF(BmSDK.FString Label, float Value, float MinValue, float MaxValue, float StepSize)
    {
        if (__fn_RItemF?.IsValid != true) __fn_RItemF = this.FindFunction("RItemF", true);
        var funcManaged = __fn_RItemF;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StepSize, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_RItemI;
    /// <summary>
    /// Function: RItemI
    /// </summary>
    public unsafe virtual int RItemI(BmSDK.FString Label, int Value, int MinValue, int MaxValue, int Step = default)
    {
        if (__fn_RItemI?.IsValid != true) __fn_RItemI = this.FindFunction("RItemI", true);
        var funcManaged = __fn_RItemI;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Step, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_RItemB;
    /// <summary>
    /// Function: RItemB
    /// </summary>
    public unsafe virtual bool RItemB(BmSDK.FString Label, bool Value, BmSDK.FString details = default)
    {
        if (__fn_RItemB?.IsValid != true) __fn_RItemB = this.FindFunction("RItemB", true);
        var funcManaged = __fn_RItemB;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(details, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_ItemButton;
    /// <summary>
    /// Function: ItemButton
    /// </summary>
    public unsafe virtual bool ItemButton(BmSDK.FString Label, bool highlight = default, BmSDK.FString details = default)
    {
        if (__fn_ItemButton?.IsValid != true) __fn_ItemButton = this.FindFunction("ItemButton", true);
        var funcManaged = __fn_ItemButton;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(highlight, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(details, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_ItemFExp;
    /// <summary>
    /// Function: ItemFExp
    /// </summary>
    public unsafe virtual bool ItemFExp(BmSDK.FString Label, out float Value, float MinValue, float MaxValue, float stepMult)
    {
        if (__fn_ItemFExp?.IsValid != true) __fn_ItemFExp = this.FindFunction("ItemFExp", true);
        var funcManaged = __fn_ItemFExp;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stepMult, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_ItemF;
    /// <summary>
    /// Function: ItemF
    /// </summary>
    public unsafe virtual bool ItemF(BmSDK.FString Label, out float Value, float MinValue, float MaxValue, float StepSize)
    {
        if (__fn_ItemF?.IsValid != true) __fn_ItemF = this.FindFunction("ItemF", true);
        var funcManaged = __fn_ItemF;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StepSize, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_ItemByte;
    /// <summary>
    /// Function: ItemByte
    /// </summary>
    public unsafe virtual bool ItemByte(BmSDK.FString Label, out byte Value, int MinValue, int MaxValue)
    {
        if (__fn_ItemByte?.IsValid != true) __fn_ItemByte = this.FindFunction("ItemByte", true);
        var funcManaged = __fn_ItemByte;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<byte>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_ItemI;
    /// <summary>
    /// Function: ItemI
    /// </summary>
    public unsafe virtual bool ItemI(BmSDK.FString Label, out int Value, int MinValue, int MaxValue, int Step = default)
    {
        if (__fn_ItemI?.IsValid != true) __fn_ItemI = this.FindFunction("ItemI", true);
        var funcManaged = __fn_ItemI;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Step, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_ItemL;
    /// <summary>
    /// Function: ItemL
    /// </summary>
    public unsafe virtual bool ItemL(BmSDK.FString Label, out int Value, BmSDK.TArray<BmSDK.FString> List, BmSDK.TArray<BmSDK.FString> details = default)
    {
        if (__fn_ItemL?.IsValid != true) __fn_ItemL = this.FindFunction("ItemL", true);
        var funcManaged = __fn_ItemL;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(List, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(details, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 40);
    }

    private static BmSDK.Function __fn_UpdateItemL;
    /// <summary>
    /// Function: UpdateItemL
    /// </summary>
    public unsafe virtual bool UpdateItemL(out int Value, BmSDK.TArray<BmSDK.FString> List)
    {
        if (__fn_UpdateItemL?.IsValid != true) __fn_UpdateItemL = this.FindFunction("UpdateItemL", true);
        var funcManaged = __fn_UpdateItemL;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(List, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_Title;
    /// <summary>
    /// Function: Title
    /// </summary>
    public unsafe virtual bool Title(BmSDK.FString _Title)
    {
        if (__fn_Title?.IsValid != true) __fn_Title = this.FindFunction("Title", true);
        var funcManaged = __fn_Title;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_Title, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SetTitleFont;
    /// <summary>
    /// Function: SetTitleFont
    /// </summary>
    public unsafe virtual void SetTitleFont(BmSDK.Engine.Font NewTitleFont)
    {
        if (__fn_SetTitleFont?.IsValid != true) __fn_SetTitleFont = this.FindFunction("SetTitleFont", true);
        var funcManaged = __fn_SetTitleFont;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTitleFont, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetItemFont;
    /// <summary>
    /// Function: SetItemFont
    /// </summary>
    public unsafe virtual void SetItemFont(BmSDK.Engine.Font NewItemFont)
    {
        if (__fn_SetItemFont?.IsValid != true) __fn_SetItemFont = this.FindFunction("SetItemFont", true);
        var funcManaged = __fn_SetItemFont;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewItemFont, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    /// <summary>
    /// Function: Tick
    /// </summary>
    public unsafe override void Tick(float DeltaSeconds)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaSeconds, paramsPtr + 0);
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

    private static BmSDK.Function __fn_NumberInputFExp;
    /// <summary>
    /// Function: NumberInputFExp
    /// </summary>
    public unsafe virtual bool NumberInputFExp(out float Value, float MinValue, float MaxValue, float stepMult)
    {
        if (__fn_NumberInputFExp?.IsValid != true) __fn_NumberInputFExp = this.FindFunction("NumberInputFExp", true);
        var funcManaged = __fn_NumberInputFExp;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stepMult, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_NumberInputF;
    /// <summary>
    /// Function: NumberInputF
    /// </summary>
    public unsafe virtual bool NumberInputF(out float Value, float MinValue, float MaxValue, float StepSize)
    {
        if (__fn_NumberInputF?.IsValid != true) __fn_NumberInputF = this.FindFunction("NumberInputF", true);
        var funcManaged = __fn_NumberInputF;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StepSize, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_NumberInputB;
    /// <summary>
    /// Function: NumberInputB
    /// </summary>
    public unsafe virtual bool NumberInputB(out byte Value, int MinValue, int MaxValue)
    {
        if (__fn_NumberInputB?.IsValid != true) __fn_NumberInputB = this.FindFunction("NumberInputB", true);
        var funcManaged = __fn_NumberInputB;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<byte>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_NumberInputI;
    /// <summary>
    /// Function: NumberInputI
    /// </summary>
    public unsafe virtual bool NumberInputI(out int Value, int MinValue, int MaxValue, int Step)
    {
        if (__fn_NumberInputI?.IsValid != true) __fn_NumberInputI = this.FindFunction("NumberInputI", true);
        var funcManaged = __fn_NumberInputI;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinValue, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxValue, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Step, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_PressedIn;
    /// <summary>
    /// Function: PressedIn
    /// </summary>
    public unsafe virtual bool PressedIn()
    {
        if (__fn_PressedIn?.IsValid != true) __fn_PressedIn = this.FindFunction("PressedIn", true);
        var funcManaged = __fn_PressedIn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PressedInA;
    /// <summary>
    /// Function: PressedInA
    /// </summary>
    public unsafe virtual bool PressedInA()
    {
        if (__fn_PressedInA?.IsValid != true) __fn_PressedInA = this.FindFunction("PressedInA", true);
        var funcManaged = __fn_PressedInA;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PressedRight;
    /// <summary>
    /// Function: PressedRight
    /// </summary>
    public unsafe bool PressedRight()
    {
        if (__fn_PressedRight?.IsValid != true) __fn_PressedRight = StaticClass().DefaultObject.FindFunction("PressedRight", true);
        var funcManaged = __fn_PressedRight;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PressedLeft;
    /// <summary>
    /// Function: PressedLeft
    /// </summary>
    public unsafe bool PressedLeft()
    {
        if (__fn_PressedLeft?.IsValid != true) __fn_PressedLeft = StaticClass().DefaultObject.FindFunction("PressedLeft", true);
        var funcManaged = __fn_PressedLeft;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnThisItem;
    /// <summary>
    /// Function: OnThisItem
    /// </summary>
    public unsafe virtual bool OnThisItem()
    {
        if (__fn_OnThisItem?.IsValid != true) __fn_OnThisItem = this.FindFunction("OnThisItem", true);
        var funcManaged = __fn_OnThisItem;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnThisPage;
    /// <summary>
    /// Function: OnThisPage
    /// </summary>
    public unsafe virtual bool OnThisPage()
    {
        if (__fn_OnThisPage?.IsValid != true) __fn_OnThisPage = this.FindFunction("OnThisPage", true);
        var funcManaged = __fn_OnThisPage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InitialisingPage;
    /// <summary>
    /// Function: InitialisingPage
    /// </summary>
    public unsafe virtual bool InitialisingPage()
    {
        if (__fn_InitialisingPage?.IsValid != true) __fn_InitialisingPage = this.FindFunction("InitialisingPage", true);
        var funcManaged = __fn_InitialisingPage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsBeingDisplayed;
    /// <summary>
    /// Function: IsBeingDisplayed
    /// </summary>
    public unsafe virtual bool IsBeingDisplayed()
    {
        if (__fn_IsBeingDisplayed?.IsValid != true) __fn_IsBeingDisplayed = this.FindFunction("IsBeingDisplayed", true);
        var funcManaged = __fn_IsBeingDisplayed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DoMenuItems;
    /// <summary>
    /// Function: DoMenuItems
    /// </summary>
    public unsafe virtual void DoMenuItems()
    {
        if (__name_DoMenuItems.Index == 0) __name_DoMenuItems = new("DoMenuItems");
        var funcManaged = this.FindFunction(__name_DoMenuItems, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnMenuClosed;
    /// <summary>
    /// Function: OnMenuClosed
    /// </summary>
    public unsafe virtual void OnMenuClosed()
    {
        if (__name_OnMenuClosed.Index == 0) __name_OnMenuClosed = new("OnMenuClosed");
        var funcManaged = this.FindFunction(__name_OnMenuClosed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnMenuOpened;
    /// <summary>
    /// Function: OnMenuOpened
    /// </summary>
    public unsafe virtual void OnMenuOpened()
    {
        if (__name_OnMenuOpened.Index == 0) __name_OnMenuOpened = new("OnMenuOpened");
        var funcManaged = this.FindFunction(__name_OnMenuOpened, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: EDynamicMenuButton
    /// </summary>
    public enum EDynamicMenuButton : byte
    {
        DMB_A = 0,
        DMB_B = 1,
        DMB_X = 2,
        DMB_Y = 3,
        DMB_MAX = 4,
    }

    /// <summary>
    /// ArrayProperty: ShowEntries
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RDynamicMenu.FShowEntry> ShowEntries
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RDynamicMenu.FShowEntry>>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: PauseGameWhileActive
    /// </summary>
    public unsafe bool PauseGameWhileActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: BeingDisplayed
    /// </summary>
    public unsafe bool BeingDisplayed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: Changed
    /// </summary>
    public unsafe bool Changed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: SelectPressedA
    /// </summary>
    public unsafe bool SelectPressedA
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: SelectPressedB
    /// </summary>
    public unsafe bool SelectPressedB
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: SelectPressedX
    /// </summary>
    public unsafe bool SelectPressedX
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: SelectPressedY
    /// </summary>
    public unsafe bool SelectPressedY
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: ShownLastFrame
    /// </summary>
    public unsafe bool ShownLastFrame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: bIgnoreGaps
    /// </summary>
    public unsafe bool bIgnoreGaps
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: UseAnalogueControls
    /// </summary>
    public unsafe bool UseAnalogueControls
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// IntProperty: PadInput
    /// </summary>
    public unsafe int PadInput
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// IntProperty: PersistentPadInput
    /// </summary>
    public unsafe int PersistentPadInput
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// ObjectProperty: Canvas
    /// </summary>
    public unsafe BmSDK.Engine.Canvas Canvas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Canvas>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// ObjectProperty: PC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerControllerBase PC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerControllerBase>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }

    /// <summary>
    /// IntProperty: PageCount
    /// </summary>
    public unsafe int PageCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }

    /// <summary>
    /// IntProperty: ItemCount
    /// </summary>
    public unsafe int ItemCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }

    /// <summary>
    /// IntProperty: SelectedItem
    /// </summary>
    public unsafe int SelectedItem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 468); }
    }

    /// <summary>
    /// FloatProperty: SelectedItemTime
    /// </summary>
    public unsafe float SelectedItemTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 472); }
    }

    /// <summary>
    /// IntProperty: SelectedPage
    /// </summary>
    public unsafe int SelectedPage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }

    /// <summary>
    /// IntProperty: LastPageCount
    /// </summary>
    public unsafe int LastPageCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    /// <summary>
    /// StrProperty: ForcePage
    /// </summary>
    public unsafe BmSDK.FString ForcePage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }

    /// <summary>
    /// FloatProperty: MenuX
    /// </summary>
    public unsafe float MenuX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// FloatProperty: MenuBottom
    /// </summary>
    public unsafe float MenuBottom
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// FloatProperty: Width
    /// </summary>
    public unsafe float Width
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// FloatProperty: SelectedPageWidth
    /// </summary>
    public unsafe float SelectedPageWidth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// FloatProperty: SelectedPageHeight
    /// </summary>
    public unsafe float SelectedPageHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// FloatProperty: YOffset
    /// </summary>
    public unsafe float YOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// FloatProperty: SelectedItemY
    /// </summary>
    public unsafe float SelectedItemY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// FloatProperty: X
    /// </summary>
    public unsafe float X
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// FloatProperty: Y
    /// </summary>
    public unsafe float Y
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// IntProperty: Pad
    /// </summary>
    public unsafe int Pad
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// IntProperty: LastPad
    /// </summary>
    public unsafe int LastPad
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// FloatProperty: RepeatTime
    /// </summary>
    public unsafe float RepeatTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// IntProperty: RepeatFrame
    /// </summary>
    public unsafe int RepeatFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// FloatProperty: NextRepeatTime
    /// </summary>
    public unsafe float NextRepeatTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    /// <summary>
    /// ObjectProperty: ItemFont
    /// </summary>
    public unsafe BmSDK.Engine.Font ItemFont
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Font>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// ObjectProperty: TitleFont
    /// </summary>
    public unsafe BmSDK.Engine.Font TitleFont
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Font>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// FloatProperty: TitleY
    /// </summary>
    public unsafe float TitleY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }

    /// <summary>
    /// FloatProperty: MenuY
    /// </summary>
    public unsafe float MenuY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// FloatProperty: MenuXGap
    /// </summary>
    public unsafe float MenuXGap
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// FloatProperty: MenuDataWidth
    /// </summary>
    public unsafe float MenuDataWidth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 572); }
    }

    /// <summary>
    /// FloatProperty: ItemH
    /// </summary>
    public unsafe float ItemH
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// FloatProperty: ItemGapH
    /// </summary>
    public unsafe float ItemGapH
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// FloatProperty: InitRepeatTime
    /// </summary>
    public unsafe float InitRepeatTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }

    /// <summary>
    /// FloatProperty: MinRepeatTime
    /// </summary>
    public unsafe float MinRepeatTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    /// <summary>
    /// IntProperty: InitRepeatFrames
    /// </summary>
    public unsafe int InitRepeatFrames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// Struct: FShowEntry
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public partial record struct FShowEntry
    {
        /// <summary>
        /// BoolProperty: Value
        /// </summary>
        public unsafe bool Value
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// StrProperty: Label
        /// </summary>
        public unsafe BmSDK.FString Label
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        /// <summary>
        /// StrProperty: Command
        /// </summary>
        public unsafe BmSDK.FString Command
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }
    }
}
