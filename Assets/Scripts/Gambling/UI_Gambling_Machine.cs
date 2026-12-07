using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UI_Gambling_Machine : MonoBehaviour
{
    public RawImage spin1;
    public RawImage spin3;
    public RawImage spin2;

    const string texture_path = "Assets/Texture/GamblingMachine/";
    string[] gambling_values = {"67"};//{"7", "6", "67", "Fuck_hand", "Star", "Moon", "FA", "CHO", "AI", "0"};
    [SerializeField] Dictionary<string, Texture2D> gambling_textures;
    private void Start() {
        // foreach (string key in gambling_values)
        // {
            // string file_name = texture_path + key + ".png";
            // if (File.Exists(file_name))
            // {
            //     byte[] rawData = File.ReadAllBytes(file_name);
            //     Texture2D texture = new Texture2D(50,50);
            //     texture.LoadImage(rawData);

            //     gambling_textures.Add(key, texture);
            // }
            // else
            //     print("file : " + key + " Not exist");
        // }
        var first = gambling_textures.First();
        spin1.texture = first.Value;
        spin2.texture = first.Value;
        spin3.texture = first.Value;
    }


    
    public void Rolls(List<string> out_values)
    {
        
    }
}
