namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Constants
{
    public static class ServiceRegistrationCodeConstants
    {
        public const string serviceRegistrationAbstractionsUsing =
@"using " + AppConstants.templateNamespace + @".Application.Abstractions.Services;";

        public const string serviceRegistrationPersistenceUsing =
@"using " + AppConstants.templateNamespace + @".Persistence.Services;";

        public const string serviceRegistrationCode =
@"services.AddScoped<I" + AppConstants.templateEntity + @"Service, " + AppConstants.templateEntity + @"Service>();";
    }
}
