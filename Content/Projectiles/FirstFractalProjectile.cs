using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace UnobtainableRestored.Content.Projectiles
{
    public class FirstFractalProjectile : ModProjectile
    {
        private Color uniqueColor;
        private bool hasHit = false;

        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 15;
        }

        public override void SetDefaults() {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;

            Projectile.aiStyle = 0;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.alpha = 255;

            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void OnSpawn(IEntitySource source) {
            uniqueColor = Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.5f);
        }

        public override void AI() {
            if (!hasHit) {
                float maxDetectRadius = 400f;
                float homingForce = 0.06f;
                float projSpeed = 16f;

                NPC closestNPC = FindClosestNPC(maxDetectRadius);
                if (closestNPC != null) {
                    Vector2 desiredVelocity = (closestNPC.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * projSpeed;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, homingForce);
                }
            }

            Lighting.AddLight(Projectile.Center, uniqueColor.ToVector3() * Projectile.Opacity);

            int fadeSpeed = 25;
            int fadeOutStart = 25;

            if (Projectile.timeLeft > fadeOutStart) {
                Projectile.alpha -= fadeSpeed;
                if (Projectile.alpha < 0) Projectile.alpha = 0;
            }
            else {
                Projectile.alpha += fadeSpeed;
                if (Projectile.alpha > 255) Projectile.alpha = 255;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

            int frameSpeed = 5;
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= frameSpeed) {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type]) {
                    Projectile.frame = 0;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
            hasHit = true; 
        }

        public NPC FindClosestNPC(float maxDetectDistance) {
            NPC closestNPC = null;
            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            foreach (var target in Main.ActiveNPCs) {
                // a enlever "|| target.type == NPCID.TargetDummy" 
                if (target.CanBeChasedBy() || target.type == NPCID.TargetDummy) {
                    float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, Projectile.Center);
                    if (sqrDistanceToTarget < sqrMaxDetectDistance) {
                        sqrMaxDetectDistance = sqrDistanceToTarget;
                        closestNPC = target;
                    }
                }
            }

            return closestNPC;
        }
        
        public override Color? GetAlpha(Color lightColor) {
            return uniqueColor * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            int columns = 5;
            int rows = 3;

            int frameWidth = texture.Width / columns;
            int frameHeight = texture.Height / rows;

            int currentColumn = Projectile.frame % columns;
            int currentRow = Projectile.frame / columns;

            Rectangle sourceRectangle = new Rectangle(
                currentColumn * frameWidth,
                currentRow * frameHeight,
                frameWidth,
                frameHeight
            );

            Vector2 origin = sourceRectangle.Size() / 2f;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition;

            Main.EntitySpriteDraw(
                texture,
                drawPosition,
                sourceRectangle,
                Projectile.GetAlpha(lightColor),
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false;
        }
    }
}
