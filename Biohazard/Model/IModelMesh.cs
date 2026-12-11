using Tool_Hazard.Biohazard;

namespace Tool_Hazard.Biohazard.Model
{
    public interface IModelMesh
    {
        BioVersion Version { get; }
        int NumParts { get; }
        ReadOnlyMemory<byte> Data { get; }
        IModelMeshBuilder ToBuilder();
    }
}
