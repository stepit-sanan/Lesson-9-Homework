using Lesson_9___Homework.DataAccess.Interface;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lesson_9___Homework.DataAccess.Concrete;

internal class JsonFileService<T> : IJsonFileService<T>
{
    private readonly string _path;
    private readonly JsonSerializerOptions _jsonOptions;
    public JsonFileService(string path)
    {
        _path = path;
        _jsonOptions = new JsonSerializerOptions()
        {
            WriteIndented = true
            //Converters = { new JsonStringEnumConverter() }
        };
    }

    public List<T> LoadData()
    {
        //file in movcudlugunu yoxlayir
        if (!File.Exists(_path)) //eger yoxdursa - geri bos list return etsin
            return new List<T>();

        string jsonString = File.ReadAllText(_path);
        List<T> data = JsonSerializer.Deserialize<List<T>>(jsonString, _jsonOptions);
        return data;
    }

    public void SaveDatas(List<T> datas)
    {
        string jsonString = JsonSerializer.Serialize<List<T>>(datas, _jsonOptions);
        File.WriteAllText(_path, jsonString);
    }
}
