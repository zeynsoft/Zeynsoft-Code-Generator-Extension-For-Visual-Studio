namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Constants
{
    public static class ServiceCodeConstants
    {
        public const string serviceCode =

@"using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using " + AppConstants.templateNamespace + @".Application.Abstractions.Services;
using " + AppConstants.templateNamespace + @".Application.Dtos.Requests;
using " + AppConstants.templateNamespace + @".Application.Dtos.Responses;
using " + AppConstants.templateNamespace + @".Domain.Entities;
using " + AppConstants.templateNamespace + @".Persistence.Contexts;
using Zeynsoft.Library.CRUD.Services.Common;
using Zeynsoft.Library.DTO.Common;
using Zeynsoft.Library.Localization;
using Microsoft.AspNetCore.OData.Query;

namespace " + AppConstants.templateNamespace + @".Persistence.Services
{
    public class " + AppConstants.templateEntity + @"Service : ZynService<" + AppConstants.templateDbContext + @", " + AppConstants.templateEntity + @", " + AppConstants.templateEntity + @"Req, " + AppConstants.templateEntity + @"Res>, I" + AppConstants.templateEntity + @"Service
    {
        public " + AppConstants.templateEntity + @"Service(" + AppConstants.templateDbContext + @" context, IStringLocalizer<ZynResource> localizer) : base(context, localizer)
        {
        }

        protected override DbSet<" + AppConstants.templateEntity + @"> Table => _context." + AppConstants.templateEntityWithMultipleName + @";

        public async Task<ZynResultDto<IEnumerable<" + AppConstants.templateEntity + @"Res>>> GetAllAsync(ODataQueryOptions<" + AppConstants.templateEntity + @"Res> queryOptions)
        {
            return await GetODataResultAsync(queryOptions);
        }

        protected override Expression<Func<" + AppConstants.templateEntity + @", " + AppConstants.templateEntity + @"Res>> ToDto()
        {
            //return entity => new " + AppConstants.templateEntity + @"Res
            //{
            //    Id = entity.Id,
            //};

            throw new NotImplementedException();
        }
    }
}
";
    }
}
