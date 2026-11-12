using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoManager2409
{
    internal class TodoService
    {
        private  readonly TodoStorage storage;
        private readonly FileStorage fileStorage;

        public TodoService(FileStorage file)
        {
            fileStorage = file;
            this.storage = fileStorage.Load();
        }

        public IReadOnlyList<Zadacha> GetAll()
        {
            return storage.Todos;
        }

        public Zadacha FindById(int id)
        {
            foreach (Zadacha zadacha in storage.Todos)
            {
                if(zadacha.Id == id)
                {
                    return zadacha;
                }
            }
            return null;
        }

        public void Add(string title, string description, DateTime date)
        {
            Zadacha task = new Zadacha(storage.NextId, title, description, date, false);
            storage.Todos.Add(task);
            storage.NextId++;

            fileStorage.Save(storage);
        }

        public void Complete(int id)
        {
            Zadacha completedTask = FindById(id);

            if(completedTask == null)
            {
                throw new ArgumentException("Няма задача с такова Id.");
            }

            completedTask.Completed();
            fileStorage.Save(storage);
        }

        public void Delete(int  id)
        {
            Zadacha deleteTask = FindById(id);

            if (deleteTask == null)
            {
                throw new ArgumentException("Няма задача с такова Id.");
            }

            storage.Todos.Remove(deleteTask);
            fileStorage.Save(storage);
        }
    }
}
