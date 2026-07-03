// Attach to each tile cube. Tile falls when player steps on it, resets after delay.

using UnityEngine;
using System.Collections;

public class FallingTile : MonoBehaviour
{
    public float fallDelay = 0.8f;
    public float resetDelay = 3f;

    private Vector3 startPos;
    private Rigidbody rb;
    private bool triggered = false;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    public void TriggerFall()
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(FallAndReset());
    }

    IEnumerator FallAndReset()
    {
        yield return new WaitForSeconds(fallDelay);
        rb.isKinematic = false;         // tile drops

        yield return new WaitForSeconds(resetDelay);
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        transform.position = startPos;
        triggered = false;
    }
}