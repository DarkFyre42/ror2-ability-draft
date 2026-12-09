using AbilityDraft.Utils;
using EntityStates.CursedBook.RitualCircle;
using EntityStates.Huntress.HuntressWeapon;
using EntityStates.Toolbot;
using EntityStates.Treebot.Weapon;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
using Paths = AbilityDraft.Utils.Paths;
using SkillDef = RoR2.Skills.SkillDef;

namespace AbilityDraft.Fixes
{
    public class Reload
    {
        internal static void Perform()
        {
            // Fix bandit reload when skill is on non-primary slot
            IL.EntityStates.Bandit2.Weapon.Reload.FixedUpdate += (il) =>
            {
                ILCursor c = new ILCursor(il);

                // Replace giving stock to primary to instead reload the stock of whichever slot has bandit's primary/primaries
                if (c.TryGotoNext(
                        MoveType.Before,
                        x => x.MatchLdarg(0),
                        x => x.MatchCallOrCallvirt<EntityStates.Bandit2.Weapon.Reload>("GiveStock")
                    ))
                {
                    try
                    {
                        c.Index += 1;
                        c.Remove();
                        c.EmitDelegate<Action<EntityStates.Bandit2.Weapon.Reload>>((self) =>
                        {
                            if (!self.hasGivenStock)
                            {
                                foreach (var skill in self.skillLocator.allSkills)
                                {
                                    if (skill.skillDef.skillName == "Bandit2Rifle" || skill.skillDef.skillName == "FireShotgun2")
                                    { 
                                        if (skill.stock < skill.maxStock)
                                        {
                                            skill.AddOneStock();
                                        }
                                    }
                                }
                                self.hasGivenStock = true;
                            }
                        });
                    } 
                    catch (Exception e)
                    {
                        Log.Error(e);
                    }
                }
                else
                {
                    Log.Error($"Failed to overwrite GiveStock()");
                }

                while(c.TryGotoNext(
                    MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchCallOrCallvirt<EntityState>("get_skillLocator"),
                    x => x.MatchLdfld<SkillLocator>("primary")
                ))
                {
                    try
                    {
                        c.Index += 2;
                        c.Remove();
                        c.EmitDelegate<Func<SkillLocator, GenericSkill>>((sl) =>
                        {
                            foreach (var skill in sl.allSkills)
                            {
                                if (skill.skillDef.skillName == "Bandit2Rifle" || skill.skillDef.skillName == "FireShotgun2")
                                {
                                    return skill;
                                }
                            }
                            return null;
                        });
                    }
                    catch (Exception e)
                    {
                        Log.Error(e);
                    }
                }
            };

            // Fix Commando roll setting stock of primary to 12
            IL.EntityStates.Commando.DodgeState.OnEnter += (il) =>
            {
                ILCursor c = new ILCursor(il);
                if (c.TryGotoNext(
                        MoveType.After,
                        x => x.MatchLdarg(0),
                        x => x.MatchCallOrCallvirt<EntityState>("get_skillLocator"),
                        x => x.MatchLdfld<SkillLocator>("primary"),
                        x => x.MatchCallOrCallvirt<GenericSkill>("Reset")
                    ))
                {
                    try
                    {
                        int startIdx = c.Index;
                        if(c.TryGotoNext(
                                MoveType.Before,
                                x => x.MatchLdarg(0),
                                x => x.MatchCallOrCallvirt<EntityState>("get_characterDirection")
                            ))
                        {
                            int endIdx = c.Index;
                            c.Index = startIdx;
                            for (int i = startIdx; i < endIdx; i++)
                            {
                                c.Remove();
                            }
                        }
                        else
                        {
                            Log.Warning($"Unsafe to fix Commando Dodge");
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Error(e);
                    }
                }
                else
                {
                    Log.Error($"Failed to overwrite Commando Dodge");
                }
            };

            // Fixes Powertool animation
            On.EntityStates.Toolbot.ToolbotDualWield.OnEnter += (orig, self) =>
            {
                orig(self);
                Log.Debug(self.characterBody.name);
                if (!self.characterBody.name.Contains("ToolbotBody"))
                {
                    EntityState.Destroy(self.coverLeftInstance);
                    EntityState.Destroy(self.coverRightInstance);
                }
            };

            IL.EntityStates.Toolbot.ToolbotStanceBase.UpdateCrosshairParameters += (il) =>
            {
                ILCursor c = new ILCursor(il);
                if (c.TryGotoNext(
                    MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchCall<EntityState>("get_characterBody"),
                    x => x.MatchLdloc(1),
                    x => x.MatchStfld<CharacterBody>("spreadBloomCurve")
                    ))
                {
                    c.Index += 3;
                    ILLabel target = c.Next.Operand as ILLabel;
                    c.Index -= 3;
                    c.RemoveRange(4);
                    c.Emit(OpCodes.Ldarg_0);
                    c.Emit(OpCodes.Ldarg_1);
                    c.EmitDelegate<Action<ToolbotStanceBase, ToolbotWeaponSkillDef>>((self, skillDef) =>
                    {
                        if ((bool)skillDef)
                        {
                            self.characterBody.spreadBloomCurve = ToolbotStanceBase.emptyCrosshairSpreadCurve;
                        }
                    });
                }
            };

            // Fixes Huntress flurry not firing 3 arrows if missing the animation
            On.EntityStates.Huntress.HuntressWeapon.FireSeekingArrow.FixedUpdate += (orig, self) =>
            {
                if (self.animator.GetFloat("FireSeekingShot.fire") == 0)
                {
                    self.FireOrbArrow();
                }
               
                orig(self);
            };

            // If you are not REX you don't get to weaken
            On.RoR2.GlobalEventManager.OnHitEnemy += (orig, self, info, obj) =>
            {
                orig(self, info, obj);
                if (info.attacker)
                {
                    CharacterBody body = info.attacker.GetComponent<CharacterBody>();
                    if (body)
                    {
                        if ((info.damageType & DamageType.WeakOnHit) != 0)
                        {
                            if (body.bodyIndex != RoR2Content.BodyPrefabs.TreebotBody.bodyIndex)
                            {
                                info.damageType &= ~DamageType.WeakOnHit;
                            }
                        }
                    }
                }
            };

            // Fix Rex being unable to aim mortars if they're bound to non-secondary slot
            IL.EntityStates.Treebot.Weapon.AimMortar2.KeyIsDown += (il) =>
            {
                ILCursor c = new ILCursor(il);
                if (c.TryGotoNext(
                    MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchCall<EntityState>("get_inputBank"),
                    x => x.MatchLdflda<InputBankTest>("skill2")
                    ))
                {
                    c.Index += 1;
                    c.Remove();
                    c.Remove();
                    c.EmitDelegate<Func<AimMortar2, InputBankTest.ButtonState>>((aimMortar) =>
                    {
                        string activatorSkill = aimMortar.activatorSkillSlot.skillDef.skillName;
                        for (int i = 0; i < aimMortar.characterBody.skillLocator.allSkills.Length; i++)
                        {
                            GenericSkill mortarSkill = aimMortar.characterBody.skillLocator.allSkills[i];
                            if (activatorSkill == mortarSkill.skillDef.skillName)
                            {
                                switch (aimMortar.characterBody.skillLocator.FindSkillSlot(mortarSkill))
                                {
                                    case SkillSlot.Primary:
                                        return aimMortar.inputBank.skill1;
                                    case SkillSlot.Secondary:
                                        return aimMortar.inputBank.skill2;
                                    case SkillSlot.Utility:
                                        return aimMortar.inputBank.skill3;
                                    case SkillSlot.Special:
                                        return aimMortar.inputBank.skill4;
                                }
                            }
                        }
                        return aimMortar.inputBank.skill2;
                    });
                }
            };
        }
    }
}
