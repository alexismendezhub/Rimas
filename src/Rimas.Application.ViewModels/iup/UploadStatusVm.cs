using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.ViewModels.iup
{
    public class UploadStatusVm
    {
        public UploadStatusVm()
        {
            Errors = new List<string>();
        }
        public int DetailsId { get; set; }
        public string FileName { get; set; }
        public int RecordsCount { get; set; }
        public int ProcessedRecordsCount { get; set; }
        public int BatchesCount { get; set; }
        public int ProcessedBatchesCount { get; set; }

        public List<string> Errors { get; set; }
    }

}
