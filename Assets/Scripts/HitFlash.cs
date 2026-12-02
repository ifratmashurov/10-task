using System.Collections;
using UnityEngine;

// Put on the Boss (and any enemy that should flash white).
// Needs a SpriteRenderer whose material uses the Shader Graph with _FlashAmount.
public class HitFlash : MonoBehaviour
{
    [SerializeField] float flashTime = 0.08f;

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    SpriteRenderer sr;
    MaterialPropertyBlock block;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!JuiceSwitch.On) return;          // "OFF" half of the before/after video
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        Set(1f);                                         // pure white
        yield return new WaitForSeconds(flashTime);      // holds longer during hit stop
        for (float a = 1f; a > 0f; a -= Time.deltaTime * 20f)
        {
            Set(a);
            yield return null;
        }
        Set(0f);                                         // back to normal in ~0.05 s
    }

    void Set(float v)
    {
        sr.GetPropertyBlock(block);                      // keep the sprite texture in the block
        block.SetFloat(FlashId, v);
        sr.SetPropertyBlock(block);
    }
}
