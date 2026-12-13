using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Armors.Vanity
{
	[AutoloadEquip(EquipType.Head)]
	public class GoblinBomberCap : ModItem
	{
		public override void SetDefaults() {
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
			Item.vanity = true;
		}
	}
}