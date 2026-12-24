namespace BmSDK.Engine;

/// <summary>
/// This class holds the data used in reading/writing online profile settings.
/// Online profile settings are stored by an external service.
/// </summary>
public partial class OnlineProfileSettings : BmSDK.Engine.OnlinePlayerStorage, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.OnlineProfileSettings", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as OnlineProfileSettings.
    /// </summary>
    public static OnlineProfileSettings DefaultObject => (OnlineProfileSettings)StaticClass().DefaultObject;

    internal OnlineProfileSettings() { }

    /// <summary>
    /// Constructs a new OnlineProfileSettings
    /// </summary>
    public OnlineProfileSettings(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, OnlineProfileSettings Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected OnlineProfileSettings(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineProfileSettings>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_SetToDefaults;
    /// <summary>
    /// Sets all of the profile settings to their default values
    /// </summary>
    public unsafe override void SetToDefaults()
    {
        if (__name_SetToDefaults.Index == 0) __name_SetToDefaults = new("SetToDefaults");
        var funcManaged = this.FindFunction(__name_SetToDefaults, false);
        byte* paramsPtr = stackalloc byte[0];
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

    /// <summary>
    /// Enum of player's voice through speakers preference stored by the online service
    /// Used with Profile ID PSI_VoiceThruSpeakers
    /// </summary>
    public enum EProfileVoiceThruSpeakersOptions : byte
    {
        PVTSO_Off = 0,
        PVTSO_On = 1,
        PVTSO_Both = 2,
        PVTSO_MAX = 3,
    }

    /// <summary>
    /// Enum of player's vibration preferences stored by the online service
    /// Used with Profile ID PSI_ControllerVibration
    /// </summary>
    public enum EProfileControllerVibrationToggleOptions : byte
    {
        PCVTO_Off = 0,
        PCVTO_IgnoreThis = 1,
        PCVTO_IgnoreThis2 = 2,
        PCVTO_On = 3,
        PCVTO_MAX = 4,
    }

    /// <summary>
    /// Enum of player's omnidirectional evade preferences stored by the online service
    /// Used with Profile ID OmniDirEvade
    /// </summary>
    public enum EProfileOmniDirEvadeOptions : byte
    {
        PODI_Off = 0,
        PODI_On = 1,
        PODI_MAX = 2,
    }

    /// <summary>
    /// Enum of player's X axis invert preferences stored by the online service
    /// Used with Profile ID PSI_YInversion
    /// </summary>
    public enum EProfileXInversionOptions : byte
    {
        PXIO_Off = 0,
        PXIO_On = 1,
        PXIO_MAX = 2,
    }

    /// <summary>
    /// Enum of player's Y axis invert preferences stored by the online service
    /// Used with Profile ID PSI_YInversion
    /// </summary>
    public enum EProfileYInversionOptions : byte
    {
        PYIO_Off = 0,
        PYIO_On = 1,
        PYIO_MAX = 2,
    }

    /// <summary>
    /// Enum of player's race gas control preferences stored by the online service
    /// Used with Profile ID PSI_RaceAcceleratorControl
    /// </summary>
    public enum EProfileRaceAcceleratorControlOptions : byte
    {
        PRACO_Trigger = 0,
        PRACO_Button = 1,
        PRACO_MAX = 2,
    }

    /// <summary>
    /// Enum of player's race brake control preferences stored by the online service
    /// Used with Profile ID PSI_RaceCameraLocation
    /// </summary>
    public enum EProfileRaceBrakeControlOptions : byte
    {
        PRBCO_Trigger = 0,
        PRBCO_Button = 1,
        PRBCO_MAX = 2,
    }

    /// <summary>
    /// Enum of player's race camera preferences stored by the online service
    /// Used with Profile ID PSI_RaceCameraLocation
    /// </summary>
    public enum EProfileRaceCameraLocationOptions : byte
    {
        PRCLO_Behind = 0,
        PRCLO_Front = 1,
        PRCLO_Inside = 2,
        PRCLO_MAX = 3,
    }

    /// <summary>
    /// Enum of player's car transmission preferences stored by the online service
    /// Used with Profile ID PSI_RaceTransmission
    /// </summary>
    public enum EProfileRaceTransmissionOptions : byte
    {
        PRTO_Auto = 0,
        PRTO_Manual = 1,
        PRTO_MAX = 2,
    }

    /// <summary>
    /// Enum of movement stick preferences stored by the online service
    /// Used with Profile ID PSI_MovementControl
    /// </summary>
    public enum EProfileMovementControlOptions : byte
    {
        PMCO_L_Thumbstick = 0,
        PMCO_R_Thumbstick = 1,
        PMCO_MAX = 2,
    }

    /// <summary>
    /// Enum of auto center preferences stored by the online service
    /// Used with Profile ID PSI_AutoCenter
    /// </summary>
    public enum EProfileAutoCenterOptions : byte
    {
        PACO_Off = 0,
        PACO_On = 1,
        PACO_MAX = 2,
    }

    /// <summary>
    /// Enum of auto aim preferences stored by the online service
    /// Used with Profile ID PSI_AutoAim
    /// </summary>
    public enum EProfileAutoAimOptions : byte
    {
        PAAO_Off = 0,
        PAAO_On = 1,
        PAAO_MAX = 2,
    }

    /// <summary>
    /// Enum of team color preferences stored by the online service
    /// Used with Profile ID PSI_PreferredColor1 &amp; PSI_PreferredColor2
    /// </summary>
    public enum EProfilePreferredColorOptions : byte
    {
        PPCO_None = 0,
        PPCO_Black = 1,
        PPCO_White = 2,
        PPCO_Yellow = 3,
        PPCO_Orange = 4,
        PPCO_Pink = 5,
        PPCO_Red = 6,
        PPCO_Purple = 7,
        PPCO_Blue = 8,
        PPCO_Green = 9,
        PPCO_Brown = 10,
        PPCO_Silver = 11,
        PPCO_MAX = 12,
    }

    /// <summary>
    /// Enum of controller sensitivity profile values stored by the online service
    /// Used with Profile ID PSI_ControllerSensitivity
    /// </summary>
    public enum EProfileControllerSensitivityOptions : byte
    {
        PCSO_Medium = 0,
        PCSO_Low = 1,
        PCSO_High = 2,
        PCSO_MAX = 3,
    }

    /// <summary>
    /// Enum of difficulty profile values stored by the online service
    /// Used with Profile ID PSI_GameDifficulty
    /// </summary>
    public enum EProfileDifficultyOptions : byte
    {
        PDO_Normal = 0,
        PDO_Easy = 1,
        PDO_Hard = 2,
        PDO_MAX = 3,
    }

    /// <summary>
    /// Holds the list of profile settings to read from the service.
    /// <br/>NOTE: Only used for a read request and populated by the subclass
    /// </summary>
    public unsafe BmSDK.TArray<int> ProfileSettingIds
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    /// <summary>
    /// These are the settings to use when no setting has been specified yet for
    /// a given id. These values should be used by subclasses to fill in per game
    /// default settings
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.OnlinePlayerStorage.FOnlineProfileSetting> DefaultSettings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlinePlayerStorage.FOnlineProfileSetting>>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    /// <summary>
    /// Mappings for owner information
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Settings.FIdToStringMapping> OwnerMappings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Settings.FIdToStringMapping>>(Ptr + 108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 108); }
    }

    /// <summary>
    /// Enum of profile setting IDs
    /// </summary>
    public enum EProfileSettingID : byte
    {
        PSI_Unknown = 0,
        /// <summary>
        /// These are all read only
        /// </summary>
        PSI_ControllerVibration = 1,
        PSI_YInversion = 2,
        PSI_GamerCred = 3,
        PSI_GamerRep = 4,
        PSI_VoiceMuted = 5,
        PSI_VoiceThruSpeakers = 6,
        PSI_VoiceVolume = 7,
        PSI_GamerPictureKey = 8,
        PSI_GamerMotto = 9,
        PSI_GamerTitlesPlayed = 10,
        PSI_GamerAchievementsEarned = 11,
        PSI_GameDifficulty = 12,
        PSI_ControllerSensitivity = 13,
        PSI_PreferredColor1 = 14,
        PSI_PreferredColor2 = 15,
        PSI_AutoAim = 16,
        PSI_AutoCenter = 17,
        PSI_MovementControl = 18,
        PSI_RaceTransmission = 19,
        PSI_RaceCameraLocation = 20,
        PSI_RaceBrakeControl = 21,
        PSI_RaceAcceleratorControl = 22,
        PSI_GameCredEarned = 23,
        PSI_GameAchievementsEarned = 24,
        PSI_EndLiveIds = 25,
        /// <summary>
        /// Non-Live value that is used to invalidate a stored profile when the versions mismatch
        /// </summary>
        PSI_ProfileVersionNum = 26,
        /// <summary>
        /// Tracks how many times the profile has been saved
        /// </summary>
        PSI_ProfileSaveCount = 27,
        PSI_MAX = 28,
    }
}
