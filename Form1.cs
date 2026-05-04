using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BLOCO_DE_NOTAS
{
    public partial class Form1 : Form
    {

        private bool isSavd = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void NewFile(bool saveFile)
        {
            if (saveFile == true)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, this.richTextBox1.Text);
                    this.Text = sfd.FileName;
                }
            }

            this.richTextBox1.Clear();
            this.Text = "sem título";
            isSavd = false;
        }

        private void SaleFile()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, this.richTextBox1.Text);
                this.Text = sfd.FileName;
            }

            isSavd = true;
        }


        private void openFile()
        {

            OpenFileDialog sfd = new OpenFileDialog();
            if(sfd.ShowDialog()==DialogResult.OK &&  string.IsNullOrEmpty(this.richTextBox1.Text))
            {
                this.richTextBox1.Text = File.ReadAllText(sfd.FileName);
                this.Text = sfd.FileName;
            }

            isSavd = false;
        }

        private void nOVOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result= MessageBox.Show("Deseja salvar aquivo?","Sair do programa",MessageBoxButtons.YesNoCancel);
            if (result == DialogResult.Yes && ! string.IsNullOrEmpty(this.richTextBox1.Text))
            {
                NewFile(true);
            }

            else if(result==DialogResult.No)
            {
                NewFile(false);
            }
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {

            openFile();
        }

        private void salavarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaleFile();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isSavd == true)
            {
                this.Close();
            }
            else
            {
                SaleFile();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "sem título";
        }

        private void fonteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();

            if (fd.ShowDialog() == DialogResult.OK) 
            
            {
                this.richTextBox1.Font = fd.Font;
            }

        }
    }
}
