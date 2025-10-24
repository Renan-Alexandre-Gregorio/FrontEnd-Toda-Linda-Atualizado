
using TodaLindaFrontEndV3.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace TodaLindaFrontEndV3.Models
{
    public class Produto
    {
        public Guid id { get; set; }
        public string Imagem { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
         public string categoriaNome { get; set; }

        public Guid CategoriaId { get; set; }
    }
}
