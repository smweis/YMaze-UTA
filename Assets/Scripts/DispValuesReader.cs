using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Example : MonoBehaviour
{
    public string pathToTextFile = "C:/Users/RT-fMRI/Desktop/YMaze_SourceCode/YMaze/DispValues_4141_00.tsv";

    private List<float> floatValues = new List<float>();

    private void Start()
    {
        // Open the text file
        StreamReader reader = new StreamReader(pathToTextFile);

        // Read the lines and parse the float values
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            string[] values = line.Split('\n');
            foreach (string value in values)
            {
                float floatValue;
                if (float.TryParse(value, out floatValue))
                {
                    floatValues.Add(floatValue);
                }
                else
                {
                    Debug.LogWarning("Failed to parse float value: " + value);
                }
            }
        }

        // Close the reader
        reader.Close();

        // Print the float values to the console
        foreach (float floatValue in floatValues)
        {
            Debug.Log(floatValue);
        }
    }
}