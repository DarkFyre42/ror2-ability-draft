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
    public static class RandomDraftArtifact
    {
        public static ArtifactDef ArtifactDef;
        public static bool ArtifactEnabled => RunArtifactManager.instance.IsArtifactEnabled(ArtifactDef);
        public static string ArtifactName => "Artifact of Ability Draft (Random)";

        public static string ArtifactLangTokenName => "ARTIFACT_OF_ADR";

        public static string ArtifactDescription => "When enabled, randomizes the abilities your survivor starts with; fully randomized so any ability may show up in any slot";

        public static Sprite ArtifactEnabledIcon => Addressables.LoadAssetAsync<Sprite>("RoR2/Base/TeamDeath/texArtifactDeathEnabled.png").WaitForCompletion();

        public static Sprite ArtifactDisabledIcon => Addressables.LoadAssetAsync<Sprite>("RoR2/Base/TeamDeath/texArtifactDeathDisabled.png").WaitForCompletion();

        public static readonly HashSet<CharacterMaster> playerHasDrafted = new HashSet<CharacterMaster>();
        public static readonly Dictionary<CharacterMaster, int[]> playerSkillDict = new();

        internal static void Init(ConfigFile config)
        {
            CreateLang();
            CreateArtifact();
            Hooks();
        }

        private static void CreateLang()
        {
            LanguageAPI.Add("ARTIFACT_" + ArtifactLangTokenName + "_NAME", ArtifactName);
            LanguageAPI.Add("ARTIFACT_" + ArtifactLangTokenName + "_DESCRIPTION", ArtifactDescription);
        }
        private static void CreateArtifact()
        {
            ArtifactDef = ScriptableObject.CreateInstance<ArtifactDef>();
            ArtifactDef.cachedName = "ARTIFACT_" + ArtifactLangTokenName;
            ArtifactDef.nameToken = "ARTIFACT_" + ArtifactLangTokenName + "_NAME";
            ArtifactDef.descriptionToken = "ARTIFACT_" + ArtifactLangTokenName + "_DESCRIPTION";
            ArtifactDef.smallIconSelectedSprite = ArtifactEnabledIcon;
            ArtifactDef.smallIconDeselectedSprite = ArtifactDisabledIcon;
            ContentAddition.AddArtifactDef(ArtifactDef);
        }

        private static void Hooks()
        {
            Run.onRunStartGlobal += OnRunStart;
            CharacterBody.onBodyStartGlobal += RandomAbilityDraft;
        }

        private static void OnRunStart(Run run)
        {
            playerHasDrafted.Clear();
        }

        private static void RandomAbilityDraft(CharacterBody body)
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
                    int primarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length);
                    int secondarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length);
                    int utilSelect = UnityEngine.Random.RandomRangeInt(0, skills.Length);
                    int specialSelect = UnityEngine.Random.RandomRangeInt(0, skills.Length);

                    // Prevent player from getting unusable primary
                    while (Skills.cannotBePrimaries.Contains(skills[primarySelect]))
                    {
                        primarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length);
                    }

                    
                    Skill[] nonPrimarySkills = { skills[secondarySelect], skills[utilSelect], skills[specialSelect] };

                    // Select random primary skill for retool/powermode
                    if (nonPrimarySkills.Any(skill => skill == Skill.Retool) || nonPrimarySkills.Any(skill => skill == Skill.PowerMode))
                    {
                        // Prevent player from getting 2 retools/power modes
                        while (nonPrimarySkills.Count(skill => skill == Skill.Retool || skill == Skill.PowerMode) >= 2)
                        {
                            int newSkillVal = UnityEngine.Random.RandomRangeInt(0, skills.Length);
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
                        int newSkillVal = UnityEngine.Random.RandomRangeInt(0, skills.Length);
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
