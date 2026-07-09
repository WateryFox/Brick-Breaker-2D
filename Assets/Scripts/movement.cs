using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float maxX = 11f;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    Vector3 pos;
    // Update is called once per frame
    void Update()
    {
        pos = transform.position;
        pos.x += Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
        transform.position = pos;
    }
}