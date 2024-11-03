namespace SmartHome.BusinessLogic.Utility.AssemblyLoader;

public interface IAssemblyLoader<TInterface>
{
    public List<string> GetImplementations();
    public TInterface? GetImplementation(int index, params object[] args);
}
