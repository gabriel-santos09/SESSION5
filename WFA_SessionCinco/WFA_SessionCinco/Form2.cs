using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFA_SessionCinco.Models;

namespace WFA_SessionCinco
{
    public partial class Form2 : Form
    {
        private readonly HttpClient http = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:5006/api/")
        };

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var o = new OrderAddModel()
                {
                    OrderNumber = txtNumber.Text
                };

                var json = JsonConvert.SerializeObject(o);
                var order = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await http.PostAsync("order", order);

                if (response.IsSuccessStatusCode)
                {
                    "Order adicionado com sucesso".Alert();
                    new Form1().Show();
                    this.Hide();
                }
                else
                {
                    "Não foi possivel adicionar order".Alert();
                }
            } catch (Exception ex)
            {
                ex.Message.Alert();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }
    }
}
