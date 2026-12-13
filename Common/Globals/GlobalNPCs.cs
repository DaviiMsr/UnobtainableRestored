using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Items.Weapons;
using UnobtainableRestored.Content.Items.Accessories;
using UnobtainableRestored.Content.Items.Consumables;
using UnobtainableRestored.Content.Items.Armors.Vanity;

namespace UnobtainableRestored.Common.Globals.GlobalNPCs.cs
{
    public class TonGlobalNPC : GlobalNPC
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
                
        }
    }
}
