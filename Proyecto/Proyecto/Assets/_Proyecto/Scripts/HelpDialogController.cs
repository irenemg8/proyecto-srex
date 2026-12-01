using UnityEngine;
using UnityEngine.UI;

/*
 * Diseño de clase: HelpDialogController
 * Muestra u oculta el panel de ayuda según el toggle.
 *
 * Atributos
 *   helpToggle: Toggle
 *   helpRoot: GameObject
 *
 * Operaciones
 *   | Awake() | -> void
 *   | OnDestroy() | -> void
 *   visible: bool -> | SetHelpVisible() | -> void
 */

public class HelpDialogController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Toggle helpToggle;
    [SerializeField] private GameObject helpRoot;

    // El panel nace en el mismo estado en el que está el toggle.
    private void Awake()
    {
        if (helpToggle == null || helpRoot == null)
        {
            Debug.LogError(
                "Asigna el toggle de ayuda y el panel de ayuda en el Inspector.",
                this);
            return;
        }

        helpToggle.onValueChanged.RemoveListener(SetHelpVisible);
        helpToggle.onValueChanged.AddListener(SetHelpVisible);
        SetHelpVisible(helpToggle.isOn);
    }

    private void OnDestroy()
    {
        if (helpToggle != null) helpToggle.onValueChanged.RemoveListener(SetHelpVisible);
    }

    // visible true enseña la ayuda; false la esconde.
    public void SetHelpVisible(bool visible)
    {
        if (helpRoot != null) helpRoot.SetActive(visible);
    }
}
