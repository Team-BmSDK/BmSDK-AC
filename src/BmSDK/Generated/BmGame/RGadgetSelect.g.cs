namespace BmSDK.BmGame;

public partial class RGadgetSelect : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGadgetSelect", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGadgetSelect.
    /// </summary>
    public static RGadgetSelect DefaultObject => (RGadgetSelect)StaticClass().DefaultObject;

    internal RGadgetSelect() { }

    /// <summary>
    /// Constructs a new RGadgetSelect
    /// </summary>
    public RGadgetSelect(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGadgetSelect Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGadgetSelect(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelect>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_DisplayedGadgetChanged;
    public unsafe virtual void DisplayedGadgetChanged()
    {
        if (__name_DisplayedGadgetChanged.Index == 0) __name_DisplayedGadgetChanged = new("DisplayedGadgetChanged");
        var funcManaged = this.FindFunction(__name_DisplayedGadgetChanged, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    public unsafe virtual void DrawHUD(BmSDK.Engine.HUD H)
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(H, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShowRequiredGadget;
    public unsafe virtual void ShowRequiredGadget(BmSDK.FName GadgetName)
    {
        if (__name_ShowRequiredGadget.Index == 0) __name_ShowRequiredGadget = new("ShowRequiredGadget");
        var funcManaged = this.FindFunction(__name_ShowRequiredGadget, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShowFailedGadget;
    public unsafe virtual void ShowFailedGadget(BmSDK.BmGame.RInventoryGadget TheGadget)
    {
        if (__name_ShowFailedGadget.Index == 0) __name_ShowFailedGadget = new("ShowFailedGadget");
        var funcManaged = this.FindFunction(__name_ShowFailedGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheGadget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendGadgetsToFlash;
    public unsafe virtual void SendGadgetsToFlash()
    {
        if (__fn_SendGadgetsToFlash?.IsValid != true) __fn_SendGadgetsToFlash = this.FindFunction("SendGadgetsToFlash", true);
        var funcManaged = __fn_SendGadgetsToFlash;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HideGadgetSelect;
    public unsafe virtual void HideGadgetSelect()
    {
        if (__name_HideGadgetSelect.Index == 0) __name_HideGadgetSelect = new("HideGadgetSelect");
        var funcManaged = this.FindFunction(__name_HideGadgetSelect, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GadgetUpdated;
    public unsafe virtual void GadgetUpdated()
    {
        if (__name_GadgetUpdated.Index == 0) __name_GadgetUpdated = new("GadgetUpdated");
        var funcManaged = this.FindFunction(__name_GadgetUpdated, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    public unsafe virtual void Init(BmSDK.BmGame.RPlayerController PC)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoubleGadget;
    public unsafe virtual void DoubleGadget(byte Row, byte Column)
    {
        if (__name_DoubleGadget.Index == 0) __name_DoubleGadget = new("DoubleGadget");
        var funcManaged = this.FindFunction(__name_DoubleGadget, false);
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GadgetSelected;
    public unsafe virtual void GadgetSelected(byte Row, byte Column)
    {
        if (__name_GadgetSelected.Index == 0) __name_GadgetSelected = new("GadgetSelected");
        var funcManaged = this.FindFunction(__name_GadgetSelected, false);
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CycleGadgets;
    public unsafe virtual void CycleGadgets(int Direction)
    {
        if (__fn_CycleGadgets?.IsValid != true) __fn_CycleGadgets = this.FindFunction("CycleGadgets", true);
        var funcManaged = __fn_CycleGadgets;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Direction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrevGadget;
    public unsafe virtual void PrevGadget()
    {
        if (__fn_PrevGadget?.IsValid != true) __fn_PrevGadget = this.FindFunction("PrevGadget", true);
        var funcManaged = __fn_PrevGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NextGadget;
    public unsafe virtual void NextGadget()
    {
        if (__fn_NextGadget?.IsValid != true) __fn_NextGadget = this.FindFunction("NextGadget", true);
        var funcManaged = __fn_NextGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectGadget;
    public unsafe virtual void SelectGadget(int Gadget)
    {
        if (__fn_SelectGadget?.IsValid != true) __fn_SelectGadget = this.FindFunction("SelectGadget", true);
        var funcManaged = __fn_SelectGadget;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Gadget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateSelectedGadget;
    public unsafe virtual void UpdateSelectedGadget(float DeltaTime, bool bCanCycleGadgets)
    {
        if (__fn_UpdateSelectedGadget?.IsValid != true) __fn_UpdateSelectedGadget = this.FindFunction("UpdateSelectedGadget", true);
        var funcManaged = __fn_UpdateSelectedGadget;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanCycleGadgets, paramsPtr + 4);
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

    private static BmSDK.FName __name_Tick;
    public unsafe virtual void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHighlightedGadget;
    public unsafe virtual void ShowHighlightedGadget()
    {
        if (__fn_ShowHighlightedGadget?.IsValid != true) __fn_ShowHighlightedGadget = this.FindFunction("ShowHighlightedGadget", true);
        var funcManaged = __fn_ShowHighlightedGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetHUDHidden;
    public unsafe virtual void SetHUDHidden(bool bHide, bool bImmediate = default)
    {
        if (__name_SetHUDHidden.Index == 0) __name_SetHUDHidden = new("SetHUDHidden");
        var funcManaged = this.FindFunction(__name_SetHUDHidden, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHide, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bImmediate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AutoSelectGadgetAndOpenHud;
    public unsafe virtual void AutoSelectGadgetAndOpenHud(BmSDK.Class GadgetClass, bool ShowChangeOnHud = default)
    {
        if (__name_AutoSelectGadgetAndOpenHud.Index == 0) __name_AutoSelectGadgetAndOpenHud = new("AutoSelectGadgetAndOpenHud");
        var funcManaged = this.FindFunction(__name_AutoSelectGadgetAndOpenHud, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShowChangeOnHud, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GadgetGadgetSelected;
    public unsafe virtual void GadgetGadgetSelected()
    {
        if (__fn_GadgetGadgetSelected?.IsValid != true) __fn_GadgetGadgetSelected = this.FindFunction("GadgetGadgetSelected", true);
        var funcManaged = __fn_GadgetGadgetSelected;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PawnChanged;
    public unsafe virtual void PawnChanged()
    {
        if (__name_PawnChanged.Index == 0) __name_PawnChanged = new("PawnChanged");
        var funcManaged = this.FindFunction(__name_PawnChanged, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    public unsafe BmSDK.BmGame.RPlayerController OwnerPC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    public unsafe float FadeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    public unsafe float TimeTillFadeOut
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 52); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }
    }

    public unsafe bool bDrawPCLayout
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 56); }
    }

    public unsafe bool bShowingGadgetHud
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 56); }
    }

    public unsafe bool NetClientHasInitialisedFlash
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 56); }
    }

    public unsafe bool WaitingToRecentre
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 56); }
    }

    public unsafe float DiagonalInDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }

    public unsafe float DiagonalOutDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 64); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }
    }

    public unsafe byte SelectedColumn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 68); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 68); }
    }

    public unsafe byte SelectedRow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 69); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 69); }
    }

    public unsafe byte LastColumn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 70); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 70); }
    }

    public unsafe byte LastRow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 71); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 71); }
    }

    public unsafe byte LastHighlightedColumn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    public unsafe byte LastHighlightedRow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 73); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 73); }
    }

    public unsafe byte DoubleTapColumn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 74); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 74); }
    }

    public unsafe byte DoubleTapRow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 75); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 75); }
    }

    public unsafe float LastSelectionTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 76); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 76); }
    }

    public unsafe float DoubleTapTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }
}
