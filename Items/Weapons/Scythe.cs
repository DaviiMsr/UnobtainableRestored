using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class Scythe : ModItem
	{
		public override void SetDefaults() {
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 25;
			Item.useTime = 25;
            Item.UseSound = SoundID.Item1;

            Item.autoReuse = true;
            Item.useTurn = false;

            Item.damage = 39;
			Item.knockBack = 6f;
            Item.DamageType = DamageClass.Melee;
			
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 2, silver : 7);

			Item.noMelee = false;

            Item.shoot = ModContent.ProjectileType<ScytheProjectile>();;
            Item.shootSpeed = 8f;
		}

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Main.rand.NextBool(4))
            {
                return true;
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
                    DustID.Granite,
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
                int healAmount = Main.rand.Next(20, 35);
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
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.DemoniteBar, 10)
                .AddIngredient(ItemID.Bone, 10)
                .AddTile(TileID.DemonAltar)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.Sickle)
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddIngredient(ItemID.Bone, 10)
                .AddTile(TileID.DemonAltar)
                .Register();
		}
	}
}