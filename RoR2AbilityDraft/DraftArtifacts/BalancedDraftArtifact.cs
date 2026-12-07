using AbilityDraft.Utils;
using BepInEx.Configuration;
using EntityStates.CursedBook.RitualCircle;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Networking;
using static AbilityDraft.AbilityDraft;
using Paths = AbilityDraft.Utils.Paths;
using Skills = AbilityDraft.Utils.Skills;

namespace AbilityDraft.Artifacts
{
    public class BalancedDraftArtifact : ArtifactBase
    {
        public override string ArtifactName => "Artifact of Ability Draft (Balanced)";

        public override string ArtifactLangTokenName => "ARTIFACT_OF_ADB";

        public override string ArtifactDescription => "When enabled, randomizes the abilities your survivor starts with; balanced so that abilities only show up in slots they normally do";

        public override Sprite ArtifactEnabledIcon => AddressableUtils.Load<Sprite>(Paths.Texture2D.texArtifactDeathEnabled);

        public override Sprite ArtifactDisabledIcon => AddressableUtils.Load<Sprite>(Paths.Texture2D.texArtifactDeathDisabled);
        public static readonly HashSet<CharacterMaster> playerHasDrafted = new HashSet<CharacterMaster>();
        public static readonly Dictionary<CharacterMaster, int[]> playerSkillDict = new ();

        public override void Init(ConfigFile config)
        {
            Skills.PopulateSkillMap();
            CreateLang();
            CreateArtifact();
            Hooks();
        }

        public override void Hooks()
        {
            Run.onRunStartGlobal += OnRunStart;
            CharacterBody.onBodyStartGlobal += BalancedAbilityDraft;
        }

        private void OnRunStart(Run run)
        {
            playerHasDrafted.Clear();
        }

        private void BalancedAbilityDraft(CharacterBody body)
        {
            // Run has started w/ the artifact & spawned body is controlled by player
            if (ArtifactEnabled && body.isPlayerControlled && body.master) 
            {
                var primary = body.skillLocator.primary;
                var secondary = body.skillLocator.secondary;
                var util = body.skillLocator.utility;
                var special = body.skillLocator.special;

                if (playerHasDrafted.Add(body.master))
                {
                    var primarySelect = UnityEngine.Random.RandomRangeInt(0, Skills.primaries.Length - 1);
                    var secondarySelect = UnityEngine.Random.RandomRangeInt(0, Skills.secondaries.Length - 1);
                    var utilitySelect = UnityEngine.Random.RandomRangeInt(0, Skills.utils.Length - 1);
                    var specialSelect = UnityEngine.Random.RandomRangeInt(0, Skills.specials.Length - 1);
                    playerSkillDict[body.master] = [primarySelect, secondarySelect, utilitySelect, specialSelect];
                }

                Skills.SwapSkill(primary, Skills.primaries[playerSkillDict[body.master][0]]);
                Skills.SwapSkill(secondary, Skills.secondaries[playerSkillDict[body.master][1]]);
                Skills.SwapSkill(util, Skills.utils[playerSkillDict[body.master][2]]);
                Skills.SwapSkill(special, Skills.specials[playerSkillDict[body.master][3]]);
            }
        }
    }
}
