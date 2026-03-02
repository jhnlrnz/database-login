using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp16
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //get user and pass from txtbox, remove extra spaces
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            //check if user or pass is  empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please Enter a Username or Password.");
                return; //stop the login process/program
            }
            // call db connection string
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); //open database connection
                //sql query to count matching user and pass
                string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";

                //create mysql command

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                
                //add parameters to prevent sql injection

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //execute query and get results

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {
                    //if 1 record found, login successful
                    MessageBox.Show("LogIn Successfully");
                    //open dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    //no match found
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex) 
            {
                //show error mess if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally { db.Close(); } // close database connection
        }
    }
}
