using AbilityDraft.Utils;
using EntityStates.Huntress.HuntressWeapon;
using RoR2.ContentManagement;
using System;
using System.Collections;
using System.Collections.Generic;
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
            On.RoR2.ContentManagement.ContentManager.SetContentPacks += AddSkills;
            // fixes retool
            On.RoR2.SkillLocator.FindSkillByFamilyName += (orig, self, str) => {
                GenericSkill skill = orig(self, str);
                if (skill)
                {
                    return skill;
                }

                if (str == "ToolbotBodyPrimary1")
                {
                    foreach (var x in self.allSkills)
                    {
                        Log.Debug(x.skillName);
                    }
                    return self.allSkills[0];
                }

                if (str == "ToolbotBodyPrimary2")
                {
                    foreach(var x in self.allSkills)
                    {
                        Log.Debug(x.skillName);
                    }
                    return self.allSkills.First(x => x.skillName != null && x.skillName.Contains("FireSpear"));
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

                if (str == "SupplyDrop1")
                {
                    return self.allSkills.First(x => x.skillName != null && x.skillName.Contains("SD1"));
                }

                if (str == "SupplyDrop2")
                {
                    return self.allSkills.First(x => x.skillName != null && x.skillName.Contains("SD2"));
                }

                return null;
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
                int rand = UnityEngine.Random.RandomRangeInt(0, Skills.primaries.Length - 1);
                Skills.map.TryGetValue(Skills.primaries[rand], out var data);
                SkillDef skill = AddressableUtils.Load<SkillDef>(data.assetPath);
                CreateGenericSkill(survivor, name + "FireSpear", skill);
            }

            if (!isCaptain)
            {
                
                List<SkillDef> beacons = new() {
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropHealing),
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropShocking),
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropEquipmentRestock),
                    AddressableUtils.Load<SkillDef>(Paths.SkillDef.CallSupplyDropHacking),
                };
                int rand1 = UnityEngine.Random.RandomRangeInt(0, beacons.Count);
                int rand2 = UnityEngine.Random.RandomRangeInt(0, beacons.Count);
                CreateGenericSkill(survivor, name + "SD1", beacons[rand1]);
                CreateGenericSkill(survivor, name + "SD2", beacons[rand2]);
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
            foreach (StateMachine machine in machines)
            {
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