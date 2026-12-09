using System;
using UnityEngine;

namespace PortraitKit
{
    /// <summary>
    /// A color with a display name, used by the palette lists.
    /// </summary>
    [Serializable]
    public struct NamedColor
    {
        public string name;
        public Color color;

        public NamedColor(string name, Color color)
        {
            this.name = name;
            this.color = color;
        }
    }

    /// <summary>
    /// Curated color palette of the kit. Colors are MULTIPLICATIVE tints:
    /// they multiply the color of the artwork, so white (1,1,1) means
    /// "artwork unchanged". The defaults are tuned for the included art:
    /// the hair tint is subtle on the included near-black hair and shines
    /// on lighter hair art.
    ///
    /// Eye colors work differently: index 0 keeps the artwork's original
    /// iris, and every other index swaps the eyes layer for a baked
    /// variant whose iris was recolored to that color (the color stored
    /// here is the target iris color; the sclera, pupil and highlights
    /// of the artwork are never touched).
    ///
    /// Create assets from the Unity menu:
    /// Assets &gt; Create &gt; Portrait Kit &gt; Palette.
    /// </summary>
    [CreateAssetMenu(fileName = "NewPalette", menuName = "Portrait Kit/Palette", order = 1)]
    public class PortraitPalette : ScriptableObject
    {
        [Header("Hair colors (multiplicative tint)")]
        public NamedColor[] hairColors =
        {
            new NamedColor("Natural Black", new Color(0.16f, 0.15f, 0.18f)),
            new NamedColor("Dark Brown",    new Color(0.36f, 0.24f, 0.17f)),
            new NamedColor("Chestnut",      new Color(0.55f, 0.32f, 0.18f)),
            new NamedColor("Ash Blonde",    new Color(0.85f, 0.75f, 0.55f)),
            new NamedColor("Silver",        new Color(0.82f, 0.84f, 0.88f)),
            new NamedColor("Wine Red",      new Color(0.55f, 0.16f, 0.20f)),
            new NamedColor("Jet Black",     new Color(0.08f, 0.08f, 0.10f)),
            new NamedColor("Chocolate",     new Color(0.42f, 0.26f, 0.16f)),
            new NamedColor("Auburn",        new Color(0.60f, 0.28f, 0.16f)),
            new NamedColor("Copper",        new Color(0.78f, 0.42f, 0.20f)),
            new NamedColor("Burgundy",      new Color(0.42f, 0.12f, 0.18f)),
            new NamedColor("Crimson",       new Color(0.72f, 0.18f, 0.18f)),
            new NamedColor("Rose Pink",     new Color(0.85f, 0.45f, 0.50f)),
            new NamedColor("Golden Blonde", new Color(0.92f, 0.78f, 0.42f)),
            new NamedColor("Honey",         new Color(0.80f, 0.60f, 0.32f)),
            new NamedColor("Platinum",      new Color(0.95f, 0.93f, 0.88f)),
            new NamedColor("Ash Gray",      new Color(0.55f, 0.56f, 0.60f)),
            new NamedColor("Navy Blue",     new Color(0.16f, 0.24f, 0.48f)),
            new NamedColor("Steel Blue",    new Color(0.35f, 0.48f, 0.68f)),
            new NamedColor("Teal",          new Color(0.14f, 0.42f, 0.42f)),
            new NamedColor("Forest Green",  new Color(0.20f, 0.38f, 0.22f)),
            new NamedColor("Mint",          new Color(0.55f, 0.80f, 0.62f)),
            new NamedColor("Plum",          new Color(0.42f, 0.22f, 0.48f)),
            new NamedColor("Lavender",      new Color(0.62f, 0.52f, 0.78f)),
        };

        [Header("Skin tones (multiplicative tint)")]
        public NamedColor[] skinTones =
        {
            new NamedColor("Light", new Color(1.00f, 1.00f, 1.00f)),
            new NamedColor("Warm",  new Color(0.96f, 0.85f, 0.74f)),
            new NamedColor("Tan",   new Color(0.85f, 0.66f, 0.50f)),
            new NamedColor("Deep",  new Color(0.62f, 0.45f, 0.33f)),
        };

        [Header("Outfit colors (multiplicative tint)")]
        public NamedColor[] outfitColors =
        {
            new NamedColor("White",      new Color(1.00f, 1.00f, 1.00f)),
            new NamedColor("Sand",       new Color(0.92f, 0.84f, 0.70f)),
            new NamedColor("Olive",      new Color(0.62f, 0.66f, 0.48f)),
            new NamedColor("Sky",        new Color(0.62f, 0.76f, 0.92f)),
            new NamedColor("Rose",       new Color(0.94f, 0.70f, 0.72f)),
            new NamedColor("Charcoal",   new Color(0.35f, 0.35f, 0.38f)),
            new NamedColor("Black",      new Color(0.15f, 0.15f, 0.16f)),
            new NamedColor("Gray",       new Color(0.60f, 0.60f, 0.62f)),
            new NamedColor("Navy",       new Color(0.20f, 0.28f, 0.52f)),
            new NamedColor("Royal Blue", new Color(0.30f, 0.42f, 0.85f)),
            new NamedColor("Denim",      new Color(0.42f, 0.55f, 0.72f)),
            new NamedColor("Mint",       new Color(0.62f, 0.85f, 0.70f)),
            new NamedColor("Forest",     new Color(0.30f, 0.48f, 0.32f)),
            new NamedColor("Lime",       new Color(0.72f, 0.85f, 0.45f)),
            new NamedColor("Yellow",     new Color(0.95f, 0.85f, 0.40f)),
            new NamedColor("Orange",     new Color(0.92f, 0.58f, 0.30f)),
            new NamedColor("Coral",      new Color(0.92f, 0.55f, 0.48f)),
            new NamedColor("Red",        new Color(0.78f, 0.25f, 0.25f)),
            new NamedColor("Burgundy",   new Color(0.50f, 0.20f, 0.26f)),
            new NamedColor("Pink",       new Color(0.95f, 0.65f, 0.78f)),
            new NamedColor("Lavender",   new Color(0.72f, 0.65f, 0.88f)),
            new NamedColor("Purple",     new Color(0.52f, 0.38f, 0.72f)),
            new NamedColor("Brown",      new Color(0.48f, 0.36f, 0.26f)),
            new NamedColor("Camel",      new Color(0.78f, 0.62f, 0.42f)),
        };

        [Header("Eye colors (target iris colors; index 0 = original iris)")]
        public NamedColor[] eyeColors =
        {
            new NamedColor("Original Green", new Color(0.37f, 0.65f, 0.45f)),
            new NamedColor("Brown",          new Color(0.43f, 0.27f, 0.16f)),
            new NamedColor("Blue",           new Color(0.23f, 0.41f, 0.73f)),
            new NamedColor("Amber",          new Color(0.73f, 0.50f, 0.19f)),
            new NamedColor("Violet",         new Color(0.50f, 0.36f, 0.73f)),
            new NamedColor("Gray",           new Color(0.50f, 0.52f, 0.54f)),
            new NamedColor("Red",            new Color(0.69f, 0.16f, 0.15f)),
        };
    }
}
