using Tool_Hazard.Biohazard;

namespace Tool_Hazard.Biohazard.Room
{
    public interface IRdt
    {
        BioVersion Version { get; }
        ReadOnlyMemory<byte> Data { get; }
        IRdtBuilder ToBuilder();
    }

    public interface IRdtBuilder
    {
        IRdt ToRdt();
    }
}
