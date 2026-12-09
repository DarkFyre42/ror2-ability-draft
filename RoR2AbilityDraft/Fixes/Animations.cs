using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using EntityStates.Toolbot;
using EntityStates.Treebot.Weapon;
using Paths = AbilityDraft.Utils.Paths;
using SkillDef = RoR2.Skills.SkillDef;

namespace AbilityDraft.Fixes
{
    public class Animations
    {
        internal static void Perform()
        {
            // Fixes Powertool animation
            On.EntityStates.Toolbot.ToolbotDualWield.OnEnter += (orig, self) =>
            {
                orig(self);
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
