using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace system
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            mainLoad(sender, e);
            clientLoad(sender, e);
            productLoad(sender, e);

            tabControl.SelectedIndex = tabControl.TabPages.Count - 3;
        }

    // main.cs의 인덱스 번호 = 0

    private void mainLoad(object sender, EventArgs e)
        {
            Main_inside main = new Main_inside();
            main.TopLevel = false;
            tabControl.TabPages[tabControl.TabPages.Count - 3].Controls.Add(main);
            tabControl.SelectedIndex = tabControl.TabPages.Count - 3;
            main.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            main.Show();
        }

        private void clientLoad(object sender, EventArgs e)
        {
            Client client = new Client();
            client.TopLevel = false;
            tabControl.TabPages[tabControl.TabPages.Count - 2].Controls.Add(client);
            tabControl.SelectedIndex = tabControl.TabPages.Count - 2;
            client.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            client.Show();
        }

        private void productLoad(object sender, EventArgs e)
        {
            Product product = new Product();
            product.TopLevel = false;
            tabControl.TabPages[tabControl.TabPages.Count - 1].Controls.Add(product);
            tabControl.SelectedIndex = tabControl.TabPages.Count - 1;
            product.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            product.Show();
        }
    }
}
