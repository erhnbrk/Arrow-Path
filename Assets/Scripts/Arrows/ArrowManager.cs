using UnityEngine;

using System.Collections.Generic;

namespace ArrowPath.Player
{
    /// <summary>
    /// Manages different arrow types and firing mechanics
    /// Optimized for Unity Visual Scripting State Machine integration
    /// </summary>
    public class ArrowManager : MonoBehaviour
    {
        [Header("Arrow Settings")]
        [SerializeField] private GameObject arrowPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float baseFireForce = 10f;
        [SerializeField] private float maxFireForce = 20f;
        
        [Header("Arrow Types")]
        [SerializeField] private ArrowType currentArrowType = ArrowType.Basic;
        [SerializeField] private List<ArrowTypeData> arrowTypes = new List<ArrowTypeData>();
        
        [Header("Ricochet Settings")]
        [SerializeField] private int baseRicochetCount = 1;
        
        private List<GameObject> _activeArrows = new List<GameObject>();
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            
            // Always ensure we have arrow types initialized
            InitializeDefaultArrowTypes();
        }
        
        #endregion
        
        #region Arrow Firing
        
        /// <summary>
        /// Fire an arrow in the specified direction
        /// </summary>
        /// <param name="direction">Fire direction</param>
        /// <param name="power">Fire power (0-1)</param>
        /// <param name="enableRicochet">Enable ricochet for this shot</param>
        public void FireArrow(Vector3 direction, float power, bool enableRicochet = true)
        {
            if (arrowPrefab == null || firePoint == null)
            {
                Debug.LogWarning("ArrowManager: Missing arrow prefab or fire point!");
                return;
            }
            
            // Calculate fire force
            var _fireForce = Mathf.Lerp(baseFireForce, maxFireForce, power);
            
            // Get ricochet count
            var _ricochetCount = enableRicochet ? GetRicochetCount() : 0;
            
            // Create arrow
            var _arrowInstance = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);
            _activeArrows.Add(_arrowInstance);
            
            // Setup arrow component
            var _arrowComponent = _arrowInstance.GetComponent<Arrow>();
            if (_arrowComponent != null)
            {
                _arrowComponent.Initialize(currentArrowType, direction, _fireForce, _ricochetCount);
            }
            else
            {
                // Fallback: just apply physics
                var _rb = _arrowInstance.GetComponent<Rigidbody2D>();
                if (_rb != null)
                {
                    _rb.AddForce(direction * _fireForce, ForceMode2D.Impulse);
                }
            }
            
            // Clean up old arrows
            CleanupArrows();
            
        }
        
        /// <summary>
        /// Get the current ricochet count for the selected arrow type
        /// </summary>
        /// <returns>Number of allowed ricochets</returns>
        private int GetRicochetCount()
        {
            var _arrowData = GetCurrentArrowData();
            var _ricochetCount = _arrowData != null ? _arrowData.ricochetCount : baseRicochetCount;
            
            // Optional debug log
            // Debug.Log($"GetRicochetCount: ArrowType={currentArrowType}, Data={arrowData?.displayName}, Count={ricochetCount}");
            
            return _ricochetCount;
        }
        
        #endregion
        
        #region Arrow Type Management
        
        /// <summary>
        /// Switch to the next arrow type
        /// </summary>
        public void SwitchToNextArrow()
        {
            var _currentIndex = (int)currentArrowType;
            _currentIndex = (_currentIndex + 1) % System.Enum.GetValues(typeof(ArrowType)).Length;
            currentArrowType = (ArrowType)_currentIndex;
        }
        
        /// <summary>
        /// Switch to the previous arrow type
        /// </summary>
        public void SwitchToPreviousArrow()
        {
            var _currentIndex = (int)currentArrowType;
            _currentIndex = _currentIndex - 1;
            if (_currentIndex < 0)
                _currentIndex = System.Enum.GetValues(typeof(ArrowType)).Length - 1;
            currentArrowType = (ArrowType)_currentIndex;
        }
        
        /// <summary>
        /// Set arrow type directly
        /// </summary>
        /// <param name="arrowType">Target arrow type</param>
        public void SetArrowType(ArrowType arrowType)
        {
            currentArrowType = arrowType;
        }
        
        /// <summary>
        /// Get data for the current arrow type
        /// </summary>
        /// <returns>Arrow type data</returns>
        public ArrowTypeData GetCurrentArrowData()
        {
            return arrowTypes.Find(a => a.arrowType == currentArrowType);
        }
        
        /// <summary>
        /// Check if player has a specific arrow type available
        /// </summary>
        /// <param name="arrowType">Arrow type to check</param>
        /// <returns>True if player has this arrow type</returns>
        public bool HasArrowType(ArrowType arrowType)
        {
            var _arrowData = arrowTypes.Find(a => a.arrowType == arrowType);
            return _arrowData != null;
        }
        
        /// <summary>
        /// Check if player has any arrows available
        /// </summary>
        /// <returns>True if player has any arrows</returns>
        public bool HasAnyArrows()
        {
            return arrowTypes.Count > 0;
        }
        
        /// <summary>
        /// Add arrows to player's inventory (for interaction system)
        /// </summary>
        /// <param name="arrowType">Type of arrow to add</param>
        /// <param name="quantity">Number of arrows (not used in current system but for future)</param>
        public void AddArrows(ArrowType arrowType, int quantity = 1)
        {
            // For now, just ensure the arrow type exists in our list
            if (!HasArrowType(arrowType))
            {
                // Add the arrow type data (this would be expanded with inventory system later)
                var _existingData = GetDefaultArrowData(arrowType);
                if (_existingData != null)
                {
                    arrowTypes.Add(_existingData);
                    Debug.Log($"Player acquired {arrowType} arrows!");
                }
            }
        }
        
        /// <summary>
        /// Increase ricochet count for a specific arrow type (shrine interaction)
        /// </summary>
        /// <param name="arrowType">Arrow type to upgrade</param>
        /// <param name="increase">Amount to increase ricochet count</param>
        public void IncreaseRicochetCount(ArrowType arrowType, int increase)
        {
            var _arrowData = arrowTypes.Find(a => a.arrowType == arrowType);
            if (_arrowData != null)
            {
                _arrowData.ricochetCount = Mathf.Min(_arrowData.ricochetCount + increase, _arrowData.maxRicochetCount);
                Debug.Log($"{arrowType} ricochet count increased to {_arrowData.ricochetCount}");
            }
        }
        
        /// <summary>
        /// Get default arrow data for initialization
        /// </summary>
        /// <param name="arrowType">Arrow type</param>
        /// <returns>Default arrow type data</returns>
        private ArrowTypeData GetDefaultArrowData(ArrowType arrowType)
        {
            switch (arrowType)
            {
                case ArrowType.Basic:
                    return new ArrowTypeData
                    {
                        arrowType = ArrowType.Basic,
                        displayName = "Basic Arrow",
                        description = "Standard projectile with ricochet capability",
                        ricochetCount = 1,
                        maxRicochetCount = 4,
                        color = Color.white
                    };
                case ArrowType.Rope:
                    return new ArrowTypeData
                    {
                        arrowType = ArrowType.Rope,
                        displayName = "Rope Arrow",
                        description = "Creates climbable ropes on wooden surfaces",
                        ricochetCount = 1,
                        maxRicochetCount = 3,
                        color = Color.brown
                    };
                case ArrowType.Gravity:
                    return new ArrowTypeData
                    {
                        arrowType = ArrowType.Gravity,
                        displayName = "Gravity Arrow",
                        description = "Creates gravitational field at impact",
                        ricochetCount = 0,
                        maxRicochetCount = 0,
                        color = Color.purple
                    };
                case ArrowType.Portal:
                    return new ArrowTypeData
                    {
                        arrowType = ArrowType.Portal,
                        displayName = "Portal Arrow",
                        description = "Creates orange and blue portals",
                        ricochetCount = 1,
                        maxRicochetCount = 3,
                        color = Color.cyan
                    };
                case ArrowType.Chain:
                    return new ArrowTypeData
                    {
                        arrowType = ArrowType.Chain,
                        displayName = "Chain Arrow",
                        description = "Links objects with electric chains",
                        ricochetCount = 2,
                        maxRicochetCount = 4,
                        color = Color.yellow
                    };
                default:
                    return null;
            }
        }
        
        #endregion
        
        #region Arrow Management
        
        /// <summary>
        /// Clean up destroyed or old arrows
        /// </summary>
        private void CleanupArrows()
        {
            _activeArrows.RemoveAll(arrow => arrow == null);
            
            // Limit number of active arrows
            while (_activeArrows.Count > 10) // Max 10 arrows at once
            {
                if (_activeArrows[0] != null)
                {
                    Destroy(_activeArrows[0]);
                }
                _activeArrows.RemoveAt(0);
            }
        }
        
        /// <summary>
        /// Get all currently active arrows
        /// </summary>
        /// <returns>List of active arrow GameObjects</returns>
        public List<GameObject> GetActiveArrows()
        {
            CleanupArrows();
            return new List<GameObject>(_activeArrows);
        }
        
        /// <summary>
        /// Destroy all active arrows
        /// </summary>
        public void DestroyAllArrows()
        {
            foreach (var _arrow in _activeArrows)
            {
                if (_arrow != null)
                {
                    Destroy(_arrow);
                }
            }
            _activeArrows.Clear();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initialize default arrow types from the GDD
        /// </summary>
        private void InitializeDefaultArrowTypes()
        {
            arrowTypes.Clear();
            
            // Basic Arrow
            arrowTypes.Add(new ArrowTypeData
            {
                arrowType = ArrowType.Basic,
                displayName = "Basic Arrow",
                description = "Standard projectile with ricochet capability",
                ricochetCount = 1,
                maxRicochetCount = 4,
                color = Color.white
            });
            
            // Rope Arrow
            arrowTypes.Add(new ArrowTypeData
            {
                arrowType = ArrowType.Rope,
                displayName = "Rope Arrow",
                description = "Creates climbable ropes on wooden surfaces",
                ricochetCount = 1,
                maxRicochetCount = 3,
                color = Color.brown
            });
            
            // Gravity Arrow
            arrowTypes.Add(new ArrowTypeData
            {
                arrowType = ArrowType.Gravity,
                displayName = "Gravity Arrow",
                description = "Creates gravitational field at impact",
                ricochetCount = 0,
                maxRicochetCount = 0,
                color = Color.purple
            });
            
            // Portal Arrow
            arrowTypes.Add(new ArrowTypeData
            {
                arrowType = ArrowType.Portal,
                displayName = "Portal Arrow",
                description = "Creates orange and blue portals",
                ricochetCount = 1,
                maxRicochetCount = 3,
                color = Color.cyan
            });
            
            // Chain Arrow
            arrowTypes.Add(new ArrowTypeData
            {
                arrowType = ArrowType.Chain,
                displayName = "Chain Arrow",
                description = "Links objects with electric chains",
                ricochetCount = 2,
                maxRicochetCount = 4,
                color = Color.yellow
            });
        }
        
        #endregion
    }
}