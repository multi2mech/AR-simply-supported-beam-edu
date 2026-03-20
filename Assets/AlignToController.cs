using UnityEngine;

public class AlignToController : MonoBehaviour
{
    [Header("Target")]
    public Transform controller; // assegna qui il controller (Left/Right)

    [Header("Offset Settings")]
    public Vector3 positionOffset = new Vector3(0.1f, 0.05f, 0.2f);

    [Header("Rotation")]
    public bool matchRotation = true;

    void Update()
    {
        if (controller == null) return;

        // Posizione con offset nello spazio del controller
        transform.position = controller.TransformPoint(positionOffset);

        // Rotazione (opzionale)
        if (matchRotation)
        {
            transform.rotation = controller.rotation;
        }
    }
}