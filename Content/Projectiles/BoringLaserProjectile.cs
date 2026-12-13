using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Projectiles
{
    public class BoringLaserProjectile : ModProjectile
    {
        private const float MaxDistance = 1200f;

        public float Distance
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            
            Projectile.timeLeft = 20;
            
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Vector2.Zero;
                Distance = CalculerDistanceMur();
            }
            if (Projectile.timeLeft < 10)
            {
                Projectile.alpha += 25;
            }
        }
        private float CalculerDistanceMur()
        {
            Vector2 direction = Projectile.rotation.ToRotationVector2();
            float distanceActuelle = 0f;

            while (distanceActuelle < MaxDistance)
            {
                Vector2 positionTest = Projectile.Center + direction * distanceActuelle;
                if (!Collision.CanHitLine(Projectile.Center, 1, 1, positionTest, 1, 1))
                {
                    break;
                }
                distanceActuelle += 8f;
            }
            return distanceActuelle;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 depart = Projectile.Center;
            Vector2 fin = depart + Projectile.rotation.ToRotationVector2() * Distance;
            float pointCollision = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                depart,
                fin,
                16f,
                ref pointCollision
            );
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 direction = Projectile.rotation.ToRotationVector2();
            Color couleur = Color.White * Projectile.Opacity;

            float echelleLongueur = Distance / texture.Width;
            float echelleEpaisseur = Projectile.Opacity; 
            Vector2 scale = new Vector2(echelleLongueur, echelleEpaisseur);

            Vector2 origine = new Vector2(0, texture.Height / 2f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                couleur,
                Projectile.rotation,
                origine,
                scale,
                SpriteEffects.None,
                0
            );

            return false;
        }
    }
}
