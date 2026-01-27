namespace BH_ServerRemoteMstsc
{
    partial class frmMain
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            btnLoad = new Button();
            btnSave = new Button();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            txtPort = new TextBox();
            txtHeight = new TextBox();
            txtWidth = new TextBox();
            label6 = new Label();
            label1 = new Label();
            txtAddress = new TextBox();
            txtName = new TextBox();
            btnClear = new Button();
            panel3 = new Panel();
            groupBox2 = new GroupBox();
            grid = new DataGridView();
            serverNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            iPAddressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            portDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            widthDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            heigthDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            serverModelBindingSource = new BindingSource(components);
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            panel3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)serverModelBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(622, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(362, 461);
            panel2.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLoad);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPort);
            groupBox1.Controls.Add(txtHeight);
            groupBox1.Controls.Add(txtWidth);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(10, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(342, 441);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = " 서버 정보 ";
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(123, 319);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(199, 32);
            btnLoad.TabIndex = 11;
            btnLoad.Text = "불러 오기 ( Ctrl + L )";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(123, 223);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(199, 32);
            btnSave.TabIndex = 10;
            btnSave.Text = "저장 ( Ctrl + S )";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label3
            // 
            label3.Location = new Point(17, 106);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 4;
            label3.Text = "포트(P)";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Location = new Point(17, 184);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 8;
            label4.Text = "세로 크기(H)";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(17, 145);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 6;
            label2.Text = "가로 크기(W)";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(123, 106);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(199, 23);
            txtPort.TabIndex = 5;
            txtPort.TextChanged += textBox1_TextChanged;
            txtPort.KeyDown += txtName_KeyDown;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(123, 184);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(199, 23);
            txtHeight.TabIndex = 9;
            txtHeight.TextChanged += textBox1_TextChanged;
            txtHeight.KeyDown += txtName_KeyDown;
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(123, 145);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(199, 23);
            txtWidth.TabIndex = 7;
            txtWidth.TextChanged += textBox1_TextChanged;
            txtWidth.KeyDown += txtName_KeyDown;
            // 
            // label6
            // 
            label6.Location = new Point(17, 67);
            label6.Name = "label6";
            label6.Size = new Size(100, 23);
            label6.TabIndex = 2;
            label6.Text = "주소(A)";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(17, 28);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "이름(단축키)(N)";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(123, 67);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(199, 23);
            txtAddress.TabIndex = 3;
            txtAddress.KeyDown += txtName_KeyDown;
            // 
            // txtName
            // 
            txtName.Location = new Point(123, 28);
            txtName.Name = "txtName";
            txtName.Size = new Size(199, 23);
            txtName.TabIndex = 1;
            txtName.KeyDown += txtName_KeyDown;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(123, 271);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(199, 32);
            btnClear.TabIndex = 11;
            btnClear.Text = "삭제 ( Ctrl + R )";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox2);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10, 10, 0, 10);
            panel3.Size = new Size(622, 461);
            panel3.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(grid);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(10, 10);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(612, 441);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = " 서버목록(L) ";
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoGenerateColumns = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("맑은 고딕", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { serverNameDataGridViewTextBoxColumn, iPAddressDataGridViewTextBoxColumn, portDataGridViewTextBoxColumn, widthDataGridViewTextBoxColumn, heigthDataGridViewTextBoxColumn });
            grid.DataSource = serverModelBindingSource;
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(3, 19);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(606, 419);
            grid.TabIndex = 0;
            grid.CellMouseDoubleClick += grid_CellMouseDoubleClick;
            grid.KeyDown += dataGridView1_KeyDown;
            // 
            // serverNameDataGridViewTextBoxColumn
            // 
            serverNameDataGridViewTextBoxColumn.DataPropertyName = "ServerName";
            serverNameDataGridViewTextBoxColumn.HeaderText = "이름";
            serverNameDataGridViewTextBoxColumn.Name = "serverNameDataGridViewTextBoxColumn";
            serverNameDataGridViewTextBoxColumn.ReadOnly = true;
            serverNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // iPAddressDataGridViewTextBoxColumn
            // 
            iPAddressDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            iPAddressDataGridViewTextBoxColumn.DataPropertyName = "IPAddress";
            iPAddressDataGridViewTextBoxColumn.HeaderText = "주소";
            iPAddressDataGridViewTextBoxColumn.Name = "iPAddressDataGridViewTextBoxColumn";
            iPAddressDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // portDataGridViewTextBoxColumn
            // 
            portDataGridViewTextBoxColumn.DataPropertyName = "Port";
            portDataGridViewTextBoxColumn.HeaderText = "포트";
            portDataGridViewTextBoxColumn.Name = "portDataGridViewTextBoxColumn";
            portDataGridViewTextBoxColumn.ReadOnly = true;
            portDataGridViewTextBoxColumn.Width = 60;
            // 
            // widthDataGridViewTextBoxColumn
            // 
            widthDataGridViewTextBoxColumn.DataPropertyName = "Width";
            widthDataGridViewTextBoxColumn.HeaderText = "가로크기";
            widthDataGridViewTextBoxColumn.Name = "widthDataGridViewTextBoxColumn";
            widthDataGridViewTextBoxColumn.ReadOnly = true;
            widthDataGridViewTextBoxColumn.Width = 80;
            // 
            // heigthDataGridViewTextBoxColumn
            // 
            heigthDataGridViewTextBoxColumn.DataPropertyName = "Heigth";
            heigthDataGridViewTextBoxColumn.HeaderText = "세로크기";
            heigthDataGridViewTextBoxColumn.Name = "heigthDataGridViewTextBoxColumn";
            heigthDataGridViewTextBoxColumn.ReadOnly = true;
            heigthDataGridViewTextBoxColumn.Width = 80;
            // 
            // serverModelBindingSource
            // 
            serverModelBindingSource.DataSource = typeof(ServerModel);
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 461);
            Controls.Add(panel3);
            Controls.Add(panel2);
            KeyPreview = true;
            MinimumSize = new Size(1000, 500);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BH Remote Server Maker";
            panel2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)serverModelBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private GroupBox groupBox1;
        private Button btnSave;
        private Label label3;
        private Label label4;
        private Label label2;
        private TextBox txtPort;
        private TextBox txtHeight;
        private TextBox txtWidth;
        private Label label1;
        private TextBox txtName;
        private Panel panel3;
        private DataGridView grid;
        private Label label6;
        private TextBox txtAddress;
        private DataGridViewTextBoxColumn serverNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iPAddressDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn portDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn widthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn heigthDataGridViewTextBoxColumn;
        private BindingSource serverModelBindingSource;
        private GroupBox groupBox2;
        private Button btnLoad;
        private Button btnClear;
    }
}
