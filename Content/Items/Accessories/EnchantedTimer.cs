using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Accessories
{
	public class EnchantedTimer : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<EnchantedTimerPlayer>().hasEnchantedTimer = true;
		}
	}

	public class EnchantedTimerPlayer : ModPlayer
	{
		public const float MaxCharge = 111f;
		public const int WindowTicks = 15;

		public bool hasEnchantedTimer;
		public float charge;
		public int critWindow;
		private bool wasUsingItem;

		public override void ResetEffects() {
			hasEnchantedTimer = false;
		}

		public override void UpdateDead() {
			charge = 0f;
			critWindow = 0;
		}

		public override void PostUpdateEquips() {
			if (!hasEnchantedTimer) {
				charge = 0f;
				critWindow = 0;
				wasUsingItem = false;
				return;
			}

			bool usingItem = Player.itemAnimation > 0;
			bool moving = Player.velocity.LengthSquared() > 0.01f;

			if (critWindow > 0) {
				critWindow--;
				wasUsingItem = usingItem;
				return;
			}

			float rate = 1f;
			if (moving && usingItem) rate = 1f / 3f;
			else if (moving || usingItem) rate = 0.5f;

			if (charge < MaxCharge) {
				charge += rate;
				if (charge > MaxCharge) charge = MaxCharge;
			}

			bool attackJustStarted = usingItem && !wasUsingItem && Player.HeldItem.damage > 0;
			if (charge >= MaxCharge && attackJustStarted) {
				critWindow = WindowTicks;
				charge = 0f;
			}

			wasUsingItem = usingItem;
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
			if (critWindow > 0)
				modifiers.SetCrit();
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (critWindow > 0)
				modifiers.SetCrit();
		}
	}
}