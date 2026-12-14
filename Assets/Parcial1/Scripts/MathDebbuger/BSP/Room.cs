using System.Collections.Generic;
using UnityEngine;

namespace MathDebbuger.BSP
{
    /// <summary>
    /// Habitación convexa formada por las paredes que tiene como hijas.
    /// Un punto está adentro si está del lado de adentro de todos los planos de sus paredes.
    /// </summary>
    public class Room : MonoBehaviour
    {
        private Wall[] walls;
        private MeshRenderer[] renderers;
        private readonly List<Door> doors = new List<Door>();

        /// <summary>Punto dentro de la habitación (promedio de las posiciones de las paredes).</summary>
        public Vec3 Center { get; private set; }

        /// <summary>Puertas que conectan esta habitación con otras.</summary>
        public IReadOnlyList<Door> Doors => doors;

        public void Init()
        {
            walls = GetComponentsInChildren<Wall>();
            renderers = GetComponentsInChildren<MeshRenderer>();

            // Las paredes están en el borde de la habitación. Como la habitación es convexa,
            // el promedio de sus posiciones queda siempre adentro.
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

        /// <summary>
        /// Distancia que recorre un rayo desde origin hasta salir de la habitación.
        /// Para cada pared hacia la que se acerca el rayo se calcula la intersección rayo-plano;
        /// la más cercana es por donde sale.
        /// </summary>
        public float GetExitDistance(Vec3 origin, Vec3 direction)
        {
            float closest = float.PositiveInfinity;

            foreach (Wall wall in walls)
            {
                // Las normales apuntan hacia adentro: si el producto punto es negativo, el rayo va hacia la pared.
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

        /// <summary>Puerta de esta habitación que contiene el punto, o null si el punto está sobre una pared.</summary>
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
