using System.Runtime.InteropServices;

namespace UniversityClassLibrary.FileWork;

class FileBase
{
    public const int DefBufSize = 4096;

    [DllImport("kernel32.dll", 
        CharSet = CharSet.Unicode, 
        SetLastError = true, 
        EntryPoint = "GetDiskFreeSpaceW")]
    static extern bool GetDiskFreeSpace(string lpRootPathName, 
        out int lpSectorsPerCluster, out int lpBytesPerSector,
        out int lpNumberOfFreeClusters, out int lpTotalNumberOfClusters);

    public static bool GetClusterSize(string path, ref int BufSize)
    {
        BufSize = DefBufSize;
        var rootPath = Path.GetPathRoot(path);
        if (string.IsNullOrEmpty(rootPath))
        {
            return false;
        }

        if (GetDiskFreeSpace(rootPath,
                out var sectorsPerCluster, out var bytesPerSector, out _, out _))
        {
            BufSize = bytesPerSector * sectorsPerCluster;
            return true;
        }
        return false;
    }

    public static bool OpenFile(ref FileStream? fs,
        string fileName, int buffLen, bool isRead = true, bool isOverlapped = false)
    {
        try
        {
            var fileMode = isRead ? FileMode.Open : FileMode.Create;
            var fileOptions = FileOptions.SequentialScan | (isOverlapped ? FileOptions.Asynchronous : FileOptions.None);
            var fileAccess = isRead ? FileAccess.Read : FileAccess.Write;
            fs = new FileStream(fileName, fileMode, fileAccess, FileShare.None, buffLen, fileOptions);
        }
        
        catch
        {
            return false;
        }
        return true;
    }

    public static void CloseFile(ref FileStream? fs)
    {
        if (fs != null)
        {
            fs.Close();
            fs = null;
        }
    }
}