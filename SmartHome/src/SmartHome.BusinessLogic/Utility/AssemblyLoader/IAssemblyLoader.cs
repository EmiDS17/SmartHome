namespace SmartHome.BusinessLogic.Utility.AssemblyLoader;

public interface IAssemblyLoader<TInterface>
{
    public List<string> GetImplementations();
    public TInterface? GetImplementation(string className, params object[] args);
}
