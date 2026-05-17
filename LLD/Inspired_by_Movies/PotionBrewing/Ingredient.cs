public class Ingredient
{
    public string Name { get; set; }

    public int Quantity { get; set; }

    public MagicalCategory Category { get; set; }

    public Ingredient(string name, int quantity, MagicalCategory category)
    {
        this.Name = name;
        this.Category = category;
        this.Quantity = quantity;
    }
}

public enum MagicalCategory
{
    Herb = 1,
    CreaturePart = 2,
    Mineral = 3,
    Liquid = 4
}