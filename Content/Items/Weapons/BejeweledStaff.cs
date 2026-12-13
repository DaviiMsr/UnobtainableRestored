using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class BejeweledStaff : ModItem
	{
		private const int ProjectileCount = 3;
		private const float SlotSpacingDegrees = 4.5f;  
		private const float JitterDegrees = 6f;         
		private const float MinSpeedMult = 0.85f;       
		private const float MaxSpeedMult = 1.15f;

		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<DiamondBoltProjectile>(), 6f, 22, 15);
			Item.SetWeaponValues(27, 6f);
			Item.UseSound = SoundID.Item43;
			Item.autoReuse = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int gem = Main.rand.Next(DiamondBoltProjectile.GemCount);

			for (int i = 0; i < ProjectileCount; i++) {
				float slot = (i - (ProjectileCount - 1) / 2f) * MathHelper.ToRadians(SlotSpacingDegrees);
				float jitter = Main.rand.NextFloat(-1f, 1f) * MathHelper.ToRadians(JitterDegrees);
				float speedMult = Main.rand.NextFloat(MinSpeedMult, MaxSpeedMult);

				Vector2 boltVelocity = velocity.RotatedBy(slot + jitter) * speedMult;
				Projectile.NewProjectile(source, position, boltVelocity, type, damage, knockback,
					player.whoAmI, ai0: 0f, ai1: gem);
			}
			return false;
		}
		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.AmethystStaff)
				.AddIngredient(ItemID.TopazStaff)
				.AddIngredient(ItemID.SapphireStaff)
				.AddIngredient(ItemID.EmeraldStaff)
				.AddIngredient(ItemID.AmberStaff)
				.AddIngredient(ItemID.RubyStaff)
				.AddIngredient(ItemID.DiamondStaff)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
		
	}
}