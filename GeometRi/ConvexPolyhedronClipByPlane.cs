using System;
using System.Collections.Generic;
using System.Text;

namespace GeometRi
{
    public partial class ConvexPolyhedron : FiniteObject, IFiniteObject
    {

/// <summary>
/// Splits a convex polyhedron by a plane.
/// The positive part is the half-space n*x + D >= 0,
/// the negative part is n*x + D <= 0.
/// </summary>
public void SplitByPlane(
    Plane3d plane,
    out ConvexPolyhedron positive,
    out ConvexPolyhedron negative)
        {
            double tol = GeometRi3D.Tolerance;

            List<List<Point3d>> positiveFaces = new List<List<Point3d>>();
            List<List<Point3d>> negativeFaces = new List<List<Point3d>>();
            List<Point3d> sectionPoints = new List<Point3d>();

            // ------------------------------------------------------------
            // Classify all original vertices.
            // ------------------------------------------------------------

            int[] side = new int[numVertices];

            bool hasPositive = false;
            bool hasNegative = false;

            for (int i = 0; i < numVertices; i++)
            {
                double d = PlaneValue(plane, vertex[i]);

                if (d > tol)
                {
                    side[i] = 1;
                    hasPositive = true;
                }
                else if (d < -tol)
                {
                    side[i] = -1;
                    hasNegative = true;
                }
                else
                {
                    side[i] = 0;
                }
            }

            // The plane does not cut the interior of the polyhedron.
            // It either lies completely outside, touches the boundary,
            // or coincides with one of the faces.
            if (!hasPositive)
            {
                positive = null;
                negative = this;
                return;
            }

            if (!hasNegative)
            {
                positive = this;
                negative = null;
                return;
            }


            // ------------------------------------------------------------
            // Process every face independently.
            //
            // This is essentially Sutherland-Hodgman clipping,
            // applied to each polygonal face of the polyhedron.
            // ------------------------------------------------------------

            for (int i = 0; i < numFaces; i++)
            {
                Face f = face[i];

                List<Point3d> points = new List<Point3d>();

                for (int j = 0; j < f.vertex.Length; j++)
                {
                    points.Add(vertex[f.vertex[j]]);
                }

                List<Point3d> pFace = ClipFace(points, plane, true, tol);
                List<Point3d> nFace = ClipFace(points, plane, false, tol);

                if (pFace.Count >= 3)
                    positiveFaces.Add(pFace);

                if (nFace.Count >= 3)
                    negativeFaces.Add(nFace);
            }


            // ------------------------------------------------------------
            // Find the polygon created by the cutting plane.
            //
            // We use original edges because each intersection point
            // belongs to an edge of the convex polyhedron.
            // ------------------------------------------------------------

            for (int i = 0; i < numEdges; i++)
            {
                int i1 = edge[i].p1;
                int i2 = edge[i].p2;

                int s1 = side[i1];
                int s2 = side[i2];

                // An edge crossing the plane.
                if ((s1 > 0 && s2 < 0) ||
                    (s1 < 0 && s2 > 0))
                {
                    Segment3d segment =
                        new Segment3d(vertex[i1], vertex[i2]);

                    Point3d p =
                        plane.IntersectionWith(segment);

                    if (p != null)
                        AddUniquePoint(sectionPoints, p, tol);
                }
                else
                {
                    // If the cutting plane passes through an existing
                    // vertex, this vertex also belongs to the section.
                    if (s1 == 0)
                        AddUniquePoint(sectionPoints, vertex[i1], tol);

                    if (s2 == 0)
                        AddUniquePoint(sectionPoints, vertex[i2], tol);
                }
            }


            // ------------------------------------------------------------
            // Construct the section polygon.
            // ------------------------------------------------------------

            if (sectionPoints.Count >= 3)
            {
                List<Point3d> section =
                    OrderPointsOnPlane(
                        sectionPoints,
                        plane);

                // The section is an outer face of both new polyhedra.
                //
                // For the positive part the outward normal is -plane.Normal.
                // For the negative part the outward normal is +plane.Normal.

                positiveFaces.Add(
                    ReverseCopy(section));

                negativeFaces.Add(section);
            }


            // ------------------------------------------------------------
            // Build the two resulting polyhedra.
            // ------------------------------------------------------------

            positive = BuildPolyhedron(
                positiveFaces,
                tol);

            negative = BuildPolyhedron(
                negativeFaces,
                tol);
        }


        // =================================================================
        // Plane equation
        // =================================================================

        private static double PlaneValue(
            Plane3d plane,
            Point3d p)
        {
            return plane.A * p.X +
                   plane.B * p.Y +
                   plane.C * p.Z +
                   plane.D;
        }


        // =================================================================
        // Clip one polygonal face by the plane.
        // keepPositive = true  -> keep n*x + D >= 0
        // keepPositive = false -> keep n*x + D <= 0
        // =================================================================

        private static List<Point3d> ClipFace(
            List<Point3d> input,
            Plane3d plane,
            bool keepPositive,
            double tolerance)
        {
            List<Point3d> output =
                new List<Point3d>();

            if (input.Count == 0)
                return output;

            for (int i = 0; i < input.Count; i++)
            {
                Point3d a = input[i];
                Point3d b = input[(i + 1) % input.Count];

                double da = PlaneValue(plane, a);
                double db = PlaneValue(plane, b);

                bool insideA =
                    keepPositive
                        ? da >= -tolerance
                        : da <= tolerance;

                bool insideB =
                    keepPositive
                        ? db >= -tolerance
                        : db <= tolerance;


                // --------------------------------------------------------
                // Both points are inside.
                // --------------------------------------------------------

                if (insideA && insideB)
                {
                    AddUniqueConsecutive(output, b, tolerance);
                }

                // --------------------------------------------------------
                // Leaving the kept half-space.
                // --------------------------------------------------------

                else if (insideA && !insideB)
                {
                    Point3d p =
                        InterpolateToPlane(
                            a, b, da, db);

                    AddUniqueConsecutive(output, p, tolerance);
                }

                // --------------------------------------------------------
                // Entering the kept half-space.
                // --------------------------------------------------------

                else if (!insideA && insideB)
                {
                    Point3d p =
                        InterpolateToPlane(
                            a, b, da, db);

                    AddUniqueConsecutive(output, p, tolerance);

                    AddUniqueConsecutive(output, b, tolerance);
                }

                // --------------------------------------------------------
                // Both points are outside.
                // Nothing is added.
                // --------------------------------------------------------
            }


            // First and last point can become identical after clipping.
            RemoveClosingDuplicate(output, tolerance);

            return output;
        }


        // =================================================================
        // Intersection of a segment with the cutting plane.
        //
        // We calculate it directly instead of relying on a particular
        // return type of Plane3d.IntersectionWith().
        // =================================================================

        private static Point3d InterpolateToPlane(
            Point3d a,
            Point3d b,
            double da,
            double db)
        {
            // d(t) = da + t * (db - da)
            // d(t) = 0  ->  t = da / (da - db)

            double t = da / (da - db);

            return new Point3d(
                a.X + t * (b.X - a.X),
                a.Y + t * (b.Y - a.Y),
                a.Z + t * (b.Z - a.Z));
        }


        // =================================================================
        // Add a point unless it is equal to the last point.
        // =================================================================

        private static void AddUniqueConsecutive(
            List<Point3d> list,
            Point3d p,
            double tolerance)
        {
            if (list.Count == 0)
            {
                list.Add(p);
                return;
            }

            if (!SamePoint(
                list[list.Count - 1],
                p,
                tolerance))
            {
                list.Add(p);
            }
        }


        // =================================================================
        // Remove duplicated closing point.
        // =================================================================

        private static void RemoveClosingDuplicate(
            List<Point3d> list,
            double tolerance)
        {
            if (list.Count > 1 &&
                SamePoint(
                    list[0],
                    list[list.Count - 1],
                    tolerance))
            {
                list.RemoveAt(list.Count - 1);
            }
        }


        // =================================================================
        // Add a point to a list if it does not already exist.
        // =================================================================

        private static void AddUniquePoint(
            List<Point3d> list,
            Point3d p,
            double tolerance)
        {
            foreach (Point3d q in list)
            {
                if (SamePoint(p, q, tolerance))
                    return;
            }

            list.Add(p);
        }


        // =================================================================
        // Point comparison using GeometRi tolerance.
        // =================================================================

        private static bool SamePoint(
            Point3d a,
            Point3d b,
            double tolerance)
        {
            return Math.Abs(a.X - b.X) <= tolerance &&
                   Math.Abs(a.Y - b.Y) <= tolerance &&
                   Math.Abs(a.Z - b.Z) <= tolerance;
        }


        // =================================================================
        // Order section points around their centroid.
        //
        // The points are already coplanar. We construct two orthogonal
        // directions lying in the cutting plane and sort by polar angle.
        // =================================================================

        private static List<Point3d> OrderPointsOnPlane(
            List<Point3d> points,
            Plane3d plane)
        {
            Point3d center = new Point3d();

            foreach (Point3d p in points)
                center += p;

            center /= points.Count;


            Vector3d n =
                plane.Normal.Normalized;


            // Find a vector not parallel to the plane normal.
            Vector3d reference;

            if (Math.Abs(n.X) < 0.9)
                reference = new Vector3d(1, 0, 0);
            else
                reference = new Vector3d(0, 1, 0);


            // Two orthogonal directions lying in the cutting plane.
            Vector3d u =
                n.Cross(reference).Normalized;

            Vector3d v =
                n.Cross(u).Normalized;


            List<AnglePoint> ordered =
                new List<AnglePoint>();

            foreach (Point3d p in points)
            {
                Vector3d r =
                    new Vector3d(center, p);

                double x = r.Dot(u);
                double y = r.Dot(v);

                double angle =
                    Math.Atan2(y, x);

                ordered.Add(
                    new AnglePoint
                    {
                        Point = p,
                        Angle = angle
                    });
            }


            ordered.Sort(
                delegate (AnglePoint a, AnglePoint b)
                {
                    return a.Angle.CompareTo(b.Angle);
                });


            List<Point3d> result =
                new List<Point3d>();

            foreach (AnglePoint ap in ordered)
                result.Add(ap.Point);

            return result;
        }


        private struct AnglePoint
        {
            public Point3d Point;
            public double Angle;
        }


        // =================================================================
        // Reverse point order.
        // =================================================================

        private static List<Point3d> ReverseCopy(
            List<Point3d> points)
        {
            List<Point3d> result =
                new List<Point3d>(points);

            result.Reverse();

            return result;
        }


        // =================================================================
        // Build a ConvexPolyhedron from polygonal faces.
        //
        // Faces are supplied as Point3d lists. Identical points shared by
        // adjacent faces are merged into one vertex.
        // =================================================================

        private static ConvexPolyhedron BuildPolyhedron(
            List<List<Point3d>> polygons,
            double tolerance)
        {
            List<Point3d> vertices =
                new List<Point3d>();

            List<int[]> faces =
                new List<int[]>();


            foreach (List<Point3d> polygon in polygons)
            {
                List<int> indices =
                    new List<int>();

                foreach (Point3d p in polygon)
                {
                    int index =
                        FindVertex(vertices, p, tolerance);

                    if (index < 0)
                    {
                        index = vertices.Count;
                        vertices.Add(p);
                    }

                    // Avoid consecutive duplicate indices.
                    if (indices.Count == 0 ||
                        indices[indices.Count - 1] != index)
                    {
                        indices.Add(index);
                    }
                }


                // Remove duplicated closing vertex.
                if (indices.Count > 1 &&
                    indices[0] == indices[indices.Count - 1])
                {
                    indices.RemoveAt(indices.Count - 1);
                }


                // A valid polygon must contain at least 3 vertices.
                if (indices.Count >= 3)
                    faces.Add(indices.ToArray());
            }


            // ------------------------------------------------------------
            // Construct unique edges from face loops.
            // ------------------------------------------------------------

            List<ConvexPolyhedron.Edge> edges =
                new List<ConvexPolyhedron.Edge>();

            HashSet<EdgeKey> edgeSet =
                new HashSet<EdgeKey>();


            foreach (int[] f in faces)
            {
                for (int i = 0; i < f.Length; i++)
                {
                    int a = f[i];
                    int b = f[(i + 1) % f.Length];

                    EdgeKey key =
                        new EdgeKey(a, b);

                    if (edgeSet.Add(key))
                    {
                        edges.Add(
                            new ConvexPolyhedron.Edge(a, b));
                    }
                }
            }


            // ------------------------------------------------------------
            // Create Face objects.
            // ------------------------------------------------------------

            Face[] faceArray =
                new Face[faces.Count];

            for (int i = 0; i < faces.Count; i++)
            {
                faceArray[i] =
                    new Face(
                        faces[i].Length,
                        faces[i]);
            }


            return new ConvexPolyhedron(
                vertices.Count,
                edges.Count,
                faceArray.Length,
                vertices.ToArray(),
                edges.ToArray(),
                faceArray);
        }


        // =================================================================
        // Find an existing vertex.
        // =================================================================

        private static int FindVertex(
            List<Point3d> vertices,
            Point3d p,
            double tolerance)
        {
            for (int i = 0; i < vertices.Count; i++)
            {
                if (SamePoint(vertices[i], p, tolerance))
                    return i;
            }

            return -1;
        }


        // =================================================================
        // Undirected edge key.
        // =================================================================

        private struct EdgeKey : IEquatable<EdgeKey>
        {
            private readonly int a;
            private readonly int b;

            public EdgeKey(int p1, int p2)
            {
                if (p1 < p2)
                {
                    a = p1;
                    b = p2;
                }
                else
                {
                    a = p2;
                    b = p1;
                }
            }

            public bool Equals(EdgeKey other)
            {
                return a == other.a &&
                       b == other.b;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is EdgeKey))
                    return false;

                return Equals((EdgeKey)obj);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (a * 397) ^ b;
                }
            }
        }

    }
}
