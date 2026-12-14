using System.Collections.Generic;
using UnityEngine;

namespace MathDebbuger.BSP
{
    /// <summary>
    /// Decide qué habitaciones se ven desde el frustum del jugador.
    /// 1. Al empezar arma las conexiones: cada puerta une dos habitaciones.
    /// 2. Cada frame arma el árbol de visibilidad: la raíz es la habitación del jugador y se baja
    ///    a una habitación vecina solo si algún rayo del frustum pasa por la puerta que las une.
    /// 3. Muestra las habitaciones que quedaron en el árbol y oculta el resto.
    /// </summary>
    public class RoomManager : MonoBehaviour
    {
        [SerializeField] private List<Room> rooms = new List<Room>();
        [SerializeField] private FrustumController frustum;

        [Header("Rayos del frustum")]
        [SerializeField, Min(2)] private int raysHorizontal = 20;
        [SerializeField, Min(2)] private int raysVertical = 5;

        [Header("Debug")]
        [SerializeField, TextArea(3, 10)] private string visibilityTreeText;

        private Room currentRoom;
        private RoomNode visibilityTree;

        // Tramos de los rayos, de a pares (inicio, fin), para dibujarlos con Gizmos.
        private readonly List<Vec3> raySegments = new List<Vec3>();

        private void Start()
        {
            foreach (Room room in rooms)
            {
                room.Init();
            }

            foreach (Door door in FindObjectsOfType<Door>())
            {
                door.Init();
                foreach (Room room in door.Rooms)
                {
                    room.AddDoor(door);
                }
            }
        }

        // LateUpdate: el frustum ya actualizó sus vértices en su Update.
        private void LateUpdate()
        {
            Vec3 eye = frustum.Origin;

            // Parado en el marco de una puerta el jugador no está en ninguna habitación: se queda la última.
            Room room = FindRoomContaining(eye);
            if (room != null)
            {
                currentRoom = room;
            }

            raySegments.Clear();

            if (currentRoom == null)
            {
                visibilityTree = null;
                visibilityTreeText = "El jugador no está en ninguna habitación";
                foreach (Room otherRoom in rooms)
                {
                    otherRoom.SetVisible(true);
                }

                return;
            }

            visibilityTree = new RoomNode(currentRoom, null, null);

            for (int i = 0; i < raysHorizontal; i++)
            {
                for (int j = 0; j < raysVertical; j++)
                {
                    float u = (float)i / (raysHorizontal - 1);
                    float v = (float)j / (raysVertical - 1);
                    TraceRay(eye, frustum.GetFarPoint(u, v), visibilityTree);
                }
            }

            foreach (Room otherRoom in rooms)
            {
                otherRoom.SetVisible(visibilityTree.Contains(otherRoom));
            }

            visibilityTreeText = visibilityTree.ToString();
        }

        /// <summary>
        /// Sigue un rayo desde el ojo hasta el plano lejano del frustum. Cada vez que sale de una
        /// habitación por una puerta, baja al hijo del árbol que corresponde a esa puerta y sigue.
        /// Si sale por una pared, se corta.
        /// </summary>
        private void TraceRay(Vec3 origin, Vec3 end, RoomNode node)
        {
            Vec3 direction = Vec3.Normalize(end - origin);
            float remaining = Vec3.Distance(origin, end);

            // Un rayo no puede pasar por más habitaciones de las que hay.
            for (int depth = 0; depth < rooms.Count; depth++)
            {
                float exitDistance = node.Room.GetExitDistance(origin, direction);

                if (exitDistance >= remaining)
                {
                    AddSegment(origin, end);
                    return;
                }

                Vec3 exitPoint = origin + direction * exitDistance;
                AddSegment(origin, exitPoint);

                Door door = node.Room.FindDoorAt(exitPoint);
                if (door == null)
                {
                    return;
                }

                node = node.GetOrAddChild(door);
                origin = exitPoint;
                remaining -= exitDistance;
            }
        }

        private Room FindRoomContaining(Vec3 point)
        {
            foreach (Room room in rooms)
            {
                if (room.Contains(point))
                {
                    return room;
                }
            }

            return null;
        }

        private void AddSegment(Vec3 start, Vec3 end)
        {
            raySegments.Add(start);
            raySegments.Add(end);
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            for (int i = 0; i < raySegments.Count; i += 2)
            {
                Gizmos.DrawLine(raySegments[i], raySegments[i + 1]);
            }

            if (visibilityTree != null)
            {
                DrawTree(visibilityTree);
            }
        }

        // Dibuja el árbol: una línea de cada habitación a la puerta y de la puerta a la habitación hija.
        private void DrawTree(RoomNode node)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(node.Room.Center, 0.3f);

            foreach (RoomNode child in node.Children)
            {
                Vec3 doorPosition = new Vec3(child.Door.transform.position);
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(node.Room.Center, doorPosition);
                Gizmos.DrawLine(doorPosition, child.Room.Center);
                DrawTree(child);
            }
        }
    }
}
