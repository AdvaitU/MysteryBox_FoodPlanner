/* GAME MANAGER SCRIPT
 * 
 * 
 * 
 * 
 * 
 */

using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    // References to UI Canvas Elements
    public Toggle ibsToggle;
    public Toggle sevenToggle;
    public Button generateButton;
    public TMPro.TextMeshProUGUI outputText; 

    // List of Ingredients
    private List<Ingredient> ingredients;

    void Start()
    {
        // Load ingredients from CSV
        ingredients = IngredientDatabase.LoadIngredients();

        if (generateButton != null)
            generateButton.onClick.AddListener(OnGenerate);


        // OnGenerate();  // Generate a sample on start
    }

    // Function called when Generate button is clicked
    public void OnGenerate()
    {
        bool ibsOn = ibsToggle != null && ibsToggle.isOn;
        IngredientGenerator gen = new IngredientGenerator(ingredients, ibsOn);

        StringBuilder sb = new StringBuilder();

        // One Mystery Box for All 7 Days
        if (sevenToggle != null && sevenToggle.isOn)
        {
            var week = gen.GenerateWeek();
            for (int i = 0; i < week.Count; i++)
            {
                sb.AppendLine($"Meal {i + 1}:");
                foreach (var ing in week[i])
                    sb.AppendLine("  • " + ing.displayName);
                sb.AppendLine();
            }
        }
        // Single Mystery Box
        else
        {
            var box = gen.GenerateBox();
            sb.AppendLine("Mystery Box:");
            foreach (var ing in box)
                sb.AppendLine("  • " + ing.displayName);
            sb.AppendLine();
        }

        if (outputText != null)
            outputText.text = sb.ToString();
        else
            Debug.Log(sb.ToString());
    }
}
