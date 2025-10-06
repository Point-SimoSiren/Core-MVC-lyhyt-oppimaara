using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Asiakkaat
{
    public int AsiakasId { get; set; }

    public string Nimi { get; set; } = null!;

    public string Puhelin { get; set; } = null!;

    public string? Osoite { get; set; }

    public string? Sahkoposti { get; set; }
}
