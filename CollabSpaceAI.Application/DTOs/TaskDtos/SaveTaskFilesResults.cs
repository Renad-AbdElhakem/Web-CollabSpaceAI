using CollabSpaceAI.Domain.Entities.File;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.TaskDtos
{
    public class SaveTaskFilesResults
    {
        public List<string> FailedTaskFiles = new();
        public List<TaskFile> UploadedtaskFiles = new();
    }
}
