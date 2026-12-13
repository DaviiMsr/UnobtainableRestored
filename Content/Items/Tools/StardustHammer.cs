using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Tools 
{
	public class StardustHammer : ModItem {
		public override void SetDefaults() {
			Item.damage = 110;
            Item.knockBack = 7;			
            Item.DamageType = DamageClass.Melee;

			Item.width = 40;
			Item.height = 40;

			Item.useTime = 15;
			Item.useAnimation = 15;

            Item.useTurn = true; // pour regarder ailleurs si on l'utilise
			Item.useStyle = ItemUseStyleID.Swing;
			

			Item.value = Item.sellPrice(gold: 8);

			Item.rare = ItemRarityID.Red;

			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;

			Item.hammer = 100;
			Item.attackSpeedOnlyAffectsWeaponAnimation = true;

            Item.tileBoost = 4; // bonus
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 6)
				.AddIngredient(ItemID.FragmentStardust, 10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
