using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Items.Consumables;

namespace UnobtainableRestored.Common.Systems
{
    public class CustomRecipes : ModSystem
    {
        public override void AddRecipes()
        {
            Recipe.Create(3003,25) // bone arrow recipe =
                .AddIngredient(40, 25) // 25 arrows +
                .AddIngredient(154,1) // 1 bones
                .AddTile(TileID.WorkBenches)
                .Register();

            Recipe.Create(4011, 1) // apple pie recipe =
                .AddIngredient<ApplePieSlice>(4) // 4 apple pie slices
                .AddTile(TileID.CookingPots)
                .Register();
        }
    }
}
