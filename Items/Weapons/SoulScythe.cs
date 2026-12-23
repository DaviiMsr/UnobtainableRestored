using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class SoulScythe : ModItem
	{
		public override void SetDefaults() {
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 36;
			Item.useTime = 36;
			Item.UseSound = SoundID.Item1;

			Item.autoReuse = true;
			Item.useTurn = false;

			Item.damage = 65;
			Item.knockBack = 8.75f;
			Item.DamageType = DamageClass.Melee;
			Item.ArmorPenetration = 10;

			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);

			Item.noMelee = false;

			Item.shoot = ModContent.ProjectileType<SoulScytheProjectile>();
			Item.shootSpeed = 6f;
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			int boomerangType = ModContent.ProjectileType<SoulScytheBoomrangProjectile>();
			int activeBoomerangs = player.ownedProjectileCounts[boomerangType];
			int maxBoomerangs = 7;

			if (player.altFunctionUse == 2)
			{
				if (activeBoomerangs >= maxBoomerangs)
				{
					return false;
				}

				Item.useAnimation = 13;
				Item.useTime = 13;
				Item.noMelee = true;
				Item.noUseGraphic = true;
				Item.shoot = boomerangType;
				Item.shootSpeed = 23f;
				Item.autoReuse = true;
			}
			else
			{
				if (activeBoomerangs > 0)
				{
					return false;
				}

				Item.useAnimation = 36;
				Item.useTime = 36;
				Item.noMelee = false;
				Item.noUseGraphic = false;
				Item.shoot = ModContent.ProjectileType<SoulScytheProjectile>();
				Item.shootSpeed = 6f;
				Item.autoReuse = true;
			}

			return base.CanUseItem(player);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			if (player.altFunctionUse == 2)
			{
				return true;
			}

			int numberProjectiles = Main.rand.Next(2, 4);
			for (int i = 0; i < numberProjectiles; i++)
			{
				Vector2 newVelocity = velocity.RotatedByRandom(MathHelper.ToRadians(25));
				newVelocity *= Main.rand.NextFloat(0.8f, 1.1f);
				Projectile.NewProjectile(source, position, newVelocity, type, damage, knockback, player.whoAmI);
			}

			return false;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox)
		{
			if (Main.rand.NextBool(2))
			{
				int dustIndex = Dust.NewDust(
					new Vector2(hitbox.X, hitbox.Y),
					hitbox.Width,
					hitbox.Height,
					DustID.Shadowflame,
					player.velocity.X * 0.2f,
					player.velocity.Y * 0.2f,
					100,
					default, 
					0.8f
				);
				Main.dust[dustIndex].noGravity = true;
			}
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.ShadowFlame, 300);
			if (player.whoAmI == Main.myPlayer && target.lifeMax > 5 && !target.immortal && !player.moonLeech)
			{
				int healAmount = Main.rand.Next(35, 70);
				player.statLife = Math.Min(player.statLife + healAmount, player.statLifeMax2);
				player.HealEffect(healAmount);
			}
		}

		public override void UseStyle(Player player, Rectangle heldItemFrame)
		{
			if (player.whoAmI == Main.myPlayer && player.ItemAnimationJustStarted)
			{
				int aimDirection = Main.MouseWorld.X >= player.Center.X ? 1 : -1;
				player.ChangeDir(aimDirection);
			}
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Sickle)
				.AddIngredient(ItemID.SoulofNight, 10)
				.AddIngredient(ItemID.SoulofLight, 10)
				.AddIngredient(ItemID.SoulofFlight, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
