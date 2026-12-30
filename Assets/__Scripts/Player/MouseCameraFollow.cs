using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MouseCameraFollow : MonoBehaviour, ILevelStartHandler
{
    [SerializeField] float threshHoldX;
    [SerializeField] float threshHoldY;
    [SerializeField] float yScale, xScale;
    [SerializeField] Transform player;
    [SerializeField] Unity.Cinemachine.CinemachineVirtualCamera cmVcam;
    Camera cam;

    Vector2 mousePosWorld;
    Vector2 mousePosScreen;

    void Start()
    {
        cmVcam.Follow = player;

        cam = Camera.main;
    }

    public void OnLevelStarted()
    {
        cmVcam.Follow = transform;
    }

    void Update()
    {
        mousePosScreen = Input.mousePosition;

        mousePosScreen.x = Mathf.Clamp(mousePosScreen.x, 0, Screen.width);
        mousePosScreen.y = Mathf.Clamp(mousePosScreen.y, 0, Screen.height);

        mousePosWorld = cam.ScreenToWorldPoint(mousePosScreen);

        var fromPlayerToCursor = mousePosWorld - (Vector2)player.position;

        fromPlayerToCursor.x *= xScale;
        fromPlayerToCursor.y *= yScale;

        transform.position = (Vector2)player.position + fromPlayerToCursor;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(player.position, new Vector3(threshHoldX, threshHoldX, 0));
    }
}
