using System.Collections;
using UnityEngine;

// Put on a PARENT object of the Main Camera (CameraRig), not on the camera itself
// if a follow script moves the camera every frame - that script would erase the shake.
public class CameraShake : MonoBehaviour
{
    Vector3 home;

    void Awake() { home = transform.localPosition; }

    public void Shake(float time = 0.2f, float strength = 0.15f)
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(time, strength));
    }

    IEnumerator ShakeRoutine(float time, float strength)
    {
        for (float t = 0f; t < time; t += Time.deltaTime)   // scaled time: stops on pause
        {
            float k = 1f - t / time;                         // 1 -> 0: the shake decays
            transform.localPosition = home + (Vector3)Random.insideUnitCircle * strength * k * k;
            yield return null;
        }
        transform.localPosition = home;
    }

    void OnDisable() { transform.localPosition = home; }
}
