using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Consumables
{
	public class ApplePieSlice : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 5;

			Main.RegisterItemAnimation(Type, new DrawAnimationVertical(-1, 3) {
				NotActuallyAnimating = true
			});

			ItemID.Sets.FoodParticleColors[Type] = [
				new Color(249, 230, 136),
				new Color(152, 93, 95),
				new Color(174, 192, 192)
			];

			ItemID.Sets.IsFood[Type] = true;
		}

		public override void SetDefaults() {
			Item.DefaultToFood(22, 22, BuffID.WellFed2, 21600);
			Item.value = Item.buyPrice(0, 3);
			Item.rare = ItemRarityID.White;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Apple, 3)
				.AddTile(TileID.CookingPots)
				.Register();
		}
	}
}