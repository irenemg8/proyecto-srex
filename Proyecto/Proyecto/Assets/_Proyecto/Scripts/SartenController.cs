using System.Collections.Generic;
using UnityEngine;

/*
 * Diseño de clase: SartenController
 * Detecta la fruta que entra en el trigger de la sartén, la registra
 * en la receta y la retira de la escena.
 *
 * Este componente tiene que estar en el objeto del collider (SartenSensor):
 * OnTriggerEnter solo se dispara en los scripts de ese GameObject.
 *
 * Atributos
 *   progress: FruitProgressController
 *   fryingAudio: AudioSource
 *   acceptedFruit: HashSet<int>
 *
 * Operaciones
 *   | Awake() | -> void
 *   other: Collider -> | OnTriggerEnter() | -> void
 */

public class SartenController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private FruitProgressController progress;
    [SerializeField] private AudioSource fryingAudio;

    // Evita registrar dos veces el mismo objeto si el trigger se dispara de nuevo.
    private readonly HashSet<int> acceptedFruit = new HashSet<int>();

    private void Awake()
    {
        if (progress == null || fryingAudio == null)
        {
            Debug.LogError(
                "Asigna FruitProgressController y el AudioSource de fritura en el Inspector.",
                this);
        }
    }

    // Traduce la etiqueta de la fruta, y solo destruye las que la receta todavía acepta.
    private void OnTriggerEnter(Collider other)
    {
        if (other == null || progress == null) return;

        // El collider puede ser un hijo. La fruta es el rigidbody, si lo tiene.
        var body = other.attachedRigidbody;
        var fruit = body != null ? body.gameObject : other.gameObject;
        int id = fruit.GetInstanceID();
        if (acceptedFruit.Contains(id)) return;

        FruitKind kind;
        if (fruit.CompareTag("Platano")) kind = FruitKind.Banana;
        else if (fruit.CompareTag("Naranja")) kind = FruitKind.Orange;
        else if (fruit.CompareTag("Pina")) kind = FruitKind.Pineapple;
        else return;

        // TryRegisterFruit devuelve false si ese tipo ya está completo.
        if (!progress.TryRegisterFruit(kind)) return;

        acceptedFruit.Add(id);
        if (fryingAudio != null && fryingAudio.clip != null)
            fryingAudio.PlayOneShot(fryingAudio.clip);

        Destroy(fruit);
    }
}
