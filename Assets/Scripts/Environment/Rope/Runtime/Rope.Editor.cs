using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Environment.Rope
{
    /// <summary>
    /// Helpers for the editor part of the rope system.
    /// </summary>
    public partial class Rope
    {
#if UNITY_EDITOR
        public Point Editor_AddPoint(Vector2 position)
        {
            var _point = new Point(position, position, pointSize, pointPrefab, transform);
            _points.Add(_point);
            
            // Triggers the serialization
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(this);
            }
            
            return _point;
        }
        
        public Stick Editor_AddStick(Point pointA, Point pointB)
        {
            // Is there already a stick that connects the same two points?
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
            
            // Triggers the serialization
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(this);
            }
            
            return _stick;
        }
#endif
    }
}