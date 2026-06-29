🛡️ CyberSecurity Awareness Bot 
📌 Overview

The CyberSecurity Awareness Bot is a Windows Forms application built in C# that helps users learn about basic cybersecurity concepts through a chatbot, quiz system, and task manager. The application also stores and retrieves tasks using a MySQL database.

🚀 Features
💬 Chatbot Assistant
Responds to cybersecurity questions (passwords, phishing, scams, VPN, malware, 2FA)
Detects keywords and gives relevant advice
Remembers user’s favorite topic
Responds to emotional keywords (stress, happiness, etc.)
Includes predefined cybersecurity tips
📋 Task Manager
Add tasks with title, description, and reminder date
Delete tasks
Mark tasks as completed
Stores tasks in a MySQL database
Displays tasks in a list
🧠 Cybersecurity Quiz
11-question multiple-choice quiz
Real-time scoring system
Displays explanations after each answer
Final score summary at the end
📊 Activity Log
Tracks user actions such as:
Task creation
Task deletion
Quiz progress
Displays history of interactions
🔊 Audio Feature
Plays a welcome greeting sound when the application starts
🛠️ Technologies Used
C# (.NET Windows Forms)
MySQL Database
ADO.NET (Database connection)
System.Media (Audio playback)
Object-Oriented Programming (OOP)
🗄️ Database

The application uses a MySQL database to store tasks.

Example Table Structure:
Task ID
Title
Description
Reminder Date
Completed Status
📂 Project Structure
MainForm.cs → Main application logic (chatbot, quiz, tasks)
TaskItem.cs → Task model class
DatabaseHelper.cs → Handles MySQL database operations
MainForm.Designer.cs → UI layout
▶️ How to Run the Project
Open the solution in Visual Studio
Restore NuGet packages (MySQL connector if needed)
Ensure MySQL server is running
Update database connection string in DatabaseHelper.cs
Build and run the project
🎯 Learning Outcomes

This project demonstrates:

Event-driven programming in C#
Basic AI chatbot logic using keyword matching
Database integration with MySQL
GUI design using Windows Forms
Object-oriented programming principles
📌 Future Improvements
Add natural language processing (AI improvements)
Improve chatbot intelligence using ML or APIs
Add user login system
Improve UI design with modern styling
👨‍💻 Author:LEBEPE SELAELO

CyberSecurity Awareness Bot Project
Built using C# Windows Forms