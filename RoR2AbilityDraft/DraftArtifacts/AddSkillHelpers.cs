using AbilityDraft.Utils;
using BepInEx;
using System;
using System.Collections.Generic;
using System.Text;
using Paths = AbilityDraft.Utils.Paths;
using Skills = AbilityDraft.Utils.Skills;

namespace AbilityDraft.Artifacts
{
    public class AddSkillHelpers
    {
        public static void AddPrimaryForToolbotSpecial(CharacterBody body, SkillDef chosenSkill)
        {
            string updatedName = chosenSkill.skillName + "RetoolAlt";
            GenericSkill skill = CreateSkill(body, updatedName, chosenSkill);

            body.skillLocator.allSkills = [.. body.skillLocator.allSkills, skill];
        }

        private static GenericSkill CreateSkill(CharacterBody body, string name, SkillDef skillDef)
        {
            GenericSkill skill = body.masterObject.AddComponent<GenericSkill>();
            skill.skillName = name;
            skill.name = name;
            skill.hideInCharacterSelect = true;
            skill.hideInLoadoutSelect = true;
            skill.skillDef = skillDef;
            SkillFamily family = ScriptableObject.CreateInstance<SkillFamily>();
            (family as ScriptableObject).name = name + "Family";
            family.variants = new SkillFamily.Variant[] {
                new SkillFamily.Variant {
                    skillDef = skillDef,
                }
            };
            skill._skillFamily = family;
            return skill;
        }
    }
}
