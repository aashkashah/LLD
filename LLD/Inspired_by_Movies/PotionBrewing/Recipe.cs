namespace LLD.Inspired_by_Movies.PotionBrewing
{
    public class Recipe
    {
        public int RecipeId { get; set; }
        public string Name { get; set; }
        public DifficultyTier Difficulty { get; set; }
        public List<(Ingredient ingredient, int quantity)> IngredientsRequired = new();
        public int BrewingDuration { get; set; }

        public Recipe(string name, DifficultyTier difficulty, List<(Ingredient ingredient, int quantity)> ingredientsRequired, int brewingDuration)
        {
            Name = name;
            Difficulty = difficulty;
            IngredientsRequired = ingredientsRequired;
            BrewingDuration = brewingDuration;
        }
    }

    public enum DifficultyTier
    {
        Beginner = 1,
        Intermediate = 2,
        Advanced = 3
    }

}


