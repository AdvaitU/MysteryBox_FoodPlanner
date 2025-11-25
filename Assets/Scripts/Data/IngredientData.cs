// Assets/Scripts/Data/IngredientData.cs
using System;
using UnityEngine;

[Serializable]
public struct Ingredient
{
    public string id;             // unique slug e.g. "rice_white"
    public string displayName;    // e.g. "Rice (White)"
    public IngredientSlot slot;   // Carb, Protein, Fruit, Vegetable, Other
    public bool ibsSafe;          // true => OK during IBS flare-up
    public float price;           // default 0 for V1
    public Bias bias;             // Favoured / Neutral / Unfavoured (affects sampling)
    public bool isHealthy;        // pre-classified for "healthy" flag
    public bool isStaple;         // true for onions/tomatoes/potatoes etc.
    public string imagePath;      // optional: path to image/icon
    public string[] tags;         // pipe-separated tags in CSV, parsed to array
    public bool[] nutrients;      // boolean vector mapping to Nutrient enum
    public int count;             // times used this week (start 0)
}

public enum IngredientSlot
{
    Carb,
    Protein,
    Fruit,
    Vegetable,
    Other
}

// IMPORTANT: the index order defines the nutrient[] mapping
public enum Nutrient
{
    Protein,        // 0
    Carbohydrate,   // 1
    Fat,            // 2
    VitaminA,       // 3
    VitaminB12,     // 4
    VitaminC,       // 5
    VitaminD,       // 6
    Iron,           // 7
    Calcium,        // 8
    Folate          // 9
}

public enum Bias
{
    Favoured,
    Neutral,
    Unfavoured
}
