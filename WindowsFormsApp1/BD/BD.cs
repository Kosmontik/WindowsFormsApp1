using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using System.Collections.Specialized;

namespace WindowsFormsApp1.BD
{
    internal class BD
    {
        private readonly string _conn;
       // private MySqlConnection _connection;
        public BD(string conn)
        {
            // _conn = conn;
            conn = _conn;
        }
        public void ViewFullBd()
        {
            string sql = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;


        }
        //public void ViewFullBd()
        //{
        //    _connection = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        //    //string sql = "SELECT * FROM sakila.actor;";
        //    try
        //    {
        //        await connection.OpenAsync();
        //        dataTable = new DataTable();

        //    }
        //    catch (MySqlException ex)
        //    {

        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //}
    }
}
