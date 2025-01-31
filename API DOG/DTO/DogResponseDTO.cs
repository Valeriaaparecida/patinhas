using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_dog.DTO
{
    public class DogResponseDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
         public string Raca { get; set; }
        public string ImagemUrl { get; set; }
    }
}