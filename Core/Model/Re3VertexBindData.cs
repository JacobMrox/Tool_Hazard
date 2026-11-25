using System.Buffers.Binary;

namespace Tool_Hazard.Biohazard.Model
{
    /// <summary>
    /// Resident Evil 3's DAT vertex-bind chunk.  The first useful payload is
    /// a root-relative inverse bind translation for every joint; later data describes the
    /// seam triangles and vertices shared between two joints.
    /// </summary>
    public sealed class Re3VertexBindData
    {
        private readonly Emr.Vector[] _bindPose;

        public ReadOnlyMemory<byte> Data { get; }
        public int LimbCount { get; }
        public ReadOnlySpan<Emr.Vector> BindPose => _bindPose;

        private Re3VertexBindData(ReadOnlyMemory<byte> data, int limbCount, Emr.Vector[] bindPose)
        {
            Data = data;
            LimbCount = limbCount;
            _bindPose = bindPose;
        }

        public static bool TryParse(ReadOnlyMemory<byte> data, int jointCount, out Re3VertexBindData? result)
        {
            result = null;
            if (jointCount <= 0 || data.Length < 8) return false;

            ReadOnlySpan<byte> span = data.Span;
            int bindPoseOffset = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(4, 2));
            int limbCount = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(6, 2));
            int indexEnd;
            int bindPoseEnd;
            try
            {
                indexEnd = checked(8 + limbCount * 8);
                bindPoseEnd = checked(bindPoseOffset + jointCount * 6);
            }
            catch (OverflowException)
            {
                return false;
            }

            // A valid RE3 DAT keeps the limb index immediately after the
            // header and points at a complete array of packed XYZ shorts.
            if (limbCount <= 0 || indexEnd > span.Length || bindPoseOffset < indexEnd || bindPoseEnd > span.Length)
                return false;

            var bindPose = new Emr.Vector[jointCount];
            for (int i = 0; i < bindPose.Length; i++)
            {
                int offset = bindPoseOffset + i * 6;
                bindPose[i] = new Emr.Vector(
                    BinaryPrimitives.ReadInt16LittleEndian(span.Slice(offset, 2)),
                    BinaryPrimitives.ReadInt16LittleEndian(span.Slice(offset + 2, 2)),
                    BinaryPrimitives.ReadInt16LittleEndian(span.Slice(offset + 4, 2)));
            }

            result = new Re3VertexBindData(data, limbCount, bindPose);
            return true;
        }
    }
}
