using UnityEngine;

namespace Environment.Seperating_Axis_Theorem
{
    public class SATBoxCollider : SATCollider
    {
        public Vector2 size;
        public override void SetSize(Vector2 size)
        {
            this.size = size;
        }

        public override Vector2[] GetWorldVertices()
        {
            var _vertices = new Vector2[4];
        
            var _size = size;

            var _halfSize = _size / 2f;

            // Get the local points of the vertices.
            var _p1 = new Vector2(_halfSize.x, _halfSize.y);
            var _p2 = new Vector2(-_halfSize.x, _halfSize.y);
            var _p3 = new Vector2(-_halfSize.x, -_halfSize.y);
            var _p4 = new Vector2(_halfSize.x, -_halfSize.y);

            // Transform the points into world points.
            _vertices[0] = transform.TransformPoint(_p1);
            _vertices[1] = transform.TransformPoint(_p2);
            _vertices[2] = transform.TransformPoint(_p3);
            _vertices[3] = transform.TransformPoint(_p4);
        

            return _vertices;
        }

        public override Vector2[] GetAxes()
        {
            var _axes = new Vector2[2];

            _axes[0] = transform.right;
            _axes[1] = transform.up;

            return _axes;
        }
        
        private void OnDrawGizmos()
        {
            var vertices = GetWorldVertices();

            for (int i = 0; i < vertices.Length; i++)
            {
                var point = vertices[i];
                var nextPoint = vertices[(i + 1) % vertices.Length];
            
                Gizmos.DrawLine(point, nextPoint);
            }
        }
    }
}