using System.Drawing;
using System.Windows.Forms;

namespace AlgoQuest.WinForms
{
    public class VictoryDialogForm : Form
    {
        public VictoryDialogForm(string heading, string bodyText, bool showGoToCodeButton)
        {
            Text = "Победа!";
            ClientSize = new Size(520, 310);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 11f);

            var header = new Panel { Location = Point.Empty, Size = new Size(520, 82), BackColor = UiStyle.Success };
            var lblHeading = new Label
            {
                Text = heading,
                Location = new Point(20, 14),
                Size = new Size(480, 54),
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblHeading);

            var lblBody = new Label
            {
                Text = bodyText,
                Location = new Point(28, 98),
                Size = new Size(464, 130),
                Font = new Font("Segoe UI", 13f),
                ForeColor = UiStyle.TextDark,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(header);
            Controls.Add(lblBody);

            if (showGoToCodeButton)
            {
                var btnCode = UiStyle.MakeBtn("Перейти к коду (C#) →", new Point(28, 244), new Size(255, 46), UiStyle.Primary, Color.White);
                btnCode.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                btnCode.Click += (s, e) => { DialogResult = DialogResult.Yes; Close(); };

                var btnMenu = UiStyle.MakeBtn("В главное меню", new Point(298, 244), new Size(194, 46), UiStyle.Neutral, UiStyle.TextDark);
                btnMenu.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                btnMenu.Click += (s, e) => { DialogResult = DialogResult.No; Close(); };

                AcceptButton = btnCode;
                CancelButton = btnMenu;
                Controls.Add(btnCode);
                Controls.Add(btnMenu);
            }
            else
            {
                var btnOk = UiStyle.MakeBtn("Отлично!", new Point(150, 244), new Size(220, 46), UiStyle.Success, Color.White);
                btnOk.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
                btnOk.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

                AcceptButton = btnOk;
                Controls.Add(btnOk);
            }
        }
    }
}
