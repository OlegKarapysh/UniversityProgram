namespace UniversityClassLibrary.FileWork;

public class StateObject
{
    public readonly byte[] Buf;
    public readonly FileStream fs;
    public volatile bool EndInOut;
    public int ReadBytes;

    public StateObject(int BufSz, FileStream fsVal)
    {
        Buf = new byte[BufSz];
        fs = fsVal;
    }
}
