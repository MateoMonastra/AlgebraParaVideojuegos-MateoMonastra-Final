using UnityEngine;

namespace MathDebbuger.BSP
{
    /// <summary>
    /// Puerta entre dos habitaciones. Es una conexión del árbol: si un rayo pasa por la puerta,
    /// la habitación del otro lado se ve.
    /// </summary>
    public class Door : MonoBehaviour
    {
        // Entre las paredes de dos habitaciones queda un hueco, así que se agrega un margen a la profundidad.
        private const float DepthTolerance = 0.25f;

        [SerializeField] private Room[] rooms = new Room[2];

        private Vec3 center;
        private Vec3 right;
        private Vec3 up;
        private Vec3 forward;
        private float halfWidth;
        private float halfHeight;
        private float halfDepth;

        public Room[] Rooms => rooms;

        /// <summary>
        /// Guarda la forma de la puerta: un cubo de 1x1x1 escalado, así que su tamaño es la escala
        /// y sus ejes son los del transform.
        /// </summary>
        public void Init()
        {
            center = new Vec3(transform.position);
            right = new Vec3(transform.right);
            up = new Vec3(transform.up);
            forward = new Vec3(transform.forward);

            Vec3 size = new Vec3(transform.lossyScale);
            halfWidth = size.x / 2f;
            halfHeight = size.y / 2f;
            halfDepth = size.z / 2f;
        }

        /// <summary>
        /// El punto está en la puerta si, medido sobre cada eje de la puerta (producto punto),
        /// no se aleja del centro más que la mitad del tamaño.
        /// </summary>
        public bool Contains(Vec3 point)
        {
            Vec3 offset = point - center;

            return Mathf.Abs(Vec3.Dot(offset, right)) <= halfWidth &&
                   Mathf.Abs(Vec3.Dot(offset, up)) <= halfHeight &&
                   Mathf.Abs(Vec3.Dot(offset, forward)) <= halfDepth + DepthTolerance;
        }

        public Room GetOtherRoom(Room room)
        {
            return rooms[0] == room ? rooms[1] : rooms[0];
        }
    }
}
