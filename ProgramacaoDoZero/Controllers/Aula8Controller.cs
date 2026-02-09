using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            var mensagem = "Olá mundo via API!";

            return mensagem;
        }

        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string OlaMundoPersonalizado(string nome)
        {
            var mensagem = "Olá mundo via API " + nome + "!";

            return mensagem;
        }

        [Route("somar")]
        [HttpGet]
        public string Somar(decimal valor1, decimal valor2)
        {
            var soma = valor1 + valor2;

            var mensagem = "A soma é " + soma + ". (via API)";

            return mensagem;
        }

        [Route("media")]
        [HttpGet]
        public string Media(decimal valor1, decimal valor2)
        {
            var media = (valor1 + valor2) /2;

            var mensagem = "A média é " + media + ". (via API)";

            return mensagem;
        }

        [Route("terreno")]
        [HttpGet]
        public string Terreno(decimal valor1, decimal valor2, decimal valor3)
        {
            var area = valor1 * valor2;

            var valor = area * valor3;

            var mensagem = "A área do terreno é de " + area + " m² e o valor do terreno é de R$" + valor + ". (via API)";

            return mensagem;
        }

        [Route("troco")]
        [HttpGet]
        public string Troco(decimal valor1, decimal valor2, decimal valor3)
        {
            var preco = valor1 * valor2;

            var troco = valor3 - preco;

            var mensagem = "O troco do cliente é de R$" + troco + ". (via API)";

            return mensagem;
        }

        [Route("pagamento")]
        [HttpGet]
        public string Pagamento(string nome, decimal valor1, decimal valor2)
        {
            var pagamento = valor1 * valor2;

            var mensagem = "O pagamento para " + nome + " deve ser de R$" + pagamento + ". (via API)";

            return mensagem;
        }

        [Route("consumo")]
        [HttpGet]
        public string Consumo(decimal valor1, decimal valor2)
        {
            var consumo = valor1 / valor2;

            var mensagem = "O consumo médio do veículo é de " + consumo + "km por litro. (via API)";

            return mensagem;
        }
    }
}
