namespace MCP.DataModels.BaseModels
{
    // Item
    public enum RareType { Common = 0, Rare = 1, Epic = 2, Legendary = 3 };
    public enum ItemClass { BaseItem = -1, Card = 0, Currency = 1, Box = 2, Shop = 3}
    public enum RandomType { Option, CheckBox };
    public enum ItemType { None, Box, Bundle }
    // Popup
    public enum PopupId { PopupWin, PopupLose, PopupSetting, PopupEquipment, PopupPlayerInfo, PopupGacha, PopupNotEnoughMoney, PopupError, PopupWatchAds, PopupMatchResult }

    //WARNING !!! Add new stat need to change total number in Card class 
    // GENESIS: 22 Stats (0-21)
    public enum StatType
    {
        // === RESOURCE STATS ===
        MaxPopulation = 0,           // Planet Stat, Building Stat
        PopulationGrowthRate = 1,    // Building Stat, Planet Stat
        MaxEnergy = 2,               // Planet Stat, Building Stat
        EnergyGenerationRate = 3,    // Building Stat
        MaxGold = 4,                 // Planet Stat
        GoldGenerationRate = 5,      // Building Stat (Mine chỉ tạo Gold)
        
        // === TECHNOLOGY STATS ===
        TelescopeRange = 6,          // Building Stat (Observatory), Planet Stat
        TravelRange = 7,             // Technology Stat, Planet Stat
        TravelSpeed = 8,             // Technology Stat, Fleet Stat
        WarpUnlocked = 9,            // Technology Stat (boolean via value)
        ManagementCapacity = 10,     // Technology Stat, Planet Stat
        
        // === INVENTION & RESEARCH STATS ===
        InventionChance = 11,        // Building Stat (Lab), Planet Stat
        GeniusSpawnChance = 12,      // Building Stat (Academy), Planet Stat
        InventionPreservation = 13,  // Building Stat (Archive), Planet Stat
        
        // === COMBAT STATS (Lite) ===
        FleetPower = 14,             // Fleet Stat, Building Stat (Shipyard)
        DefenseRating = 15,          // Building Stat (Defense Grid), Planet Stat
        AttackEfficiency = 16,       // Building Stat (Command Center), Planet Stat
        PopulationProtection = 17,   // Building Stat (Defense Grid), Planet Stat
        
        // === BUILDING STATS ===
        BuildingSlotCapacity = 18,   // Planet Stat
        BuildingUpkeepReduction = 19, // Technology Stat, Planet Stat
        
        // === ENVIRONMENTAL ===
        EventResistance = 20,        // Technology Stat, Planet Stat
        Instability = 21,            // Planet Stat (negative stat)
    }

    public enum CurrencyType
    {
        // === CORE RESOURCES ===
        Population = 0,     // Dân số - CÓ THỂ dùng làm cost (như currency)
        Energy = 1,         // Năng lượng
        Gold = 2,           // Vàng (xây dựng, nâng cấp, chiến tranh, thu từ mỏ/quái)
        
        // === PROGRESSION ===
        SeasonScore = 3,    // Điểm mùa (ranking)
        DailyScore = 4,     // Điểm hàng ngày (optional)
        
        // === LEGACY (Giữ cho tương lai) ===
        Diamond = 5,        // Premium currency (future IAP)
        SkipAd = 6,         // Skip ad currency (future)
        Trophy = 7          // Achievement currency
    }

    public enum EquipmentState
    {
        Deactive = 0,       // Equipment không active (Building không đủ energy, Fleet không dùng, Blueprint chưa dùng)
        Active = 1,         // Equipment đang active (Building trên planet có đủ energy, Fleet trong inventory sẵn sàng, Technology active)
        Busy = 2,           // Equipment đang busy (Fleet đang đi đánh/trade, Building đang upgrade)
        Trading = 3,        // Đang trade (future)
        Lock = 4           // Locked (không thể dùng)
    }


    public enum CharacterType
    {
        Hero,
        Castle,
        Mob,
        Npc
    }

    public enum CharacterState
    {
        DeActive,
        Idle,
        Run,
        Attack,
        Recruit,
        Dead
    }

    public enum EquipmentType
    {
        // === BUILDINGS ===
        Building = 0,        // Tất cả buildings (Habitat, Reactor, Mine, Lab, Academy, Archive, Observatory, Shipyard, DefenseGrid, CommandCenter)
                            // Phân biệt qua Card.cardId hoặc Card.name
        
        // === TECHNOLOGIES ===
        Technology = 1,      // Passive technologies (Travel upgrades, Warp, Management capacity, etc.)
        
        // === INVENTIONS ===
        Invention = 2,      // Inventions (Building blueprints, Weapon modules, Mobility tech, etc.)
        
        // === FLEETS ===
        Fleet = 3,          // Fleet instances (ships, fleets for combat/travel)
        
        // === PLANETS ===
        Planet = 4,         // Planet cards/instances
        
        // === MINERALS (Equipment) ===
        Mineral = 5,        // Mineral equipment - dùng để upgrade buildings/fleets
        
        // === GENIUS ===
        Genius = 6,         // Genius Scientists - assigned to planets to generate inventions
        
        // === LEGACY/TECHNICAL ===
        Item = 7,           // Generic item (future use)
        EventItem = 8,      // Special event items
        All = 99            // For filtering
    }

    public enum MapType
    {
        Green_None, Green_Cave, Green_Tree, Green_Rock, Sea, Green_Castle,Green_Border
    };

    // GENESIS: TaskType will be removed in Phase 2 (CharacterBehavior refactor)
    // Keeping temporarily for backward compatibility during Step 1.2
    public enum TaskType { None, Equiping, UnEquiping, Upgrading };
    public enum StatDataType { Normal, Multipler }
    public enum DialogType { Tip, Dialog, Tutorial, Notification, Loading, Help, Mission, All }
    public enum AccountBannedStatus { PendingBanAction = 1, Banned = 2, PendingUnbanAction = 3, Unbanned = 4 }
    public enum NotifyType {None}
    public enum AuthenticateType {DeviceId,Apple,Gmail,Facebook,Custom}
    public enum AchivementType {KillMob,KillHero,KillCastle,KillMine,Craft,UpgradeBuilding,UpgradeEquipment}

    // GENESIS: Entity Type for generic sync operations
    public enum EntityType
    {
        Player,
        Planet
    }

    // GENESIS: Operation Type for operation results
    public enum OperationType
    {
        ClaimPlanet,
        CollectResources,
        TransferResources,
        BuildBuilding,
        UpgradeBuilding,
        DestroyBuilding,
        ResearchTechnology,
        LaunchFleet,
        GetPlayerData,
        GetPlanetData,
        GetInventory,
        GetEquipment,
        GetCurrencies
    }
    
    // GENESIS: Planet & Genius enums
    public enum PlanetState
    {
        Active = 0,        // Planet đang active
        UnderAttack = 1,   // Đang bị tấn công
        Destroyed = 2,     // Đã bị phá hủy
        Inactive = 3       // Không active (có thể recover?)
    }

    // GENESIS: Planet Type - determines what actions are allowed
    public enum PlanetType
    {
        Main = 0,          // Planet chính (home planet) - không collect được, có thể build
        Colony = 1,        // Planet thuộc địa - có thể collect, không build được
        Monster = 2,       // Planet quái vật - có thể tấn công/cướp, không capture hay collect
        NPC = 3,           // Planet của NPC - tương tự Monster (có thể tấn công/cướp, không capture hay collect)
        Neutral = 4        // Planet trung lập - có thể claim, collect, build
    }

    public enum GeniusTrait
    {
        Neutral = 0,       // Neutral trait
        Science = 1,       // Tăng invention chance
        Military = 2,      // Tăng fleet power
        Economic = 3,      // Tăng resource generation
        Environmental = 4  // Giảm event damage
    }
}

public enum Direction { R, L }
