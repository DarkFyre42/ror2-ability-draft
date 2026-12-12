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
    public static class BalancedDraftArtifact
    {
        public static ArtifactDef ArtifactDef;
        public static bool ArtifactEnabled => RunArtifactManager.instance.IsArtifactEnabled(ArtifactDef);
        public static string ArtifactName => "Artifact of Ability Draft (Balanced)";

        public static string ArtifactLangTokenName => "ARTIFACT_OF_ADB";

        public static string ArtifactDescription => "When enabled, randomizes the abilities your survivor starts with; balanced so that abilities only show up in slots they normally do";

        public static Sprite ArtifactEnabledIcon => AddressableUtils.Load<Sprite>(Paths.Texture2D.texArtifactDeathEnabled);

        public static Sprite ArtifactDisabledIcon => AddressableUtils.Load<Sprite>(Paths.Texture2D.texArtifactDeathDisabled);
        public static readonly HashSet<CharacterMaster> playerHasDrafted = new HashSet<CharacterMaster>();
        public static readonly Dictionary<CharacterMaster, int[]> playerSkillDict = new ();


        internal static void Init(ConfigFile config)
        {
            Skills.PopulateSkillMap();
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
            CharacterBody.onBodyStartGlobal += BalancedAbilityDraft;
        }

        private static void OnRunStart(Run run)
        {
            playerHasDrafted.Clear();
        }

        private static void BalancedAbilityDraft(CharacterBody body)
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
                    var primarySelect = UnityEngine.Random.RandomRangeInt(0, Skills.primaries.Length);
                    var secondarySelect = UnityEngine.Random.RandomRangeInt(0, Skills.secondaries.Length);
                    var utilitySelect = UnityEngine.Random.RandomRangeInt(0, Skills.utils.Length);
                    var specialSelect = UnityEngine.Random.RandomRangeInt(0, Skills.specials.Length);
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
