using System.Collections.Generic;
using UnityEngine;

namespace MathDebbuger.BSP
{
    public class Room : MonoBehaviour
    {
        private Wall[] walls;
        private MeshRenderer[] renderers;
        private readonly List<Door> doors = new List<Door>();

        public Vec3 Center { get; private set; }

        public IReadOnlyList<Door> Doors => doors;

        public void Init()
        {
            walls = GetComponentsInChildren<Wall>();
            renderers = GetComponentsInChildren<MeshRenderer>();

            Vec3 sum = Vec3.Zero;
            foreach (Wall wall in walls)
            {
                sum += new Vec3(wall.transform.position);
            }

            Center = sum / walls.Length;

            foreach (Wall wall in walls)
            {
                wall.Init(Center);
            }
        }

        public void AddDoor(Door door)
        {
            doors.Add(door);
        }

        public bool Contains(Vec3 point)
        {
            foreach (Wall wall in walls)
            {
                if (!wall.Plane.GetSide(point))
                {
                    return false;
                }
            }

            return true;
        }

        public float GetExitDistance(Vec3 origin, Vec3 direction)
        {
            float closest = float.PositiveInfinity;

            foreach (Wall wall in walls)
            {
                float approach = Vec3.Dot(wall.Plane.Normal, direction);
                if (approach >= 0f)
                {
                    continue;
                }

                float distance = wall.Plane.GetDistanceToPoint(origin) / -approach;
                if (distance < closest)
                {
                    closest = distance;
                }
            }

            return Mathf.Max(closest, 0f);
        }

        public Door FindDoorAt(Vec3 point)
        {
            foreach (Door door in doors)
            {
                if (door.Contains(point))
                {
                    return door;
                }
            }

            return null;
        }

        public void SetVisible(bool visible)
        {
            foreach (MeshRenderer meshRenderer in renderers)
            {
                meshRenderer.enabled = visible;
            }
        }
    }
}
