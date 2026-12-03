using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TodoManager2409
{
    public class Zadacha
    {
        private bool isComleted;
        private string title;
        public int Id { get; set; }
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Заглавието е задължително");

                title = value;
            }
        }
        public string Description { get; set; }
        
        public DateTime Date { get; set; }
        public bool IsCompleted
        {
            get
            {
                return isComleted;
            }
            private set
            {
                isComleted = value;
            }
        }

        public Zadacha(int id, string title, string description, DateTime date)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException("Id трябва да е положително");
            }
            if (date.Date < DateTime.Today)
            {
                throw new ArgumentNullException("заглавие е задължително");
            }

            Id = id;
            Title = title;
            Description = description;
            Date = date;
            IsCompleted = false;
        }

        [JsonConstructor]
        public Zadacha(int id, string title, string description, DateTime date, bool isCompleted)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException("Id трябва да е положително");

            Id = id;
            Title = title;
            Description = description;
            Date = date;
            IsCompleted = isCompleted;

        }
        public void Completed()
        {
            if (IsCompleted)
                throw new InvalidOperationException(
                    "Задачата вече е завършена.");

            isComleted = true;
        }

        public override string ToString()
        {
            var status = IsCompleted ? "Завършена" : "Незавършена";

            return $"{Id}. {Title} | {Description} | {Date:d} | {status}";
        }
        
    }
}
