using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Necesario para usar el componente Image

public class GameController : MonoBehaviour
{
    // Elementos de la UI
    public TextMeshProUGUI targetName;
    public TextMeshProUGUI scoreText;

    // --- NUEVAS VARIABLES PARA LAS IMÁGENES DE VIDAS ---
    [Header("Configuración de Vidas con Sprites")]
    public Image[] heartImages; // Array para las referencias de los componentes Image de los corazones
    public Sprite fullHeartSprite; // Sprite de corazón lleno (Asignar en Inspector)
    public Sprite emptyHeartSprite; // Sprite de corazón vacío (Asignar en Inspector)

    // Opciones de Targets (Personajes)
    private List<string> opcionesBuscar = new List<string>() { "peach", "daisy", "luigi", "mario", "hammer", "huesitos", "yoshi", "toad", "waluigi", "wario" };

    // Variables de estado del juego
    private string targetABuscar;
    public int vidas = 3;
    public int puntuacion = 0;

    [Header("Configuración de Transiciones")]
    public float tiempoEfecto = 0.8f; // Tiempo de duración del efecto de fundido

    // **VARIABLE CLAVE PARA EL CONTROL DE FLUJO**
    private bool targetActualEncontrado = false;

    // Bandera para controlar si ya se ha penalizado un target incorrecto.
    private bool targetIncorrectoPenalizado = false;

    // --- Métodos de Inicialización y UI ---

    void Start()
    {
        generaSiguienteTarget();
        ActualizaUI();
    }

    void ActualizaUI()
    {
        targetName.text = "Busca a " + targetABuscar;
        scoreText.text = puntuacion + " puntos";

        // LÓGICA QUE DIBUJA LOS CORAZONES SEGÚN LA VARIABLE 'vidas'
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < vidas)
            {
                // Corazón Lleno (i=0, 1, 2... si vidas es 3)
                heartImages[i].sprite = fullHeartSprite;
            }
            else
            {
                // Corazón Vacío (i=2 si vidas es 2, i=1, 2 si vidas es 1, etc.)
                heartImages[i].sprite = emptyHeartSprite;
            }
        }
    }

    void generaSiguienteTarget()
    {
        int posAleatorio = Random.Range(0, opcionesBuscar.Count);
        targetABuscar = opcionesBuscar[posAleatorio];
    }


    public void OnTargetFound(string targetReconocido)
    {
        // 1. Si el target correcto ya fue encontrado, ignoramos la llamada
        if (targetActualEncontrado) return;

        // 2. Comprobación del Target
        if (targetReconocido == targetABuscar)
        {
            // Lógica para target CORRECTO
            targetActualEncontrado = true;
            targetIncorrectoPenalizado = false;
            puntuacion += 10;

            if (puntuacion >= 40)
            {
                Victory();
                return;
            }
        }
        else
        {
            // Target INCORRECTO
            if (!targetIncorrectoPenalizado)
            {
                // 1. RESTA DE VIDA
                vidas--;

                targetIncorrectoPenalizado = true;

                if (vidas <= 0)
                {
                    GameOver();
                }
            }
        }

        // 2. LLAMADA CRÍTICA: Se ejecuta después de restar la vida para reflejar el cambio visual.
        ActualizaUI();
    }

    public void OnTargetLost(string targetPerdido)
    {
        if (targetPerdido == targetABuscar && targetActualEncontrado)
        {
            targetActualEncontrado = false;
            targetIncorrectoPenalizado = false;
            generaSiguienteTarget();
            ActualizaUI();
        }

        // Se resetea la bandera para permitir una nueva penalización si se pone otro target incorrecto
        if (targetPerdido != targetABuscar && targetIncorrectoPenalizado)
        {
            targetIncorrectoPenalizado = false;
        }
    }

    // --- Métodos de Finalización de Juego (Con Transición) ---

    void GameOver()
    {
        SceneManager.LoadScene(4);
    }

    void Victory()
    {
        SceneManager.LoadScene(3);

    }
}