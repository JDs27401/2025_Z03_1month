using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] protected float speed; //platform speed
    [SerializeField] protected Transform pointA, pointB; //platform will move between these points -> need to be added in editor
    protected Vector3 _targetPosition;
    protected Vector3 _lastPosition;
    public Vector3 platformVelocity {get; private set;}

    protected float _horizontal;

    // Start is called before the first frame update
    protected void Start()
    {
        _targetPosition = pointA.position; //used to set to which side platform will move first
        _lastPosition = transform.position;
    }

    // Update is called once per frame
    protected void FixedUpdate()
    {
        platformVelocity = (transform.position - _lastPosition) / Time.deltaTime;
        _lastPosition = transform.position;
        
        if (Vector2.Distance(transform.position, pointA.position) < 0.2f)
        {
            _targetPosition = pointB.position;
            _horizontal = -1f;
        }

        if (Vector2.Distance(transform.position, pointB.position) < 0.2f)
        {
            _targetPosition = pointA.position;
            _horizontal = 1f;
        }
        
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, speed * Time.deltaTime);
    }
}
