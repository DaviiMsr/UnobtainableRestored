using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Items.Weapons;
using UnobtainableRestored.Content.Items.Accessories;
using UnobtainableRestored.Content.Items.Consumables;
using UnobtainableRestored.Content.Items.Armors.Vanity;

namespace UnobtainableRestored.Common.Globals
{
	public class StunnedGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool isStunned;

		public override void ResetEffects(NPC npc) {
			isStunned = false;
		}

		public override bool PreAI(NPC npc) {
			if (isStunned && !npc.boss && npc.knockBackResist > 0f) {
				npc.velocity.X *= 0.8f;
				if (npc.noGravity) {
					npc.velocity.Y *= 0.8f;
				}

				if (Main.rand.NextBool(6)) {
					Dust d = Dust.NewDustDirect(
						npc.TopLeft - new Vector2(0, 10),
						npc.width,
						8,
						DustID.YellowStarDust,
						0f,
						0f,
						100,
						default,
						0.9f
					);
					d.noGravity = true;
					d.velocity *= 0.3f;
				}

				return false;
			}

			return true;
		}
	}

    public class CustomDrop : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            //enchanted timer
            if (npc.type == NPCID.BigMimicHallow)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EnchantedTimer>(), 5));
            }

            //goblin mask
            if (npc.type == NPCID.DD2GoblinT1 || npc.type == NPCID.DD2GoblinT2 || npc.type == NPCID.DD2GoblinT3)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GoblinMask>(), 10));
            }

            //bomber cap
            if (npc.type == NPCID.DD2GoblinBomberT1 || npc.type == NPCID.DD2GoblinBomberT2 || npc.type == NPCID.DD2GoblinBomberT3)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GoblinBomberCap>(), 10));
            }

            //javelin
            if (npc.type == NPCID.DD2JavelinstT1 || npc.type == NPCID.DD2JavelinstT2 || npc.type == NPCID.DD2JavelinstT3)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EtherianJavelin>(), 5, 10, 25));
            }

            //koboldbakcpack
            if (npc.type == NPCID.DD2KoboldWalkerT2 || npc.type == NPCID.DD2KoboldWalkerT3)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<KoboldDynamiteBackpack>(), 10));
            }

            //cultist tbag
            if (npc.type == NPCID.CultistBoss)
            {
                npcLoot.RemoveWhere(rule => true);

                npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<LunaticCultistBag>()));

                LeadingConditionRule notExpertRule = new LeadingConditionRule(new Conditions.NotExpert());

                notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.LunarCraftingStation, 1));
                notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.GreaterHealingPotion, 1, 5, 15));
                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.BossMaskCultist, 7)); 
                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.AncientCultistTrophy, 10));

                npcLoot.Add(notExpertRule);
            }

            //ogre tbag
            if (npc.type == NPCID.DD2OgreT2 || npc.type == NPCID.DD2OgreT3)
            {
                npcLoot.RemoveWhere(rule => true);

                npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<OgreBag>()));

                LeadingConditionRule notExpertRule = new LeadingConditionRule(new Conditions.NotExpert());

                notExpertRule.OnSuccess(ItemDropRule.Coins(Item.buyPrice(gold: 15), withRandomBonus: true));
                notExpertRule.OnSuccess(ItemDropRule.OneFromOptionsNotScalingWithLuck(2,
                    ItemID.HuntressBuckler,
                    ItemID.MonkBelt
                ));

                notExpertRule.OnSuccess(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
                    ItemID.BookStaff,
                    ItemID.DD2PhoenixBow,
                    ItemID.DD2SquireDemonSword,
                    ItemID.MonkStaffT1,
                    ItemID.MonkStaffT2
                )); 

                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.WarTable, 4));
                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.WarTableBanner, 2, 4, 4));
                notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.DD2PetGhost, 4));
                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.BossMaskOgre, 7));
                notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.BossTrophyOgre, 10));
                notExpertRule.OnSuccess(ItemDropRule.MasterModeCommonDrop(ItemID.OgreMasterTrophy));
                notExpertRule.OnSuccess(ItemDropRule.MasterModeDropOnAllPlayers(ItemID.DD2OgrePetItem, 4));


                npcLoot.Add(notExpertRule);
            }

            //dark mage tbag
            if (npc.type == NPCID.DD2DarkMageT1 || npc.type == NPCID.DD2DarkMageT3)
            {
                npcLoot.RemoveWhere(rule => true);

                npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<DarkMageBag>()));

                LeadingConditionRule notExpertRule = new LeadingConditionRule(new Conditions.NotExpert());

                notExpertRule.OnSuccess(ItemDropRule.Coins(Item.buyPrice(gold: 9), withRandomBonus: true));
                notExpertRule.OnSuccess(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
                    ItemID.SquireShield,
                    ItemID.ApprenticeScarf
                ));

                notExpertRule.OnSuccess(ItemDropRule.OneFromOptionsNotScalingWithLuck(6,
                    ItemID.DD2PetDragon,
                    ItemID.DD2PetGato
                )); 

                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.WarTable, 4));
                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.WarTableBanner, 4, 4, 4));
                notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemID.BossMaskDarkMage, 14));
                notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.BossTrophyDarkmage, 10));

                npcLoot.Add(notExpertRule);

            }

            // the impolder 0.8% drop chance from : Martian Drone, Tesla Turret and Martian Walker
            if (npc.type == NPCID.MartianDrone || npc.type == NPCID.MartianTurret || npc.type == NPCID.MartianWalker)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TheImploder>(), 120)); 
            }

            // true zapinator : 1.25% drop chance from plantera
            if (npc.type == NPCID.Plantera)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TrueZapinator>(), 80));
            }
                
        }
    }
}