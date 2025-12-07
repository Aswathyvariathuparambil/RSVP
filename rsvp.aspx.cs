using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RSVP
{
    public partial class rsvp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [WebMethod]
        public static int Save(string name, string mob, string email, string gender,string)
        {
            {
                #region dbsave

                int retVal = 0;
                string connectionString = ConfigurationManager.ConnectionStrings["Name of the connection string"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Updated query to include gender
                    string ren = "INSERT INTO  (Column name, Column name, Column name, Column name) output INSERTED.Id VALUES('" + Parameter name + "', '" + Parameter name + "', '" + Parameter name + "', '" + Parameter name + "')";

                    using (SqlCommand cmd = new SqlCommand(ren, con))
                    {
                        con.Open();
                        retVal = (int)cmd.ExecuteScalar();
                        con.Close();
                    }
                }
                #endregion
                return retVal;
            }
        }




    }
}