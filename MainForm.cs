using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace CyberSecurityBotPart2
{
    public partial class MainForm : Form
    {
        List<TaskItem> tasks = new List<TaskItem>();
        DatabaseHelper db = new DatabaseHelper();

        Random random = new Random();
        string favoriteTopic = "";
        Dictionary<string, string[]> responses =
            new Dictionary<string, string[]>


        {
    {
        "password",
        new string[]
        {
            "Use strong passwords with symbols.",
            "Avoid using your name in passwords.",
            "Use different passwords for each account."
        }
    },

    {
        "phishing",
        new string[]
        {
            "Never click suspicious links.",
            "Check email addresses carefully.",
            "Phishing scams often create urgency."
        }
    },

    {
        "privacy",
        new string[]
        {
            "Avoid sharing personal information online.",
            "Review privacy settings regularly.",
            "Use two-factor authentication."
        }
    },

    {
        "scam",
        new string[]
        {
            "Be careful of online scams.",
            "Never send money to unknown people.",
            "Scammers often pretend to be trusted companies."
        }
    }
,

{
    "vpn",
    new string[]
    {
        "A VPN helps protect your online privacy.",
        "VPNs encrypt your internet connection.",
        "Using a VPN is safer on public Wi-Fi."
    }
},

{
    "malware",
    new string[]
    {
        "Install antivirus software to protect against malware.",
        "Avoid downloading files from unknown websites.",
        "Keep your software updated to reduce malware risks."
    }
},

{
    "2fa",
    new string[]
    {
        "Two-factor authentication improves account security.",
        "2FA adds an extra layer of protection.",
        "Enable 2FA on important accounts whenever possible."
    }
}
        };

        int quizScore = 0;
        int currentQuestion = 0;

        string[] questions =
      {
    "What is phishing?",
    "What should you do with a suspicious email?",
    "What does 2FA stand for?",
    "True or False: You should use the same password for every account.",
    "Which password is the strongest?",
    "True or False: You should click links from unknown emails.",
    "What does VPN stand for?",
    "What should you do before downloading a file from the internet?",
    "True or False: Antivirus software helps protect your computer.",
    "What should you do if someone asks for your banking PIN?",
    "Why is software updating important?"
};

        string[] correctAnswers =
        {
    "Fake attempt to steal information",
    "Delete or report it",
    "Two-Factor Authentication",
    "False",
    "P@ssw0rd#2026",
    "False",
    "Virtual Private Network",
    "Scan it first",
    "True",
    "Never share it",
    "It fixes security vulnerabilities"
};
        string[] explanations =
        {
    "Phishing is a fake attempt to steal personal information such as passwords or banking details.",
    "Suspicious emails should be deleted or reported to avoid scams.",
    "2FA stands for Two-Factor Authentication, which adds an extra layer of security.",
    "Using the same password for every account is unsafe because one breach can expose all your accounts.",
    "Strong passwords contain a mix of uppercase, lowercase, numbers, and symbols.",
    "You should never click links from unknown emails because they may contain malware or phishing websites.",
    "A VPN (Virtual Private Network) encrypts your internet connection to improve privacy.",
    "Always scan downloaded files with antivirus software before opening them.",
    "Antivirus software helps detect and remove malicious software.",
    "Never share your banking PIN or passwords with anyone.",
    "Software updates fix security vulnerabilities and protect your computer from new threats."
};
        private void PlayGreeting()
        {
            try
            {
                string path =
                    Path.Combine(Application.StartupPath, "greeting.wav");

                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Audio error: " + ex.Message);
            }
        }
        public MainForm()
        {
            InitializeComponent();
            rtbChat.AppendText(
    "Bot: Welcome to the Cybersecurity Awareness Bot!"
    + Environment.NewLine);

            rtbChat.AppendText(
                "Bot: Ask me about passwords, phishing, scams, or privacy."
                + Environment.NewLine + Environment.NewLine);
            PlayGreeting();
        }
        private void LoadQuestion()
        {
            cmbAnswer.Items.Clear();

            lblQuizQuestion.Text = questions[currentQuestion];

            switch (currentQuestion)
            {
                case 0:
                    cmbAnswer.Items.Add("Fake attempt to steal information");
                    cmbAnswer.Items.Add("A firewall");
                    cmbAnswer.Items.Add("Antivirus software");
                    break;

                case 1:
                    cmbAnswer.Items.Add("Delete or report it");
                    cmbAnswer.Items.Add("Click every link");
                    cmbAnswer.Items.Add("Reply with your password");
                    break;

                case 2:
                    cmbAnswer.Items.Add("Two-Factor Authentication");
                    cmbAnswer.Items.Add("Two Fast Accounts");
                    cmbAnswer.Items.Add("Triple Firewall Access");
                    break;

                case 3:
                    cmbAnswer.Items.Add("True");
                    cmbAnswer.Items.Add("False");
                    break;

                case 4:
                    cmbAnswer.Items.Add("123456");
                    cmbAnswer.Items.Add("password");
                    cmbAnswer.Items.Add("P@ssw0rd#2026");
                    break;

                case 5:
                    cmbAnswer.Items.Add("True");
                    cmbAnswer.Items.Add("False");
                    break;

                case 6:
                    cmbAnswer.Items.Add("Virtual Private Network");
                    cmbAnswer.Items.Add("Very Personal Network");
                    cmbAnswer.Items.Add("Verified Protection Network");
                    break;

                case 7:
                    cmbAnswer.Items.Add("Open it immediately");
                    cmbAnswer.Items.Add("Scan it first");
                    cmbAnswer.Items.Add("Share it with friends");
                    break;

                case 8:
                    cmbAnswer.Items.Add("True");
                    cmbAnswer.Items.Add("False");
                    break;

                case 9:
                    cmbAnswer.Items.Add("Never share it");
                    cmbAnswer.Items.Add("Share it with trusted friends");
                    cmbAnswer.Items.Add("Email it");
                    break;

                case 10:
                    cmbAnswer.Items.Add("It fixes security vulnerabilities");
                    cmbAnswer.Items.Add("It slows the computer");
                    cmbAnswer.Items.Add("It deletes files");
                    break;
            }

            cmbAnswer.SelectedIndex = -1;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtbChat_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {

            string userInput = txtUserInput.Text.ToLower();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            rtbChat.AppendText(
    "[" + DateTime.Now.ToShortTimeString() + "] You: "
    + userInput
    + Environment.NewLine);
            if (userInput.Contains("my favorite topic is"))
            {
                favoriteTopic = userInput.Replace("my favorite topic is", "").Trim();

                rtbChat.AppendText(
                    "Bot: I will remember that your favorite topic is "
                    + favoriteTopic +
                    Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }

            if (userInput.Contains("favorite topic"))
            {
                if (favoriteTopic != "")
                {
                    rtbChat.AppendText(
                        "Bot: Earlier you mentioned that your favorite topic is "
                        + favoriteTopic +
                        Environment.NewLine + Environment.NewLine);
                }
                else
                {
                    rtbChat.AppendText(
                        "Bot: You have not told me your favorite topic yet."
                        + Environment.NewLine + Environment.NewLine);
                }

                txtUserInput.Clear();
                return;
            }
            if (userInput.Contains("stressed") ||
    userInput.Contains("sad") ||
    userInput.Contains("worried"))
            {
                rtbChat.AppendText(
                    "Bot: I'm sorry you're feeling that way. Remember to stay safe online and take breaks."
                    + Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }

            if (userInput.Contains("happy") ||
                userInput.Contains("excited"))
            {
                rtbChat.AppendText(
                    "Bot: That's great to hear! Keep staying positive and cyber safe."
                    + Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }
            if (userInput.Contains("what is phishing"))
            {
                rtbChat.AppendText(
                    "Bot: Phishing is a scam used to trick people into revealing personal information."
                    + Environment.NewLine + Environment.NewLine);

                return;
            }

            if (userInput.Contains("how can i stay safe online"))
            {
                rtbChat.AppendText(
                    "Bot: Use strong passwords, enable 2FA, and avoid suspicious links."
                    + Environment.NewLine + Environment.NewLine);

                return;
            }

            if (userInput.Contains("how do i create a strong password"))
            {
                rtbChat.AppendText(
                    "Bot: Use a long password with letters, numbers, and symbols."
                    + Environment.NewLine + Environment.NewLine);

                return;
            }
            if (userInput.Contains("show activity log") ||
    userInput.Contains("what have you done for me"))
            {
                rtbChat.AppendText("Bot: Here is your recent activity:" +
                                   Environment.NewLine);

                if (lstActivityLog.Items.Count == 0)
                {
                    rtbChat.AppendText("No activity has been recorded yet."
                                       + Environment.NewLine + Environment.NewLine);
                }
                else
                {
                    foreach (var item in lstActivityLog.Items)
                    {
                        rtbChat.AppendText(item.ToString() +
                                           Environment.NewLine);
                    }

                    rtbChat.AppendText(Environment.NewLine);
                }

                txtUserInput.Clear();
                return;
            }
            if (userInput.StartsWith("add a task to "))
            {
                string taskTitle = userInput.Replace("add a task to ", "").Trim();

                TaskItem task = new TaskItem();

                task.Title = taskTitle;
                task.Description = "Task created using chatbot";
                task.ReminderDate = DateTime.Now.AddDays(1);
                task.Completed = false;

                tasks.Add(task);
                lstTasks.Items.Add(task);

                lstActivityLog.Items.Add(
                    DateTime.Now.ToString("HH:mm") +
                    " - Task Added (Chatbot): " +
                    task.Title);

                rtbChat.AppendText(
                    "Bot: I've added the task '" +
                    task.Title +
                    "' to your task list." +
                    Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }
            if (userInput.StartsWith("remind me to "))
            {
                string taskTitle = userInput.Replace("remind me to ", "").Trim();

                TaskItem task = new TaskItem();

                task.Title = taskTitle;
                task.Description = "Reminder created using chatbot";
                task.ReminderDate = DateTime.Now.AddDays(1);
                task.Completed = false;

                tasks.Add(task);
                lstTasks.Items.Add(task);

                lstActivityLog.Items.Add(
                    DateTime.Now.ToString("HH:mm") +
                    " - Reminder Added (Chatbot): " +
                    task.Title);

                rtbChat.AppendText(
                    "Bot: Reminder created for '" +
                    task.Title +
                    "' (scheduled for tomorrow)." +
                    Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }
            bool found = false;

            foreach (var keyword in responses.Keys)
            {
                if (userInput.Contains(keyword))
                {
                    string[] possibleResponses = responses[keyword];

                    string response =
                        possibleResponses[random.Next(possibleResponses.Length)];

                    rtbChat.AppendText("Bot: " + response + Environment.NewLine + Environment.NewLine);

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                rtbChat.AppendText(
                    "Bot: I do not understand. Try asking about passwords, scams, phishing, or privacy."
                    + Environment.NewLine + Environment.NewLine);
            }

            txtUserInput.Clear();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtTaskDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskTitle.Text))
            {
                MessageBox.Show("Please enter a task title.");
                return;
            }

            TaskItem task = new TaskItem();

            task.Title = txtTaskTitle.Text;
            task.Description = txtTaskDescription.Text;
            task.ReminderDate = dtpReminder.Value;
            task.Completed = false;

            tasks.Add(task);
            db.AddTask(task);
            lstTasks.Items.Add(task);
            lstActivityLog.Items.Add(
    DateTime.Now.ToString("HH:mm") +
    " - Task Added: " +
    task.Title);

            txtTaskTitle.Clear();
            txtTaskDescription.Clear();

            rtbChat.AppendText(
                $"Bot: Task '{task.Title}' added successfully.\n");
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem == null)
            {
                MessageBox.Show("Please select a task.");
                return;
            }

            TaskItem selectedTask = (TaskItem)lstTasks.SelectedItem;

            tasks.Remove(selectedTask);

            lstTasks.Items.Remove(selectedTask);
            lstActivityLog.Items.Add(
    DateTime.Now.ToString("HH:mm") +
    " - Task Deleted: " +
    selectedTask.Title);

            rtbChat.AppendText(
                $"Bot: Task '{selectedTask.Title}' deleted.\n");
        }

        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem == null)
            {
                MessageBox.Show("Please select a task.");
                return;
            }

            TaskItem selectedTask = (TaskItem)lstTasks.SelectedItem;

            selectedTask.Completed = true;

            int index = lstTasks.SelectedIndex;

            lstTasks.Items[index] = selectedTask;
            lstActivityLog.Items.Add(
    DateTime.Now.ToString("HH:mm") +
    " - Task Completed: " +
    selectedTask.Title);

            rtbChat.AppendText(
                $"Bot: Task '{selectedTask.Title}' marked as completed.\n");
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            quizScore = 0;
            currentQuestion = 0;

            lblScore.Text = "Score: 0";

            LoadQuestion();

            lstActivityLog.Items.Add(
                DateTime.Now.ToString("HH:mm") +
                " - Quiz Started");
        }

        private void btnSubmitAnswer_Click(object sender, EventArgs e)
        {
            if (cmbAnswer.SelectedItem == null)
            {
                MessageBox.Show("Please select an answer.");
                return;
            }

            bool correct = cmbAnswer.SelectedItem.ToString() == correctAnswers[currentQuestion];

            if (correct)
            {
                quizScore++;

                MessageBox.Show(
                    "✅ Correct!\n\n" +
                    explanations[currentQuestion],
                    "Correct");
            }
            else
            {
                MessageBox.Show(
                    "❌ Incorrect!\n\nCorrect Answer: "
                    + correctAnswers[currentQuestion]
                    + "\n\n"
                    + explanations[currentQuestion],
                    "Incorrect");
            }

            currentQuestion++;

            if (currentQuestion < questions.Length)
            {
                LoadQuestion();
            }
            else
            {
                lblQuizQuestion.Text = "Quiz Complete!";

                lblScore.Text =
                    "Final Score: " +
                    quizScore +
                    "/" +
                    questions.Length;

                lstActivityLog.Items.Add(
                    DateTime.Now.ToString("HH:mm") +
                    " - Quiz Completed. Score: " +
                    quizScore);

                MessageBox.Show(
                    "Quiz Finished!\n\nYour score is "
                    + quizScore + "/" + questions.Length,
                    "Quiz Complete");
            }
        }
        private void txtTaskTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadTasksFromDatabase()
        {
            tasks.Clear();
            lstTasks.Items.Clear();

            List<TaskItem> loadedTasks = db.GetTasks();

            foreach (TaskItem task in loadedTasks)
            {
                tasks.Add(task);
                lstTasks.Items.Add(task);
            }
        }
    }
    }