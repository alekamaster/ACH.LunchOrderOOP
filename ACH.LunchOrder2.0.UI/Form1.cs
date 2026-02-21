using ACH.LunchOrder2._0.UI.ACH.LunchOrder2.BL;
using BL = ACH.LunchOrder2._0.UI.ACH.LunchOrder2.BL;

namespace ACH.LunchOrder2._0.UI
{
    public partial class Form1 : Form
    {
        private MenuRepository repository;
        public Form1()
        {
            InitializeComponent();
            repository = new MenuRepository();
        }
        private void LoadAddOns(string mainCourse)
        {
            repository.LoadAddOns(mainCourse);
            lbxAddons.Items.Clear();
            foreach (var addOn in repository.AddOns)
            {
                // Store the MenuItem object directly so we don't need to parse the display text later
                lbxAddons.Items.Add(addOn);
            }
            ClearTotals();
        }
        private void ClearTotals()
        {
            txtbxSubtotal.Clear();
            txtbxTotal.Clear();
            txtbxTax.Clear();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {





        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            {
                // Lógica para cuando el checkbox de Pizza está marcado
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

            {

            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbnHambuerger_CheckedChanged(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {
            LunchOrder order = new LunchOrder();

            string selectedMain = null;

            if (cbxHamburger.Checked) selectedMain = "Hamburger";
            if (cbxPizza.Checked) selectedMain = "Pizza";
            if (cbxSalad.Checked) selectedMain = "Salad";

            if (selectedMain == null) return;

            repository.LoadAddOns(selectedMain);

            var mainItem = repository.MainCourses.First(m => m.Name == selectedMain);

            order.AddItem(mainItem);

            foreach (var checkedItem in lbxAddons.CheckedItems)
            {
                // If the CheckedItem is a MenuItem (we stored objects), use it directly
                var menuItem = checkedItem as BL.MenuItem;
                if (menuItem != null)
                {
                    order.AddItem(menuItem);
                    continue;
                }

                // Fallback: try to match by name if it's a string
                var raw = checkedItem.ToString();
                var name = raw.Split(new[] { " (" }, StringSplitOptions.None)[0];
                var addOn = repository.AddOns.FirstOrDefault(a => a.Name == name);
                if (addOn != null) order.AddItem(addOn);
            }

            txtbxSubtotal.Text = order.CalculateSubtotal().ToString("c");
            txtbxTax.Text = order.CalculateTax().ToString("c");
            txtbxTotal.Text = order.CalculateTotal().ToString("c");
        }


        private void Menu_Enter(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void lbxMenu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxHamburger_CheckedChanged(object sender, EventArgs e)
        {
            if (!cbxHamburger.Checked) return;

            cbxPizza.Checked = false;
            cbxSalad.Checked = false;

            LoadAddOns("Hamburger");
        }

        private void cbxPizza_CheckedChanged(object sender, EventArgs e)
        {
            if (!cbxPizza.Checked) return;

            cbxHamburger.Checked = false;
            cbxSalad.Checked = false;

            LoadAddOns("Pizza");
        }

        private void cbxSalad_CheckedChanged(object sender, EventArgs e)
        {
            if (!cbxSalad.Checked) return;

            cbxHamburger.Checked = false;
            cbxPizza.Checked = false;

            LoadAddOns("Salad");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
