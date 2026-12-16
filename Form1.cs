using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NotesApp
{
    public class Form1 : Form
    {
        private readonly Database _db = new Database();
        private List<Note> _currentNotes = new List<Note>();
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblClock = null!;
        private System.Windows.Forms.Timer clockTimer = null!;

        private DataGridView dgvNotes = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbCategoryFilter = null!;
        private ComboBox cmbTagFilter = null!;
        private CheckBox chkPinnedOnly = null!;
        private CheckBox chkTrash = null!;
        private RichTextBox rtbPreview = null!;

        public Form1()
        {
            Text = "Дневник заметок";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            BuildUi();
            LoadFilters();
            LoadNotes();
        }

        private void BuildUi()
        {
            // Верхняя панель кнопок
            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(5)
            };

            var btnNew = new Button { Text = "Новая", Width = 90, Height = 34 };
            btnNew.Click += (s, e) => CreateNote();

            var btnEdit = new Button { Text = "Редактировать", Width = 120, Height = 34 };
            btnEdit.Click += (s, e) => EditSelectedNote();

            var btnPin = new Button { Text = "Закрепить/Открепить", Width = 160, Height = 34 };
            btnPin.Click += (s, e) => TogglePin();

            var btnTrash = new Button { Text = "В корзину / Восстановить", Width = 190, Height = 34 };
            btnTrash.Click += (s, e) => ToggleTrash();

            var btnDelete = new Button { Text = "Удалить навсегда", Width = 130, Height = 34 };
            btnDelete.Click += (s, e) => DeletePermanently();

            var btnEmptyTrash = new Button { Text = "Очистить корзину", Width = 140, Height = 34 };
            btnEmptyTrash.Click += (s, e) => EmptyTrash();

            topPanel.Controls.AddRange(new Control[]
            {
                btnNew, btnEdit, btnPin, btnTrash, btnDelete, btnEmptyTrash
            });

            // Левая панель фильтров
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            var lblCat = new Label { Text = "Категория:", Top = 10, Left = 5, Width = 200 };
            cmbCategoryFilter = new ComboBox
            {
                Top = 32,
                Left = 5,
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategoryFilter.SelectedIndexChanged += (s, e) => LoadNotes();

            var btnAddCat = new Button { Text = "+ Категория", Top = 62, Left = 5, Width = 95, Height = 28 };
            btnAddCat.Click += (s, e) => AddCategory();

            var btnDelCat = new Button { Text = "Удалить", Top = 62, Left = 105, Width = 100, Height = 28 };
            btnDelCat.Click += (s, e) => DeleteCategory();

            var lblTag = new Label { Text = "Тег:", Top = 100, Left = 5, Width = 200 };
            cmbTagFilter = new ComboBox
            {
                Top = 122,
                Left = 5,
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTagFilter.SelectedIndexChanged += (s, e) => LoadNotes();

            var btnAddTag = new Button { Text = "+ Тег", Top = 152, Left = 5, Width = 95, Height = 28 };
            btnAddTag.Click += (s, e) => AddTag();

            var btnDelTag = new Button { Text = "Удалить", Top = 152, Left = 105, Width = 100, Height = 28 };
            btnDelTag.Click += (s, e) => DeleteTag();

            chkPinnedOnly = new CheckBox { Text = "Только закреплённые", Top = 195, Left = 5, Width = 200 };
            chkPinnedOnly.CheckedChanged += (s, e) => LoadNotes();

            chkTrash = new CheckBox { Text = "Корзина", Top = 225, Left = 5, Width = 200 };
            chkTrash.CheckedChanged += (s, e) => LoadNotes();

            var lblSearch = new Label { Text = "Поиск:", Top = 265, Left = 5, Width = 200 };
            txtSearch = new TextBox { Top = 287, Left = 5, Width = 200 };
            txtSearch.TextChanged += (s, e) => LoadNotes();

            leftPanel.Controls.AddRange(new Control[]
            {
                lblCat, cmbCategoryFilter, btnAddCat, btnDelCat,
                lblTag, cmbTagFilter, btnAddTag, btnDelTag,
                chkPinnedOnly, chkTrash, lblSearch, txtSearch
            });

            // Правая часть: таблица + предпросмотр
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 380
            };

            dgvNotes = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Visible = false });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Заголовок", FillWeight = 30 });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Категория", FillWeight = 20 });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tags", HeaderText = "Теги", FillWeight = 25 });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Pinned", HeaderText = "Закреп.", FillWeight = 10 });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Updated", HeaderText = "Изменено", FillWeight = 15 });

            dgvNotes.SelectionChanged += (s, e) => UpdatePreview();
            dgvNotes.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditSelectedNote();
            };

            rtbPreview = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White
            };

            split.Panel1.Controls.Add(dgvNotes);
            split.Panel2.Controls.Add(rtbPreview);

            Controls.Add(split);
            Controls.Add(leftPanel);
            Controls.Add(topPanel);

            statusStrip = new StatusStrip();
            lblClock = new ToolStripStatusLabel("Системное время (Windows API): ...");
            statusStrip.Items.Add(lblClock);
            Controls.Add(statusStrip);

            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = "Системное время (Windows API): " +
                                WindowsApiTime.GetSystemDateTime().ToString("dd.MM.yyyy HH:mm:ss");
            };
            clockTimer.Start();
        }

        private void LoadFilters()
        {
            try
            {
                var cats = _db.GetCategories();
                cats.Insert(0, new Category { Id = 0, Name = "(Все категории)" });
                cmbCategoryFilter.DataSource = cats;

                var tags = _db.GetTags();
                tags.Insert(0, new Tag { Id = 0, Name = "(Все теги)" });
                cmbTagFilter.DataSource = tags;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotes()
        {
            if (cmbCategoryFilter.SelectedItem == null || cmbTagFilter.SelectedItem == null)
                return;

            try
            {
                int? catId = ((Category)cmbCategoryFilter.SelectedItem).Id == 0
                    ? (int?)null : ((Category)cmbCategoryFilter.SelectedItem).Id;

                int? tagId = ((Tag)cmbTagFilter.SelectedItem).Id == 0
                    ? (int?)null : ((Tag)cmbTagFilter.SelectedItem).Id;

                _currentNotes = _db.GetNotes(
                    txtSearch.Text,
                    catId,
                    tagId,
                    chkPinnedOnly.Checked,
                    chkTrash.Checked);

                dgvNotes.Rows.Clear();
                foreach (var n in _currentNotes)
                {
                    string tagsStr = string.Join(", ", n.Tags.Select(t => t.Name));
                    dgvNotes.Rows.Add(
                        n.Id,
                        n.IsPinned ? "📌 " + n.Title : n.Title,
                        n.CategoryName,
                        tagsStr,
                        n.IsPinned ? "Да" : "",
                        n.UpdatedAt.ToString("dd.MM.yyyy HH:mm"));
                }

                UpdatePreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заметок:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Note? GetSelectedNote()
        {
            if (dgvNotes.SelectedRows.Count == 0) return null;
            int id = Convert.ToInt32(dgvNotes.SelectedRows[0].Cells["Id"].Value);
            return _currentNotes.FirstOrDefault(n => n.Id == id);
        }

        private void UpdatePreview()
        {
            var note = GetSelectedNote();
            if (note == null)
            {
                rtbPreview.Text = "";
                return;
            }

            string tags = string.Join(", ", note.Tags.Select(t => t.Name));
            rtbPreview.Text =
                $"Заголовок: {note.Title}\r\n" +
                $"Категория: {(string.IsNullOrEmpty(note.CategoryName) ? "(без категории)" : note.CategoryName)}\r\n" +
                $"Теги: {(string.IsNullOrEmpty(tags) ? "(нет)" : tags)}\r\n" +
                $"Создано: {note.CreatedAt:dd.MM.yyyy HH:mm} | Изменено: {note.UpdatedAt:dd.MM.yyyy HH:mm}\r\n" +
                new string('-', 50) + "\r\n" +
                note.Content;
        }

        private void CreateNote()
        {
            if (chkTrash.Checked)
            {
                MessageBox.Show("Нельзя создавать заметку, находясь в корзине.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new NoteEditForm(_db);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _db.AddNote(form.ResultNote, form.ResultTagIds);
                    LoadNotes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
                }
            }
        }

        private void EditSelectedNote()
        {
            var note = GetSelectedNote();
            if (note == null) return;

            var fullNote = _db.GetNoteById(note.Id);
            if (fullNote == null) return;

            using var form = new NoteEditForm(_db, fullNote);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _db.UpdateNote(form.ResultNote, form.ResultTagIds);
                    LoadNotes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка обновления:\n" + ex.Message);
                }
            }
        }

        private void TogglePin()
        {
            var note = GetSelectedNote();
            if (note == null) return;
            try
            {
                _db.SetPinned(note.Id, !note.IsPinned);
                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message);
            }
        }

        private void ToggleTrash()
        {
            var note = GetSelectedNote();
            if (note == null) return;
            try
            {
                _db.SetDeleted(note.Id, !note.IsDeleted);
                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message);
            }
        }

        private void DeletePermanently()
        {
            var note = GetSelectedNote();
            if (note == null) return;

            if (!note.IsDeleted)
            {
                MessageBox.Show("Сначала переместите заметку в корзину.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Удалить заметку навсегда?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _db.DeletePermanently(note.Id);
                    LoadNotes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка:\n" + ex.Message);
                }
            }
        }

        private void EmptyTrash()
        {
            if (!chkTrash.Checked)
            {
                MessageBox.Show("Включите фильтр «Корзина», чтобы очистить её.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Удалить все заметки из корзины навсегда?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    _db.EmptyTrash();
                    LoadNotes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка:\n" + ex.Message);
                }
            }
        }

        private void AddCategory()
        {
            string? name = Prompt("Введите название категории:", "Новая категория");
            if (string.IsNullOrWhiteSpace(name)) return;
            try
            {
                _db.AddCategory(name);
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка (возможно, категория уже есть):\n" + ex.Message);
            }
        }

        private void DeleteCategory()
        {
            if (cmbCategoryFilter.SelectedItem is not Category cat || cat.Id == 0) return;
            if (MessageBox.Show($"Удалить категорию «{cat.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _db.DeleteCategory(cat.Id);
                    LoadFilters();
                    LoadNotes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка:\n" + ex.Message);
                }
            }
        }

        private void AddTag()
        {
            string? name = Prompt("Введите название тега:", "Новый тег");
            if (string.IsNullOrWhiteSpace(name)) return;
            try
            {
                _db.AddTag(name);
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка (возможно, тег уже есть):\n" + ex.Message);
            }
        }

        private void DeleteTag()
        {
            if (cmbTagFilter.SelectedItem is not Tag tag || tag.Id == 0) return;
            if (MessageBox.Show($"Удалить тег «{tag.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _db.DeleteTag(tag.Id);
                    LoadFilters();
                    LoadNotes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка:\n" + ex.Message);
                }
            }
        }

        // Простое окно ввода текста (без Microsoft.VisualBasic)
        private static string? Prompt(string label, string title)
        {
            using var f = new Form
            {
                Text = title,
                Size = new Size(350, 160),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = label, Left = 10, Top = 15, Width = 300 };
            var tb = new TextBox { Left = 10, Top = 40, Width = 310 };
            var ok = new Button { Text = "OK", Left = 150, Top = 80, Width = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Отмена", Left = 240, Top = 80, Width = 80, DialogResult = DialogResult.Cancel };

            f.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
            f.AcceptButton = ok;
            f.CancelButton = cancel;

            return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }
    }
}