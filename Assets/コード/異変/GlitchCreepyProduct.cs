using UnityEngine;

public class GlitchCreepyProduct : GlitchEffectBase
{
    public override void Activate(ShoppingPageManager page)
    {
        if (page.creepyProducts.Count == 0 || page.CurrentItems.Count == 0) return;

        int randomIndex = Random.Range(0, page.CurrentItems.Count);
        int randomCreepy = Random.Range(0, page.creepyProducts.Count);

        page.CurrentItems[randomIndex].SetData(page.creepyProducts[randomCreepy]);
        Debug.Log($"🧟 不気味商品出現！ → {page.creepyProducts[randomCreepy].productName}");
    }

    public override void Clear(ShoppingPageManager page)
    {
        foreach (var ui in page.CurrentItems)
        {
            ui?.ResetGlitch();
        }
    }
}
