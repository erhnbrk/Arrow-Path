using System;
using System.Collections.Generic;
using ArrowPath.Player.Components;
using UnityEngine;

namespace Environment.Moving_Platform
{
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private List<Transform> waypoints;
        [SerializeField] private float speed = 2f;
        
        [Header("Settings")]
        [SerializeField] private bool loop = true;
        [SerializeField] private bool startActive;
        
        private int _currentWaypointIndex = 0;
        private bool _isActive = true;
        private Rigidbody2D _rigidbody2D;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        // Toggle the platform's movement
        public void ToggleMovement()
        {
            _isActive = !_isActive;
        }
        
        private void FixedUpdate()
        {
            if (!_isActive || waypoints.Count == 0) return;

            MovePlatform();
        }
        
        private void MovePlatform()
        {
            Transform _targetWaypoint = waypoints[_currentWaypointIndex];
            Vector3 _direction = (_targetWaypoint.position - transform.position).normalized;

            // Move the platform towards the target waypoint
            _rigidbody2D.linearVelocity = _direction * speed;

            if (!(Vector3.Distance(transform.position, _targetWaypoint.position) < 0.1f)) return;
            _currentWaypointIndex++;
            if (_currentWaypointIndex < waypoints.Count) return;
            if (loop)
            {
                _currentWaypointIndex = 0;
            }
            else
            {
                _isActive = false; // Stop moving if not looping
            }
        }
    }
}