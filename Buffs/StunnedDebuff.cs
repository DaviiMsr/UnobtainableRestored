using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Common.Globals;

namespace UnobtainableRestored.Content.Buffs
{
	public class StunnedDebuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.pvpBuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.LongerExpertDebuff[Type] = false;
		}

		public override void Update(NPC npc, ref int buffIndex) {
			npc.GetGlobalNPC<StunnedGlobalNPC>().isStunned = true;
		}
	}
}
