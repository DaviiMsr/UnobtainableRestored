using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using UnobtainableRestored.Content.Projectiles;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class PhasicWarpEjector : ModItem
	{
        public override void SetDefaults()
        {
            Item.damage = 58;
            Item.knockBack = 6f;
            Item.mana = 6;
            Item.DamageType = DamageClass.Magic;

            Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 11);

            Item.useTime = 17;
            Item.useAnimation = 17;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.UseSound = SoundID.Item115;

			Item.autoReuse = true;

            Item.shoot = ModContent.ProjectileType<PhasicWarpDiscProjectile>();
            Item.shootSpeed = 12f;

            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int numberProjectiles = Main.rand.Next(3, 7);

            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 newVelocity = velocity.RotatedByRandom(MathHelper.ToRadians(15));
                newVelocity *= 1f - Main.rand.NextFloat(0.2f);
                Projectile.NewProjectile(source, position, newVelocity, type, damage, knockback, player.whoAmI);
            }

            return false;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-2f, -2f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MartianConduitPlating, 10)
                .AddIngredient(ItemID.ChargedBlasterCannon)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
	}
}
