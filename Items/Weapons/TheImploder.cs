using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class TheImploder : ModItem
	{
		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 24;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 20);

			Item.damage = 430;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 9f;
			Item.ArmorPenetration = 25;
			Item.noMelee = true;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 42;
			Item.useAnimation = 42;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Roar with { Pitch = -0.35f, Volume = 0.8f };

			Item.shoot = ModContent.ProjectileType<ImploderProjectile>();
			Item.shootSpeed = 14f;
		}

		public override Vector2? HoldoutOffset() {
			return new Vector2(-12f, -3f);
		}

		/*
        public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Megaphone, 1)
				.AddIngredient(ItemID.MartianConduitPlating, 15)
				.AddIngredient(ItemID.SoulofMight, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
        */
	}
}
