using AbilityDraft.Utils;
using BepInEx.Configuration;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using static AbilityDraft.AbilityDraft;

namespace AbilityDraft.Artifacts
{
    public class RandomDraftArtifact : ArtifactBase
    {
        public override string ArtifactName => "Artifact of Ability Draft (Random)";

        public override string ArtifactLangTokenName => "ARTIFACT_OF_ADR";

        public override string ArtifactDescription => "When enabled, randomizes the abilities your survivor starts with; fully randomized so any ability may show up in any slot";

        public override Sprite ArtifactEnabledIcon => Addressables.LoadAssetAsync<Sprite>("RoR2/Base/TeamDeath/texArtifactDeathEnabled.png").WaitForCompletion();

        public override Sprite ArtifactDisabledIcon => Addressables.LoadAssetAsync<Sprite>("RoR2/Base/TeamDeath/texArtifactDeathDisabled.png").WaitForCompletion();

        public static readonly HashSet<CharacterMaster> playerHasDrafted = new HashSet<CharacterMaster>();
        public static readonly Dictionary<CharacterMaster, int[]> playerSkillDict = new();

        public override void Init(ConfigFile config)
        {
            CreateLang();
            CreateArtifact();
            Hooks();
        }

        public override void Hooks()
        {
            Run.onRunStartGlobal += OnRunStart;
            CharacterBody.onBodyStartGlobal += RandomAbilityDraft;
        }

        private void OnRunStart(Run run)
        {
            playerHasDrafted.Clear();
        }

        private void RandomAbilityDraft(CharacterBody body)
        {
            if (ArtifactEnabled && body.isPlayerControlled)
            {
                Skill[] skills = [..Skills.primaries, ..Skills.secondaries, ..Skills.utils, ..Skills.specials];
                var primarySkill = body.skillLocator.primary;
                var secondarySkill = body.skillLocator.secondary;
                var utilitySkill = body.skillLocator.utility;
                var specialSkill = body.skillLocator.special;

                if (playerHasDrafted.Add(body.master))
                {
                    int primarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    int secondarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    int utilSelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    int specialSelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);

                    // Prevent player from getting unusable primary
                    while (Skills.cannotBePrimaries.Contains(skills[primarySelect]))
                    {
                        primarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    }

                    
                    Skill[] nonPrimarySkills = { skills[secondarySelect], skills[utilSelect], skills[specialSelect] };

                    // Select random primary skill for retool/powermode
                    if (nonPrimarySkills.Any(skill => skill == Skill.Retool) || nonPrimarySkills.Any(skill => skill == Skill.PowerMode))
                    {
                        // Prevent player from getting 2 retools/power modes
                        while (nonPrimarySkills.Count(skill => skill == Skill.Retool || skill == Skill.PowerMode) >= 2)
                        {
                            int newSkillVal = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                            if (skills[secondarySelect] == Skill.Retool || skills[secondarySelect] == Skill.PowerMode)
                                secondarySelect = newSkillVal;
                            else if (skills[utilSelect] == Skill.Retool || skills[utilSelect] == Skill.PowerMode)
                                utilSelect = newSkillVal;
                            nonPrimarySkills = new[] { skills[secondarySelect], skills[utilSelect], skills[specialSelect] };
                        }
                    }

                    // Prevent player from getting 2 supply drop skills
                    while (nonPrimarySkills.Count(skill => skill == Skill.Supply) >= 2)
                    {
                        int newSkillVal = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                        if (skills[secondarySelect] == Skill.Supply)
                            secondarySelect = newSkillVal;
                        else if (skills[utilSelect] == Skill.Supply)
                            utilSelect = newSkillVal;
                        nonPrimarySkills = new[] { skills[secondarySelect], skills[utilSelect], skills[specialSelect] };
                    }

                    playerSkillDict[body.master] = [primarySelect, secondarySelect, utilSelect, specialSelect];
                }

                Skills.SwapSkill(primarySkill, skills[playerSkillDict[body.master][0]]);
                Skills.SwapSkill(secondarySkill, skills[playerSkillDict[body.master][1]]);
                Skills.SwapSkill(utilitySkill, skills[playerSkillDict[body.master][2]]);
                Skills.SwapSkill(specialSkill, skills[playerSkillDict[body.master][3]]);
            }
        }
    }
}
