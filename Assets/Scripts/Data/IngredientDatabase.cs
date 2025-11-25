using UnityEngine;// Assets/Scripts/Data/IngredientDatabase.cs
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Linq;

public static class IngredientDatabase
{
    // Call this at startup to load all ingredients from CSV.
    public static List<Ingredient> LoadIngredients()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Data/ingredients.csv");

        List<Ingredient> ingredients = new List<Ingredient>();

        if (!File.Exists(path))
        {
            Debug.LogError("[IngredientDatabase] CSV not found at: " + path);
            return ingredients;
        }

        string[] lines = File.ReadAllLines(path);

        if (lines.Length <= 1)
        {
            Debug.LogWarning("[IngredientDatabase] CSV has no data rows.");
            return ingredients;
        }

        // assume first line is header
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            // naive split - ensure you don't use commas inside fields in the CSV
            string[] cols = line.Split(',');

            if (cols.Length < 12)
            {
                Debug.LogWarning($"[IngredientDatabase] Skipping malformed CSV row {i + 1}: {line}");
                continue;
            }

            string id = cols[0].Trim();
            string displayName = cols[1].Trim();

            IngredientSlot slot = IngredientSlot.Carb;
            if (!System.Enum.TryParse(cols[2].Trim(), out slot))
                Debug.LogWarning($"[IngredientDatabase] Unknown slot '{cols[2]}' in row {i + 1}");

            bool ibsSafe = ParseBool(cols[3].Trim(), true);
            float price = ParseFloat(cols[4].Trim(), 0f);

            Bias bias = Bias.Neutral;
            if (!System.Enum.TryParse(cols[5].Trim(), true, out bias))
                bias = Bias.Neutral;

            bool isHealthy = ParseBool(cols[6].Trim(), true);
            bool isStaple = ParseBool(cols[7].Trim(), false);

            string imagePath = cols[8].Trim();

            string[] tags = string.IsNullOrEmpty(cols[9]) ? new string[0] : cols[9].Trim().Split('|');

            string[] nutrientBits = cols[10].Trim().Split('|');
            bool[] nutrients = new bool[System.Enum.GetValues(typeof(Nutrient)).Length];
            for (int n = 0; n < nutrients.Length && n < nutrientBits.Length; n++)
                nutrients[n] = nutrientBits[n].Trim() == "1";

            int count = ParseInt(cols[11].Trim(), 0);

            Ingredient ing = new Ingredient
            {
                id = id,
                displayName = displayName,
                slot = slot,
                ibsSafe = ibsSafe,
                price = price,
                bias = bias,
                isHealthy = isHealthy,
                isStaple = isStaple,
                imagePath = imagePath,
                tags = tags,
                nutrients = nutrients,
                count = count
            };

            ingredients.Add(ing);
        }

        //Debug.Log($"[IngredientDatabase] Loaded {ingredients.Count} ingredients.");
        return ingredients;
    }

    private static bool ParseBool(string s, bool defaultVal)
    {
        if (string.IsNullOrEmpty(s)) return defaultVal;
        if (s.Trim().ToLower() == "true") return true;
        if (s.Trim().ToLower() == "false") return false;
        return defaultVal;
    }

    private static float ParseFloat(string s, float defaultVal)
    {
        float v;
        if (float.TryParse(s, out v)) return v;
        return defaultVal;
    }

    private static int ParseInt(string s, int defaultVal)
    {
        int v;
        if (int.TryParse(s, out v)) return v;
        return defaultVal;
    }
}
