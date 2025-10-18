using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float speed; //platform speed
    [SerializeField] private Transform pointA, pointB; //platform will move between these points -> need to be added in editor
    private Vector3 _targetPosition;
    private Vector3 _lastPosition;
    public Vector3 platformVelocity {get; private set;}

    // Start is called before the first frame update
    void Start()
    {
        _targetPosition = pointA.position; //used to set to which side platform will move first
        _lastPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        platformVelocity = (transform.position - _lastPosition) / Time.deltaTime;
        _lastPosition = transform.position;
        
        if (Vector2.Distance(transform.position, pointA.position) < 0.2f)
        {
            _targetPosition = pointB.position;
        }

        if (Vector2.Distance(transform.position, pointB.position) < 0.2f)
        {
            _targetPosition = pointA.position;
        }
        
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, speed * Time.deltaTime);
    }
}
