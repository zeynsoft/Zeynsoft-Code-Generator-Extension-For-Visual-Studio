namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Constants
{
    public static class ServiceInterfaceCodeConstants
    {
        public const string serviceInterfaceCode =
@"using " + AppConstants.templateNamespace + @".Application.Dtos.Requests;
using " + AppConstants.templateNamespace + @".Application.Dtos.Responses;
using Zeynsoft.Library.CRUD.Abstractions.Services.Common;

namespace " + AppConstants.templateNamespace + @".Application.Abstractions.Services
{
    public interface I" + AppConstants.templateEntity + @"Service : ICommonWithGetsService<" + AppConstants.templateEntity + @"Req, " + AppConstants.templateEntity + @"Res>
    {
    }
}";
    }
}
