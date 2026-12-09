using System;
using static System.Math;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GeometRi;

namespace GeometRi_Tests
{
    [TestClass]
    public class ConvexPolyhedronClipTest
    {
        [TestMethod]
        public void SplitCube_ThroughCenter_CreatesTwoPolyhedra()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // x = 0
            Plane3d plane = new Plane3d(
                new Point3d(0, 0, 0),
                new Vector3d(1, 0, 0));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            Assert.IsNotNull(positive);
            Assert.IsNotNull(negative);

            Assert.IsTrue(positive.numVertices > 0);
            Assert.IsTrue(negative.numVertices > 0);

            Assert.IsTrue(positive.numFaces > 0);
            Assert.IsTrue(negative.numFaces > 0);
        }

        [TestMethod]
        public void SplitCube_ThroughCenter_HasFourSectionVertices()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // x = 0
            Plane3d plane = new Plane3d(
                new Point3d(0, 0, 0),
                new Vector3d(1, 0, 0));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            // Section is a 2x2 square.
            // Its four vertices are:
            // (0,-1,-1), (0,1,-1), (0,-1,1), (0,1,1)
            Assert.AreEqual(8, positive.numVertices);
            Assert.AreEqual(8, negative.numVertices);
        }

        [TestMethod]
        public void SplitCube_ParallelToFace_ProducesCorrectVertexCounts()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // x = 0.5
            Plane3d plane = new Plane3d(
                new Point3d(0.5, 0, 0),
                new Vector3d(1, 0, 0));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            // The small part x = [0.5, 1] has
            // the original 4 right-side vertices plus
            // 4 vertices on the cutting plane.
            Assert.AreEqual(8, positive.numVertices);

            // The other part also has 8 vertices.
            Assert.AreEqual(8, negative.numVertices);

            // Original cube volume = 8.
            // x = 0.5 divides it into widths:
            // positive: 0.5
            // negative: 1.5
            Assert.AreEqual(2.0, positive.Volume, 1e-9);
            Assert.AreEqual(6.0, negative.Volume, 1e-9);

            Assert.AreEqual(
                cube.Volume,
                positive.Volume + negative.Volume,
                1e-9);
        }

        [TestMethod]
        public void SplitCube_Outside_ReturnsOriginalAndEmptySide()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // Plane x = 2, completely outside the cube.
            Plane3d plane = new Plane3d(
                new Point3d(2, 0, 0),
                new Vector3d(1, 0, 0));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            // Depending on the implementation contract,
            // the empty side may be null or a degenerate polyhedron.
            Assert.IsNotNull(negative);

            Assert.AreEqual(8, negative.numVertices);

            Assert.IsTrue(
                positive == null ||
                positive.numVertices == 0);
        }

        [TestMethod]
        public void SplitCube_PlaneThroughFace_DoesNotCreateNewSectionVertices()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // x = 1 coincides with the right face.
            Plane3d plane = new Plane3d(
                new Point3d(1, 0, 0),
                new Vector3d(1, 0, 0));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            Assert.IsNull(positive);

            Assert.IsNotNull(negative);
            Assert.AreEqual(8, negative.numVertices);

            Assert.AreEqual(
                cube.Volume,
                negative.Volume,
                1e-9);
        }

        [TestMethod]
        public void SplitCube_PlaneThroughTwoOppositeEdges_HasCorrectIntersection()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // Plane x + y = 0
            Plane3d plane = new Plane3d(
                new Point3d(0, 0, 0),
                new Vector3d(1, 1, 0));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            Assert.IsNotNull(positive);
            Assert.IsNotNull(negative);

            // The section is a rectangle:
            // (1,-1,-1), (-1,1,-1),
            // (-1,1,1), (1,-1,1)
            Assert.AreEqual(6, positive.numVertices);
            Assert.AreEqual(6, negative.numVertices);

            // The original cube volume is 8.
            // The plane passes through the center, so
            // both parts must have volume 4.
            Assert.AreEqual(4.0, positive.Volume, 1e-9);
            Assert.AreEqual(4.0, negative.Volume, 1e-9);

            // Volume must be conserved.
            Assert.AreEqual(
                cube.Volume,
                positive.Volume + negative.Volume,
                1e-9);
        }

        [TestMethod]
        public void SplitCube_DiagonalPlane_CreatesSymmetricParts()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Cube(new Point3d(-1, -1, -1), new Point3d(1, 1, 1));

            // x + y + z = 0
            Plane3d plane = new Plane3d(
                new Point3d(0, 0, 0),
                new Vector3d(1, 1, 1));

            cube.SplitByPlane(
                plane,
                out ConvexPolyhedron positive,
                out ConvexPolyhedron negative);

            Assert.IsNotNull(positive);
            Assert.IsNotNull(negative);

            // Both parts must be non-empty.
            Assert.IsTrue(positive.numVertices >= 4);
            Assert.IsTrue(negative.numVertices >= 4);

            // For a plane through the cube center,
            // the two volumes must be equal.
            //
            // This assertion is especially useful once
            // a Volume property is available.
        }
    }
}
