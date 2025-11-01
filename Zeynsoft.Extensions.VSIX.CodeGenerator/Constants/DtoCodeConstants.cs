namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Constants
{
    public static class DtoCodeConstants
    {
        public const string dtoReqCode =
@"using Zeynsoft.Library.DTO.Common;
namespace " + AppConstants.templateNamespace + @".Application.Dtos.Requests
{
    public class " + AppConstants.templateEntity + @"Req : ZynDto
    {
        
    }
}";
        public const string dtoResCode =
@"using Zeynsoft.Library.DTO.Common;
namespace " + AppConstants.templateNamespace + @".Application.Dtos.Responses
{
    public class " + AppConstants.templateEntity + @"Res : ZynDto
    {
        
    }
}";
    }
}
