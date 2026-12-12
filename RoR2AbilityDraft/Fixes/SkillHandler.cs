using AbilityDraft.Utils;
using EntityStates.Huntress.HuntressWeapon;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2.ContentManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Diagnostics;
using static RoR2.OutlineHighlight;
using Paths = AbilityDraft.Utils.Paths;

namespace AbilityDraft
{
    // Code adapted from https://github.com/pseudopulse/skillswap/blob/ff210076e9f93157ed2e302e786c1143304e6c67/SkillSwap/Fixes/SkillHandler.cs
    public class SkillHandler
    {
        private struct StateMachine
        {
            public string name;
            public SerializableEntityStateType initial;
            public SerializableEntityStateType main;
        }
        private static List<StateMachine> machines = new();
        private static SurvivorDef heretic;
        internal static void Perform()
        {
            heretic = AddressableUtils.Load<SurvivorDef>(Paths.SurvivorDef.Heretic);
            SkillDef[] exposeSkills = new[] {
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.MercBodyGroundLight),
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.MercBodyFocusedAssault),
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.MercBodyEvisProjectile),
            };
            SkillDef[] passive = new[]
            {
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.CrocoPassivePoison),
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.CrocoPassiveBlight),
                AddressableUtils.Load<SkillDef>(Paths.PassiveItemSkillDef.RailgunnerBodyPassiveConvertCrit),
                AddressableUtils.Load<SkillDef>(Paths.PassiveItemSkillDef.VoidSurvivorPassive),
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerBodyInnerStrength),
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.FalseSonBodyTheTamperedHeart),
                AddressableUtils.Load<SkillDef>(Paths.SkillDef.ChefChefsKiss),
                AddressableUtils.Load<SkillDef>(Paths.PassiveItemSkillDef.DrifterBodyPassiveScrapToStats),
                AddressableUtils.Load<SkillDef>(Paths.PassiveItemSkillDef.EnforcerPassiveBigMan),
                AddressableUtils.Load<SkillDef>(Paths.PassiveItemSkillDef.AcolyteBodyPassiveConvertHeal),
                AddressableUtils.Load<SkillDef>(Paths.PassiveItemSkillDef.AcolyteAltPassiveStealBackHealth),
            };
            On.RoR2.ContentManagement.ContentManager.SetContentPacks += AddSkills;

            // fixes retool & powermode
            On.RoR2.SkillLocator.FindSkillByFamilyName += (orig, self, str) =>
            {
                GenericSkill skill = orig(self, str);
                if (skill)
                {
                    return skill;
                }

                if (str == "ToolbotBodyPrimary1")
                {
                    return self.allSkills.First((s) => !passive.Contains(s.skillDef));
                }

                if (str == "ToolbotBodyPrimary2")
                {
                    CharacterBody cb = self.allSkills[0].characterBody;
                    System.Random rand = new System.Random((int)cb.localStartTime.t + (int)cb.netId.Value);
                    GenericSkill[] allAltPrimaries = self.allSkills.Where(x => x.skillName.Contains("RetoolAlt")).ToArray();
                    GenericSkill chosenSkill = allAltPrimaries[rand.Next(0, allAltPrimaries.Count() - 1)];

                    return chosenSkill;
                }

                return null;
            };

            // fixes supply drop
            On.RoR2.SkillLocator.FindSkill += (orig, self, str) => {
                GenericSkill skill = orig(self, str);
                if (skill)
                {
                    return skill;
                }
                CharacterBody cb = self.allSkills[0].characterBody;
                System.Random rand = new System.Random((int)cb.localStartTime.t + (int)cb.netId.Value);
                GenericSkill[] allBeacons = self.allSkills.Where(x => x.skillName.Contains("BEACON1")).ToArray();

                int beaconNum = rand.Next(0, allBeacons.Count() - 1);
                if (str == "SupplyDrop1")
                {
                    GenericSkill chosenSkill = allBeacons[beaconNum];
                    return chosenSkill;
                }
                allBeacons = self.allSkills.Where(x => x.skillName.Contains("BEACON2")).ToArray();
                int beaconNum2 = rand.Next(0, allBeacons.Count() - 1);
                if (str == "SupplyDrop2")
                {
                    GenericSkill chosenSkill = allBeacons[beaconNum2];
                    return chosenSkill;
                }

                return null;
            };

            // Fixes Meditate & Palm Blast if not assigned to special
            On.RoR2.SeekerController.CmdIncrementChakraGate += (orig, self) =>
            {
                orig(self);
                CharacterBody cb = self.characterBody;
                SkillDef meditateSkillDef = AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerBodyMeditate);
                SkillDef palmBlastSkillDef = AddressableUtils.Load<SkillDef>(Paths.SkillDef.SeekerPalmBlast);
                Log.Debug("INCREMENT CHAKRA");
                if (cb.skillLocator.allSkills.Any((skill) => skill.skillDef == meditateSkillDef))
                {
                    self.UnlockGateEffects(cb.master.seekerChakraGate);
                }
                if (cb.skillLocator.allSkills.Any((skill) => skill.skillDef == palmBlastSkillDef))
                {
                    Log.Debug("PALM BLAST SUCCESS");
                    self.UnlockGateEffects(cb.master.seekerChakraGate);
                }
            };

            // fixes expose not triggering if you have an ability that can apply it
            IL.RoR2.HealthComponent.TakeDamageProcess += (il) =>
            {
                ILCursor c = new ILCursor(il);
                Type displayClass = typeof(HealthComponent).GetNestedType("<>c__DisplayClass173_0", BindingFlags.NonPublic);
                if (c.TryGotoNext(
                    MoveType.Before,
                    x => x.MatchLdloc(0),
                    x => x.MatchLdfld(displayClass, "attackerBody"),
                    x => x.MatchLdfld<CharacterBody>("bodyIndex"),
                    x => x.MatchLdsfld(typeof(RoR2Content.BodyPrefabs), "MercBody"),
                    x => x.MatchLdfld<CharacterBody>("bodyIndex")
                    ))
                {
                    c.Index += 5;
                    ILLabel target = c.Next.Operand as ILLabel;
                    c.Index -= 5;
                    c.RemoveRange(6);
                    c.Emit(OpCodes.Ldloc_0);
                    c.Emit(OpCodes.Ldfld, displayClass.GetField("attackerBody"));
                    c.EmitDelegate<Func<CharacterBody, bool>>((attackerBody) =>
                    {
                        return (attackerBody.skillLocator.allSkills.Any((skill) => !skill.skillName.Contains("RetoolAlt") && exposeSkills.Contains(skill.skillDef))
                        || attackerBody.bodyIndex == RoR2Content.BodyPrefabs.MercBody.bodyIndex);
                    });
                    c.Emit(OpCodes.Brfalse, target);
                } 
                else
                {
                    Log.Debug("Error: Cannot find expose logic to overwrite");
                }
            };
        }

        private static IEnumerator AddSkills(On.RoR2.ContentManagement.ContentManager.orig_SetContentPacks orig, List<ReadOnlyContentPack> packs)
        {
            yield return orig(packs);

            foreach (SurvivorDef survivor in ContentManager.survivorDefs)
            { // first pass to collect skilldefs
                if (survivor == heretic)
                {
                    continue;
                }
                GameObject prefab = survivor.bodyPrefab;
                SkillLocator locator = prefab.GetComponent<SkillLocator>();

                CollectMachines(prefab);
            }

            foreach (SurvivorDef survivor in ContentManager.survivorDefs)
            {
                if (survivor == heretic)
                {
                    continue;
                }
                GameObject prefab = survivor.bodyPrefab;

                SetupStateMachines(prefab);
                HandleSpecialSkills(prefab);
            }

            yield break;
        }

        internal static void HandleSpecialSkills(GameObject survivor)
        {
            bool isToolbot = survivor.name == "ToolbotBody";
            bool isCaptain = survivor.name == "CaptainBody";
            string name = survivor.name;
            if (!isToolbot)
            {
                for (int i = 0; i < Skills.altPrimaries.Length; i++)
                {
                    Skills.map.TryGetValue(Skills.altPrimaries[i], out var data);
                    SkillDef skill = AddressableUtils.Load<SkillDef>(data.assetPath);
                    
                    CreateGenericSkill(survivor, name + "RetoolAlt", skill);
                }
            }

            if (!isCaptain)
            {
                
                List<SkillDef> beacons = new() {
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropHealing),
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropShocking),
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropEquipmentRestock),
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropHacking),
                };
                CreateGenericSkill(survivor, name + "BEACON1", beacons[0]);
                CreateGenericSkill(survivor, name + "BEACON1", beacons[1]);
                CreateGenericSkill(survivor, name + "BEACON1", beacons[2]);
                CreateGenericSkill(survivor, name + "BEACON1", beacons[3]);

                CreateGenericSkill(survivor, name + "BEACON2", beacons[0]);
                CreateGenericSkill(survivor, name + "BEACON2", beacons[1]);
                CreateGenericSkill(survivor, name + "BEACON2", beacons[2]);
                CreateGenericSkill(survivor, name + "BEACON2", beacons[3]);
            }
        }

        internal static void CreateGenericSkill(GameObject survivor, string name, SkillDef chosenSkill)
        {
            GenericSkill skill = survivor.AddComponent<GenericSkill>();
            skill.skillName = name;
            skill.name = name;
            skill.hideInCharacterSelect = true;
            skill.hideInLoadoutSelect = true;
            SkillFamily family = ScriptableObject.CreateInstance<SkillFamily>();
            (family as ScriptableObject).name = name + "Family";
            family.variants = new SkillFamily.Variant[] {
                new SkillFamily.Variant {
                    skillDef = chosenSkill,
                    viewableNode = new(chosenSkill.skillNameToken, false, null)
                }
            };
            skill._skillFamily = family;
        }

        internal static void CollectMachines(GameObject survivor)
        {
            foreach (EntityStateMachine machine in survivor.GetComponents<EntityStateMachine>())
            {
                if (!ContainsMachine(machine) && machine.customName != "Sacrifice")
                {
                    StateMachine m = new();
                    m.name = machine.customName;
                    m.initial = machine.initialStateType;
                    m.main = machine.mainStateType;
                    if (m.name == "Body")
                    {
                        m.initial = new(typeof(EntityStates.Mage.MageCharacterMain));
                        m.main = m.initial;
                    }
                    machines.Add(m);
                }
            }

            static bool ContainsMachine(EntityStateMachine machine)
            {
                if (machine.customName == null)
                {
                    return true;
                }

                foreach (StateMachine m in machines)
                {
                    if (m.name == machine.customName)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        internal static void SetupStateMachines(GameObject survivor)
        {
            //foreach (StateMachine machine in machines)
            for (int i = 0; i < machines.Count; i++)
            {
                StateMachine machine = machines[i];
                if (!HasMachine(survivor, machine.name))
                {
                    NetworkStateMachine nsm = survivor.GetComponent<NetworkStateMachine>();
                    EntityStateMachine esm = survivor.AddComponent<EntityStateMachine>();
                    esm.customName = machine.name;
                    esm.initialStateType = machine.initial;
                    esm.mainStateType = machine.main;
                    List<EntityStateMachine> esms = nsm.stateMachines.ToList();
                    esms.Add(esm);
                    nsm.stateMachines = esms.ToArray();
                }
            }
        }

        internal static bool HasMachine(GameObject survivor, string name)
        {
            foreach (EntityStateMachine machine in survivor.GetComponents<EntityStateMachine>())
            {
                if (machine.customName != null && machine.customName == name)
                {
                    //if (machine.customName == "Body")
                    //{
                    //    machine.initialStateType = new(typeof(EntityStates.Mage.MageCharacterMain));
                    //    machine.mainStateType = new(typeof(EntityStates.Mage.MageCharacterMain));
                    //}
                    return true;
                }
            }

            return false;
        }
    }
}