using UnityEngine;

namespace MathDebbuger.BSP
{
    public class Door : MonoBehaviour
    {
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
