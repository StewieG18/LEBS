
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class StudentControl : UserControl
    {

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Dock = DockStyle.Fill;

            Label title = new Label();
            title.Text = "Student Management";
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 41, 59);
            title.Location = new Point(25, 20);
            title.AutoSize = true;

            Label subtitle = new Label();
            subtitle.Text = "Manage and maintain registered student records";
            subtitle.Font = new Font("Segoe UI", 9F);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(28, 65);
            subtitle.AutoSize = true;

            TextBox txtSearch = new TextBox();
            txtSearch.Location = new Point(28, 115);
            txtSearch.Size = new Size(500, 30);
            txtSearch.Font = new Font("Segoe UI", 10F);

            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Location = new Point(540, 112);
            btnSearch.Size = new Size(100, 35);
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;

            Label infoTitle = new Label();
            infoTitle.Text = "Student Information";
            infoTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            infoTitle.Location = new Point(28, 175);
            infoTitle.AutoSize = true;

            string[] labels =
            {
                "Student ID", "First Name", "Last Name",
                "Middle Name", "Course / Program",
                "Year Level", "Section",
                "Contact Number", "Email Address"
            };

            TextBox[] fields = new TextBox[labels.Length];

            for (int i = 0; i < labels.Length; i++)
            {
                int x = 28 + (i % 3) * 300;
                int y = 215 + (i / 3) * 75;

                Label lbl = new Label();
                lbl.Text = labels[i];
                lbl.Location = new Point(x, y);
                lbl.AutoSize = true;

                fields[i] = new TextBox();
                fields[i].Location = new Point(x, y + 23);
                fields[i].Size = new Size(260, 27);

                this.Controls.Add(lbl);
                this.Controls.Add(fields[i]);
            }

            Button btnAdd = CreateButton("Add", 28, 450, Color.FromArgb(22, 163, 74));
            Button btnUpdate = CreateButton("Update", 140, 450, Color.FromArgb(37, 99, 235));
            Button btnDelete = CreateButton("Delete", 252, 450, Color.FromArgb(220, 38, 38));
            Button btnClear = CreateButton("Clear", 364, 450, Color.FromArgb(100, 116, 139));

            Label recordsTitle = new Label();
            recordsTitle.Text = "Registered Students";
            recordsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            recordsTitle.Location = new Point(28, 510);
            recordsTitle.AutoSize = true;

            DataGridView dgv = new DataGridView();
            dgv.Location = new Point(28, 550);
            dgv.Size = new Size(900, 250);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                         AnchorStyles.Right | AnchorStyles.Bottom;
            dgv.BackgroundColor = Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;

            string[] columns =
            {
                "Student ID", "First Name", "Last Name",
                "Middle Name", "Course", "Year Level",
                "Section", "Contact", "Email"
            };

            foreach (string column in columns)
            {
                dgv.Columns.Add(column, column);
            }

            this.Controls.Add(title);
            this.Controls.Add(subtitle);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(infoTitle);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClear);
            this.Controls.Add(recordsTitle);
            this.Controls.Add(dgv);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(100, 38);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            return button;
        }
    }
}
