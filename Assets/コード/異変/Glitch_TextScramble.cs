using UnityEngine;
using System.Collections.Generic;

public class Glitch_TextScramble : GlitchEffectBase
{
    public List<string> scramblePatterns = new List<string>();

    private Dictionary<ProductItemUI, string> originalNames
        = new Dictionary<ProductItemUI, string>();

    public override void Activate(ShoppingPageManager page)
    {
        Debug.Log("🌀 [Glitch_TextScramble] Activate");

        if (scramblePatterns.Count == 0)
        {
            Debug.LogWarning("🌀 scramblePatterns が空");
            return;
        }

        var items = page.CurrentItems;
        Debug.Log($"🌀 商品UI数: {items.Count}");

        if (items.Count == 0) return;

        originalNames.Clear();

        foreach (var item in items)
        {
            if (item == null || item.nameText == null) continue;

            originalNames[item] = item.nameText.text;

            string pattern = scramblePatterns[Random.Range(0, scramblePatterns.Count)];
            item.nameText.text = pattern;
        }

        Debug.Log("🌀 TextScramble 適用完了");
    }

    public override void Clear(ShoppingPageManager page)
    {
        Debug.Log("🌀 [Glitch_TextScramble] Clear");

        foreach (var kv in originalNames)
        {
            if (kv.Key != null && kv.Key.nameText != null)
                kv.Key.nameText.text = kv.Value;
        }

        originalNames.Clear();
    }
}
