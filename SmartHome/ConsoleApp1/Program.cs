using DeviceImporter.Abstractions;
using SmartHome.BusinessLogic.Utility.AssemblyLoaders;

IAssemblyLoader<IDeviceImporter> assemblyLoader = new AssemblyLoader<IDeviceImporter>("C:\\Users\\Sebastian\\Desktop\\288168_286683\\Assemblies");

List<string> assemblies = assemblyLoader.GetImplementations();

foreach (var assembly in assemblies)
{
    Console.WriteLine(assembly);
}

IDeviceImporter importer = assemblyLoader.GetImplementation("JsonDeviceImporter");
foreach (var key in importer.GetRequiredParameters().Keys)
{
    Console.WriteLine(key);
}

Dictionary<string,object> dictionary = new Dictionary<string, object>
{
    {"Path", "C:\\Users\\Sebastian\\Desktop\\288168_286683\\files\\devices.json"}
};

importer.SetData(dictionary);

List<ImportedDevice> devices = importer.Import();

foreach (var device in devices)
{
    Console.WriteLine(device.Name);
}
