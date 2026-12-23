using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace UnobtainableRestored.Content.Items.Weapons
{
    public class TheFirstFractal : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.knockBack = 6.5f;
            Item.DamageType = DamageClass.Melee;
            Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 20);
            Item.useTime = 5;
            Item.useAnimation = 5;
            Item.scale = 0f;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<FirstFractalProjectile>();;
            Item.shootSpeed = 12f;

            Item.attackSpeedOnlyAffectsWeaponAnimation = true;

        }


        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            Vector2 target = Main.MouseWorld;

            float spawnDistance = 450f;
            Vector2 directionFromCursor = (player.Center - target).SafeNormalize(Vector2.UnitX);
            
            directionFromCursor = directionFromCursor.RotatedByRandom(MathHelper.ToRadians(360));

            Vector2 spawnPosition = target + directionFromCursor * spawnDistance;

            float speed = velocity.Length();
            Vector2 newVelocity = (target - spawnPosition).SafeNormalize(Vector2.UnitX) * speed;

            Projectile.NewProjectile(source, spawnPosition, newVelocity, type, damage, knockback, player.whoAmI);

            return false;
        }

        

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.TrueNightsEdge)
                .AddIngredient(ItemID.TrueExcalibur)
                .AddIngredient(ItemID.Starfury)
                .AddIngredient(ItemID.EnchantedSword)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient(ItemID.FallenStar, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }

    }
}
