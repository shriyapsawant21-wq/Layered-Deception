using UnityEngine;
using TMPro;

public class PaperDisplay : MonoBehaviour
{
    public TextMeshProUGUI paperText;

    public void SetPaper(CakeData data)
    {
        paperText.text =
            $"Cake Name: {data.cakeName}\n" +
            $"Flavor: {data.flavor}\n" +
            $"Cake Type: {data.cakeType}\n" +
            $"Icing: {data.icing}\n" +
            $"Filling: {data.filling}";
    }
}
