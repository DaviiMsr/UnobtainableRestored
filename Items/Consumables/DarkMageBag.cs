using UnobtainableRestored.Content.Items.Armors.Vanity;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Consumables
{
	public class DarkMageBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Yellow;
			Item.expert = true;
		}

		public override bool CanRightClick() {
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Coins(Item.buyPrice(gold: 15), withRandomBonus: true));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.DefenderMedal, 1, 10, 15));

			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ItemID.SquireShield,
				ItemID.ApprenticeScarf
			));

			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.WarTable, 4));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.WarTableBanner, 4, 4, 4));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(6,
				ItemID.DD2PetDragon,
				ItemID.DD2PetGato
			));

			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.BossMaskDarkMage, 14));
			itemLoot.Add(ItemDropRule.Common(ItemID.BossTrophyDarkmage, 10));

			LeadingConditionRule masterRule = new LeadingConditionRule(new Conditions.IsMasterMode());

			masterRule.OnSuccess(ItemDropRule.Common(ItemID.DarkMageMasterTrophy, 1));

			masterRule.OnSuccess(ItemDropRule.Common(ItemID.DarkMageBookMountItem, 4));

			itemLoot.Add(masterRule);
		}
	}
}
