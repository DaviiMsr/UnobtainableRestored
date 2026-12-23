using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class Icemourne : ModItem
	{
		public override void SetDefaults() {
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 32;
			Item.useTime = 32;
            Item.damage = 44;
			Item.knockBack = 8f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 4, silver : 40);
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = false;
			//Item.shootsEveryUse = true;
			Item.autoReuse = true;
            Item.useTurn = false;
		}

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
            {
                int dustIndex = Dust.NewDust(
                    new Vector2(hitbox.X, hitbox.Y),
                    hitbox.Width,
                    hitbox.Height,
                    DustID.IceTorch,
                    player.velocity.X * 0.2f,
                    player.velocity.Y * 0.2f,
                    100,
                    default, 
                    1.5f
                );
                Main.dust[dustIndex].noGravity = true;
            }
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
            target.AddBuff(BuffID.Frostburn, 300);
            if (Main.rand.NextBool(5)) {
                target.AddBuff(BuffID.Frostburn2, 180);
            }
        }

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (player.whoAmI == Main.myPlayer && player.ItemAnimationJustStarted)
            {
                int aimDirection = Main.MouseWorld.X >= player.Center.X ? 1 : -1;
                player.ChangeDir(aimDirection);
            }
        }


		public override void AddRecipes() {
			CreateRecipe()
                .AddIngredient(ItemID.IceBlade)
                .AddIngredient(ItemID.DemoniteBar, 5)
                .AddIngredient(ItemID.Shiverthorn, 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}