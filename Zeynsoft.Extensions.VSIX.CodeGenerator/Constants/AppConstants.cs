namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Constants
{
    public static class AppConstants
    {
        //Regedit
        public const string keyNameSettings = "Software\\CodeGeneratorByHuseyinInanc\\Settings";
        public const string keyNameProfile = "Software\\CodeGeneratorByHuseyinInanc\\Profile-";
        public const string registryApplicationPath = "ApplicationPath";
        public const string registryPersistencePath = "PersistencePath";
        public const string registryApiPath = "ApiPath";
        public const string registryDbContext = "DbContext";
        public const string registryCurrentProfile = "CurrentProfile";
        public const string registryProfileName = "ProfileName";
        public const string registryProfileNames = "ProfileNames";
        public const string registryNamespace = "Namespace";

        //Templates
        public const string templateNamespace = "{nspace_zyn}";
        public const string templateEntity = "{entity_zyn}";
        public const string templateEntityWithMultipleName = "{entity_multiple_name_zyn}";
        public const string templateEntityWithCamelCase = "{entity_camel_case_zyn}";
        public const string templateDbContext = "{dbcontext_zyn}";
        public const string placeHolderServiceRegistiration = "// Service Registration Placeholder - Do Not Delete - C.G. Huseyin INANC";
    }
}
