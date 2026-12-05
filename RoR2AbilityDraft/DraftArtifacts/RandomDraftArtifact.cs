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
                    var primarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    var secondarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    var utilSelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    var specialSelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
                    while (Skills.primaryChangers.Contains(skills[primarySelect]))
                    {
                        primarySelect = UnityEngine.Random.RandomRangeInt(0, skills.Length - 1);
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
