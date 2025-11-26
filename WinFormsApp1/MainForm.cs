using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        private bool sidebarExpand;
        private bool NoteCollapse;
        private bool settingsCollapse = true;

        private User currentUser;
        private FlowLayoutPanel NotesContainer;

        public MainForm(User user)
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            currentUser = user;

            NotesContainer = new FlowLayoutPanel
            {
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = HomePanel.BackColor
            };

            HomePanel.Controls.Add(NotesContainer);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("User data not found. Please login again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            button6.Text = $"Welcome {currentUser.Username}";
            LoadCategories(currentUser.UserID);
            AdjustNotesContainerPosition();
            LoadUserNotes();
        }



        private void AdjustNotesContainerPosition()
        {

            int bottomY = Math.Max(SearchTXT.Bottom, cmbCategory.Bottom);

            NotesContainer.Location = new Point(0, bottomY + 20);
            NotesContainer.Size = new Size(HomePanel.Width, HomePanel.Height - (bottomY + 20));

            NotesContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            if (!HomePanel.Controls.Contains(NotesContainer))
                HomePanel.Controls.Add(NotesContainer);
            NotesContainer.BringToFront();
        }

        private void LoadCategories(int userId)
        {
            using (var context = new DigitalNoteManagerContext())
            {
                // شيل الفلترة الخاصة بالـ userId
                var categories = context.Categories
                    .Select(c => new { c.CategoryID, c.CategoryName })
                    .ToList();

                categories.Insert(0, new { CategoryID = 0, CategoryName = "All" });

                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = 0;
            }
        }



        private void LoadUserNotes(int? categoryId = null)
        {
            NotesContainer.Controls.Clear();

            using (var context = new DigitalNoteManagerContext())
            {
                var notesQuery = context.Notes.Where(n => n.UserID == currentUser.UserID);

                // فلترة حسب الكاتيجوري لو مش "All"
                if (categoryId.HasValue && categoryId.Value != 0)
                    notesQuery = notesQuery.Where(n => n.CategoryID == categoryId.Value);

                var notesList = notesQuery
                    .Select(n => new
                    {
                        n.NoteID,
                        n.Title,
                        n.Content,
                        Category = n.Category.CategoryName,
                        n.CreationDate,
                        n.ReminderDate
                    }).ToList();

                foreach (var note in notesList)
                {
                    NotesContainer.Controls.Add(CreateNoteCard(
                        note.NoteID,
                        note.Title,
                        note.Content,
                        note.Category,
                        note.CreationDate,
                        note.ReminderDate
                    ));
                }
            }
        }

        private Panel CreateNoteCard(int noteId, string title, string content, string category, DateTime created, DateTime? reminder)
        {
            Panel card = new Panel
            {
                Width = 420,
                Height = 210,
                Margin = new Padding(10),
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            card.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics,
                    card.ClientRectangle,
                    Color.LightGray, 2, ButtonBorderStyle.Solid,
                    Color.LightGray, 2, ButtonBorderStyle.Solid,
                    Color.Gainsboro, 2, ButtonBorderStyle.Solid,
                    Color.Gainsboro, 2, ButtonBorderStyle.Solid);
            };

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 35
            };

            Button btnDelete = new Button
            {
                Text = "Delete",
                Tag = noteId,
                Height = 28,
                Width = 70,
                BackColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += DeleteBtn_Click;

            Button btnEdit = new Button
            {
                Text = "Edit",
                Tag = noteId,
                Height = 28,
                Width = 70,
                BackColor = Color.FromArgb(52, 152, 219),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += EditBtn_Click;

            buttonsPanel.Controls.Add(btnDelete);
            buttonsPanel.Controls.Add(btnEdit);

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Height = 28,
                Dock = DockStyle.Top
            };

            RichTextBox rtbContent = new RichTextBox
            {
                Dock = DockStyle.Top,
                Height = 60,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            try { rtbContent.Rtf = content; }
            catch { rtbContent.Text = content; rtbContent.Font = new Font("Segoe UI", 10); }

            Label lblInfo = new Label
            {
                Text = $"{category}\nCreated: {created:dd/MM/yyyy}\nReminder: {(reminder.HasValue ? reminder.Value.ToString("dd/MM/yyyy") : "-")}",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Height = 70,
                Dock = DockStyle.Top
            };

            card.Controls.Add(lblInfo);
            card.Controls.Add(rtbContent);
            card.Controls.Add(lblTitle);
            card.Controls.Add(buttonsPanel);

            return card;
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            int noteId = (int)((Button)sender).Tag;
            if (MessageBox.Show("Are you sure you want to delete this note?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var context = new DigitalNoteManagerContext())
                {
                    var note = context.Notes.Find(noteId);
                    if (note != null) context.Notes.Remove(note);
                    context.SaveChanges();
                }
                LoadUserNotes();
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            int noteId = (int)((Button)sender).Tag;
            HomePanel.Controls.Clear();

            AddNoteForm editForm = new AddNoteForm(currentUser, noteId)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            editForm.FormClosed += (s, args) =>
            {
                HomePanel.Controls.Clear();
                HomePanel.Controls.Add(label2);
                HomePanel.Controls.Add(label3);
                HomePanel.Controls.Add(SearchTXT);
                HomePanel.Controls.Add(cmbCategory);
                AdjustNotesContainerPosition();
                LoadUserNotes();
            };
            HomePanel.Controls.Add(editForm);
            editForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HomePanel.Controls.Clear();

            AddNoteForm addNoteForm = new AddNoteForm(currentUser)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            addNoteForm.FormClosed += (s, args) =>
            {
                HomePanel.Controls.Clear();
                HomePanel.Controls.Add(label2);
                HomePanel.Controls.Add(label3);
                HomePanel.Controls.Add(SearchTXT);
                HomePanel.Controls.Add(cmbCategory);
                AdjustNotesContainerPosition();
                LoadUserNotes();
            };
            HomePanel.Controls.Add(addNoteForm);
            addNoteForm.Show();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedValue == null || !(cmbCategory.SelectedValue is int)) return;
            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
            LoadUserNotes(categoryId);
        }

        private void SearchTXT_TextChanged(object sender, EventArgs e)
        {
            string query = SearchTXT.Text.ToLower();
            foreach (Panel card in NotesContainer.Controls)
            {
                RichTextBox rtb = card.Controls.OfType<RichTextBox>().FirstOrDefault();
                card.Visible = rtb != null && rtb.Text.ToLower().Contains(query);
            }
        }

        // Sidebar
        private void dashmenu_Click_1(object sender, EventArgs e) => SidebarTime.Start();
        private void SidebarTime_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand) sidebar.Width -= 15;
            else sidebar.Width += 15;

            if (sidebar.Width <= sidebar.MinimumSize.Width || sidebar.Width >= sidebar.MaximumSize.Width)
            {
                sidebarExpand = !sidebarExpand;
                SidebarTime.Stop();
                button6.Visible = sidebarExpand;
            }
        }

        // Notes collapse
        private void button3_Click(object sender, EventArgs e) => NoteTimer.Start();
        private void NoteTimer_Tick(object sender, EventArgs e)
        {
            if (NoteCollapse) Notecontainer.Height += 15;
            else Notecontainer.Height -= 15;

            if (Notecontainer.Height >= Notecontainer.MaximumSize.Height || Notecontainer.Height <= Notecontainer.MinimumSize.Height)
            {
                NoteCollapse = !NoteCollapse;
                NoteTimer.Stop();
            }
        }

        // Settings collapse
        private void button4_Click(object sender, EventArgs e) => SettingsTimer.Start();
        private void SettingsTimer_Tick(object sender, EventArgs e)
        {
            if (settingsCollapse) SettingsContainer.Height += 15;
            else SettingsContainer.Height -= 15;

            if (SettingsContainer.Height >= SettingsContainer.MaximumSize.Height || SettingsContainer.Height <= SettingsContainer.MinimumSize.Height)
            {
                settingsCollapse = !settingsCollapse;
                SettingsTimer.Stop();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HomePanel.Controls.Clear();
            HomePanel.Controls.Add(label2);
            HomePanel.Controls.Add(label3);
            HomePanel.Controls.Add(SearchTXT);
            HomePanel.Controls.Add(cmbCategory);
            AdjustNotesContainerPosition();
            LoadUserNotes();
        }

        private void FormatBTN_Click(object sender, EventArgs e)
        {
            AddNoteForm addNoteForm = HomePanel.Controls.OfType<AddNoteForm>().FirstOrDefault();
            if (addNoteForm != null)
            {
                using (FormatSettingsForm formatForm = new FormatSettingsForm(addNoteForm.NoteContent))
                {
                    formatForm.ShowDialog(this);
                }
            }
            else
            {
                MessageBox.Show("Please open a note first to format.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
