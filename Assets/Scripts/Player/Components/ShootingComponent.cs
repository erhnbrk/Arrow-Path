using UnityEngine;

namespace ArrowPath.Player.Components
{
    /// <summary>
    /// Handles shooting mechanics
    /// Can be used by any character that needs to shoot projectiles
    /// </summary>
    public class ShootingComponent : MonoBehaviour
    {
        [Header("Shooting Settings")]
        [SerializeField] private bool ricochetEnabled = true;
        
        private AimingComponent _aimingComponent;
        private ArrowManager _arrowManager;
        private bool _isShooting = false;
        
        public bool IsShooting => _isShooting;
        public bool RicochetEnabled => ricochetEnabled;
        
        private void Awake()
        {
            _aimingComponent = GetComponent<AimingComponent>();
            _arrowManager = GetComponent<ArrowManager>();
        }
        
        public void SetRicochetEnabled(bool enabled)
        {
            ricochetEnabled = enabled;
        }
        
        public void StartShooting()
        {
            if (_aimingComponent == null || !_aimingComponent.IsAiming) return;
            
            _isShooting = true;
        }
        
        public void EndShooting()
        {
            _isShooting = false;
        }
        
        public void FireArrow()
        {
            if (_arrowManager == null || _aimingComponent == null) return;
            
            var _direction = _aimingComponent.AimDirection;
            var _power = _aimingComponent.AimPower;
            
            // Fire the arrow
            _arrowManager.FireArrow(_direction, _power, ricochetEnabled);
            
            // Stop aiming after shooting
            if (_aimingComponent != null)
            {
                _aimingComponent.StopAiming();
            }
            
            EndShooting();
        }
    }
}