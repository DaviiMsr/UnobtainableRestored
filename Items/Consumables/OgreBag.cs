using UnobtainableRestored.Content.Items.Armors.Vanity;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Consumables
{
	public class OgreBag : ModItem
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
			itemLoot.Add(ItemDropRule.Coins(Item.buyPrice(gold: 25), withRandomBonus: true));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.DefenderMedal, 1, 15, 15));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<FakeOgreMask>(), 10));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(2,
				ItemID.HuntressBuckler,
				ItemID.MonkBelt
			));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ItemID.BookStaff,
				ItemID.DD2PhoenixBow,
				ItemID.DD2SquireDemonSword,
				ItemID.MonkStaffT1,
				ItemID.MonkStaffT2
			));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.WarTable, 2));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.WarTableBanner, 2, 4, 4));
			itemLoot.Add(ItemDropRule.Common(ItemID.DD2PetGhost, 4));
			itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemID.BossMaskOgre, 7));
			itemLoot.Add(ItemDropRule.Common(ItemID.BossTrophyOgre, 10));
			LeadingConditionRule masterRule = new LeadingConditionRule(new Conditions.IsMasterMode());

			masterRule.OnSuccess(ItemDropRule.Common(ItemID.OgreMasterTrophy, 1));

			masterRule.OnSuccess(ItemDropRule.Common(ItemID.DD2OgrePetItem, 4));

			itemLoot.Add(masterRule);
		}
	}
}
