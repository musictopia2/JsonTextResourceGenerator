namespace JsonTextResourceGenerator;
[Generator] //this is important so it knows this class is a generator which will generate code for a class using it.
public class MySourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var declares = context.AdditionalTextsProvider.Combine(context.CompilationProvider)
            .Where(xx => Path.GetExtension(xx.Left.Path) == ".json")
            .Select(static (item, _) =>
            {
                CustomModel output;
                string fileName = Path.GetFileNameWithoutExtension(item.Left.Path);
                string details = item.Left.GetText()!.ToString();
                string fullNamespace = $"{item.Right.AssemblyName}.Resources";
                string className = fileName.Replace(" ", ""); //because no spaces allowed for class names obviously.
                output = new(className, details, fullNamespace);
                return output;
            })
            .Collect();
        context.RegisterSourceOutput(declares, Process);
    }
    private void Process(SourceProductionContext context, ImmutableArray<CustomModel> list)
    {
        foreach (var item in list)
        {
            string textToUse = $$"""""
             namespace {{item.Namespace}};
             internal static class {{item.ClassName}}
             {
                public static string GetJsonText()
                {
                    string fileContent = 
             """
             {{item.Content}}
             """;
                    return fileContent;
                }
             }
             """"";
            string finalName = $"{item.ClassName}.json.g.cs";
            context.AddSource(finalName, textToUse);
        }
    }
}