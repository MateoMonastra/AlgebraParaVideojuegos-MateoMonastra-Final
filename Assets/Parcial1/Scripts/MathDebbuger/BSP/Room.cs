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

        public Door FindDoorCrossed(Vec3 from, Vec3 to)
        {
            foreach (Door door in doors)
            {
                if (door.IsCrossedBy(from, to))
                {
                    return door;
                }
            }

            return null;
        }

        public bool IsInNeighbor(Vec3 point)
        {
            foreach (Door door in doors)
            {
                if (door.GetOtherRoom(this).Contains(point))
                {
                    return true;
                }
            }

            return false;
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
