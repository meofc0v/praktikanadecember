using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NotesApp
{
    public class NoteEditForm : Form
    {
        private readonly Database _db;
        private readonly Note? _existing;
        private TextBox txtTitle = null!;
        private ComboBox cmbCategory = null!;
        private CheckedListBox clbTags = null!;
        private RichTextBox rtbContent = null!;

        public Note ResultNote { get; private set; } = new Note();
        public List<int> ResultTagIds { get; private set; } = new List<int>();

        public NoteEditForm(Database db, Note? existing = null)
        {
            _db = db;
            _existing = existing;

            Text = existing == null ? "Новая заметка" : "Редактирование заметки";
            Size = new Size(560, 520);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);

            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            var lblTitle = new Label { Text = "Заголовок:", Left = 15, Top = 15, Width = 100 };
            txtTitle = new TextBox { Left = 120, Top = 12, Width = 400 };

            var lblCat = new Label { Text = "Категория:", Left = 15, Top = 50, Width = 100 };
            cmbCategory = new ComboBox
            {
                Left = 120,
                Top = 47,
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblTags = new Label { Text = "Теги:", Left = 15, Top = 85, Width = 100 };
            clbTags = new CheckedListBox { Left = 120, Top = 82, Width = 250, Height = 100, CheckOnClick = true };

            var lblContent = new Label { Text = "Текст:", Left = 15, Top = 195, Width = 100 };
            rtbContent = new RichTextBox { Left = 120, Top = 192, Width = 400, Height = 230 };

            var btnSave = new Button { Text = "Сохранить", Left = 310, Top = 435, Width = 100 };
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button { Text = "Отмена", Left = 420, Top = 435, Width = 100, DialogResult = DialogResult.Cancel };

            Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle, lblCat, cmbCategory, lblTags, clbTags,
                lblContent, rtbContent, btnSave, btnCancel
            });
        }

        private void LoadData()
        {
            var categories = _db.GetCategories();
            categories.Insert(0, new Category { Id = 0, Name = "(Без категории)" });
            cmbCategory.DataSource = categories;

            var allTags = _db.GetTags();
            clbTags.Items.Clear();
            foreach (var t in allTags)
                clbTags.Items.Add(t);

            if (_existing != null)
            {
                txtTitle.Text = _existing.Title;
                rtbContent.Text = _existing.Content;

                if (_existing.CategoryId.HasValue)
                    cmbCategory.SelectedValue = _existing.CategoryId.Value;
                else
                    cmbCategory.SelectedValue = 0;

                var noteTagIds = _existing.Tags.Select(t => t.Id).ToHashSet();
                for (int i = 0; i < clbTags.Items.Count; i++)
                {
                    if (clbTags.Items[i] is Tag tag && noteTagIds.Contains(tag.Id))
                        clbTags.SetItemChecked(i, true);
                }
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите заголовок заметки!", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedCatId = ((Category)cmbCategory.SelectedItem!).Id;

            ResultNote = new Note
            {
                Id = _existing?.Id ?? 0,
                Title = txtTitle.Text.Trim(),
                Content = rtbContent.Text,
                CategoryId = selectedCatId == 0 ? (int?)null : selectedCatId
            };

            ResultTagIds = new List<int>();
            foreach (var item in clbTags.CheckedItems)
            {
                if (item is Tag tag)
                    ResultTagIds.Add(tag.Id);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}