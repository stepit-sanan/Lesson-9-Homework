using Lesson_9___Homework.DataAccess.Interface;
using System.Text.Json;

namespace Lesson_9___Homework.DataAccess.Concrete;

internal class JsonFileService<T> : IJsonFileService<T>
{
    private readonly string _path;
    public JsonFileService(string path)
    {
        _path = path;
    }

    public List<T> LoadData()
    {
        //file in movcudlugunu yoxlayir
        if (File.Exists(_path)) //eger yoxdursa - geri bos list return etsin
            return new List<T>();

        string jsonString = File.ReadAllText(_path);
        var data = JsonSerializer.Deserialize<List<T>>(jsonString);
        return data;
    }

    public void SaveDatas(List<T> datas)
    {
        var jsonString = JsonSerializer.Serialize<List<T>>(datas);
        File.WriteAllText(_path, jsonString);
    }
}
