using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Web;


namespace Translate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) { textBox2.Text = ""; return; }

            try
            {
                string from = comboBox1.SelectedItem?.ToString() ?? "tr";
                string to = comboBox2.SelectedItem?.ToString() ?? "en";
                textBox2.Text = await TranslateText(textBox1.Text, from, to);
            }
            catch
            {
                textBox2.Text = textBox1.Text;
            }
        }

        public async Task<string> TranslateText(string input, string fromLang, string toLang)
        {
            string url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={fromLang}&tl={toLang}&dt=t&q={Uri.EscapeDataString(input)}";

            using (HttpClient client = new HttpClient())
            {
                string result = await client.GetStringAsync(url);
                return result.Split('"')[1];
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

            comboBox1.Items.AddRange(new string[] { "tr", "en", "de", "fr", "es" });
            comboBox2.Items.AddRange(new string[] { "tr", "en", "de", "fr", "es" });
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 1;
        }
    }
}
