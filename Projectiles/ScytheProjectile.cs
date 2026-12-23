using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Projectiles
{
    public class ScytheProjectile : ModProjectile
    {
        private bool hasSlashed = false;

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.rotation += 0.15f * Projectile.direction;
            if (Main.rand.NextBool(2))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Granite, 0f, 0f, 100, default, 1.2f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0.2f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

            if (Projectile.velocity.Length() > 0.1f)
            {
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 6f;
            }
            Projectile.rotation += MathHelper.PiOver2 * Projectile.direction;

            SoundEngine.PlaySound(SoundID.Item71, Projectile.position);
            for (int i = 0; i < 14; i++)
            {
                int dust = Dust.NewDust(target.position, target.width, target.height, DustID.Granite, 0f, 0f, 100, default, 1.5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 1.6f;
            }

            target.AddBuff(BuffID.ShadowFlame, 300);
            Player owner = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer && target.lifeMax > 5 && !target.immortal && !owner.moonLeech)
            {
                int healAmount = Main.rand.Next(20, 35);
                owner.statLife = Math.Min(owner.statLife + healAmount, owner.statLifeMax2);
                owner.HealEffect(healAmount);
            }
        }
    }
}
