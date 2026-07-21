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
using WFA_SessionCinco.Properties;

namespace WFA_SessionCinco
{
    public partial class Form1 : Form
    {
        private readonly HttpClient http = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:5006/api/")
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataLoad();
        }

        private async void DataLoad()
        {
            try
            {
                dtg.Columns.Clear();
                dtg.Rows.Clear();

                dtg.Columns.Add("id", "Id");
                dtg.Columns.Add("order", "Order #");
                dtg.Columns.Add("currentStatus", "Current Status");

                var response = await http.GetAsync("order");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                List<OrderModel> list = JsonConvert.DeserializeObject<List<OrderModel>>(json);

                foreach (var i in list)
                {
                    dtg.Rows.Add(i.OrderId, i.OrderNumber, i.CurrentStatus);
                }
            } catch (Exception ex)
            {
                ex.Message.Alert();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            new Form2().Show();
            this.Hide();
        }

        private void dtg_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var linha = dtg.Rows[e.RowIndex];

            var id = linha.Cells["id"].Value.ToString();

            Settings.Default.Token = id;
            Settings.Default.Save();

            new Form3().Show();
            this.Hide();
        }
    }
}
