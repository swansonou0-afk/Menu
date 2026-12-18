using System;
using System.Windows.Forms;

namespace Menu
{
    public partial class Form1 : Form
    {
        private int formindex = 0;

        public Form1()
        {
            InitializeComponent();
            formindex = 0;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formindex = this.MdiChildren.Length;
            Form ChildForm = new Form();                                  // шинээр форм үүсгэх
            ChildForm.Name = "Child" + (formindex + 1).ToString();        // формын нэр
            ChildForm.Text = "Child" + (formindex + 1).ToString();        // формын гарчиг
            ChildForm.MdiParent = this;                                   // эцэг цонх
            TextBox txtBox = new TextBox();                               // текст бичих талбар
            txtBox.Dock = DockStyle.Fill;                                 // форм дүүргэнэ
            txtBox.Multiline = true;                                      // олон мөр
            ChildForm.Controls.Add(txtBox);                               // хүү формд нэмэх
            ChildForm.Show();                                             // харуулах
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void arrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }
    }
}