// Assets/Scripts/Generation/IngredientGenerator.cs
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class IngredientGenerator
{
    private List<Ingredient> allIngredients;
    private bool ibsMode;

    [Header("Bias Multipliers")]
    public float favouredMultiplier = 2f;
    public float neutralMultiplier = 1f;
    public float unfavouredMultiplier = 0.5f;

    public IngredientGenerator(List<Ingredient> ingredients, bool ibsMode)
    {
        this.allIngredients = ingredients ?? new List<Ingredient>();
        this.ibsMode = ibsMode;
    }

    // Returns candidate pool for a slot after applying IBS filter and (optionally) staple exclusion
    private IEnumerable<Ingredient> FilterSlot(IngredientSlot slot, bool excludeStaples = false)
    {
        return allIngredients.Where(i =>
            i.slot == slot &&
            (!ibsMode || i.ibsSafe) &&
            (!excludeStaples || !i.isStaple)
        );
    }

    // Weighted random pick considering the Bias enum
    private Ingredient WeightedRandom(IEnumerable<Ingredient> pool)
    {
        var list = pool.ToList();
        if (list.Count == 0) throw new System.InvalidOperationException("Empty pool in WeightedRandom");

        float WeightOf(Ingredient ing)
        {
            switch (ing.bias)
            {
                case Bias.Favoured: return favouredMultiplier;
                case Bias.Neutral: return neutralMultiplier;
                case Bias.Unfavoured: return unfavouredMultiplier;
                default: return 1.0f;
            }
        }

        float total = list.Sum(WeightOf);
        float roll = UnityEngine.Random.Range(0f, total);
        float accum = 0f;
        foreach (var ing in list)
        {
            accum += WeightOf(ing);
            if (roll <= accum) return ing;
        }

        return list.Last();
    }

    // Generate one box: ensure 1 Carb, 1 Protein, 1 Vegetables (non-staple), 1 Fruit, + 0-1 Other
    public Ingredient[] GenerateBox()
    {
        List<Ingredient> box = new List<Ingredient>();

        // Carb
        var carbs = FilterSlot(IngredientSlot.Carb).ToList();
        if (carbs.Count == 0) Debug.LogWarning("No carbs available after filtering.");
        else box.Add(WeightedRandom(carbs));

        // Protein
        var proteins = FilterSlot(IngredientSlot.Protein).ToList();
        if (proteins.Count == 0) Debug.LogWarning("No proteins available after filtering.");
        else box.Add(WeightedRandom(proteins));

        // Vegetable (exclude staples)
        var vegs = FilterSlot(IngredientSlot.Vegetable, excludeStaples: true).ToList();
        if (vegs.Count == 0)
        {
            // fallback to any vegetable if excluding staples leaves none
            vegs = FilterSlot(IngredientSlot.Vegetable, excludeStaples: false).ToList();
            if (vegs.Count == 0) Debug.LogWarning("No vegetables available after filtering.");
        }
        if (vegs.Count > 0) box.Add(WeightedRandom(vegs));

        // Fruit
        var fruits = FilterSlot(IngredientSlot.Fruit).ToList();
        if (fruits.Count == 0) Debug.LogWarning("No fruits available after filtering.");
        else box.Add(WeightedRandom(fruits));

        // Add 0 or 1 extras
        if (UnityEngine.Random.value < 0.5f)
        {
            var others = FilterSlot(IngredientSlot.Other).ToList();
            if (others.Count > 0)
                box.Add(WeightedRandom(others));
        }

        // Ensure 2-5 ingredients (we naturally get 4 most times)
        if (box.Count < 2)
        {
            // if somehow less than 2 (very unlikely), fill with any allowed ingredient
            var fallback = allIngredients.Where(i => !i.isStaple && (!ibsMode || i.ibsSafe)).ToList();
            while (box.Count < 2 && fallback.Count > 0)
            {
                box.Add(WeightedRandom(fallback));
            }
        }

        return box.ToArray();
    }

    // Generate 7 boxes quickly (basic approach). Later we can add weekly constraints.
    public List<Ingredient[]> GenerateWeek()
    {
        List<Ingredient[]> week = new List<Ingredient[]>();
        for (int i = 0; i < 7; i++)
            week.Add(GenerateBox());
        return week;
    }
}
