using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CyberSecurityBotPart2
{
    public class DatabaseHelper
    {
        private string connectionString =
            "server=localhost;database=CyberSecurityBotDB;uid=root;pwd=Root@123;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public void AddTask(TaskItem task)
        {

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO Tasks (Title, Description, ReminderDate, Completed) VALUES (@title, @description, @reminder, @completed)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@description", task.Description);
                cmd.Parameters.AddWithValue("@reminder", task.ReminderDate);
                cmd.Parameters.AddWithValue("@completed", task.Completed);

                cmd.ExecuteNonQuery();
            }
        }
        public List<TaskItem> GetTasks()
        {
            List<TaskItem> taskList = new List<TaskItem>();

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM Tasks";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TaskItem task = new TaskItem();

                    task.Title = reader["Title"].ToString();
                    task.Description = reader["Description"].ToString();
                    task.ReminderDate = Convert.ToDateTime(reader["ReminderDate"]);
                    task.Completed = Convert.ToBoolean(reader["Completed"]);

                    taskList.Add(task);
                }

                reader.Close();
            }

            return taskList;
        }
    }
}