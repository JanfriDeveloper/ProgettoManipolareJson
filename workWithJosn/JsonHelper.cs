using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace workWithJosn
{
    public static class JsonHelper
    {
        /// <summary>
        /// Naviga un percorso JSON, escludendo l'ultima chiave.
        /// Gli indicatori di array '[]' vengono rimossi durante la navigazione.
        /// </summary>
        private static JToken NavigateToToken(JObject rootObject, string path)
        {
            JToken currentToken = rootObject;

            // Pulizia: Rimuovi gli indicatori array '[]' e gli spazi per la navigazione
            string pathForNavigation = path.Replace("[]", "").Replace(" ", "");
            string[] parts = pathForNavigation.Split('.');

            foreach (string part in parts)
            {
                if (string.IsNullOrEmpty(part)) continue;

                // Se incontriamo un JArray (come "items"), navighiamo nel primo elemento per esaminare la struttura interna.
                if (currentToken.Type == JTokenType.Array)
                {
                    JArray array = (JArray)currentToken;
                    if (array.Count == 0) return null; // Non possiamo navigare oltre
                    currentToken = array[0];
                }

                // Se siamo su un JObject, cerchiamo la proprietà
                if (currentToken.Type == JTokenType.Object)
                {
                    currentToken = currentToken[part];
                }
                else
                {
                    return null;
                }

                if (currentToken == null) return null;
            }

            return currentToken;
        }

        /// <summary>
        /// Verifica se l'elemento finale di un percorso dinamico è definito come un array.
        /// Priorità: se il percorso termina con '[]', il risultato è True.
        /// Se non termina con '[]', verifica il tipo reale nel JSON.
        /// </summary>
        /// <param name="rootObject">L'oggetto JObject di partenza.</param>
        /// <param name="fullPath">Il percorso completo dinamico (es. "data.items[].entry.glEntryDetailFI[]").</param>
        /// <returns>True se l'elemento finale è definito o trovato come un JArray.</returns>
        public static bool IsFinalElementAnArray(JObject rootObject, string fullPath)
        {
            if (rootObject == null || string.IsNullOrWhiteSpace(fullPath)) return false;

            // 1. Analisi del Percorso e Scomposizione
            string[] parts = fullPath.Split('.');

            // 2. Estrai l'ultima chiave (es. "glEntryDetailFI[]")
            string finalKeyWithBrackets = parts.Last();

            // 3. PASSO CRUCIALE: Se il percorso dinamico contiene "[]", è un array per definizione.
            if (finalKeyWithBrackets.EndsWith("[]"))
            {
                Console.WriteLine($"Verifica completata: Il percorso '{finalKeyWithBrackets}' è un JArray per DEFINIZIONE.");
                return true;
            }

            // --- Logica di Fallback (Se il percorso non termina con []) ---

            string finalKey = finalKeyWithBrackets;
            string pathToParent = string.Join(".", parts.Take(parts.Length - 1));

            // Naviga fino al token genitore
            JToken parentToken = NavigateToToken(rootObject, pathToParent);

            if (parentToken == null || parentToken.Type != JTokenType.Object)
            {
                // Non possiamo navigare. Non è un array.
                return false;
            }

            // Controlla la chiave finale all'interno del genitore
            JToken targetToken = parentToken[finalKey];

            if (targetToken == null)
            {
                // Chiave non trovata
                return false;
            }

            // Verifica il tipo reale nel JSON
            bool isArray = targetToken.Type == JTokenType.Array;
            Console.WriteLine($"Verifica completata: '{finalKey}' è un JArray? {isArray} (Verifica basata sul contenuto).");
            return isArray;
        }
        // <summary>
        /// Estrae un array dal JSON in base al percorso e itera su tutti gli elementi.
        /// Esegue l'azione specificata per ogni elemento (JToken) trovato.
        /// </summary>
        /// <param name="rootObject">L'oggetto JObject di partenza.</param>
        /// <param name="arrayPath">Il percorso del campo chiave che contiene l'array (es. "data.items[].entry.glEntryDetailFI[]").</param>
        /// <param name="actionPerElement">L'azione da eseguire per ogni JToken nell'array.</param>
        /// <returns>True se l'operazione è riuscita e l'array è stato iterato, False altrimenti.</returns>
        public static bool IterateJsonArray(JObject rootObject, string arrayPath, Action<JToken> actionPerElement)
        {
            if (rootObject == null || string.IsNullOrWhiteSpace(arrayPath) || actionPerElement == null)
            {
                Console.WriteLine("ERRORE: Parametri non validi per IterateJsonArray.");
                return false;
            }

            // 1. Analisi del percorso per separare Genitore e Chiave
            string[] parts = arrayPath.Split('.');
            string finalKeyWithBrackets = parts.Last();
            string finalKey = finalKeyWithBrackets.Replace("[]", "");
            string pathToParent = string.Join(".", parts.Take(parts.Length - 1));

            // 2. Naviga fino al token genitore
            JToken parentToken = (parts.Length == 1)
                ? rootObject
                : NavigateToToken(rootObject, pathToParent); // Usa NavigateToToken senza l'ultima chiave

            if (parentToken == null || parentToken.Type != JTokenType.Object)
            {
                Console.WriteLine($"ERRORE: Impossibile trovare il token genitore del percorso array: '{pathToParent}'.");
                return false;
            }

            // 3. Estrai l'array dal genitore
            JToken targetToken = parentToken[finalKey];

            if (targetToken == null)
            {
                Console.WriteLine($"AVVISO: La chiave array '{finalKey}' non è stata trovata.");
                return false;
            }

            // 4. Verifica che sia effettivamente un array (JArray)
            if (targetToken.Type != JTokenType.Array)
            {
                Console.WriteLine($"AVVISO: La chiave '{finalKey}' non è un array, ma è di tipo {targetToken.Type}.");
                return false;
            }

            JArray jsonArray = (JArray)targetToken;
            Console.WriteLine($"Trovato array '{finalKey}' con {jsonArray.Count} elementi. Inizio iterazione...");

            // 5. Itera e chiama l'azione specificata per ogni elemento
            int index = 0;
            foreach (JToken element in jsonArray)
            {
                try
                {
                    // Qui eseguiamo le 'altre operazioni' fornite dal chiamante (il tuo codice principale)
                    actionPerElement(element);
                    index++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERRORE durante l'elaborazione dell'elemento array {index}: {ex.Message}");
                    // Puoi decidere se interrompere o continuare in base alla tua logica
                }
            }

            Console.WriteLine("Iterazione dell'array completata.");
            return true;
        }

        /// <summary>
        /// Naviga un oggetto JObject C# utilizzando un percorso che include notazioni di array "[]" 
        /// e restituisce l'intero array del segmento finale.
        /// </summary>
        /// <param name="rootObject">L'oggetto JObject radice del JSON (il tuo 'rootObject').</param>
        /// <param name="path">Il percorso di stringa, ad esempio "data.items[].entry.glEntryDetailFI[]".</param>
        /// <returns>Una lista di JToken contenente il valore dell'array 'glEntryDetailFI' per ogni ramo.</returns>
        public static List<JToken> ExtractArrayValueFromPath(JObject rootObject, string path)
        {
            var results = new List<JToken>();

            // 1. Dividiamo il percorso in segmenti
            var segments = path.Split('.');

            // Inizializza con l'oggetto radice
            var currentTokens = new List<JToken> { rootObject };

            for (int i = 0; i < segments.Length; i++)
            {
                var segment = segments[i];
                var nextTokens = new List<JToken>();
                bool isArraySegment = segment.EndsWith("[]");
                // Rimuove "[]" per ottenere il nome della proprietà (es. "items" o "glEntryDetailFI")
                string propertyName = isArraySegment ? segment.Substring(0, segment.Length - 2) : segment;

                bool isLastSegment = (i == segments.Length - 1);

                foreach (var token in currentTokens)
                {
                    // Cerca la proprietà nel token corrente
                    if (token is JObject obj && obj.TryGetValue(propertyName, out JToken propertyToken))
                    {
                        if (isArraySegment)
                        {
                            if (propertyToken is JArray array)
                            {
                                if (isLastSegment)
                                {
                                    // CASO FINALE MODIFICATO: Se è l'ultimo segmento e finisce con "[]", 
                                    // aggiungi l'intero array alla lista dei risultati.
                                    results.Add(array);
                                }
                                else
                                {
                                    // CASO INTERMEDIO: Se siamo a metà percorso, leggi TUTTI gli elementi 
                                    // dell'array (es. items[]) per continuare la navigazione.
                                    nextTokens.AddRange(array);
                                }
                            }
                        }
                        else
                        {
                            // Non è un array ("data" o "entry"), continua con il token non-array.
                            nextTokens.Add(propertyToken);
                        }
                    }
                }

                // Aggiorna i token correnti per il prossimo ciclo.
                if (!isLastSegment)
                {
                    currentTokens = nextTokens;
                }
                // Se eravamo all'ultimo segmento, i risultati sono già stati riempiti nella sezione 'isLastSegment'
            }

            return results;
        }
        /// <summary>
        /// Estrae un valore specifico (oggetto o campo) da un singolo JToken 
        /// utilizzando un percorso semplice (senza notazioni di array "[]").
        /// </summary>
        /// <param name="arrayElement">Il singolo elemento dell'array (es. un JToken di glEntryDetailFI).</param>
        /// <param name="pathChiaveCorrelata">Il percorso al valore da estrarre (es. "currencyCO" o "coaAccountFI.idconto").</param>
        /// <returns>Il JToken contenente il valore o l'oggetto richiesto. Restituisce null se non trovato.</returns>
        public static JToken ExtractCorrelatedValue(JToken arrayElement, string pathChiaveCorrelata)
        {
            // Se l'elemento non è un oggetto, non possiamo navigare.
            if (arrayElement.Type != JTokenType.Object)
            {
                return null;
            }

            // Il metodo SelectToken di Newtonsoft.Json è perfetto per navigare percorsi
            // semplici con notazione dot (es. "coaAccountFI.idconto").
            // Questo è molto più efficiente che implementare la navigazione manualmente.
            return arrayElement.SelectToken(pathChiaveCorrelata);
        }

    }
}
