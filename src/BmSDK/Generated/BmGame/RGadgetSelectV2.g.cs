#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGadgetSelectV2<br/>
/// (size = 556)
/// (flags = 18)
/// </summary>
public partial class RGadgetSelectV2 : BmSDK.BmGame.RGadgetSelect, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGadgetSelectV2", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGadgetSelectV2.
    /// </summary>
    public static RGadgetSelectV2 DefaultObject => (RGadgetSelectV2)StaticClass().DefaultObject;

    internal RGadgetSelectV2() { }

    /// <summary>
    /// Constructs a new RGadgetSelectV2
    /// </summary>
    public RGadgetSelectV2(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGadgetSelectV2 Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGadgetSelectV2(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGadgetSelectV2>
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

    private static BmSDK.FName __name_GadgetUpdated;
    /// <summary>
    /// Function: GadgetUpdated
    /// </summary>
    public unsafe override void GadgetUpdated()
    {
        if (__name_GadgetUpdated.Index == 0) __name_GadgetUpdated = new("GadgetUpdated");
        var funcManaged = this.FindFunction(__name_GadgetUpdated, false);
        byte* paramsPtr = stackalloc byte[0];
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
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Row, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Column, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GadgetSelected;
    /// <summary>
    /// Function: GadgetSelected
    /// </summary>
    public unsafe override void GadgetSelected(byte Row, byte Column)
    {
        if (__name_GadgetSelected.Index == 0) __name_GadgetSelected = new("GadgetSelected");
        var funcManaged = this.FindFunction(__name_GadgetSelected, false);
        byte* paramsPtr = stackalloc byte[24];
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
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    /// <summary>
    /// Function: DrawHUD
    /// </summary>
    public unsafe override void DrawHUD(BmSDK.Engine.HUD H)
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(H, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeState;
    /// <summary>
    /// Function: ChangeState
    /// </summary>
    public unsafe virtual void ChangeState(BmSDK.BmGame.RGadgetSelectV2.EGadgetSelectState NewState)
    {
        if (__fn_ChangeState?.IsValid != true) __fn_ChangeState = this.FindFunction("ChangeState", true);
        var funcManaged = __fn_ChangeState;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGadgetList;
    /// <summary>
    /// Function: UpdateGadgetList
    /// </summary>
    public unsafe virtual void UpdateGadgetList()
    {
        if (__fn_UpdateGadgetList?.IsValid != true) __fn_UpdateGadgetList = this.FindFunction("UpdateGadgetList", true);
        var funcManaged = __fn_UpdateGadgetList;
        byte* paramsPtr = stackalloc byte[4];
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
        GSS_Closed = 0,
        GSS_UpOpen = 1,
        GSS_DownOpen = 2,
        GSS_MAX = 3,
    }

    /// <summary>
    /// InlineArray{StructProperty}: UpOffset
    /// </summary>
    public InlineArray<System.Numerics.Vector2> UpOffset => new(8, Ptr + 84, 8, this);

    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 84);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 92);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 100);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 108);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 116);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 124);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 132);
    /// <summary>
    /// StructProperty: UpOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 UpOffset_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 140);

    /// <summary>
    /// InlineArray{StructProperty}: DownOffset
    /// </summary>
    public InlineArray<System.Numerics.Vector2> DownOffset => new(5, Ptr + 148, 8, this);

    /// <summary>
    /// StructProperty: DownOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 DownOffset_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 148);
    /// <summary>
    /// StructProperty: DownOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 DownOffset_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 156);
    /// <summary>
    /// StructProperty: DownOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 DownOffset_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 164);
    /// <summary>
    /// StructProperty: DownOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 DownOffset_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 172);
    /// <summary>
    /// StructProperty: DownOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 DownOffset_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 180);

    /// <summary>
    /// InlineArray{IntProperty}: UpSelectIndex
    /// </summary>
    public InlineArray<int> UpSelectIndex => new(9, Ptr + 188, 4, this);

    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 192); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 196); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 204); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 208); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 212); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 216); }
    }
    /// <summary>
    /// IntProperty: UpSelectIndex
    /// </summary>
    public unsafe int UpSelectIndex_8
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    /// <summary>
    /// InlineArray{IntProperty}: DownSelectIndex
    /// </summary>
    public InlineArray<int> DownSelectIndex => new(9, Ptr + 224, 4, this);

    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }
    /// <summary>
    /// IntProperty: DownSelectIndex
    /// </summary>
    public unsafe int DownSelectIndex_8
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// StructProperty: GadgetSelectOrigin
    /// </summary>
    public unsafe ref System.Numerics.Vector2 GadgetSelectOrigin
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 260);

    /// <summary>
    /// StructProperty: IconSize
    /// </summary>
    public unsafe ref System.Numerics.Vector2 IconSize
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 268);

    /// <summary>
    /// StructProperty: GadgetSelectRadius
    /// </summary>
    public unsafe ref System.Numerics.Vector2 GadgetSelectRadius
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 276);

    /// <summary>
    /// ObjectProperty: ArrowMat
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInterface ArrowMat
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInterface>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }

    /// <summary>
    /// StructProperty: SmallArrowSize
    /// </summary>
    public unsafe ref System.Numerics.Vector2 SmallArrowSize
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 288);

    /// <summary>
    /// StructProperty: LargeArrowSize
    /// </summary>
    public unsafe ref System.Numerics.Vector2 LargeArrowSize
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 296);

    /// <summary>
    /// StructProperty: TextPosition
    /// </summary>
    public unsafe ref System.Numerics.Vector2 TextPosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 304);

    /// <summary>
    /// InlineArray{StructProperty}: CurrentOffset
    /// </summary>
    public InlineArray<System.Numerics.Vector2> CurrentOffset => new(8, Ptr + 312, 8, this);

    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 312);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 320);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 328);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 336);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 344);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 352);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 360);
    /// <summary>
    /// StructProperty: CurrentOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector2 CurrentOffset_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector2>(Ptr + 368);

    /// <summary>
    /// InlineArray{NameProperty}: CurrentGadgets
    /// </summary>
    public InlineArray<BmSDK.FName> CurrentGadgets => new(8, Ptr + 376, 8, this);

    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 376); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 384); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 392); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 400); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 408); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 416); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 424); }
    }
    /// <summary>
    /// NameProperty: CurrentGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentGadgets_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// InlineArray{NameProperty}: CurrentExtraGadgets
    /// </summary>
    public InlineArray<BmSDK.FName> CurrentExtraGadgets => new(8, Ptr + 440, 8, this);

    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 472); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }
    /// <summary>
    /// NameProperty: CurrentExtraGadgets
    /// </summary>
    public unsafe BmSDK.FName CurrentExtraGadgets_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// InlineArray{ByteProperty}: CurrentAllowSubClasses
    /// </summary>
    public InlineArray<byte> CurrentAllowSubClasses => new(8, Ptr + 504, 1, this);

    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 505); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 505); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 506); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 506); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 507); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 507); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 509); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 509); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 510); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 510); }
    }
    /// <summary>
    /// ByteProperty: CurrentAllowSubClasses
    /// </summary>
    public unsafe byte CurrentAllowSubClasses_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 511); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 511); }
    }

    /// <summary>
    /// ByteProperty: CurrentState
    /// </summary>
    public unsafe BmSDK.BmGame.RGadgetSelectV2.EGadgetSelectState CurrentState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGadgetSelectV2.EGadgetSelectState>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// InlineArray{IntProperty}: CurrentSelectIndex
    /// </summary>
    public InlineArray<int> CurrentSelectIndex => new(9, Ptr + 516, 4, this);

    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }
    /// <summary>
    /// IntProperty: CurrentSelectIndex
    /// </summary>
    public unsafe int CurrentSelectIndex_8
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    /// <summary>
    /// IntProperty: GadgetToDisplay
    /// </summary>
    public unsafe int GadgetToDisplay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }
}
