using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using Shihahmedova3.ModelEF;

ModelEF.ModelEF model = new ModelEF.ModelEF();

private void StartLoadData()
{
    model.Users.Load();
    role_NameComboBox.DataSource = model.Roles.ToList();
    usersBindingSource.DataSource = model.Users.Local.ToBindingList();
}
private void SaveData()
{
    try
    {
        Validate();
        usersBindingSource.EndEdit();
        usersBindingSource.ResetBindings(true);
        model.SaveChanges();
    }
    catch (Exception ex)

    { 
       MessageBox.Show(ex.Message);
       StartLoadData();
    }
}

namespace Shihahmedova3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            role_NameComboBox.SelectedIndex = 0;
        }

        private void bindingNavigatorMoveNextItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }
        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartLoadData();
        }
        private void SaveData()
        {
            try
            {
                Validate();
                usersBindingSource.EndEdit();
                usersBindingsource.ResetBindings(true);
                model.SaveChanges();
            }
            catch (Exception ex)
            { 
                MessageBox Show(ex-Message);
                StartLoadData();
            }
        }
    }
}
