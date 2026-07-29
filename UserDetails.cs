using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    public class UserDetails
    {
        public int userId ;

        public string  userName ;

        public string userEmail ;

        public string userPassword;

        public string userType ;

        public bool userSatus ;

        public string userNumbers ;

        public UserDetails( string userEmail, string userPassword)
        {
            string query = "SELECT * FROM [User] WHERE Email = '" + userEmail + "' AND Password = '" + userPassword + "'";

            // Call the method to get the data
            DataTable table = Database.GetData(query);

            if (table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    this.userId = Convert.ToInt32(row["UserID"]);
                    this.userName = row["Name"].ToString();
                    this.userEmail = row["Email"].ToString();
                     this.userPassword = row["Password"].ToString();
                     this.userType = row["UserType"].ToString();
                    this.userSatus = Convert.ToBoolean(row["Status"]);
                     this.userNumbers = row["Numbers"].ToString();

                  
                }

               
            }
            else
            {
                MessageBox.Show("❌ No matching user found.");
            }

        }



    }
}
