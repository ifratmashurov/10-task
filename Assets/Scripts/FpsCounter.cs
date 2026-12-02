using UnityEngine;
using TMPro;

// Put on a TextMeshPro UI text in the corner of the screen (not over the controls).
public class FpsCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    float timer;
    int frames;

    void Awake()
    {
        Application.targetFrameRate = 60;   // phones default to 30
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;    // real time: correct even during hit stop
        if (timer < 0.5f) return;           // update the text twice a second
        label.text = Mathf.RoundToInt(frames / timer) + " FPS";
        frames = 0;
        timer = 0f;
    }
}
