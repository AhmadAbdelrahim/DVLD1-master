using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD11_DataAccessLayer
{
    public class clsApplicationTypeDA
    {
        public static bool GetApplicationTypeInfoByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref float ApplicationTypeFees)
        {
            SqlConnection Connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"Select * from ApplicationTypes where ApplicationTypeID = @ApplicationTypeID;";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            bool IsFound = false;
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    ApplicationTypeTitle = (string)Reader["ApplicationTypeTitle"];
                    ApplicationTypeFees = Convert.ToSingle(Reader["ApplicationTypeFees"]);
                }
                else
                {
                    IsFound = false;
                }
                
                Reader.Close();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int AddNewApplicationType(string ApplicationTypeTitle, float ApplicationTypeFees)
        {
            SqlConnection Connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"Insert into ApplicationTypes (ApplicationTypeTitle,ApplicationTypeFees)
                            Values (@ApplicationTypeTitle,@ApplicationTypeFees);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            Command.Parameters.AddWithValue("@ApplicationTypeFees", ApplicationTypeFees);

            int ApplicationTypeID = -1;
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    ApplicationTypeID = insertedID;
                }

            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                Connection.Close();
            }

            return ApplicationTypeID;
        }
      
        public static bool UpdateApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, float ApplicationTypeFees)
        {
            SqlConnection Connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"Update ApplicationTypes Set 
                            ApplicationTypeTitle = @ApplicationTypeTitle,
                            ApplicationTypeFees = @ApplicationTypeFees
                            where ApplicationTypeID = @ApplicationTypeID";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            Command.Parameters.AddWithValue("@ApplicationTypeFees", ApplicationTypeFees);


            int RowAffected = 0;
            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
            }
            catch 
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowAffected > 0;
        }

        public static DataTable GetAllApplicationTypes()
        {
            SqlConnection Connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"Select * FROM ApplicationTypes";

            SqlCommand Command = new SqlCommand(query, Connection);

            DataTable dT = new DataTable();
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dT.Load(Reader);
                }
            }
            catch(Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return dT;
        }
    }
}