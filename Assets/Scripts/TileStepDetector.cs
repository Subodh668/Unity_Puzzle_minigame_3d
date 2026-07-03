// Attach to the StepDetector child GameObject inside the FallingTile prefab.

using UnityEngine;

public class TileStepDetector : MonoBehaviour
{
    private FallingTile parentTile;

    void Start()
    {
        parentTile = GetComponentInParent<FallingTile>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            parentTile.TriggerFall();
    }
}