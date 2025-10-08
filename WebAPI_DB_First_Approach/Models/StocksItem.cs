using System;
using System.Collections.Generic;

namespace WebAPI_DB_First_Approach.Models;

public partial class StocksItem
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal? Value { get; set; }
}
