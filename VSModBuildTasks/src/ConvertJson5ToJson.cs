using System.IO;
using System.Text;
using System.Text.Json;
using Microsoft.Build.Utilities;

namespace VSModBuildTasks;

public class ConvertJson5ToJson : Task
{
    public required string? InputFile { get; set; }

    public override bool Execute()
    {
        if (InputFile == null)
        {
            Log.LogError("InputFile is required");
            return false;
        }
        
        var outputFile = InputFile;
        if (InputFile.EndsWith(".json5"))
        {
            outputFile = Path.ChangeExtension(InputFile, ".json");
        }
        
        try
        {
            var jsonContent = File.ReadAllText(InputFile);
            jsonContent = Json5.Json5.ToJson(jsonContent, writerOptions: JsonConstants.WriterOptions);
            File.WriteAllText(outputFile, jsonContent, Encoding.UTF8);
            File.Delete(InputFile);
            return true;
        }
        catch (FileNotFoundException e)
        {
            Log.LogErrorFromException(e, false, false, InputFile);
        }
        catch (JsonException e)
        {
            Log.LogErrorFromException(e, false, false, InputFile);
        }
        
        Log.LogMessage($"Converted {InputFile} to {outputFile} and deleted the original");
        return true;
    }
}