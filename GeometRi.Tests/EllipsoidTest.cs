using System;
using static System.Math;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GeometRi;

namespace GeometRi_Tests
{
    [TestClass]
    public class EllipsoidTest
    {
        [TestMethod()]
        public void EllipsoidIntersectionWithLineTest()
        {
            Point3d p = new Point3d(0, 0, 0);
            Vector3d v1 = new Vector3d(4, 0, 0);
            Vector3d v2 = new Vector3d(0, 6, 0);
            Vector3d v3 = new Vector3d(0, 0, 9);
            Ellipsoid e = new Ellipsoid(p, v1, v2, v3);


            Line3d l = new Line3d(new Point3d(0, 0, 0), v1 = new Vector3d(1, 0, 0));
            Assert.IsTrue((Segment3d)e.IntersectionWith(l) == new Segment3d(new Point3d(-4, 0, 0), new Point3d(4, 0, 0)));

            l = new Line3d(new Point3d(0, 0, 0), v1 = new Vector3d(0, 1, 0));
            Assert.IsTrue((Segment3d)e.IntersectionWith(l) == new Segment3d(new Point3d(0, -6, 0), new Point3d(0, 6, 0)));

            l = new Line3d(new Point3d(0, 0, 0), v1 = new Vector3d(0, 0, 1));
            Assert.IsTrue((Segment3d)e.IntersectionWith(l) == new Segment3d(new Point3d(0, 0, -9), new Point3d(0, 0, 9)));


            p = new Point3d(0, 2, 1);
            v1 = new Vector3d(-1, 1, 3);
            l = new Line3d(p, v1);

            Segment3d s = (Segment3d)e.IntersectionWith(l);

            Assert.IsTrue(s.P1.IsOnBoundary(e));
            Assert.IsTrue(s.P2.IsOnBoundary(e));

        }

        [TestMethod()]
        public void EllipsoidIntersectionWithSegmentRelativeTest()
        {
            double tol = GeometRi3D.Tolerance;
            bool mode = GeometRi3D.UseAbsoluteTolerance;
            GeometRi3D.Tolerance = 0.01;
            GeometRi3D.UseAbsoluteTolerance = false;

            Point3d p = new Point3d(0, 0, 0);
            Vector3d v1 = new Vector3d(4, 0, 0);
            Vector3d v2 = new Vector3d(0, 6, 0);
            Vector3d v3 = new Vector3d(0, 0, 9);
            Ellipsoid e = new Ellipsoid(p, v1, v2, v3);

            Segment3d s = new Segment3d(new Point3d(-5, 0.01, 0), new Point3d(5, 0, 0));
            Assert.IsTrue((Segment3d)e.IntersectionWith(s) == new Segment3d(new Point3d(-4, 0, 0), new Point3d(4, 0, 0)));

            s = new Segment3d(new Point3d(0, -7, 0), new Point3d(0.01, 7, 0));
            Assert.IsTrue((Segment3d)e.IntersectionWith(s) == new Segment3d(new Point3d(0, -6, 0), new Point3d(0, 6, 0)));

            s = new Segment3d(new Point3d(0, 0, 0), new Point3d(0.01, 0, 10));
            Assert.IsTrue((Segment3d)e.IntersectionWith(s) == new Segment3d(new Point3d(0, 0, 0), new Point3d(0, 0, 9)));

            // Resore initial state
            GeometRi3D.UseAbsoluteTolerance = mode;
            GeometRi3D.Tolerance = tol;
        }

        [TestMethod()]
        public void EllipsoidIntersectionWithPlaneTest()
        {
            Point3d p = new Point3d(0, 0, 0);
            Vector3d v1 = new Vector3d(5, 0, 0);
            Vector3d v2 = new Vector3d(0, 4, 0);
            Vector3d v3 = new Vector3d(0, 0, 3);
            Ellipsoid e = new Ellipsoid(p, v1, v2, v3);

            Plane3d s = new Plane3d(1, 2, 3, 4);

            Ellipse res = (Ellipse)e.IntersectionWith(s);

            Assert.IsTrue(res.Center.IsInside(e));
            Assert.IsTrue(res.Center.Translate(res.MajorSemiaxis).BelongsTo(e));
            Assert.IsTrue(res.Center.Translate(res.MinorSemiaxis).BelongsTo(e));
            Assert.IsTrue(res.Center.Translate(-res.MajorSemiaxis).BelongsTo(e));
            Assert.IsTrue(res.Center.Translate(-res.MinorSemiaxis).BelongsTo(e));
            Assert.IsTrue(res.ParametricForm(0.01).BelongsTo(e));
            Assert.IsTrue(res.ParametricForm(0.11).BelongsTo(e));
            Assert.IsTrue(res.ParametricForm(0.55).BelongsTo(e));
            Assert.IsTrue(res.ParametricForm(0.876).BelongsTo(e));
        }

        [TestMethod()]
        public void EllipsoidProjectionToLineTest_1()
        {
            Point3d p = new Point3d(0, 0, 0);
            Vector3d v1 = new Vector3d(4, 0, 0);
            Vector3d v2 = new Vector3d(0, 6, 0);
            Vector3d v3 = new Vector3d(0, 0, 9);
            Ellipsoid e = new Ellipsoid(p, v1, v2, v3);

            p = new Point3d(1, 1, 1);
            v1 = new Vector3d(0, 1, 0);
            Line3d l = new Line3d(p, v1);
            Segment3d s = e.ProjectionTo(l);

            Segment3d res = new Segment3d(new Point3d(1, 6, 1), new Point3d(1, -6, 1));

            Assert.AreEqual(s,res);
        }

        [TestMethod()]
        public void EllipsoidProjectionToLineTest_2()
        {
            Point3d p = new Point3d(0, 0, 0);
            Vector3d v1 = new Vector3d(4, 0, 0);
            Vector3d v2 = new Vector3d(0, 6, 0);
            Vector3d v3 = new Vector3d(0, 0, 9);
            Ellipsoid e = new Ellipsoid(p, v1, v2, v3);

            p = new Point3d(1, 1, 1);
            v1 = new Vector3d(1, 1, 3);
            Line3d l = new Line3d(p, v1);
            Segment3d s = e.ProjectionTo(l);

            // Construct plane orthogonal to line and passing through segment end point
            // And check if it is touching ellipsoid
            Plane3d pl1 = new Plane3d(s.P1, v1);
            object obj = e.IntersectionWith(pl1);

            if (obj.GetType() == typeof(Point3d))
            {
                p = (Point3d)obj;
                if (p.BelongsTo(e)) {
                    Assert.IsTrue(true);
                }
                else
                {
                    Assert.Fail();
                }
            }
            else
            {
                Assert.Fail();
            }

        }

        [TestMethod]
        public void PointInEllipsoidTest()
        {
            Point3d p = new Point3d(1, 1, 1);
            Ellipsoid s = new Ellipsoid(p, new Vector3d(3,0,0), new Vector3d(0, 5, 0), new Vector3d(0, 0, 2));

            p = new Point3d(2, 2, 2);  // Point inside
            Assert.IsTrue(p.BelongsTo(s));
            Assert.IsTrue(p.IsInside(s));
            Assert.IsFalse(p.IsOutside(s));
            Assert.IsFalse(p.IsOnBoundary(s));

            p = new Point3d(1, 6, 1);  // Point on surface
            Assert.IsTrue(p.BelongsTo(s));
            Assert.IsFalse(p.IsInside(s));
            Assert.IsFalse(p.IsOutside(s));
            Assert.IsTrue(p.IsOnBoundary(s));

            p = new Point3d(1, 6.005, 1);  // Point outside
            Assert.IsFalse(p.BelongsTo(s));
            Assert.IsFalse(p.IsInside(s));
            Assert.IsTrue(p.IsOutside(s));
            Assert.IsFalse(p.IsOnBoundary(s));
        }

        [TestMethod()]
        public void ClosestPointTest()
        {
            Point3d p = new Point3d(0, 0, 0);
            Vector3d v1 = new Vector3d(10, 0, 0);
            Vector3d v2 = new Vector3d(0, 5, 0);
            Vector3d v3 = new Vector3d(0, 0, 3);
            Ellipsoid e = new Ellipsoid(p, v1, v2, v3);

            p = new Point3d(11, 0, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(10, 0, 0));

            p = new Point3d(-11, 0, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(-10, 0, 0));

            p = new Point3d(0, 6, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(0, 5, 0));

            p = new Point3d(0, -6, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(0, -5, 0));

            p = new Point3d(0, 0, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(0, 3, 0));

            p = new Point3d(0, 0, 0);
            v1 = new Vector3d(10, 0, 0);
            v2 = new Vector3d(0, 10, 0);
            v3 = new Vector3d(0, 0, 10);
            e = new Ellipsoid(p, v1, v2, v3);

            p = new Point3d(11, 11, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(Sqrt(50), Sqrt(50), 0));

            p = new Point3d(-11, 11, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(-Sqrt(50), Sqrt(50), 0));

            p = new Point3d(-11, -11, 0);
            Assert.AreEqual(e.ClosestPoint(p), new Point3d(-Sqrt(50), -Sqrt(50), 0));

            p = new Point3d(-6, -6, 6);
            double dist = Sqrt(3 * 6 * 6) - 10;
            Assert.IsTrue(Abs(e.ClosestPoint(p).DistanceTo(p) - dist) <= GeometRi3D.Tolerance);

            // Internal point
            p = new Point3d(-5, -5, 5);
            dist = Abs(Sqrt(3 * 5 * 5) - 10);
            Assert.IsTrue(Abs(e.ClosestPoint(p).DistanceTo(p) - dist) <= GeometRi3D.Tolerance);
        }

        [TestMethod()]
        public void IntersectsEllipsoidSphere_01()
        {
            // Separate
            Ellipsoid A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1));
            Sphere B = new Sphere(new Point3d(3.000000000001, 0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            B = new Sphere(new Point3d(-3.000000000001, 0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            B = new Sphere(new Point3d(0, 2.00001, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            B = new Sphere(new Point3d(0, -2.00001, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);
        }

        [TestMethod()]
        public void IntersectsEllipsoidSphere_02()
        {
            // Externaly touch
            Ellipsoid A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1));
            Sphere B = new Sphere(new Point3d(3.0, 0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            B = new Sphere(new Point3d(-3.0, 0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            B = new Sphere(new Point3d(0, 2.0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            B = new Sphere(new Point3d(0, -2.0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);
        }

        [TestMethod()]
        public void IntersectsEllipsoidSphere_03()
        {
            // Overlap
            Ellipsoid A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1));
            Sphere B = new Sphere(new Point3d(2.999, 0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            B = new Sphere(new Point3d(-2.999, 0, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            B = new Sphere(new Point3d(0, 1.999, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            B = new Sphere(new Point3d(0, -1.999, 0), 1);
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_01()
        {
            // Separate
            Ellipsoid A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1));
            Ellipsoid B = new Ellipsoid(new Point3d(3.001, 0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 2, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            B = new Ellipsoid(new Point3d(-3.000001, 0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 3, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            B = new Ellipsoid(new Point3d(0, 2.0001, 0), new Vector3d(1, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            B = new Ellipsoid(new Point3d(0, -2.00001, 0), new Vector3d(1, 0, 1), new Vector3d(0, 1, 0), new Vector3d(-2, 0, 2));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);

            A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 2), new Vector3d(0, 1, 0), new Vector3d(-1, 0, 1));
            B = new Ellipsoid(new Point3d(0, 2.001, 0), new Vector3d(1, 0, 1), new Vector3d(0, 1, 0), new Vector3d(-3, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 1);
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_02()
        {
            // Externaly touch
            Ellipsoid A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1));
            Ellipsoid B = new Ellipsoid(new Point3d(3.0, 0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 2, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            B = new Ellipsoid(new Point3d(-3.0, 0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 3, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            B = new Ellipsoid(new Point3d(0, 2.0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            B = new Ellipsoid(new Point3d(0, -2.0, 0), new Vector3d(1, 0, 1), new Vector3d(0, 1, 0), new Vector3d(-2, 0, 2));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);

            A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 2), new Vector3d(0, 1, 0), new Vector3d(-1, 0, 1));
            B = new Ellipsoid(new Point3d(0, 2.0, 0), new Vector3d(1, 0, 1), new Vector3d(0, 1, 0), new Vector3d(-3, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), 0);
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_03()
        {
            // Overlap
            Ellipsoid A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1));
            Ellipsoid B = new Ellipsoid(new Point3d(2.99, 0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 2, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            B = new Ellipsoid(new Point3d(-2.99, 0, 0), new Vector3d(1, 0, 0), new Vector3d(0, 3, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            B = new Ellipsoid(new Point3d(0, 1.99, 0), new Vector3d(1, 0, 0), new Vector3d(0, 1, 0), new Vector3d(0, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            B = new Ellipsoid(new Point3d(0, -1.99, 0), new Vector3d(1, 0, 1), new Vector3d(0, 1, 0), new Vector3d(-2, 0, 2));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);

            A = new Ellipsoid(new Point3d(0, 0, 0), new Vector3d(2, 0, 2), new Vector3d(0, 1, 0), new Vector3d(-1, 0, 1));
            B = new Ellipsoid(new Point3d(0, 1.99, 0), new Vector3d(1, 0, 1), new Vector3d(0, 1, 0), new Vector3d(-3, 0, 3));
            Assert.AreEqual(A.IntersectionCheck(B, GeometRi3D.DefaultTolerance), -1);
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_04()
        {
            // One ellipsoid completely inside another
            Ellipsoid A = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(5, 0, 0),
                new Vector3d(0, 5, 0),
                new Vector3d(0, 0, 5));

            Ellipsoid B = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(3, 0, 0),
                new Vector3d(0, 2, 0),
                new Vector3d(0, 0, 1));

            Assert.AreEqual(-1, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));
            Assert.AreEqual(-1, B.IntersectionCheck(A, GeometRi3D.DefaultTolerance));

            // Inner ellipsoid with rotated axes
            B = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(0, 3, 0),
                new Vector3d(-2, 0, 0),
                new Vector3d(0, 0, 1));

            Assert.AreEqual(-1, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_05()
        {
            Ellipsoid A = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(4, 0, 0),
                new Vector3d(0, 2, 0),
                new Vector3d(0, 0, 1));

            // Sphere with radius 0.5
            Ellipsoid B = new Ellipsoid(
                new Point3d(4.5, 0, 0),
                new Vector3d(0.5, 0, 0),
                new Vector3d(0, 0.5, 0),
                new Vector3d(0, 0, 0.5));

            // External tangency
            Assert.AreEqual(0, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));

            // Slight overlap
            B = B.Translate(new Vector3d(-0.001, 0, 0));
            Assert.AreEqual(-1, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));

            // Slight separation
            B = B.Translate(new Vector3d(0.002, 0, 0));
            Assert.AreEqual(1, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_06()
        {
            // Elongated ellipsoids
            Ellipsoid A = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(100, 0, 0),
                new Vector3d(0, 0.1, 0),
                new Vector3d(0, 0, 0.1));

            Ellipsoid B = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(0, 100, 0),
                new Vector3d(0.1, 0, 0),
                new Vector3d(0, 0, 0.1));

            Assert.AreEqual(-1, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));
            Assert.AreEqual(-1, B.IntersectionCheck(A, GeometRi3D.DefaultTolerance));
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_07()
        {
            double[] scales = { 1e-6, 1.0, 1e6 };

            foreach (double s in scales)
            {
                Ellipsoid A = new Ellipsoid(
                    new Point3d(0, 0, 0),
                    new Vector3d(2 * s, 0, 0),
                    new Vector3d(0, 1 * s, 0),
                    new Vector3d(0, 0, 0.5 * s));

                Ellipsoid B = new Ellipsoid(
                    new Point3d(3.1 * s, 0, 0),
                    new Vector3d(1 * s, 0, 0),
                    new Vector3d(0, 0.5 * s, 0),
                    new Vector3d(0, 0, 0.25 * s));

                Assert.AreEqual(1, A.IntersectionCheck(B, GeometRi3D.DefaultTolerance));
            }
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_08()
        {
            // Check ellipsoids exchange
            Ellipsoid A = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(4, 0, 0),
                new Vector3d(0, 2, 0),
                new Vector3d(0, 0, 1));

            Ellipsoid[] testEllipsoids =
            {
                new Ellipsoid(
                    new Point3d(5.1, 0, 0),
                    new Vector3d(2, 0, 0),
                    new Vector3d(0, 1, 0),
                    new Vector3d(0, 0, 0.5)),

                new Ellipsoid(
                    new Point3d(5.9, 0, 0),
                    new Vector3d(2, 0, 0),
                    new Vector3d(0, 1, 0),
                    new Vector3d(0, 0, 0.5)),

                new Ellipsoid(
                    new Point3d(0, 2.9, 0),
                    new Vector3d(1, 0, 1),
                    new Vector3d(0, 2, 0),
                    new Vector3d(-1, 0, 1)),

                new Ellipsoid(
                    new Point3d(0, 0, 0),
                    new Vector3d(0, 3, 0),
                    new Vector3d(-2, 0, 0),
                    new Vector3d(0, 0, 1))
            };

            foreach (Ellipsoid B in testEllipsoids)
            {
                int result1 = A.IntersectionCheck(B, GeometRi3D.DefaultTolerance);
                int result2 = B.IntersectionCheck(A, GeometRi3D.DefaultTolerance);

                Assert.AreEqual(result1, result2);
            }
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_09()
        {
            Ellipsoid A = new Ellipsoid(
                new Point3d(0, 0, 0),
                new Vector3d(4, 0, 0),
                new Vector3d(0, 2, 0),
                new Vector3d(0, 0, 1));

            Ellipsoid B = new Ellipsoid(
                new Point3d(5.9, 0, 0),
                new Vector3d(2, 0, 0),
                new Vector3d(0, 1, 0),
                new Vector3d(0, 0, 0.5));

            int reference = A.IntersectionCheck(B, GeometRi3D.DefaultTolerance);

            // Rotate both ellipsoids around the global Z axis
            Rotation R = new Rotation(new Vector3d(1, 2, 3), 0.73);

            A = A.Rotate(R, new Point3d(0, 0, 0));
            B = B.Rotate(R, new Point3d(0, 0, 0));

            int rotated = A.IntersectionCheck(B, GeometRi3D.DefaultTolerance);

            Assert.AreEqual(reference, rotated);
        }



        private static double RandomRange(Random rnd, double min, double max)
        {
            return min + rnd.NextDouble() * (max - min);
        }

        private static double RandomLogRange(Random rnd, double min, double max)
        {
            return Math.Exp(RandomRange(rnd, Math.Log(min), Math.Log(max)));
        }

        private static Ellipsoid RandomEllipsoid(Random rnd)
        {
            // Random center
            Point3d center = new Point3d(
                RandomRange(rnd, -5, 5),
                RandomRange(rnd, -5, 5),
                RandomRange(rnd, -5, 5));

            // Random semiaxis lengths (logarithmic distribution)
            double a = RandomLogRange(rnd, 0.1, 10.0);
            double b = RandomLogRange(rnd, 0.1, 10.0);
            double c = RandomLogRange(rnd, 0.1, 10.0);

            // Random orientation
            Vector3d axis = new Vector3d(
                RandomRange(rnd, -1, 1),
                RandomRange(rnd, -1, 1),
                RandomRange(rnd, -1, 1));

            while (axis.Norm < 1e-6)
            {
                axis = new Vector3d(
                    RandomRange(rnd, -1, 1),
                    RandomRange(rnd, -1, 1),
                    RandomRange(rnd, -1, 1));
            }

            Rotation rotation = new Rotation(
                axis.Normalized,
                RandomRange(rnd, 0, 2 * Math.PI));

            Vector3d v1 = new Vector3d(a, 0, 0).Rotate(rotation);
            Vector3d v2 = new Vector3d(0, b, 0).Rotate(rotation);
            Vector3d v3 = new Vector3d(0, 0, c).Rotate(rotation);

            return new Ellipsoid(center, v1, v2, v3);
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_Random()
        {
            Random rnd = new Random(12345);

            int numberOfTests = 1000;
            double tolerance = GeometRi3D.DefaultTolerance;

            Point3d origin = new Point3d(0, 0, 0);

            for (int i = 0; i < numberOfTests; i++)
            {
                Ellipsoid A = RandomEllipsoid(rnd);
                Ellipsoid B = RandomEllipsoid(rnd);

                // 1. Symmetry
                int resultAB = A.IntersectionCheck(B, tolerance);
                int resultBA = B.IntersectionCheck(A, tolerance);

                Assert.AreEqual(resultAB, resultBA,
                    $"Symmetry failed. Test #{i}, AB={resultAB}, BA={resultBA}");

                // 2. Translation invariance
                Vector3d shift = new Vector3d(
                    RandomRange(rnd, -100, 100),
                    RandomRange(rnd, -100, 100),
                    RandomRange(rnd, -100, 100));

                Ellipsoid At = A.Translate(shift);
                Ellipsoid Bt = B.Translate(shift);

                int resultTranslation = At.IntersectionCheck(Bt, tolerance);

                Assert.AreEqual(resultAB, resultTranslation,
                    $"Translation invariance failed. Test #{i}");

                // 3. Rotation invariance
                Vector3d axis = new Vector3d(
                    RandomRange(rnd, -1, 1),
                    RandomRange(rnd, -1, 1),
                    RandomRange(rnd, -1, 1));

                while (axis.Norm < 1e-6)
                {
                    axis = new Vector3d(
                        RandomRange(rnd, -1, 1),
                        RandomRange(rnd, -1, 1),
                        RandomRange(rnd, -1, 1));
                }

                Rotation rotation = new Rotation(
                    axis.Normalized,
                    RandomRange(rnd, 0, 2 * Math.PI));

                Ellipsoid Ar = A.Rotate(rotation, origin);
                Ellipsoid Br = B.Rotate(rotation, origin);

                int resultRotation = Ar.IntersectionCheck(Br, tolerance);

                Assert.AreEqual(resultAB, resultRotation,
                    $"Rotation invariance failed. Test #{i}");
            }
        }

        [TestMethod()]
        public void IntersectsTwoEllipsoids_RandomScale()
        {
            Random rnd = new Random(54321);

            int numberOfTests = 500;
            double tolerance = GeometRi3D.DefaultTolerance;

            for (int i = 0; i < numberOfTests; i++)
            {
                Ellipsoid A = RandomEllipsoid(rnd);
                Ellipsoid B = RandomEllipsoid(rnd);

                int reference = A.IntersectionCheck(B, tolerance);

                double scale = RandomLogRange(rnd, 1e-4, 1e4);

                Point3d origin = new Point3d(0, 0, 0);

                Ellipsoid As = A.Scale(scale, origin);
                Ellipsoid Bs = B.Scale(scale, origin);

                int result = As.IntersectionCheck(Bs, tolerance);

                Assert.AreEqual(reference, result,
                    $"Scale invariance failed. Test #{i}, scale={scale}");
            }
        }

    }
}
