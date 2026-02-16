using UnityEngine;

public class SideCameraFollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;
    public float followSpeed = 5f;

    void LateUpdate()
    {
        if (player1 == null || player2 == null)
            return;

        // Midpoint between fighters
        Vector3 midpoint = (player1.position + player2.position) / 2f;

        // Keep camera's own X/Y rotation and distance
        Vector3 targetPos = new Vector3(transform.position.x, transform.position.y, midpoint.z);

        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
    }
}