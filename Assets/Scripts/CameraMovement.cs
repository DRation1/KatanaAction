using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject Player;
    public GameObject Camera;

    private Vector2 offset;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.transform.position.x >= 0)
        {
            Camera.transform.position = new Vector3(Player.transform.position.x, Camera.transform.position.y, Camera.transform.position.z);
            Debug.Log("Start tracking");
        }

    }
}
