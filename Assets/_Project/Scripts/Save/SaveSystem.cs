using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Project.Save
{
    public class SaveSystem
    {
        private bool _isInProgress;

        public void Save(string key, object value, Action<bool> callback = null)
        {
            if (_isInProgress)
            {
                callback?.Invoke(false);
                return;
            }

            SaveAsync(key, value, callback).Forget();
        }

        public void Load<T>(string key, Action<T> callback = null)
        {
            string path = BuildPath(key);

            if (File.Exists(path) == false)
            {
                return;
            }

            using var fileStream = new StreamReader(path);
            string json = fileStream.ReadToEnd();
            T data = JsonConvert.DeserializeObject<T>(json);

            callback?.Invoke(data);
        }

        public async UniTask<T> LoadAsync<T>(string key)
        {
            string path = BuildPath(key);

            if (!File.Exists(path))
                return default(T);

            using var fileStream = new StreamReader(path);
            string json = await fileStream.ReadToEndAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        public bool HasSave(string key)
        {
            return File.Exists(BuildPath(key));
        }

        public void DeleteSave(string key)
        {
            string path = BuildPath(key);

            if (File.Exists(path))
                File.Delete(path);
        }

        private async UniTask SaveAsync(string key, object value, Action<bool> callback)
        {
            _isInProgress = true;

            string path = BuildPath(key);
            string json = JsonConvert.SerializeObject(value);

            await using (var fileStream = new StreamWriter(path))
            {
                await fileStream.WriteAsync(json);
            }

            callback?.Invoke(true);
            _isInProgress = false;
        }

        private string BuildPath(string key)
        {
            if (string.IsNullOrEmpty(key))
                return Path.Combine(Application.persistentDataPath, "default_save.json");

            return Path.Combine(Application.persistentDataPath, key + ".json");
        }
    }
}