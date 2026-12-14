using System.Collections.Generic;
using System.Text;

namespace MathDebbuger.BSP
{
    public class RoomNode
    {
        public Room Room { get; }

        public Door Door { get; }

        public RoomNode Parent { get; }

        public List<RoomNode> Children { get; } = new List<RoomNode>();

        public RoomNode(Room room, Door door, RoomNode parent)
        {
            Room = room;
            Door = door;
            Parent = parent;
        }

        public RoomNode GetOrAddChild(Door door)
        {
            foreach (RoomNode child in Children)
            {
                if (child.Door == door)
                {
                    return child;
                }
            }

            RoomNode newChild = new RoomNode(door.GetOtherRoom(Room), door, this);
            Children.Add(newChild);
            return newChild;
        }

        public bool Contains(Room room)
        {
            if (Room == room)
            {
                return true;
            }

            foreach (RoomNode child in Children)
            {
                if (child.Contains(room))
                {
                    return true;
                }
            }

            return false;
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            Append(builder, 0);
            return builder.ToString();
        }

        private void Append(StringBuilder builder, int depth)
        {
            builder.Append(' ', depth * 4);
            builder.Append(Room.name);
            if (Door != null)
            {
                builder.Append(" (por ").Append(Door.name).Append(')');
            }

            builder.AppendLine();

            foreach (RoomNode child in Children)
            {
                child.Append(builder, depth + 1);
            }
        }
    }
}
