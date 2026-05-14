using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace SmartTranslator
{
    public class DatabaseHelper
    {
        private string dbPath = "Filename=translation_cache.db";

        public void InitializeDatabase()
        {
            using (var db = new SqliteConnection(dbPath))
            {
                db.Open();
                // جدول لحفظ الصفحات المترجمة
                string tableCommand = "CREATE TABLE IF NOT EXISTS Translations (" +
                    "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "PageNumber INTEGER, " +
                    "OriginalText TEXT, " +
                    "TranslatedText TEXT)";

                var createTable = new SqliteCommand(tableCommand, db);
                createTable.ExecuteNonQuery();
            }
        }

        public void SaveTranslation(int pageNum, string original, string translated)
        {
            using (var db = new SqliteConnection(dbPath))
            {
                db.Open();
                var insertCommand = new SqliteCommand(
                    "INSERT INTO Translations (PageNumber, OriginalText, TranslatedText) VALUES (@page, @orig, @trans)", db);
                insertCommand.Parameters.AddWithValue("@page", pageNum);
                insertCommand.Parameters.AddWithValue("@orig", original);
                insertCommand.Parameters.AddWithValue("@trans", translated);
                insertCommand.ExecuteNonQuery();
            }
        }
    }
}
