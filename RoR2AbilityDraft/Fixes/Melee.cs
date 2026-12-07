using AbilityDraft.Utils;
using BepInEx;
using System;
using System.Collections.Generic;
using System.Text;
using Paths = AbilityDraft.Utils.Paths;

namespace AbilityDraft.Fixes
{
    // Code from https://github.com/pseudopulse/skillswap/blob/ff210076e9f93157ed2e302e786c1143304e6c67/SkillSwap/Fixes/Melee.cs
    public class Melee
    {
        internal static void Perform()
        {
            On.RoR2.CharacterBody.Start += (orig, self) => {
                orig(self);
                if (self.isPlayerControlled)
                {
                    ModelLocator locator = self.GetComponent<ModelLocator>();
                    if (locator && locator.modelTransform)
                    {
                        GameObject defHitbox = new("DefaultSSHitbox");
                        BoxCollider collider = defHitbox.AddComponent<BoxCollider>();
                        collider.size = new Vector3(240, 180, 240);
                        HitBox hitbox = defHitbox.AddComponent<HitBox>();
                        defHitbox.layer = LayerIndex.triggerZone.intVal;
                        collider.isTrigger = true;
                        defHitbox.transform.SetParent(locator.modelTransform);
                        defHitbox.transform.position = locator.modelTransform.position;
                        defHitbox.transform.localPosition = new Vector3(0, 1, 1.5f);
                        defHitbox.transform.localScale *= 3.5f;


                        HitBoxGroup group = locator.modelTransform.gameObject.AddComponent<HitBoxGroup>();
                        group.groupName = "DefaultSSGroup";
                        group.hitBoxes = new HitBox[] { hitbox };
                    }
                }
            };

            On.EntityStates.BaseState.FindHitBoxGroup += (orig, self, str) => {
                HitBoxGroup group = orig(self, str);
                if (group)
                {
                    return group;
                }

                return orig(self, "DefaultSSGroup");
            };

            On.RoR2.OverlapAttack.Fire += (orig, self, res) => {
                if (self.hitBoxGroup == null)
                {
                    if (self.attacker)
                    {
                        CharacterBody body = self.attacker.GetComponent<CharacterBody>();
                        if (body && body.modelLocator && body.modelLocator.modelTransform)
                        {
                            HitBoxGroup[] groups = body.modelLocator.modelTransform.GetComponents<HitBoxGroup>();
                            self.hitBoxGroup = Array.Find(groups, x => x.groupName == "DefaultSSGroup");
                            Debug.Log(self.hitBoxGroup.groupName);
                        }
                    }
                }

                return orig(self, res);
            };

            // Fixes bandit slash animation
            On.EntityStates.Bandit2.Weapon.SlashBlade.OnEnter += (orig, self) =>
            {
                orig(self);
                if (!self.characterBody.name.Contains("Bandit2Body"))
                {
                    // Attach animation to stomach
                    Transform model = self.characterBody.modelLocator.modelTransform;
                    Transform targetBone = model.GetComponentsInChildren<Transform>(true).First((t) => t.name == "stomach");

                    // Create SlashBlade prefab
                    GameObject banditSlashPrefab = AddressableUtils.Load<GameObject>(Paths.GameObject.Bandit2SlashBlade);
                    GameObject bladeObj = UnityEngine.Object.Instantiate(banditSlashPrefab, targetBone);

                    bladeObj.transform.position = model.position + Vector3.up * 1.4f;
                    bladeObj.transform.rotation = Util.QuaternionSafeLookRotation(model.forward) * Quaternion.Euler(270, 30, 0);
                    bladeObj.transform.localScale = Vector3.one * 1.5f;

                    // Makes attack trigger at (roughly) the right time
                    self.duration = 0.1f;
                }
            };
        }
    }
}
