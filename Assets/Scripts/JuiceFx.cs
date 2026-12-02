using UnityEngine;

// The ONE place that knows every effect. Game scripts (Boss, Player, Bullet, LevelExit)
// only call a method here: BossHit, BossDeath, PlayerHurt, Shoot, LevelComplete, Pickup.
// Script map for the video:
//   Bullet/Boss/Player/LevelExit  ->  JuiceFx  ->  particles + CameraShake + HitStop
//   Boss                          ->  HitFlash, DissolveOnDeath (on the boss itself)
//   JuiceSwitch                   ->  turns everything off (JuiceFx checks JuiceSwitch.On)
public class JuiceFx : MonoBehaviour
{
    public static JuiceFx I { get; private set; }

    [Header("Particle prefabs (Looping OFF, Stop Action = Destroy)")]
    [SerializeField] ParticleSystem bossHitFx;
    [SerializeField] ParticleSystem bossDeathFx;
    [SerializeField] ParticleSystem playerHurtFx;
    [SerializeField] ParticleSystem shootFx;
    [SerializeField] ParticleSystem levelCompleteFx;
    [SerializeField] ParticleSystem pickupFx;      // optional

    [Header("Camera / time")]
    [SerializeField] CameraShake shake;
    [SerializeField] HitStop hitStop;

    void Awake() { I = this; }
    void OnDestroy() { if (I == this) I = null; }

    void Spawn(ParticleSystem prefab, Vector3 position)
    {
        if (!JuiceSwitch.On || prefab == null) return;
        Instantiate(prefab, position, Quaternion.identity);   // Stop Action: Destroy cleans it up
    }

    void Shake(float time, float strength)
    {
        if (JuiceSwitch.On && shake != null) shake.Shake(time, strength);
    }

    void Freeze(float seconds)
    {
        if (JuiceSwitch.On && hitStop != null) hitStop.Freeze(seconds);
    }

    // ---- events (big event = big effect, small event = small effect) ----

    public void BossHit(Vector3 point)          // strong: particles + shake + hit stop
    {
        Spawn(bossHitFx, point);
        Shake(0.2f, 0.15f);
        Freeze(0.05f);
    }

    public void BossDeath(Vector3 point)        // biggest: more shake, longer stop
    {
        Spawn(bossDeathFx, point);
        Shake(0.4f, 0.3f);
        Freeze(0.08f);
    }

    public void PlayerHurt(Vector3 point)       // medium: particles + small shake, NO hit stop
    {
        Spawn(playerHurtFx, point);
        Shake(0.2f, 0.12f);
    }

    public void Shoot(Vector3 muzzle)           // tiny: only a muzzle spark
    {
        Spawn(shootFx, muzzle);
    }

    public void LevelComplete(Vector3 point)    // celebration, no shake
    {
        Spawn(levelCompleteFx, point);
    }

    public void Pickup(Vector3 point)           // tiny: only particles
    {
        Spawn(pickupFx, point);
    }
}
