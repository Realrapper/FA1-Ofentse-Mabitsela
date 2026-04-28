namespace My_Favourite_Programming_Languages
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        // Track when each language was added
        private readonly Dictionary<string, DateTime> _addedTimes = new();

        public Form1()
        {
            InitializeComponent();

            // Wire handlers for controls that the designer did not assign
            // button1.Click is already wired in the designer to button1_Click
            button2.Click += button2_Click;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // intentionally left blank
        }

        // ADD BUTTON (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            string language = textBox1.Text.Trim();

            // Prevent empty input
            if (string.IsNullOrEmpty(language))
            {
                MessageBox.Show("Please enter a programming language.");
                return;
            }

            // Prevent duplicates
            if (_addedTimes.ContainsKey(language) || listBox1.Items.Contains(language))
            {
                MessageBox.Show("This language already exists in the list.");
                return;
            }

            // Add and record timestamp
            listBox1.Items.Add(language);
            _addedTimes[language] = DateTime.Now;

            // Show added time at the bottom label
            label2.Text = $"Added '{language}' at {_addedTimes[language]:dd MMM yyyy HH:mm:ss}";

            textBox1.Clear();
            textBox1.Focus();
        }

        // REMOVE BUTTON (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a language to remove.");
                return;
            }

            string removed = listBox1.SelectedItem.ToString()!;
            listBox1.Items.Remove(removed);
            _addedTimes.Remove(removed);

            label2.Text = $"Removed '{removed}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
        }

        // When selection changes show when it was added
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                label2.Text = string.Empty;
                return;
            }

            string selected = listBox1.SelectedItem.ToString()!;
            if (_addedTimes.TryGetValue(selected, out var addedAt))
            {
                label2.Text = $"{selected} added at {addedAt:dd MMM yyyy HH:mm:ss}";
            }
            else
            {
                label2.Text = $"{selected} (time unknown)";
            }
        }
    }
}
