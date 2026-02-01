using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class StorageMethods
{
    public static string GetPath(string pathFile)
    {
        return Application.persistentDataPath + "/" + pathFile;  //devuelve la ruta del archivo
    }
    public static void WriteFile(string pathFile, string content)
    {
        FileStream fileStream = new FileStream(pathFile, FileMode.Create); //crea o sobreescribe el pathFile si ya existe 

        using (StreamWriter writer = new StreamWriter(fileStream)) //escribir contenido
        {
            writer.WriteLine(content);
        }
    }
    public static void SaveToJSON<T>(List<T> toSave, string pathFile)
    {
        string content = JsonHelper.ToJson<T>(toSave.ToArray()); //toarray ya que el parametro del tojson generico lo pide
        WriteFile(GetPath(pathFile), content);
    }


    public static string readFile(string pathFile)
    {
        if (File.Exists(pathFile))
        {
            using (StreamReader sr = new StreamReader(pathFile))
            {
                string content = sr.ReadToEnd();
                return content;
            }
        }
        return "";
    }

    public static List<T> readListFromJSON<T>(string pathFile) //devuelve una lista de T, de algo genérico
    {
        string content = readFile(GetPath(pathFile));

        if (string.IsNullOrEmpty(content) || content == "{}")
        { //por si da error o algo
            return new List<T>();
        }

        List<T> result = JsonHelper.FromJson<T>(content).ToList(); //ya que el helper se maneja con arrays y queremos una lista, la parseamos
        return result;
    }
}
