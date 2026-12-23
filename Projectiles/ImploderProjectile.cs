using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Projectiles
{
	public class ImploderProjectile : ModProjectile
	{
		private static readonly Vector2[] ArcPoints = {
			new Vector2(-40f, 6f),
			new Vector2(-28f, -9f),
			new Vector2(0f, -15f),
			new Vector2(28f, -9f),
			new Vector2(40f, 6f)
		};

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 75;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;

			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			Projectile.scale += 0.02f;

			if (Projectile.timeLeft < 20) {
				Projectile.alpha += 12;
				if (Projectile.alpha > 255) {
					Projectile.alpha = 255;
				}
			}

			if (Main.rand.NextBool(2)) {
				Dust dust = Dust.NewDustDirect(
					Projectile.position,
					Projectile.width,
					Projectile.height,
					DustID.GemDiamond,
					0f,
					0f,
					100,
					default,
					1.1f
				);
				dust.noGravity = true;
				dust.velocity *= 0.2f;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float lineWidth = 16f * Projectile.scale;
			float collisionPoint = 0f;

			for (int i = 0; i < ArcPoints.Length - 1; i++) {
				Vector2 start = Projectile.Center + (ArcPoints[i] * Projectile.scale).RotatedBy(Projectile.rotation);
				Vector2 end = Projectile.Center + (ArcPoints[i + 1] * Projectile.scale).RotatedBy(Projectile.rotation);

				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, lineWidth, ref collisionPoint)) {
					return true;
				}
			}

			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Confused, 90);
			target.AddBuff(ModContent.BuffType<Buffs.StunnedDebuff>(), 60);

			TriggerImplosion(target, damageDone);
		}

		private void TriggerImplosion(NPC primaryTarget, int baseDamage) {
			Vector2 center = primaryTarget.Center;
			float pullRadius = 240f;
			int implosionDamage = (int)(baseDamage * 0.45f);


			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (npc.active && !npc.friendly && !npc.dontTakeDamage && npc.whoAmI != primaryTarget.whoAmI) {
					float distance = Vector2.Distance(npc.Center, center);
					if (distance < pullRadius && distance > 8f) {
						if (!npc.boss && npc.knockBackResist > 0f) {
							Vector2 pullDirection = Vector2.Normalize(center - npc.Center);
							npc.velocity += pullDirection * 9f * npc.knockBackResist;
						}

						if (Main.netMode != NetmodeID.MultiplayerClient) {
							npc.SimpleStrikeNPC(implosionDamage, 0, false, 0f, DamageClass.Ranged, true, Main.player[Projectile.owner].luck);
						}
					}
				}
			}

			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.45f, Volume = 0.65f }, center);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			Vector2 drawOrigin = texture.Size() * 0.5f;
			Vector2 drawPos = Projectile.Center - Main.screenPosition;
			Color drawColor = Projectile.GetAlpha(Color.White);

			Main.EntitySpriteDraw(
				texture,
				drawPos,
				null,
				drawColor,
				Projectile.rotation,
				drawOrigin,
				Projectile.scale,
				SpriteEffects.None,
				0
			);

			return false;
		}
	}
}