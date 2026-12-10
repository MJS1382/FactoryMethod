public class LinuxFind : IFileSearchProvider
{
    public string name => "Linux Find Command Provider";

    public async Task SearchFiles(string path, string regex)
    {
        var res = await Utilities.RunCommandAsync("/bin/sh", ["-c", $"find {path} -name {regex}"]);

        Console.WriteLine(res);
    }
}