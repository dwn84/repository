namespace WinFormsApp6.Forms
{
    partial class UsersListForm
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
            lstUsers0 = new ListBox();
            btnAddUser = new Button();
            btnViewDetails = new Button();
            lstUsers = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            SuspendLayout();
            // 
            // lstUsers0
            // 
            lstUsers0.FormattingEnabled = true;
            lstUsers0.ItemHeight = 15;
            lstUsers0.Location = new Point(60, 51);
            lstUsers0.Name = "lstUsers0";
            lstUsers0.Size = new Size(120, 94);
            lstUsers0.TabIndex = 0;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(72, 178);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(75, 23);
            btnAddUser.TabIndex = 1;
            btnAddUser.Text = "Agregar";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(72, 207);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(75, 23);
            btnViewDetails.TabIndex = 2;
            btnViewDetails.Text = "Detalles";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // lstUsers
            // 
            lstUsers.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            lstUsers.Location = new Point(449, 87);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(121, 97);
            lstUsers.TabIndex = 3;
            lstUsers.UseCompatibleStateImageBehavior = false;
            lstUsers.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ID";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Name";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Email";
            // 
            // UsersListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstUsers);
            Controls.Add(btnViewDetails);
            Controls.Add(btnAddUser);
            Controls.Add(lstUsers0);
            Name = "UsersListForm";
            Text = "UsersListForm";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstUsers0;
        private Button btnAddUser;
        private Button btnViewDetails;
        private ListView lstUsers;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}