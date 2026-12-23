using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Consumables
{
	public class LesserRestorationPotion : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 30;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 26;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item3;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;

			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(silver: 4);
			Item.healLife = 50;
			Item.healMana = 50;
			Item.potion = true;
		}

        public override bool ApplyPotionDelay(Player player, int potionDelay)
        {
            int customDelay = (int)player.PotionDelayModifier.ApplyTo(2400);

            player.potionDelay = customDelay;
            player.AddBuff(BuffID.PotionSickness, customDelay);

            return false;
        }
		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LesserHealingPotion)
				.AddIngredient(ItemID.LesserManaPotion)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}
}
