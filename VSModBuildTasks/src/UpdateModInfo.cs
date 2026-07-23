using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Build.Utilities;

namespace VSModBuildTasks;

public class UpdateModInfo : Task
{
    public required string FilePath { get; set; }
    public string? ModId { get; set; }
    public string? Version { get; set; }
    public string? Title { get; set; }
    public string? PackageId { get; set; }
    public string? Description { get; set; }
    public string? Authors { get; set; }
    public string? Url { get; set; }

    private bool TryLoadInputFile(out JsonObject modInfo)
    {
        try
        {
            var jsonContent = File.ReadAllText(FilePath);
            modInfo = JsonNode.Parse(jsonContent)?.AsObject() ?? throw new InvalidOperationException();
            return true;
        }
        catch (FileNotFoundException e)
        {
            Log.LogErrorFromException(e, false, false, FilePath);
        }
        catch (JsonException e)
        {
            Log.LogErrorFromException(e, false, false, FilePath);
        }
        catch (InvalidOperationException)
        {
            Log.LogError($"JSON file is not a valid object: {FilePath}");
        }
        modInfo = null!;
        return false;
    }
    
    private static void SetOrRemove(JsonObject obj, string key, string? value, Func<string, JsonNode?>? transform = null)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            var transformedValue = transform != null ? transform(value) : JsonValue.Create(value);
            if (transformedValue != null) {
                obj[key] = transformedValue;
            } else {
                obj.Remove(key);
            }
        }
        else
        {
            obj.Remove(key);
        }
    }

    public override bool Execute()
    {
        if (!TryLoadInputFile(out var modInfo))
        {
            return false;
        }
        
        SetOrRemove(modInfo, "version", Version);
        SetOrRemove(modInfo, "name", Title);
        SetOrRemove(modInfo, "description", Description);
        SetOrRemove(modInfo, "website", Url);
        SetOrRemove(modInfo, "modid", ModId);
        SetOrRemove(modInfo, "authors", Authors, it =>
        {
            var authorArray = it.Split(',', int.MaxValue, StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim())
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .ToArray();

            if (authorArray.Length == 0) {
                return null;
            }

            var authorJson = new JsonArray();
            foreach (var author in authorArray)
            {
                authorJson.Add(author);
            }
            return authorJson;
        });
        
        var updatedJson = modInfo.ToJsonString(JsonConstants.SerializerOptions);
        File.WriteAllText(FilePath, updatedJson);
        Log.LogMessage($"Successfully updated: {FilePath}");
        return true;
    }
}