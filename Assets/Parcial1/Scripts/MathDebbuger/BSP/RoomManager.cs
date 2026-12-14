using System.Collections.Generic;
using UnityEngine;

namespace MathDebbuger.BSP
{
    public class RoomManager : MonoBehaviour
    {
        [SerializeField] private List<Room> rooms = new List<Room>();
        [SerializeField] private FrustumController frustum;

        [Header("Debug")]
        [SerializeField, TextArea(3, 10)] private string visibilityTreeText;

        private Room currentRoom;
        private RoomNode visibilityTree;

        private readonly List<Vec3> lineSegments = new List<Vec3>();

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

        private void LateUpdate()
        {
            Vec3 eye = new Vec3(frustum.transform.position);

            Room room = FindRoomContaining(eye);
            if (room != null)
            {
                currentRoom = room;
            }

            lineSegments.Clear();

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

            foreach (List<Line> lines in frustum.Lines)
            {
                foreach (Line line in lines)
                {
                    Vec3 lastVisible = TraceLine(line, eye, visibilityTree);
                    AddSegment(eye, lastVisible);
                }
            }

            foreach (Room otherRoom in rooms)
            {
                otherRoom.SetVisible(visibilityTree.Contains(otherRoom));
            }

            visibilityTreeText = visibilityTree.ToString();
        }

        private Vec3 TraceLine(Line line, Vec3 eye, RoomNode node)
        {
            Vec3 lastInside = eye;

            for (int i = line.points.Count - 1; i >= 0; i--)
            {
                Vec3 point = line.points[i].position;

                if (node.Room.Contains(point))
                {
                    lastInside = point;
                    continue;
                }

                Door door = node.Room.FindDoorCrossed(lastInside, point);

                if (door != null)
                {
                    Room nextRoom = door.GetOtherRoom(node.Room);
                    if (nextRoom.Contains(point))
                    {
                        node = node.GetOrAddChild(door);
                        lastInside = point;
                    }

                    continue;
                }

                if (node.Room.IsInNeighbor(point))
                {
                    return lastInside;
                }
            }

            return lastInside;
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
            lineSegments.Add(start);
            lineSegments.Add(end);
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            for (int i = 0; i < lineSegments.Count; i += 2)
            {
                Gizmos.DrawLine(lineSegments[i], lineSegments[i + 1]);
            }

            if (visibilityTree != null)
            {
                DrawTree(visibilityTree);
            }
        }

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
