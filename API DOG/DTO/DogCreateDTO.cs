using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Api_dog.DTO
{
    public class DogCreateDTO
    {

        
        public string Nome { get; set; }

       
        public string Raca { get; set; }
    }
}