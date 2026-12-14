using UnityEngine;

namespace MathDebbuger.BSP
{
    public class Door : MonoBehaviour
    {
        [SerializeField] private Room[] rooms = new Room[2];

        private Vec3 center;
        private Vec3 right;
        private Vec3 up;
        private Vec3 forward;
        private float halfWidth;
        private float halfHeight;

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
        }

        public bool IsCrossedBy(Vec3 from, Vec3 to)
        {
            float fromSide = Vec3.Dot(from - center, forward);
            float toSide = Vec3.Dot(to - center, forward);

            if (fromSide * toSide > 0f || fromSide == toSide)
            {
                return false;
            }

            float t = fromSide / (fromSide - toSide);
            Vec3 hit = Vec3.Lerp(from, to, t);

            Vec3 offset = hit - center;
            return Mathf.Abs(Vec3.Dot(offset, right)) <= halfWidth &&
                   Mathf.Abs(Vec3.Dot(offset, up)) <= halfHeight;
        }

        public Room GetOtherRoom(Room room)
        {
            return rooms[0] == room ? rooms[1] : rooms[0];
        }
    }
}
