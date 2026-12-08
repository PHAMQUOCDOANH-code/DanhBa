namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            Thêm = new Button();
            button2 = new Button();
            button3 = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            txtPhone = new TextBox();
            listView1 = new ListView();
            FirstName = new ColumnHeader();
            LastName = new ColumnHeader();
            Phone = new ColumnHeader();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblPhone = new Label();
            SuspendLayout();
            // 
            // Thêm
            // 
            Thêm.Location = new Point(700, 527);
            Thêm.Name = "Thêm";
            Thêm.Size = new Size(112, 34);
            Thêm.TabIndex = 0;
            Thêm.Text = "Thêm";
            Thêm.UseVisualStyleBackColor = true;
            Thêm.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(868, 527);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 1;
            button2.Text = "Sửa";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(1028, 527);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 2;
            button3.Text = "Xóa";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(680, 110);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new Point(790, 106);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new Size(257, 31);
            this.txtFirstName.TabIndex = 4;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(680, 198);
            lblLastName.Name = "lblLastName";
            lblLastName.Text = "Last Name:";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new Point(790, 194);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new Size(257, 31);
            this.txtLastName.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(680, 280);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(790, 276);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(257, 31);
            txtPhone.TabIndex = 6;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { FirstName, LastName, Phone });
            listView1.FullRowSelect = true;
            listView1.HideSelection = false;
            listView1.Location = new Point(137, 106);
            listView1.Name = "listView1";
            listView1.Size = new Size(492, 398);
            listView1.TabIndex = 7;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // FirstName
            // 
            FirstName.Text = "FirstName";
            FirstName.Width = 140;
            // 
            // LastName
            // 
            LastName.Text = "LastName";
            LastName.Width = 140;
            // 
            // Phone
            // 
            Phone.Text = "Phone";
            Phone.Width = 140;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 630);
            Controls.Add(lblPhone);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(listView1);
            Controls.Add(txtPhone);
            Controls.Add(this.txtLastName);
            Controls.Add(this.txtFirstName);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(Thêm);
            Name = "Form1";
            Text = "Quản lý danh bạ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Thêm;
        private Button button2;
        private Button button3;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private ListView listView1;
        private ColumnHeader FirstName;
        private ColumnHeader LastName;
        private ColumnHeader Phone;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblPhone;
    }
}