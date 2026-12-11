using System.Buffers.Binary;
using Tool_Hazard.Biohazard.Model;

namespace Tool_Hazard.Biohazard.Model
{
    /// <summary>
    /// Replaces only native vertex positions while retaining the
    /// original mesh descriptors, primitive streams, UVs, padding and vertex indices byte-for-byte.
    /// Classic Biohazard cloth/hair morphs address fixed vertex slots, so rebuilding a mesh from an
    /// OBJ can make the engine deform unrelated faces even when the visible bind pose looks correct.
    /// </summary>
    public static class MorphSafeMeshEditor
    {
        public static IModelMesh ReplacePositions(IModelMesh target, IModelMesh edited, int targetPart = -1)
        {
            if (target.Version != edited.Version)
                throw new InvalidDataException("The edited OBJ was not converted to the target model version.");
            if (targetPart < -1 || targetPart >= target.NumParts)
                throw new ArgumentOutOfRangeException(nameof(targetPart));
            int expectedParts = targetPart < 0 ? target.NumParts : 1;
            if (edited.NumParts != expectedParts)
                throw new InvalidDataException(
                    $"Expected {expectedParts} OBJ object{(expectedParts == 1 ? "" : "s")}; found {edited.NumParts}. " +
                    "Use the OBJ exported from this model and keep every object and vertex.");

            return target.Version switch
            {
                BioVersion.Biohazard2 => ReplaceMd1((Md1)target, (Md1)edited, targetPart),
                BioVersion.Biohazard3 => ReplaceMd2((Md2)target, (Md2)edited, targetPart),
                _ => throw new NotSupportedException(
                    "Morph-safe position replacement currently supports RE2 and RE3 MD1/MD2 models. " +
                    "Survivor HMD uses its own equivalent position-only replacement path.")
            };
        }

        private static Md1 ReplaceMd1(Md1 target, Md1 edited, int targetPart)
        {
            byte[] data = target.Data.ToArray();
            int count = targetPart < 0 ? target.NumParts : 1;
            for (int sourcePart = 0; sourcePart < count; sourcePart++)
            {
                int destinationPart = targetPart < 0 ? sourcePart : targetPart;
                Md1.ObjectDescriptor targetTriangles = target.Objects[destinationPart * 2];
                Md1.ObjectDescriptor targetQuads = target.Objects[destinationPart * 2 + 1];
                Md1.ObjectDescriptor sourceTriangles = edited.Objects[sourcePart * 2];
                Md1.ObjectDescriptor sourceQuads = edited.Objects[sourcePart * 2 + 1];
                ValidateMd1Topology(target, targetTriangles, targetQuads, edited, sourceTriangles, sourceQuads,
                    destinationPart);

                ReadOnlySpan<Md1.Vector> positions = edited.GetPositionData(sourceTriangles);
                for (int i = 0; i < positions.Length; i++)
                    WriteVector(data, 12 + targetTriangles.vtx_offset + i * 8,
                        positions[i].x, positions[i].y, positions[i].z);

            }
            return new Md1(data);
        }

        private static void ValidateMd1Topology(
            Md1 target, Md1.ObjectDescriptor targetTriangles, Md1.ObjectDescriptor targetQuads,
            Md1 edited, Md1.ObjectDescriptor sourceTriangles, Md1.ObjectDescriptor sourceQuads, int part)
        {
            if (targetTriangles.vtx_count != sourceTriangles.vtx_count)
                throw VertexCountError(part, targetTriangles.vtx_count, sourceTriangles.vtx_count);
            ReadOnlySpan<Md1.Triangle> targetTriangleData = target.GetTriangles(targetTriangles);
            ReadOnlySpan<Md1.Triangle> sourceTriangleData = edited.GetTriangles(sourceTriangles);
            ReadOnlySpan<Md1.Quad> targetQuadData = target.GetQuads(targetQuads);
            ReadOnlySpan<Md1.Quad> sourceQuadData = edited.GetQuads(sourceQuads);
            if (targetTriangleData.Length != sourceTriangleData.Length || targetQuadData.Length != sourceQuadData.Length)
                throw TopologyError(part);
            for (int i = 0; i < targetTriangleData.Length; i++)
            {
                Md1.Triangle a = targetTriangleData[i], b = sourceTriangleData[i];
                if (a.v0 != b.v0 || a.v1 != b.v1 || a.v2 != b.v2) throw TopologyError(part);
            }
            for (int i = 0; i < targetQuadData.Length; i++)
            {
                Md1.Quad a = targetQuadData[i], b = sourceQuadData[i];
                if (a.v0 != b.v0 || a.v1 != b.v1 || a.v2 != b.v2 || a.v3 != b.v3) throw TopologyError(part);
            }
        }

        private static Md2 ReplaceMd2(Md2 target, Md2 edited, int targetPart)
        {
            byte[] data = target.Data.ToArray();
            int count = targetPart < 0 ? target.NumParts : 1;
            for (int sourcePart = 0; sourcePart < count; sourcePart++)
            {
                int destinationPart = targetPart < 0 ? sourcePart : targetPart;
                Md2.ObjectDescriptor targetObject = target.Objects[destinationPart];
                Md2.ObjectDescriptor sourceObject = edited.Objects[sourcePart];
                ValidateMd2Topology(target, targetObject, edited, sourceObject, destinationPart);

                ReadOnlySpan<Md2.Vector> positions = edited.GetPositionData(sourceObject);
                for (int i = 0; i < positions.Length; i++)
                    WriteVector(data, 8 + targetObject.vtx_offset + i * 8,
                        positions[i].x, positions[i].y, positions[i].z);

            }
            return new Md2(data);
        }

        private static void ValidateMd2Topology(
            Md2 target, Md2.ObjectDescriptor targetObject,
            Md2 edited, Md2.ObjectDescriptor sourceObject, int part)
        {
            if (targetObject.vtx_count != sourceObject.vtx_count)
                throw VertexCountError(part, targetObject.vtx_count, sourceObject.vtx_count);
            ReadOnlySpan<Md2.Triangle> targetTriangles = target.GetTriangles(targetObject);
            ReadOnlySpan<Md2.Triangle> sourceTriangles = edited.GetTriangles(sourceObject);
            ReadOnlySpan<Md2.Quad> targetQuads = target.GetQuads(targetObject);
            ReadOnlySpan<Md2.Quad> sourceQuads = edited.GetQuads(sourceObject);
            if (targetTriangles.Length != sourceTriangles.Length || targetQuads.Length != sourceQuads.Length)
                throw TopologyError(part);
            for (int i = 0; i < targetTriangles.Length; i++)
            {
                Md2.Triangle a = targetTriangles[i], b = sourceTriangles[i];
                if (a.v0 != b.v0 || a.v1 != b.v1 || a.v2 != b.v2) throw TopologyError(part);
            }
            for (int i = 0; i < targetQuads.Length; i++)
            {
                Md2.Quad a = targetQuads[i], b = sourceQuads[i];
                if (a.v0 != b.v0 || a.v1 != b.v1 || a.v2 != b.v2 || a.v3 != b.v3) throw TopologyError(part);
            }
        }

        private static InvalidDataException VertexCountError(int part, int expected, int actual) => new(
            $"Part {part:D2} has {actual} edited vertices; expected {expected}. " +
            "The native cloth/morph animation requires every original vertex slot.");

        private static InvalidDataException TopologyError(int part) => new(
            $"Part {part:D2} changed face order, face type, or vertex indices. " +
            "Re-export with vertex order preserved; importing this mesh would make the game deform the wrong faces.");

        private static void WriteVector(byte[] data, int offset, short x, short y, short z)
        {
            if (offset < 0 || offset + 6 > data.Length)
                throw new InvalidDataException("The native vertex table is truncated.");
            BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(offset, 2), x);
            BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(offset + 2, 2), y);
            BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(offset + 4, 2), z);
        }
    }
}
