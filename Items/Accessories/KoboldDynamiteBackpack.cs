using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Accessories
{
	[AutoloadEquip(EquipType.Back)]

	public class KoboldDynamiteBackpack : ModItem
	{
		public override void SetDefaults() {
			Item.value = Item.buyPrice(10);
			Item.rare = ItemRarityID.Orange;
			Item.accessory = true;
			Item.defense = 2;

		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<KoboldBackpackPlayer>().hasDynamiteBackpack = true;
		}
	}
}