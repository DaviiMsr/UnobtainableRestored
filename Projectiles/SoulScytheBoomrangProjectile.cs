using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Projectiles
{
	public class SoulScytheBoomrangProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 92;
			Projectile.height = 78;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 600;
			Projectile.tileCollide = false;

			Projectile.aiStyle = 0;

			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
		}

		public override void AI()
		{
			Player player = Main.player[Projectile.owner];

			Projectile.rotation += 0.45f * Projectile.direction;

			if (Main.rand.NextBool(2))
			{
				int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 100, default, 1f);
				Main.dust[dust].noGravity = true;
			}

			int maxOutTime = 38;
			float returnSpeed = 28f;

			if (Projectile.ai[0] == 0f)
			{
				Projectile.ai[1]++;
				if (Projectile.ai[1] >= maxOutTime)
				{
					Projectile.ai[0] = 1f;
					Projectile.netUpdate = true;
				}
			}
			else
			{
				if (!player.active || player.dead)
				{
					Projectile.Kill();
					return;
				}

				Vector2 directionToPlayer = player.Center - Projectile.Center;
				float distance = directionToPlayer.Length();

				if (distance < 32f)
				{
					Projectile.Kill();
					return;
				}

				directionToPlayer.Normalize();
				directionToPlayer *= returnSpeed;

				Projectile.velocity = Vector2.Lerp(Projectile.velocity, directionToPlayer, 0.12f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.ShadowFlame, 300);
			
			Player owner = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer && target.lifeMax > 5 && !target.immortal && !owner.moonLeech)
            {
                int healAmount = Main.rand.Next(35, 70);
                owner.statLife = Math.Min(owner.statLife + healAmount, owner.statLifeMax2);
                owner.HealEffect(healAmount);
            }
		}
	}
}
