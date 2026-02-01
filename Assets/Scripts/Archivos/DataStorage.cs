using System.IO;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using static StorageMethods;
using static ColorCenter;
using static ColorStorage;
using MySql.Data.MySqlClient;
using UnityEngine.UI;

[Serializable]
public class DataStorage : MonoBehaviour
{
    string pathFile = "colors.json";

    string connStr;
    MySqlConnection conn;

    public Button load;
    public Button loadDB;

    private void Start()
    {
        Debug.Log(Application.persistentDataPath);
        connStr = "server=localhost;user=root;database=itemcustomizerdb;port=3306;password=";
        conn = new MySqlConnection(connStr);

        load.GetComponent<Button>().onClick.AddListener(delegate { loadColors(panelModif); });
        loadDB.GetComponent<Button>().onClick.AddListener(delegate { loadColorsDB(panelModif); });
    }
    public void saveColors()
    {
        Debug.Log("Guardando datos en local.");
        for (int i = 0; i < ColorStorageList.Count; i++)
        {
            ColorStorageList[i] = partes[i].GetComponent<Renderer>().material.color;
        }

        SaveToJSON<Color>(ColorStorageList, pathFile);
    }
    public void loadColors(GameObject hidePanel)
    {
        if (hidePanel.activeSelf)
        {
            hidePanel.SetActive(false);
            buttonCliked.GetComponent<Outline>().enabled = false;
        }

        List<Color> colorsSaved = new List<Color>();
        colorsSaved = readListFromJSON<Color>(pathFile);
        for (int i = 0; i < colorsSaved.Count; i++)
        {
            partes[i].GetComponent<Renderer>().material.color = colorsSaved[i];
        }
    }

    public void saveColorsDB()
    {

        Debug.Log("Guardando datos en base de datos.");
        for (int i = 0; i < ColorStorageList.Count; i++)
        {
            ColorStorageList[i] = partes[i].GetComponent<Renderer>().material.color;
        }
        string dataRed = ColorStorageList[0].ToString();
        string dataGreen = ColorStorageList[1].ToString();
        string dataBlue = ColorStorageList[2].ToString();


        try
        {
            conn.Open();

            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "UPDATE colores SET part1 = @value1, part2 = @value2, part3 = @value3 WHERE colores.id = 1";
            cmd.Parameters.AddWithValue("@value1", dataRed);
            cmd.Parameters.AddWithValue("@value2", dataGreen);
            cmd.Parameters.AddWithValue("@value3", dataBlue);

            cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            Debug.Log(ex.ToString());
        }
        conn.Close();

    }
    public void loadColorsDB(GameObject hidePanel)
    {
        if (hidePanel.activeSelf)
        {
            hidePanel.SetActive(false);
            buttonCliked.GetComponent<Outline>().enabled = false;
        }

        List<string> colorsfromDB = new List<string>();
        List<Color> colorsfromStringDB = new List<Color>();
        try
        {
            conn.Open();
            string sql = "SELECT * FROM colores";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataReader resultado = cmd.ExecuteReader();

            while (resultado.Read())
            {
                colorsfromDB.Add(resultado["part1"].ToString());
                colorsfromDB.Add(resultado["part2"].ToString());
                colorsfromDB.Add(resultado["part3"].ToString());
            }

            foreach (string color in colorsfromDB)
            {
                string[] rgba = color.Substring(5, color.Length - 6).Split(", "); //secciona en partes el string para obtener los valores de los colores
                //lo divido entre 1000 porque daba un número entero de 4 dígitos
                Color colorDB = new Color(float.Parse(rgba[0])/1000, float.Parse(rgba[1]) / 1000, float.Parse(rgba[2]) / 1000, float.Parse(rgba[3]) / 1000);
                colorsfromStringDB.Add(colorDB);
            }

            for (int i = 0; i < colorsfromStringDB.Count; i++)
            {
                partes[i].GetComponent<Renderer>().material.color = colorsfromStringDB[i];
            }

        }
        catch (Exception ex)
        {
            Debug.Log(ex.ToString());   
        }
        conn.Close();


    }
}
