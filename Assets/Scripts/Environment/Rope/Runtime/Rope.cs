using System;
using System.Collections.Generic;
using Environment.Seperating_Axis_Theorem;
using UnityEngine;

namespace Environment.Rope
{
    /// <summary>
    /// Individual rope that can be simulated independently
    /// </summary>
    public partial class Rope : MonoBehaviour
    {
        [Header("Rope Settings")] [SerializeField]
        private float pointSize = 0.1f;

        [SerializeField] private float stickWidth = 0.1f;
        [SerializeField] private Material lineMaterial;
        [SerializeField] private GameObject pointPrefab;

        [Header("Cloth Generation")] 
        [SerializeField] private bool generateCloth;
        [SerializeField] private int clothWidth = 10;
        [SerializeField] private int clothHeight = 10;
        [SerializeField] private float clothSpacing = 0.5f;

        [SerializeField] private List<Transform> path;
        [SerializeField] private RopeAttachment body;
        
        // Rope components
        private readonly HashSet<Point> _points = new();
        private readonly HashSet<Stick> _sticks = new();

        // Components to remove
        private readonly HashSet<Point> _pointsToRemove = new();
        private readonly HashSet<Stick> _sticksToRemove = new();

        // Points and sticks that are being created (not yet in simulation)
        private readonly HashSet<Point> _pointsToAdd = new();
        private readonly HashSet<Stick> _sticksToAdd = new();
        private bool _readyToAddToSimulation;
        
        // Rope Bounds
        private float _minX;
        private float _maxX;
        private float _minY;
        private float _maxY;

        // Runtime state
        private bool _isInitialized;

        public HashSet<Point> Points => _points;
        public HashSet<Stick> Sticks => _sticks;
        public float PointSize => pointSize;
        public float StickWidth => stickWidth;
        public Material LineMaterial => lineMaterial;
        public GameObject PointPrefab => pointPrefab;
        
        
        private float _gravity;
        private float _tearLength;
        private int _numIterations;
        
        private void Start()
        {
            Initialize();
            var ropeSimulator = RopeSimulator.Instance;
            _tearLength = ropeSimulator.TearLength;
            _numIterations = ropeSimulator.NumIterations;
            _gravity = ropeSimulator.Gravity;
        }

        private void OnEnable()
        {
            if (RopeSimulator.Instance != null)
                RopeSimulator.Instance.RegisterRope(this);
        }

        private void OnDisable()
        {
            if (RopeSimulator.Instance != null)
                RopeSimulator.Instance.UnregisterRope(this);
        }

        private void OnDestroy()
        {
            ClearRope();
        }

        private void Initialize()
        {
            if (_isInitialized) return;

            _isInitialized = true;

            if (generateCloth)
            {
                GenerateCloth();
            }

            if (path.Count > 0)
            {
                CreateRopeFromPath(path);
            }
        }

        public void Simulate()
        {
            if (!RopeSimulator.Instance.IsSimulating) return;

            _sticksToRemove.Clear();
            _pointsToRemove.Clear();
            
            // Simulate points
            foreach (var _point in _points)
            {
                if (_point.isFixed) continue;

                // Point goes to the body
                var _attachedBody = _point.body;
                if(_attachedBody)
                {
                    var _bodyPos = _point.body.GetBodyPos();
                    _point.currentPos = _bodyPos;
                }
                
                
                var _posBeforeSimulation = _point.currentPos;
                var _velocity = _point.currentPos - _point.prevPos;

                // Apply motion
                _point.currentPos += _velocity;

                // Apply gravity
                var _gravityForce = Vector2.down * (_gravity * Time.fixedDeltaTime * Time.fixedDeltaTime);
                _point.currentPos += _gravityForce;

                _point.prevPos = _posBeforeSimulation;
                
                
            }
            ApplyConstraints();

            foreach (var _point in _points)
            {
                if (_point.isFixed) continue;

                // Point goes to the body
                var _attachedBody = _point.body;
                if(_attachedBody)
                {
                    _point.UpdateAttachedBodyVelocity();
                }
            }
            
            HandleCollisions();
            RemoveGarbage();

            // Add pending points and sticks to simulation
            if (_readyToAddToSimulation)
            {
                foreach (var _point in _pointsToAdd)
                {
                    _points.Add(_point);
                }

                foreach (var _stick in _sticksToAdd)
                {
                    _sticks.Add(_stick);
                }

                _pointsToAdd.Clear();
                _sticksToAdd.Clear();
                _readyToAddToSimulation = false;
            }

            // Update renderers
            UpdateRenderers();

            SetBoundaries();
        }

        private void SetBoundaries()
        {
            _minX = float.PositiveInfinity;
            _minY = float.PositiveInfinity;

            _maxX = float.NegativeInfinity;
            _maxY = float.NegativeInfinity;
            
            foreach (var _point in _points)
            {
                if (_point.currentPos.x < _minX) _minX = _point.currentPos.x;
                if (_point.currentPos.x > _maxX) _maxX = _point.currentPos.x;
                
                if (_point.currentPos.y < _minY) _minY = _point.currentPos.y;
                if (_point.currentPos.y > _maxY) _maxY = _point.currentPos.y;

            }
        }

        private void ApplyConstraints()
        {
            for (int _i = 0; _i < _numIterations; _i++)
            {
                foreach (var _stick in _sticks)
                {
                    var _distance = Vector2.Distance(_stick.pointA.currentPos, _stick.pointB.currentPos);

                    /*
                    if (_distance > _tearLength)
                    {
                        _sticksToRemove.Add(_stick);
                        continue;
                    }
                    */

                    var _difference = _stick.length - _distance;
                    var _correction = _difference / 2f;
                    var _direction = (_stick.pointA.currentPos - _stick.pointB.currentPos).normalized;

                    if (!_stick.pointA.isFixed)
                        _stick.pointA.currentPos += _direction * _correction;

                    if (!_stick.pointB.isFixed)
                        _stick.pointB.currentPos -= _direction * _correction;
                }
            }
        }

        private void HandleCollisions()
        {
            var _colliders = RopeSimulator.Instance.GetColliders();
            if (_colliders.Count == 0) return;
            foreach (var _col in _colliders)
            {
                foreach (var _point in _points)
                {
                    if(_col.GetType() == typeof(SATBoxCollider))
                    {
                        var boxCol = _col as SATBoxCollider;
                        if (Vector2.Distance(_point.currentPos, _col.transform.position) > boxCol.size.x + .5f) continue;
                        CheckCircleVsBoxCollision(_point, boxCol);
                    }
                }
            }
            
            
        }
        
        private void RemoveGarbage()
        {
            foreach (var _stick in _sticksToRemove)
            {
                _sticks.Remove(_stick);
                _stick.pointA.Disconnect(_stick);
                _stick.pointB.Disconnect(_stick);
                _stick.Destroy();
            }

            foreach (var _point in _points)
            {
                if (!_point.IsConnectedToAnyStick())
                {
                    _pointsToRemove.Add(_point);
                    Debug.Log("Add point to remove");
                }
                
            }

            foreach (var _point in _pointsToRemove)
            {
                _points.Remove(_point);
                _point.Destroy();
                Debug.Log("delete");
            }
        }

        private void UpdateRenderers()
        {
            foreach (var _point in _points)
            {
                _point.UpdateRenderer();
            }

            foreach (var _stick in _sticks)
            {
                _stick.UpdatePositions();
            }
        }

        private Point AddPoint(Vector2 position, bool isFixed = false)
        {
            var _point = new Point(position, position, pointSize, pointPrefab, transform);
            _point.SetFixed(isFixed);
            _points.Add(_point);
            return _point;
        }

        public Point AddPointToQueue(Vector2 position, bool isFixed = false)
        {
            var _point = new Point(position, position, pointSize, pointPrefab, transform);
            _point.SetFixed(isFixed);
            _pointsToAdd.Add(_point);
            return _point;
        }

        public Stick AddStick(Point pointA, Point pointB)
        {
            // Check if stick already exists
            foreach (var _existingStick in _sticks)
            {
                if ((_existingStick.pointA == pointA && _existingStick.pointB == pointB) ||
                    (_existingStick.pointA == pointB && _existingStick.pointB == pointA))
                {
                    return _existingStick;
                }
            }

            var _stick = new Stick(pointA, pointB, stickWidth, lineMaterial, transform);
            _sticks.Add(_stick);
            pointA.Connect(_stick);
            pointB.Connect(_stick);
            return _stick;
        }

        public Stick AddStickToQueue(Point pointA, Point pointB)
        {
            // Check if stick already exists in queue
            foreach (var _existingStick in _sticksToAdd)
            {
                if ((_existingStick.pointA == pointA && _existingStick.pointB == pointB) ||
                    (_existingStick.pointA == pointB && _existingStick.pointB == pointA))
                {
                    return _existingStick;
                }
            }

            var _stick = new Stick(pointA, pointB, stickWidth, lineMaterial, transform);
            _sticksToAdd.Add(_stick);
            pointA.Connect(_stick);
            pointB.Connect(_stick);
            return _stick;
        }

        public void SetReadyToAddToSimulation()
        {
            _readyToAddToSimulation = true;
        }

        public void RemoveStick(Stick stick)
        {
            _sticksToRemove.Add(stick);
        }
        
        public void ClearRope()
        {
            foreach (var _point in _points)
            {
                _point.Destroy();
            }

            foreach (var _stick in _sticks)
            {
                _stick.Destroy();
            }

            _points.Clear();
            _sticks.Clear();
            _pointsToRemove.Clear();
            _sticksToRemove.Clear();
        }

        private void OnDrawGizmos()
        {
            var topLeft = new Vector2(_minX, _maxY);
            var topRight = new Vector2(_maxX, _maxY);
            var bottomLeft = new Vector2(_minX, _minY);
            var bottomRight = new Vector2(_maxX, _minY);
            Gizmos.DrawLine(topLeft, topRight);
            Gizmos.DrawLine(topRight, bottomRight);
            Gizmos.DrawLine(bottomRight, bottomLeft);
            Gizmos.DrawLine(bottomLeft, topLeft);
            
        }
    }
}
