using System.Reflection;

namespace SmartHome.BusinessLogic.Utility.AssemblyLoaders;

public class AssemblyLoader<TInterface>(string path) : IAssemblyLoader<TInterface>
    where TInterface : class
{
    private readonly DirectoryInfo _directory = new(path);
    private List<Type>? _implementations;

    public List<string> GetImplementations()
    {
        var files = _directory
            .GetFiles("*.dll")
            .ToList();

        _implementations ??= new List<Type>();

        files.ForEach(file =>
        {
            var assemblyLoaded = Assembly.LoadFile(file.FullName);
            var loadedTypes = assemblyLoaded
                .GetTypes()
                .Where(t => t.IsClass && typeof(TInterface).IsAssignableFrom(t))
                .ToList();

            _implementations = _implementations
                .Union(loadedTypes)
                .ToList();
        });

        return _implementations.ConvertAll(t => t.Name);
    }

    public TInterface GetImplementation(string className, params object[] args)
    {
        _implementations ??= new List<Type>();

        if (_implementations.Count == 0)
        {
            GetImplementations();
        }

        var type = _implementations.FirstOrDefault(t => t.Name.Equals(className));
        if (type == null)
        {
            throw new InvalidOperationException("Implementation not found");
        }

        return Activator.CreateInstance(type, args) as TInterface ??
               throw new InvalidOperationException("Implementation not found");
    }
}
