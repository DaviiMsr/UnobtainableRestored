using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles;

namespace UnobtainableRestored.Content.Items.Tools 
{
	public class SolarFlareChainsaw : ModItem {

		public override void SetStaticDefaults()
		{
			ItemID.Sets.IsChainsaw[Type] = true;
		}

		public override void SetDefaults() {
			Item.damage = 80;
			Item.knockBack = 4;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			 // ignores melee speed bonuses. There's no need for drill animations to play faster, nor drills to dig faster with melee speed.
			Item.width = 20;
			Item.height = 12;

			// IsDrill/IsChainsaw effects must be applied manually, so 60% or 0.6 times the time of the corresponding pickaxe. In this case, 60% of 7 is 4 and 60% of 25 is 15.
			// If you decide to copy values from vanilla drills or chainsaws, you should multiply each one by 0.6 to get the expected behavior.

			Item.useTime = 4;
			Item.useAnimation = 15;
			Item.useStyle = ItemUseStyleID.Shoot;


			Item.value = Item.sellPrice(gold: 6);

			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item23;
			Item.shoot = ModContent.ProjectileType<SolarFlareChainsawProjectile>(); // Create the drill projectile
			Item.shootSpeed = 48f; // Adjusts how far away from the player to hold the projectile
			Item.noMelee = true; // Turns off damage from the item itself, as we have a projectile
			Item.noUseGraphic = true; // Stops the item from drawing in your hands, for the aforementioned reason
			Item.channel = true; // Important as the projectile checks if the player channels

			Item.tileBoost = 3;

			Item.axe = 35;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 8)
				.AddIngredient(ItemID.FragmentSolar, 12)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
