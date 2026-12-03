using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoManager2409
{
    internal class TodoStorage
    {
        public List<Zadacha> Todos { get; set; } = new();

        public int NextId { get; set; } = 1;

    }
}
