using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class AddNoteForm : Form
    {
        private User currentUser;
        private int? editingNoteId = null; // تعديل لو فيه قيمة، إضافة لو null

        public RichTextBox NoteContent => ContentTXT;

        public AddNoteForm(User user, int? noteId = null)
        {
            InitializeComponent();
            currentUser = user;
            editingNoteId = noteId;
        }

        private void AddNoteForm_Load(object sender, EventArgs e)
        {
            LoadCategories();

            if (editingNoteId.HasValue)
                LoadNoteForEdit();
            else
            {
                SaveBTN.Text = "Save";
                ReminderDate.Value = DateTime.Now;
            }
        }

        private void LoadCategories()
        {
            using (var context = new DigitalNoteManagerContext())
            {
                var categories = context.Categories
                    .Select(c => new { c.CategoryID, c.CategoryName })
                    .ToList();

                Category.DataSource = categories;
                Category.DisplayMember = "CategoryName";
                Category.ValueMember = "CategoryID";
                Category.SelectedIndex = -1;
            }
        }

        private void LoadNoteForEdit()
        {
            using (var context = new DigitalNoteManagerContext())
            {
                var note = context.Notes
                    .Where(n => n.NoteID == editingNoteId.Value && n.UserID == currentUser.UserID)
                    .Select(n => new { n.Title, n.Content, n.CategoryID, n.ReminderDate })
                    .FirstOrDefault();

                if (note != null)
                {
                    TitleTXT.Text = note.Title;
                    try
                    {
                        ContentTXT.Rtf = note.Content; // حاول تحميل RTF
                    }
                    catch (ArgumentException)
                    {
                        ContentTXT.Text = note.Content; // لو فشل، اعتبره نص عادي
                    }
                    // حفظ التنسيق
                    if (note.CategoryID.HasValue)
                        Category.SelectedValue = note.CategoryID.Value;
                    if (note.ReminderDate.HasValue)
                        ReminderDate.Value = note.ReminderDate.Value;

                    SaveBTN.Text = "Update";
                }
                else
                {
                    MessageBox.Show("Note not found or you don't have permission to edit it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
        }

        private void SaveBTN_Click(object sender, EventArgs e)
        {
            // تحقق من الحقول
            if (string.IsNullOrWhiteSpace(TitleTXT.Text))
            {
                MessageBox.Show("Please enter a title.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Category.SelectedValue == null || !(Category.SelectedValue is int))
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedCategoryId = Convert.ToInt32(Category.SelectedValue);
            DateTime? reminder = ReminderDate.Value;

            using (var context = new DigitalNoteManagerContext())
            {
                string contentToSave;

                // نحاول حفظ المحتوى كنص منسق RTF، وإذا لم يكن RTF صالح، نخزنه كنص عادي
                try
                {
                    contentToSave = ContentTXT.Rtf;
                }
                catch (ArgumentException)
                {
                    contentToSave = ContentTXT.Text;
                }

                if (editingNoteId.HasValue)
                {
                    // تحديث ملاحظة موجودة
                    var note = context.Notes.SingleOrDefault(n => n.NoteID == editingNoteId.Value && n.UserID == currentUser.UserID);
                    if (note == null)
                    {
                        MessageBox.Show("Note not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    note.Title = TitleTXT.Text.Trim();
                    note.Content = contentToSave;
                    note.CategoryID = selectedCategoryId;
                    note.ReminderDate = reminder;

                    context.SaveChanges();
                    MessageBox.Show("Note updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // إنشاء ملاحظة جديدة
                    var newNote = new Note
                    {
                        Title = TitleTXT.Text.Trim(),
                        Content = contentToSave,
                        CategoryID = selectedCategoryId,
                        ReminderDate = reminder,
                        CreationDate = DateTime.Now,
                        UserID = currentUser.UserID
                    };

                    context.Notes.Add(newNote);
                    context.SaveChanges();
                    MessageBox.Show("Note added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CancelBTN_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void DeleteBTN_Click(object sender, EventArgs e)
        {
            TitleTXT.Clear();
            ContentTXT.Clear();
            Category.SelectedIndex = -1;
            ReminderDate.Value = DateTime.Now;
            SaveBTN.Text = "Save";
            MessageBox.Show("All fields have been cleared.", "Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text File|*.rtf|Text File|*.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                    ContentTXT.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                else
                    System.IO.File.WriteAllText(sfd.FileName, ContentTXT.Text);
            }
        }

        private void btnLoadFromFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text File|*.rtf|Text File|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ContentTXT.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                }
                catch
                {
                    ContentTXT.Text = System.IO.File.ReadAllText(ofd.FileName);
                }
            }
        }
    }
}
