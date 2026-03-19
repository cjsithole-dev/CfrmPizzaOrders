namespace CfrmPizzaOrders
{
    partial class CfrmPizzaOrders
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblOrderSummary = new System.Windows.Forms.Label();
            this.lblAdditionalOptions = new System.Windows.Forms.Label();
            this.lblDefaultPizzaNote = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lstbxOrderSummary = new System.Windows.Forms.ListBox();
            this.grpCreatePizza = new System.Windows.Forms.GroupBox();
            this.grpPizzaSize = new System.Windows.Forms.GroupBox();
            this.grpPizzaToppings = new System.Windows.Forms.GroupBox();
            this.radSmall = new System.Windows.Forms.RadioButton();
            this.radMedium = new System.Windows.Forms.RadioButton();
            this.radLarge = new System.Windows.Forms.RadioButton();
            this.chkChicken = new System.Windows.Forms.CheckBox();
            this.chkVegMix = new System.Windows.Forms.CheckBox();
            this.chkMeatEaters = new System.Windows.Forms.CheckBox();
            this.chkPineapple = new System.Windows.Forms.CheckBox();
            this.chkOnions = new System.Windows.Forms.CheckBox();
            this.cmbAdditionalOptions = new System.Windows.Forms.ComboBox();
            this.btnAddToOrder = new System.Windows.Forms.Button();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.grpCreatePizza.SuspendLayout();
            this.grpPizzaSize.SuspendLayout();
            this.grpPizzaToppings.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(12, 19);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(104, 16);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Customer Name";
            // 
            // lblOrderSummary
            // 
            this.lblOrderSummary.AutoSize = true;
            this.lblOrderSummary.Location = new System.Drawing.Point(12, 88);
            this.lblOrderSummary.Name = "lblOrderSummary";
            this.lblOrderSummary.Size = new System.Drawing.Size(101, 16);
            this.lblOrderSummary.TabIndex = 1;
            this.lblOrderSummary.Text = "Order Summary";
            // 
            // lblAdditionalOptions
            // 
            this.lblAdditionalOptions.AutoSize = true;
            this.lblAdditionalOptions.Location = new System.Drawing.Point(394, 60);
            this.lblAdditionalOptions.Name = "lblAdditionalOptions";
            this.lblAdditionalOptions.Size = new System.Drawing.Size(113, 16);
            this.lblAdditionalOptions.TabIndex = 2;
            this.lblAdditionalOptions.Text = "Addtional Options";
            // 
            // lblDefaultPizzaNote
            // 
            this.lblDefaultPizzaNote.AutoSize = true;
            this.lblDefaultPizzaNote.Location = new System.Drawing.Point(230, 412);
            this.lblDefaultPizzaNote.Name = "lblDefaultPizzaNote";
            this.lblDefaultPizzaNote.Size = new System.Drawing.Size(49, 16);
            this.lblDefaultPizzaNote.TabIndex = 3;
            this.lblDefaultPizzaNote.Text = "Default";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(15, 39);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(170, 22);
            this.textBox1.TabIndex = 4;
            // 
            // lstbxOrderSummary
            // 
            this.lstbxOrderSummary.FormattingEnabled = true;
            this.lstbxOrderSummary.ItemHeight = 16;
            this.lstbxOrderSummary.Location = new System.Drawing.Point(15, 120);
            this.lstbxOrderSummary.Name = "lstbxOrderSummary";
            this.lstbxOrderSummary.Size = new System.Drawing.Size(170, 196);
            this.lstbxOrderSummary.TabIndex = 5;
            // 
            // grpCreatePizza
            // 
            this.grpCreatePizza.Controls.Add(this.cmbAdditionalOptions);
            this.grpCreatePizza.Controls.Add(this.grpPizzaToppings);
            this.grpCreatePizza.Controls.Add(this.grpPizzaSize);
            this.grpCreatePizza.Controls.Add(this.lblAdditionalOptions);
            this.grpCreatePizza.Location = new System.Drawing.Point(210, 28);
            this.grpCreatePizza.Name = "grpCreatePizza";
            this.grpCreatePizza.Size = new System.Drawing.Size(561, 288);
            this.grpCreatePizza.TabIndex = 6;
            this.grpCreatePizza.TabStop = false;
            this.grpCreatePizza.Text = "Create Pizza";
            // 
            // grpPizzaSize
            // 
            this.grpPizzaSize.Controls.Add(this.radLarge);
            this.grpPizzaSize.Controls.Add(this.radSmall);
            this.grpPizzaSize.Controls.Add(this.radMedium);
            this.grpPizzaSize.Location = new System.Drawing.Point(23, 44);
            this.grpPizzaSize.Name = "grpPizzaSize";
            this.grpPizzaSize.Size = new System.Drawing.Size(99, 126);
            this.grpPizzaSize.TabIndex = 0;
            this.grpPizzaSize.TabStop = false;
            this.grpPizzaSize.Text = "Pizza State";
            // 
            // grpPizzaToppings
            // 
            this.grpPizzaToppings.Controls.Add(this.chkOnions);
            this.grpPizzaToppings.Controls.Add(this.chkPineapple);
            this.grpPizzaToppings.Controls.Add(this.chkMeatEaters);
            this.grpPizzaToppings.Controls.Add(this.chkVegMix);
            this.grpPizzaToppings.Controls.Add(this.chkChicken);
            this.grpPizzaToppings.Location = new System.Drawing.Point(153, 44);
            this.grpPizzaToppings.Name = "grpPizzaToppings";
            this.grpPizzaToppings.Size = new System.Drawing.Size(192, 207);
            this.grpPizzaToppings.TabIndex = 1;
            this.grpPizzaToppings.TabStop = false;
            this.grpPizzaToppings.Text = "Pizza Toppings";
            // 
            // radSmall
            // 
            this.radSmall.AutoSize = true;
            this.radSmall.Location = new System.Drawing.Point(6, 21);
            this.radSmall.Name = "radSmall";
            this.radSmall.Size = new System.Drawing.Size(62, 20);
            this.radSmall.TabIndex = 0;
            this.radSmall.TabStop = true;
            this.radSmall.Text = "Small";
            this.radSmall.UseVisualStyleBackColor = true;
            // 
            // radMedium
            // 
            this.radMedium.AutoSize = true;
            this.radMedium.Location = new System.Drawing.Point(6, 47);
            this.radMedium.Name = "radMedium";
            this.radMedium.Size = new System.Drawing.Size(76, 20);
            this.radMedium.TabIndex = 1;
            this.radMedium.TabStop = true;
            this.radMedium.Text = "Medium";
            this.radMedium.UseVisualStyleBackColor = true;
            // 
            // radLarge
            // 
            this.radLarge.AutoSize = true;
            this.radLarge.Location = new System.Drawing.Point(6, 73);
            this.radLarge.Name = "radLarge";
            this.radLarge.Size = new System.Drawing.Size(63, 20);
            this.radLarge.TabIndex = 2;
            this.radLarge.TabStop = true;
            this.radLarge.Text = "Large";
            this.radLarge.UseVisualStyleBackColor = true;
            // 
            // chkChicken
            // 
            this.chkChicken.AutoSize = true;
            this.chkChicken.Location = new System.Drawing.Point(6, 32);
            this.chkChicken.Name = "chkChicken";
            this.chkChicken.Size = new System.Drawing.Size(77, 20);
            this.chkChicken.TabIndex = 0;
            this.chkChicken.Text = "Chicken";
            this.chkChicken.UseVisualStyleBackColor = true;
            // 
            // chkVegMix
            // 
            this.chkVegMix.AutoSize = true;
            this.chkVegMix.Location = new System.Drawing.Point(6, 58);
            this.chkVegMix.Name = "chkVegMix";
            this.chkVegMix.Size = new System.Drawing.Size(164, 20);
            this.chkVegMix.TabIndex = 1;
            this.chkVegMix.Text = "Four Seasons Veg Mix";
            this.chkVegMix.UseVisualStyleBackColor = true;
            // 
            // chkMeatEaters
            // 
            this.chkMeatEaters.AutoSize = true;
            this.chkMeatEaters.Location = new System.Drawing.Point(6, 84);
            this.chkMeatEaters.Name = "chkMeatEaters";
            this.chkMeatEaters.Size = new System.Drawing.Size(124, 20);
            this.chkMeatEaters.TabIndex = 2;
            this.chkMeatEaters.Text = "Meat Eaters Mix";
            this.chkMeatEaters.UseVisualStyleBackColor = true;
            // 
            // chkPineapple
            // 
            this.chkPineapple.AutoSize = true;
            this.chkPineapple.Location = new System.Drawing.Point(6, 110);
            this.chkPineapple.Name = "chkPineapple";
            this.chkPineapple.Size = new System.Drawing.Size(99, 20);
            this.chkPineapple.TabIndex = 3;
            this.chkPineapple.Text = "Pineappple";
            this.chkPineapple.UseVisualStyleBackColor = true;
            // 
            // chkOnions
            // 
            this.chkOnions.AutoSize = true;
            this.chkOnions.Location = new System.Drawing.Point(6, 136);
            this.chkOnions.Name = "chkOnions";
            this.chkOnions.Size = new System.Drawing.Size(143, 20);
            this.chkOnions.TabIndex = 4;
            this.chkOnions.Text = "Carmalised Onions";
            this.chkOnions.UseVisualStyleBackColor = true;
            // 
            // cmbAdditionalOptions
            // 
            this.cmbAdditionalOptions.FormattingEnabled = true;
            this.cmbAdditionalOptions.Location = new System.Drawing.Point(397, 87);
            this.cmbAdditionalOptions.Name = "cmbAdditionalOptions";
            this.cmbAdditionalOptions.Size = new System.Drawing.Size(135, 24);
            this.cmbAdditionalOptions.TabIndex = 3;
            // 
            // btnAddToOrder
            // 
            this.btnAddToOrder.Location = new System.Drawing.Point(204, 332);
            this.btnAddToOrder.Name = "btnAddToOrder";
            this.btnAddToOrder.Size = new System.Drawing.Size(111, 23);
            this.btnAddToOrder.TabIndex = 7;
            this.btnAddToOrder.Text = "Add To Order";
            this.btnAddToOrder.UseVisualStyleBackColor = true;
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.Location = new System.Drawing.Point(15, 332);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(101, 23);
            this.btnPlaceOrder.TabIndex = 8;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = true;
            // 
            // CfrmPizzaOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPlaceOrder);
            this.Controls.Add(this.btnAddToOrder);
            this.Controls.Add(this.grpCreatePizza);
            this.Controls.Add(this.lstbxOrderSummary);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblDefaultPizzaNote);
            this.Controls.Add(this.lblOrderSummary);
            this.Controls.Add(this.lblCustomerName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CfrmPizzaOrders";
            this.Text = "Pizza Ordering System";
            this.grpCreatePizza.ResumeLayout(false);
            this.grpCreatePizza.PerformLayout();
            this.grpPizzaSize.ResumeLayout(false);
            this.grpPizzaSize.PerformLayout();
            this.grpPizzaToppings.ResumeLayout(false);
            this.grpPizzaToppings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblOrderSummary;
        private System.Windows.Forms.Label lblAdditionalOptions;
        private System.Windows.Forms.Label lblDefaultPizzaNote;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ListBox lstbxOrderSummary;
        private System.Windows.Forms.GroupBox grpCreatePizza;
        private System.Windows.Forms.GroupBox grpPizzaSize;
        private System.Windows.Forms.GroupBox grpPizzaToppings;
        private System.Windows.Forms.CheckBox chkOnions;
        private System.Windows.Forms.CheckBox chkPineapple;
        private System.Windows.Forms.CheckBox chkMeatEaters;
        private System.Windows.Forms.CheckBox chkVegMix;
        private System.Windows.Forms.CheckBox chkChicken;
        private System.Windows.Forms.RadioButton radLarge;
        private System.Windows.Forms.RadioButton radSmall;
        private System.Windows.Forms.RadioButton radMedium;
        private System.Windows.Forms.ComboBox cmbAdditionalOptions;
        private System.Windows.Forms.Button btnAddToOrder;
        private System.Windows.Forms.Button btnPlaceOrder;
    }
}

