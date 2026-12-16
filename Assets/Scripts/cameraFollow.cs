using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;               // Referència al transform del jugador
    public float smoothSpeed = 0.125f;     // Velocitat de seguiment suau
    public Vector3 offset = new Vector3(0, 0); // Offset en X i Y per ajustar la posició relativa

    private void LateUpdate()
    {
        Vector3 desiredPosition = new Vector3(player.position.x + offset.x, player.position.y + offset.y, -10f);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
