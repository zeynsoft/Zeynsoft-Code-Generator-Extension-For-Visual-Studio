namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Constants
{
    public static class ControllerCodeConstants
    {
        public const string controllerCode =
@"using " + AppConstants.templateNamespace + @".Application.Abstractions.Services;
using " + AppConstants.templateNamespace + @".Application.Dtos.Requests;
using " + AppConstants.templateNamespace + @".Application.Dtos.Responses;
using Zeynsoft.Library.Core.API.Controllers.Common;
using Zeynsoft.Library.DTO.Common;
using Zeynsoft.Auth.Application.Enums;
using Zeynsoft.Auth.Application.CustomAttributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace " + AppConstants.templateNamespace + @".API.Controllers
{
    public class " + AppConstants.templateEntityWithMultipleName + @"Controller(I" + AppConstants.templateEntity + @"Service " + AppConstants.templateEntityWithCamelCase + @"Service) : ZynController
    {
        private readonly I" + AppConstants.templateEntity + @"Service _" + AppConstants.templateEntityWithCamelCase + @"Service = " + AppConstants.templateEntityWithCamelCase + @"Service;

        [HttpGet]
        [AuthorizeDefinition(ActionType = ActionType.Reading, Definition = ""Get"", Menu = """ + AppConstants.templateEntityWithMultipleName + @""")]
        public async Task<ActionResult<ZynResultDto<IEnumerable<" + AppConstants.templateEntity + @"Res>>>> Get(ODataQueryOptions<" + AppConstants.templateEntity + @"Res> queryOptions)
        {
            return ZynResult(await _" + AppConstants.templateEntityWithCamelCase + @"Service.GetAllAsync(queryOptions));
        }

        [HttpPost]
        [AuthorizeDefinition(ActionType = ActionType.Writing, Definition = ""Create"", Menu = """ + AppConstants.templateEntityWithMultipleName + @""")]
        public async Task<IActionResult> Create([FromBody] " + AppConstants.templateEntity + @"Req req)
        {
            return ZynResult(await _" + AppConstants.templateEntityWithCamelCase + @"Service.AddAsync(req));
        }

        [HttpPut(""{id}"")]
        [AuthorizeDefinition(ActionType = ActionType.Updating, Definition = ""Update"", Menu = """ + AppConstants.templateEntityWithMultipleName + @""")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] " + AppConstants.templateEntity + @"Req req)
        {
            return ZynResult(await _" + AppConstants.templateEntityWithCamelCase + @"Service.UpdateAsync(id, req));
        }

        [HttpDelete(""{id}"")]
        [AuthorizeDefinition(ActionType = ActionType.Deleting, Definition = ""Delete"", Menu = """ + AppConstants.templateEntityWithMultipleName + @""")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            return ZynResult(await _" + AppConstants.templateEntityWithCamelCase + @"Service.RemoveAsync(id));
        }
    }
}";
    }
}
