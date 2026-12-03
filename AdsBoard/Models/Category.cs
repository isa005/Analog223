using System.Collections.Generic;

namespace AdsBoard.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<Listing> Listings { get; set; } = new();
}
