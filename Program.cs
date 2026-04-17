using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
class program
{
    static void Main()
    {
        string connstr = "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=studentDB; Integrated Security=True";
        using (SqlConnection conn = new SqlConnection(connstr))
        {
            conn.Open();

            //get student by id
            SqlCommand getById = new SqlCommand("GetStudentById", conn);
            getById.CommandType = CommandType.StoredProcedure;
            getById.Parameters.AddWithValue("@Id", 3);
            getById.ExecuteNonQuery();

            //insert
            SqlCommand insert = new SqlCommand("InsertStudnet", conn);
            insert.CommandType = CommandType.StoredProcedure;
            insert.Parameters.AddWithValue("@FName", "anna");
            insert.Parameters.AddWithValue("@LName", "Kutti");
            insert.Parameters.AddWithValue("@Age", 24);
            insert.ExecuteNonQuery();

            //read all
            SqlCommand read = new SqlCommand("ReadAll", conn);
            read.CommandType = CommandType.StoredProcedure;
            SqlDataReader reader = read.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"{reader["Id"]} - Name:{reader["FName"]} {reader["LName"]} - Age:{reader["Age"]}");
            }
            reader.Close();

            //update
            SqlCommand update = new SqlCommand("UpdateStudnet", conn);
            update.CommandType = CommandType.StoredProcedure;
            update.Parameters.AddWithValue("@Id", 1);
            update.Parameters.AddWithValue("@FName", "F Updated");
            update.Parameters.AddWithValue("@LName", "L Updated");
            update.Parameters.AddWithValue("@Age", 33);
            update.ExecuteNonQuery();


            //delete
            SqlCommand delete = new SqlCommand("DeleteStudent", conn);
            delete.CommandType = CommandType.StoredProcedure;
            delete.Parameters.AddWithValue("@Id", 1);
            delete.ExecuteNonQuery();

            Console.WriteLine("Done");
        }
    }
}