using BepInEx;
using DireseekerMod.Modules;
using R2API.Utils;
using System.Security;
using System.Security.Permissions;

[module: UnverifiableCode]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

namespace Direseeker
{
    [BepInDependency(R2API.R2API.PluginGUID)]
    [BepInDependency(R2API.ContentManagement.R2APIContentManager.PluginGUID)]
    [BepInDependency(R2API.PrefabAPI.PluginGUID)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
	[BepInPlugin("com.rob.Direseeker", "Direseeker", "2.3.1")]
	public class DireseekerPlugin : BaseUnityPlugin
    {
        public static bool GoldChestForAllLoaded => BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.DestroyedClone.GoldChestForAll");

		public static PluginInfo pluginInfo;

		public static DireseekerPlugin instance;

		public void Awake()
		{
			instance = this;
			pluginInfo = Info;
            DireseekerMod.Modules.Assets.PopulateAssets();
            Modules.Config.InitConfigAttributes(typeof(Modules.DireseekerConfig));
            Tokens.RegisterLanguageTokens();
			Prefabs.CreatePrefab();
			States.RegisterStates();
			Skills.RegisterSkills();
			Projectiles.CreateProjectiles();
			SpawnCards.CreateSpawnCards();
            DireseekerMod.Modules.Assets.UpdateAssets();
			new Hooks().ApplyHooks();
		}
    }
}