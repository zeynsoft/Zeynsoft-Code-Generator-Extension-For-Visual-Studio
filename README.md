# Zeynsoft.Extensions.VSIX.CodeGenerator

A Visual Studio VSIX Extension that automates code generation for Onion Architecture-based projects.

## Features

This extension allows you to automatically generate the following code files:
- **DTOs** (Request & Response)
- **Service Interfaces**
- **Service Implementations**
- **Controllers**
- **Service Registration**

## Installation

1. Clone the repository
2. Open the solution and **Build** the project
3. Run the generated file from the build directory:
   ```
   Zeynsoft.Extensions.VSIX.CodeGenerator\bin\Debug\Zeynsoft.Extensions.VSIX.CodeGenerator.vsix
   ```
4. Restart Visual Studio

## Usage

1. In Visual Studio, open the extension from **View > Other Windows > Zeynsoft Code Generator**
2. Set your project paths:
   - **Application Path**: Path to your Application layer
   - **Persistence Path**: Path to your Persistence layer
   - **API Path**: Path to your API layer
   - **DbContext**: Name of your DbContext class
   - **Namespace**: Your project's main namespace
3. Enter the **Entity** name
4. Select the files you want to generate
5. Click the **Generate** button

### Profile Management

You can save and load your settings as profiles for different projects.

## Important - Constants Folder

This extension is configured for **Onion Architecture** and includes **my own library namespaces**. Before using, you **must** customize the following files according to your architecture:

```
Zeynsoft.Extensions.VSIX.CodeGenerator\Constants\
├── ControllerCodeConstants.cs
├── DtoCodeConstants.cs
├── ServiceCodeConstants.cs
├── ServiceInterfaceCodeConstants.cs
└── ServiceRegistrationCodeConstants.cs
```

You need to modify:
- **Using directives**: Add your own library namespaces
- **Base classes**: Use your own base controller, service, and DTO classes
- **Attributes**: Use your own custom attributes
- **Template structure**: Adjust to match your architectural patterns

### Persistence ServiceRegistration Placeholder

For the extension to automatically add service registrations, you need to add the following comment line to your `ServiceRegistration.cs` file in the Persistence layer:

```csharp
// Service Registration Placeholder - Do Not Delete - C.G. Huseyin INANC
```

The extension will locate this line and automatically insert new service registrations.

## License

This project is open source and free to use.

## Developer

**Huseyin INANC**
