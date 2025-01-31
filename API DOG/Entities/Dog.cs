using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_DOG.Entities
{
    public class Dog
    {
         public int Id { get; set; }
        public string Nome { get; set; }
        public string Raca { get; set; }
        public string ImagemUrl { get; set; }
    }
}