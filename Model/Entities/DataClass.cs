using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public enum InsertResult
    {
        Success,
        AlreadyExists,
        OtherFailure
    }

    public class UploadInitRequest
    {
        public int RecordCount { get; set; }
        public string DeviceId { get; set; }
    }
}
