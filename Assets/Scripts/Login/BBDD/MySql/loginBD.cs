using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static swapScene;


public class loginBD : MonoBehaviour
{
    string connStr;
    MySqlConnection conn;

    public TMP_InputField usuario;
    public TMP_InputField contraseña;
    public TMP_Text respuesta;

    public static UserData actualUser;
    void Start()
    {
        connStr = "server=localhost;user=root;database=itemcustomizerdb;port=3306;password=";
        conn = new MySqlConnection(connStr);
        usuario.text = "";
        contraseña.text = "";
        respuesta.text = "";

    }

    public void Registrarse()
    {
        try
        {
            conn.Open();

            string sql = "SELECT * FROM `usuarios` WHERE `username` LIKE '" + usuario.text + "'";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataReader resultado = cmd.ExecuteReader();
            while (resultado.Read())
            {
                actualUser = new UserData(resultado["username"].ToString());
            }

            if (resultado.HasRows)
            {
                respuesta.text = "Error. El usuario ya existe.";
                usuario.text = "";
                contraseña.text = "";
                conn.Close();
                resultado.Close();
            }
            else
            {
                resultado.Close();

                MySqlCommand cmdRegister = new MySqlCommand();
                cmdRegister.Connection = conn;
                if (!string.IsNullOrEmpty(usuario.text) && !string.IsNullOrEmpty(contraseña.text))
                {
                    cmdRegister.CommandText = "INSERT INTO `usuarios` (`username`,`password`) VALUES (@valor1,@valor2) ";
                    cmdRegister.Parameters.AddWithValue("@valor1", usuario.text);
                    cmdRegister.Parameters.AddWithValue("@valor2", contraseña.text);

                    cmdRegister.ExecuteNonQuery();
                    usuario.text = "";
                    contraseña.text = "";
                    respuesta.text = "Registro realizado con éxito.";
                }
                else
                {
                    respuesta.text = "Los campos no pueden estar en blanco.";
                }
                conn.Close();
            }
        }
        catch (Exception ex)
        {
            Debug.Log(ex.ToString());
        }
        conn.Close();
    }

    public void IniciarSesion()
    {
        try
        {
            conn.Open();
            string sql = "SELECT * FROM `usuarios` WHERE `username` LIKE '" + usuario.text + "' AND `password` LIKE '" + contraseña.text + "'";
            MySqlCommand cmdLogin = new MySqlCommand(sql, conn);
            MySqlDataReader resultado = cmdLogin.ExecuteReader();
            while (resultado.Read())
            {
                actualUser = new UserData(resultado["username"].ToString(), resultado["password"].ToString());
            }
            
            if (resultado.HasRows)
            {
                respuesta.text = "Inicio de sesión correcto.";
                changeScene("mainScene");
                actualUser.mostrarDatos();
            }
            else
            {
                respuesta.text = "Error al iniciar sesión \n Usuario o contraseña incorrectos";
                usuario.text = "";
                contraseña.text = "";

            }

        }
        catch (Exception ex)
        {
            Debug.Log(ex.ToString());
        }
        conn.Close();

    }


}
