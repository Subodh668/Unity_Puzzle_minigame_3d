// CeilingBlockDamage.cs
// Attach to each ceiling block cube prefab.
// Kills player if hit while the block is falling (not kinematic).

using UnityEngine;

public class CeilingBlockDamage : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision col)
    {
        if (!col.gameObject.CompareTag("Player")) return;
        if (rb.isKinematic) return;   // only damages when actually falling

        HintUI.instance?.ShowHint("Crushed by the ceiling! Watch the plate.", 2f);
        GameManager.instance?.RespawnPlayer();
    }
}