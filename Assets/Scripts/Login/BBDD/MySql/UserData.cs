using System;
using UnityEngine;

public class UserData
{
    public string UserName;
    public string Password;

    public UserData(string username)
    {
        this.UserName = username;
    }

    public UserData(string username, string password)
    {
        this.UserName = username;
        this.Password = password;
    }
    public void mostrarDatos()
    {
        Debug.Log(UserName);
        Debug.Log(Password);
    }

}
