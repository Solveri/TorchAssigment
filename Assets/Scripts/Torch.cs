using UnityEngine;

/// <summary>
/// Represents a single torch. Once lit, it stays lit.
/// Attach alongside a child Light component.
/// </summary>
public class Torch : MonoBehaviour
{
    [Header("State")]
    [SerializeField] private bool isLit = false;

    [Header("Visual")]
    [SerializeField] private Light torchLight;
    [SerializeField] private Color litColor = Color.yellow;
    [SerializeField] private float litIntensity = 2f;

    [Header("Interaction")]
    [SerializeField] private float interactionRadius = 2f;

    public bool IsLit => isLit;
    public float InteractionRadius => interactionRadius;

    private void Awake()
    {
        if (torchLight == null)
            torchLight = GetComponentInChildren<Light>();
        ApplyVisualState();
    }

    /// <summary>Lights the torch. Idempotent — calling twice has no effect.</summary>
    public void Light()
    {
        if (isLit) return;
        isLit = true;
        ApplyVisualState();
    }

    /// <summary>Returns true when the player is within interaction radius.</summary>
    public bool IsPlayerInRange(Vector3 playerPosition)
    {
        return Vector3.Distance(transform.position, playerPosition) <= interactionRadius;
    }

    private void ApplyVisualState()
    {
        if (torchLight == null) return;
        torchLight.enabled = isLit;
        torchLight.color   = litColor;
        torchLight.intensity = litIntensity;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
