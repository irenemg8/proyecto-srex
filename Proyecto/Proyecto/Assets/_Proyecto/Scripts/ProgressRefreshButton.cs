using UnityEngine;
using UnityEngine.UI;

/*
 * Diseño de clase: ProgressRefreshButton
 * El toggle "Recargar marcador" vuelve a pintar el panel de la receta
 * y después se apaga solo.
 *
 * Atributos
 *   refreshToggle: Toggle
 *   progress: FruitProgressController
 *
 * Operaciones
 *   | Awake() | -> void
 *   | OnDestroy() | -> void
 *   pulsado: bool -> | RefreshProgress() | -> void
 */

public class ProgressRefreshButton : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Toggle refreshToggle;
    [SerializeField] private FruitProgressController progress;

    private void Awake()
    {
        if (refreshToggle == null || progress == null)
        {
            Debug.LogError(
                "Asigna el toggle de actualización y el FruitProgressController en el Inspector.",
                this);
            return;
        }

        refreshToggle.onValueChanged.RemoveListener(RefreshProgress);
        refreshToggle.onValueChanged.AddListener(RefreshProgress);
    }

    private void OnDestroy()
    {
        if (refreshToggle != null) refreshToggle.onValueChanged.RemoveListener(RefreshProgress);
    }

    // El bool del toggle no se usa: tanto al activarlo como al desactivarlo se refresca.
    // SetIsOnWithoutNotify evita que al apagarlo se vuelva a llamar este método.
    private void RefreshProgress(bool _)
    {
        if (progress != null) progress.RefreshProgressUI();
        if (refreshToggle != null && refreshToggle.isOn) refreshToggle.SetIsOnWithoutNotify(false);
    }
}
