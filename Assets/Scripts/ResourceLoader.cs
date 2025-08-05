using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ResourceLoader : MonoBehaviour {
    string[] reader;

    TextWriter objused;

    public List<String> objectList = new List<String>();
    public List<String> unusedObjectList = new List<String>();

    void Start()
    {   
        // Info from the session
        GameManager info = GameObject.Find("GameManager").GetComponent<GameManager>();
        string objectListPath = Application.dataPath + Path.DirectorySeparatorChar + "ObjectLists" + Path.DirectorySeparatorChar;


        // Prepare used list to write to:
        string path = "data" + Path.DirectorySeparatorChar + "ObjectList_Used_" + info.id +".tsv";        
        if (!File.Exists(path)) { 
            objused = new StreamWriter(path, true);
            objused.WriteLine("ID" + "\t" + "Session" + "\t" + "Run" + "\t" + "Block" + "\t" + "Object" + "\t" + "Position" );
            objused.Flush();
        }
        else
        {
            objused = new StreamWriter(path, true);
        }

        // Load in participant shuffled list. 
        string objectFile = objectListPath + "ObjectList_Unused_" + info.id + ".txt";

        reader = System.IO.File.ReadAllLines(objectFile);


        int block = 1;
        int i = 1;
        int pos = 1;

        foreach(string word in reader)
        {
            if(i < 13)
            {
                if(i > 6)
                {
                    pos = 1;
                    block = 2;
                }
                objectList.Add(word);
                SaveObjectsUsed(info.id, info.session, info.run, block, word, i);
                i++;
                pos++;
            }
            else
            {
                unusedObjectList.Add(word);
                i++;
            }
        }

        // NOW WRITE OUT TWO FILES: 
        // ObjectLists_Unused_[id] which will be the remaining objects NOT used for the current run. 
        // ObjectLists_Used_[id].csv will be a data file, listing each object, its number (corresponding to its position) and the session and run.

        string[] unused = unusedObjectList.ToArray();

        //Empty the file and write the Unused objects to the same file
        using (StreamWriter sw = new StreamWriter(objectFile, false))
        {
            sw.Write(string.Empty);
        }  

        File.WriteAllLines(objectFile, unused);
        


    }

    void SaveObjectsUsed(string id, string session, string run, int block, string word, int pos)
    {
        string outResponse = id + "\t" + session + "\t" + run + "\t" + block + "\t"  + word + "\t"+ pos;
        objused.WriteLine(outResponse);
        objused.Flush();
    }
   
   public static List<T> Shuffle<T>(List<T> list)  
   {  
        int n = list.Count;  
        while (n > 0) {  
            n--;  
            int k = UnityEngine.Random.Range(n, list.Count);  
            T value = list[k];  
            list[k] = list[n];  
            list[n] = value;  
        }  
        return list;
    }
}