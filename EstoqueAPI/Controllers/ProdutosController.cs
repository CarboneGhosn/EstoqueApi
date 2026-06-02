using EstoqueApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueApi.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private static List<Produto> produtos = new List<Produto>
    {
        new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Quantidade = 5 },
        new Produto { Id = 2, Nome = "Mouse", Preco = 80, Quantidade = 20 }
    };

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(produtos);
    }

    [HttpGet("{id}")]
    public IActionResult BuscarPorId(int id)
    {
        Produto? produto = produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            return NotFound("Produto não encontrado.");
        }

        return Ok(produto);
    }

    [HttpPost]
    public IActionResult Cadastrar(Produto produto)
    {
        produto.Id = produtos.Max(p => p.Id) + 1;

        produtos.Add(produto);

        return CreatedAtAction(nameof(BuscarPorId), new { id = produto.Id }, produto);
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Produto produtoAtualizado)
    {
        Produto? produto = produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            return NotFound("Produto não encontrado.");
        }

        produto.Nome = produtoAtualizado.Nome;
        produto.Preco = produtoAtualizado.Preco;
        produto.Quantidade = produtoAtualizado.Quantidade;

        return Ok(produto);
    }

    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        Produto? produto = produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            return NotFound("Produto não encontrado.");
        }

        produtos.Remove(produto);

        return NoContent();
    }
}
