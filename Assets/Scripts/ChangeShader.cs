using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

// public class ChangeShader : MonoBehaviour{
//     public Renderer TheRenderer;
//     Material _defaultMat;
 
//     void Start() {
//         _defaultMat = TheRenderer.material;
//     }
 
//     private void SetShaderValue() {
//         _defaultMat.SetFloat("_SomeFloatParam ", 1.23f);
//         _defaultMat.SetColor("_SomeColorParam ", Color.green);
// }
// }

public class ChangeShader : MonoBehaviour
{
    
   private YMaze_transition file1;
   private float myFloat = 0f;

   public void File2(YMaze_transition file1)
   {
      this.file1 = file1;
   }

   public void UseFloatValue()
   {
      myFloat = file1.DispValue;
   }

   Material[] myMaterials;
   Renderer rend;

   //public string filePath; // File path to the input file
   //public List<float> floatList; // List to store the read float values

   void Start()
   {
      //YMaze_transition file1 = new YMaze_transition();
      //ChangeShader file2 = new ChangeShader(file1);

      rend = GetComponent<Renderer>();
      myMaterials = rend.materials;
      rend.material.SetColor("_TintColor", Color.HSVToRGB(0.33f,0.0f,1));

      
        
/*       fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
      reader = new StreamReader(fileStream);

      // Call ReadFloatValuesFromFile() initially to read any existing data in the file
      ReadFloatValuesFromFile();

      // Start a coroutine to continuously read the file for updates
      StartCoroutine(ReadFileCoroutine()); */
   }

   /*void ReadFloatValuesFromFile()
   {
      // Clear the previous float values
      floatList.Clear();

      // Read the file line by line
      while (!reader.EndOfStream)
      {
         string line = reader.ReadLine();
         if (!string.IsNullOrWhiteSpace(line))
         {
            if (float.TryParse(line, out float floatValue))
            {
               floatList.Add(floatValue);
            }
            else
            {
               Debug.LogWarning($"Failed to parse float value from line: {line}");
            }
         }
      }
   }

   IEnumerator ReadFileCoroutine()
   {
      // Continuously read the file for updates
      while (true)
      {
         // Call ReadFloatValuesFromFile() to update the float values
         ReadFloatValuesFromFile();

         // Wait for a short period of time before reading again
         yield return new WaitForSeconds(1.0f); // You can adjust the interval as needed
      }
   }*/

}