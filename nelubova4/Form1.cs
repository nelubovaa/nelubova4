using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using nelubova4.Model;

namespace nelubova4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Data(object sender, EventArgs e)
        {
            loadOrder();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PavilionsChange = pavilions = datadase.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }
       ModelEF datadase = new ModelEF();
        List <Pavilion> pavilions = new List <Pavilion>();
        List<Pavilion> PavilionsChange = new List <Pavilion>();
        List<string> pavilionsPror = new List<string>();
        private void loadStartData()
        {
            pavilionBindingSource.DataSource = PavilionsChange;
        }

        private void LoadDataCombo()
        {
            pavilionsPror = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();
            pavilionsPror.RemoveRange(pavilionsPror.Count - 2, 2);
            comboBox1.DataSource = pavilionsPror;
            comboBox1.SelectedIndex = 0;
        }
        private void loadOrder() 
        {
            PavilionsChange = checkBox1.Checked ? 
            PavilionsChange.OrderByDescending(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList()
            : PavilionsChange.OrderBy(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList();
            loadStartData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            PavilionsChange = pavilions.Where(x => x.Status.Contains(textBox1.Text)).ToList();
            loadOrder();
        }

        private void pavilionDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
