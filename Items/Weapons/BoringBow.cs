using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles; 

namespace UnobtainableRestored.Content.Items.Weapons
{
    public class BoringBow : ModItem
    {

        public override void SetDefaults()
        {
            Item.DefaultToBow(22, 12f, false);
            Item.damage = 84;
            Item.knockBack = 3f;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 14);
        }


        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            List<int> projectilesATirer = new List<int>
            {
                ModContent.ProjectileType<BoringArrowProjectile>(),
                ModContent.ProjectileType<BoringArrowProjectile>(),
                ModContent.ProjectileType<BoringSharkProjectile>(),
                ModContent.ProjectileType<BoringSharkProjectile>(),
                ModContent.ProjectileType<BoringLaserProjectile>(),
                ModContent.ProjectileType<BoringLaserProjectile>()
            };

            for (int i = projectilesATirer.Count - 1; i > 0; i--)
            {
                int j = Main.rand.Next(i + 1);
                (projectilesATirer[i], projectilesATirer[j]) = (projectilesATirer[j], projectilesATirer[i]);
            }

            float espacement = 6f;
            Vector2 perpendiculaire = Vector2.Normalize(velocity).RotatedBy(MathHelper.PiOver2);

            for (int i = 0; i < projectilesATirer.Count; i++)
            {
                float decalageIndex = i - (projectilesATirer.Count - 1) / 2f;
                Vector2 positionParallele = position + perpendiculaire * (decalageIndex * espacement);
                Projectile.NewProjectile(source, positionParallele, velocity, projectilesATirer[i], damage, knockback, player.whoAmI);
            }

            return false;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(7.5f, -2.5f);
        }

		public override void AddRecipes()
		{
			CreateRecipe()
                .AddIngredient(ItemID.DaedalusStormbow)
                .AddIngredient(ItemID.Coral, 15)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient(ItemID.SoulofFlight, 5)
                .AddIngredient(319, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
		}
        
    }
}
