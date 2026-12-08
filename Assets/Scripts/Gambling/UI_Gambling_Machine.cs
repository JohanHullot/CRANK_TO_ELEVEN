using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UI_Gambling_Machine : MonoBehaviour
{
    public RawImage spin1;
    public RawImage spin3;
    public RawImage spin2;

    const string texture_path = "Assets/Texture/GamblingMachine/";
    string[] gambling_values = {"7", "6", "67", "Fuck_hand", "Star", "Moon", "FA", "CHO", "AI", "0"};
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


    
    public IEnumerator SetAnimationRoll(List<string> out_values)
    {
        float timed = 0;
        float add_to_time = Time.deltaTime;
        while (timed < 1)
        {
            spin1.texture = gambling_textures[gambling_values[Random.Range(0, gambling_values.Length)]];
            spin2.texture = gambling_textures[gambling_values[Random.Range(0, gambling_values.Length)]];
            spin3.texture = gambling_textures[gambling_values[Random.Range(0, gambling_values.Length)]];
            if (timed > 0.2)
                add_to_time = 0.2f;
            yield return new WaitForSeconds(timed);
            timed += add_to_time;
            //print(timed);
        }

        spin1.texture = gambling_textures[out_values[0]];
        spin2.texture = gambling_textures[out_values[1]];
        spin3.texture = gambling_textures[out_values[2]];
    }
}
