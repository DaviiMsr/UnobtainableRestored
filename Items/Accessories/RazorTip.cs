using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Accessories
{
	public class RazorTip : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetCritChance(DamageClass.Ranged) += 8f;
			player.arrowDamage.Flat += 1f;
		}


		// a changer plus tard
		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.WoodenArrow, 10)
				.AddIngredient(ItemID.DemoniteBar, 3)
				.AddIngredient(ItemID.Stinger, 1)
				.AddTile(TileID.Anvils)
				.Register();

			CreateRecipe()
				.AddIngredient(ItemID.WoodenArrow, 10)
				.AddIngredient(ItemID.CrimtaneBar, 3)
				.AddIngredient(ItemID.Stinger, 1)
				.AddTile(TileID.Anvils)
				.Register();
		}

	}
}