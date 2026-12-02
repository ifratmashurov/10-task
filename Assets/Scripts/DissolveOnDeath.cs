using System;
using System.Collections;
using UnityEngine;

// Put on the Boss next to HitFlash. Animates _Dissolve 0 -> 1 in ~1 s, then calls onDone.
// The same Shader Graph must have the Float property _Dissolve (default 0!).
public class DissolveOnDeath : MonoBehaviour
{
    [SerializeField] float duration = 1f;

    static readonly int DissolveId = Shader.PropertyToID("_Dissolve");
    SpriteRenderer sr;
    MaterialPropertyBlock block;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Play(Action onDone = null)
    {
        if (!JuiceSwitch.On)                 // effects OFF: just finish immediately
        {
            onDone?.Invoke();
            return;
        }
        StartCoroutine(Routine(onDone));
    }

    IEnumerator Routine(Action onDone)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            Set(t / duration);
            yield return null;
        }
        Set(1f);
        onDone?.Invoke();                    // e.g. Destroy(gameObject) or show the win screen
    }

    void Set(float v)
    {
        sr.GetPropertyBlock(block);
        block.SetFloat(DissolveId, v);
        sr.SetPropertyBlock(block);
    }
}
