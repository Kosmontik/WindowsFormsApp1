using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using WindowsFormsApp1.models;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        //private MySqlConnection connection;
        //private MySqlDataAdapter mySqlDataAdapter;
        //private DataTable dataTable;
        public readonly string _conn;
        private DataTable _dataTable;

        public Form1()
        {
            InitializeComponent();
        }



        private async void Form1_LoadAsync(object sender, EventArgs e)
        {
            string sql1 = "SELECT * FROM sakila.customer";
            List<Customer> list1 = new List<Customer>();
            try
            {
                using (MySqlConnection connectoin = new MySqlConnection("server=localhost;user=root;database=sakila;password=12345"))
                {
                    connectoin.Open();
                    MySqlCommand cmd = new MySqlCommand(sql1, connectoin);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(reader.GetName(0) + "\t" + reader.GetName(1) + "\t" + reader.GetName(2));
                            //var i = reader.GetInt32(0);
                            //string str = reader.GetString(1);
                            //var datetime = reader.GetDateTime(2);
                            list1.Add(
                               new Customer(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetInt32(5), reader.GetInt32(6), reader.GetDateTime(7),reader.GetDateTime(8))
                            );
                            

                        }
                    }
                    reader.Close();
                    dataGridView1.DataSource = list1;
                }
               
            }
            catch (MySqlException ex){
            }
            catch (Exception ex) {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            finally
            {

            }
            
        }

        
    }
}
