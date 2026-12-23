using UnobtainableRestored.Content.Items.Armors.Vanity;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Consumables
{
	public class LunaticCultistBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = false;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = 9999;
			Item.consumable = true;
			Item.rare = ItemRarityID.Yellow;
			Item.expert = true;
		}

		public override bool CanRightClick() {
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot) {
        {
            itemLoot.Add(ItemDropRule.Coins(Item.buyPrice(gold: 50), withRandomBonus: false));

            itemLoot.Add(ItemDropRule.Common(ItemID.LunarCraftingStation, 1));

            itemLoot.Add(ItemDropRule.Common(ItemID.GreaterHealingPotion, 1, 5, 15));

            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.BossMaskCultist, 7));

            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.AncientCultistTrophy, 10));
        }
	}
	}
}