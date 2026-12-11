
using System.Collections.Generic;

namespace PetShopApiNovo.Models
{
    public static class DadosEmMemoria
    {
        public static List<Cliente> Clientes { get; set; }
            = new List<Cliente>();

        public static List<Pet> Pets { get; set; }
            = new List<Pet>();
    }
}
