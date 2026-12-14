using UnityEngine;

namespace MathDebbuger.BSP
{
    /// <summary>
    /// Pared de una habitación. Lo único que importa para el BSP es su plano.
    /// </summary>
    public class Wall : MonoBehaviour
    {
        /// <summary>Plano de la pared, con la normal apuntando hacia adentro de la habitación.</summary>
        public MyPlane Plane { get; private set; }

        /// <summary>
        /// Arma el plano de la pared. La pared es un cubo aplanado en su eje Z local,
        /// así que su normal es transform.forward. Si la normal quedó apuntando hacia afuera
        /// (el centro de la habitación está del lado negativo), se da vuelta el plano.
        /// </summary>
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
