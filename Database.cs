using System;
using System.Collections.Generic;
using Npgsql;

namespace NotesApp
{
    public class Database
    {
        private readonly string _connStr =
            "Host=localhost;Port=5432;Database=notes_diary;Username=postgres;Password=Admin";

        private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connStr);

        // ---------- КАТЕГОРИИ ----------
        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name FROM categories ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Category { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public void AddCategory(string name)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO categories(name) VALUES (@n)", conn);
            cmd.Parameters.AddWithValue("@n", name.Trim());
            cmd.ExecuteNonQuery();
        }

        public void DeleteCategory(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM categories WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ---------- ТЕГИ ----------
        public List<Tag> GetTags()
        {
            var list = new List<Tag>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name FROM tags ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Tag { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public void AddTag(string name)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO tags(name) VALUES (@n)", conn);
            cmd.Parameters.AddWithValue("@n", name.Trim());
            cmd.ExecuteNonQuery();
        }

        public void DeleteTag(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM tags WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ---------- ЗАМЕТКИ ----------
        public List<Note> GetNotes(string search, int? categoryId, int? tagId, bool onlyPinned, bool inTrash)
        {
            var result = new List<Note>();
            using var conn = GetConnection();
            conn.Open();

            string sql = @"
                SELECT n.id, n.title, n.content, n.category_id, COALESCE(c.name, ''),
                       n.is_pinned, n.is_deleted, n.created_at, n.updated_at
                FROM notes n
                LEFT JOIN categories c ON n.category_id = c.id
                WHERE n.is_deleted = @del";

            if (onlyPinned) sql += " AND n.is_pinned = TRUE";
            if (categoryId.HasValue) sql += " AND n.category_id = @cat";
            if (tagId.HasValue) sql += " AND EXISTS (SELECT 1 FROM note_tags nt WHERE nt.note_id = n.id AND nt.tag_id = @tag)";
            if (!string.IsNullOrWhiteSpace(search)) sql += " AND (n.title ILIKE @s OR n.content ILIKE @s)";
            sql += " ORDER BY n.is_pinned DESC, n.updated_at DESC";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@del", inTrash);
            if (categoryId.HasValue) cmd.Parameters.AddWithValue("@cat", categoryId.Value);
            if (tagId.HasValue) cmd.Parameters.AddWithValue("@tag", tagId.Value);
            if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@s", "%" + search.Trim() + "%");

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var note = new Note
                {
                    Id = r.GetInt32(0),
                    Title = r.GetString(1),
                    Content = r.GetString(2),
                    CategoryId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                    CategoryName = r.GetString(4),
                    IsPinned = r.GetBoolean(5),
                    IsDeleted = r.GetBoolean(6),
                    CreatedAt = r.GetDateTime(7),
                    UpdatedAt = r.GetDateTime(8)
                };
                result.Add(note);
            }

            foreach (var note in result)
                note.Tags = GetTagsForNote(note.Id);

            return result;
        }

        private List<Tag> GetTagsForNote(int noteId)
        {
            var tags = new List<Tag>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT t.id, t.name
                FROM tags t
                JOIN note_tags nt ON nt.tag_id = t.id
                WHERE nt.note_id = @id
                ORDER BY t.name", conn);
            cmd.Parameters.AddWithValue("@id", noteId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                tags.Add(new Tag { Id = r.GetInt32(0), Name = r.GetString(1) });
            return tags;
        }

        public Note? GetNoteById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT n.id, n.title, n.content, n.category_id, COALESCE(c.name, ''),
                       n.is_pinned, n.is_deleted, n.created_at, n.updated_at
                FROM notes n
                LEFT JOIN categories c ON n.category_id = c.id
                WHERE n.id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            Note? note = null;
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    note = new Note
                    {
                        Id = r.GetInt32(0),
                        Title = r.GetString(1),
                        Content = r.GetString(2),
                        CategoryId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                        CategoryName = r.GetString(4),
                        IsPinned = r.GetBoolean(5),
                        IsDeleted = r.GetBoolean(6),
                        CreatedAt = r.GetDateTime(7),
                        UpdatedAt = r.GetDateTime(8)
                    };
                }
            }

            if (note != null)
                note.Tags = GetTagsForNote(note.Id);

            return note;
        }

        public void AddNote(Note note, List<int> tagIds)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            DateTime now = WindowsApiTime.GetSystemDateTime();

            using (var cmd = new NpgsqlCommand(@"
        INSERT INTO notes(title, content, category_id, created_at, updated_at)
        VALUES (@t, @c, @cat, @now, @now) RETURNING id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@t", note.Title);
                cmd.Parameters.AddWithValue("@c", note.Content);
                cmd.Parameters.AddWithValue("@cat", (object?)note.CategoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@now", now);
                note.Id = (int)cmd.ExecuteScalar()!;
            }

            foreach (int tagId in tagIds)
            {
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO note_tags(note_id, tag_id) VALUES (@n, @t)", conn, tx);
                cmd.Parameters.AddWithValue("@n", note.Id);
                cmd.Parameters.AddWithValue("@t", tagId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public void UpdateNote(Note note, List<int> tagIds)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            DateTime now = WindowsApiTime.GetSystemDateTime();

            using (var cmd = new NpgsqlCommand(@"
        UPDATE notes
        SET title = @t, content = @c, category_id = @cat, updated_at = @now
        WHERE id = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@t", note.Title);
                cmd.Parameters.AddWithValue("@c", note.Content);
                cmd.Parameters.AddWithValue("@cat", (object?)note.CategoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@now", now);
                cmd.Parameters.AddWithValue("@id", note.Id);
                cmd.ExecuteNonQuery();
            }

            using (var del = new NpgsqlCommand("DELETE FROM note_tags WHERE note_id = @id", conn, tx))
            {
                del.Parameters.AddWithValue("@id", note.Id);
                del.ExecuteNonQuery();
            }

            foreach (int tagId in tagIds)
            {
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO note_tags(note_id, tag_id) VALUES (@n, @t)", conn, tx);
                cmd.Parameters.AddWithValue("@n", note.Id);
                cmd.Parameters.AddWithValue("@t", tagId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public void SetPinned(int id, bool pinned)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE notes SET is_pinned = @p WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@p", pinned);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void SetDeleted(int id, bool deleted)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE notes SET is_deleted = @d WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@d", deleted);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeletePermanently(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM notes WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void EmptyTrash()
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM notes WHERE is_deleted = TRUE", conn);
            cmd.ExecuteNonQuery();
        }
    }
}
