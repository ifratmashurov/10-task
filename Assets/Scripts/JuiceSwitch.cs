using UnityEngine;
using UnityEngine.Rendering;
using TMPro;

// One debug button turns ALL juice on/off - this makes the before/after video.
public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;                 // every effect checks this

    [SerializeField] Volume postVolume;           // your Global Volume
    [SerializeField] TMP_Text label;              // shows "EFFECTS: ON / OFF" in the video

    [RuntimeInitializeOnLoadMethod]
    static void ResetOnPlay() { On = true; }      // always start a play session with effects ON

    void Start() { Apply(); }

    public void Toggle()                          // hook to a small UI Button (OnClick)
    {
        On = !On;
        Apply();
    }

    void Apply()
    {
        if (postVolume != null) postVolume.enabled = On;
        if (label != null) label.text = On ? "EFFECTS: ON" : "EFFECTS: OFF";
    }
}
