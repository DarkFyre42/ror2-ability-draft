using AbilityDraft.Utils;
using EntityStates.Huntress.HuntressWeapon;
using RoR2.HudOverlay;
using System;
using System.Collections.Generic;
using System.Text;
using static RoR2.OutlineHighlight;
using Paths = AbilityDraft.Utils.Paths;

namespace AbilityDraft.Fixes
{
    // Code from https://github.com/pseudopulse/skillswap/blob/ff210076e9f93157ed2e302e786c1143304e6c67/SkillSwap/Fixes/Components.cs
    public class SurvivorComponents
    {
        private static List<SkillDef> corruptions = new();
        private static List<SkillDef> falseSons = new();
        private static List<SkillDef> seekers = new();
        private static List<SkillDef> chefs = new();
        internal static void Perform()
        {
            On.RoR2.CharacterBody.Start += Huntress;
            On.RoR2.CharacterBody.Start += Viend;
            //On.RoR2.CharacterBody.Start += Acolyte;
            On.RoR2.CharacterBody.Start += FalseSon;
            On.RoR2.CharacterBody.Start += Seeker;
            On.RoR2.CharacterBody.Start += Chef;

            corruptions.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.CrushHealth));
            corruptions.Add(AddressableUtils.Load<VoidSurvivorSkillDef>(Paths.VoidSurvivorSkillDef.CrushCorruption));
            corruptions.Add(AddressableUtils.Load<PassiveItemSkillDef>(Paths.PassiveItemSkillDef.VoidSurvivorPassive));

            falseSons.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.FalseSonBodyLunarSpikes));
            falseSons.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.FalseSonLunarStake));
            falseSons.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.FalseSonMeridiansWill));
            falseSons.Add(AddressableUtils.Load<SteppedSkillDef>(Paths.SteppedSkillDef.FalseSonBodyLaser));
            falseSons.Add(AddressableUtils.Load<SteppedSkillDef>(Paths.SteppedSkillDef.FalseSonBodyLaserBurst));

            seekers.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerBodySoulSpiral));
            seekers.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerBodySojourn));
            seekers.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerBodyReprieve));
            seekers.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerBodyMeditate));
            seekers.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerPalmBlast));
           
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.ChefDice));
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.ChefSear));
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.ChefIceBox));
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.ChefRolyPoly0));
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.ChefOilSpillSkillDef.ChefOilSpill10));
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.ChefGlaze14));
            chefs.Add(AddressableUtils.Load<SkillDef>(Paths.SkillDef.YesChef));
        }

        private static void Huntress(On.RoR2.CharacterBody.orig_Start orig, CharacterBody self)
        {
            orig(self);
            foreach (GenericSkill skill in self.GetComponents<GenericSkill>())
            {
                if (skill.skillDef is HuntressTrackingSkillDef)
                {
                    HuntressTrackingSkillDef def = skill.skillDef as HuntressTrackingSkillDef;
                    HuntressTracker tracker = self.GetComponent<HuntressTracker>();
                    if (!tracker)
                    {
                        tracker = self.gameObject.AddComponent<HuntressTracker>();
                        tracker.maxTrackingDistance = 60;
                        tracker.maxTrackingAngle = 30;
                        tracker.trackerUpdateFrequency = 10;
                    }

                    skill.skillInstanceData = new HuntressTrackingSkillDef.InstanceData
                    {
                        huntressTracker = tracker,
                    };
                }
            }
        }

        private static void Viend(On.RoR2.CharacterBody.orig_Start orig, CharacterBody self)
        {
            orig(self);
            foreach (GenericSkill skill in self.GetComponents<GenericSkill>())
            {
                if (corruptions.Contains(skill.skillDef))
                {
                    VoidSurvivorController controller = self.GetComponent<VoidSurvivorController>();

                    if (!controller)
                    {
                        controller = self.gameObject.AddComponent<VoidSurvivorController>();
                        controller.characterBody = self;
                        controller.characterAnimator = self.characterDirection.modelAnimator ?? null;
                        controller.bodyStateMachine = EntityStateMachine.FindByCustomName(self.gameObject, "Body");
                        controller.weaponStateMachine = EntityStateMachine.FindByCustomName(self.gameObject, "Weapon");
                        controller.corruptionModeStateMachine = EntityStateMachine.FindByCustomName(self.gameObject, "CorruptMode");
                        controller.corruptedBuffDef = DLC1Content.Buffs.VoidSurvivorCorruptMode;
                        controller.overlayPrefab = Utils.Paths.GameObject.VoidSurvivorCorruptionUISimplified.Load<GameObject>();
                        controller.maxCorruption = 100f;
                        controller.minimumCorruptionPerVoidItem = 2;
                        controller.corruptionPerSecondInCombat = 3;
                        controller.corruptionPerSecondOutOfCombat = 3;
                        controller.corruptionForFullDamage = 50;
                        controller.corruptionForFullHeal = -100;
                        controller.corruptionPerCrit = 2;
                        controller.corruptionFractionPerSecondWhileCorrupted = -0.067f;
                        controller.overlayChildLocatorEntry = "CrosshairExtras";
                        controller.OnDisable();
                        controller.OnEnable();
                    }

                    if (skill.skillDef is VoidSurvivorSkillDef)
                    {
                        skill.skillInstanceData = new VoidSurvivorSkillDef.InstanceData
                        {
                            voidSurvivorController = controller
                        };
                    }
                }
            }
        }

        private static void FalseSon(On.RoR2.CharacterBody.orig_Start orig, CharacterBody self)
        {
            orig(self);
            foreach (GenericSkill skill in self.GetComponents<GenericSkill>())
            {
                if (falseSons.Contains(skill.skillDef))
                {
                    FalseSonController controller = self.GetComponent<FalseSonController>();

                    if (!controller)
                    {
                        controller = self.gameObject.AddComponent<FalseSonController>();
                        controller.characterBody = self;
                        controller.animator = self.characterDirection.modelAnimator ?? null;
                        //controller.stakeUIIcon = AddressableUtils.Load<GameObject>(Paths.GameObject.LunarStake);
                        controller.ceilingCapModifier = 11;
                        controller.growthLevel = 0;
                        controller.growthStartCost = 15;
                        controller.defaultGrowthLevelCostIncrease = 5;
                        controller.lunarStakeStockStatValue = 2;
                        controller.laserBurstStockStatValue = 4;
                    }
                }
            }
        }

        private static void Seeker(On.RoR2.CharacterBody.orig_Start orig, CharacterBody self)
        {
            orig(self);
            foreach (GenericSkill skill in self.GetComponents<GenericSkill>())
            {
                if (seekers.Contains(skill.skillDef))
                {
                    SeekerController controller = self.GetComponent<SeekerController>();
                    if (!controller)
                    {
                        Log.Debug("CREATING SEEKER CONTROLLER");
                        controller = self.gameObject.AddComponent<SeekerController>();
                        controller.healingExplosionPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.MeditateSuccessVFX);
                        controller.palmBlastSuccessEffectPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.SeekerPalmBlastChargeVFX);
                        controller.palmBlastChakra7SuccessEffectPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.Meditate7thGateVFX);
                        controller.palmBlastCharge = 0;
                        GameObject lotusUi = AddressableUtils.Load<GameObject>(Paths.GameObject.SeekerLotusUI);
                        HudOverlayManager.AddOverlay(lotusUi, new OverlayCreationParams
                        {
                            prefab = lotusUi,
                            childLocatorEntry = "BottomRightCluster"
                        });
                    }
                }
            }
        }

        private static void Chef(On.RoR2.CharacterBody.orig_Start orig, CharacterBody self)
        {
            orig(self);
            foreach (GenericSkill skill in self.GetComponents<GenericSkill>())
            {
                if (chefs.Contains(skill.skillDef))
                {
                    ChefController controller = self.GetComponent<ChefController>();

                    if (!controller) 
                    {
                        controller = self.gameObject.AddComponent<ChefController>();
                        controller.characterBody = self;
                        controller.chefAnimator = self.characterDirection.modelAnimator ?? null;
                        //controller.cleaverStockBones = []; // TODO Fix????
                    }
                }
            }
        }

        private static void Acolyte(On.RoR2.CharacterBody.orig_Start orig, CharacterBody self)
        {
            orig(self);
            AcolyteFormController controller = self.GetComponent<AcolyteFormController>();
            if (!controller)
            {
                controller = self.gameObject.AddComponent<AcolyteFormController>();
                controller.characterBody = self;
                controller.bodyStateMachine = EntityStateMachine.FindByCustomName(self.gameObject, "Body");
                controller.sacrificeStateMachine = EntityStateMachine.FindByCustomName(self.gameObject, "Sacrifice");
                controller.sacrificeKillEffectPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.SacrificeKillEffect);
                controller.overlayPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.AcolyteDisplay);
                controller.overlayChildLocatorEntry = "CrosshairExtras";
                controller.OnDisable();
                controller.OnEnable();
            }
        }
    }
}
