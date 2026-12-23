using Terraria;
using Terraria.ModLoader;
using UnobtainableRestored.Content.Items.Weapons;

namespace UnobtainableRestored.Common.Players
{
	public class SoulScythePlayer : ModPlayer
	{
		public override void PreUpdate()
		{
			if (Player.whoAmI == Main.myPlayer && Player.HeldItem.type == ModContent.ItemType<SoulScythe>())
			{
				if (Main.mouseRight && !Player.mouseInterface)
				{
					Main.mouseRightRelease = true;
				}
			}
		}
	}
}
