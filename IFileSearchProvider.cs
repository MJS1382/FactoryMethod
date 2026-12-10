public interface IFileSearchProvider
{
    public string name { get; }
    public Task SearchFiles(string path, string regex);
}
