public class FileSearchFactory : IFileSearchFactory
{
    public IFileSearchProvider CreateProvider(HostOS os)
    {
        IFileSearchProvider res = os switch
        {
            HostOS.Windows => new WindowsDir(),
            HostOS.Linux => new LinuxFind(),
            _ => throw new NotImplementedException($"File search provider for {os} is not implemented.")
        };
        
        return res;
    }
}