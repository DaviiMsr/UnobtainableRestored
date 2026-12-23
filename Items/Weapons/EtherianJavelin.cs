using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Items.Weapons
{
	public class EtherianJavelin : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 50;
		}
		public override void SetDefaults() {

			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 5);

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 19;
			Item.useTime = 19;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;

			Item.damage = 40;
			Item.knockBack = 6f;
			Item.noUseGraphic = true;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Ranged;

			Item.consumable = true;
			Item.maxStack = 9999;

			Item.shootSpeed = 12f;
			Item.shoot = ModContent.ProjectileType<Projectiles.EtherianJavelinProjectile>();
		}
	}
}
