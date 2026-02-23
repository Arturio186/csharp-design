using System;
using System.Collections.Generic;

namespace Inheritance.Geometry.Visitor
{
    public interface IVisitor 
    {
        Body Visit (Ball ball);
        Body Visit (RectangularCuboid rectangularCuboid);
        Body Visit (Cylinder cylinder);
        Body Visit (CompoundBody compoundBody);
    }

    public abstract class Body
    {
        public abstract Body Accept(IVisitor visitor);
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

        public override Body Accept(IVisitor visitor)
        {
            return visitor.Visit(this);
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

        public override Body Accept(IVisitor visitor)
        {
            return visitor.Visit(this);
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

        public override Body Accept(IVisitor visitor)
        {
            return visitor.Visit(this);
        }
    }

    public class CompoundBody : Body
    {
        public IReadOnlyList<Body> Parts { get; }

        public CompoundBody(IReadOnlyList<Body> parts) : base(parts[0].Position)
        {
            Parts = parts;
        }

        public override Body Accept(IVisitor visitor)
        {
            return visitor.Visit(this);
        }
    }

    public class BoundingBoxVisitor : IVisitor
    {
        public Body Visit(Ball ball)
        {
            double diametr = 2 * ball.Radius;

            return new RectangularCuboid(ball.Position, diametr, diametr, diametr);
        }

        public Body Visit(RectangularCuboid rectangularCuboid)
        {
            return new RectangularCuboid(rectangularCuboid.Position, 
                rectangularCuboid.SizeX, 
                rectangularCuboid.SizeY, 
                rectangularCuboid.SizeZ);
        }

        public Body Visit(Cylinder cylinder)
        {
            double diametr = 2 * cylinder.Radius;

            return new RectangularCuboid(cylinder.Position, diametr, diametr, cylinder.SizeZ);
        }

        public Body Visit(CompoundBody compoundBody)
        {
            Vector3 minCoord = new Vector3(Int32.MaxValue, Int32.MaxValue, Int32.MaxValue);
            Vector3 maxCoord = new Vector3(Int32.MinValue, Int32.MinValue, Int32.MinValue);

            Vector3 test = new Vector3(Int32.MaxValue, Int32.MaxValue, Int32.MaxValue); 

            foreach (Body part in compoundBody.Parts)
            {
                RectangularCuboid cuboid = part.Accept(new BoundingBoxVisitor()) as RectangularCuboid;

                Vector3 minCuboidCoord = new Vector3(
                    cuboid.Position.X - cuboid.SizeX / 2,
                    cuboid.Position.Y - cuboid.SizeY / 2,
                    cuboid.Position.Z - cuboid.SizeZ / 2);

                Vector3 maxCuboidCoord = new Vector3(
                    cuboid.Position.X + cuboid.SizeX / 2,
                    cuboid.Position.Y + cuboid.SizeY / 2,
                    cuboid.Position.Z + cuboid.SizeZ / 2);

                minCoord = new Vector3(
                    minCuboidCoord.X < minCoord.X ? minCuboidCoord.X : minCoord.X,
                    minCuboidCoord.Y < minCoord.Y ? minCuboidCoord.Y : minCoord.Y,
                    minCuboidCoord.Z < minCoord.Z ? minCuboidCoord.Z : minCoord.Z);

                maxCoord = new Vector3(
                    maxCuboidCoord.X > maxCoord.X ? maxCuboidCoord.X : maxCoord.X,
                    maxCuboidCoord.Y > maxCoord.Y ? maxCuboidCoord.Y : maxCoord.Y,
                    maxCuboidCoord.Z > maxCoord.Z ? maxCuboidCoord.Z : maxCoord.Z);
            }

            compoundBody.Position = new Vector3(
                (minCoord.X + maxCoord.X) / 2,
                (minCoord.Y + maxCoord.Y) / 2,
                (minCoord.Z + maxCoord.Z) / 2);

            return new RectangularCuboid(compoundBody.Position, 
                maxCoord.X - minCoord.X, 
                maxCoord.Y - minCoord.Y, 
                maxCoord.Z - minCoord.Z);
        }
    }

    public class BoxifyVisitor : IVisitor
    {
        public Body Visit(Ball ball)
        {
            double diametr = 2 * ball.Radius;

            return new RectangularCuboid(ball.Position, diametr, diametr, diametr);
        }

        public Body Visit(RectangularCuboid rectangularCuboid)
        {
            return new RectangularCuboid(rectangularCuboid.Position, 
                rectangularCuboid.SizeX, 
                rectangularCuboid.SizeY, 
                rectangularCuboid.SizeZ);
        }

        public Body Visit(Cylinder cylinder)
        {
            double diametr = 2 * cylinder.Radius;

            return new RectangularCuboid(cylinder.Position, diametr, diametr, cylinder.SizeZ);
        }

        public Body Visit(CompoundBody compoundBody)
        {
            List<Body> newParts = new List<Body>();

            foreach (Body part in compoundBody.Parts)
            {
                Body cuboid = part.Accept(new BoxifyVisitor());
                newParts.Add(cuboid);
            }

            return new CompoundBody(newParts);
        }
    }
}