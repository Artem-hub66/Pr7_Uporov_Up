using Microsoft.VisualBasic.ApplicationServices;
using Pr7_Uporov_Up.Models;
using User = Pr7_Uporov_Up.Models.User;


namespace Pr7_Uporov_Up
{
    public partial class FormScoter : Form
    {
        public User CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }
        public FormScoter()
        {
            InitializeComponent();

            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "colInfo";
            colInfo.FillWeight = 60;
            colInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvScoter.Columns.AddRange(
            [
                colInfo
            ]);

            CurrentUser = user;
            IsGuest = guest;

            lblUserName.Text = IsGuest ? "Гость" : CurrentUser.UserName;

            LoadTovars();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
