using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class CameraControler : MonoBehaviour
{
    private float  CameraSpeed = 30f ;
    private float minZ = -50f;
    private float maxZ = 15f;
    private float minX = -30f;
    private float maxX = 100f;
    private float scrollSpeed = 5f ;
    private float minY = 10f ;
    private float maxY = 80f ;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        { transform.Translate(Vector3.back * CameraSpeed * Time.deltaTime, Space.World); }
        if (Input.GetKey(KeyCode.S))
        { transform.Translate(Vector3.forward * CameraSpeed * Time.deltaTime, Space.World); }
        if (Input.GetKey(KeyCode.A))
        { transform.Translate(Vector3.right * CameraSpeed * Time.deltaTime, Space.World); }
        if (Input.GetKey(KeyCode.D))
        { transform.Translate(Vector3.left * CameraSpeed * Time.deltaTime, Space.World); }
        Vector3 pos = transform.position;
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        pos.y -= scroll * 1000 * scrollSpeed * Time.deltaTime;
		pos.y = Mathf.Clamp(pos.y, minY, maxY);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }
}
