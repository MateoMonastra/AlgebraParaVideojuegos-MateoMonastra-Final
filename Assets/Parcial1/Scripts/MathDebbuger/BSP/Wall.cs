using UnityEngine;

namespace MathDebbuger.BSP
{
    public class Wall : MonoBehaviour
    {
        public MyPlane Plane { get; private set; }

        public void Init(Vec3 roomCenter)
        {
            Plane = new MyPlane(new Vec3(transform.forward), new Vec3(transform.position));

            if (!Plane.GetSide(roomCenter))
            {
                Plane.Flip();
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (Plane == null)
            {
                return;
            }

            Vec3 position = new Vec3(transform.position);
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(position, position + Plane.Normal);
        }
    }
}
