using System.Diagnostics;


/*
public class LODChunkRenderingProcess : BaseChunkRenderingProcess
{
    public LODChunk Chunk;
    public byte[] ambientOcclusionData = new byte[32 * 32 * 32 * 6];

    public LODChunkRenderingProcess(LODChunk chunk)
    {
        Chunk = chunk;
        Chunk.Process = this;
        GenerateAmbientOcclusion = false;
    }

    public override bool Function()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        //var result = VoxelChunkGenerator.GenerateChunkMesh(this, new LODChunkHandler(Chunk));
        stopwatch.Start();
        //PBGEngine.Log("Rendered " + Chunk.WorldPosition + " in " + stopwatch.ElapsedMilliseconds + " " + result);
        return false;
    }

    public override void SetAmbientOcclusion(int index, byte ao) => ambientOcclusionData[index] = ao;

    public override void OnCompleteBase()
    {
        //PBGEngine.Log("Finished rendering " + Chunk.WorldPosition);
        if (Failed)
        {
            return;
        }

        try
        {
            Chunk.GenerateChunkMesh();
            if (Chunk.HasBlocks)
                Chunk.Renderer.Chunks.Add(Chunk);
        }
        catch (Exception e)
        {
            PBGEngine.Log(e.Message);
            throw;
        }

        Chunk.Status = ChunkStatus.Rendered;
        Chunk.Process = null;
    }
}
*/