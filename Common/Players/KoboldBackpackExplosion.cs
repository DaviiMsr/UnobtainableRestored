using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Projectiles; 

namespace UnobtainableRestored.Content.Items.Accessories
{
	public class KoboldBackpackPlayer : ModPlayer
	{
		public bool hasDynamiteBackpack;

		public override void ResetEffects() {
			hasDynamiteBackpack = false;
		}

		public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
			if (hasDynamiteBackpack && Player.whoAmI == Main.myPlayer) {
				Projectile.NewProjectile(
					Player.GetSource_Death(),
					Player.Center,
					Vector2.Zero,
					ModContent.ProjectileType<KoboldBackpackExplosionProjectile>(),
					315, // dmg
					11f, // kback
					Player.whoAmI
				);
			}
		}
	}
}
