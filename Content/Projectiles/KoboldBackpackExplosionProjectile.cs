using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Projectiles
{
	public class KoboldBackpackExplosionProjectile : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.Explosive[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.penetrate = -1; 
			Projectile.timeLeft = 2;
			Projectile.tileCollide = false;
			Projectile.alpha = 255;
			Projectile.aiStyle = ProjAIStyleID.Explosive;
			AIType = ProjectileID.Grenade;
		}

		public override void PrepareBombToBlow() {
			Projectile.tileCollide = false;
			Projectile.alpha = 255;
			
			Projectile.Resize(350, 350);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14, Projectile.position);

			for (int i = 0; i < 65; i++) {
				Dust smokeDust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100, Color.OrangeRed, 2.8f);
				smokeDust.velocity *= 2.8f;
			}

			for (int i = 0; i < 90; i++) {
				Dust fireDust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3.8f);
				fireDust.noGravity = true;
				fireDust.velocity *= 6.5f;
				
				Dust redFireDust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CrimsonTorch, 0f, 0f, 100, default, 2.5f);
				redFireDust.velocity *= 3.5f;
			}

			for (int i = 0; i < 25; i++) {
				Dust bigCloud = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 80, new Color(255, 80, 20), 4.5f);
				bigCloud.noGravity = true;
				bigCloud.velocity *= 0.8f;
			}
		}




	}
}
