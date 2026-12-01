using UnityEngine;
using UnityEngine.UI;

/*
 * Diseño de clase: AmbientVolumeController
 * Copia el valor del deslizador al volumen del audio ambiental.
 *
 * Atributos
 *   volumeSlider: Slider
 *   ambientAudio: AudioSource
 *
 * Operaciones
 *   | Awake() | -> void
 *   | OnDestroy() | -> void
 *   value: float -> | SetAmbientVolume() | -> void
 */

public class AmbientVolumeController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioSource ambientAudio;

    // Engancha el deslizador y aplica el valor con el que arranca la escena.
    private void Awake()
    {
        if (volumeSlider == null || ambientAudio == null)
        {
            Debug.LogError(
                "Asigna el deslizador y la fuente de audio ambiental en el Inspector.",
                this);
            return;
        }

        volumeSlider.onValueChanged.RemoveListener(SetAmbientVolume);
        volumeSlider.onValueChanged.AddListener(SetAmbientVolume);
        SetAmbientVolume(volumeSlider.value);
    }

    // Quita el listener para no dejar una referencia al objeto destruido.
    private void OnDestroy()
    {
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(SetAmbientVolume);
    }

    // El deslizador puede salir de [0, 1]. El volumen de Unity no.
    public void SetAmbientVolume(float value)
    {
        if (ambientAudio != null) ambientAudio.volume = Mathf.Clamp01(value);
    }
}
