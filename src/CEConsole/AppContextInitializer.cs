using libCompEmp;
namespace CEConsole;
public class AppContextInitializer
{
    public ApplicationContext Context { get; }
    public Repository Repository { get; }
    public CEFactory Factory { get; }

    public AppContextInitializer()
    {
        Context = new ApplicationContext();
        Repository = new Repository(Context);
        Factory = new CEFactory(Repository);
        Repository.FactoryRegistration(Factory);
    }
}