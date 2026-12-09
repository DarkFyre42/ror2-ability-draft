using System;
using System.Collections.Generic;
using System.Text;

// Code from https://github.com/pseudopulse/skillswap/blob/ff210076e9f93157ed2e302e786c1143304e6c67/SkillSwap/Plugin.cs
namespace AbilityDraft.Fixes
{
    public class Transforms
    {
        internal static void Perform()
        {
            On.RoR2.CharacterBody.Start += (orig, self) => {
                orig(self);
                ModelLocator locator = self.GetComponent<ModelLocator>();
                if (locator && locator.modelTransform && self.isPlayerControlled)
                {
                    GameObject fallback = new("FallbackTransform");
                    fallback.transform.SetParent(locator.modelTransform);
                }
            };

            On.ChildLocator.FindChild_string += (orig, self, str) =>
            {
                Transform transform = orig(self, str);
                if (transform)
                {
                    return transform;
                }
                Transform fallback = self.transform.Find("FallbackTransform");
                if (fallback)
                {
                    List<string> muzzles = new();
                    self.transformPairs.ToList().ForEach(x =>
                    {
                        if (x.name.ToLower().Contains("muzzle"))
                        {
                            muzzles.Add(x.name);
                        }
                    });

                    if (muzzles.Count >= 1)
                    {
                        // string toFind = muzzles[UnityEngine.Random.Range(0, muzzles.Count)];
                        string toFind = muzzles[0];
                        return orig(self, toFind);
                    }
                }
                return null;
            };

            On.ChildLocator.FindChildIndex_string += (orig, self, str) => {
                int c = orig(self, str);
                if (c != -1)
                {
                    return c;
                }

                List<string> muzzles = new();
                self.transformPairs.ToList().ForEach(x => {
                    if (x.name.ToLower().Contains("muzzle"))
                    {
                        muzzles.Add(x.name);
                    }
                });

                if (muzzles.Count >= 1)
                {
                    // string toFind = muzzles[UnityEngine.Random.Range(0, muzzles.Count)];
                    string toFind = muzzles[0];
                    return orig(self, toFind);
                }
                return -1;
            };
        }
    }
}
