using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * Diseño de clase: FruitProgressController
 * Cuenta las frutas que entran en la receta y actualiza el panel:
 * cantidad, tick de cada ingrediente y el texto de las que faltan.
 * Con cero frutas pendientes, el mismo diálogo dice que la receta ya está hecha.
 *
 * Atributos
 *   BananaGoal: int = 2
 *   OrangeGoal: int = 2
 *   PineappleGoal: int = 1
 *   bananas: int
 *   oranges: int
 *   pineapples: int
 *   bananaPanel: GameObject
 *   orangePanel: GameObject
 *   pineapplePanel: GameObject
 *   hintPanel: GameObject
 *   hintText: TMP_Text
 *   tarta: GameObject
 *
 * Operaciones
 *   | IsComplete | -> completa: bool
 *   | Awake() | -> void
 *   | CacheCounterUIReferences() | -> void
 *   parent: GameObject -> childName: string -> | FindChild() | -> hijo: GameObject
 *   parent: GameObject -> childName: string -> | FindChildText() | -> texto: TMP_Text
 *   kind: FruitKind -> | TryRegisterFruit() | -> aceptada: bool
 *   | RefreshProgressUI() | -> void
 *   | CountMissingFruits() | -> faltan: int
 *   missing: int -> | FormatMissingFruits() | -> texto: string
 *   | CacheHintReferences() | -> void
 *   value: string -> | IsMissingFruitsLabel() | -> esPista: bool
 *   start: Transform -> | FindDialogRoot() | -> dialogo: GameObject
 *   objectName: string -> | FindSceneObject() | -> objeto: GameObject
 *   text: TMP_Text -> iconoFalta: GameObject -> iconoCompleto: GameObject -> count: int -> goal: int -> | SetCounter() | -> void
 */

// Tipos de fruta que la sartén puede registrar. Cada uno tiene su propio objetivo.
public enum FruitKind
{
    Banana,
    Orange,
    Pineapple
}

public class FruitProgressController : MonoBehaviour
{
    private const int BananaGoal = 2;
    private const int OrangeGoal = 2;
    private const int PineappleGoal = 1;
    private const int EmptyCount = 0;

    [Header("Paneles de ingredientes")]
    [SerializeField] private GameObject bananaPanel;
    [SerializeField] private GameObject orangePanel;
    [SerializeField] private GameObject pineapplePanel;

    [Header("Pista de ingredientes faltantes")]
    [SerializeField] private GameObject hintPanel;

    [Header("Resultado")]
    [SerializeField] private GameObject tarta;

    // Unidades ya aceptadas. Nunca superan el objetivo de su tipo.
    private int bananas;
    private int oranges;
    private int pineapples;

    private TMP_Text bananaText;
    private TMP_Text orangeText;
    private TMP_Text pineappleText;
    private TMP_Text hintText;
    private GameObject bananaMissing;
    private GameObject bananaComplete;
    private GameObject orangeMissing;
    private GameObject orangeComplete;
    private GameObject pineappleMissing;
    private GameObject pineappleComplete;

    // Avisa a otros paneles (por ejemplo el de salida) cuando cambia la receta.
    public event Action<bool> ProgressChanged;

    // La receta está completa solo cuando los tres objetivos se han cubierto.
    public bool IsComplete
    {
        get
        {
            return bananas >= BananaGoal &&
                   oranges >= OrangeGoal &&
                   pineapples >= PineappleGoal;
        }
    }

    private void Awake()
    {
        CacheCounterUIReferences();
        CacheHintReferences();
        if (tarta == null) tarta = FindSceneObject("TARTA");
        RefreshProgressUI();
    }

    // Guarda textos e iconos de cada fila para no buscarlos en cada fruta.
    private void CacheCounterUIReferences()
    {
        if (bananaPanel == null || orangePanel == null || pineapplePanel == null)
        {
            Debug.LogError(
                "Asigna los paneles de plátano, naranja y piña en el Inspector.",
                this);
        }

        bananaText = FindChildText(bananaPanel, "Text_Cantidad");
        orangeText = FindChildText(orangePanel, "Text_Cantidad");
        pineappleText = FindChildText(pineapplePanel, "Text_Cantidad");

        bananaMissing = FindChild(bananaPanel, "Icono_Falta");
        bananaComplete = FindChild(bananaPanel, "Icono_Completo");
        orangeMissing = FindChild(orangePanel, "Icono_Falta");
        orangeComplete = FindChild(orangePanel, "Icono_Completo");
        pineappleMissing = FindChild(pineapplePanel, "Icono_Falta");
        pineappleComplete = FindChild(pineapplePanel, "Icono_Completo");
    }

    // Busca un objeto de la escena por nombre, también si está desactivado.
    private static GameObject FindSceneObject(string objectName)
    {
        foreach (var transform in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (!transform.gameObject.scene.IsValid()) continue;
            if (transform.name != objectName) continue;
            return transform.gameObject;
        }

        Debug.LogWarning("No se encontró el objeto " + objectName + " en la escena.");
        return null;
    }

    private static GameObject FindChild(GameObject parent, string childName)
    {
        if (parent == null) return null;
        var child = parent.transform.Find(childName);
        return child == null ? null : child.gameObject;
    }

    private static TMP_Text FindChildText(GameObject parent, string childName)
    {
        var child = FindChild(parent, childName);
        return child == null ? null : child.GetComponent<TMP_Text>();
    }

    // Acepta la fruta solo si ese tipo aún no ha llegado a su objetivo.
    // Un tercer plátano, con objetivo 2, devuelve false y no cambia el panel.
    public bool TryRegisterFruit(FruitKind kind)
    {
        switch (kind)
        {
            case FruitKind.Banana:
                if (bananas >= BananaGoal) return false;
                bananas++;
                break;
            case FruitKind.Orange:
                if (oranges >= OrangeGoal) return false;
                oranges++;
                break;
            case FruitKind.Pineapple:
                if (pineapples >= PineappleGoal) return false;
                pineapples++;
                break;
            default:
                return false;
        }

        RefreshProgressUI();
        return true;
    }

    // Reescribe cantidades, ticks y el texto "Faltan N frutas".
    public void RefreshProgressUI()
    {
        SetCounter(bananaText, bananaMissing, bananaComplete, bananas, BananaGoal);
        SetCounter(orangeText, orangeMissing, orangeComplete, oranges, OrangeGoal);
        SetCounter(pineappleText, pineappleMissing, pineappleComplete, pineapples, PineappleGoal);

        int missing = CountMissingFruits();
        if (hintText != null) hintText.text = FormatMissingFruits(missing);
        // El diálogo se queda visible: o dice cuántas faltan, o que la receta ya está hecha.
        if (hintPanel != null) hintPanel.SetActive(true);
        // TARTA nace apagado. Se enciende solo cuando ya no falta ninguna fruta que cuente.
        if (tarta != null) tarta.SetActive(IsComplete);

        var callback = ProgressChanged;
        if (callback != null) callback(IsComplete);
    }

    // Suma lo que aún falta, cortando cada tipo en su objetivo.
    private int CountMissingFruits()
    {
        int counted =
            Math.Min(bananas, BananaGoal) +
            Math.Min(oranges, OrangeGoal) +
            Math.Min(pineapples, PineappleGoal);
        return (BananaGoal + OrangeGoal + PineappleGoal) - counted;
    }

    // Cero frutas: la receta está hecha. Una va en singular; el resto, en plural.
    private static string FormatMissingFruits(int missing)
    {
        if (missing == 0) return "Ya has terminado la receta";
        if (missing == 1) return "Falta 1 fruta";
        return "Faltan " + missing + " frutas";
    }

    // Busca el rótulo "Faltan N frutas" (o el texto antiguo) y el diálogo que lo contiene.
    private void CacheHintReferences()
    {
        if (hintText != null && hintPanel != null) return;

        foreach (var text in Resources.FindObjectsOfTypeAll<TMP_Text>())
        {
            if (!text.gameObject.scene.IsValid()) continue;
            if (!IsMissingFruitsLabel(text.text)) continue;

            if (hintText == null) hintText = text;
            if (hintPanel == null) hintPanel = FindDialogRoot(text.transform);
            if (hintText != null && hintPanel != null) return;
        }

        if (hintText == null)
        {
            Debug.LogWarning(
                "No se encontró el texto de frutas faltantes. Debe contener \"faltan\" y \"frutas\".",
                this);
        }
    }

    private static bool IsMissingFruitsLabel(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        string lower = value.ToLowerInvariant();
        if (lower.Contains("falta") && lower.Contains("fruta")) return true;
        // Rótulo anterior del mismo diálogo, por si la escena aún no se ha actualizado.
        return lower.Contains("alimento más");
    }

    // El diálogo es el ascendente con fondo Image y el toggle "Recargar marcador".
    private static GameObject FindDialogRoot(Transform start)
    {
        var t = start;
        while (t != null && t.parent != null)
        {
            t = t.parent;
            if (t.GetComponent<Image>() != null && t.GetComponentInChildren<Toggle>(true) != null)
                return t.gameObject;
        }
        return null;
    }

    // "X" si aún no hay ninguna. El tick (Icono_Completo) sale al llegar al objetivo.
    private static void SetCounter(TMP_Text text, GameObject missing, GameObject complete, int count, int goal)
    {
        if (text != null) text.text = count == EmptyCount ? "X" : count + "/" + goal;
        bool isComplete = count >= goal;
        if (missing != null) missing.SetActive(!isComplete);
        if (complete != null) complete.SetActive(isComplete);
    }
}
