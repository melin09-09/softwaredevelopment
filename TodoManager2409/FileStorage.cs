using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace TodoManager2409
{
    internal class FileStorage
    {
        private readonly string path;

        public FileStorage(string path)
        {
            this.path = path;
        }

        public TodoStorage Load()
        {
            if(!File.Exists(path))
            {
                return new TodoStorage();
            }
            string json = File.ReadAllText(path);
            TodoStorage todosStorage = JsonSerializer.Deserialize<TodoStorage>(json);
            return todosStorage;
        }
        public void Save(TodoStorage todosStorage)
        {
            string json = JsonSerializer.Serialize(todosStorage);

            File.WriteAllText(path, json);  
        }

    }
}
