public class StoreRoom
{
    public List<Ingredient> _Ingredients = new();

    public StoreRoom()
    {
        _Ingredients = new List<Ingredient>()
        {
            new Ingredient("boomslang skin", 3, MagicalCategory.CreaturePart),
            new Ingredient("lacewing flies", 3, MagicalCategory.CreaturePart),
            new Ingredient("moonstone", 3, MagicalCategory.Mineral),
        };
    }
}

