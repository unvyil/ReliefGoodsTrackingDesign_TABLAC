namespace ReliefGoodsTrackingDesign_TABLAC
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
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            txtOfficer = new TextBox();
            txtCenterName = new TextBox();
            txtLocation = new TextBox();
            lblCenterName = new Label();
            lblLocation = new Label();
            lblOfficer = new Label();
            lblCategory = new Label();
            lblItemName = new Label();
            lblQuantity = new Label();
            lblDate = new Label();
            cboCategory = new ComboBox();
            txtItemName = new TextBox();
            nudQuantity = new NumericUpDown();
            dtpReceived = new DateTimePicker();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            cboStatus = new ComboBox();
            groupBox5 = new GroupBox();
            txtBarangay = new TextBox();
            lblBarangay = new Label();
            lblStatus = new Label();
            dataGridView1 = new DataGridView();
            colCenterName = new DataGridViewTextBoxColumn();
            colDateReceived = new DataGridViewTextBoxColumn();
            colBarangay = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colOfficer = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtOfficer);
            groupBox1.Controls.Add(txtCenterName);
            groupBox1.Controls.Add(txtLocation);
            groupBox1.Controls.Add(lblCenterName);
            groupBox1.Controls.Add(lblLocation);
            groupBox1.Controls.Add(lblOfficer);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(52, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(769, 216);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Relief Center Information";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(0, 222);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(593, 233);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Relief Center Information";
            // 
            // txtOfficer
            // 
            txtOfficer.BackColor = Color.White;
            txtOfficer.BorderStyle = BorderStyle.FixedSingle;
            txtOfficer.ForeColor = Color.DeepPink;
            txtOfficer.Location = new Point(235, 162);
            txtOfficer.Name = "txtOfficer";
            txtOfficer.Size = new Size(507, 34);
            txtOfficer.TabIndex = 6;
            // 
            // txtCenterName
            // 
            txtCenterName.BackColor = Color.White;
            txtCenterName.BorderStyle = BorderStyle.FixedSingle;
            txtCenterName.ForeColor = Color.DeepPink;
            txtCenterName.Location = new Point(235, 52);
            txtCenterName.Name = "txtCenterName";
            txtCenterName.Size = new Size(507, 34);
            txtCenterName.TabIndex = 4;
            // 
            // txtLocation
            // 
            txtLocation.BackColor = Color.White;
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.ForeColor = Color.DeepPink;
            txtLocation.Location = new Point(235, 107);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(507, 34);
            txtLocation.TabIndex = 5;
            // 
            // lblCenterName
            // 
            lblCenterName.AutoSize = true;
            lblCenterName.ForeColor = Color.Black;
            lblCenterName.Location = new Point(41, 55);
            lblCenterName.Name = "lblCenterName";
            lblCenterName.Size = new Size(178, 28);
            lblCenterName.TabIndex = 1;
            lblCenterName.Text = "Relief Center Name";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.ForeColor = Color.Black;
            lblLocation.Location = new Point(132, 110);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(87, 28);
            lblLocation.TabIndex = 2;
            lblLocation.Text = "Location";
            // 
            // lblOfficer
            // 
            lblOfficer.AutoSize = true;
            lblOfficer.ForeColor = Color.Black;
            lblOfficer.Location = new Point(55, 165);
            lblOfficer.Name = "lblOfficer";
            lblOfficer.Size = new Size(164, 28);
            lblOfficer.TabIndex = 3;
            lblOfficer.Text = "Officer-in-Charge";
            lblOfficer.Click += lblOfficer_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(83, 54);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(136, 28);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Item Category";
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Location = new Point(111, 112);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(108, 28);
            lblItemName.TabIndex = 2;
            lblItemName.Text = "Item Name";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(131, 171);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(88, 28);
            lblQuantity.TabIndex = 3;
            lblQuantity.Text = "Quantity";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(84, 231);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(135, 28);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date Received";
            // 
            // cboCategory
            // 
            cboCategory.BackColor = Color.White;
            cboCategory.ForeColor = Color.Black;
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "Food Packs", "Drinking Water", "Medical Supplies", "Clothing", "Hygiene Kits" });
            cboCategory.Location = new Point(235, 51);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(507, 36);
            cboCategory.TabIndex = 5;
            // 
            // txtItemName
            // 
            txtItemName.BackColor = Color.White;
            txtItemName.BorderStyle = BorderStyle.FixedSingle;
            txtItemName.ForeColor = Color.Black;
            txtItemName.Location = new Point(235, 110);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(507, 34);
            txtItemName.TabIndex = 6;
            // 
            // nudQuantity
            // 
            nudQuantity.BackColor = Color.White;
            nudQuantity.BorderStyle = BorderStyle.FixedSingle;
            nudQuantity.ForeColor = Color.Black;
            nudQuantity.Location = new Point(235, 171);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(507, 34);
            nudQuantity.TabIndex = 7;
            // 
            // dtpReceived
            // 
            dtpReceived.CalendarForeColor = Color.Black;
            dtpReceived.CalendarMonthBackground = Color.White;
            dtpReceived.CalendarTitleBackColor = Color.White;
            dtpReceived.CalendarTitleForeColor = Color.Black;
            dtpReceived.Location = new Point(235, 231);
            dtpReceived.Name = "dtpReceived";
            dtpReceived.Size = new Size(507, 34);
            dtpReceived.TabIndex = 8;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblCategory);
            groupBox3.Controls.Add(dtpReceived);
            groupBox3.Controls.Add(lblItemName);
            groupBox3.Controls.Add(nudQuantity);
            groupBox3.Controls.Add(lblQuantity);
            groupBox3.Controls.Add(txtItemName);
            groupBox3.Controls.Add(lblDate);
            groupBox3.Controls.Add(cboCategory);
            groupBox3.ForeColor = Color.Black;
            groupBox3.Location = new Point(52, 250);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(769, 290);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Goods Inventory Entry";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(cboStatus);
            groupBox4.Controls.Add(groupBox5);
            groupBox4.Controls.Add(txtBarangay);
            groupBox4.Controls.Add(lblBarangay);
            groupBox4.Controls.Add(lblStatus);
            groupBox4.ForeColor = Color.Black;
            groupBox4.Location = new Point(849, 18);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(763, 162);
            groupBox4.TabIndex = 8;
            groupBox4.TabStop = false;
            groupBox4.Text = "Distribution Status";
            // 
            // cboStatus
            // 
            cboStatus.BackColor = Color.White;
            cboStatus.ForeColor = Color.DeepPink;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "In Storage", "Ready for Distribution", "Distributed" });
            cboStatus.Location = new Point(235, 104);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(507, 36);
            cboStatus.TabIndex = 9;
            // 
            // groupBox5
            // 
            groupBox5.Location = new Point(0, 222);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(593, 233);
            groupBox5.TabIndex = 7;
            groupBox5.TabStop = false;
            groupBox5.Text = "Relief Center Information";
            // 
            // txtBarangay
            // 
            txtBarangay.BackColor = Color.White;
            txtBarangay.BorderStyle = BorderStyle.FixedSingle;
            txtBarangay.ForeColor = Color.DeepPink;
            txtBarangay.Location = new Point(235, 49);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.Size = new Size(507, 34);
            txtBarangay.TabIndex = 4;
            // 
            // lblBarangay
            // 
            lblBarangay.AutoSize = true;
            lblBarangay.Location = new Point(21, 49);
            lblBarangay.Name = "lblBarangay";
            lblBarangay.Size = new Size(198, 28);
            lblBarangay.TabIndex = 1;
            lblBarangay.Text = "Destination Barangay";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(45, 107);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(174, 28);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Distribution Status";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.Black;
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colCenterName, colDateReceived, colBarangay, colStatus, colLocation, colOfficer, colCategory, colItemName, colQuantity });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle8.ForeColor = Color.DeepPink;
            dataGridViewCellStyle8.SelectionBackColor = Color.DeepPink;
            dataGridViewCellStyle8.SelectionForeColor = Color.LavenderBlush;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            dataGridView1.GridColor = Color.Black;
            dataGridView1.Location = new Point(849, 198);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.LavenderBlush;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridViewCellStyle10.BackColor = Color.LavenderBlush;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(763, 446);
            dataGridView1.TabIndex = 10;
            // 
            // colCenterName
            // 
            dataGridViewCellStyle7.ForeColor = Color.DeepPink;
            dataGridViewCellStyle7.SelectionBackColor = Color.DeepPink;
            dataGridViewCellStyle7.SelectionForeColor = Color.LavenderBlush;
            colCenterName.DefaultCellStyle = dataGridViewCellStyle7;
            colCenterName.HeaderText = "Center Name";
            colCenterName.MinimumWidth = 8;
            colCenterName.Name = "colCenterName";
            colCenterName.ReadOnly = true;
            // 
            // colDateReceived
            // 
            colDateReceived.HeaderText = "Date Received";
            colDateReceived.MinimumWidth = 8;
            colDateReceived.Name = "colDateReceived";
            colDateReceived.ReadOnly = true;
            // 
            // colBarangay
            // 
            colBarangay.HeaderText = "Destination Barangay";
            colBarangay.MinimumWidth = 8;
            colBarangay.Name = "colBarangay";
            colBarangay.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Distribution Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colLocation
            // 
            colLocation.HeaderText = "Location";
            colLocation.MinimumWidth = 8;
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            // 
            // colOfficer
            // 
            colOfficer.HeaderText = "Officer-in-Charge";
            colOfficer.MinimumWidth = 8;
            colOfficer.Name = "colOfficer";
            colOfficer.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Item Category";
            colCategory.MinimumWidth = 8;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colItemName
            // 
            colItemName.HeaderText = "Item Name";
            colItemName.MinimumWidth = 8;
            colItemName.Name = "colItemName";
            colItemName.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 8;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(138, 578);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(129, 40);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add Record";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.AutoSize = true;
            btnUpdate.BackColor = Color.LightBlue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.Black;
            btnUpdate.Location = new Point(301, 578);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(157, 40);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update Record";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.AutoSize = true;
            btnClear.BackColor = Color.LightGray;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(490, 578);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 40);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear Fields";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            btnExit.AutoSize = true;
            btnExit.BackColor = Color.LightCoral;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.ForeColor = Color.Black;
            btnExit.Location = new Point(648, 578);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 40);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1674, 672);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Disaster Relief Goods Tracking System";
            TransparencyKey = Color.DeepPink;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtOfficer;
        private TextBox txtCenterName;
        private TextBox txtLocation;
        private Label lblCenterName;
        private Label lblLocation;
        private Label lblOfficer;
        private GroupBox groupBox2;
        private Label lblCategory;
        private Label lblItemName;
        private Label lblQuantity;
        private Label lblDate;
        private ComboBox cboCategory;
        private TextBox txtItemName;
        private NumericUpDown nudQuantity;
        private DateTimePicker dtpReceived;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private TextBox txtBarangay;
        private Label lblBarangay;
        private Label lblStatus;
        private ComboBox cboStatus;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colCenterName;
        private DataGridViewTextBoxColumn colDateReceived;
        private DataGridViewTextBoxColumn colBarangay;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colOfficer;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colQuantity;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnExit;
    }
}
