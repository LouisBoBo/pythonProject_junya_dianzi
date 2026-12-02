using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.EAP.Infrastructure
{
    public enum ErrorOptionEnum
    {
        OK = 1,
        DownloadErr,
        InstallErr,
        UninstallErr,
        AbortErr,
        BackupErr,
        UnzipErr,
        StartErr,
        RunErr,    
        UploadLogErr,
        OtherErr,
        ApiResErr
    }
}
