using System;
using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class ProfileForm : Form
    {
        private readonly DataStorageService storage;
        private readonly ComboBox cmbProfiles;
        private readonly TextBox txtNewName;
        private bool isSyncing;

        public UserProfile SelectedProfile { get; private set; }

        public ProfileForm(DataStorageService storage)
        {
            this.storage = storage;
            Text = "AlgoQuest — Вход в профиль";
            ClientSize = new Size(440, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            cmbProfiles = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(24, 114), Size = new Size(390, 28) };
            foreach (var p in storage.LoadProfiles()) cmbProfiles.Items.Add(p.PlayerName);

            txtNewName = new TextBox { Location = new Point(24, 184), Size = new Size(390, 28) };

            cmbProfiles.SelectedIndexChanged += (s, e) =>
            {
                if (isSyncing || cmbProfiles.SelectedIndex < 0) return;
                isSyncing = true;
                txtNewName.Clear();
                isSyncing = false;
            };

            txtNewName.TextChanged += (s, e) =>
            {
                if (isSyncing || string.IsNullOrEmpty(txtNewName.Text)) return;
                isSyncing = true;
                cmbProfiles.SelectedIndex = -1;
                isSyncing = false;
            };

            if (cmbProfiles.Items.Count > 0) cmbProfiles.SelectedIndex = 0;
            var btnStart = UiStyle.MakeBtn("Начать обучение", new Point(24, 232), new Size(390, 42), UiStyle.Primary, Color.White);
            btnStart.Click += BtnStart_Click;
            AcceptButton = btnStart;

            Controls.AddRange(new Control[]
            {
                UiStyle.MakeLbl("Тренажер алгоритмов", new Point(24, 18), new Size(390, 32), new Font("Segoe UI", 16f, FontStyle.Bold), UiStyle.Primary),
                UiStyle.MakeLbl("Выберите профиль или введите новое имя:", new Point(24, 52), new Size(390, 24), color: UiStyle.TextMuted),
                UiStyle.MakeLbl("Существующие профили:", new Point(24, 88), new Size(390, 22)),
                cmbProfiles,
                UiStyle.MakeLbl("Или введите новое имя студента:", new Point(24, 158), new Size(390, 22)),
                txtNewName,
                btnStart
            });
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            string name = txtNewName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) && cmbProfiles.SelectedItem != null)
                name = cmbProfiles.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя студента или выберите профиль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedProfile = storage.GetOrCreateProfile(name);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
