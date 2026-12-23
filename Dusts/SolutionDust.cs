using Terraria.ID;
using Terraria.ModLoader;

namespace UnobtainableRestored.Content.Dusts
{
	public class SolutionDust : ModDust
	{
		public override void SetStaticDefaults() {
			UpdateType = DustID.PureSpray;
		}
	}
}
