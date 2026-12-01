using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RespawnOnThrow : MonoBehaviour
{
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Rigidbody rb;

    [Header("Respawn Settings")]
    public float respawnDelay = 3f;     
    public float maxDistance = 10f;      

    private XRGrabInteractable grabInteractable;
    private bool isGrabbed = false;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        CancelInvoke(nameof(CheckRespawn));  // stop any respawn checks while holding
    }

    void OnReleased(SelectExitEventArgs args)
    {
        isGrabbed = false;
        Invoke(nameof(CheckRespawn), respawnDelay);
    }

    void CheckRespawn()
    {
        if (isGrabbed) return;

        // If object has gone too far, or after delay, reset
        if (Vector3.Distance(transform.position, originalPosition) > maxDistance)
        {
            Respawn();
        }
        else
        {
            // Keep checking until it goes far enough
            Invoke(nameof(CheckRespawn), respawnDelay);
        }
    }

    void Respawn()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(originalPosition, originalRotation);
    }
}
