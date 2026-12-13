using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Tools 
{
	public class StardustAxe : ModItem {
		public override void SetDefaults() {
			Item.damage = 100;
            Item.knockBack = 6;			
            Item.DamageType = DamageClass.Melee;

			Item.width = 40;
			Item.height = 40;

			Item.useTime = 25;
			Item.useAnimation = 15;

            Item.useTurn = true; // pour regarder ailleurs si on l'utilise
			Item.useStyle = ItemUseStyleID.Swing;
			

 			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Red;

			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;

			Item.axe = 35;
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
