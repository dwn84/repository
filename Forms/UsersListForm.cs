using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp6.Services;
using WinFormsApp6.Models;

namespace WinFormsApp6.Forms
{
    public partial class UsersListForm : Form
    {
        private readonly UserService _userService;
        public UsersListForm(UserService userService)
        {
            InitializeComponent();
            _userService = userService;
            LoadUsersAsync();
        }
        private async void LoadUsersAsync()
        {
            var users = await _userService.GetAllUsersAsync();
            lstUsers0.Items.Clear();
            foreach (var user in users)
            {
                var item = new ListViewItem(user.Id.ToString());
                item.SubItems.Add(user.Name);
                item.SubItems.Add(user.Email);
                lstUsers.Items.Add(item);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            var newUser = new User();
            var detailsForm = new UserDetailsForm(_userService, newUser);
            if (detailsForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsersAsync(); // Recargar la lista si se agregó un usuario
            }
        }

        private async void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItems.Count > 0)
            {
                var selectedItem = lstUsers.SelectedItems[0];
                int userId = int.Parse(selectedItem.Text);
                var user = await _userService.GetUserByIdAsync(userId);

                var detailsForm = new UserDetailsForm(_userService, user);
                if (detailsForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsersAsync(); // Recargar la lista si se actualizó algo
                }
            }
            else
            {
                MessageBox.Show("Selecciona un usuario para ver sus detalles.");
            }
        }
    }
}
