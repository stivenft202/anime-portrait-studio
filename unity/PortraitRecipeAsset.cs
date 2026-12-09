using UnityEngine;

namespace PortraitKit
{
    /// <summary>
    /// A reusable character look stored as a project asset: it simply wraps
    /// a <see cref="PortraitRecipe"/>. Create one with
    /// Assets &gt; Create &gt; Portrait Kit &gt; Recipe Asset, fill it by
    /// hand or let the <see cref="PortraitCreator"/> save the look you built
    /// into it, and reuse it anywhere a recipe is accepted
    /// (<see cref="PortraitView.Apply(PortraitData, PortraitRecipe, PortraitPalette)"/>).
    /// </summary>
    [CreateAssetMenu(fileName = "NewRecipe", menuName = "Portrait Kit/Recipe Asset", order = 2)]
    public class PortraitRecipeAsset : ScriptableObject
    {
        public PortraitRecipe recipe = new PortraitRecipe();
    }
}
