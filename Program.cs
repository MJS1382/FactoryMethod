// This is an example of using Factory Method design patternt
// The Factory Method pattern suggests that you replace direct object construction calls (using the new operator)
// with calls to a special factory method. the objects are still created via the new operator, but it’s being called
// from within the factory method. Objects returned by a factory method are often referred to as products.
// ....................................................

Console.WriteLine("Factory Pattern Example");

Console.Write("Enter a path to search : ");
string inputPath = Console.ReadLine() ?? "";

Console.Write("Enter a regex to match : ");
string inputRegex = Console.ReadLine() ?? "";

FileSearchFactory factory = new FileSearchFactory();

if (OperatingSystem.IsWindows())
{
    IFileSearchProvider provider = factory.CreateProvider(HostOS.Windows);
    await provider.SearchFiles(inputPath, inputRegex);
}
else if (OperatingSystem.IsLinux())
{
    IFileSearchProvider provider = factory.CreateProvider(HostOS.Linux);
    await provider.SearchFiles(inputPath, inputRegex);
}
else
{
    throw new NotImplementedException($"File search provider for {Environment.OSVersion.Platform} is not implemented.");
}