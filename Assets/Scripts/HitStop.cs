using System.Collections;
using UnityEngine;

// Freezes the whole game for a few hundredths of a second, then ALWAYS restores time.
public class HitStop : MonoBehaviour
{
    bool frozen;

    public void Freeze(float seconds = 0.05f)
    {
        if (frozen || Time.timeScale == 0f) return;   // already frozen or paused
        StartCoroutine(FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds); // real time ignores timeScale
        Time.timeScale = 1f;
        frozen = false;
    }

    // Disabled in the middle of a freeze (scene change): never leave the game frozen.
    void OnDisable()
    {
        if (frozen)
        {
            Time.timeScale = 1f;
            frozen = false;
        }
    }
}
