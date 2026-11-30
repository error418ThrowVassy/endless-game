using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DangerVignette : MonoBehaviour
{
    [SerializeField] Volume volume;
    [SerializeField] Transform player;
    [SerializeField] Transform lava;

    [SerializeField] float safeDistance = 8f;
    [SerializeField] float minIntensity = 0.15f;
    [SerializeField] float maxIntensity = 0.55f;
    [SerializeField] float deathIntensity = 0.7f;

    Vignette vignette;

    void Start()
    {
        volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        if (vignette == null) return;

        float target;

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            target = deathIntensity;
        }
        else
        {
            float lavaTop = lava.position.y + lava.localScale.y / 2f;
            float distance = player.position.y - lavaTop;
            float danger = 1f - Mathf.Clamp01(distance / safeDistance);
            target = Mathf.Lerp(minIntensity, maxIntensity, danger);
        }

        vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, target, 5f * Time.unscaledDeltaTime);
    }
}