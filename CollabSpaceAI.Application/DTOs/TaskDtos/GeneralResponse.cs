using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.TaskDtos
{
    public class GeneralResponse<T>
    {
        public T Data { get; set; }
        public bool IsSuccess { get; set; }
        public List<string>? Messages { get; set; }
        public List<string>? ErrorMessages { get; set; }

        public static GeneralResponse<T> Success(T data, List<string>? messages = null)
        {
            return new GeneralResponse<T>
            {
                Data = data,
                IsSuccess = true,
                Messages = messages
            };
        }

        public static GeneralResponse<T> Fail(List<string>? errorMessages = null)
        {
            return new GeneralResponse<T>
            {
                IsSuccess = false,
                ErrorMessages = errorMessages
            };
        }
    }
}
