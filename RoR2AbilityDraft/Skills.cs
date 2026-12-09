using System;
using System.Collections.Generic;
using System.Text;
using static AbilityDraft.AbilityDraft;
using AbilityDraft.Utils;
using Paths = AbilityDraft.Utils.Paths;

namespace AbilityDraft.Utils
{
    public class Skills
    {
        public static Dictionary<Skill, (string assetPath, string[] soundBanks)> map = new();

        public static void SwapSkill(GenericSkill slot, Skill skill)
        {
            map.TryGetValue(skill, out var data);
            try
            {
                SkillDef def = AddressableUtils.Load<SkillDef>(data.assetPath);
                slot.SetSkillOverride(slot, def, GenericSkill.SkillOverridePriority.Upgrade);
                foreach (string soundBank in data.soundBanks)
                {
                    AkSoundEngine.LoadBank(soundBank, out uint soundId);
                }
                
            }
            catch (Exception ex)
            {
                //try
                //{
                //    RailgunSkillDef def = Addressables.LoadAssetAsync<RailgunSkillDef>(guh).WaitForCompletion();
                //    slot.SetSkillOverride(obj, def, GenericSkill.SkillOverridePriority.Replacement); ;
                //}
                //catch
                //{
                //    try
                //    {
                //        SteppedSkillDef def = Addressables.LoadAssetAsync<SteppedSkillDef>(guh).WaitForCompletion();
                //        slot.SetSkillOverride(obj, def, GenericSkill.SkillOverridePriority.Replacement); ;
                //    }
                //    catch
                //    {
                //        try
                //        {
                //            GroundedSkillDef def = Addressables.LoadAssetAsync<GroundedSkillDef>(guh).WaitForCompletion();
                //            slot.SetSkillOverride(obj, def, GenericSkill.SkillOverridePriority.Replacement); ;
                //        }
                //        catch
                //        {
                //            Log.Error("Failed to swap skill");
                //        }
                //    }
                //}
                Log.Error($"Failed to swap skill: {ex.Message}");
            }
        }
        public static void PopulateSkillMap()
        {
            // commando
            map.Add(Skill.SuppressiveFire, (Paths.SkillDef.CommandoBodyBarrage, ["char_commando"]));
            map.Add(Skill.PhaseRound, (Paths.SkillDef.CommandoBodyFireFMJ, ["char_commando"]));
            map.Add(Skill.PhaseBlast, (Paths.SkillDef.CommandoBodyFireShotgunBlast, ["char_commando"]));
            map.Add(Skill.TacticalDive, (Paths.SkillDef.CommandoBodyRoll, ["char_commando"]));
            map.Add(Skill.TacticalSlide, (Paths.SkillDef.CommandoSlide, ["char_commando"]));
            map.Add(Skill.FragGrenades, (Paths.SkillDef.ThrowGrenade, ["char_commando"]));
            map.Add(Skill.DoubleTap, (Paths.SteppedSkillDef.CommandoBodyFirePistol, ["char_commando"]));
            map.Add(Skill.Sabotage, (Paths.SkillDef.CommandoSabotageSpread, ["char_commando", "dlc4_commando"]));

            // huntress
            map.Add(Skill.Flurry, (Paths.HuntressTrackingSkillDef.FireFlurrySeekingArrow, ["char_huntress"]));
            map.Add(Skill.Strafe, (Paths.HuntressTrackingSkillDef.HuntressBodyFireSeekingArrow, ["char_huntress"]));
            map.Add(Skill.LaserGlaive, (Paths.HuntressTrackingSkillDef.HuntressBodyGlaive, ["char_huntress"]));
            map.Add(Skill.LaserCyclone, (Paths.HuntressCycloneSkillDef.ThrowCycloneKick, ["char_huntress", "dlc4_huntress"]));
            map.Add(Skill.Blink, (Paths.SkillDef.HuntressBodyBlink, ["char_huntress"]));
            map.Add(Skill.PhaseBlink, (Paths.SkillDef.HuntressBodyMiniBlink, ["char_huntress"]));
            map.Add(Skill.Ballista, (Paths.SkillDef.AimArrowSnipe, ["char_huntress"]));
            map.Add(Skill.ArrowRain, (Paths.SkillDef.HuntressBodyArrowRain, ["char_huntress"]));

            // bandit
            map.Add(Skill.Blast, (Paths.ReloadSkillDef.Bandit2Blast, ["char_bandit2"]));
            map.Add(Skill.Burst, (Paths.ReloadSkillDef.FireShotgun2, ["char_bandit2"]));
            map.Add(Skill.Dagger, (Paths.SkillDef.SlashBlade, ["char_bandit2"]));
            map.Add(Skill.Shiv, (Paths.SkillDef.Bandit2SerratedShivs, ["char_bandit2"]));
            map.Add(Skill.SmokeBomb, (Paths.SkillDef.ThrowSmokebomb, ["char_bandit2"]));
            map.Add(Skill.LightsOut, (Paths.SkillDef.ResetRevolver, ["char_bandit2"]));
            map.Add(Skill.Desperado, (Paths.SkillDef.SkullRevolver, ["char_bandit2"]));

            // mul-t
            map.Add(Skill.Nailgun, (Paths.ToolbotWeaponSkillDef.ToolbotBodyFireNailgun, ["char_toolbot"]));
            map.Add(Skill.Rebar, (Paths.ToolbotWeaponSkillDef.ToolbotBodyFireSpear, ["char_toolbot"]));
            map.Add(Skill.Scrap, (Paths.ToolbotWeaponSkillDef.ToolbotBodyFireGrenadeLauncher, ["char_toolbot"]));
            map.Add(Skill.PowerSaw, (Paths.ToolbotWeaponSkillDef.ToolbotBodyFireBuzzsaw, ["char_toolbot"]));
            map.Add(Skill.BlastCan, (Paths.SkillDef.ToolbotBodyStunDrone, ["char_toolbot"]));
            map.Add(Skill.TransportMode, (Paths.SkillDef.ToolbotBodyToolbotDash, ["char_toolbot"]));
            map.Add(Skill.Retool, (Paths.SkillDef.ToolbotBodySwap, ["char_toolbot"]));
            map.Add(Skill.PowerMode, (Paths.SkillDef.ToolbotDualWield, ["char_toolbot"]));

            // engi
            map.Add(Skill.BounceGrenades, (Paths.SkillDef.EngiBodyFireGrenade, ["char_engi"]));
            map.Add(Skill.LaserCutter, (Paths.SkillDef.LaserCutter, ["char_engi", "dlc4_engineer"]));
            map.Add(Skill.PressureMines, (Paths.SkillDef.EngiBodyPlaceMine, ["char_engi"]));
            map.Add(Skill.SpiderMines, (Paths.SkillDef.EngiBodyPlaceSpiderMine, ["char_engi"]));
            map.Add(Skill.Shield, (Paths.SkillDef.EngiBodyPlaceBubbleShield, ["char_engi"]));
            map.Add(Skill.Harpoons, (Paths.SkillDef.EngiHarpoons, ["char_engi"]));
            map.Add(Skill.WalkingTurret, (Paths.SkillDef.EngiBodyPlaceWalkerTurret, ["char_engi", "char_engineer_walkingturret"]));
            map.Add(Skill.StationaryTurret, (Paths.SkillDef.EngiBodyPlaceTurret, ["char_engi"]));

            // arti
            map.Add(Skill.FlameBolt, (Paths.SteppedSkillDef.MageBodyFireFirebolt, ["char_mage"]));
            map.Add(Skill.PlasmaBolt, (Paths.SteppedSkillDef.MageBodyFireLightningBolt, ["char_mage"]));
            map.Add(Skill.Spear, (Paths.SkillDef.MageBodyIceBomb, ["char_mage"]));
            map.Add(Skill.Bomb, (Paths.SkillDef.MageBodyNovaBomb, ["char_mage"]));
            map.Add(Skill.Snapfreeze, (Paths.SkillDef.MageBodyWall, ["char_mage"]));
            map.Add(Skill.TectonicBlast, (Paths.SkillDef.MageBodyFireEarthShards, ["char_mage"]));
            map.Add(Skill.Flamethrower, (Paths.SkillDef.MageBodyFlamethrower, ["char_mage"]));
            map.Add(Skill.IonSurge, (Paths.SkillDef.MageBodyFlyUp, ["char_mage"]));

            // merc
            map.Add(Skill.LaserSword, (Paths.SkillDef.MercBodyGroundLight, ["char_merc"]));
            map.Add(Skill.RisingThunder, (Paths.SkillDef.MercBodyUppercut, ["char_merc"]));
            map.Add(Skill.Whirlwind, (Paths.SkillDef.MercBodyWhirlwind, ["char_merc"]));
            map.Add(Skill.Focused, (Paths.SkillDef.MercBodyFocusedAssault, ["char_merc"]));
            map.Add(Skill.Blinding, (Paths.MercDashSkillDef.MercBodyAssaulter, ["char_merc"]));
            map.Add(Skill.Eviscerate, (Paths.SkillDef.MercBodyEvis, ["char_merc"]));
            map.Add(Skill.SlicingWinds, (Paths.SkillDef.MercBodyEvisProjectile, ["char_merc"]));

            // rex
            map.Add(Skill.Inject, (Paths.SkillDef.TreebotBodyFireSyringe, ["char_treebot"]));
            map.Add(Skill.Drill, (Paths.SkillDef.TreebotBodyAimMortarRain, ["char_treebot"]));
            map.Add(Skill.Barrage, (Paths.SkillDef.TreebotBodyAimMortar2, ["char_treebot"]));
            map.Add(Skill.Disperse, (Paths.SkillDef.TreebotBodySonicBoom, ["char_treebot"]));
            map.Add(Skill.Volley, (Paths.SkillDef.TreebotBodyPlantSonicBoom, ["char_treebot"]));
            map.Add(Skill.Proliferation, (Paths.TreebotProliferateSkillDef.TreebotBodyProliferation, ["char_treebot"]));
            map.Add(Skill.Growth, (Paths.SkillDef.TreebotBodyFireFlower2, ["char_treebot"]));
            map.Add(Skill.Harvest, (Paths.SkillDef.TreebotBodyFireFruitSeed, ["char_treebot"]));

            // lodr
            map.Add(Skill.KnuckleBoom, (Paths.SteppedSkillDef.SwingFist, ["char_loader"]));
            map.Add(Skill.GrappleFist, (Paths.SkillDef.FireHook, ["char_loader"]));
            map.Add(Skill.SpikedFist, (Paths.SkillDef.FireYankHook, ["char_loader"]));
            map.Add(Skill.ChargedGauntlet, (Paths.SteppedSkillDef.ChargeFist, ["char_loader"]));
            map.Add(Skill.ThunderGauntlet, (Paths.SteppedSkillDef.ChargeZapFist, ["char_loader"]));
            map.Add(Skill.Pylon, (Paths.SkillDef.ThrowPylon, ["char_loader"]));
            map.Add(Skill.Thunderslam, (Paths.SteppedSkillDef.GroundSlam, ["char_loader"]));

            // captain
            map.Add(Skill.Shotgun, (Paths.SkillDef.CaptainShotgun, ["char_captain"]));
            map.Add(Skill.Taser, (Paths.SkillDef.CaptainTazer, ["char_captain"]));
            map.Add(Skill.Orbital, (Paths.CaptainOrbitalSkillDef.PrepAirstrike, ["char_captain"]));
            map.Add(Skill.Diablo, (Paths.CaptainOrbitalSkillDef.PrepAirstrikeAlt, ["char_captain"]));
            map.Add(Skill.Supply, (Paths.CaptainSupplyDropSkillDef.PrepSupplyDrop, ["char_captain"]));


            // railgunner
            map.Add(Skill.SmartRounds, (Paths.RailgunSkillDef.RailgunnerBodyFirePistol, ["char_railgunner"]));
            map.Add(Skill.Sniper, (Paths.RailgunSkillDef.RailgunnerBodyScopeHeavy, ["char_railgunner"]));
            map.Add(Skill.Marksman, (Paths.RailgunSkillDef.RailgunnerBodyScopeLight, ["char_railgunner"]));
            map.Add(Skill.Concussion, (Paths.SkillDef.RailgunnerBodyFireMineConcussive, ["char_railgunner"]));
            map.Add(Skill.Polar, (Paths.SkillDef.RailgunnerBodyFireMineBlinding, ["char_railgunner"]));
            map.Add(Skill.SuperCharge, (Paths.RailgunSkillDef.RailgunnerBodyChargeSnipeSuper, ["char_railgunner"]));
            map.Add(Skill.CryoCharge, (Paths.RailgunSkillDef.RailgunnerBodyChargeSnipeCryo, ["char_railgunner"]));

            // acrid
            //map.Add(Skill.Wounds, "RoR2/Base/Croco/CrocoSlash.asset");
            map.Add(Skill.Spit, (Paths.SkillDef.CrocoSpit, ["char_croco"]));
            //map.Add(Skill.Bite, "RoR2/Base/Croco/CrocoBite.asset");
            map.Add(Skill.CausticLeap, (Paths.SkillDef.CrocoLeap, ["char_croco"]));
            map.Add(Skill.FrenziedLeap, (Paths.SkillDef.CrocoChainableLeap, ["char_croco"]));
            map.Add(Skill.Epidemic, (Paths.SkillDef.CrocoDisease, ["char_croco"]));
            map.Add(Skill.Breath, (Paths.SkillDef.CrocoBreath, ["char_croco"]));

            //// void fiend
            map.Add(Skill.Drown, (Paths.SkillDef.FireHandBeam, ["char_voidsurvivor"]));
            map.Add(Skill.DrownCorrupt, (Paths.SkillDef.FireCorruptBeam, ["char_voidsurvivor"]));
            map.Add(Skill.Flood, (Paths.SkillDef.ChargeMegaBlaster, ["char_voidsurvivor"]));
            map.Add(Skill.FloodCorrupt, (Paths.SkillDef.FireCorruptDisk, ["char_voidsurvivor"]));
            map.Add(Skill.Tresspass, (Paths.SkillDef.VoidBlinkUp, ["char_voidsurvivor"]));
            map.Add(Skill.TresspassCorrupt, (Paths.SkillDef.VoidBlinkDown, ["char_voidsurvivor"]));
            map.Add(Skill.Suppress, (Paths.VoidSurvivorSkillDef.CrushCorruption, ["char_voidsurvivor"]));
            map.Add(Skill.SuppressCorrupt, (Paths.SkillDef.CrushHealth, ["char_voidsurvivor"]));

            // false son
            map.Add(Skill.Club, (Paths.SteppedSkillDef.FalseSonBodyClub, ["char_falseson"]));
            map.Add(Skill.Spikes, (Paths.SkillDef.FalseSonBodyLunarSpikes, ["char_falseson"]));
            map.Add(Skill.Stakes, (Paths.SkillDef.FalseSonLunarStake, ["char_falseson"]));
            map.Add(Skill.StepOfTheBrothers, (Paths.SkillDef.FalseSonBodyStep, ["char_falseson"]));
            map.Add(Skill.Meridian, (Paths.SkillDef.FalseSonMeridiansWill, ["char_falseson"]));
            map.Add(Skill.ChargeLaser, (Paths.SteppedSkillDef.FalseSonBodyLaser, ["char_falseson"]));
            map.Add(Skill.BurstLaser, (Paths.SteppedSkillDef.FalseSonBodyLaserBurst, ["char_falseson"]));

            // seeker
            map.Add(Skill.SpiritPunch, (Paths.SteppedSkillDef.SeekerBodySpiritPunch, ["char_seeker"]));
            map.Add(Skill.UnseenHand, (Paths.SkillDef.SeekerBodyUnseenHand, ["char_seeker"]));
            map.Add(Skill.SoulSpiral, (Paths.SkillDef.SeekerBodySoulSpiral, ["char_seeker"]));
            map.Add(Skill.Sojourn, (Paths.SkillDef.SeekerBodySojourn, ["char_seeker"]));
            map.Add(Skill.Reprieve, (Paths.SkillDef.SeekerBodyReprieve, ["char_seeker"]));
            map.Add(Skill.Meditate, (Paths.SkillDef.SeekerBodyMeditate, ["char_seeker"]));
            map.Add(Skill.PalmBlast, (Paths.SkillDef.SeekerPalmBlast, ["char_seeker"]));

            // chef
            map.Add(Skill.Dice, (Paths.SkillDef.ChefDice, ["char_chef"]));
            map.Add(Skill.Sear, (Paths.SkillDef.ChefSear, ["char_chef"]));
            map.Add(Skill.Ice, (Paths.SkillDef.ChefIceBox, ["char_chef"]));
            map.Add(Skill.Roll, (Paths.SkillDef.ChefRolyPoly0, ["char_chef"]));
            map.Add(Skill.OilSpill, (Paths.ChefOilSpillSkillDef.ChefOilSpill10, ["char_chef"]));
            map.Add(Skill.Glaze, (Paths.SkillDef.ChefGlaze14, ["char_chef"]));
            map.Add(Skill.YesChef, (Paths.SkillDef.YesChef, ["char_chef"]));

            // Operator
            map.Add(Skill.OCRCustom, (Paths.SkillDef.FireNanoPistol, ["char_dronetech"]));

            // Enforcer
            map.Add(Skill.TrenchBoom, (Paths.EnforcerEmpoweredReloadSkillDef.EnforcerRiotShotgun, ["dlc4_enforcer"]));
            map.Add(Skill.ShrapnelGrenade, (Paths.ReloadSkillDef.EnforcerClusterGrenade, ["dlc4_enforcer"]));
            map.Add(Skill.TrenchBoomShotgun, (Paths.ReloadSkillDef.EnforcerRiotShotgunShielded, ["dlc4_enforcer"]));
            map.Add(Skill.ShrapnelGrenadeShotgun, (Paths.ReloadSkillDef.EnforcerClusterGrenadeShield, ["dlc4_enforcer"]));
            map.Add(Skill.Ripcord, (Paths.SkillDef.EnforcerTearGas, ["dlc4_enforcer"]));
            map.Add(Skill.Rally, (Paths.SkillDef.EnforcerCrowdControlDef, ["dlc4_enforcer"]));
            map.Add(Skill.Crash, (Paths.SkillDef.ShieldLeap, ["dlc4_enforcer"]));

            // Acolyte
            map.Add(Skill.BolaThrow, (Paths.SkillDef.Bola, ["dlc4_acolyte"]));
            map.Add(Skill.SoulJar, (Paths.SkillDef.AimSoulJar, ["dlc4_acolyte"]));
            map.Add(Skill.Sling, (Paths.SkillDef.BladeSling, ["dlc4_acolyte"]));
            map.Add(Skill.Javelin, (Paths.SkillDef.ThrowJavelin, ["dlc4_acolyte"]));
        }

        // TODO Fix crosshairs?
        public static Skill[] primaries = [
            Skill.DoubleTap,
            Skill.Strafe,
            Skill.Flurry,
            Skill.Blast,
            Skill.Burst,
            Skill.Nailgun,
            Skill.Rebar,
            Skill.Scrap,
            // Skill.PowerSaw, // This sort of relies on mult-t's model to visually appear... may never implement this...?
            Skill.BounceGrenades,
            // Skill.LaserCutter, // Not yet supported?
            Skill.FlameBolt,
            Skill.PlasmaBolt,
            // Skill.LaserSword,
            Skill.Inject,
            // Skill.KnuckleBoom,
            Skill.Shotgun,
            Skill.SmartRounds,
            Skill.Drown,
            // Skill.Club,
            Skill.SpiritPunch,
            // Skill.Dice
            Skill.OCRCustom,
            Skill.TrenchBoom, // Sixth shot doesn't crit
            Skill.TrenchBoomShotgun,
            Skill.ShrapnelGrenade,
            Skill.ShrapnelGrenadeShotgun
            ];

        public static Skill[] secondaries = [
            Skill.PhaseRound,
            Skill.PhaseBlast,
            Skill.LaserGlaive,
            Skill.LaserCyclone,
            Skill.Dagger,
            Skill.Shiv,
            Skill.BlastCan,
            Skill.PressureMines,
            Skill.SpiderMines,
            Skill.Spear,
            Skill.Bomb,
            //Skill.RisingThunder,
            //Skill.Whirlwind,
            Skill.Drill,
            Skill.Barrage,
            Skill.GrappleFist, // TODO Give Loader passive (fall damage negation)?
            Skill.SpikedFist, // Grapple cooldown doesn't get set for itself if not on secondary
            Skill.Spit, // Only applies poison when on secondary?
            Skill.Taser,
            Skill.Sniper,
            Skill.Marksman,
            Skill.Flood,
            Skill.Spikes,
            Skill.Stakes,
            Skill.UnseenHand, // Aim issue when in two slots??
            Skill.SoulSpiral,
            Skill.Sear,
            Skill.Ice,
            Skill.BolaThrow,
            // Skill.SoulJar Haunt isn't applying?
            ];

        public static Skill[] utils = [
            Skill.TacticalDive,
            Skill.TacticalSlide,
            Skill.Blink,
            Skill.PhaseBlink,
            Skill.SmokeBomb,
            Skill.TransportMode,
            Skill.Shield,
            Skill.Harpoons,
            Skill.Snapfreeze,
            Skill.TectonicBlast,
            Skill.Focused,
            Skill.Blinding,
            Skill.Disperse,
            Skill.Volley,
            Skill.Proliferation, // TODO CAN'T TP TO IT
            Skill.ChargedGauntlet,
            Skill.ThunderGauntlet,
            Skill.CausticLeap,
            Skill.FrenziedLeap,
            Skill.Orbital,
            Skill.Diablo,
            Skill.Concussion,
            Skill.Polar,
            Skill.Tresspass,
            Skill.StepOfTheBrothers,
            Skill.Meridian,
            Skill.Sojourn,
            Skill.Reprieve,
            Skill.Roll,
            Skill.OilSpill, // TODO doesn't work in primary to recast
            // Skill.Sling, // TODO Reactivatable doesn't show
            // Skill.Javelin
            // Skill.Ripcord // TODO Doesn't work, can't re-activate
            ];

        public static Skill[] specials = [
            Skill.SuppressiveFire,
            Skill.FragGrenades,
            Skill.Sabotage,
            Skill.ArrowRain, // TODO This and Ballista immediately trigger your primary ability after activation
            Skill.Ballista,
            Skill.LightsOut,
            Skill.Desperado,
            Skill.Retool,
            Skill.PowerMode, // Should not go on cooldown until out of power mode
            Skill.StationaryTurret,
            Skill.WalkingTurret,
            Skill.Flamethrower,
            Skill.IonSurge,
            Skill.Eviscerate,
            Skill.SlicingWinds,
            Skill.Growth,
            Skill.Harvest,
            Skill.Pylon,
            Skill.Thunderslam,
            Skill.Epidemic,
            Skill.Breath,
            Skill.Supply,
            Skill.SuperCharge,
            Skill.CryoCharge,
            Skill.Suppress,
            Skill.ChargeLaser, // TODO Laser effect doesn't show up
            Skill.BurstLaser,
            Skill.Meditate,
            // Skill.PalmBlast, // TODO Doesn't add tranquility buff
            Skill.Glaze,
            // Skill.YesChef,
            Skill.Rally,
            Skill.Crash
            ];

        // For Retool/Power Mode
        public static Skill[] altPrimaries = [
            Skill.DoubleTap,
            Skill.Blast,
            Skill.Burst,
            Skill.Nailgun,
            Skill.Rebar,
            Skill.Scrap,
            Skill.Inject,
            Skill.BounceGrenades,
            Skill.FlameBolt,
            Skill.PlasmaBolt,
            Skill.Shotgun,
            Skill.SmartRounds,
            Skill.Drown,
            Skill.SpiritPunch,
            Skill.PhaseRound,
            Skill.PhaseBlast,
            Skill.BlastCan,
            Skill.Spear,
            Skill.Bomb,
            Skill.Spit,
            Skill.Taser,
            Skill.SuppressiveFire,
            Skill.FragGrenades,
            Skill.Sabotage,
            Skill.Flamethrower,
            Skill.LightsOut,
            Skill.Desperado,
            Skill.Harvest
            ];

        // Used to make sure these skills are *never* bound as a primary
        public static Skill[] cannotBePrimaries = [
            Skill.Retool,
            Skill.PowerMode,
            Skill.PressureMines,
            Skill.SpiderMines,
            Skill.Harpoons,
            Skill.Sniper,
            Skill.Marksman,
            Skill.ArrowRain,
            Skill.Supply,
            Skill.SuperCharge,
            Skill.CryoCharge,
            Skill.YesChef,
            Skill.SteelProtection,
            Skill.SurgeProtection,
            Skill.GrappleFist,
            Skill.SpikedFist,
            Skill.Sojourn,
            Skill.Reprieve
            ];
    }

    public enum Skill : int
    {
        // commando
        DoubleTap,
        PhaseRound,
        PhaseBlast,
        TacticalDive,
        TacticalSlide,
        SuppressiveFire,
        FragGrenades,
        Sabotage,

        // huntress
        Flurry,
        Strafe,
        LaserGlaive,
        LaserCyclone,
        Blink,
        PhaseBlink,
        ArrowRain,
        Ballista,

        // bandit
        Blast,
        Burst,
        Dagger,
        Shiv,
        SmokeBomb,
        LightsOut,
        Desperado,

        // mul-t
        Nailgun,
        Scrap,
        Rebar,
        Retool,
        BlastCan,
        TransportMode,
        PowerMode,
        PowerSaw,

        // engineer
        BounceGrenades,
        LaserCutter,
        PressureMines,
        SpiderMines,
        Shield,
        Harpoons,
        StationaryTurret,
        WalkingTurret,

        // arti
        FlameBolt,
        PlasmaBolt,
        Spear,
        Bomb,
        Snapfreeze,
        TectonicBlast,
        Flamethrower,
        IonSurge,

        // merc
        LaserSword,
        Whirlwind,
        RisingThunder,
        Blinding,
        Focused,
        Eviscerate,
        SlicingWinds,

        // rex
        Inject,
        Drill,
        Barrage,
        Disperse,
        Volley,
        Proliferation,
        Harvest,
        Growth,

        // lodr
        KnuckleBoom,
        GrappleFist,
        SpikedFist,
        ChargedGauntlet,
        ThunderGauntlet,
        Pylon,
        Thunderslam,

        // acrid
        Wounds,
        Bite,
        Spit,
        CausticLeap,
        FrenziedLeap,
        Epidemic,
        Breath,

        // cap
        Shotgun,
        Taser,
        Orbital,
        Diablo,
        Supply,

        // railr
        SmartRounds,
        Sniper,
        Marksman,
        Concussion,
        Polar,
        SuperCharge,
        CryoCharge,

        // viend
        Drown,
        DrownCorrupt,
        Flood,
        FloodCorrupt,
        Tresspass,
        TresspassCorrupt,
        Suppress,
        SuppressCorrupt,

        // seeker
        SpiritPunch,
        UnseenHand,
        SoulSpiral,
        Sojourn,
        Reprieve,
        Meditate,
        PalmBlast,

        // fson
        Club,
        Spikes,
        Stakes,
        StepOfTheBrothers,
        Meridian,
        ChargeLaser,
        BurstLaser,

        // chef
        Dice,
        DiceBoosted,
        Sear,
        SearBoosted,
        Ice,
        IceBoosted,
        Roll,
        RollBoosted,
        OilSpill,
        OilSpillBoosted,
        Glaze,
        YesChef,

        // operator
        OCRCustom,
        AdminOverride,
        CmdSwarm,
        Ascent,
        Firewall,
        EjectionCore,
        AmpCore,

        // drifter
        BluntForce,
        Cleanup,
        Cube,
        Repo,
        Tornado,
        Salvage,
        Tinker,

        // enforcer
        TrenchBoom,
        TrenchBoomShotgun,
        ShrapnelGrenade,
        ShrapnelGrenadeShotgun,
        SteelProtection,
        SurgeProtection,
        ShieldTackle,
        Ripcord,
        Rally,
        Crash,

        // acolyte
        BladeSlice,
        BolaThrow,
        SoulJar,
        Sling,
        Javelin,
        Sacrifice
    }
}
