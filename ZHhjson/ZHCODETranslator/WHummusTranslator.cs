#pragma warning disable CA2255
using ThoriumModzhcn.Systems;
using System.Collections.Generic;
using Terraria.ModLoader;
using System.Runtime.CompilerServices;
namespace ThoriumModzhcn.ZHhjson.ZHCODETranslator
{
	public class WHummusTranslator
	{
		private class WHummusMultiModBalancing{}
		[ExtendsFromMod("WHummusMultiModBalancing"), JITWhenModsEnabled("WHummusMultiModBalancing")]
		private class TranslatorLoad : ForceLocalizeSystem<WHummusMultiModBalancing, TranslatorLoad>{}
		[ModuleInitializer]
		public static void LoadTranslator()
		{
			if(LoadModAssembly.LoadModContext.TryGetValue("WHummusMultiModBalancing",out _))
			{
				#region WHummusMultiModBalancing.ThrowerRogueHealerPlayer
				// 多模组平衡补丁为白矮星套装追加冷却说明时直接拼接了英文
				TranslatorLoad.LocalizeByTypeFullName("WHummusMultiModBalancing.ThrowerRogueHealerPlayer", "PostUpdateEquips", new ()
				{
					{"\n象牙状火焰触发后有1秒冷却时间","\nIvory flares can proc on a 1 second cooldown"},
				});
				#endregion WHummusMultiModBalancing.ThrowerRogueHealerPlayer
			}
		}
	}
}
