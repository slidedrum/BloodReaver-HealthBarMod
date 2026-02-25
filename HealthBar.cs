using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace Health_Bar
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class HealthBar : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;
        private static GameObject _healthBarRoot;
        private static Image _healthFill;
        public static PlayerHealth _playerHealth;
        public static float _maxHealth { get 
            {
                if (_playerHealth == null)
                    return 150;
                return _playerHealth.MaxHealth;
            } 
        }

        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
            var harmony = new Harmony("test");
            harmony.PatchAll();
        }
        private static void CreateHud(GameObject parent)
        { // WARNING: THIS METHOD IS MOSTLY AI GENERATED
            if (_healthBarRoot != null)
                return;

            // ROOT (border container)
            _healthBarRoot = new GameObject("HealthBarRoot");
            _healthBarRoot.transform.SetParent(parent.transform, false);

            RectTransform rootRect = _healthBarRoot.AddComponent<RectTransform>();
            Image borderImage = _healthBarRoot.AddComponent<Image>();

            borderImage.color = Color.black;

            // Top center anchor
            rootRect.anchorMin = new Vector2(0.5f, 1f);
            rootRect.anchorMax = new Vector2(0.5f, 1f);
            rootRect.pivot = new Vector2(0.5f, 1f);
            rootRect.anchoredPosition = new Vector2(0f, -40f);
            rootRect.sizeDelta = new Vector2(300f, 30f);

            // BACKGROUND (missing health)
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(_healthBarRoot.transform, false);

            RectTransform bgRect = bg.AddComponent<RectTransform>();
            Image bgImage = bg.AddComponent<Image>();

            bgImage.color = new Color(0.2f, 0.2f, 0.2f); // dark grey

            bgRect.anchorMin = new Vector2(0f, 0f);
            bgRect.anchorMax = new Vector2(1f, 1f);
            bgRect.offsetMin = new Vector2(3f, 3f);  // inset for border
            bgRect.offsetMax = new Vector2(-3f, -3f);

            // FILL (current health)
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(bg.transform, false);

            RectTransform fillRect = fill.AddComponent<RectTransform>();
            _healthFill = fill.AddComponent<Image>();

            _healthFill.color = Color.red;

            // Left-anchored so width shrinks correctly
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillRect.pivot = new Vector2(0f, 0.5f);
        }
        public static void UpdateHealth()
        {
            float currentHealth = _playerHealth != null ? _playerHealth.CurrentHealth : _maxHealth;
            if (_healthFill == null)
            {
                GameObject parent = GameObject.Find("GameHUD_UI");
                CreateHud(parent);
            }
                
            if (_healthFill == null)
                return;

            float percent = Mathf.Clamp01(currentHealth / _maxHealth);
            _healthFill.rectTransform.localScale = new Vector3(percent, 1f, 1f);
        }
    }

    [HarmonyPatch(typeof(PlayerHealth), "Update")]
    class Patch_CurrentHealth_Set
    {
        private static float prevHealth = -1f;
        static void Prefix(PlayerHealth __instance)
        {
            if (!__instance.isLocalPlayer)
                return;
            HealthBar._playerHealth = __instance;
            if (prevHealth == __instance.CurrentHealth)
                return;
            
            prevHealth = __instance.CurrentHealth;
            HealthBar.UpdateHealth();
            HealthBar.Logger.LogInfo($"CurrentHealth being set to {__instance.CurrentHealth}");
        }
    }
}
