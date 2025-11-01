using System.IO;
using System.Linq;
using Zeynsoft.Extensions.VSIX.CodeGenerator.Constants;
using Zeynsoft.Extensions.VSIX.CodeGenerator.Utils;

namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Services
{
    /// <summary>
    /// Provides methods to generate various code files for DTOs, services, and controllers.
    /// </summary>
    public static class CodeGeneratorService
    {
        /// <summary>
        /// Generates DTO request and response code files.
        /// </summary>
        /// <param name="path">The base path where the files will be generated.</param>
        /// <param name="_namespace">The namespace to be used in the generated code.</param>
        /// <param name="entity">The entity name to be used in the generated code.</param>
        /// <returns>True if the files were generated successfully, otherwise false.</returns>
        public static bool GenerateDtoCode(string path, string _namespace, string entity)
        {
            try
            {
                var dtoReqCode = DtoCodeConstants.dtoReqCode
                    .Replace(AppConstants.templateNamespace, _namespace)
                    .Replace(AppConstants.templateEntity, entity);

                var dtoResCode = DtoCodeConstants.dtoResCode
                    .Replace(AppConstants.templateNamespace, _namespace)
                    .Replace(AppConstants.templateEntity, entity);

                var dtoReqPath = Path.Combine(path, "Dtos", "Requests", entity + "Req.cs");
                var dtoResPath = Path.Combine(path, "Dtos", "Responses", entity + "Res.cs");

                if (File.Exists(dtoReqPath) || File.Exists(dtoResPath))
                    return false;

                if (!Directory.Exists(Path.Combine(path, "Dtos", "Requests")))
                {
                    Directory.CreateDirectory(Path.Combine(path, "Dtos", "Requests"));
                }

                if (!Directory.Exists(Path.Combine(path, "Dtos", "Responses")))
                {
                    Directory.CreateDirectory(Path.Combine(path, "Dtos", "Responses"));
                }

                File.WriteAllText(dtoReqPath, dtoReqCode);
                File.WriteAllText(dtoResPath, dtoResCode);

                return true;
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Generates a service interface code file.
        /// </summary>
        /// <param name="path">The base path where the file will be generated.</param>
        /// <param name="_namespace">The namespace to be used in the generated code.</param>
        /// <param name="entity">The entity name to be used in the generated code.</param>
        /// <returns>True if the file was generated successfully, otherwise false.</returns>
        public static bool GenerateServiceInterfaceCode(string path, string _namespace, string entity)
        {
            try
            {
                var serviceInterfaceCode = ServiceInterfaceCodeConstants.serviceInterfaceCode
                    .Replace(AppConstants.templateNamespace, _namespace)
                    .Replace(AppConstants.templateEntity, entity);

                var serviceInterfacePath = Path.Combine(path, "Abstractions", "Services", "I" + entity + "Service.cs");

                if (File.Exists(serviceInterfacePath))
                    return false;

                if (!Directory.Exists(Path.Combine(path, "Abstractions", "Services")))
                {
                    Directory.CreateDirectory(Path.Combine(path, "Abstractions", "Services"));
                }

                File.WriteAllText(serviceInterfacePath, serviceInterfaceCode);
                return true;
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Generates a service implementation code file.
        /// </summary>
        /// <param name="path">The base path where the file will be generated.</param>
        /// <param name="_namespace">The namespace to be used in the generated code.</param>
        /// <param name="entity">The entity name to be used in the generated code.</param>
        /// <param name="dbContext">The DbContext name to be used in the generated code.</param>
        /// <returns>True if the file was generated successfully, otherwise false.</returns>
        public static bool GenerateServiceCode(string path, string _namespace, string entity, string dbContext)
        {
            try
            {
                var serviceCode = ServiceCodeConstants.serviceCode
                    .Replace(AppConstants.templateNamespace, _namespace)
                    .Replace(AppConstants.templateEntity, entity)
                    .Replace(AppConstants.templateEntityWithMultipleName, NameHelper.ChangeToMultipleName(entity))
                    .Replace(AppConstants.templateDbContext, dbContext);

                var servicePath = Path.Combine(path, "Services", entity + "Service.cs");

                if (File.Exists(servicePath))
                    return false;

                if (!Directory.Exists(Path.Combine(path, "Services")))
                {
                    Directory.CreateDirectory(Path.Combine(path, "Services"));
                }

                File.WriteAllText(servicePath, serviceCode);
                return true;
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Generates a controller code file.
        /// </summary>
        /// <param name="path">The base path where the file will be generated.</param>
        /// <param name="_namespace">The namespace to be used in the generated code.</param>
        /// <param name="entity">The entity name to be used in the generated code.</param>
        /// <returns>True if the file was generated successfully, otherwise false.</returns>
        public static bool GenerateControllerCode(string path, string _namespace, string entity)
        {
            try
            {
                var controllerCode = ControllerCodeConstants.controllerCode
                    .Replace(AppConstants.templateNamespace, _namespace)
                    .Replace(AppConstants.templateEntity, entity)
                    .Replace(AppConstants.templateEntityWithMultipleName, NameHelper.ChangeToMultipleName(entity))
                    .Replace(AppConstants.templateEntityWithCamelCase, entity.Substring(0, 1).ToLower() + entity.Substring(1));

                var controllerPath = Path.Combine(path, "Controllers", NameHelper.ChangeToMultipleName(entity) + "Controller.cs");

                if (File.Exists(controllerPath))
                    return false;

                if (!Directory.Exists(Path.Combine(path, "Controllers")))
                {
                    Directory.CreateDirectory(Path.Combine(path, "Controllers"));
                }

                File.WriteAllText(controllerPath, controllerCode);
                return true;
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Generates service registration code and updates the ServiceRegistration.cs file.
        /// </summary>
        /// <param name="path">The base path where the file will be updated.</param>
        /// <param name="_namespace">The namespace to be used in the generated code.</param>
        /// <param name="entity">The entity name to be used in the generated code.</param>
        /// <returns>True if the file was updated successfully, otherwise false.</returns>
        public static bool GenerateServiceRegistrationCode(string path, string _namespace, string entity)
        {
            try
            {
                var serviceRegistrationCode = ServiceRegistrationCodeConstants.serviceRegistrationCode
                    .Replace(AppConstants.templateEntity, entity);

                var serviceRegistrationPath = Path.Combine(path, "ServiceRegistration.cs");

                if (!File.Exists(serviceRegistrationPath))
                    return false;

                string[] serviceRegistrationFile = File.ReadAllLines(serviceRegistrationPath);

                if (serviceRegistrationFile.Contains(serviceRegistrationCode))
                    return false;

                var using1 = ServiceRegistrationCodeConstants.serviceRegistrationAbstractionsUsing.Replace(AppConstants.templateNamespace, _namespace);
                var using2 = ServiceRegistrationCodeConstants.serviceRegistrationPersistenceUsing.Replace(AppConstants.templateNamespace, _namespace);
                string[] serviceRegistrationUsings = [];

                if (!serviceRegistrationFile.Contains(using1))
                    serviceRegistrationUsings = [.. serviceRegistrationUsings, using1];

                if (!serviceRegistrationFile.Contains(using2))
                    serviceRegistrationUsings = [.. serviceRegistrationUsings, using2];

                serviceRegistrationFile = [.. serviceRegistrationUsings, .. serviceRegistrationFile];

                for (int i = 0; i < serviceRegistrationFile.Length; i++)
                {
                    if (serviceRegistrationFile[i].Contains(AppConstants.placeHolderServiceRegistiration))
                    {
                        serviceRegistrationFile[i] = serviceRegistrationFile[i] + "\n" + serviceRegistrationCode;
                    }
                }

                File.WriteAllLines(serviceRegistrationPath, serviceRegistrationFile);
                return true;
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
                return false;
            }
        }
    }
}
