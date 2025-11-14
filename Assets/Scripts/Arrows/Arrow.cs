using System;
using MoreMountains.Feedbacks;
using UnityEngine;
using ArrowPath.Utils;
using TeamCrackin.Interaction_System;

namespace ArrowPath.Player
{
    /// <summary>
    /// Placeholder arrow component
    /// </summary>
    public class Arrow : MonoBehaviour
    {
        [Header("Arrow Components")]
        [SerializeField] private MMF_Player arrowHitFeedback;
        [SerializeField] private Transform arrowHead;
        
        [Header("Ricochet Settings")]
        [SerializeField] private float ricochetEnergyBoost = 1.2f; // Velocity multiplier after bounce (boost for bouncy feel)
        [SerializeField] private LayerMask ricochetLayers = -1; // What surfaces can be ricocheted off (all layers by default)
        [SerializeField] private float minVelocityForRicochet = 0.1f; // Minimum speed to ricochet
        [SerializeField] private float minBounceSpeed = 8f; // Minimum bounce velocity for satisfying bounces
        [SerializeField] private float maxBounceSpeed = 20f; // Maximum bounce speed to prevent chaos
        [SerializeField] private bool useSimpleBounce = false; // Use simpler, more predictable bounces
        
        [Header("Lifetime Management")]
        [SerializeField] private float lifeTime = 2f; // Total time before arrow starts fading
        [SerializeField] private float fadeOutDuration = 2f; // How long the fade-out takes
        [SerializeField] private float offScreenDestroyDelay = 1f; // Delay before destroying off-screen arrows
        
        // Arrow state
        private ArrowType _arrowType;
        private Vector3 _direction;
        private float _force;
        private int _ricochetCount;
        private int _remainingRicochets;
        private Rigidbody2D _rb;
        private bool _isStuck = false;
        private bool _canRicochet = true;
        private float _lastBounceTime;
        private Vector2 _lastGoodVelocity; // Track velocity before collision
        
        // Lifetime management
        private float _stuckTime;
        private FadeAndDestroy _fadeComponent;
        private Camera _mainCamera;
        
        private FixedJoint2D _joint;

        private void Awake()
        {
            _joint = GetComponent<FixedJoint2D>();
        }

        public void Initialize(ArrowType type, Vector3 dir, float f, int ricochets)
        {
            _arrowType = type;
            _direction = dir;
            _force = f;
            _ricochetCount = ricochets;
            
            _remainingRicochets = ricochets;
            
            // Get or add FadeAndDestroy component
            _fadeComponent = GetComponent<FadeAndDestroy>();
            if (_fadeComponent == null)
            {
                _fadeComponent = gameObject.AddComponent<FadeAndDestroy>();
            }
            
            // Get main camera for off-screen detection
            _mainCamera = Camera.main ?? FindFirstObjectByType<Camera>();
            
            // Get rigidbody component
            _rb = GetComponent<Rigidbody2D>();
            
            // Ensure rigidbody is set up properly for bouncing
            if (_rb != null)
            {
                _rb.bodyType = RigidbodyType2D.Dynamic;
                _rb.gravityScale = 1f; // Reduced gravity for better arrow flight
                _rb.linearDamping = 0f; // No air resistance for clean bounces
                _rb.angularDamping = 0f;
                
                // Apply initial force
                _rb.AddForce(_direction * _force, ForceMode2D.Impulse);
                
            }
            
            // Set rotation to match direction
            var _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(_angle, Vector3.forward);
        }
        
        // Public properties for UI/feedback
        public int RemainingRicochets => _remainingRicochets;
        public bool IsStuck => _isStuck;
        public ArrowType ArrowType => _arrowType;
        
        // Public methods for testing
        public void SetRicochetEnabled(bool enable) => _canRicochet = enable;
        public void SetRemainingRicochets(int count) => _remainingRicochets = count;
        
        private void Update()
        {
            // Handle lifetime management
            HandleLifetime();
            
            // Continuously rotate arrow to face its velocity direction
            if (_rb != null && _rb.linearVelocity.magnitude > 0.1f && !_isStuck)
            {
                var _velocity = _rb.linearVelocity;
                var _angle = Mathf.Atan2(_velocity.y, _velocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(_angle, Vector3.forward);
                
                // Store last good velocity (when moving fast enough)
                if (_velocity.magnitude > 2f)
                {
                    _lastGoodVelocity = _velocity;
                }
            }
            
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Don't stick to the player who shot the arrow
            if (collision.gameObject.CompareTag("Player"))
                return;
                
            // Check if we can ricochet
            if (CanRicochet(collision))
            {
                PerformRicochet(collision);
            }
            else
            {
                // Stick the arrow to the surface
                StickToSurface(collision);
            }
        }
        
        private bool CanRicochet(Collision2D collision)
        {
            // Check basic conditions for ricochet
            if (_isStuck || !_canRicochet || _remainingRicochets <= 0) 
                return false;
            
            // Prevent multiple bounces in quick succession
            if (Time.time - _lastBounceTime < 0.1f)
                return false;
            
            // Check if velocity is high enough 
            if (_rb != null && _rb.linearVelocity.magnitude < minVelocityForRicochet) 
                return false;
            
            // Check if surface is in ricochet layers
            var _objectLayer = collision.gameObject.layer;
            var _layerMatch = (ricochetLayers.value & (1 << _objectLayer)) != 0;
            
            return _layerMatch;
        }
        
        private void PerformRicochet(Collision2D collision)
        {
            if (_rb == null) return;
            
            // Get the contact point and normal
            var _contact = collision.contacts[0];
            var _incomingVelocity = _rb.linearVelocity;
            
            // Use last good velocity if current velocity is too low
            if (_incomingVelocity.magnitude < 1f && _lastGoodVelocity.magnitude > 1f)
            {
                _incomingVelocity = _lastGoodVelocity;
            }
            
            var _normal = _contact.normal;
            
            // Ensure we have a proper normal vector
            if (_normal == Vector2.zero)
            {
                // Fallback: use collision object's position to calculate normal
                Vector2 _collisionDirection = (transform.position - collision.transform.position).normalized;
                _normal = _collisionDirection;
            }
            
            Vector2 _ricochetDirection;
            float _newSpeed;
            
            if (useSimpleBounce)
            {
                // Simple bounce: just reverse the appropriate component
                _ricochetDirection = _incomingVelocity;
                
                // If hitting a mostly vertical surface, reverse X
                if (Mathf.Abs(_normal.x) > Mathf.Abs(_normal.y))
                {
                    _ricochetDirection.x = -_ricochetDirection.x;
                }
                // If hitting a mostly horizontal surface, reverse Y
                else
                {
                    _ricochetDirection.y = -_ricochetDirection.y;
                }
                
                _newSpeed = _ricochetDirection.magnitude * ricochetEnergyBoost;
            }
            else
            {
                // Physics-based reflection
                _ricochetDirection = Vector2.Reflect(_incomingVelocity, _normal);
                _newSpeed = _incomingVelocity.magnitude * ricochetEnergyBoost;
            }
            
            // Clamp to satisfying bounce range
            _newSpeed = Mathf.Clamp(_newSpeed, minBounceSpeed, maxBounceSpeed);
            
            // Apply the bouncy velocity
            var _finalVelocity = _ricochetDirection.normalized * _newSpeed;
            
            // Force the velocity immediately and aggressively
            _rb.linearVelocity = Vector2.zero; // Clear any existing velocity
            _rb.angularVelocity = 0f; // Clear rotation
            
            // Push arrow away from surface MORE aggressively
            transform.position += (Vector3)(_normal * 0.2f);
            
            // Apply the bounce velocity with AddForce for more reliable physics
            _rb.AddForce(_finalVelocity, ForceMode2D.Impulse);
            
            // Also set velocity directly as backup
            _rb.linearVelocity = _finalVelocity;
            
            // Record bounce time to prevent multiple bounces
            _lastBounceTime = Time.time;
            
            // Update arrow rotation to face new direction  
            var _angle = Mathf.Atan2(_ricochetDirection.y, _ricochetDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(_angle, Vector3.forward);
            
            // Decrease remaining ricochets
            _remainingRicochets--;
            
            // Play ricochet feedback
            arrowHitFeedback?.PlayFeedbacks(_contact.point);
            
        }
        
        private void StickToSurface(Collision2D collision)
        {
            var _interactor = GetComponent<Interactor>();
            if(_interactor) _interactor.enabled = false; // Disable further updates to prevent movement
            
            enabled = false; // Disable further updates to prevent movement
            if (_isStuck) return;
            if (collision.gameObject.layer != LayerMask.NameToLayer("Ground")) return;
            
            _stuckTime = Time.time;
            _isStuck = true;
            _canRicochet = false; // No more ricochets once stuck
            
            
            
            // Stop all physics movement
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
                _rb.angularVelocity = 0f;
            }
            
            // Penetrate slightly into surface for visual feedback
            if (collision.contacts.Length > 0)
            {
                var _penetrationDirection = -collision.contacts[0].normal;
                transform.position += (Vector3)(_penetrationDirection * 0.1f);
            }
            
            _joint.enabled = true; // Enable joint to keep arrow in place
            _joint.connectedBody = collision.rigidbody; // Connect to the surface
            
            arrowHitFeedback?.PlayFeedbacks(arrowHead.position);
        }
        
        private void HandleLifetime()
        {
            if (!_isStuck) return;
            if (_fadeComponent.IsDestroyed) return;
            
            var _timeStuck = Time.time - _stuckTime;
            
            // Check if arrow is off-screen and destroy with delay
            if (IsOffScreen())
            {
                if (!_fadeComponent.IsFading)
                {
                    StartFadeOut();
                }
                return;
            }
            
            // Start fading after lifetime expires
            if (!_fadeComponent.IsFading && _timeStuck >= lifeTime)
            {
                StartFadeOut();
            }
        }
        
        private bool IsOffScreen()
        {
            if (_mainCamera == null) return false;
            
            var _screenPoint = _mainCamera.WorldToViewportPoint(transform.position);
            
            // Add buffer zone - consider off-screen if completely outside viewport
            return _screenPoint.x < -0.1f || _screenPoint.x > 1.1f || 
                   _screenPoint.y < -0.1f || _screenPoint.y > 1.1f;
        }
        
        private void StartFadeOut()
        {
            if (_fadeComponent.IsFading) return;
            
            // If stuck, use shorter fade duration
            var _duration = _isStuck ? fadeOutDuration * 0.5f : fadeOutDuration;
            
            _fadeComponent.StartFade(_duration);
        }
        
    }
}