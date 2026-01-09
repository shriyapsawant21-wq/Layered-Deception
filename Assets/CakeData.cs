using UnityEngine;

[CreateAssetMenu(fileName = "CakeData", menuName = "Cake/Cake Data")]
public class CakeData : ScriptableObject
{
    public string cakeName;
    public string flavor;
    public string cakeType;
    public string icing;
    public string filling;
    public Material cakeMaterial;
    public bool hasParasite;

}