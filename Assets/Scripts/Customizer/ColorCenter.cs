using System.Collections.Generic;
using System.Drawing;
using System.IO;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Color = UnityEngine.Color;

public class ColorCenter : MonoBehaviour
{
    private List<GameObject> buttons = new List<GameObject>();

    public Slider sliderR;
    public Slider sliderG;
    public Slider sliderB;

    static public List<GameObject> partes = new List<GameObject>();
    public GameObject cafetera;

    public static GameObject panelModif;
    public GameObject panelParts;
    public static GameObject buttonCliked;

    private GameObject buttonOpenPanel;
    private GameObject buttonClosePanel;
    public Color quicksave;

    private void Start()
    {
        panelModif = GameObject.Find("ColorMod");

        for (int i = 0; i < panelParts.transform.childCount; i++) //childCount devuelve la cantidad de hijos que tiene
        {
            GameObject button = panelParts.transform.GetChild(i).gameObject; //getChild devuelve un index que ayuda a acceder al hijo. easy bucle for acá
            buttons.Add(button);
        }

        for (int i = 0; i < cafetera.transform.childCount; i++)
        {
            GameObject parte = cafetera.transform.GetChild(i).gameObject;
            partes.Add(parte);
        }

        //hago que coincidan las partes con los botones mediante el index de las listas
        for (int i = 0; i < buttons.Count; i++)
        {
            GameObject parteSelec = partes[i].gameObject;
            buttons[i].gameObject.GetComponent<Button>().onClick.AddListener(delegate { panelColorModif(parteSelec, sliderR, sliderG, sliderB); });
        }

        panelModif.SetActive(false);

        resetColors();

        ColorStorage.ColorStorageList.Add(ColorStorage.colorFrontPart);
        ColorStorage.ColorStorageList.Add(ColorStorage.colorMiddlePart);
        ColorStorage.ColorStorageList.Add(ColorStorage.colorBackPart);
    }
    private void Update()
    {
        if (panelModif.activeSelf)
        {
            if (buttonCliked == buttonOpenPanel)
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    if (buttonCliked == buttons[i])
                    {
                        GameObject parteSelec = partes[i].gameObject;
                        onEdit(parteSelec.gameObject, sliderR, sliderG, sliderB);
                    }
                }
            } 
            else if (buttonCliked != buttonOpenPanel)
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    if (buttonOpenPanel == buttons[i])
                    {
                        GameObject parteSelec = partes[i].gameObject;
                        onEdit(parteSelec.gameObject, sliderR, sliderG, sliderB);
                    }
                }
            }
        }
    }



    public void panelColorModif(GameObject parte, Slider slider1, Slider slider2, Slider slider3) {
        buttonCliked = EventSystem.current.currentSelectedGameObject; //el gameobject clickado
        if (!panelModif.activeSelf)
        {
            panelModif.SetActive(true);
            buttonOpenPanel = buttonCliked; //da el nombre del boton clickado (en este caso)
            buttonCliked.GetComponent<Outline>().enabled = true; //contorno para saber que está activo
            quicksave = parte.GetComponent<Renderer>().material.color; //establece el color al previo antes de cerrar la ventana. esto hace que funcione
            slider1.value = quicksave.r;
            slider2.value = quicksave.g;
            slider3.value = quicksave.b;
            onEdit(parte, slider1, slider2, slider3);

        }
        else if (panelModif.activeSelf)
        {
            buttonClosePanel = buttonCliked;
            
            if (buttonClosePanel == buttonOpenPanel) //Si el nombre del botón que abrió el panel es igual a el nombre del que lo cierra, se cierra
            {
                panelModif.SetActive(false);
                buttonCliked.GetComponent<Outline>().enabled = false;
            }
        }
    }
    public void onEdit(GameObject editObject, Slider slider1, Slider slider2, Slider slider3)
    {
        editObject.GetComponent<Renderer>().material.color = new Color(slider1.value, slider2.value, slider3.value); //se establece fácil _Color
        quicksave = editObject.GetComponent<Renderer>().material.color; //guarda el color para usarlo de nuevo después
    }

    public void resetColors()
    {
        if (panelModif.activeSelf)
        {
            panelModif.SetActive(false);
            buttonCliked.GetComponent<Outline>().enabled = false;
        }

        foreach (GameObject parte in partes)
        {
            parte.GetComponent<Renderer>().material.color = new Color(1, 1, 1);
        }
    }
}

