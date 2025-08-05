using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class DataVisualization : MonoBehaviour
{
    public GameObject barPrefab;
    public string dataFilePath = "C:/Users/RT-fMRI/Documents/Y-Maze/Y-Maze/YMaze_SourceCode/YMaze/Assets/Scripts/test.txt";

    void Start()
    {
        List<float> data = new List<float>();

        StreamReader reader = new StreamReader(dataFilePath);
        while (!reader.EndOfStream)
        {
            float value;
            if (float.TryParse(reader.ReadLine(), out value))
            {
                data.Add(value);
            }
        }
        reader.Close();

        float x = 0f;
        foreach (float value in data)
        {
            GameObject bar = Instantiate(barPrefab);
            bar.transform.position = new Vector3(x, 0f, 0f);
            bar.transform.localScale = new Vector3(1f, value, 1f);
            x += 1f;
        }
    }
}