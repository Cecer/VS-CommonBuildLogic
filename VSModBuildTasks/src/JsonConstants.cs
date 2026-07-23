using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace VSModBuildTasks;

public static class JsonConstants
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static readonly JsonWriterOptions WriterOptions = new()
    {
        Indented = true,
        IndentSize = 4
    };
}