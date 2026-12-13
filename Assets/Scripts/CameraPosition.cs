using UnityEngine;

public class CameraPosition : MonoBehaviour
{
    public Transform CameraPos;

    private void Update()
    {
        transform.position = CameraPos.position;
    }
}
