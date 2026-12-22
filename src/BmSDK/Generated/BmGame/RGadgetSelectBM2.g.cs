#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGadgetSelectBM2<br/>
/// (size = 172)
/// (flags = 18)
/// </summary>
public partial class RGadgetSelectBM2 : BmSDK.BmGame.RGadgetSelect, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGadgetSelectBM2", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGadgetSelectBM2.
    /// </summary>
    public static RGadgetSelectBM2 DefaultObject => (RGadgetSelectBM2)StaticClass().DefaultObject;

    internal RGadgetSelectBM2() { }

    /// <summary>
    /// Constructs a new RGadgetSelectBM2
    /// </summary>
    public RGadgetSelectBM2(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGadgetSelectBM2 Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGadgetSelectBM2(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectBM2>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_PawnChanged;
    /// <summary>
    /// Function: PawnChanged
    /// </summary>
    public unsafe override void PawnChanged()
    {
        if (__name_PawnChanged.Index == 0) __name_PawnChanged = new("PawnChanged");
        var funcManaged = this.FindFunction(__name_PawnChanged, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HideGadgetSelect;
    /// <summary>
    /// Function: HideGadgetSelect
    /// </summary>
    public unsafe override void HideGadgetSelect()
    {
        if (__name_HideGadgetSelect.Index == 0) __name_HideGadgetSelect = new("HideGadgetSelect");
        var funcManaged = this.FindFunction(__name_HideGadgetSelect, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GadgetSelectedInternal;
    /// <summary>
    /// Function: GadgetSelectedInternal
    /// </summary>
    public unsafe virtual void GadgetSelectedInternal(byte Row, byte Column)
    {
        if (__fn_GadgetSelectedInternal?.IsValid != true) __fn_GadgetSelectedInternal = this.FindFunction("GadgetSelectedInternal", true);
        var funcManaged = __fn_GadgetSelectedInternal;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsGadgetPresent;
    /// <summary>
    /// Function: IsGadgetPresent
    /// </summary>
    public unsafe virtual bool IsGadgetPresent(int GadgetIndex, bool OuterRing)
    {
        if (__fn_IsGadgetPresent?.IsValid != true) __fn_IsGadgetPresent = this.FindFunction("IsGadgetPresent", true);
        var funcManaged = __fn_IsGadgetPresent;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OuterRing, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_GadgetSelected;
    /// <summary>
    /// Function: GadgetSelected
    /// </summary>
    public unsafe override void GadgetSelected(byte Row, byte Column)
    {
        if (__name_GadgetSelected.Index == 0) __name_GadgetSelected = new("GadgetSelected");
        var funcManaged = this.FindFunction(__name_GadgetSelected, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoubleGadget;
    /// <summary>
    /// Function: DoubleGadget
    /// </summary>
    public unsafe override void DoubleGadget(byte Row, byte Column)
    {
        if (__name_DoubleGadget.Index == 0) __name_DoubleGadget = new("DoubleGadget");
        var funcManaged = this.FindFunction(__name_DoubleGadget, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    /// <summary>
    /// Function: Tick
    /// </summary>
    public unsafe override void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetGadgetIndexPC;
    /// <summary>
    /// Function: GetGadgetIndexPC
    /// </summary>
    public unsafe virtual int GetGadgetIndexPC(BmSDK.FName GadgetName)
    {
        if (__fn_GetGadgetIndexPC?.IsValid != true) __fn_GetGadgetIndexPC = this.FindFunction("GetGadgetIndexPC", true);
        var funcManaged = __fn_GetGadgetIndexPC;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetGadgetIndex;
    /// <summary>
    /// Function: GetGadgetIndex
    /// </summary>
    public unsafe virtual int GetGadgetIndex(BmSDK.FName GadgetName)
    {
        if (__fn_GetGadgetIndex?.IsValid != true) __fn_GetGadgetIndex = this.FindFunction("GetGadgetIndex", true);
        var funcManaged = __fn_GetGadgetIndex;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_ShowRequiredGadget;
    /// <summary>
    /// Function: ShowRequiredGadget
    /// </summary>
    public unsafe override void ShowRequiredGadget(BmSDK.FName GadgetName)
    {
        if (__name_ShowRequiredGadget.Index == 0) __name_ShowRequiredGadget = new("ShowRequiredGadget");
        var funcManaged = this.FindFunction(__name_ShowRequiredGadget, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShowFailedGadget;
    /// <summary>
    /// Function: ShowFailedGadget
    /// </summary>
    public unsafe override void ShowFailedGadget(BmSDK.BmGame.RInventoryGadget TheGadget)
    {
        if (__name_ShowFailedGadget.Index == 0) __name_ShowFailedGadget = new("ShowFailedGadget");
        var funcManaged = this.FindFunction(__name_ShowFailedGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheGadget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeState;
    /// <summary>
    /// Function: ChangeState
    /// </summary>
    public unsafe virtual void ChangeState(BmSDK.BmGame.RGadgetSelectBM2.EGadgetSelectState NewState)
    {
        if (__fn_ChangeState?.IsValid != true) __fn_ChangeState = this.FindFunction("ChangeState", true);
        var funcManaged = __fn_ChangeState;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CoordinatesToGadgetIndex;
    /// <summary>
    /// Function: CoordinatesToGadgetIndex
    /// </summary>
    public unsafe virtual int CoordinatesToGadgetIndex(int Column, int Row)
    {
        if (__fn_CoordinatesToGadgetIndex?.IsValid != true) __fn_CoordinatesToGadgetIndex = this.FindFunction("CoordinatesToGadgetIndex", true);
        var funcManaged = __fn_CoordinatesToGadgetIndex;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_UpdateGadgetList;
    /// <summary>
    /// Function: UpdateGadgetList
    /// </summary>
    public unsafe virtual void UpdateGadgetList()
    {
        if (__fn_UpdateGadgetList?.IsValid != true) __fn_UpdateGadgetList = this.FindFunction("UpdateGadgetList", true);
        var funcManaged = __fn_UpdateGadgetList;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AutoSelectGadgetAndOpenHud;
    /// <summary>
    /// Function: AutoSelectGadgetAndOpenHud
    /// </summary>
    public unsafe override void AutoSelectGadgetAndOpenHud(BmSDK.Class GadgetClass, bool ShowChangeOnHud = default)
    {
        if (__name_AutoSelectGadgetAndOpenHud.Index == 0) __name_AutoSelectGadgetAndOpenHud = new("AutoSelectGadgetAndOpenHud");
        var funcManaged = this.FindFunction(__name_AutoSelectGadgetAndOpenHud, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShowChangeOnHud, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DisplayedGadgetChanged;
    /// <summary>
    /// Function: DisplayedGadgetChanged
    /// </summary>
    public unsafe override void DisplayedGadgetChanged()
    {
        if (__name_DisplayedGadgetChanged.Index == 0) __name_DisplayedGadgetChanged = new("DisplayedGadgetChanged");
        var funcManaged = this.FindFunction(__name_DisplayedGadgetChanged, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Synchronise;
    /// <summary>
    /// Function: Synchronise
    /// </summary>
    public unsafe virtual void Synchronise()
    {
        if (__fn_Synchronise?.IsValid != true) __fn_Synchronise = this.FindFunction("Synchronise", true);
        var funcManaged = __fn_Synchronise;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe override void Init(BmSDK.BmGame.RPlayerController PC)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: EGadgetSelectState
    /// </summary>
    public enum EGadgetSelectState : byte
    {
        GSS_UnInitialised = 0,
        GSS_Closed = 1,
        GSS_OpenInnerRing = 2,
        GSS_OpenOuterRing = 3,
        GSS_MAX = 4,
    }

    /// <summary>
    /// InlineArray{NameProperty}: CurrentGadgets
    /// </summary>
    public InlineArray<BmSDK.FName> CurrentGadgets => new(8, Ptr + 84, 8, this);

    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 92); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 92); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 100); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 108); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 116); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 124); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 132); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// IntProperty: CurrentDisplayGadget
    /// </summary>
    public unsafe int CurrentDisplayGadget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// IntProperty: CurrentDoubleGadgetIndex
    /// </summary>
    public unsafe int CurrentDoubleGadgetIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 152); }
    }

    /// <summary>
    /// IntProperty: RequiredGadgetIndex
    /// </summary>
    public unsafe int RequiredGadgetIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 156); }
    }

    /// <summary>
    /// ObjectProperty: PreviouslySelectedGadget
    /// </summary>
    public unsafe BmSDK.BmGame.RInventoryGadget PreviouslySelectedGadget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RInventoryGadget>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// ByteProperty: CurrentState
    /// </summary>
    public unsafe BmSDK.BmGame.RGadgetSelectBM2.EGadgetSelectState CurrentState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGadgetSelectBM2.EGadgetSelectState>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// ByteProperty: PreviousOpenState
    /// </summary>
    public unsafe BmSDK.BmGame.RGadgetSelectBM2.EGadgetSelectState PreviousOpenState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGadgetSelectBM2.EGadgetSelectState>(Ptr + 165); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 165); }
    }

    /// <summary>
    /// BoolProperty: bIsSynced
    /// </summary>
    public unsafe bool bIsSynced
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 168) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 168); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 168); }
    }
}
