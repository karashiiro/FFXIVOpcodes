namespace FFXIVOpcodes.Global
{
    ////////////////////////////////////////////////////////////////////////////////
    /// Lobby Connection IPC Codes
    /**
    * Server IPC Lobby Type Codes.
    */
    enum ServerLobbyIpcType : ushort
    {
        LobbyError = 0x0002,
        LobbyServiceAccountList = 0x000C,
        LobbyCharList = 0x000D,
        LobbyCharCreate = 0x000E,
        LobbyEnterWorld = 0x000F,
        LobbyServerList = 0x0015,
        LobbyRetainerList = 0x0017,
    };

    /**
    * Client IPC Lobby Type Codes.
    */
    enum ClientLobbyIpcType : ushort
    {
        ReqCharList = 0x0003,
        ReqEnterWorld = 0x0004,
        ClientVersionInfo = 0x0005,

        ReqCharDelete = 0x000A,
        ReqCharCreate = 0x000B,
    };

    ////////////////////////////////////////////////////////////////////////////////
    /// Zone Connection IPC Codes
    /**
    * Server IPC Zone Type Codes.
    */
    enum ServerZoneIpcType : ushort
    {
        Init = 0x031E, // 7.58h
        Logout = 0x01C8, // 7.58h
        CFCancel = 0x035A, // 7.58h
        CFDutyInfo = 0x02E7, // 7.58h
        CFNotify = 0x008B, // 7.58h
        CFPreferredRole = 0x028A, // 7.58h
        PartyFinderList = 0x031B, // 7.58h
        PartyFinderListCount = 0x00B3, // 7.58h
        Playtime = 0x0161, // 7.58h
        CFRegistered = 0x0205, // 7.58h
        RSVData = 0x0168, // 7.58h
        RSFData = 0x015E, // 7.58h
        SocialMessage = 0x027E, // 7.58h
        SocialMessage2 = 0x00DB, // 7.58h
        SocialList = 0x0269, // 7.58h
        SocialRequestResponse = 0x00FC, // 7.58h
        ExamineSearchInfo = 0x03C5, // 7.58h
        UpdateSearchInfo = 0x01CD, // 7.58h
        InitSearchInfo = 0x02F6, // 7.58h
        ServerNoticeShort = 0x02F5, // 7.58h
        ServerNotice = 0x02C1, // 7.58h
        SetOnlineStatus = 0x0336, // 7.58h
        LogMessage = 0x0251, // 7.58h
        Countdown = 0x0264, // 7.58h
        CountdownCancel = 0x03D5, // 7.58h
        PartyMessage = 0x0127, // 7.58h
        PlayerAddedToBlacklist = 0x01C9, // 7.58h
        PlayerRemovedFromBlacklist = 0x0381, // 7.58h
        BlackList = 0x025B, // 7.58h
        MarketBoardItemListingCount = 0x02A8, // 7.58h
        MarketBoardItemListing = 0x0163, // 7.58h
        PlayerRetainerInfo = 0x02E3, // 7.58h
        MarketBoardPurchase = 0x016B, // 7.58h
        MarketBoardSale = 0x03E5, // 7.58h
        MarketBoardItemListingHistory = 0x03DA, // 7.58h
        RetainerSaleHistory = 0x02AA, // 7.58h
        RetainerState = 0x0092, // 7.58h
        MarketBoardSearchResult = 0x015D, // 7.58h
        FreeCompanyInfo = 0x02B5, // 7.58h
        ExamineFreeCompanyInfo = 0x0125, // 7.58h
        FreeCompanyDialog = 0x037C, // 7.58h
        StatusEffectList = 0x0393, // 7.58h
        StatusEffectListEureka = 0x00B6, // 7.58h
        StatusEffectListBozja = 0x00EC, // 7.58h
        StatusEffectListOccult = 0x02DC, // 7.58h
        StatusEffectListDouble = 0x009D, // 7.58h
        EffectResult = 0x025D, // 7.58h
        EffectResult4 = 0x03AF, // 7.58h
        EffectResult8 = 0x0135, // 7.58h
        EffectResult16 = 0x020C, // 7.58h
        EffectResultBasic = 0x0126, // 7.58h
        EffectResultBasic4 = 0x029D, // 7.58h
        EffectResultBasic8 = 0x0227, // 7.58h
        EffectResultBasic16 = 0x0154, // 7.58h
        EffectResultBasic32 = 0x01C0, // 7.58h
        EffectResultBasic64 = 0x01C5, // 7.58h
        ActorControl = 0x0175, // 7.58h
        ActorControlSelf = 0x034E, // 7.58h
        ActorControlTarget = 0x027F, // 7.58h
        UpdateHpMpTp = 0x020D, // 7.58h
        Effect = 0x034A, // 7.58h
        AoeEffect8 = 0x0368, // 7.58h
        AoeEffect16 = 0x02BC, // 7.58h
        AoeEffect24 = 0x0078, // 7.58h
        AoeEffect32 = 0x0069, // 7.58h
        StatusEffectListPlayer = 0x0271, // 7.58h
        StatusEffectListPlayerDouble = 0x0386, // 7.58h
        UpdateRecastTimes = 0x009C, // 7.58h
        UpdateDutyRecastTimes = 0x0374, // 7.58h
        UpdateDutyRecastTimes5 = 0x0182, // 7.58h
        UpdateAllianceNormal = 0x02E9, // 7.58h
        UpdateAllianceSmall = 0x011D, // 7.58h
        UpdatePartyMemberPositions = 0x02DE, // 7.58h
        UpdateAllianceNormalMemberPositions = 0x01E7, // 7.58h
        UpdateAllianceSmallMemberPositions = 0x027A, // 7.58h
        GCAffiliation = 0x01A9, // 7.58h
        GatheringLog = 0x03BD, // 7.58h
        CraftingLog = 0x0187, // 7.58h
        PlayerSpawn = 0x00D1, // 7.58h
        NpcSpawn = 0x012C, // 7.58h
        BossSpawn = 0x019F, // 7.58h
        DespawnCharacter = 0x0325, // 7.58h
        ActorMove = 0x03C2, // 7.58h
        ActorSetPos = 0x03AB, // 7.58h
        ActorCast = 0x0324, // 7.58h
        InitZone = 0x00CA, // 7.58h
        UpdateHate = 0x02FA, // 7.58h
        UpdateHater = 0x0120, // 7.58h
        ObjectSpawn = 0x0238, // 7.58h
        ObjectDespawn = 0x0081, // 7.58h
        UpdateClassInfo = 0x01E8, // 7.58h
        UpdateClassInfoEureka = 0x0216, // 7.58h
        UpdateClassInfoBozja = 0x0303, // 7.58h
        UpdateClassInfoOccult = 0x02FB, // 7.58h
        PlayerSetup = 0x015F, // 7.58h
        PlayerStats = 0x01B7, // 7.58h
        FirstAttack = 0x02A9, // 7.58h
        PlayerStateFlags = 0x03CE, // 7.58h
        PlayerClassInfo = 0x0385, // 7.58h
        PlayerBlueMageActions = 0x0224, // 7.58h
        ModelEquip = 0x036B, // 7.58h
        Examine = 0x008A, // 7.58h
        RetainerSummary = 0x0112, // 7.58h
        RetainerInformation = 0x00C5, // 7.58h
        ItemMarketBoardSummary = 0x0098, // 7.58h
        ItemMarketBoardInfo = 0x0391, // 7.58h
        ItemInfo = 0x02F0, // 7.58h
        ContainerInfo = 0x00F5, // 7.58h
        InventoryTransactionFinish = 0x0093, // 7.58h
        InventoryTransaction = 0x023D, // 7.58h
        CurrencyCrystalInfo = 0x017C, // 7.58h
        InventoryActionAck = 0x01CC, // 7.58h
        UpdateInventorySlot = 0x0397, // 7.58h
        EventPlay = 0x015C, // 7.58h
        EventPlay4 = 0x03B4, // 7.58h
        EventPlay8 = 0x022E, // 7.58h
        EventPlay16 = 0x023A, // 7.58h
        EventPlay32 = 0x0306, // 7.58h
        EventPlay64 = 0x00C9, // 7.58h
        EventPlay128 = 0x012E, // 7.58h
        EventPlay255 = 0x01B4, // 7.58h
        EventStart = 0x0152, // 7.58h
        EventFinish = 0x02E4, // 7.58h
        ResultDialog = 0x01A5, // 7.58h
        DesynthResult = 0x017B, // 7.58h
        MiniCactpotInit = 0x0220, // 7.58h
        EnvironmentControl = 0x014E, // 7.58h
        EnvironmentControl4 = 0x00BB, // 7.58h
        EnvironmentControl8 = 0x03BB, // 7.58h
        EnvironmentControl12 = 0x030C, // 7.58h
        SystemLogMessage = 0x02E2, // 7.58h
        SystemLogMessage2 = 0x0071, // 7.58h
        SystemLogMessage4 = 0x02C2, // 7.58h
        SystemLogMessage8 = 0x018E, // 7.58h
        SystemLogMessage16 = 0x00C3, // 7.58h
        BattleTalk2 = 0x034F, // 7.58h
        BattleTalk4 = 0x011E, // 7.58h
        BattleTalk8 = 0x0394, // 7.58h
        MapUpdate = 0x0256, // 7.58h
        MapUpdate4 = 0x0162, // 7.58h
        MapUpdate8 = 0x039D, // 7.58h
        MapUpdate16 = 0x02D7, // 7.58h
        MapUpdate32 = 0x0268, // 7.58h
        MapUpdate64 = 0x02FE, // 7.58h
        MapUpdate128 = 0x0223, // 7.58h
        BalloonTalk2 = 0x0099, // 7.58h
        BalloonTalk4 = 0x0319, // 7.58h
        BalloonTalk8 = 0x0179, // 7.58h
        WeatherChange = 0x0139, // 7.58h
        PlayerTitleList = 0x02A0, // 7.58h
        NpcYell = 0x00B9, // 7.58h
        HousingWardInfo = 0x00C4, // 7.58h
        AirshipTimers = 0x0285, // 7.58h
        PlaceFieldMarkerPreset = 0x033B, // 7.58h
        PlaceFieldMarker = 0x0156, // 7.58h
        AirshipStatusList = 0x028B, // 7.58h
        AirshipStatus = 0x030F, // 7.58h
        AirshipExplorationResult = 0x0339, // 7.58h
        SubmarineStatusList = 0x0150, // 7.58h
        SubmarineProgressionStatus = 0x016D, // 7.58h
        SubmarineExplorationResult = 0x02C3, // 7.58h
        SubmarineTimers = 0x0267, // 7.58h
        PrepareZoning = 0x02BF, // 7.58h
        ActorGauge = 0x039A, // 7.58h
        FashionReport = 0x0201, // 7.58h
        CEDirector = 0x0304, // 7.58h
        IslandWorkshopDemandResearch = 0x0252, // 7.58h
        IslandWorkshopSupplyDemand = 0x0298, // 7.58h
        IslandWorkshopGranaryResult = 0x0273, // 7.58h
        IslandWorkshopFavors = 0x013E, // 7.58h
        FishCaught = 0x0235, // 7.58h
    };

    /**
    * Client IPC Zone Type Codes.
    */
    enum ClientZoneIpcType : ushort
    {
        ActionRequest = 0x01F4, // 7.58h
        ActionRequestGroundTargeted = 0x025F, // 7.58h
        ChatHandler = 0x021B, // 7.58h
        ClientCountdownInitiate = 0x03C6, // 7.58h
        ClientTrigger = 0x0125, // 7.58h
        InventoryModifyHandler = 0x0266, // 7.58h
        LogoutHandler = 0x022A, // 7.58h
        MarketBoardPurchaseHandler = 0x0151, // 7.58h
        MarketBoardRequestItemListingInfo = 0x00ED, // 7.58h
        SetSearchInfoHandler = 0x0318, // 7.58h
        UpdatePositionHandler = 0x0141, // 7.58h
        UpdatePositionInstance = 0x01D2, // 7.58h
    };

    ////////////////////////////////////////////////////////////////////////////////
    /// Chat Connection IPC Codes
    /**
    * Server IPC Chat Type Codes.
    */
    enum ServerChatIpcType : ushort
    {
        //Tell = 0x0064, // updated for sb
        //TellErrNotFound = 0x0066,

        //FreeCompanyEvent = 0x012C, // added 5.0
    };

    /**
    * Client IPC Chat Type Codes.
    */
    enum ClientChatIpcType : ushort
    {
        //TellReq = 0x0064,
    };
}