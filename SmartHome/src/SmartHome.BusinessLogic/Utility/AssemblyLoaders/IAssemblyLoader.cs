namespace SmartHome.BusinessLogic.Utility.AssemblyLoaders;

public interface IAssemblyLoader<TInterface>
{
    public List<string> GetImplementations();
    public TInterface? GetImplementation(string className, params object[] args);
}
