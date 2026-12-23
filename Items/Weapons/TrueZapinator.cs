using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Buffs;

namespace UnobtainableRestored.Content.Items.Weapons
{
    public class TrueZapinator : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 18;

            Item.DamageType = DamageClass.Magic;
            Item.damage = 145;
            Item.knockBack = 3f;
            Item.crit = 10;
            Item.mana = 4;
            Item.noMelee = true;
            Item.ArmorPenetration = 15;
            Item.scale = 0.7f;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item12;

            Item.shoot = ProjectileID.GreenLaser;
            Item.shootSpeed = 12f;

            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ZapinatorOrange)
                .AddIngredient(ItemID.SporeSac)
                .AddIngredient(ItemID.FallenStar, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

    public class TrueZapinatorProjectileHandler : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool fromTrueZapinator = false;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is IEntitySource_WithStatsFromItem itemSource && itemSource.Item.type == ModContent.ItemType<TrueZapinator>())
            {
                fromTrueZapinator = true;
                projectile.penetrate = -1;
                projectile.usesLocalNPCImmunity = true;
                projectile.localNPCHitCooldown = 10;
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (fromTrueZapinator)
            {
                target.AddBuff(ModContent.BuffType<ZapSporedDebuff>(), 300);
            }
        }
    }
}
