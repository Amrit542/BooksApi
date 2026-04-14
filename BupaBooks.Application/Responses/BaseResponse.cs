using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Responses
{
    //TODO : Make BaseResponse generic
    public class BaseResponse
    {
        public BaseResponse()
        {
            IsSuccess = true;
        }

        public BaseResponse(string message)
        {
            Message = message;
        }

        public BaseResponse(string message, bool isSuccess)
        {
            IsSuccess=isSuccess;
            Message = message;
        }

        //TODO: Consider having an Enum instead
        public bool IsSuccess { get; set; }

        public bool IsPartial { get; set; }

        public string Message { get; set; }

        public List<string>? ValidationErrors { get; set; }

    }
}
