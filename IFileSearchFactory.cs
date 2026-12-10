public interface IFileSearchFactory
{
    public IFileSearchProvider CreateProvider(HostOS os);
}
