using BepInEx.Configuration;

namespace NightmareRebalance;

internal sealed class Settings
{
    internal readonly ConfigEntry<double> EnemyHpMultiplier, EnemyDamageMultiplier, ExperienceMultiplier, PotchMultiplier;
    internal readonly ConfigEntry<double> EnemyTargetHealthThreshold;
    internal readonly ConfigEntry<bool> EnableRuneRegeneration, RequireSurvivingCharacter, EnableDebugLogging;
    internal readonly ConfigEntry<int> RuneChargesPerVictory, RuneRecoveryMaxLevel;
    internal readonly ConfigEntry<RecoveryPriority> RuneRecoveryPriority;
    internal readonly ConfigEntry<bool> EnableBossDiagnostics, EnableScriptedBossOverrides;
    internal readonly ConfigEntry<bool> EnableBossProfiles, EnableRuneBalancing, EnableCharacterBalancing, EnableEnemyProfiles, EnableWarUnitProfiles, EnableDeveloperTools, EnableWarArena, EnableEnemyTargeting;
    internal readonly ConfigEntry<string> BossProfilePath;
    internal readonly ConfigEntry<bool> EnableBossProfileDiagnostics, FallbackToGlobalNightmare;
    internal readonly ConfigEntry<bool> EnableTrainingWar, EnableTrainingChallenge, EnableTrainingDefeatReturn, EnableTrainingWar2, EnableTrainingWar3;
    internal readonly ConfigEntry<bool> EnableTrainingVeteran, EnableTrainingRewards, EnableTrainingNormalBuild, EnableTrainingExtendedWars;
    internal readonly ConfigEntry<bool> EnableArmyProgression, EnableDrillDirectives, EnableCrossTheaterSynergy, EnableExpandedCastleNpcs;
    internal readonly ConfigEntry<bool> EnableHuntModifiers, EnableBattleTacticalHud, EnableGuildMenuAudio;
    internal readonly ConfigEntry<bool> EnableCombatCombos, EnableWeaponMilestonePerks, EnableBossTelegraphs;
    internal readonly ConfigEntry<bool> EnableApexEncounters, EnableDesperationSurge, EnableMomentumOverdrive, EnableFieldBounties, AllowAllDifficulties, EnableTrueNightmareRework, EnableAntiOverlevelScaling, EnableExperimentalCastleRoomNpcs, EnableExperimentalSindarDungeonWarp;
    internal readonly ConfigEntry<int> GuildAudioMoveId, GuildAudioConfirmId, GuildAudioCancelId;
    internal readonly ConfigEntry<bool> EnableNativeWarRemix,RunNativeWarSelfTest,ExportNativeWarResearch,EnableNativeWarAI,EnableWarSpecializations,EnableWarTactics,EnableWarManeuvers;

    internal readonly ConfigEntry<bool> EnableStarBonds, EnablePartyIdentity;
    internal readonly ConfigEntry<bool> EnableCombatReforgedAi, RunCombatSelfTest, EnableHuntDebugTools;
    internal readonly ConfigEntry<bool> EnableHallOfEchoes, EnableHallHarpy, EnableHallPestRat, EnableHallGoldenWolf, EnableHallSierra, EnableHallHarpySecond, EnableHallStoneGolem, EnableHallAbomination, EnableHallWorm;
    internal readonly Dictionary<string,ConfigEntry<bool>> AdditionalHallTrials = new();
    internal readonly ConfigEntry<HallUnlockPolicy> HallUnlockPolicy;
    internal readonly ConfigEntry<bool> UnlockAllBosses;
    internal readonly ConfigEntry<string> LucaPartyDraft;
    internal readonly ConfigFile PreferenceFile;
    internal readonly ConfigEntry<bool> EnableDunanExpeditions;
    internal readonly ConfigEntry<bool> EnableReforgedTreasures, EnableRegionalTreasureTables, EnableApexTreasureBonuses, EnableBestiaryTreasureDiscovery, EnableRareTreasureNotifications;
    internal readonly ConfigEntry<double> TreasureDropRateMultiplier, RareTreasureWeightMultiplier, ExceptionalTreasureWeightMultiplier;
    internal readonly ConfigEntry<bool> EnableNightmareEchoes, EnableNightmareStoneRewards;

    internal Settings(ConfigFile config)
    {
        PreferenceFile=config;
        EnableDunanExpeditions=config.Bind("Castle Guild",nameof(EnableDunanExpeditions),false,"Optional regional expeditions and earned supply-line requisitions. Uses verified walking victories and actual treasure discoveries, with existing campaign-associated persistence.");
        EnableReforgedTreasures=config.Bind("Reforged Treasures",nameof(EnableReforgedTreasures),false,"Optional ordinary walking-victory treasure; preserves native and specialized loot priority.");
        EnableRegionalTreasureTables=config.Bind("Reforged Treasures",nameof(EnableRegionalTreasureTables),true,"Use source-audited regional monster tables. OFF retains native rewards without a generic replacement.");
        EnableApexTreasureBonuses=config.Bind("Reforged Treasures",nameof(EnableApexTreasureBonuses),true,"Apex Rare/Exceptional weight x1.5; Golden/Nemesis x2. One opportunity per eligible victory, not per enemy.");
        EnableBestiaryTreasureDiscovery=config.Bind("Reforged Treasures",nameof(EnableBestiaryTreasureDiscovery),true,"Reveal treasures only after native inventory acceptance; persist through the existing native-payload-associated ledger.");
        EnableRareTreasureNotifications=config.Bind("Reforged Treasures",nameof(EnableRareTreasureNotifications),true,"Announce Rare/Exceptional treasure only after actual inventory increase.");
        TreasureDropRateMultiplier=config.Bind("Reforged Treasures",nameof(TreasureDropRateMultiplier),1d,new ConfigDescription("Multiply all extra treasure weights (0..5). Native loot takes priority; total extra chance capped at 90%.",new AcceptableValueRange<double>(0,5)));
        RareTreasureWeightMultiplier=config.Bind("Reforged Treasures",nameof(RareTreasureWeightMultiplier),1d,new ConfigDescription("Multiply Rare weight (0..5), sharing one weighted distribution.",new AcceptableValueRange<double>(0,5)));
        ExceptionalTreasureWeightMultiplier=config.Bind("Reforged Treasures",nameof(ExceptionalTreasureWeightMultiplier),1d,new ConfigDescription("Multiply Exceptional weight (0..5), sharing one weighted distribution.",new AcceptableValueRange<double>(0,5)));
        LucaPartyDraft=config.Bind("Hall of Echoes",nameof(LucaPartyDraft),"","Optional prepared team IDs. Always revalidated against the current native roster; not campaign progression.");
        UnlockAllBosses=config.Bind("Hall of Echoes",nameof(UnlockAllBosses),false,"Player-facing Spoiler Mode. Bypasses story locks only; preserves disabled trials and all safety guards.");
        foreach(var trial in HallTrialCatalogue.Entries.Skip(8))
            AdditionalHallTrials.Add(trial.Id, config.Bind("Hall of Echoes", "EnableHall_"+trial.Id.Replace('-','_'), false,
                "Optional "+trial.Name+" rematch. Exact original source and read-only story unlock required. Restart required."));
        EnableTrainingNormalBuild=config.Bind("Native War",nameof(EnableTrainingNormalBuild),false,
            "Experimental production training contract: private flag fork, owned native return and save fence lifted at the verified return. Requires EnableTrainingWar. Without EnableTrainingDefeatReturn a training defeat is an ordinary Game Over.");
        EnableTrainingExtendedWars=config.Bind("Native War",nameof(EnableTrainingExtendedWars),false,
            "Adds all remaining audited native war scenarios (Wars 6, 10, 13, and 15) to Castle Army Training behind the same private flag-fork and save-fence contract.");
        EnableArmyProgression=config.Bind("Army Progression",nameof(EnableArmyProgression),false,
            "Experimental persistent commander XP, military ranks (Recruit to Marshal) and Doctrine specializations stored in a content-addressed save-bound sidecar ledger. Native save files are never modified.");
        EnableDrillDirectives=config.Bind("Army Progression",nameof(EnableDrillDirectives),false,
            "Optional tactical modifiers (Iron Wall, No Field Medicine, Forced March) for Castle Army Training drills with bonus Commander XP and Potch.");
        EnableCrossTheaterSynergy=config.Bind("Army Progression",nameof(EnableCrossTheaterSynergy),false,
            "Links RPG and War progression: Hall of Echoes Nightmare clears award War XP to party commanders, and Veteran drills grant +1 morale rune charge on your next RPG victory.");
        EnableExpandedCastleNpcs=config.Bind("Castle Guild",nameof(EnableExpandedCastleNpcs),false,
            "Stations a dedicated Drill Sergeant (opens Army Training) and Echo Archivist (opens Hall of Echoes) beside the Castle Guild attendant in the audited corridor when tiles are clear.");
        EnableHuntModifiers=config.Bind("Castle Guild",nameof(EnableHuntModifiers),false,
            "Allows toggling optional Hunt Risk Modifiers (Frenzied Quarry / Ironclad Quarry) for +35% bonus Potch in the Tactician's Codex.");
        EnableBattleTacticalHud=config.Bind("Combat Reforged",nameof(EnableBattleTacticalHud),false,
            "Displays a minimal corner HUD pill during RPG battles showing active Star Bonds and armed Cross-Theater Morale status.");
        EnableCombatCombos=config.Bind("Combat Reforged",nameof(EnableCombatCombos),false,
            "Enables tactical RPG combos: Shatter Strike (vs Sleep/Balloon), Venom Rend (vs Poison), and Arcane Chain (2nd+ spell in a turn).");
        EnableWeaponMilestonePerks=config.Bind("Combat Reforged",nameof(EnableWeaponMilestonePerks),false,
            "Grants passive combat milestones at Weapon Lv 8 (Keen Edge), Lv 12 (Battle Tempo), and Lv 16 (Masterwork).");
        EnableBossTelegraphs=config.Bind("Combat Reforged",nameof(EnableBossTelegraphs),false,
            "Flashes classic Suikoden II phase banners when bosses cross 50% and 25% HP thresholds.");
        EnableApexEncounters=config.Bind("Combat Reforged",nameof(EnableApexEncounters),false,
            "Gives ordinary dungeon encounters a 10% chance to spawn as an Apex Pack (+30% HP, +15% DMG) with an Elite Affix, paying 2x+ Potch and +1 Dunan Commendation.");
        EnableDesperationSurge=config.Bind("Combat Reforged",nameof(EnableDesperationSurge),false,
            "Surviving an enemy hit at 25% HP or lower arms a one-turn Desperation Surge (+25% damage), and surviving a heavy hit (>=20% max HP) arms a +20% Riposte counter.");
        EnableMomentumOverdrive=config.Bind("Combat Reforged",nameof(EnableMomentumOverdrive),false,
            "Builds a 0-100% Party Momentum gauge from combos, surges, and boss hits; reaching 100% triggers Dunan Overdrive (+20% DMG, -15% damage taken).");
        EnableFieldBounties=config.Bind("Castle Guild",nameof(EnableFieldBounties),false,
            "Enables rotating Field Bounties and automatic Hunter's Bestiary milestones awarding Dunan Commendations.");
        AllowAllDifficulties=config.Bind("Difficulty",nameof(AllowAllDifficulties),false,
            "Enables all Reforged features (Hunts, Star Bonds, Boss Tactics, Legendary Bosses, Teamwork, Castle Guild & Army Training) on Easy, Normal, and Hard difficulties instead of Normal-only.");
        EnableTrueNightmareRework=config.Bind("Combat Reforged",nameof(EnableTrueNightmareRework),false,
            "True Nightmare Combat Rework: Enemy Guard Shields & Stagger, Boss/Elite Charged Devastation & Interrupts, 50% Dungeon Pack Traits (Thorned/Vampiric/Shielded/Berserk), Live Zone Hazards, Defend-Heal, and Battle Fatigue.");
        EnableAntiOverlevelScaling=config.Bind("Combat Reforged",nameof(EnableAntiOverlevelScaling),false,
            "Optional dynamic anti-overleveling scaling: scales underleveled enemies up when average party level exceeds enemy level by 5+. Independent from EnableTrueNightmareRework.");
        EnableExperimentalCastleRoomNpcs=config.Bind("Castle Guild",nameof(EnableExperimentalCastleRoomNpcs),false,
            "Reserved experimental room-NPC opt-in. Scene admission is currently unavailable pending connected-access and rendered sprite validation. Main Guild specialist services remain accessible.");
        EnableExperimentalSindarDungeonWarp=config.Bind("Castle Guild",nameof(EnableExperimentalSindarDungeonWarp),false,
            "Reserved experimental Sindar warp opt-in. Native entry is currently unavailable pending map, sprite, event and return validation. Use the logical Sindar Spire service at the main Guild.");
        EnableGuildMenuAudio=config.Bind("Castle Guild",nameof(EnableGuildMenuAudio),false,
            "Enables native OldSrcBase.SD_call audio chimes for Castle Guild menu navigation when valid sound IDs are configured.");
        GuildAudioMoveId=config.Bind("Castle Guild",nameof(GuildAudioMoveId),-1,"Native SD_call sound ID for Guild cursor move (-1 disables).");
        GuildAudioConfirmId=config.Bind("Castle Guild",nameof(GuildAudioConfirmId),-1,"Native SD_call sound ID for Guild confirm (-1 disables).");
        GuildAudioCancelId=config.Bind("Castle Guild",nameof(GuildAudioCancelId),-1,"Native SD_call sound ID for Guild cancel (-1 disables).");
        EnableNightmareEchoes = config.Bind("Hall of Echoes", nameof(EnableNightmareEchoes), false, "Optional data-driven advanced tiers for compatible Hall entries. Never alters story bosses or Original Echoes.");
        EnableNightmareStoneRewards = config.Bind("Hall of Echoes", nameof(EnableNightmareStoneRewards), true, "25% chance to offer the tier's audited growth stone after an earned Nightmare victory if no native loot rolled. Native inventory acceptance required.");
        HallUnlockPolicy = config.Bind("Hall of Echoes", nameof(HallUnlockPolicy), NightmareRebalance.HallUnlockPolicy.StoryProgression,
            "StoryProgression reads proven original completion flags. UnrestrictedTesting requires EnableDeveloperTools and only bypasses Hall availability; never writes progression.");
        EnableHallPestRat = config.Bind("Hall of Echoes", nameof(EnableHallPestRat), true,
            "Permit Pest Rat when the Hall and progression gate are enabled. Existing global Hall opt-ins are preserved.");
        EnableHallGoldenWolf = config.Bind("Hall of Echoes", nameof(EnableHallGoldenWolf), false,
            "Experimental Golden Wolf rematch. Requires the Hall and a proven story gate or explicit developer testing override.");
        EnableHallSierra = config.Bind("Hall of Echoes", nameof(EnableHallSierra), false,
            "Experimental Sierra rematch. Requires the Hall and a proven story gate or explicit developer testing override.");
        EnableHallHarpySecond = config.Bind("Hall of Echoes", nameof(EnableHallHarpySecond), false,
            "Experimental second Harpy rematch. Requires the Hall and a proven story gate or explicit developer testing override.");
        EnableHallStoneGolem = config.Bind("Hall of Echoes", nameof(EnableHallStoneGolem), false,
            "Experimental native Stone Golem rematch. Requires the Hall and original story completion or explicit developer testing availability.");
        EnableHallAbomination = config.Bind("Hall of Echoes", nameof(EnableHallAbomination), false,
            "Experimental native Abomination rematch. Requires the Hall and original story completion or explicit developer testing availability.");
        EnableHallWorm = config.Bind("Hall of Echoes", nameof(EnableHallWorm), false,
            "Experimental first Worm rematch. No proven normal story witness; explicit developer testing availability required.");
        EnableHallHarpy = config.Bind("Hall of Echoes", nameof(EnableHallHarpy), false,
            "Enable the experimental Harpy rematch. Requires EnableHallOfEchoes and a restart.");
        EnableHallOfEchoes = config.Bind("Hall of Echoes", nameof(EnableHallOfEchoes), false,
            "Enable the experimental Hall rematches in the Castle Guild. Requires a restart.");
        EnableHuntDebugTools = config.Bind("Developer", nameof(EnableHuntDebugTools), false, "Explicit hunt-test damage protection hotkey F7. Disabled by default; restart required. Never changes levels or saves.");
        EnableStarBonds = config.Bind("Party Revolution", nameof(EnableStarBonds), true, "Conditional Star Bonds in eligible Normal battles.");
        EnablePartyIdentity = config.Bind("Party Revolution", nameof(EnablePartyIdentity), true, "Revised native growth and existing rune slot thresholds. Restart required.");
        EnableCombatReforgedAi = config.Bind("Combat Reforged", nameof(EnableCombatReforgedAi), true, "Audited native enemy action/target choices; config in combat-reforged.json. Restart required.");
        RunCombatSelfTest = config.Bind("Combat Reforged", nameof(RunCombatSelfTest), false, "Startup-only disposable native combat probes; no scene, story or save. Leave false for normal play.");
        EnableWarTactics = config.Bind("Native War", nameof(EnableWarTactics), true, "Native terrain/reachability-aware tactical scoring and audited alternate objectives. Independent war-tactics.json settings; no campaign flag or command injection.");
        EnableWarManeuvers = config.Bind("Native War", nameof(EnableWarManeuvers), true, "Additional legal-candidate scoring for original wars and Veteran drills.");
        ConfigEntry<double> Mult(string key, double value) => config.Bind("Difficulty", key, value,
            new ConfigDescription("Suikoden II standard combat only. Restart after editing. Rounded away from zero at midpoint; capped to field capacity.", new AcceptableValueRange<double>(0, 20)));
        EnemyHpMultiplier = Mult(nameof(EnemyHpMultiplier), 1.60);
        EnemyTargetHealthThreshold = config.Bind("Enemy AI", nameof(EnemyTargetHealthThreshold), 0.50, new ConfigDescription("Prefer legal targets at or below this HP fraction.",new AcceptableValueRange<double>(0.05,1.0)));
        EnemyDamageMultiplier = Mult(nameof(EnemyDamageMultiplier), 1.45);
        ExperienceMultiplier = Mult(nameof(ExperienceMultiplier), 1.00);
        PotchMultiplier = Mult(nameof(PotchMultiplier), 0.85);
        EnableRuneRegeneration = config.Bind("Rune Regeneration", nameof(EnableRuneRegeneration), true, "Recover a total budget of charges per eligible combat participant after completed victory.");
        RuneChargesPerVictory = config.Bind("Rune Regeneration", nameof(RuneChargesPerVictory), 1,
            new ConfigDescription("Total charges per character, distributed across levels in priority order.", new AcceptableValueRange<int>(0, 60)));
        RuneRecoveryPriority = config.Bind("Rune Regeneration", nameof(RuneRecoveryPriority), RecoveryPriority.LowestDepletedLevel, "LowestDepletedLevel or HighestDepletedLevel.");
        RuneRecoveryMaxLevel = config.Bind("Rune Regeneration", nameof(RuneRecoveryMaxLevel), 4,
            new ConfigDescription("Highest spell level eligible for victory recovery. Full Content recommends 2; 4 retains legacy behavior. Does not change native maximum charges or other recovery methods.", new AcceptableValueRange<int>(1, 4)));
        RequireSurvivingCharacter = config.Bind("Rune Regeneration", nameof(RequireSurvivingCharacter), true, "Exclude HP <= 0 and characters considered dead/incapacitated by vanilla PM_DATA.IsDead at victory. False includes them but never revives or heals them.");
        EnableDebugLogging = config.Bind("Diagnostics", nameof(EnableDebugLogging), false, "Log battle decisions and actual charge changes; no per-frame logs.");
        EnableBossDiagnostics = config.Bind("Diagnostics", nameof(EnableBossDiagnostics), false, "Stage A: bounded JSONL encounter reports under BepInEx/NightmareRebalance/diagnostics. Restart required.");
        EnableScriptedBossOverrides = config.Bind("Features", nameof(EnableScriptedBossOverrides), false, "Stage A: permit HP/damage only for compiled verified identities selected in config/NightmareRebalance/scripted-battle-allowlist.json. Restart required.");
        EnableBossProfiles = config.Bind("Features", nameof(EnableBossProfiles), false, "Stage B: final vanilla-relative boss HP/damage profiles; never bypasses Stage A scope. Restart required.");
        BossProfilePath = config.Bind("Boss Profiles", nameof(BossProfilePath), "NightmareRebalance/boss-profiles.json", "JSON path relative to BepInEx/config, or an absolute path. Read once at startup.");
        EnableBossProfileDiagnostics = config.Bind("Boss Profiles", nameof(EnableBossProfileDiagnostics), false, "Write profile selection, fallbacks and actual before/after factors into the bounded Stage A JSONL journal. Restart required.");
        FallbackToGlobalNightmare = config.Bind("Boss Profiles", nameof(FallbackToGlobalNightmare), true, "For exact verified bosses lacking an active value: true uses global factors; false uses vanilla 1.0. Profiles disabled always preserves Stage A. Ordinary/unknown enemies always retain global rules.");
        EnableWarArena = config.Bind("Arena", nameof(EnableWarArena), false, "Retired legacy setting. Custom arena is excluded from this plugin regardless of this value.");
        EnableWarSpecializations = config.Bind("Native War", nameof(EnableWarSpecializations), true, "Additive audited enemy commander/branch profiles for wars 2,3,6,13 only; preserves the existing 21 profiles. Requires EnableWarUnitProfiles; restart required.");
        EnableNativeWarAI = config.Bind("Native War", nameof(EnableNativeWarAI), true, "Audited wars 2,3,6,13: native legal movement/attack/ability evaluation with commander strategies; independent of outcome remix.");
        ExportNativeWarResearch = config.Bind("Developer", nameof(ExportNativeWarResearch), false, "Developer-only read-only static war script export. No campaign entry or edits.");
        EnableTrainingWar = config.Bind("Native War", nameof(EnableTrainingWar), false, "Optional native War 1 training. Requires the normal-build ownership contract or protected harness.");
        EnableTrainingWar2 = config.Bind("Native War", nameof(EnableTrainingWar2), false, "Optional native War 2 fort defense; training ownership and original completion required.");
        EnableTrainingWar3 = config.Bind("Native War", nameof(EnableTrainingWar3), false, "Optional original War 3; training ownership and original completion required.");
        EnableTrainingChallenge = config.Bind("Native War", nameof(EnableTrainingChallenge), false, "Optional native War 1 Commander Rout drill; training ownership and original completion required.");
        EnableTrainingVeteran = config.Bind("Native War", nameof(EnableTrainingVeteran), true, "Offer Veteran tactics for audited training drills.");
        EnableTrainingRewards = config.Bind("Native War", nameof(EnableTrainingRewards), true, "Award native Potch once for routing the enemy commander in a completed training drill.");
        EnableTrainingDefeatReturn = config.Bind("Native War", nameof(EnableTrainingDefeatReturn), false, "Training-only return after a verified native defeat. Normal story-war defeat is unchanged.");
        EnableNativeWarRemix = config.Bind("Native War", nameof(EnableNativeWarRemix), true, "Audited scenario remixes for native wars 1,2,3,6,13. Original ending/campaign scripts retained; per-war configuration and experimental acceptance limits in docs.");
        RunNativeWarSelfTest = config.Bind("Native War", nameof(RunNativeWarSelfTest), false, "Developer startup-only native outcome probe on disposable armies. Restores all replaced globals. Does not launch a map or load a save. Leave false for normal play.");
        EnableEnemyTargeting = config.Bind("Features", nameof(EnableEnemyTargeting), true, "Raider ordinary enemies prefer wounded legal candidates in the native normal single-target fallback selector. No boss/action-table edits.");
        EnableEnemyProfiles = config.Bind("Features", nameof(EnableEnemyProfiles), true, "Exact-ID final vanilla-relative HP/damage profiles for eligible ordinary enemies. Restart required.");
        EnableWarUnitProfiles = config.Bind("Features", nameof(EnableWarUnitProfiles), true, "Disposable in-battle commander stat/ability profiles. Original story scripts remain. Restart required.");
        EnableDeveloperTools = config.Bind("Developer", nameof(EnableDeveloperTools), true, "F8 toggles a read-only diagnostic overlay; F9 exports a snapshot. Does not launch an arena or alter saves.");
        EnableRuneBalancing = config.Bind("Features", nameof(EnableRuneBalancing), true, "Apply ReforgedNightmare/magic.json: base spell effects and scoped Wind of Sleep susceptibility. Restart required.");
        EnableCharacterBalancing = config.Bind("Features", nameof(EnableCharacterBalancing), true, "Apply ReforgedNightmare/characters.json: growth, affinities and existing rune slot thresholds. New game recommended. Restart required.");
    }
}
