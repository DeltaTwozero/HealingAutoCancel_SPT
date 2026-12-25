using SPTushonka.Reflection.Patching;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Configuration;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using System.Reflection;

namespace ImprovedSelfcare
{
	public class Globals
	{
		public static Player player { get; private set; }
		public static ActiveHealthController activeHealthController { get; private set; }
		public static void SetPlayer(Player p) => player = p;
		public static void SetPlayerHealthController(ActiveHealthController controller) => activeHealthController = controller;
	}

	// Forge rule: GUID "com.username.modname", name "Username-ModName" (letters, numbers, single dash). Change to your Forge username.
	[BepInPlugin("com.vrdoktor.healingautocancel", "VRDoktor-HealingAutoCancel", "3.0.0")]
	[BepInDependency("com.sptushonka.core")]
	public class Plugin : BasePlugin
	{
		internal static ManualLogSource LogSource;
		internal static ConfigEntry<bool> EnableAutoHealCanceling;

		public override void Load()
		{
			LogSource = Log;
			Config.SaveOnConfigSet = true;
			SetupConfig();

			new HealingAutoCancelPatch().Enable();
		}

		private void SetupConfig()
		{
			EnableAutoHealCanceling = Config.Bind("Heal", "Enable automatic heal canceling", true);
		}
	}

	internal class HealingAutoCancelPatch : ModulePatch
	{
		protected override MethodBase GetTargetMethod()
		{
			// 5.0: check the SPT0001/0002 analyzer warnings - if OnGameStarted is inlined this never fires.
			return typeof(GameWorld).GetMethod("OnGameStarted", BindingFlags.Public | BindingFlags.Instance);
		}

		[PatchPostfix]
		static void PostFix()
		{
			GameWorld gameWorld = Singleton<GameWorld>.Instance;

			Globals.SetPlayer(gameWorld.MainPlayer);
			Globals.SetPlayerHealthController(gameWorld.MainPlayer.ActiveHealthController);

			// TODO(5.0): game events can't use "+=" on IL2CPP. Expect a compile error here; subscribe with
			// Il2CppSystem.Delegate.Combine (keep the delegate you add) or hook a method instead.
			Globals.activeHealthController.HealthChangedEvent += ActiveHealthController_HealthChangedEvent;
		}

		private static void ActiveHealthController_HealthChangedEvent(EBodyPart bodyPart, float amount, EFT.Ballistics.DamageInfo damageInfo)
		{
			if (!Plugin.EnableAutoHealCanceling.Value)
				return;

			if (damageInfo.DamageType != EDamageType.Medicine)
				return;

			EFT.InventoryLogic.Meds medkitInHands = Globals.player.TryGetItemInHands<EFT.InventoryLogic.Meds>();

			//Try to ignore any healing done by stims and ensure we do not try to cancel fixing a broken limb
			if (medkitInHands != null && !Globals.activeHealthController.IsBodyPartBroken(bodyPart))
			{
				ValueStruct bodyPartHealth = Globals.activeHealthController.GetBodyPartHealth(bodyPart);

				var effects = Globals.activeHealthController.BodyPartEffects.Effects[bodyPart];
				bool bleeding = effects.ContainsKey("LightBleeding") || effects.ContainsKey("HeavyBleeding");

				//Autocancel should trigger when medkit runs out
				bool healingItemDepleted = medkitInHands.MedKitComponent.HpResource < 1;

				if ((bodyPartHealth.AtMaximum && !bleeding) || healingItemDepleted)
					Globals.activeHealthController.RemoveMedEffect();
			}
		}
	}
}
