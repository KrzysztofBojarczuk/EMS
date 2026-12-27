using EMS.CORE.Common;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Extensions
{
    public static class ResultToActionResultConverter
    {
        public static IActionResult Convert<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.Value);
            }

            switch (result.ErrorType)
            {
                case ErrorType.NotFound:
                    return new NotFoundObjectResult(result.Error);
                case ErrorType.BadRequest:
                    return new BadRequestObjectResult(result.Error);
                default:
                    return new BadRequestObjectResult(result.Error);
            }
        }
    }
}