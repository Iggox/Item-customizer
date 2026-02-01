using System;
using UnityEngine;

public static class JsonHelper
{
    //Esta clase nos ayuda a transformar listas o arrays a JSON ya que JsonUtility no tiene soporte para ellas
    //En pocas palabras ayuda a crear un "padre" que envuelve todos los datos del tipo T que le pasemos (wrapper)
    //La programación genérica ayuda a que se use con cualquier tipo de lista T que queramos
    //Si tenemos una lista, la pasamos a array para guardarla, y para leerla la transformamos de array a list
    public static T[] FromJson<T>(string json)
    {
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
        return wrapper.Items;
    }

    public static string ToJson<T>(T[] array)
    {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return JsonUtility.ToJson(wrapper);
    }

    public static string ToJson<T>(T[] array, bool prettyPrint)
    {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return JsonUtility.ToJson(wrapper, prettyPrint);
    } 

    [Serializable]
    private class Wrapper<T>
    {
        public T[] Items;
    }
}
