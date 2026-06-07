using UnityEngine;

/// <summary>
/// Attach to the Player. Scans for nearby torches each frame;
/// when the player presses E while in range, the torch is lit.
/// </summary>
public class TorchInteraction : MonoBehaviour
{
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private Torch _nearbyTorch;

    private void Update()
    {
        _nearbyTorch = FindNearbyTorch();

        if (_nearbyTorch != null && Input.GetKeyDown(interactKey))
            _nearbyTorch.Light();
    }

    /// <summary>Returns the closest unlit torch in range, or null.</summary>
    public Torch FindNearbyTorch()
    {
        Torch[] allTorches = FindObjectsOfType<Torch>();
        Torch closest = null;
        float closestDist = float.MaxValue;

        foreach (Torch t in allTorches)
        {
            if (t.IsLit) continue;
            float dist = Vector3.Distance(transform.position, t.transform.position);
            if (dist <= t.InteractionRadius && dist < closestDist)
            {
                closest = t;
                closestDist = dist;
            }
        }
        return closest;
    }

    /// <summary>Exposed for testing — directly attempt to light nearby torch.</summary>
    public void TryInteract()
    {
        Torch torch = FindNearbyTorch();
        if (torch != null)
            torch.Light();
    }
}
