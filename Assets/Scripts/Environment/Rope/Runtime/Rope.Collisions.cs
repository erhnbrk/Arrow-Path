using Environment.Seperating_Axis_Theorem;
using UnityEngine;

namespace Environment.Rope
{
    public partial class Rope
    {
        private bool CheckCircleVsBoxCollision(Point colA, SATBoxCollider colB)
        {
            var _axes = colB.GetAxes();
            var _vertices = colB.GetWorldVertices();

            var _closestVertex = _vertices[0];
            var _distanceToVertex = Vector2.Distance(colA.currentPos, _closestVertex);
            foreach (var _vertex in _vertices)
            {
                if (_vertex == _closestVertex) continue;
                
                var _testVertexDist = Vector2.Distance(colA.currentPos, _vertex);

                if (_testVertexDist < _distanceToVertex)
                {
                    _distanceToVertex = _testVertexDist;
                    _closestVertex = _vertex;
                }
            }

            var _newAxis = (_closestVertex - (Vector2)colA.currentPos).normalized;
            var _temp = new Vector2[_axes.Length + 1];
            _axes.CopyTo(_temp, 0);

            _temp[^1] = _newAxis;
            _axes = _temp;

            
            var _minOverlap = float.PositiveInfinity;
            var _mtvAxis = Vector2.zero;
            
            foreach (var _axis in _axes)
            {
                var _boxProjection = ProjectShapeOntoAxis(_axis, _vertices);
                var _circleProjection = ProjectCircleOntoAxis(_axis, colA);

                if (_boxProjection.y < _circleProjection.x || _circleProjection.y < _boxProjection.x) return false;

                var _overlap = Mathf.Min(_boxProjection.y, _circleProjection.y) -
                               Mathf.Max(_boxProjection.x, _circleProjection.x);
                
                if (!(_overlap < _minOverlap)) continue;
                
                _minOverlap = _overlap;
                _mtvAxis = _axis;
            }
            
            Vector2 _centerBox = colB.transform.position;
            Vector2 _centerCircle = colA.currentPos;
            var _direction = _centerBox - _centerCircle;

            if (Vector2.Dot(_direction, _mtvAxis) < 0)
            {
                _mtvAxis = -_mtvAxis;
            }

            if (colB.tearRope)
            {
                TearAtPoint(colA);
                _pointsToRemove.Add(colA);
            }
            ResolveCollision(colA, colB, _minOverlap, _mtvAxis.normalized);

            return true;
        }
        
        private Vector2 ProjectShapeOntoAxis(Vector2 axis, Vector2[] vertices)
        {
            // Başlangıçta min ve max değerlerini ilk köşe noktasının projeksiyonuna eşitle.
            var _min = Vector2.Dot(vertices[0], axis);
            var _max = _min;

            // Diğer tüm köşe noktaları için döngüye gir.
            for (var _i = 1; _i < vertices.Length; _i++)
            {
                // Köşe noktasının eksen üzerine dot product ile projeksiyonunu al.
                var _p = Vector2.Dot(vertices[_i], axis);

                // Yeni min veya max değeri olup olmadığını kontrol et.
                if (_p < _min)
                    _min = _p;
                else if (_p > _max)
                    _max = _p;
            }

            // Min ve Max değerlerini tek bir Vector2 olarak geri döndür.
            return new Vector2(_min, _max);
        }

        private Vector2 ProjectCircleOntoAxis(Vector2 axis, Point point)
        {
            var _center = point.currentPos;
            var _radius = pointSize;

            var _centerProjection = Vector2.Dot(_center, axis);

            var _min = _centerProjection - _radius;
            var _max = _centerProjection + _radius;

            return new Vector2(_min, _max);
        }
        
        private void ResolveCollision(Point colA, SATCollider colB, float overlap, Vector2 normal)
        {
            // İtme vektörünü hesapla.
            Vector3 _mtv = normal * overlap;
            
            // Duruma göre itme miktarını dağıt.
            if (colA.isFixed)
            {
                // Sadece A statik ise, B'yi tam miktar kadar it.
                if (!colB.IsStatic)
                    colB.transform.position += _mtv;
            }
            else if (colB.IsStatic)
            {
                // Sadece B statik ise, A'yı tam miktar kadar ters yönde it.
                if (!colA.isFixed)
                    colA.currentPos -= (Vector2)_mtv;
            }
            else
            {
                // İkisi de hareketli ise, itme miktarını yarı yarıya bölüşsünler.
                colA.currentPos -= (Vector2)(_mtv / 2f);
                colB.transform.position += _mtv / 2f;
            }

            
            if (colB.friction > 0)
            {
                ApplyFriction(colA, colB, normal);
            }
            
            ApplyBounce(colA, colB, normal);
            
            
        }

        private void ApplyFriction(Point colA, SATCollider colB, Vector2 normal)
        {
            // Çarpışma hızını bul
            var _collisionVelocity = colA.currentPos - colA.prevPos;

            // Yüzeyin normaline doğru olan hız oranı kaç?
            var _normalSpeed = Vector2.Dot(_collisionVelocity, normal);
            // Yüzeyin normalindeki gerçek hızı kaç?
            var _normalVelocity = normal * _normalSpeed;
            // Yüzeye paralel olan hız kaç
            var _tangentVelocity = _collisionVelocity - _normalVelocity;

            // Tangent hızı azalt
            _tangentVelocity *= (1f - colB.friction); // friction 0-1 arası

            // Yeni hızı birleştir
            Vector2 _newVelocity = _normalVelocity + _tangentVelocity;

            // Verlet için oldPos'u güncelle
            colA.prevPos = colA.currentPos - _newVelocity;
        }

        private void ApplyBounce(Point colA, SATCollider colB, Vector2 normal)
        {
            var _velocity = colA.currentPos - colA.prevPos;
    
            // Hızı bileşenlerine ayır
            var _normalSpeed = Vector2.Dot(_velocity, normal);
            var _normalVelocity = _normalSpeed * normal;
            var _tangentVelocity = _velocity - _normalVelocity;
    
            // Normal hızı ters çevir ve bounciness uygula
            // bounciness = 1: perfect bounce, 0: no bounce
            _normalVelocity = -_normalVelocity * colB.bounciness;
    
            // Yeni hızı birleştir
            var _newVelocity = _normalVelocity + _tangentVelocity;
    
            // Verlet için prevPos güncelle
            colA.prevPos = colA.currentPos - _newVelocity;
        }

        private void TearAtPoint(Point point)
        {
            foreach (var _stick in _sticks)
            {
                if (_stick.pointA == point || _stick.pointB == point)
                    _sticksToRemove.Add(_stick);
            }
        }
        
    }
}