using UnityEngine;
using TMPro;

public class ObjectiveEntryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI objectiveText;

    public void Setup(ObjectiveRuntime obj)
    {
        string colorHex = obj.IsCompleted ? "#00FF00" : "#FFFFFF"; // Hijau jika selesai, putih jika belum
        string checkMark = obj.IsCompleted ? "<b>[✓]</b> " : "<b>[ ]</b> ";

        objectiveText.text = $"<color={colorHex}>{checkMark}{obj.template.description} ({obj.currentAmount}/{obj.template.requiredAmount})</color>";

        // Coret text jika sudah selesai
        if (obj.IsCompleted) 
        {
            objectiveText.fontStyle = FontStyles.Strikethrough; 
        }
        else
        {
            objectiveText.fontStyle = FontStyles.Normal;
        }

    }
}
