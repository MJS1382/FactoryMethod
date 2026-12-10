public class WindowsDir : IFileSearchProvider
{
    public string name => "Windows Dir Command Provider";

    public async Task SearchFiles(string path, string regex)
    {
        var res = await Utilities.RunCommandAsync(
            "cmd.exe",
            ["/c", $"Dir {Path.Combine(path, regex)} /s /b"]
        );

        Console.WriteLine(res);
    }
}