using Domain.Utilities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucure.ResponseDto
{
    public class ResponseViewModel <T>
    {
        public T Data { get; set; }

        public StatusEnum StatusEnum { get; set; }

        public string Message { get; set; }
    }
    public class SucessResponseViewModel<T> : ResponseViewModel<T>
    {
        public SucessResponseViewModel(T data, string message = "")
        {
            Data = data;
            Message = message;
            StatusEnum = StatusEnum.Success;

        }
    }

    public class FailureResponseViewModel<T> : ResponseViewModel<T>
    {
        public FailureResponseViewModel(StatusEnum status, string message = "")
        {
            Data = default;
            Message = message;
            StatusEnum = status;

        }
    }
}
