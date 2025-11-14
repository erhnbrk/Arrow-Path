using System.Collections.Generic;
using ArrowPath.Utils;
using Environment.Seperating_Axis_Theorem;
using UnityEngine;

public class SatEngine : Singleton<SatEngine>
{
    private List<SATCollider> _allColliders = new();

    public void RegisterCollider(SATCollider col)
    {
        _allColliders.Add(col);
    }
    
    /// <summary>
    /// Fizik döngüsünde tüm çarpışanları birbiriyle kontrol et.
    /// </summary>
    private void FixedUpdate()
    {
        // 1. Her framenin başında tüm kutuların rengini varsayılan renge (beyaz) çevir.
        // Bu sayede bir önceki framede kırmızı olan kutular, artık çarpışmıyorsa normale döner.
        foreach (var _col in _allColliders)
        {
            _col.SetColor(Color.white);
        }

        // 2. Her bir collider'ı diğeriyle sadece bir kez kontrol etmek için iç içe döngü kullan.
        // j = i + 1 optimizasyonu, bir çifti (A,B) iki kere (B,A) kontrol etmeyi ve
        // bir nesnenin kendisiyle (A,A) çarpışmasını kontrol etmeyi engeller.
        foreach (var _t in _allColliders)
        {
            foreach (var _t1 in _allColliders)
            {
                var _colA = _t;
                var _colB = _t1;

                if (_colA == _colB) continue;

                if (!CheckCollision(_colA, _colB)) continue;
                _colA.SetColor(Color.hotPink);
                _colB.SetColor(Color.hotPink);
            }
        }
    }

    /// <summary>
    /// İki SATCollider arasında SAT kullanarak collision olup olmadığını kontrol eder.
    /// </summary>
    /// <returns>Collision varsa true, yoksa false döner.</returns>
    private bool CheckCollision(SATCollider colA, SATCollider colB)
    {
        var _typeA = colA.GetType();
        var _typeB = colB.GetType();
        if (_typeA == typeof(SATBoxCollider) && _typeB == typeof(SATBoxCollider))
            return CheckBoxVsBoxCollision(colA, colB);
        
        if (_typeA == typeof(SATCircleCollider) && _typeB == typeof(SATCircleCollider))
            return CheckCircleVsCircleCollision(colA as SATCircleCollider, colB as SATCircleCollider);

        if(_typeA == typeof(SATCircleCollider) && _typeB == typeof(SATBoxCollider) || 
           _typeA == typeof(SATBoxCollider) && _typeB == typeof(SATCircleCollider))
            return CheckCircleVsBoxCollision(colA, colB);

        return false;
    }

    private void ResolveCollision(SATCollider colA, SATCollider colB, float overlap, Vector2 normal)
    {
        // İtme vektörünü hesapla.
        Vector3 _mtv = normal * overlap;

        // Duruma göre itme miktarını dağıt.
        if (colA.IsStatic)
        {
            // Sadece A statik ise, B'yi tam miktar kadar it.
            if (!colB.IsStatic)
                colB.transform.position += _mtv;
        }
        else if (colB.IsStatic)
        {
            // Sadece B statik ise, A'yı tam miktar kadar ters yönde it.
            if (!colA.IsStatic)
                colA.transform.position -= _mtv;
        }
        else
        {
            // İkisi de hareketli ise, itme miktarını yarı yarıya bölüşsünler.
            colA.transform.position -= _mtv / 2f;
            colB.transform.position += _mtv / 2f;
        }
    }

    private bool CheckCircleVsCircleCollision(SATCircleCollider colA, SATCircleCollider colB)
    {
        var _colACircle = colA;
        var _colBCircle = colB;
        
        var _posA = colA.transform.position;
        var _posB = colB.transform.position;

        var _radiusA = _colACircle.radius;
        var _radiusB = _colBCircle.radius;

        var _distance = Vector2.Distance(_posA, _posB);
        var _totalRadius = _radiusA + _radiusB;

        if (_distance > _totalRadius) return false;

        var _overlap = _totalRadius - _distance;
        var _mtvAxis = (_posB - _posA).normalized;
        ResolveCollision(colA, colB, _overlap, _mtvAxis);
        return true;
    }

    private bool CheckCircleVsBoxCollision(SATCollider colA, SATCollider colB)
    {
        SATCircleCollider _circleCollider;
        SATBoxCollider _boxCollider;

        if (colA.GetType() == typeof(SATCircleCollider))
        {
            _circleCollider = colA as SATCircleCollider;
            _boxCollider = colB as SATBoxCollider;
        }
        else
        {
            _circleCollider = colB as SATCircleCollider;
            _boxCollider = colA as SATBoxCollider;
        }

        if (_circleCollider == null || _boxCollider == null) return false;

        var _axes = _boxCollider.GetAxes();
        var _vertices = _boxCollider.GetWorldVertices();

        var _closestVertex = _vertices[0];
        var _distanceToVertex = Vector2.Distance(_circleCollider.transform.position, _closestVertex);
        foreach (var _vertex in _vertices)
        {
            if (_vertex == _closestVertex) continue;
            
            var _testVertexDist = Vector2.Distance(_circleCollider.transform.position, _vertex);

            if (_testVertexDist < _distanceToVertex)
            {
                _distanceToVertex = _testVertexDist;
                _closestVertex = _vertex;
            }
        }

        var _newAxis = (_closestVertex - (Vector2)_circleCollider.transform.position).normalized;
        var _temp = new Vector2[_axes.Length + 1];
        _axes.CopyTo(_temp, 0);

        _temp[^1] = _newAxis;
        _axes = _temp;

        
        var _minOverlap = float.PositiveInfinity;
        var _mtvAxis = Vector2.zero;
        
        foreach (var _axis in _axes)
        {
            var _boxProjection = ProjectShapeOntoAxis(_axis, _vertices);
            var _circleProjection = ProjectCircleOntoAxis(_axis, _circleCollider);

            if (_boxProjection.y < _circleProjection.x || _circleProjection.y < _boxProjection.x) return false;

            var _overlap = Mathf.Min(_boxProjection.y, _circleProjection.y) -
                           Mathf.Max(_boxProjection.x, _circleProjection.x);
            
            if (!(_overlap < _minOverlap)) continue;
            
            _minOverlap = _overlap;
            _mtvAxis = _axis;
        }
        
        Vector2 _centerBox = _boxCollider.transform.position;
        Vector2 _centerCircle = _circleCollider.transform.position;
        var _direction = _centerBox - _centerCircle;

        if (Vector2.Dot(_direction, _mtvAxis) < 0)
        {
            _mtvAxis = -_mtvAxis;
        }
    
        ResolveCollision(colA, colB, _minOverlap, _mtvAxis.normalized);

        return true;
    }

    private bool CheckBoxVsBoxCollision(SATCollider colA, SATCollider colB)
    {
        // İki kutunun da dünya koordinatlarındaki köşe noktalarını (vertex) ve eksenlerini al.
        var _verticesA = colA.GetWorldVertices();
        var _verticesB = colB.GetWorldVertices();
        
        var _axesA = colA.GetAxes();
        var _axesB = colB.GetAxes();

        // Tüm eksenleri tek bir listede birleştir. 2D kutular için toplam 4 eksen kontrol edilir.
        var _allAxes = new List<Vector2>();
        _allAxes.AddRange(_axesA);
        _allAxes.AddRange(_axesB);

        
        var _minDistance = float.PositiveInfinity;
        var _mtvAxis = Vector2.zero;

        // Her bir eksen için döngüye gir.
        foreach (var _axis in _allAxes)
        {
            // İki şeklin de o anki eksen üzerine "gölgesini" (projeksiyonunu) düşür.
            // Bu projeksiyon, bir minimum ve bir maksimum noktadan oluşur.
            var _projectionA = ProjectShapeOntoAxis(_axis, _verticesA);
            var _projectionB = ProjectShapeOntoAxis(_axis, _verticesB);

            // İki gölge arasında bir boşluk olup olmadığını kontrol et.
            // Eğer birinin maksimum noktası, diğerinin minimum noktasından küçükse, gölgeler kesişmiyor demektir.
            // projectionA.y = maxA, projectionB.x = minB
            if (_projectionA.y < _projectionB.x || _projectionB.y < _projectionA.x)
            {
                // Bir tane bile boşluk bulursak, bu bir "Ayrım Ekseni"dir.
                // Teoreme göre, bir tane bile ayrım ekseni varsa çarpışma yoktur.
                // Bu yüzden hemen false dönerek fonksiyondan çıkabiliriz.
                return false;
            }

            
            var _overlap = Mathf.Min(_projectionA.y, _projectionB.y) - Mathf.Max(_projectionB.x, _projectionA.x);

            if (_overlap < _minDistance)
            {
                _minDistance = _overlap;
                _mtvAxis = _axis.normalized;
            }
        }
        
        // HATA 2 DÜZELTMESİ: İtme yönünün (MTV ekseni) doğru olduğundan emin ol.
        Vector2 _centerA = colA.transform.position;
        Vector2 _centerB = colB.transform.position;
        var _direction = _centerB - _centerA;

        // MTV ekseninin, nesnelerin merkezlerini birleştiren yöne ters düşüp düşmediğini kontrol et.
        if (Vector2.Dot(_direction, _mtvAxis) < 0)
        {
            // Eğer ters ise, itme yönünü ters çevir.
            _mtvAxis = -_mtvAxis;
        }
        
        
        ResolveCollision(colA, colB, _minDistance, _mtvAxis);

        // Eğer döngü biterse ve hiçbir eksende boşluk bulunamazsa,
        // bu demektir ki tüm eksenlerdeki gölgeler kesişiyor.
        // O halde kesinlikle bir çarpışma vardır.
        return true;
    }
    
    /// <summary>
    /// Bir şeklin köşe noktalarını belirli bir eksen üzerine yansıtır (project eder).
    /// Sonuç olarak o eksen üzerindeki minimum ve maksimum yansıma değerlerini döndürür.
    /// İşte bu fonksiyon DOT PRODUCT'ın kullanıldığı yerdir!
    /// </summary>
    /// <returns>x = min, y = max değerlerini içeren bir Vector2.</returns>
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

    private Vector2 ProjectCircleOntoAxis(Vector2 axis, SATCircleCollider circle)
    {
        var _center = circle.transform.position;
        var _radius = circle.radius;

        var _centerProjection = Vector2.Dot(_center, axis);

        var _min = _centerProjection - _radius;
        var _max = _centerProjection + _radius;

        return new Vector2(_min, _max);
    }
}
