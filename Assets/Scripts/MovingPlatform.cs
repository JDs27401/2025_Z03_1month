using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float speed; //platform speed
    [SerializeField] private Transform pointA, pointB; //platform will move between these points -> need to be added in editor
    private Vector3 targetPosition;
    
    // Start is called before the first frame update
    void Start()
    {
        targetPosition = pointA.position; //used to set to which side platform will move first
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, pointA.position) < 0.2f)
        {
            targetPosition = pointB.position;
        }

        if (Vector2.Distance(transform.position, pointB.position) < 0.2f)
        {
            targetPosition = pointA.position;
        }
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

    //functions related to player movement when on the platform
    private void OnCollisionEnter2D(Collision2D collision)
    {
        collision.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(null);
    }
}
