using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Weapons
{
    public class SkullBow : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 32;
            Item.scale = 0.8f;

            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 2);

            Item.DefaultToBow(17, 11f, false);


            Item.damage = 28;
            Item.knockBack = 5f;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(10f, -4.5f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WoodenBow)
                .AddIngredient(ItemID.Bone, 25)
                .AddTile(TileID.WorkBenches)
                .Register();
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (type == ProjectileID.BoneArrowFromMerchant)
            {
                type = ProjectileID.BoneArrow;
            }
        }
    }
}
