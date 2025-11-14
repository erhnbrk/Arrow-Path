using System.Collections.Generic;
using UnityEngine;

namespace Environment.Rope
{
    public partial class Rope
    {
        public void AttachBody(RopeAttachment body, Point point)
        {
            Debug.Log("Body attached to", point.gameObject);
            point.AttachBody(body);
        }
        private void CreateRopeFromPath(List<Transform> path, float pointSpacing = 0.25f, bool fixFirstPoint = true)
        {
            if (path == null || path.Count < 2) return;

            Point _previousPoint = null;

            // Path segmentleri arasında interpolasyon yap
            for (var _i = 0; _i < path.Count - 1; _i++)
            {
                Vector2 _startPos = path[_i].position;
                Vector2 _endPos = path[_i + 1].position;
        
                var _distance = Vector2.Distance(_startPos, _endPos);
                var _pointCount = Mathf.Max(2, Mathf.CeilToInt(_distance / pointSpacing));
        
                // Bu segment için noktalar oluştur
                for (var _j = 0; _j < _pointCount; _j++)
                {
                    var _t = _j / (float)(_pointCount - 1);
                    var _position = Vector2.Lerp(_startPos, _endPos, _t);
            
                    // İlk nokta ve fixFirstPoint true ise sabitle
                    var _shouldFix = (_i == 0 && _j == 0 && fixFirstPoint);
            
                    var _point = AddPointToQueue(_position, _shouldFix);
            
                    // Önceki nokta ile bağla
                    if (_previousPoint != null)
                    {
                        AddStickToQueue(_previousPoint, _point);
                    }
            
                    _previousPoint = _point;

                    if (_j == _pointCount - 1)
                    {
                        AttachBody(body, _point);
                    }
                }
            }
    
            // Son noktayı ekle (eğer tam üstüne gelmiyorsa)
            Vector2 _lastPos = path[^1].position;
            if (_previousPoint == null || Vector2.Distance(_previousPoint.currentPos, _lastPos) > 0.01f)
            {
                var _lastPoint = AddPointToQueue(_lastPos, false);
                if (_previousPoint != null)
                {
                    AddStickToQueue(_previousPoint, _lastPoint);
                }
            }
    
            // Queue'daki objeleri simülasyona ekle
            SetReadyToAddToSimulation();
        }
        
        [ContextMenu("Generate Cloth")]
        public void GenerateCloth()
        {
            ClearRope();

            var _clothPoints = new Point[clothWidth, clothHeight];

            // Create points
            for (var _x = 0; _x < clothWidth; _x++)
            {
                for (var _y = 0; _y < clothHeight; _y++)
                {
                    var _pos = transform.position + new Vector3(_x * clothSpacing, -_y * clothSpacing, 0);
                    var _point = AddPoint(_pos);
                    _point.SetFixed(_y == 0 && _x % 4 == 0); // Fix top row every 4 points
                    _clothPoints[_x, _y] = _point;
                }
            }

            // Create horizontal sticks
            for (var _y = 0; _y < clothHeight; _y++)
            {
                for (var _x = 0; _x < clothWidth - 1; _x++)
                {
                    AddStick(_clothPoints[_x, _y], _clothPoints[_x + 1, _y]);
                }
            }

            // Create vertical sticks
            for (var _x = 0; _x < clothWidth; _x++)
            {
                for (var _y = 0; _y < clothHeight - 1; _y++)
                {
                    AddStick(_clothPoints[_x, _y], _clothPoints[_x, _y + 1]);
                }
            }
        }
        
    }
}