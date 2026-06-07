using UnityEngine;

public abstract class GlitchEffectBase : MonoBehaviour
{
    // 異変を開始する
    public abstract void Activate(ShoppingPageManager page);

    // 異変を解除する
    public abstract void Clear(ShoppingPageManager page);

    
}
