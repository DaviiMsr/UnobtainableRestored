using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Buffs
{
    public class ZapSporedDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<SporedGlobalNPC>().hasSpored = true;
        }
    }

    public class SporedGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool hasSpored;

        public override void ResetEffects(NPC npc)
        {
            hasSpored = false;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (hasSpored)
            {
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }

                npc.lifeRegen -= 180; // 90 dps

                if (damage < 18)
                {
                    damage = 18;
                }
            }
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (hasSpored && Main.rand.NextBool(4))
            {
                int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.JungleSpore, 0f, 0f, 100, default, 1.2f);
                Main.dust[dust].noGravity = true;
            }
        }
    }
}
