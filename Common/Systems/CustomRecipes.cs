using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Common.Systems
{
    public class CustomRecipes : ModSystem
    {
        public override void AddRecipes()
        {
            Recipe.Create(3003,25)
                .AddIngredient(40, 25)
                .AddIngredient(154,1)
                .AddTile(TileID.WorkBenches)
                .Register();

            //autre a en rajouter ptet apres
        }
    }
}
