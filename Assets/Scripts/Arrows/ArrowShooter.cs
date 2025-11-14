using ArrowPath.Player;
using ArrowPath.Player.Components;
using ArrowPath.Utils;
using UnityEngine;

public class ArrowShooter : MonoBehaviour
{
    public ArrowManager arrowManager;
    private InputHandler _inputHandler;
    private LineRenderer _lineRenderer;
    private LookAtMouse _lookAtMouse;
    
    private float _power;
    private Vector2 _aimDirection;
    private Vector2 AimStartPosition => _inputHandler.AimStartPosition;
    private Vector2 AimEndPosition => _inputHandler.AimInput;
    private bool _isAiming;
    
    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _lineRenderer = GetComponent<LineRenderer>();
        _lookAtMouse = GetComponentInChildren<LookAtMouse>();
    }

    private void Update()
    {
        if (_inputHandler.StartAimingInput)
        {
            _lookAtMouse.EnableLookAt = false;
            _isAiming = true;
            
            this._aimDirection = (AimStartPosition - AimEndPosition).normalized;
            _power = Helpers.Map((AimStartPosition - AimEndPosition).magnitude, 0, 100, 10, 20);
            
            _lineRenderer.enabled = true;
            _lineRenderer.SetPosition(0, transform.position);
            _lineRenderer.SetPosition(1, transform.position + (Vector3)this._aimDirection * _power / 5);
            
            var _lookAtDirection = new Vector3(_aimDirection.x, _aimDirection.y, 0f);
            _lookAtMouse.transform.right = _lookAtDirection;
        }

        if (_inputHandler.StartAimingInput || !_isAiming) return;
        if((AimStartPosition - AimEndPosition).magnitude > 50)
            arrowManager.FireArrow(_aimDirection, _power, false);
        _lookAtMouse.EnableLookAt = true;
        _isAiming = false;
        _lineRenderer.enabled = false;
    }
    
}
