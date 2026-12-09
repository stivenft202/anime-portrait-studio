using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PortraitKit
{
    /// <summary>
    /// DEMO ONLY. Shows the two included characters side by side with a
    /// random look each. While the scene plays, a "Randomize" button under
    /// each character builds a new random look for that character only;
    /// pressing Space re-randomizes both at once. Every generated look is
    /// numbered (1, 2, 3, ...) and its number and combo code appear under
    /// the character, so any screenshot identifies the exact recipe. It
    /// exists to prove that
    /// the data, the palette and the layered view work together; delete it
    /// from your own scenes. The demo scene is created by the menu
    /// "Tools > Portrait Kit > Create Data and Demo Scene".
    /// </summary>
    public class PortraitDemo : MonoBehaviour
    {
        [Header("Views in the scene")]
        public PortraitView femaleView;
        public PortraitView maleView;

        [Header("Kit data")]
        public PortraitData femaleData;
        public PortraitData maleData;
        public PortraitPalette palette;

        [Header("On-screen buttons")]
        [Tooltip("Builds one Randomize button under each character while the scene plays.")]
        public bool showRandomizeButtons = true;

        // Every generated look gets the next combo number (1, 2, 3, ...)
        // and shows it, with its combo code, under its character: a
        // screenshot of any look identifies its exact recipe.
        int comboCounter;
        Text femaleComboText;
        Text maleComboText;

        void Start()
        {
            // UI first, so the labels already exist when the first two
            // combos (#1 and #2) are generated and can show their codes.
            if (showRandomizeButtons)
                BuildButtons();
            RandomizeBoth();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                RandomizeBoth();
        }

        /// <summary>Applies a fresh random recipe to both views.</summary>
        public void RandomizeBoth()
        {
            ApplyRandom(femaleView, femaleData);
            ApplyRandom(maleView, maleData);
        }

        /// <summary>Applies a fresh random recipe to the female view only.</summary>
        public void RandomizeFemale()
        {
            ApplyRandom(femaleView, femaleData);
        }

        /// <summary>Applies a fresh random recipe to the male view only.</summary>
        public void RandomizeMale()
        {
            ApplyRandom(maleView, maleData);
        }

        void ApplyRandom(PortraitView view, PortraitData data)
        {
            if (view == null || data == null || palette == null)
                return;
            PortraitRecipe recipe = RandomRecipe(data);
            view.Apply(data, recipe, palette);

            comboCounter++;
            string label = "#" + comboCounter + "  " + recipe.ComboCode();
            if (view == femaleView && femaleComboText != null)
                femaleComboText.text = label;
            if (view == maleView && maleComboText != null)
                maleComboText.text = label;
            Debug.Log("[PortraitKit] Combo #" + comboCounter + ": " +
                recipe.Describe(data, palette) + " (" + recipe.ComboCode() + ")");
        }

        PortraitRecipe RandomRecipe(PortraitData data)
        {
            return new PortraitRecipe
            {
                characterId = data.characterId,
                hairIndex = RandomIndex(data.hairs != null ? data.hairs.Length : 0),
                outfitIndex = RandomIndex(data.outfits != null ? data.outfits.Length : 0),
                eyesIndex = RandomIndex(data.eyes != null ? data.eyes.Length : 0),
                noseIndex = RandomIndex(data.noses != null ? data.noses.Length : 0),
                mouthIndex = RandomIndex(data.mouths != null ? data.mouths.Length : 0),
                hairColorIndex = RandomIndex(palette.hairColors != null ? palette.hairColors.Length : 0),
                skinToneIndex = RandomIndex(palette.skinTones != null ? palette.skinTones.Length : 0),
                outfitColorIndex = RandomIndex(palette.outfitColors != null ? palette.outfitColors.Length : 0),
                eyeColorIndex = RandomIndex(palette.eyeColors != null ? palette.eyeColors.Length : 0),
                facialHairIndex = data.facialHairs != null && data.facialHairs.Length > 0
                    ? RandomIndex(data.facialHairs.Length + 1) : 0,
            };
        }

        static int RandomIndex(int count)
        {
            return count > 0 ? Random.Range(0, count) : 0;
        }

        // ---- On-screen Randomize buttons (built at runtime, demo only) ----

        void BuildButtons()
        {
            if (EventSystem.current == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }

            var canvasObject = new GameObject("PortraitKit Demo Buttons");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();

            MakeButton(canvasObject.transform, ButtonLabel("Randomize", femaleData, "Female"),
                0.30f, () => RandomizeFemale());
            MakeButton(canvasObject.transform, ButtonLabel("Randomize", maleData, "Male"),
                0.70f, () => RandomizeMale());

            femaleComboText = MakeComboLabel(canvasObject.transform, 0.30f);
            maleComboText = MakeComboLabel(canvasObject.transform, 0.70f);
        }

        Text MakeComboLabel(Transform parent, float centerX)
        {
            var textObject = new GameObject("Combo Label");
            textObject.transform.SetParent(parent, false);
            var text = textObject.AddComponent<Text>();
            text.text = "";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 27;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            var rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(centerX - 0.20f, 0.105f);
            rect.anchorMax = new Vector2(centerX + 0.20f, 0.165f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return text;
        }

        static string ButtonLabel(string verb, PortraitData data, string fallback)
        {
            var name = data != null && !string.IsNullOrEmpty(data.displayName) ? data.displayName : fallback;
            return verb + " " + name;
        }

        void MakeButton(Transform parent, string label, float centerX, UnityEngine.Events.UnityAction onClick)
        {
            var buttonObject = new GameObject(label + " Button");
            buttonObject.transform.SetParent(parent, false);

            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.13f, 0.15f, 0.18f, 0.92f);

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(centerX - 0.11f, 0.025f);
            rect.anchorMax = new Vector2(centerX + 0.11f, 0.095f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(buttonObject.transform, false);
            var text = textObject.AddComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 30;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }
    }
}
