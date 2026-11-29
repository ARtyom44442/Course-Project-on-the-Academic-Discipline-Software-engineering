using System;
using System.Windows.Forms;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            var storage = new DataStorageService();
            storage.LoadLevels();

            while (true)
            {
                using (var profileForm = new ProfileForm(storage))
                {
                    if (profileForm.ShowDialog() != DialogResult.OK || profileForm.SelectedProfile == null)
                    {
                        break;
                    }

                    UserProfile currentProfile = profileForm.SelectedProfile;
                    using (var mainMenu = new MainMenuForm(storage, currentProfile))
                    {
                        DialogResult menuResult = mainMenu.ShowDialog();
                        if (menuResult != DialogResult.Retry)
                        {
                            break;
                        }
                    }
                }
            }
        }
    }
}
