using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Projectiles
{

	public class DiamondBoltProjectile : ModProjectile
	{

		private const int ExtraUpdates = 3;
		private const int UpdatesPerTick = ExtraUpdates + 1;

		private const float HomingRange = 62.5f * 16f;
		private const float RicochetHomingRange = 150f * 16f;
		private const float HomingStrength = 0.045f;
		private const float SpeedDecay = 0.995f;
		private const float LowSpeed = 2f;
		private const float ReHomeSpeed = 5f;
		private const float RicochetSpeedKeep = 0.8f;
		private const int ExplosionSize = 10 * 16;


		private const int TrailLength = 45;
		private const float TrailWidth = 3f;
		private const float HeadScale = 0.75f;

		
		// Liste 1
		public static readonly int[] GemDusts = {
			DustID.GemAmethyst, DustID.GemTopaz, DustID.GemSapphire, DustID.GemEmerald,
			DustID.GemRuby, DustID.GemDiamond, DustID.GemAmber
		};

		// Liste 2
		public static readonly Color[] GemColors = {
			new Color(200, 90, 255),
			new Color(255, 210, 60),
			new Color(70, 130, 255),
			new Color(60, 255, 140),
			new Color(255, 60, 90),
			new Color(230, 240, 255),
			new Color(255, 140, 40),
		};

		public static int GemCount => GemColors.Length;

		private float spinSpeed;
		private bool spinInitialized;

		private int Gem => Utils.Clamp((int)Projectile.ai[1], 0, GemCount - 1);

		private bool HasRicocheted {
			get => Projectile.ai[2] == 1f;
			set => Projectile.ai[2] = value ? 1f : 0f;
		}

		private bool UsedReHome {
			get => Projectile.localAI[0] == 1f;
			set => Projectile.localAI[0] = value ? 1f : 0f;
		}

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = TrailLength;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 70;
			Projectile.height = 70;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 3;
			Projectile.ArmorPenetration = 4;
			Projectile.extraUpdates = ExtraUpdates;
			Projectile.timeLeft = 90 * UpdatesPerTick;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;

			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			if (!spinInitialized) {
				spinInitialized = true;
				spinSpeed = Main.rand.NextFloat(0.08f, 0.35f) * Main.rand.NextFromList(-1f, 1f) / UpdatesPerTick;
				Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
			}

			Color color = GemColors[Gem];
			Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.5f);

			Projectile.velocity *= SpeedDecay;

			NPC target = GetTarget();
			if (target != null) {
				float speed = Projectile.velocity.Length();
				Vector2 toTarget = Projectile.DirectionTo(target.Center);

				if (speed < LowSpeed && !UsedReHome) {
					UsedReHome = true;
					Projectile.velocity = toTarget * ReHomeSpeed;
				}
				else {
					Vector2 newDir = Vector2.Lerp(Projectile.velocity.SafeNormalize(toTarget), toTarget, HomingStrength);
					Projectile.velocity = newDir.SafeNormalize(toTarget) * speed;
				}
			}


			Projectile.rotation += spinSpeed;

			if (Main.rand.NextBool(8)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, GemDusts[Gem], Projectile.velocity * 0.05f, 100, default, 0.8f);
				d.noGravity = true;
			}
		}

		private NPC GetTarget() {
			float range = HasRicocheted ? RicochetHomingRange : HomingRange;

			int current = (int)Projectile.ai[0] - 1;
			if (current >= 0 && current < Main.maxNPCs && IsValidTarget(Main.npc[current], range)) {
				return Main.npc[current];
			}

			Projectile.ai[0] = 0f;
			NPC best = null;
			float bestDist = range;

			foreach (NPC npc in Main.ActiveNPCs) {
				float dist = Vector2.Distance(npc.Center, Projectile.Center);
				if (dist < bestDist && IsValidTarget(npc, range)) {
					best = npc;
					bestDist = dist;
				}
			}

			if (best != null) {
				Projectile.ai[0] = best.whoAmI + 1;
			}
			return best;
		}

		private bool IsValidTarget(NPC npc, float range) {
			return npc.CanBeChasedBy(Projectile)
				&& Projectile.localNPCImmunity[npc.whoAmI] == 0
				&& Vector2.Distance(npc.Center, Projectile.Center) < range
				&& Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1);
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			width = 16;
			height = 16;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.penetrate--;
			if (Projectile.penetrate <= 0) {
				return true;
			}

			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y;
			}
			Projectile.velocity *= RicochetSpeedKeep;

			HasRicocheted = true;
			UsedReHome = false;
			Projectile.ai[0] = 0f;
			Projectile.netUpdate = true;

			SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
			return false;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);

			int dust = GemDusts[Gem];
			for (int i = 0; i < 30; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, dust, Main.rand.NextVector2Circular(7f, 7f), 100, default, 1.6f);
				d.noGravity = true;
			}

			if (Projectile.owner == Main.myPlayer) {
				Projectile.Resize(ExplosionSize, ExplosionSize);
				Projectile.penetrate = -1;
				Projectile.maxPenetrate = -1;
				for (int i = 0; i < Projectile.localNPCImmunity.Length; i++) {
					Projectile.localNPCImmunity[i] = 0;
				}
				Projectile.Damage();
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color gem = GemColors[Gem] with { A = 0 };   
			Color core = Color.White with { A = 0 };


			Vector2 previous = Projectile.Center;
			int length = Projectile.oldPos.Length;
			for (int i = 0; i < length; i++) {
				if (Projectile.oldPos[i] == Vector2.Zero) {
					break;
				}
				Vector2 point = Projectile.oldPos[i] + Projectile.Size / 2f;
				float fade = 1f - i / (float)length;         
				float width = TrailWidth * fade;

				DrawSegment(previous, point, gem * fade, width + 1.5f);
				DrawSegment(previous, point, core * fade * 0.8f, width * 0.45f);
				previous = point;
			}

			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 origin = tex.Size() / 2f;
			Vector2 center = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(tex, center, null, gem, Projectile.rotation, origin, Projectile.scale * HeadScale * 1.3f, SpriteEffects.None);
			Main.EntitySpriteDraw(tex, center, null, core, Projectile.rotation, origin, Projectile.scale * HeadScale * 0.7f, SpriteEffects.None);

			return false;
		}

		private static void DrawSegment(Vector2 start, Vector2 end, Color color, float width) {
			Vector2 diff = end - start;
			float length = diff.Length();
			if (length < 0.01f || width < 0.1f) {
				return;
			}

			Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, start - Main.screenPosition, new Rectangle(0, 0, 1, 1), color,
				diff.ToRotation(), new Vector2(0f, 0.5f), new Vector2(length + 1f, width), SpriteEffects.None);
		}
	}
}