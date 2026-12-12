using AbilityDraft.Artifacts;
using AbilityDraft.Utils;
using EntityStates.CursedBook.RitualCircle;
using RoR2.Artifacts;
using System;
using System.Collections.Generic;
using System.Text;
using static RoR2.EquipmentSlot;
using Paths = AbilityDraft.Utils.Paths;

namespace AbilityDraft
{
    public class SkillRerollEquipment
    {
        public static EquipmentDef skillRerollItem;
        internal static void Define()
        {
            skillRerollItem = ScriptableObject.CreateInstance<EquipmentDef>();
            skillRerollItem.name = "Fugue Inducer";
            skillRerollItem.nameToken = "Fugue Inducer";
            skillRerollItem.pickupToken = "Replaces one of your skills with a random other skill";
            skillRerollItem.descriptionToken = "Replaces one of your skills with a random other skill";
            skillRerollItem.loreToken = "Induces minor amnesia in the user, replacing those memories with ones from another.";
            skillRerollItem.canDrop = true;
            skillRerollItem.isLunar = true;
            skillRerollItem.isConsumed = true;
            skillRerollItem.isBoss = false;
            skillRerollItem.enigmaCompatible = true;
            skillRerollItem.colorIndex = ColorCatalog.ColorIndex.LunarItem;

            skillRerollItem.pickupIconSprite = AddressableUtils.Load<Sprite>(Paths.Texture2D.texMysteryIcon);
            skillRerollItem.pickupModelPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.PickupMystery);

            ContentAddition.AddEquipmentDef(skillRerollItem);

            var displayRules = new ItemDisplayRuleDict(null);
            CustomEquipment skillRerollEquipment = new CustomEquipment(skillRerollItem, displayRules);
            ItemAPI.Add(skillRerollEquipment);

            On.RoR2.EquipmentSlot.PerformEquipmentAction += (orig, self, equipment) =>
            {
                
                if (equipment == skillRerollItem)
                {
                    if ((bool)self.characterBody && (bool)self.characterBody.inventory)
                    {
                        // Reroll an ability
                        int slotIndex = UnityEngine.Random.RandomRangeInt(0, 4);
                        GenericSkill skillSlot;
                        Skill[] skillList = [];
                        int newSkillIndex;
                        switch (slotIndex)
                        {
                            case 0:
                                skillSlot = self.characterBody.skillLocator.primary;
                                skillList = GetSkillList(Skills.primaries);
                                newSkillIndex = UnityEngine.Random.RandomRangeInt(0, skillList.Length);
                                SetSkill(skillSlot, skillList[newSkillIndex], 0, newSkillIndex, self.characterBody);
                                break;
                            case 1:
                                skillSlot = self.characterBody.skillLocator.secondary;
                                skillList = GetSkillList(Skills.secondaries);
                                newSkillIndex = UnityEngine.Random.RandomRangeInt(0, skillList.Length);
                                SetSkill(skillSlot, skillList[newSkillIndex], 1, newSkillIndex, self.characterBody);

                                break;
                            case 2:
                                skillSlot = self.characterBody.skillLocator.utility;
                                skillList = GetSkillList(Skills.utils);
                                newSkillIndex = UnityEngine.Random.RandomRangeInt(0, skillList.Length);
                                SetSkill(skillSlot, skillList[newSkillIndex], 2, newSkillIndex, self.characterBody);
                                break;
                            case 3:
                                skillSlot = self.characterBody.skillLocator.special;
                                skillList = GetSkillList(Skills.specials);
                                newSkillIndex = UnityEngine.Random.RandomRangeInt(0, skillList.Length);
                                SetSkill(skillSlot, skillList[newSkillIndex], 3, newSkillIndex, self.characterBody);
                                break;
                            default:
                                break;
                        }
                        // Set equipment to null or roll a new one if Enigma is enabled (this is all copied from the alter equipment implementation)
                        EquipmentIndex value = EquipmentIndex.None;
                        if ((bool)RunArtifactManager.instance && RunArtifactManager.instance.IsArtifactEnabled(RoR2Content.Artifacts.Enigma))
                        {
                            value = EnigmaArtifactManager.RollEnigmaEquipmentServer(self.equipmentIndex);
                        }
                        self.SetFireEquipmentResult(new FireEquipmentResult
                        {
                            equipmentIndexToTransformInto = value,
                            cooldownOverride = 60f
                        });
                        return true;
                    }
                }
                return orig(self, equipment);
            };
        }

        private static Skill[] GetSkillList(Skill[] normalSkillList)
        {
            Skill[] skillList;
            if ((bool)RunArtifactManager.instance && RunArtifactManager.instance.IsArtifactEnabled(RandomDraftArtifact.ArtifactDef))
            {
                skillList = [.. Skills.primaries, .. Skills.secondaries, .. Skills.utils, .. Skills.specials];
                skillList = skillList.Where((skill) => skill != Skill.Retool || skill != Skill.PowerMode || skill != Skill.Supply).ToArray();
            }
            else
            {
                skillList = normalSkillList;
            }
            
            return skillList;
        }

        private static void SetSkill(GenericSkill slot, Skill replacementSkill, int slotIndex, int newSkillIndex, CharacterBody body)
        {
            if ((bool)RunArtifactManager.instance)
            {
                if (RunArtifactManager.instance.IsArtifactEnabled(RandomDraftArtifact.ArtifactDef)) {
                    Skill[] skillList = [.. Skills.primaries, .. Skills.secondaries, .. Skills.utils, .. Skills.specials];
                    skillList = skillList.Where((skill) => skill != Skill.Retool || skill != Skill.PowerMode || skill != Skill.Supply).ToArray();
                    while (slotIndex == 0 && Skills.cannotBePrimaries.Contains(replacementSkill))
                    {
                        newSkillIndex = UnityEngine.Random.RandomRangeInt(0, skillList.Length);
                    }
                    Skills.SwapSkill(slot, skillList[newSkillIndex]);
                    RandomDraftArtifact.playerSkillDict[body.master][slotIndex] = newSkillIndex;
                } 
                else if (RunArtifactManager.instance.IsArtifactEnabled(BalancedDraftArtifact.ArtifactDef))
                {
                    Skills.SwapSkill(slot, replacementSkill);
                    BalancedDraftArtifact.playerSkillDict[body.master][slotIndex] = newSkillIndex;
                }
                else // Normal run - TODO persist the swapped skill?
                {
                    Skills.SwapSkill(slot, replacementSkill);
                }
            }
        }
    }
}
