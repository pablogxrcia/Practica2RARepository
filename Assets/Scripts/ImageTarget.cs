using UnityEngine;
using Vuforia;
public class ImageTargetHandler : MonoBehaviour
{
    private ObserverBehaviour observer;
    private GameController gameController;

    void Start()
    {
        observer = GetComponent<ObserverBehaviour>();
        gameController = FindFirstObjectByType<GameController>();
        if (observer)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            // Target Encontrado/Visto
            gameController.OnTargetFound(behaviour.TargetName);
        }
        else if (status.Status == Status.NO_POSE)
        {
            // Target Perdido
            gameController.OnTargetLost(behaviour.TargetName);
        }
        // Puedes ignorar Status.NO_DETECTION si quieres
    }
}