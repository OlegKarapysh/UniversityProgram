using System.Runtime.CompilerServices;

namespace UniversityClassLibrary.FileWork;

class FileProcess<T> : FileSimple
{
    public delegate void ProcessBuf<Type>(byte[] Buf, int BufLen, ref Type? CurVal);

    public delegate void ProcessVal<Type>(Type? CurVal, ref Type? Val);

    public bool IsOverl { get; private set; }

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

    private StateObject[] States = Array.Empty<StateObject>();

    private void InitBufs(bool IsOverl = false)
    {
        if (fIn is null)
        {
            return;
        }

        int NStates = IsOverl ? 2 : 1;
        States = new StateObject[NStates];

        for (; NStates > 0; NStates--)
            States[NStates - 1] = new StateObject(BufLen, fIn);
    }

    public FileProcess(string FNIn, bool IsOverl = false, int BufSize = FileBase.DefBufSize)
    {
        this.IsOverl = IsOverl;
        if (Init(FNIn, IsOverl))
        {
            BufLen = BufSize;
            InitBufs(IsOverl);
        }
    }

    public bool ProcessFilesSync(ProcessBuf<T> ProcBuf, ProcessVal<T> ProcVal, ref T? CalcVal)
    {
        long FileLen;
        T? CurCalcVal = default;
        bool Res = false;

        if (fIn is not null && (FileLen = GetInputFileSize()) != 0 && !IsOverl)
        {
            int NProcess = fIn.Read(States[0].Buf, 0, BufLen);
            ProcBuf(States[0].Buf, NProcess, ref CalcVal);
            Res = true;

            for (FileLen -= BufLen; FileLen >= 0; FileLen -= BufLen)
            {
                NProcess = fIn.Read(States[0].Buf, 0, BufLen);
                ProcBuf(States[0].Buf, NProcess, ref CurCalcVal);
                ProcVal(CurCalcVal, ref CalcVal);
            }
        }

        FreeRes();

        return Res;
    }

    static void EndOfRead(IAsyncResult Result)
    {
        if (Result.AsyncState is not StateObject Obj)
        {
            return;
        }

        Obj.ReadBytes = Obj.fs.EndRead(Result);
        Obj.EndInOut = true;
    }

    public bool ProcessFilesAsync(ProcessBuf<T> ProcBuf, ProcessVal<T> ProcVal, ref T? CalcVal)
    {
        long FileLen;
        T? CurCalcVal = default;
        bool Res = false;
        byte nBuf = 0;
        const byte nLastBuf = 1;

        if (fIn is not null && (FileLen = GetInputFileSize()) != 0 && IsOverl)
        {
            for (byte i = 0; i <= nLastBuf; i++)
                States[i].EndInOut = false;

            fIn.BeginRead(States[nBuf].Buf, 0, BufLen, EndOfRead, States[nBuf]);
            FileLen -= BufLen;

            while (!States[nBuf].EndInOut) ;
            ProcBuf(States[nBuf].Buf, States[nBuf].ReadBytes, ref CalcVal);

            Res = true;
            if (FileLen > 0)
            {
                States[nBuf].EndInOut = false;
                fIn.BeginRead(States[nBuf].Buf, 0, BufLen, EndOfRead, States[nBuf]);
                FileLen -= BufLen;
                while (!States[nBuf].EndInOut) ;

                do
                {
                    var nBufNew = (byte)(nBuf ^ 1);
                    States[nBufNew].EndInOut = false;
                    int NProcess = States[nBuf].ReadBytes;
                    if (FileLen <= 0)
                    {
                        ProcBuf(States[nBuf].Buf, NProcess, ref CurCalcVal);
                        ProcVal(CurCalcVal, ref CalcVal);
                        break;
                    }

                    fIn.BeginRead(States[nBufNew].Buf, 0, BufLen, EndOfRead, States[nBufNew]);
                    FileLen -= BufLen;

                    ProcBuf(States[nBuf].Buf, NProcess, ref CurCalcVal);
                    ProcVal(CurCalcVal, ref CalcVal);
                    nBuf = nBufNew;

                    while (!States[nBufNew].EndInOut) ;
                } while (true);
            }
        }

        FreeRes();
        return Res;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static async Task<int> WaitForReadEnd(Task<int> GetDataPart)
    {
        return await GetDataPart;
    }

    public bool ProcessFilesAsyncNet45(ProcessBuf<T> ProcBuf, ProcessVal<T> ProcVal, ref T? CalcVal)
    {
        long FileLen;
        T? CurCalcVal = default;
        byte nBuf = 0;
        bool Res = false;

        if (fIn is not null && (FileLen = GetInputFileSize()) != 0 && IsOverl)
        {
            Res = true;

            var GetDataPart = fIn.ReadAsync(States[nBuf].Buf, 0, BufLen);
            FileLen -= BufLen;
            int NProcess = WaitForReadEnd(GetDataPart).Result;
            ProcBuf(States[nBuf].Buf, NProcess, ref CalcVal);

            if (FileLen > 0)
            {
                GetDataPart = fIn.ReadAsync(States[nBuf].Buf, 0, BufLen);
                FileLen -= BufLen;
                NProcess = WaitForReadEnd(GetDataPart).Result;
                do
                {
                    var nBufNew = (byte)(nBuf ^ 1);
                    if (FileLen <= 0)
                    {
                        ProcBuf(States[nBuf].Buf, NProcess, ref CurCalcVal);
                        ProcVal(CurCalcVal, ref CalcVal);
                        break;
                    }

                    GetDataPart = fIn.ReadAsync(States[nBufNew].Buf, 0, BufLen);
                    FileLen -= BufLen;

                    ProcBuf(States[nBuf].Buf, NProcess, ref CurCalcVal);
                    ProcVal(CurCalcVal, ref CalcVal);
                    nBuf = nBufNew;

                    NProcess = WaitForReadEnd(GetDataPart).Result;
                } while (true);
            }
        }

        FreeRes();
        return Res;
    }
}