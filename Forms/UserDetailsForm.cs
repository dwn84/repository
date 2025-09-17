using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp6.Models;
using WinFormsApp6.Services;

namespace WinFormsApp6.Forms
{
    public partial class UserDetailsForm : Form
    {
        private readonly UserService _userService;
        private readonly WinFormsApp6.Models.User _user;
        public UserDetailsForm(UserService userService, WinFormsApp6.Models.User user)
        {
            InitializeComponent();
            _userService = userService;
            _user = user;

            // Cargar datos del usuario en los controles
            txtId.Text = user.Id.ToString();
            txtName.Text = user.Name;
            txtEmail.Text = user.Email;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            _user.Name = txtName.Text;
            _user.Email = txtEmail.Text;

            try
            {
                if (_user.Id > 0)
                {
                    await _userService.UpdateUserAsync(_user);
                    MessageBox.Show("Usuario actualizado correctamente.");
                }
                else
                {
                    await _userService.AddUserAsync(_user);
                    MessageBox.Show("Usuario agregado correctamente.");
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el usuario: {ex.Message}");
            }

        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_user.Id > 0)
            {
                var result = MessageBox.Show("¿Estás seguro de que deseas eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await _userService.DeleteUserAsync(_user.Id);
                        MessageBox.Show("Usuario eliminado correctamente.");
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar el usuario: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("No se puede eliminar un usuario que no ha sido guardado.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
