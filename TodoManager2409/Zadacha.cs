using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoManager2409
{
    internal class Zadacha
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

        public Zadacha(int id, string title, string description, DateTime date, bool isCompleted)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException("Id трябва да е положително");
            }
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentNullException("заглавие е задължително");
            }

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
