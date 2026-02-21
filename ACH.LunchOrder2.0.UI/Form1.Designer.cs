namespace ACH.LunchOrder2._0.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtbxMenu = new GroupBox();
            cbxSalad = new CheckBox();
            cbxPizza = new CheckBox();
            cbxHamburger = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtbxSubtotal = new TextBox();
            txtbxTax = new TextBox();
            txtbxTotal = new TextBox();
            btnCalculate = new Button();
            btnExit = new Button();
            lbxAddons = new CheckedListBox();
            txtbxMenu.SuspendLayout();
            SuspendLayout();
            // 
            // txtbxMenu
            // 
            txtbxMenu.Controls.Add(cbxSalad);
            txtbxMenu.Controls.Add(cbxPizza);
            txtbxMenu.Controls.Add(cbxHamburger);
            txtbxMenu.FlatStyle = FlatStyle.Flat;
            txtbxMenu.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtbxMenu.Location = new Point(34, 36);
            txtbxMenu.Name = "txtbxMenu";
            txtbxMenu.Size = new Size(213, 163);
            txtbxMenu.TabIndex = 1;
            txtbxMenu.TabStop = false;
            txtbxMenu.Text = "Menu";
            // 
            // cbxSalad
            // 
            cbxSalad.AccessibleName = "cbxAddon3";
            cbxSalad.AutoSize = true;
            cbxSalad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbxSalad.Location = new Point(12, 132);
            cbxSalad.Name = "cbxSalad";
            cbxSalad.Size = new Size(68, 25);
            cbxSalad.TabIndex = 2;
            cbxSalad.Text = "Salad";
            cbxSalad.UseVisualStyleBackColor = true;
            cbxSalad.CheckedChanged += cbxSalad_CheckedChanged;
            // 
            // cbxPizza
            // 
            cbxPizza.AccessibleName = "cbxAddon2";
            cbxPizza.AutoSize = true;
            cbxPizza.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbxPizza.Location = new Point(16, 86);
            cbxPizza.Name = "cbxPizza";
            cbxPizza.Size = new Size(64, 25);
            cbxPizza.TabIndex = 1;
            cbxPizza.Text = "Pizza";
            cbxPizza.UseVisualStyleBackColor = true;
            cbxPizza.CheckedChanged += cbxPizza_CheckedChanged;
            // 
            // cbxHamburger
            // 
            cbxHamburger.AccessibleName = "cbxAddon1";
            cbxHamburger.AutoSize = true;
            cbxHamburger.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbxHamburger.Location = new Point(16, 41);
            cbxHamburger.Name = "cbxHamburger";
            cbxHamburger.Size = new Size(113, 25);
            cbxHamburger.TabIndex = 0;
            cbxHamburger.Text = "Hamburger";
            cbxHamburger.UseVisualStyleBackColor = true;
            cbxHamburger.CheckedChanged += cbxHamburger_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = SystemColors.MenuText;
            label1.Location = new Point(61, 288);
            label1.Name = "label1";
            label1.Size = new Size(82, 21);
            label1.TabIndex = 2;
            label1.Text = "SubTotal :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = SystemColors.MenuText;
            label2.Location = new Point(61, 346);
            label2.Name = "label2";
            label2.Size = new Size(68, 21);
            label2.TabIndex = 3;
            label2.Text = "TaxFee :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = SystemColors.MenuText;
            label3.Location = new Point(61, 404);
            label3.Name = "label3";
            label3.Size = new Size(56, 21);
            label3.TabIndex = 4;
            label3.Text = "Total :";
            // 
            // txtbxSubtotal
            // 
            txtbxSubtotal.AccessibleName = "txbxSubtotal";
            txtbxSubtotal.Location = new Point(174, 288);
            txtbxSubtotal.Name = "txtbxSubtotal";
            txtbxSubtotal.Size = new Size(100, 23);
            txtbxSubtotal.TabIndex = 5;
            // 
            // txtbxTax
            // 
            txtbxTax.AccessibleName = "txbxTax";
            txtbxTax.Location = new Point(174, 343);
            txtbxTax.Name = "txtbxTax";
            txtbxTax.Size = new Size(100, 23);
            txtbxTax.TabIndex = 6;
            // 
            // txtbxTotal
            // 
            txtbxTotal.AccessibleName = "txbxTotal";
            txtbxTotal.Location = new Point(174, 404);
            txtbxTotal.Name = "txtbxTotal";
            txtbxTotal.Size = new Size(100, 23);
            txtbxTotal.TabIndex = 7;
            // 
            // btnCalculate
            // 
            btnCalculate.AccessibleName = "btnCalaculate";
            btnCalculate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnCalculate.Location = new Point(467, 288);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(97, 52);
            btnCalculate.TabIndex = 8;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += button1_Click;
            // 
            // btnExit
            // 
            btnExit.AccessibleName = "btnExit";
            btnExit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnExit.Location = new Point(467, 372);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(97, 47);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lbxAddons
            // 
            lbxAddons.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbxAddons.FormattingEnabled = true;
            lbxAddons.Items.AddRange(new object[] { "---", "---", "---" });
            lbxAddons.Location = new Point(265, 51);
            lbxAddons.Name = "lbxAddons";
            lbxAddons.Size = new Size(361, 148);
            lbxAddons.TabIndex = 10;
            lbxAddons.SelectedIndexChanged += lbxMenu_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 456);
            Controls.Add(lbxAddons);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(txtbxTotal);
            Controls.Add(txtbxTax);
            Controls.Add(txtbxSubtotal);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtbxMenu);
            Name = "Form1";
            Text = "OrderMenu";
            txtbxMenu.ResumeLayout(false);
            txtbxMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox txtbxMenu;
        private CheckBox cbxSalad;
        private CheckBox cbxPizza;
        private CheckBox cbxHamburger;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtbxSubtotal;
        private TextBox txtbxTax;
        private TextBox txtbxTotal;
        private Button btnCalculate;
        private Button btnExit;
        private CheckedListBox lbxAddons;
    }
}
