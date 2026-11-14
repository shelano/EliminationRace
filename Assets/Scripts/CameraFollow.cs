
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    public float minZoom = 5f;
    public float maxZoom = 9f;
    public float zoomStartDistance = 4f;
    public float zoomMaxDistance = 14f;

    public float smoothSpeed = 5f;
    public float zoomSpeed = 3f;

    private Camera cam;
    private float furthestX;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = minZoom;

        furthestX = transform.position.x;
    }

    void LateUpdate()
    {
        if (player1 == null || player2 == null)
            return;

        // Abstand der Spieler
        float distance = Mathf.Abs(
            player1.position.x - player2.position.x
        );

        // Zoom abhängig vom Abstand
        float zoomAmount = Mathf.InverseLerp(
            zoomStartDistance,
            zoomMaxDistance,
            distance
        );

        float targetZoom = Mathf.Lerp(
            minZoom,
            maxZoom,
            zoomAmount
        );

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            Mathf.Clamp01(zoomSpeed * Time.deltaTime)
        );

        // Mittelpunkt zwischen beiden Spielern
        float middleX = (
            player1.position.x + player2.position.x
        ) / 2f;

        // Kamera nur nach rechts bewegen
        furthestX = Mathf.Max(furthestX, middleX);

        Vector3 targetPosition = new Vector3(
            furthestX,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Mathf.Clamp01(smoothSpeed * Time.deltaTime)
        );
    }
}
