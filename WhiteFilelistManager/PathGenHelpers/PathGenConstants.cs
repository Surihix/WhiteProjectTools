namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenConstants
    {
        public static readonly char[] LettersList = new[]
        {
            'a','b','c','d','e','f','g','h','i','j','k','l','m',
            'n','o','p','q','r','s','t','u','v','w','x','y','z'
        };

        #region ac directory
        public static readonly string AcSchedulePath = "ac/schedule";
        #endregion

        #region bg directory
        public static readonly string BgLocPath = "bg/loc";
        #endregion

        #region btscene directories
        public static readonly string BtscenePackClbPath = "btscene/pack/clb";
        public static readonly string BtscenePackWdbPath = "btscene/pack/wdb";
        public static readonly string BtsceneWdbEntryPath = "btscene/wdb/entry";
        #endregion

        #region chr directories
        public static readonly string ChrExtePath = "chr/exte";
        public static readonly string ChrFaPath = "chr/fa";
        public static readonly string ChrMonPath = "chr/mon";
        public static readonly string ChrNpcPath = "chr/npc";
        public static readonly string ChrPcPath = "chr/pc";
        public static readonly string ChrSummonPath = "chr/summon";
        public static readonly string ChrWeaponPath = "chr/weapon";
        #endregion

        #region db directories
        public static readonly string DbAiPath = "db/ai";
        public static readonly string DbAiNpcPackPath = "db/ai/npc/pack";
        public static readonly string DbAiPartyInterestpointPath = "db/ai/party/interestpoint";
        public static readonly string DbAiPartyTalkPath = "db/ai/party/talk";
        public static readonly string DbAiPartyVoicePath = "db/ai/party/voice";
        public static readonly string DbBgPath = "db/bg";
        public static readonly string DbBtscenetablePath = "db/btscenetable";
        public static readonly string DbScriptPath = "db/script";
        public static readonly string DbSelectPath = "db/select";
        #endregion

        #region event directory
        public static readonly string EventSchedulePath = "event/schedule";
        #endregion

        #region gui directories
        public static readonly string GuiScenePath = "gui/scene";
        public static readonly string GuiResidentAutoclipPath = "gui/resident/autoclip";
        public static readonly string GuiResidentClipbgPath = "gui/resident/clipbg";
        public static readonly string GuiResidentFacePath = "gui/resident/face";
        public static readonly string GuiResidentFacebookPath = "gui/resident/facebook";
        public static readonly string GuiResidentMissionPath = "gui/resident/mission";
        public static readonly string GuiResidentMonsterPath = "gui/resident/monster";
        public static readonly string GuiResidentPackPath = "gui/resident/pack";
        public static readonly string GuiResidentReviewPath = "gui/resident/review";
        public static readonly string GuiResidentShopPath = "gui/resident/shop";
        public static readonly string GuiResidentStatusPath = "gui/resident/status";
        public static readonly string GuiResidentTutorialPath = "gui/resident/tutorial";
        #endregion

        #region mot directories
        public static readonly string MotExtePath = "mot/exte";
        public static readonly string MotFaPath = "mot/fa";
        public static readonly string MotMonPath = "mot/mon";
        public static readonly string MotNpcPath = "mot/npc";
        public static readonly string MotPcPath = "mot/pc";
        public static readonly string MotSummonPath = "mot/summon";
        public static readonly string MotWeaponPath = "mot/weapon";
        #endregion

        #region railcam directory
        public static readonly string RailcamLocPath = "railcam/loc";
        #endregion

        #region scene directories
        public static readonly string SceneSPath = "scene/s";
        public static readonly string SceneAiPath = "scene/ai";
        public static readonly string SceneTalkPath = "scene/talk";
        public static readonly string SceneCameraScenePath = "scene/camera/scene";
        public static readonly string SceneLayScenePath = "scene/lay/scene";
        public static readonly string VFXVLeafInsBinVleafInstancePath = "VFX/VLeafIns/bin/VLeafInstance.win32.vinsbin";
        #endregion

        #region sound directory
        public static readonly string SoundPackPath = "sound/pack";
        #endregion

        #region sys directories
        public static readonly string SysDlcKeyFilePath = "sys/dlc/key/key00000000.dat";
        public static readonly string SysX360SaveDataEtcSaveIconPath = "sys/x360/savedata/etc/saveicon";
        public static readonly string SysX360SaveDataUsSaveIconPath = "sys/x360/savedata/us/saveicon";
        public static readonly string SysPs3SaveDataUsSaveIconPath = "sys/ps3/savedata/us/saveicon";
        #endregion

        #region txtres directories
        public static readonly string TxtresAcPath = "txtres/ac";
        public static readonly string TxtresEventPath = "txtres/event";
        public static readonly string TxtresZonePath = "txtres/zone";
        #endregion

        #region vfx directories
        public static readonly string VfxAcPath = "vfx/ac";
        public static readonly string VfxChrPath = "vfx/chr";
        public static readonly string VfxEventPath = "vfx/event";
        public static readonly string VfxFieldPath = "vfx/field";
        #endregion

        #region zone directory
        public static readonly string ZoneLipPath = "zone/lip";
        public static readonly string ZoneZPath = "zone/z";
        public static readonly string ZoneFilelistPath = "zone/filelist_z";
        #endregion

        public static readonly int MaxFilelistChunkLimit = 8250;

        public static readonly string[] UncompressedExtensions = new string[2]
        {
            ".bik", ".scd"
        };
    }
}