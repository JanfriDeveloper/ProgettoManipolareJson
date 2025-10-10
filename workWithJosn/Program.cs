using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq; // Necessario per JObject, JToken, JArray
using System.Data.SQLite;
using System.Data;
using System.Globalization;
using System.Collections;

namespace workWithJosn
{
    class Program
    {
        static void Main(string[] args)

        {
            const string nomeFolder = "document"; // <--- NOME DELLA SOTTOCARTELLE nel progetto
            // 1. Definisci il nome del file JSON
            const string nomeFile = "primanota_da_dynamicws.json";

            // Determina la directory base dell'applicazione in esecuzione (es. bin/Debug/net8.0)
            string baseDirectory = AppContext.BaseDirectory;

            // Costruisce il percorso completo: [baseDirectory]/[nomeFolder]/[nomeFile]
            string jsonFilePath = Path.Combine(baseDirectory, nomeFolder, nomeFile);

            // Verifica se il file esiste
            if (!File.Exists(jsonFilePath))
            {
                Console.WriteLine($"ERRORE: File JSON non trovato al percorso atteso:");
                Console.WriteLine($"  Percorso cercato: {jsonFilePath}");
                Console.WriteLine("\nVerifica di aver impostato la proprietà 'Copia nella directory di output'");
                Console.WriteLine("del file 'primanota_da_dynamicws.json' su 'Copia se più recente' o 'Copia sempre'.");
                Console.ReadKey();
                return;
            }

            try
            {
                // 2. Leggi tutto il contenuto del file JSON come stringa
                string jsonContent = File.ReadAllText(jsonFilePath);

                // 3. Trasforma la stringa JSON in un oggetto JObject dinamico
                // Questo è il punto in cui il file viene convertito in un oggetto JSON navigabile.
                JObject rootObject = JObject.Parse(jsonContent);

                // 4. Analisi e accesso dinamico ai dati per il Debug
                Console.WriteLine("Caricamento JSON in JObject completato con successo!");
                Console.WriteLine("---------------------------------------------");

                // --- Esempio di accesso dinamico con JObject ---
            
                
                // Accesso a una proprietà di primo livello
                string jobName = rootObject["job"]?.ToString();
                Console.WriteLine($"Job caricato: {jobName}");
                // Accesso a una proprietà nidificata e gestione dell'Array
                JToken itemsToken = rootObject["data"]?["items"];
                

                JArray itemsArray = itemsToken as JArray;

                if (itemsArray != null && itemsArray.Count > 0)
                {
                    Console.WriteLine($"Numero di nel Josn trovate: {itemsArray.Count}");
                    try
                    {
                        // 1. CREA un'istanza (oggetto) della classe DatabaseHelper.
                        DatabaseHelper dbHelper = new DatabaseHelper(@"C:\Temp\TESTPROJECT\DataService.db");

                        // 2. Apriamo la connessione
                        using (SQLiteConnection dbConnection = dbHelper.GetOpenConnection())
                        {
                            if (dbConnection != null)
                            {
                                Console.WriteLine("Database pronto per le query.");
                                // ----------------------------------------------------
                                // Esempio di utilizzo del nuovo metodo
                                // ----------------------------------------------------
                                string strSql = "SELECT * FROM tbTrasformerJson where id_service = 10005";

                                DataTable tbTrasformerJson = dbHelper.ExecuteQueryAndGetTable(strSql);

                                if (tbTrasformerJson != null)
                                {
                                    // Qui puoi mettere un breakpoint per ispezionare il contenuto di 'tabellaRiferimento'
                                    Console.WriteLine($"\n--- Contenuto Tabella tbTrasformerJson ({tbTrasformerJson.Rows.Count} righe) ---");

                                    // Esempio di iterazione sui dati letti
                                    foreach (DataRow row in tbTrasformerJson.Rows)
                                    {
                                        // L'accesso ai dati è per nome colonna o indice
                                        string chiave_nome = row["chiave_nome"].ToString();
                                        string idKeyPadre = row["id"].ToString();
                                        Console.WriteLine($"chiave_nome Trovato: {chiave_nome}");
                                        bool isArrayA = JsonHelper.IsFinalElementAnArray(rootObject, chiave_nome);
                                        if (isArrayA)
                                        {
                                            // Chiama il metodo statico aggiornato
                                            List<JToken> arrayResults = JsonHelper.ExtractArrayValueFromPath(rootObject, chiave_nome);
                                            if (arrayResults != null)
                                            {
                                                foreach (JToken elementChiaveNome in arrayResults)
                                                {

                                                    string value = elementChiaveNome.ToString();
                                                    Console.WriteLine("element :\n " + value + "\n ");
                                                    string strSqlRules = @"SELECT * FROM tbTrasformerJsonRules where id_chiave_padre = " + idKeyPadre
                                                        + " Order By Progressivo ";
                                                    Console.WriteLine("strSqlRules :\n " + strSqlRules + "\n ");
                                                    DataTable tbTrasformerJsonRules = dbHelper.ExecuteQueryAndGetTable(strSqlRules);

                                                    if (tbTrasformerJsonRules != null)
                                                    {
                                                        // Qui puoi mettere un breakpoint per ispezionare il contenuto di 'tabellaRiferimento'
                                                        Console.WriteLine($"\n--- Contenuto Tabella tbTrasformerJsonRules ({tbTrasformerJsonRules.Rows.Count} righe) ---");

                                                        // Esempio di iterazione sui dati letti
                                                        foreach (DataRow rowRule in tbTrasformerJsonRules.Rows)
                                                        {
                                                            string pathChiaveCorrelata = rowRule["chiave_correlata"].ToString();
                                                            string pathChiaveCondizione = rowRule["condizione_chiave"].ToString();
                                                            string condizioneOperatore = rowRule["condizione_operatore"].ToString();
                                                            string condizioneValore = rowRule["condizione_valore"].ToString();
                                                            Console.WriteLine($"condizioneValore: {condizioneValore?.ToString()} ");
                                                            string azione = rowRule["azione"].ToString();
                                                            foreach (JToken detailElement in elementChiaveNome)
                                                            {
                                                                // Usa il Metodo 2 per estrarre le chiavi correlate da questo singolo dettaglio
                                                                Console.WriteLine($"datareg: {detailElement.SelectToken("datareg")?.Value<string>()}");
                                                                JToken objChiaveCondizione = JsonHelper.ExtractCorrelatedValue(detailElement, pathChiaveCondizione);
                                                                string valIntoObjChiaveCondizione = objChiaveCondizione?.ToString();
                                                                Console.WriteLine($"valIntoObjChiaveCondizione: {valIntoObjChiaveCondizione} ");
                                                                Console.WriteLine($"objChiaveCondizione: {objChiaveCondizione?.ToString()} ");
                                                                JToken objChiaveCorrelata = JsonHelper.ExtractCorrelatedValue(detailElement, pathChiaveCorrelata);
                                                                Console.WriteLine($"objChiaveCorrelata: {objChiaveCorrelata?.ToString()} ");
                                                                /*
                                                                // Esempio con confronto numerico
                                                                bool result1 = EseguiConfrontoLogico(10, 5, ">"); // True

                                                                // Esempio con confronto di uguaglianza
                                                                bool result2 = EseguiConfrontoLogico("test", "test", "="); // True

                                                                // Esempio con LIKE
                                                                bool result3 = EseguiConfrontoLogico("Pippo", "ipp", "LIKE"); // True

                                                                // Esempio con IN (condizioneValore è una lista)
                                                                var listaValori = new List<int> { 5, 10, 15 };
                                                                bool result4 = EseguiConfrontoLogico(10, listaValori, "IN"); // True

                                                                // Esempio con BETWEEN (condizioneValore è un array)
                                                                var intervallo = new object[] { 10, 20 };
                                                                bool result5 = EseguiConfrontoLogico(15, intervallo, "BETWEEN"); // True
                                                                */
                                                                var intervalloCondizione = JObject.Parse("{}");
                                                                JArray intervalloJson = null; // Dichiarazione all'esterno dello switch
                                                                bool resultCondizione = false;
                                                                switch (condizioneOperatore)
                                                                {
                                                                    case "BETWEEN":
                                                                    case "NOT BETWEEN":
                                                                        // 1. Parsa la stringa condizioneValore in un JArray.
                                                                        try
                                                                        {
                                                                            intervalloJson = JArray.Parse(condizioneValore);
                                                                        }
                                                                        catch (Newtonsoft.Json.JsonReaderException)
                                                                        {
                                                                            Console.WriteLine($"ERRORE: Il valore di confronto per '{condizioneOperatore}' non è un array JSON valido: {condizioneValore}");
                                                                            resultCondizione = false;
                                                                            break;
                                                                        }

                                                                        // 2. Converte il JArray in un array di oggetti C# (IList) richiesto dal metodo helper.
                                                                        object[] intervalloCondizioneArray = intervalloJson.Select(t => t.ToObject<object>()).ToArray();

                                                                        // 3. Esegui il confronto con l'array di oggetti C#
                                                                        resultCondizione = EseguiConfrontoLogico(valIntoObjChiaveCondizione, intervalloCondizioneArray, condizioneOperatore);
                                                                        break;

                                                                    default:
                                                                        resultCondizione = EseguiConfrontoLogico(valIntoObjChiaveCondizione, condizioneValore, condizioneOperatore); // True
                                                                        break;
                                                                }
                                                                Console.WriteLine($"resultCondizione: {resultCondizione.ToString()} \n");
                                                                if (resultCondizione) 
                                                                {
                                                                    switch (azione) 
                                                                    {
                                                                        case "NULL":
                                                                            objChiaveCorrelata.Replace(JValue.CreateNull());
                                                                            break;
                                                                        case "DELETE":
                                                                            // Azione DELETE: Rimuove l'intera proprietà (chiave:valore)
                                                                            if (objChiaveCorrelata != null)
                                                                            {
                                                                                // JToken.Parent è la JProperty che rappresenta la coppia "chiave": valore
                                                                                JToken propertyToDelete = objChiaveCorrelata.Parent;

                                                                                if (propertyToDelete != null)
                                                                                {
                                                                                    // Chiama Remove() sulla JProperty. Questo rimuove l'intera coppia dal JObject padre.
                                                                                    propertyToDelete.Remove();
                                                                                }
                                                                            }
                                                                            break;
                                                                        default:
                                                                            break;

                                                                    }
                                                                }
                                                                Console.WriteLine("detailElement :\n " + detailElement.ToString() + "\n ");  
                                                            }
                                                        }
                                                        Console.WriteLine("element :\n " + elementChiaveNome.ToString() + "\n ");
                                                    }
                                                }
                                                Console.WriteLine("rootObject :\n " + rootObject.ToString() + "\n ");
                                                
                                            }
                                        }
                                        else
                                        {
                                            // CASO 2: L'ELEMENTO CHIAVE_NOME NON È UN ARRAY (Singolo Elemento/Valore)

                                            // 1. Estrai il JToken di destinazione (il singolo oggetto/valore da elaborare)
                                            // Se la chiave è vuota, si presume che l'elaborazione avvenga su rootObject stesso.
                                            JToken singleElement = string.IsNullOrEmpty(chiave_nome)
                                                ? rootObject
                                                : rootObject.SelectToken(chiave_nome);

                                            if (singleElement == null)
                                            {
                                                Console.WriteLine($"AVVISO: La chiave '{chiave_nome}' non è stata trovata come singolo elemento.");
                                                continue; // Passa alla prossima riga della tabella
                                            }

                                            Console.WriteLine("singleElement :\n " + singleElement.ToString() + "\n ");

                                            string strSqlRules = @"SELECT * FROM tbTrasformerJsonRules where id_chiave_padre = " + idKeyPadre
                                                + " Order By Progressivo ";
                                            Console.WriteLine("strSqlRules :\n " + strSqlRules + "\n ");
                                            DataTable tbTrasformerJsonRules = dbHelper.ExecuteQueryAndGetTable(strSqlRules);

                                            if (tbTrasformerJsonRules != null)
                                            {
                                                Console.WriteLine($"\n--- Contenuto Tabella tbTrasformerJsonRules ({tbTrasformerJsonRules.Rows.Count} righe) ---");

                                                foreach (DataRow rowRule in tbTrasformerJsonRules.Rows)
                                                {
                                                    string pathChiaveCorrelata = rowRule["chiave_correlata"].ToString();
                                                    string pathChiaveCondizione = rowRule["condizione_chiave"].ToString();
                                                    string condizioneOperatore = rowRule["condizione_operatore"].ToString();
                                                    string condizioneValore = rowRule["condizione_valore"].ToString();
                                                    Console.WriteLine($"condizioneValore: {condizioneValore?.ToString()} ");
                                                    string azione = rowRule["azione"].ToString();

                                                    // Per il singolo elemento, usiamo singleElement come "arrayElement"
                                                    // NB: JsonHelper.ExtractCorrelatedValue utilizza SelectToken internamente
                                                    JToken objChiaveCondizione = JsonHelper.ExtractCorrelatedValue(singleElement, pathChiaveCondizione);
                                                    string valIntoObjChiaveCondizione = objChiaveCondizione?.ToString();
                                                    Console.WriteLine($"valIntoObjChiaveCondizione: {valIntoObjChiaveCondizione} ");

                                                    JToken objChiaveCorrelata = JsonHelper.ExtractCorrelatedValue(singleElement, pathChiaveCorrelata);
                                                    Console.WriteLine($"objChiaveCorrelata: {objChiaveCorrelata?.ToString()} ");

                                                    JArray intervalloJson = null;
                                                    bool resultCondizione = false;

                                                    switch (condizioneOperatore)
                                                    {
                                                        case "BETWEEN":
                                                        case "NOT BETWEEN":
                                                            try
                                                            {
                                                                intervalloJson = JArray.Parse(condizioneValore);
                                                            }
                                                            catch (Newtonsoft.Json.JsonReaderException)
                                                            {
                                                                Console.WriteLine($"ERRORE: Il valore di confronto per '{condizioneOperatore}' non è un array JSON valido: {condizioneValore}");
                                                                resultCondizione = false;
                                                                break;
                                                            }

                                                            object[] intervalloCondizioneArray = intervalloJson.Select(t => t.ToObject<object>()).ToArray();
                                                            resultCondizione = EseguiConfrontoLogico(valIntoObjChiaveCondizione, intervalloCondizioneArray, condizioneOperatore);
                                                            break;

                                                        default:
                                                            resultCondizione = EseguiConfrontoLogico(valIntoObjChiaveCondizione, condizioneValore, condizioneOperatore);
                                                            break;
                                                    }

                                                    Console.WriteLine($"resultCondizione: {resultCondizione.ToString()} \n");

                                                    if (resultCondizione)
                                                    {
                                                        switch (azione)
                                                        {
                                                            case "NULL":
                                                                if (objChiaveCorrelata != null)
                                                                {
                                                                    // Sostituzione del valore con JSON null
                                                                    objChiaveCorrelata.Replace(JValue.CreateNull());
                                                                }
                                                                break;
                                                            case "DELETE":
                                                                if (objChiaveCorrelata != null)
                                                                {
                                                                    // Risale al genitore (JProperty) e lo rimuove
                                                                    JToken propertyToDelete = objChiaveCorrelata.Parent;

                                                                    if (propertyToDelete != null)
                                                                    {
                                                                        propertyToDelete.Remove();
                                                                    }
                                                                }
                                                                break;
                                                            default:
                                                                break;
                                                        }
                                                    }
                                                    Console.WriteLine("singleElement dopo modifica :\n " + singleElement.ToString() + "\n ");
                                                }
                                                Console.WriteLine("rootObject :\n " + rootObject.ToString() + "\n ");
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Connessione fallita.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Nota: L'errore che stai vedendo ("inizializzatore di tipo") viene catturato qui.
                        Console.WriteLine($"ERRORE durante l'inizializzazione del DB: {ex.Message}");
                        // Aggiungi questo per vedere i dettagli dell'errore interno (INNER EXCEPTION)
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine($"Dettaglio interno: {ex.InnerException.Message}");
                        }
                    }
                }
                // **IMPORTANTE PER IL DEBUG:**
                // Imposta un breakpoint sulla riga qui sotto per poter ispezionare 
                // l'oggetto 'rootObject' e navigare l'intera struttura JSON in modo dinamico
                // nella finestra 'Variabili locali' di Visual Studio.
                Console.WriteLine("Debug pronto. Ispeziona 'rootObject' per vedere il contenuto JSON.");
            }
            catch (JsonReaderException ex)
            {
                Console.WriteLine($"ERRORE: Il file non è un JSON valido. Dettaglio: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Si è verificato un ERRORE inaspettato: {ex.Message}");
            }

            Console.WriteLine("\nPremere un tasto per terminare il programma...");
            Console.ReadKey();
        }

        /// <summary>
        /// Esegue una valutazione logica tra due valori in base a un operatore specificato in formato stringa.
        /// </summary>
        /// <param name="valIntoObjChiaveCondizione">Il valore di sinistra (ad esempio, il valore di una proprietà).</param>
        /// <param name="condizioneValore">Il valore di destra o i valori di confronto (può essere un singolo valore, una lista o un intervallo).</param>
        /// <param name="operatoreCondizione">L'operatore logico (ad esempio, "=", "<>", ">", "LIKE", "IN", ecc.).</param>
        /// <returns>True se la condizione è soddisfatta, False altrimenti.</returns>
        public static bool EseguiConfrontoLogico(object valIntoObjChiaveCondizione, object condizioneValore, string operatoreCondizione)
        {
            // Pulizia dell'operatore per evitare problemi di spazio/maiuscole
            string op = operatoreCondizione.Trim().ToUpperInvariant();

            // Conversione dei tipi per un confronto coerente se entrambi i valori non sono null
            // Si assume che per gli operatori relazionali (<, >, >=, <=) i tipi siano comparabili (ad esempio, entrambi numerici o entrambi DateTime)
            if (valIntoObjChiaveCondizione != null && condizioneValore != null)
            {
                var leftType = valIntoObjChiaveCondizione.GetType();
                var rightType = condizioneValore.GetType();

                // Tenta di convertire un valore se sono tipi primitivi e diversi (es. int vs long)
                // Una logica più sofisticata potrebbe essere necessaria per conversioni esplicite complesse
                if (leftType != rightType && leftType.IsPrimitive && rightType.IsPrimitive)
                {
                    try
                    {
                        condizioneValore = Convert.ChangeType(condizioneValore, leftType);
                    }
                    catch (InvalidCastException)
                    {
                        // Ignora o gestisce l'errore di conversione se i tipi non sono compatibili
                    }
                    catch (FormatException)
                    {
                        // Ignora o gestisce l'errore se la stringa non è un numero
                    }
                }
            }

            switch (op)
            {
                // --- Operatori di Uguaglianza / Disuguaglianza ---
                case "=":
                    return Equals(valIntoObjChiaveCondizione, condizioneValore);
                case "<>": // Corrisponde a != in C#
                    return !Equals(valIntoObjChiaveCondizione, condizioneValore);

                // --- Operatori Nullità ---
                case "IS NULL":
                    return valIntoObjChiaveCondizione == null;
                case "IS NOT NULL":
                    return valIntoObjChiaveCondizione != null;

                // --- Operatori Relazionali (<, >, <=, >=) ---
                case ">":
                case "<":
                case ">=":
                case "<=":
                    return EseguiConfrontoRelazionale(valIntoObjChiaveCondizione, condizioneValore, op);

                // --- Operatori Stringa ---
                case "LIKE":
                    return valIntoObjChiaveCondizione is string s && condizioneValore is string pattern &&
                           s.IndexOf(pattern.Replace("%", ""), StringComparison.OrdinalIgnoreCase) >= 0; // Semplice implementazione di 'contains'
                case "NOT LIKE":
                    return !(valIntoObjChiaveCondizione is string sNot && condizioneValore is string patternNot &&
                           sNot.IndexOf(patternNot.Replace("%", ""), StringComparison.OrdinalIgnoreCase) >= 0);

                // --- Operatori di Inclusione ---
                case "IN":
                    return (condizioneValore is IEnumerable enumerable) &&
                           enumerable.Cast<object>().Contains(valIntoObjChiaveCondizione);
                case "NOT IN":
                    return !((condizioneValore is IEnumerable enumerableNot) &&
                             enumerableNot.Cast<object>().Contains(valIntoObjChiaveCondizione));

                // --- Operatori di Intervallo ---
                case "BETWEEN":
                case "NOT BETWEEN":
                    return EseguiConfrontoBetween(valIntoObjChiaveCondizione, condizioneValore, op);

                default:
                    throw new ArgumentException($"Operatore non supportato: {operatoreCondizione}");
            }
        }

        /// <summary>
        /// Metodo helper per gestire i confronti relazionali con IComparable.
        /// </summary>
        private static bool EseguiConfrontoRelazionale(object left, object right, string op)
        {
            if (left == null || right == null)
                return false; // I confronti relazionali (>, <, etc.) non sono validi con null

            // Tenta il cast a IComparable (necessario per >, <, etc.)
            if (left is IComparable comparableLeft)
            {
                try
                {
                    // Confronta gli oggetti (restituisce <0 se 'left' è minore di 'right', 0 se uguali, >0 se 'left' è maggiore)
                    int comparisonResult = comparableLeft.CompareTo(right);

                    // Uso dell'istruzione switch tradizionale (compatibile con C# 7.3)
                    switch (op)
                    {
                        case ">":
                            return comparisonResult > 0;
                        case "<":
                            return comparisonResult < 0;
                        case ">=":
                            return comparisonResult >= 0;
                        case "<=":
                            return comparisonResult <= 0;
                        default:
                            return false;
                    }
                }
                catch (ArgumentException)
                {
                    // Gestisce il caso in cui i tipi non sono compatibili per il confronto (es. int vs string)
                    throw new InvalidOperationException($"Impossibile confrontare i tipi di {left} e {right}.");
                }
            }

            // Se l'oggetto di sinistra non implementa IComparable, non è possibile eseguire il confronto relazionale
            throw new InvalidOperationException($"Il tipo {left.GetType()} non supporta l'operatore relazionale '{op}'.");
        }

        /// <summary>
        /// Metodo helper per gestire gli operatori BETWEEN / NOT BETWEEN.
        /// Si aspetta che il valore di 'condizioneValore' sia un array o una lista di due elementi.
        /// </summary>
        private static bool EseguiConfrontoBetween(object left, object right, string op)
        {
            if (left == null || right == null || !(right is IList rangeValues) || rangeValues.Count != 2)
            {
                throw new ArgumentException($"L'operatore '{op}' richiede un intervallo (una lista o un array di 2 elementi) come valore di confronto.");
            }

            object min = rangeValues[0];
            object max = rangeValues[1];

            // Esegue due confronti relazionali: (left >= min) AND (left <= max)
            bool isBetween = EseguiConfrontoRelazionale(left, min, ">=") &&
                             EseguiConfrontoRelazionale(left, max, "<=");

            return op == "BETWEEN" ? isBetween : !isBetween;
        }
    }
}