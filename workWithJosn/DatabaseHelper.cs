using System;
using System.IO;
using System.Data;
// Uso la libreria System.Data.SQLite
using System.Data.SQLite;

namespace workWithJosn
{
    public class DatabaseHelper
    {
        private readonly string ConnectionString;
        /// <summary>
        /// COSTRUTTORE: Accetta il percorso fisico completo del file SQLite.
        /// </summary>
        /// <param name="dbFilePath">Il percorso completo del file del database (es. C:\temp\prima_nota.db)</param>
        public DatabaseHelper(string dbFilePath)
        {
            // NON è più necessario usare SQLitePCL.Batteries_V2.Init()

            if (string.IsNullOrWhiteSpace(dbFilePath))
            {
                throw new ArgumentException("Il percorso del file DB non può essere vuoto.", nameof(dbFilePath));
            }
            /*
            // Assicura che la directory esista (ad esempio C:\temp)
            string directoryPath = Path.GetDirectoryName(dbFilePath);
            if (!Directory.Exists(directoryPath))
            {
                try
                {
                    Directory.CreateDirectory(directoryPath);
                }
                catch (Exception ex)
                {
                    throw new IOException($"Impossibile creare la directory '{directoryPath}'. Controllare i permessi.", ex);
                }
            }
            */
            // PASSO AGGIUNTO: Se il file non esiste, lo crea. 
            // Cruciale per System.Data.SQLite.
            if (!File.Exists(dbFilePath))
            {
                //SQLiteConnection.CreateFile(dbFilePath);
                //Console.WriteLine($"File DB creato in: {dbFilePath}");
                throw new IOException($"databse {dbFilePath}. non trovato.");
            }

            //Console.WriteLine($"Database SQLite caricato da: {dbFilePath}");
            
            // Usa SQLiteConnectionStringBuilder di System.Data.SQLite
            var connectionBuilder = new SQLiteConnectionStringBuilder
            {
                DataSource = dbFilePath,
                Version = 3 // Versione comune di SQLite
            };
            this.ConnectionString = connectionBuilder.ToString();

            //EnsureTablesExist();
        }

        /// <summary>
        /// Crea e apre una connessione al database SQLite.
        /// </summary>
        public SQLiteConnection GetOpenConnection()
        {
            // La variabile è ora di tipo SQLiteConnection
            SQLiteConnection connection = new SQLiteConnection(this.ConnectionString);

            try
            {
                connection.Open();
                Console.WriteLine("Connessione a SQLite stabilita con successo.");
                return connection;
            }
            catch (SQLiteException ex) // Cattura l'eccezione specifica di System.Data.SQLite
            {
                Console.WriteLine($"ERRORE SQLite: Impossibile connettersi o aprire il file: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRORE generico: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Metodo per assicurare che le due tabelle di riferimento esistano nel database.
        /// </summary>
        private void EnsureTablesExist()
        {
            using (SQLiteConnection connection = new SQLiteConnection(this.ConnectionString))
            {
                try
                {
                    connection.Open();

                    using (SQLiteCommand command = connection.CreateCommand()) // Usa SQLiteCommand
                    {
                        // Query Esempio per le due tabelle
                        command.CommandText = @"CREATE TABLE IF NOT EXISTS CgTabella1 (ID INTEGER PRIMARY KEY, Codice TEXT);";
                        command.ExecuteNonQuery();
                        command.CommandText = @"CREATE TABLE IF NOT EXISTS CgTabella2 (ID INTEGER PRIMARY KEY, Valore NUMERIC);";
                        command.ExecuteNonQuery();
                        Console.WriteLine("Verifica/Creazione delle due tabelle SQLite completata.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ATTENZIONE: Errore durante la creazione delle tabelle: {ex.Message}");
                }
            }
        }
        /// <summary>
        /// Esegue una query SQL SELECT e restituisce i risultati in un oggetto DataTable.
        /// </summary>
        /// <param name="sqlQuery">La stringa SQL da eseguire (es. "SELECT * FROM CgTabella1").</param>
        /// <returns>Un oggetto DataTable contenente i records letti, o null in caso di errore.</returns>
        public DataTable ExecuteQueryAndGetTable(string sqlQuery)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
            {
                Console.WriteLine("La query SQL non può essere vuota.");
                return null;
            }

            DataTable dataTable = new DataTable();

            // Usiamo un blocco 'using' per garantire che connessione e comando vengano chiusi
            using (SQLiteConnection connection = new SQLiteConnection(this.ConnectionString))
            {
                try
                {
                    connection.Open();

                    using (SQLiteCommand command = new SQLiteCommand(sqlQuery, connection))
                    {
                        // L'SQLiteDataAdapter è il componente perfetto per riempire un DataTable
                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            // Riempi il DataTable con i risultati della query
                            adapter.Fill(dataTable);
                        }
                    }
                    Console.WriteLine($"Query eseguita con successo. Trovati {dataTable.Rows.Count} records.");
                    return dataTable;
                }
                catch (SQLiteException ex)
                {
                    Console.WriteLine($"ERRORE SQL durante l'esecuzione della query '{sqlQuery}': {ex.Message}");
                    return null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERRORE generico durante la lettura del DB: {ex.Message}");
                    return null;
                }
            }
        }
    }
}