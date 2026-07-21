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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WFA_SessionCinco
{
    public partial class Form3 : Form
    {
        private readonly HttpClient http = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:5006/api/")
        };

        public Form3()
        {
            InitializeComponent();
        }

        private async void Form3_Load(object sender, EventArgs e)
        {
            DataLoad();
        }

        private async void DataLoad()
        {
            try
            {
                dtg.Columns.Clear();
                dtg.Rows.Clear();

                dtg.Columns.Add("status", "Status");
                dtg.Columns.Add("status", "Time");

                var id = Settings.Default.Token;

                var response = await http.GetAsync($"order/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                OrderModel order = JsonConvert.DeserializeObject<OrderModel>(json);

                lblOrder.Text = $"Order #: {order.OrderNumber}";
                lblStatus.Text = $"Status: {order.CurrentStatus}";

                if (order.CurrentStatus == "Placed") btnMove.Text = "Move to In Progress";
                else if (order.CurrentStatus == "In Progress") btnMove.Text = "Move to In Transit";
                else if (order.CurrentStatus == "In Transit") btnMove.Text = "Move to Delivered";
                else btnMove.Enabled = false;

                var responsee = await http.GetAsync($"order/{id}/list");
                responsee.EnsureSuccessStatusCode();

                var jsonn = await responsee.Content.ReadAsStringAsync();
                List<OrderStatusHistoryModel> orderH = JsonConvert.DeserializeObject<List<OrderStatusHistoryModel>>(jsonn);

                foreach (var i in orderH)
                {
                    dtg.Rows.Add(i.Status, i.Timestamp);
                }

            } catch (Exception ex)
            {
                ex.Message.Alert();
            }
        }

        private async void btnMove_Click(object sender, EventArgs e)
        {
            try
            {
                var id = Settings.Default.Token;

                var response = await http.PostAsync($"order/{id}/advance", null);

                if (response.IsSuccessStatusCode)
                {
                    DataLoad();
                }
                else
                {
                    "Não foi possivel atualizar\n\nVerifique se o status ja não esta como Delivered".Alert();
                    btnMove.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ex.Message.Alert();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }
    }
}
