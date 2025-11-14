using System;
using Environment.Rope;
using UnityEngine;

public class RopeAttachment : MonoBehaviour
{
    [SerializeField] private Transform attachmentPointTransform; 
    [SerializeField] private Rope attachedRope;
    private Rigidbody2D _body;
    private Vector2 _attachmentPoint;

    private void Awake()
    {
        _attachmentPoint = transform.InverseTransformPoint(attachmentPointTransform.position);
        _body = GetComponent<Rigidbody2D>();
    }
    
    public void SetPosition(Vector2 pos)
    {
        var _posBefore = _body.position;
        var _posAfter = pos;
        var _vel = (_posAfter - _posBefore) ;

        var _tangent = pos - _body.position;
        var _angles = Mathf.Atan2(_tangent.y, _tangent.x);
        
        _body.linearVelocity += _vel;
        //transform.rotation = Quaternion.Euler(0, 0, _angles);
    }

    public Vector2 GetBodyPos() => _body.position;
}


