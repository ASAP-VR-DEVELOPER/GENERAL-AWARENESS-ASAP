using UnityEngine;

public class WristCanvasController : MonoBehaviour
{
    [Header("References")]
    public GameObject instructionCanvas;        // Canvas above left controller
    public Transform leftHandController;        // Left Controller Transform

    [Header("Wrist Pose Detection")]
    [Tooltip("How much the controller should tilt down (like checking a watch)")]
    public float showThreshold = 0.2f;   // Must tilt further down

    [Tooltip("Max allowed upward pointing (prevent showing when hand is raised)")]
    public float maxUpwardPointing = 0.5f; // 0.5 = about 60° angle

    private bool isCanvasVisible = false;

    void Update()
    {
        if (leftHandController == null || instructionCanvas == null)
        {
            Debug.LogWarning("Missing references!");
            return;
        }

        // How vertical the wrist is (palm facing up/down)
        float wristUpAmount = Vector3.Dot(leftHandController.up, Vector3.up);

        // How much the controller is pointing upward (like raising hand)
        float forwardUpDot = Vector3.Dot(leftHandController.forward, Vector3.up);

        // Show only when tilted AND not pointing up vertically
        if (!isCanvasVisible && wristUpAmount < showThreshold && forwardUpDot < maxUpwardPointing)
        {
            instructionCanvas.SetActive(true);
            isCanvasVisible = true;
        }
        // Hide if wrist is upright or pointing up
        else if (isCanvasVisible && (wristUpAmount > showThreshold || forwardUpDot > maxUpwardPointing))
        {
            instructionCanvas.SetActive(false);
            isCanvasVisible = false;
        }
    }
}
