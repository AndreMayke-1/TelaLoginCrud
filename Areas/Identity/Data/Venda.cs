using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

public class Venda
{
    [Key]
    public int IdVenda { get; set; }

    public string Produto { get; set; } = string.Empty;

    public int Quantidade { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Preco { get; set; }

    public DateTime DataVenda { get; set; }
}