using Inheritance.Geometry.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;

namespace Inheritance.Geometry.Virtual
{
    public abstract class Body
    {
        public abstract bool ContainsPoint(Vector3 point);
        public abstract RectangularCuboid GetBoundingBox();

        public Vector3 Position { get; set; }

        protected Body(Vector3 position)
        {
            Position = position;
        }
    }

    public class Ball : Body
    {
        public double Radius { get; }

        public Ball(Vector3 position, double radius) : base(position)
        {
            Radius = radius;
        }

        public override bool ContainsPoint(Vector3 point)
        {
            Vector3 vector = point - Position;
            double length2 = vector.GetLength2();

            return length2 <= this.Radius * this.Radius;
        }

        public override RectangularCuboid GetBoundingBox()
        {
            double diametr = 2 * Radius;

            return new RectangularCuboid(Position, diametr, diametr, diametr);
        }
    }

    public class RectangularCuboid : Body
    {
        public double SizeX { get; }
        public double SizeY { get; }
        public double SizeZ { get; }

        public RectangularCuboid(Vector3 position, double sizeX, double sizeY, double sizeZ) : base(position)
        {
            SizeX = sizeX;
            SizeY = sizeY;
            SizeZ = sizeZ;
        }

        public override bool ContainsPoint(Vector3 point)
        {
            Vector3 minPoint = new Vector3(
                    Position.X - SizeX / 2,
                    Position.Y - SizeY / 2,
                    Position.Z - SizeZ / 2);
            Vector3 maxPoint = new Vector3(
                Position.X + SizeX / 2,
                Position.Y + SizeY / 2,
                Position.Z + SizeZ / 2);

            return point >= minPoint && point <= maxPoint;
        }

        public override RectangularCuboid GetBoundingBox()
        {
            return new RectangularCuboid(Position, SizeX, SizeY, SizeZ);
        }
    }

    public class Cylinder : Body
    {
        public double SizeZ { get; }

        public double Radius { get; }

        public Cylinder(Vector3 position, double sizeZ, double radius) : base(position)
        {
            SizeZ = sizeZ;
            Radius = radius;
        }

        public override bool ContainsPoint(Vector3 point)
        {
            double vectorX = point.X - Position.X;
            double vectorY = point.Y - Position.Y;
            double length2 = vectorX * vectorX + vectorY * vectorY;

            double minZ = Position.Z - SizeZ / 2;
            double maxZ = minZ + SizeZ;

            return length2 <= Radius * Radius && point.Z >= minZ && point.Z <= maxZ;
        }

        public override RectangularCuboid GetBoundingBox()
        {
            double diametr = 2 * Radius;

            return new RectangularCuboid(Position, diametr, diametr, SizeZ);
        }
    }

    public class CompoundBody : Body
    {
        public IReadOnlyList<Body> Parts { get; }

        public CompoundBody(IReadOnlyList<Body> parts) : base(parts[0].Position)
        {
            Parts = parts;
        }

        public override bool ContainsPoint(Vector3 point)
        {
            return Parts.Any(body => body.ContainsPoint(point));
        }

        public override RectangularCuboid GetBoundingBox()
        {
            Coord minCoord = new Coord(Int32.MaxValue, Int32.MaxValue, Int32.MaxValue);
            Coord maxCoord = new Coord(Int32.MinValue, Int32.MinValue, Int32.MinValue);

            foreach (Body part in Parts)
            {
                RectangularCuboid cuboid = part.GetBoundingBox();

                Vector3 minCuboidCoord = new Vector3(
                    cuboid.Position.X - cuboid.SizeX / 2,
                    cuboid.Position.Y - cuboid.SizeY / 2,
                    cuboid.Position.Z - cuboid.SizeZ / 2);
                Vector3 maxCuboidCoord = new Vector3(
                    cuboid.Position.X + cuboid.SizeX / 2,
                    cuboid.Position.Y + cuboid.SizeY / 2,
                    cuboid.Position.Z + cuboid.SizeZ / 2);

                minCoord.X = minCuboidCoord.X < minCoord.X ? minCuboidCoord.X : minCoord.X;
                minCoord.Y = minCuboidCoord.Y < minCoord.Y ? minCuboidCoord.Y : minCoord.Y;
                minCoord.Z = minCuboidCoord.Z < minCoord.Z ? minCuboidCoord.Z : minCoord.Z;

                maxCoord.X = maxCuboidCoord.X > maxCoord.X ? maxCuboidCoord.X : maxCoord.X;
                maxCoord.Y = maxCuboidCoord.Y > maxCoord.Y ? maxCuboidCoord.Y : maxCoord.Y;
                maxCoord.Z = maxCuboidCoord.Z > maxCoord.Z ? maxCuboidCoord.Z : maxCoord.Z;
            }

            Position = new Vector3(
                (minCoord.X + maxCoord.X) / 2,
                (minCoord.Y + maxCoord.Y) / 2,
                (minCoord.Z + maxCoord.Z) / 2);

            return new RectangularCuboid(Position, maxCoord.X - minCoord.X, maxCoord.Y - minCoord.Y, maxCoord.Z - minCoord.Z);
        }

        internal struct Coord
        {
            public double X;
            public double Y;
            public double Z;
            
            public Coord(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }
        }
    }
}