namespace MalyhinMerkulovDay2
{
    partial class BookForm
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
            this.RdctBtn = new System.Windows.Forms.Button();
            this.dataGridViewBook = new System.Windows.Forms.DataGridView();
            this.orderDate = new System.Windows.Forms.TextBox();
            this.deliveryDate = new System.Windows.Forms.TextBox();
            this.comboBoxPoint = new System.Windows.Forms.ComboBox();
            this.comboBoxUser = new System.Windows.Forms.ComboBox();
            this.Code = new System.Windows.Forms.TextBox();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.comboBoxProduct = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBook)).BeginInit();
            this.SuspendLayout();
            // 
            // RdctBtn
            // 
            this.RdctBtn.Location = new System.Drawing.Point(645, 234);
            this.RdctBtn.Name = "RdctBtn";
            this.RdctBtn.Size = new System.Drawing.Size(92, 23);
            this.RdctBtn.TabIndex = 100;
            this.RdctBtn.Text = "Редактировать";
            this.RdctBtn.UseVisualStyleBackColor = true;
            this.RdctBtn.Click += new System.EventHandler(this.RdctBtn_Click);
            // 
            // dataGridViewBook
            // 
            this.dataGridViewBook.AllowUserToAddRows = false;
            this.dataGridViewBook.AllowUserToDeleteRows = false;
            this.dataGridViewBook.AllowUserToResizeRows = false;
            this.dataGridViewBook.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBook.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBook.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewBook.Name = "dataGridViewBook";
            this.dataGridViewBook.ReadOnly = true;
            this.dataGridViewBook.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dataGridViewBook.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBook.Size = new System.Drawing.Size(546, 347);
            this.dataGridViewBook.TabIndex = 92;
            this.dataGridViewBook.Click += new System.EventHandler(this.dataGridViewBook_Click);
            // 
            // orderDate
            // 
            this.orderDate.Location = new System.Drawing.Point(594, 48);
            this.orderDate.Name = "orderDate";
            this.orderDate.Size = new System.Drawing.Size(194, 20);
            this.orderDate.TabIndex = 104;
            // 
            // deliveryDate
            // 
            this.deliveryDate.Location = new System.Drawing.Point(594, 74);
            this.deliveryDate.Name = "deliveryDate";
            this.deliveryDate.Size = new System.Drawing.Size(194, 20);
            this.deliveryDate.TabIndex = 105;
            // 
            // comboBoxPoint
            // 
            this.comboBoxPoint.FormattingEnabled = true;
            this.comboBoxPoint.Location = new System.Drawing.Point(594, 100);
            this.comboBoxPoint.Name = "comboBoxPoint";
            this.comboBoxPoint.Size = new System.Drawing.Size(194, 21);
            this.comboBoxPoint.TabIndex = 106;
            // 
            // comboBoxUser
            // 
            this.comboBoxUser.FormattingEnabled = true;
            this.comboBoxUser.Location = new System.Drawing.Point(594, 127);
            this.comboBoxUser.Name = "comboBoxUser";
            this.comboBoxUser.Size = new System.Drawing.Size(194, 21);
            this.comboBoxUser.TabIndex = 107;
            // 
            // Code
            // 
            this.Code.Location = new System.Drawing.Point(594, 154);
            this.Code.Name = "Code";
            this.Code.Size = new System.Drawing.Size(194, 20);
            this.Code.TabIndex = 108;
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(594, 180);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(194, 21);
            this.comboBoxStatus.TabIndex = 109;
            // 
            // comboBoxProduct
            // 
            this.comboBoxProduct.FormattingEnabled = true;
            this.comboBoxProduct.Location = new System.Drawing.Point(594, 207);
            this.comboBoxProduct.Name = "comboBoxProduct";
            this.comboBoxProduct.Size = new System.Drawing.Size(194, 21);
            this.comboBoxProduct.TabIndex = 110;
            this.comboBoxProduct.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
            // 
            // BookForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 425);
            this.Controls.Add(this.comboBoxProduct);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.Code);
            this.Controls.Add(this.comboBoxUser);
            this.Controls.Add(this.comboBoxPoint);
            this.Controls.Add(this.deliveryDate);
            this.Controls.Add(this.orderDate);
            this.Controls.Add(this.RdctBtn);
            this.Controls.Add(this.dataGridViewBook);
            this.Name = "BookForm";
            this.Text = "BookForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBook)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button RdctBtn;
        private System.Windows.Forms.DataGridView dataGridViewBook;
        private System.Windows.Forms.TextBox orderDate;
        private System.Windows.Forms.TextBox deliveryDate;
        private System.Windows.Forms.ComboBox comboBoxPoint;
        private System.Windows.Forms.ComboBox comboBoxUser;
        private System.Windows.Forms.TextBox Code;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.ComboBox comboBoxProduct;
    }
}